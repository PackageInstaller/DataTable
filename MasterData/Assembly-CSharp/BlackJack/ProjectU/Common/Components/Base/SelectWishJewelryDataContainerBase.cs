using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SelectWishJewelryDataContainerBase : ISelectWishJewelryDataContainerBase
{
	private SelectWishJewelryDataSectionBase _0024etb;

	public virtual void _0024zFD(SelectWishJewelryDataSectionBase p1)
	{
		_0024etb = p1;
	}

	public WishJewelryPoolInfo _0024hGE(int p1, bool p2 = false)
	{
		if (_0024etb.PoolInfos == null)
		{
			_0024etb.PoolInfos = new Dictionary<int, WishJewelryPoolInfo>();
		}
		if (!_0024etb.PoolInfos.TryGetValue(p1, out var value))
		{
			value = null;
			if (p2)
			{
				value = new WishJewelryPoolInfo(p1);
				_0024etb.PoolInfos.set_Item(value.Id, value);
				_0024etb._0024wHd();
			}
		}
		return value;
	}

	public void _0024HGE(int p1, int p2)
	{
		_0024hGE(p1, p2: true).CurTrackItemId = p2;
		_0024etb._0024wHd();
	}

	public void _0024iGE(int p1)
	{
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024hGE(p1);
		if (wishJewelryPoolInfo != null)
		{
			wishJewelryPoolInfo.IsClosed = true;
			_0024etb._0024wHd();
		}
	}
}
