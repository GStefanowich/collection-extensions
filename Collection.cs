using System;
using System.Collections.Generic;

namespace TheElm.Collections {
    public static class Collection {
        extension<T>( ICollection<T> collection ) {
            public void AddRange( IEnumerable<T?> values ) {
                foreach (T? value in values)
                    if (value is not null)
                        collection.Add(value);
            }
            
            public void AddRange( params T?[] values ) {
                foreach (T? value in values)
                    if (value is not null)
                        collection.Add(value);
            }
            
            public void RemoveRange( IEnumerable<T> values ) {
                foreach (T value in values)
                    collection.Remove(value);
            }
            
            /// <summary>
            /// Get the result of the function and add it to the collection
            /// </summary>
            /// <param name="action"></param>
            /// <returns></returns>
            public T Add( Func<T> action ) {
                T value = action();
                collection.Add(value);
                return value;
            }
            
            /// <summary>
            /// Clear the collection of it's values and then add the given values to the collection
            /// </summary>
            /// <param name="values"></param>
            public void Clear( IEnumerable<T?> values ) {
                collection.Clear();
                collection.AddRange(values);
            }
        }
    }
}
