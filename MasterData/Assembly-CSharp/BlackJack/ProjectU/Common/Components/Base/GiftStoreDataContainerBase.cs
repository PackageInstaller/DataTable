using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GiftStoreDataContainerBase : IGiftStoreDataContainerBase
{
	private GiftStoreDataSectionBase _0024JSb;

	public virtual void _0024OFD(GiftStoreDataSectionBase p1)
	{
		_0024JSb = p1;
	}

	public void _0024BbE(GiftStoreItem p1)
	{
		_0024JSb._0024Jwc(p1);
	}

	public GiftStoreItem _0024cbE(int p1)
	{
		return _0024JSb._0024Hwc(p1);
	}

	public IEnumerable<GiftStoreItem> _0024bbE()
	{
		return _0024JSb._0024iwc();
	}

	public void _0024CbE(int p1, DateTime p2)
	{
		_0024JSb._0024Iwc(p1, p2);
	}

	public void _0024dbE(IEnumerable<int> p1)
	{
		_0024JSb._0024jwc(p1);
	}

	public void _0024DbE(GiftStoreItem p1)
	{
		_0024JSb._0024Kwc(p1);
	}
}
