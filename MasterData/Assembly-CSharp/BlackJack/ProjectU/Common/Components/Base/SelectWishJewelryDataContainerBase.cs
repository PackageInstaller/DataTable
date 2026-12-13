using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SelectWishJewelryDataContainerBase : ISelectWishJewelryDataContainerBase
{
	private SelectWishJewelryDataSectionBase _0024lPb;

	public virtual void _0024ZZd(SelectWishJewelryDataSectionBase _1)
	{
		_0024lPb = _1;
	}

	public WishJewelryPoolInfo _0024iYe(int _1, bool _1 = false)
	{
		if (_0024lPb.PoolInfos == null)
		{
			_0024lPb.PoolInfos = new Dictionary<int, WishJewelryPoolInfo>();
		}
		if (!_0024lPb.PoolInfos.TryGetValue(_1, out var value))
		{
			value = null;
			if (_1)
			{
				value = new WishJewelryPoolInfo(_1);
				_0024lPb.PoolInfos.set_Item(value.Id, value);
				_0024lPb._0024scd();
			}
		}
		return value;
	}

	public void _0024IYe(int _1, int _1)
	{
		_0024iYe(_1, _1: true).CurTrackItemId = _1;
		_0024lPb._0024scd();
	}

	public void _0024jYe(int _1)
	{
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024iYe(_1);
		if (wishJewelryPoolInfo != null)
		{
			wishJewelryPoolInfo.IsClosed = true;
			_0024lPb._0024scd();
		}
	}
}
