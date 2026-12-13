using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TearlessGateDataContainer : TearlessGateDataContainerBase, ITearlessGateDataContainer, ITearlessGateDataContainerBase
{
	private TearlessGateDataSection _0024Peb;

	public override void _0024qaD(TearlessGateDataSectionBase _1)
	{
		base._0024qaD(_1);
		_0024Peb = _1 as TearlessGateDataSection;
	}

	public IEnumerable<TearlessGateStoreItem> _0024oaD(Grid2D _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ACE(_1);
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

	public TearlessGateStoreItem _0024OaD(Grid2D _1, int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ACE(_1);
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

	public IEnumerable<TearlessGateStoreItem> _0024paD()
	{
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024FCE();
		if (tearlessGateResidentShopInfo == null)
		{
			return new List<TearlessGateStoreItem>();
		}
		return tearlessGateResidentShopInfo.StoreItems;
	}

	public TearlessGateStoreItem _0024PaD(int _1)
	{
		return _0024FCE()?.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem) => tearlessGateStoreItem.Id == _1);
	}
}
