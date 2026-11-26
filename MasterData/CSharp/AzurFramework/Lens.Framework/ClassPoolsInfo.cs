namespace Lens.Framework;

public struct ClassPoolsInfo
{
	public uint usingCount;

	public uint freeCount;

	public int maxCacheInPool;

	public uint usingPeak;

	public uint cachePeak;

	public int cacheSumCount;

	public uint getCount;

	public uint newCount;

	public uint discardCount;

	public int gcWithoutFreeCount;

	public uint repeatFreeCount;

	public int cacheCount;

	public int maxCacheCount;

	public int poolsCount;

	public void AddPool(ref ClassLruPool.TypePool pool)
	{
		usingCount += pool.usingCount;
		freeCount += pool.freeCount;
		maxCacheInPool += pool.maxCacheInPool;
		usingPeak += pool.usingPeak;
		cachePeak += pool.cachePeak;
		cacheSumCount += pool.cacheCount;
		getCount += pool.getCount;
		newCount += pool.newCount;
		discardCount += pool.discardCount;
		gcWithoutFreeCount += pool.gcWithoutFreeCount;
		repeatFreeCount += pool.repeatFreeCount;
	}
}
