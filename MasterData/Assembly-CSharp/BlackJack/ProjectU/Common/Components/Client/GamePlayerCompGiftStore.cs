using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompGiftStore : GamePlayerCompGiftStoreBase, IGamePlayerCompGiftStore, IGamePlayerGiftStore, IGamePlayerGiftStoreBase, IGamePlayerCompGiftStoreBase, IGamePlayerComp
{
	private IGiftStoreDataContainer _0024nBb;

	private IGamePlayerCompBasicCtx _0024NBb;

	private IGamePlayerCompResource _0024oBb;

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
		_0024NBb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024oBb = _0024kPB()._0024ikD<IGamePlayerCompResource>("Resource");
		_0024nBb = _0024kPB()._0024lLd() as IGiftStoreDataContainer;
		return true;
	}

	public IEnumerable<string> _0024ESd()
	{
		return _0024nBb._0024NZd();
	}

	public void _0024fSd(string _1, int _1, int _1, DateTime _1, int _1, bool _1, DateTime _1, DateTime _1)
	{
		if (_1)
		{
			return;
		}
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo == null)
		{
			_0024MPB("OnGiftStoreItemDeliver Failed, Get ConfigItem Invalid StoreItemId={0}", _1);
			return;
		}
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			_0024oBb._0024Zee(configDataGiftStoreItemInfo.GiftParams1, _1);
		}
		else
		{
			GiftStoreItem giftStoreItem = _0024nBb._0024tte(_1);
			if (giftStoreItem == null)
			{
				giftStoreItem = new GiftStoreItem();
				giftStoreItem.Id = _1;
				giftStoreItem.BoughtNum = _1;
				giftStoreItem.NextRefreshTime = _1;
				giftStoreItem.BoughtTime = _1;
				_0024nBb._0024Ste(giftStoreItem);
			}
			else
			{
				giftStoreItem.BoughtNum = _1;
				giftStoreItem.NextRefreshTime = _1;
				giftStoreItem.BoughtTime = _1;
				_0024nBb._0024Ute(giftStoreItem);
			}
		}
		_0024nBb._0024oZd(_1);
		_0024NBb._0024HDD(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.BuyItemFromGiftStore, _1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	public void _0024FSd(string _1)
	{
		_0024nBb._0024OZd(_1);
	}

	public void _0024gSd(int _1, List<BagItem> _1, DateTime _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(configDataGiftStoreItemInfo.GiftParams1);
			m_compBagBase._0024rcD(configDataMonthCardInfo.NeedItems, GameFunctionType.GameFunctionType_RMBGift, _1.ToString());
			_0024oBb._0024Zee(configDataGiftStoreItemInfo.GiftParams1, _1);
		}
		IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
		if (_1 != null && _1.Count > 0)
		{
			gamePlayerCompBag._0024LOd(_1);
		}
		_0024VWB(_1);
	}

	public bool _0024GSd(ConfigDataGiftStoreItemInfo _1)
	{
		if (_1 != null)
		{
			return _0024PWB(_1);
		}
		return false;
	}

	public void _0024hSd(string _1)
	{
		_0024nBb._0024oZd(_1);
	}
}
