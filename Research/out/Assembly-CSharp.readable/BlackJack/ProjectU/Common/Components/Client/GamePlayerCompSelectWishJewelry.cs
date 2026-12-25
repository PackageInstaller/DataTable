using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSelectWishJewelry : GamePlayerCompSelectWishJewelryBase, IGamePlayerCompSelectWishJewelry, IGamePlayerCompSelectWishJewelryBase, IGamePlayerComp, IGamePlayerSelectWishJewelryBase, IGamePlayerSelectWishJewelry
{
	private ISelectWishJewelryDataContainer _0024Dfb;

	private IGamePlayerCompBag _0024efb;

	public GamePlayerCompSelectWishJewelry(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Dfb = _0024NrB()._0024rRd() as ISelectWishJewelryDataContainer;
		_0024efb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024fbD(WishJewelrySelectResultInfo p1)
	{
		_0024Dfb._0024YFD(p1);
		_0024efb._0024Rud(p1.GetItems, GameFunctionType.GameFunctionType_SelectWishJewelry);
		ILBSelectWishJewelryOperationalActivityBase iLBSelectWishJewelryOperationalActivityBase = m_compActivityBase._0024yZD(p1.ActivityId, ActivtyOpenLimitFlag.InOperation) as ILBSelectWishJewelryOperationalActivityBase;
		List<ItemInfo> p2 = _0024pgc(iLBSelectWishJewelryOperationalActivityBase, p1.PoolId, p1.IsSingle, out var _, out var p4);
		m_compBagBase._0024RiD(p2, GameFunctionType.GameFunctionType_SelectWishJewelry, p1.PoolId.ToString() ?? "");
		if (p4 > 0)
		{
			iLBSelectWishJewelryOperationalActivityBase._0024xke(p4);
		}
	}

	public void _0024FbD(int p1, int p2, int p3)
	{
		_0024Dfb._0024HGE(p2, p3);
	}

	public void _0024gbD(ulong p1, List<BagItem> p2)
	{
		if (p2 != null && p2.Count > 0)
		{
			_0024efb._0024Rud(p2, GameFunctionType.GameFunctionType_SelectWishJewelry);
		}
		if (m_compActivityBase._0024xZD(p1) is ILBSelectWishJewelryOperationalActivityBase iLBSelectWishJewelryOperationalActivityBase)
		{
			iLBSelectWishJewelryOperationalActivityBase._0024yke();
		}
	}
}
