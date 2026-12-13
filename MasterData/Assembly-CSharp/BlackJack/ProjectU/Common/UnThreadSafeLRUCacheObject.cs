using System;

namespace BlackJack.ProjectU.Common;

public class UnThreadSafeLRUCacheObject : CacheObject, ILRUCacheObject
{
	private long _0024YTA;

	private long _0024zTA;

	public void _0024QDd()
	{
		_0024zTA = DateTime.Now.Ticks;
	}

	public long _0024rDd()
	{
		return _0024zTA;
	}

	public void _0024RDd()
	{
		_0024YTA = DateTime.Now.Ticks;
	}

	public long _0024sDd()
	{
		return _0024YTA;
	}

	public long _0024SDd()
	{
		if (_0024YTA < _0024zTA)
		{
			return _0024zTA;
		}
		return _0024YTA;
	}
}
