using System;

namespace BlackJack.ProjectU.Common;

public class UnThreadSafeLRUCacheObject : CacheObject, ILRUCacheObject
{
	private long _0024PVA;

	private long _0024qVA;

	public void _0024Sid()
	{
		_0024qVA = DateTime.Now.Ticks;
	}

	public long _0024tid()
	{
		return _0024qVA;
	}

	public void _0024Tid()
	{
		_0024PVA = DateTime.Now.Ticks;
	}

	public long _0024uid()
	{
		return _0024PVA;
	}

	public long _0024Uid()
	{
		if (_0024PVA < _0024qVA)
		{
			return _0024qVA;
		}
		return _0024PVA;
	}
}
