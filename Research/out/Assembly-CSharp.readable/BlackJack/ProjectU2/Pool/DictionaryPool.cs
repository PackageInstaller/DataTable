using System.Collections.Generic;

namespace BlackJack.ProjectU2.Pool;

public class DictionaryPool<TKey, TVal> : CollectionPool<Dictionary<TKey, TVal>, KeyValuePair<TKey, TVal>>
{
}
