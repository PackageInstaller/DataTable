using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSelectWishJewelry : GamePlayerCompSelectWishJewelryBase, IGamePlayerCompSelectWishJewelry, IGamePlayerCompSelectWishJewelryBase, IGamePlayerComp, IGamePlayerSelectWishJewelryBase, IGamePlayerSelectWishJewelry
{
	private ISelectWishJewelryDataContainer _0024gEb;

	private IGamePlayerCompBag _0024GEb;

	public GamePlayerCompSelectWishJewelry(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024gEb = _0024fQB()._0024pQd() as ISelectWishJewelryDataContainer;
		_0024GEb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024daD(WishJewelrySelectResultInfo _1)
	{
		_0024gEb._0024WED(_1);
		_0024GEb._0024Ptd(_1.GetItems, GameFunctionType.GameFunctionType_SelectWishJewelry);
		ILBSelectWishJewelryOperationalActivityBase iLBSelectWishJewelryOperationalActivityBase = m_compActivityBase._0024wYD(_1.ActivityId, ActivtyOpenLimitFlag.InOperation) as ILBSelectWishJewelryOperationalActivityBase;
		List<ItemInfo> list = _0024bFc(iLBSelectWishJewelryOperationalActivityBase, _1.PoolId, _1.IsSingle, out var _, out var _3);
		m_compBagBase._0024PhD(list, GameFunctionType.GameFunctionType_SelectWishJewelry, _1.PoolId.ToString() ?? "");
		if (_3 > 0)
		{
			iLBSelectWishJewelryOperationalActivityBase._0024ije(_3);
		}
	}

	public void _0024DaD(int _1, int _1, int _1)
	{
		_0024gEb._0024rfE(_1, _1);
	}

	public void _0024eaD(ulong _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024GEb._0024Ptd(_1, GameFunctionType.GameFunctionType_SelectWishJewelry);
		}
		if (m_compActivityBase._0024vYD(_1) is ILBSelectWishJewelryOperationalActivityBase iLBSelectWishJewelryOperationalActivityBase)
		{
			iLBSelectWishJewelryOperationalActivityBase._0024jje();
		}
	}
}
