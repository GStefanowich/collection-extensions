using System;
using System.Collections.Generic;

namespace TheElm.Collections {
    public static class List {
        extension<T>( IList<T> list ) {
            public void Prepend( T value )
                => list.Insert(0, value);
            
            public void Append( T value )
                => list.Add(value);
            
            public void TryAdd( T value ) {
                if (value is not null)
                    list.Add(value);
            }
            
            public void InsertAt( T value, IComparer<T> comparer ) {
                int i = 0;
                
                for (; i < list.Count; i++) {
                    T item = list[i];
                    int diff = Math.Clamp(
                        comparer.Compare(value, item),
                        -1,
                        1
                    );
                    
                    if (diff < 0) {
                        Insert();
                        return;
                    }
                }
                
                Insert();
                
                return;
                
                void Insert() => list.Insert(i, value);
            }
            
            public int RemoveAll( Predicate<T> predicate ) {
                int removed = 0;
                
                // Iterate the list from the end to the start
                for (int i = list.Count - 1; i >= 0; i--) {
                    // Check the list item against the predicate
                    if (predicate(list[i])) {
                        removed++; // Increment output counter
                        list.RemoveAt(i); // Remove the value
                    }
                }
                
                return removed;
            }
        }
    }
}
