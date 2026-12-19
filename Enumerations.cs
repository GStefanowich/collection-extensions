using System;
using System.Collections.Generic;
using System.Linq;

namespace TheElm.Collections {
    public static class Enumerations {
        extension<T>( T e ) where T : struct, Enum {
            public string Join( char join )
                => string.Join(join, e.Select(t => t.ToString()));
            
            public string Join( string join )
                => string.Join(join, e.Select(t => t.ToString()));
            
            public IEnumerable<T> Values()
                => e.Where(t => Convert.ToInt32(t) is not 0);
            
            public IEnumerable<TResult> Select<TResult>( Func<T, TResult> selector )
                => e.Values()
                    .Select(selector);
            
            public IEnumerable<T> Where( Func<T, bool> selector )
                => Enum.GetValues<T>()
                    .Where(t => e.HasFlag(t))
                    .Where(selector);
        }
    }
}
