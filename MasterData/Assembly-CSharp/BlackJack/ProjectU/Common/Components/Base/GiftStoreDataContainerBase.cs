using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GiftStoreDataContainerBase : IGiftStoreDataContainerBase
{
	private GiftStoreDataSectionBase _0024nsb;

	public virtual void _0024MED(GiftStoreDataSectionBase _1)
	{
		_0024nsb = _1;
	}

	public void _0024MZe(GiftStoreItem _1)
	{
		_0024nsb._0024Ovc(_1);
	}

	public GiftStoreItem _0024nZe(int _1)
	{
		return _0024nsb._0024Mvc(_1);
	}

	public IEnumerable<GiftStoreItem> _0024mZe()
	{
		return _0024nsb._0024nvc();
	}

	public void _0024NZe(int _1, DateTime _1)
	{
		_0024nsb._0024Nvc(_1, _1);
	}

	public void _0024oZe(IEnumerable<int> _1)
	{
		_0024nsb._0024ovc(_1);
	}

	public void _0024OZe(GiftStoreItem _1)
	{
		_0024nsb._0024Pvc(_1);
	}
}
