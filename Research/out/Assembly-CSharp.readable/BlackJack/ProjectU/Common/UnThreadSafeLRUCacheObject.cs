using System;

namespace BlackJack.ProjectU.Common;

public class UnThreadSafeLRUCacheObject : CacheObject, ILRUCacheObject
{
	private long _0024lwA;

	private long _0024LwA;

	public void _0024Ujd()
	{
		_0024LwA = DateTime.Now.Ticks;
	}

	public long _0024vjd()
	{
		return _0024LwA;
	}

	public void _0024Vjd()
	{
		_0024lwA = DateTime.Now.Ticks;
	}

	public long _0024wjd()
	{
		return _0024lwA;
	}

	public long _0024Wjd()
	{
		if (_0024lwA < _0024LwA)
		{
			return _0024LwA;
		}
		return _0024lwA;
	}
}
