using System;

namespace Azur.Gameplay.Core.Pool;

public interface ICacheDictionary<in TKey, TValue> : ICacheCollection, IDisposable
{
	TValue this[TKey key] { get; set; }

	int Count { get; }

	bool ContainsKey(TKey key);

	bool TryGetValue(TKey key, out TValue value);

	void Add(TKey key, TValue value);

	bool Remove(TKey key);
}
