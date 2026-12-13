using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TearlessGateDataContainer : TearlessGateDataContainerBase, ITearlessGateDataContainer, ITearlessGateDataContainerBase
{
	private TearlessGateDataSection _0024Ngb;

	public override void _0024NfD(TearlessGateDataSectionBase _1)
	{
		base._0024NfD(_1);
		_0024Ngb = _1 as TearlessGateDataSection;
	}

	public IEnumerable<TearlessGateStoreItem> _0024LfD(Grid2D _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024jjE(_1);
		if (tearlessGateGridInfo == null)
		{
			return new List<TearlessGateStoreItem>();
		}
		if (!(tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo))
		{
			return new List<TearlessGateStoreItem>();
		}
		return tearlessGateRandomShopGridInfo.StoreItems;
	}

	public TearlessGateStoreItem _0024mfD(Grid2D _1, int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024jjE(_1);
		if (tearlessGateGridInfo == null)
		{
			return null;
		}
		if (!(tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo))
		{
			return null;
		}
		return tearlessGateRandomShopGridInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem) => tearlessGateStoreItem.Id == _1);
	}

	public IEnumerable<TearlessGateStoreItem> _0024MfD()
	{
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024ojE();
		if (tearlessGateResidentShopInfo == null)
		{
			return new List<TearlessGateStoreItem>();
		}
		return tearlessGateResidentShopInfo.StoreItems;
	}

	public TearlessGateStoreItem _0024nfD(int _1)
	{
		return _0024ojE()?.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem) => tearlessGateStoreItem.Id == _1);
	}
}
