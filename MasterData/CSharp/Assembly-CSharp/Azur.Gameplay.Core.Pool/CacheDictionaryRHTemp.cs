using System.Collections.Generic;

namespace Azur.Gameplay.Core.Pool;

public class CacheDictionaryRHTemp<TKey, TValue> : Dictionary<TKey, TValue>
{
	public CacheDictionaryRHTemp(string collectionName, int maxCache, float cacheDur, bool __forbidAutoGC = false)
	{
	}
}
