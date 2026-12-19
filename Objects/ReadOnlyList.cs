using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace TheElm.Collections.Objects {
    public sealed class ReadOnlyList<T> : IReadOnlyList<T> {
        private readonly T[] Inner;
        
        /// <inheritdoc/>
        public T this[int index] => this.Inner[index];
        
        /// <inheritdoc/>
        public int Count => this.Inner.Length;
        
        public ReadOnlyList() {
            this.Inner = [];
        }
        public ReadOnlyList(IList<T> list) {
            this.Inner = new T[list.Count];
            
            // Copy from the list to the array
            list.CopyTo(this.Inner, 0);
        }
        public ReadOnlyList(IEnumerable<T> enumerable) {
            this.Inner = enumerable.ToArray();
        }
        
        /// <inheritdoc/>
        public IEnumerator<T> GetEnumerator()
            => (this.Inner as IEnumerable<T>).GetEnumerator();
        
        /// <inheritdoc/>
        IEnumerator IEnumerable.GetEnumerator()
            => this.Inner.GetEnumerator();
    }
}
