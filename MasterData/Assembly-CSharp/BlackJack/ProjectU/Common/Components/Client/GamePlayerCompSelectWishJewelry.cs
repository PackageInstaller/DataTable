using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompSelectWishJewelry : GamePlayerCompSelectWishJewelryBase, IGamePlayerCompSelectWishJewelry, IGamePlayerCompSelectWishJewelryBase, IGamePlayerComp, IGamePlayerSelectWishJewelryBase, IGamePlayerSelectWishJewelry
{
	private ISelectWishJewelryDataContainer _0024JCb;

	private IGamePlayerCompBag _0024kCb;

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
		_0024JCb = _0024kPB()._0024mmd() as ISelectWishJewelryDataContainer;
		_0024kCb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024tvd(WishJewelrySelectResultInfo _1)
	{
		_0024JCb._0024zZd(_1);
		_0024kCb._0024LOd(_1.GetItems, GameFunctionType.GameFunctionType_SelectWishJewelry);
		ILBSelectWishJewelryOperationalActivityBase iLBSelectWishJewelryOperationalActivityBase = m_compActivityBase._0024ETD(_1.ActivityId, ActivtyOpenLimitFlag.InOperation) as ILBSelectWishJewelryOperationalActivityBase;
		List<ItemInfo> list = _0024Bdc(iLBSelectWishJewelryOperationalActivityBase, _1.PoolId, _1.IsSingle, out var _, out var _3);
		m_compBagBase._0024rcD(list, GameFunctionType.GameFunctionType_SelectWishJewelry, _1.PoolId.ToString() ?? "");
		if (_3 > 0)
		{
			iLBSelectWishJewelryOperationalActivityBase._0024wCe(_3);
		}
	}

	public void _0024Tvd(int _1, int _1, int _1)
	{
		_0024JCb._0024IYe(_1, _1);
	}

	public void _0024uvd(ulong _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			_0024kCb._0024LOd(_1, GameFunctionType.GameFunctionType_SelectWishJewelry);
		}
		if (m_compActivityBase._0024DTD(_1) is ILBSelectWishJewelryOperationalActivityBase iLBSelectWishJewelryOperationalActivityBase)
		{
			iLBSelectWishJewelryOperationalActivityBase._0024xCe();
		}
	}
}
