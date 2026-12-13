using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SelectWishJewelryDataContainerBase : ISelectWishJewelryDataContainerBase
{
	private SelectWishJewelryDataSectionBase _0024HSb;

	public virtual void _0024xED(SelectWishJewelryDataSectionBase _1)
	{
		_0024HSb = _1;
	}

	public WishJewelryPoolInfo _0024QfE(int _1, bool _1 = false)
	{
		if (_0024HSb.PoolInfos == null)
		{
			_0024HSb.PoolInfos = new Dictionary<int, WishJewelryPoolInfo>();
		}
		if (!_0024HSb.PoolInfos.TryGetValue(_1, out var value))
		{
			value = null;
			if (_1)
			{
				value = new WishJewelryPoolInfo(_1);
				_0024HSb.PoolInfos.set_Item(value.Id, value);
				_0024HSb._0024uGd();
			}
		}
		return value;
	}

	public void _0024rfE(int _1, int _1)
	{
		_0024QfE(_1, _1: true).CurTrackItemId = _1;
		_0024HSb._0024uGd();
	}

	public void _0024RfE(int _1)
	{
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024QfE(_1);
		if (wishJewelryPoolInfo != null)
		{
			wishJewelryPoolInfo.IsClosed = true;
			_0024HSb._0024uGd();
		}
	}
}
