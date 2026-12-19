using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace TheElm.Collections {
    public static class AsyncOperations {
        extension<T>( IAsyncEnumerable<T> enumerable ) {
            public async IAsyncEnumerable<T[]> PartitionAsync( int count, [EnumeratorCancellation] CancellationToken cancellation = default ) {
                if ( count < 0 ) {
                    throw new IndexOutOfRangeException("Partition size cannot be a negative number");
                }
                
                if ( count is 0 ) {
                    yield break;
                }
                
                T[] values = new T[count];
                if ( count is 1 ) {
                    await foreach ( T value in enumerable ) {
                        values[0] = value;
                        yield return values;
                    }
                } else {
                    int i = 0;
                    
                    await foreach( T value in enumerable ) {
                        values[i++] = value;
                        
                        // Yield when there are enough values
                        if ( i >= count ) {
                            yield return values;
                            
                            Array.Clear(values, 0, count);
                            i = 0;
                        }
                    }
                    
                    // If there are any loose values that didn't make it to the count
                    if ( i > 0 ) {
                        Array.Resize(ref values, i);
                        yield return values;
                    }
                }
            }
        }
    }
}
