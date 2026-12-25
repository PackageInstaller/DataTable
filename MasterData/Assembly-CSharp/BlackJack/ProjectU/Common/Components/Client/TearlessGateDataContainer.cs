using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TearlessGateDataContainer : TearlessGateDataContainerBase, ITearlessGateDataContainer, ITearlessGateDataContainerBase
{
	private TearlessGateDataSection _0024lGb;

	public override void _0024PgD(TearlessGateDataSectionBase p1)
	{
		base._0024PgD(p1);
		_0024lGb = p1 as TearlessGateDataSection;
	}

	public IEnumerable<TearlessGateStoreItem> _0024NgD(Grid2D p1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZkE(p1);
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

	public TearlessGateStoreItem _0024ogD(Grid2D p1, int p2)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZkE(p1);
		if (tearlessGateGridInfo == null)
		{
			return null;
		}
		if (!(tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo))
		{
			return null;
		}
		return tearlessGateRandomShopGridInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem) => tearlessGateStoreItem.Id == p2);
	}

	public IEnumerable<TearlessGateStoreItem> _0024OgD()
	{
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024EKE();
		if (tearlessGateResidentShopInfo == null)
		{
			return new List<TearlessGateStoreItem>();
		}
		return tearlessGateResidentShopInfo.StoreItems;
	}

	public TearlessGateStoreItem _0024pgD(int p1)
	{
		return _0024EKE()?.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem) => tearlessGateStoreItem.Id == p1);
	}
}
