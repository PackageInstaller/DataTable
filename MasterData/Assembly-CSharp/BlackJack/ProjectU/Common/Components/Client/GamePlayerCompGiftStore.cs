using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompGiftStore : GamePlayerCompGiftStoreBase, IGamePlayerCompGiftStore, IGamePlayerGiftStore, IGamePlayerGiftStoreBase, IGamePlayerCompGiftStoreBase, IGamePlayerComp
{
	private IGiftStoreDataContainer _0024jDb;

	private IGamePlayerCompBasicCtx _0024JDb;

	private IGamePlayerCompResource _0024kDb;

	public GamePlayerCompGiftStore(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024JDb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024kDb = _0024fQB()._0024ypD<IGamePlayerCompResource>("Resource");
		_0024jDb = _0024fQB()._0024oqd() as IGiftStoreDataContainer;
		return true;
	}

	public IEnumerable<string> _0024jxd()
	{
		return _0024jDb._0024lED();
	}

	public void _0024Jxd(string _1, int _1, int _1, DateTime _1, int _1, bool _1, DateTime _1, DateTime _1)
	{
		if (_1)
		{
			return;
		}
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo == null)
		{
			_0024HQB("OnGiftStoreItemDeliver Failed, Get ConfigItem Invalid StoreItemId={0}", _1);
			return;
		}
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			_0024kDb._0024LKe(configDataGiftStoreItemInfo.GiftParams1, _1);
		}
		else
		{
			GiftStoreItem giftStoreItem = _0024jDb._0024nZe(_1);
			if (giftStoreItem == null)
			{
				giftStoreItem = new GiftStoreItem();
				giftStoreItem.Id = _1;
				giftStoreItem.BoughtNum = _1;
				giftStoreItem.NextRefreshTime = _1;
				giftStoreItem.BoughtTime = _1;
				_0024jDb._0024MZe(giftStoreItem);
			}
			else
			{
				giftStoreItem.BoughtNum = _1;
				giftStoreItem.NextRefreshTime = _1;
				giftStoreItem.BoughtTime = _1;
				_0024jDb._0024OZe(giftStoreItem);
			}
		}
		_0024jDb._0024LED(_1);
		_0024JDb._0024gID(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.BuyItemFromGiftStore, _1);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	public void _0024kxd(string _1)
	{
		_0024jDb._0024mED(_1);
	}

	public void _0024Kxd(int _1, List<BagItem> _1, DateTime _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(configDataGiftStoreItemInfo.GiftParams1);
			m_compBagBase._0024PhD(configDataMonthCardInfo.NeedItems, GameFunctionType.GameFunctionType_RMBGift, _1.ToString());
			_0024kDb._0024LKe(configDataGiftStoreItemInfo.GiftParams1, _1);
		}
		IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
		if (_1 != null && _1.Count > 0)
		{
			gamePlayerCompBag._0024Ptd(_1);
		}
		_0024VXB(_1);
	}

	public bool _0024lxd(ConfigDataGiftStoreItemInfo _1)
	{
		if (_1 != null)
		{
			return _0024PXB(_1);
		}
		return false;
	}

	public void _0024Lxd(string _1)
	{
		_0024jDb._0024LED(_1);
	}
}
