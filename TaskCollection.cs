using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TheElm.Collections {
    /// <summary>
    /// Convert a Task that returns a Collection to an AsyncEnumerable
    /// </summary>
    public static class TaskCollection {
        public static IAsyncEnumerable<T> ToAsyncEnumerable<T>( this ValueTask<IEnumerable<T>> task )
            => new AsyncEnumerableCollection<T, IEnumerable<T>>(task);
        
        public static IAsyncEnumerable<T> ToAsyncEnumerable<T>( this ValueTask<T[]> task )
            => new AsyncEnumerableCollection<T, T[]>(task);
        
        private sealed class AsyncEnumerableCollection<T, TE> : IAsyncEnumerable<T> where TE : IEnumerable<T> {
            private readonly ValueTask<TE> Task;
            
            public AsyncEnumerableCollection( ValueTask<TE> task ) {
                this.Task = task;
            }
            
            /// <inheritdoc />
            public IAsyncEnumerator<T> GetAsyncEnumerator( CancellationToken cancellation = default )
                => new AsyncEnumeratorCollection<T,TE>(this.Task, cancellation);
        }
        private sealed class AsyncEnumeratorCollection<T, TE> : IAsyncEnumerator<T> where TE : IEnumerable<T> {
            private readonly ValueTask<TE> Task;
            private readonly CancellationToken Cancellation;
            private IEnumerator<T>? ResultSet = null;
            
            /// <inheritdoc />
            T IAsyncEnumerator<T>.Current => this.ResultSet is { Current: T current }
                ? current
                : throw new IndexOutOfRangeException();
            
            public AsyncEnumeratorCollection( ValueTask<TE> task, CancellationToken cancellation ) {
                this.Task = task;
                this.Cancellation = cancellation;
            }
            
            /// <inheritdoc />
            public async ValueTask<bool> MoveNextAsync() {
                this.Cancellation.ThrowIfCancellationRequested();
                
                // Don't move if task was cancelled
                if ( this.Task.IsCanceled ) {
                    return false;
                }
                
                // Await the task if it isn't completed
                if ( !this.Task.IsCompleted ) {
                    TE enumerable = await this.Task;
                    this.ResultSet = enumerable.GetEnumerator();
                }
                
                return this.ResultSet is not null
                    && this.ResultSet.MoveNext();
            }
            
            /// <inheritdoc />
            public ValueTask DisposeAsync() {
                this.ResultSet?.Dispose();
                return ValueTask.CompletedTask;
            }
        }
    }
}
