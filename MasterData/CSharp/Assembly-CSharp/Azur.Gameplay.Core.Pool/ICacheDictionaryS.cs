using System;
using System.Collections;
using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public interface ICacheDictionaryS<TKey, TValue> : ICacheDictionary<TKey, TValue>, ICacheCollection, IDisposable, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	ICollection<TKey> Keys { get; }

	bool IsReadOnly { get; }
}
