using System;
using System.Collections.Generic;

namespace TheElm.Collections {
    public static class SyncOperations {
        extension<T>( IEnumerable<T> enumerable ) {
            public IEnumerable<T[]> Partition( int count ) {
                if ( count < 0 ) {
                    throw new IndexOutOfRangeException("Partition size cannot be a negative number");
                }
                
                if ( count is 0 ) {
                    yield break;
                }
                
                T[] values = new T[count];
                if ( count is 1 ) {
                    foreach ( T value in enumerable ) {
                        values[0] = value;
                        yield return values;
                    }
                } else {
                    int i = 0;
                    
                    foreach( T value in enumerable ) {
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
