namespace Azur.Gameplay.Core.Pool;

public class SafeCacheDictionary<TKey, TValue> : SafeCacheDictionaryBase<TKey, TValue>
{
	public SafeCacheDictionary(string collectionName, int maxCache, float cacheDur)
	{
		_Init(new CacheDictionary<TKey, TValue>(collectionName, maxCache, cacheDur, null, __forbidAutoGC: true));
	}
}
