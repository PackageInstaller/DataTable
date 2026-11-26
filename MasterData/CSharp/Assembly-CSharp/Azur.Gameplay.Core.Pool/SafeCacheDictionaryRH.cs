namespace Azur.Gameplay.Core.Pool;

public class SafeCacheDictionaryRH<TKey, TValue> : SafeCacheDictionaryBase<TKey, TValue> where TValue : class
{
	public SafeCacheDictionaryRH(string collectionName, int maxCache, float cacheDur)
	{
		_Init(new CacheDictionaryRH<TKey, TValue>(collectionName, maxCache, cacheDur, __forbidAutoGC: true));
	}
}
