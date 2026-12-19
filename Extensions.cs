using System;
using System.Collections.Generic;

namespace TheElm.Collections {
    public static class Extensions {
        extension<T>( IEnumerable<T> enumerable ) {
            public void ForAll( Action<T> action ) {
                foreach ( T value in enumerable ) {
                    action(value);
                }
            }
        }
    }
}
