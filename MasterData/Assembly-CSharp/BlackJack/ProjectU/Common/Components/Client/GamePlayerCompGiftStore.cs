using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompGiftStore : GamePlayerCompGiftStoreBase, IGamePlayerCompGiftStore, IGamePlayerGiftStore, IGamePlayerGiftStoreBase, IGamePlayerCompGiftStoreBase, IGamePlayerComp
{
	private IGiftStoreDataContainer _0024Geb;

	private IGamePlayerCompBasicCtx _0024heb;

	private IGamePlayerCompResource _0024Heb;

	public GamePlayerCompGiftStore(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024heb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024Heb = _0024NrB()._0024aQD<IGamePlayerCompResource>("Resource");
		_0024Geb = _0024NrB()._0024qrd() as IGiftStoreDataContainer;
		return true;
	}

	public IEnumerable<string> _0024lyd()
	{
		return _0024Geb._0024nFD();
	}

	public void _0024Lyd(string p1, int p2, int p3, DateTime p4, int p5, bool p6, DateTime p7, DateTime p8)
	{
		if (p6)
		{
			return;
		}
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p2);
		if (configDataGiftStoreItemInfo == null)
		{
			_0024qrB("OnGiftStoreItemDeliver Failed, Get ConfigItem Invalid StoreItemId={0}", p2);
			return;
		}
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			_0024Heb._0024Ame(configDataGiftStoreItemInfo.GiftParams1, p7);
		}
		else
		{
			GiftStoreItem giftStoreItem = _0024Geb._0024cbE(p2);
			if (giftStoreItem == null)
			{
				giftStoreItem = new GiftStoreItem();
				giftStoreItem.Id = p2;
				giftStoreItem.BoughtNum = p3;
				giftStoreItem.NextRefreshTime = p4;
				giftStoreItem.BoughtTime = p8;
				_0024Geb._0024BbE(giftStoreItem);
			}
			else
			{
				giftStoreItem.BoughtNum = p3;
				giftStoreItem.NextRefreshTime = p4;
				giftStoreItem.BoughtTime = p8;
				_0024Geb._0024DbE(giftStoreItem);
			}
		}
		_0024Geb._0024NFD(p1);
		_0024heb._0024iJD(p5);
		GameEventDefault p9 = new GameEventDefault(GameEventIdDefine.BuyItemFromGiftStore, p2);
		m_compEventPipeBase._0024StD(p9);
	}

	public void _0024myd(string p1)
	{
		_0024Geb._0024oFD(p1);
	}

	public void _0024Myd(int p1, List<BagItem> p2, DateTime p3)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(configDataGiftStoreItemInfo.GiftParams1);
			m_compBagBase._0024RiD(configDataMonthCardInfo.NeedItems, GameFunctionType.GameFunctionType_RMBGift, p1.ToString());
			_0024Heb._0024Ame(configDataGiftStoreItemInfo.GiftParams1, p3);
		}
		IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
		if (p2 != null && p2.Count > 0)
		{
			gamePlayerCompBag._0024Rud(p2);
		}
		_0024hYB(p1);
	}

	public bool _0024nyd(ConfigDataGiftStoreItemInfo p1)
	{
		if (p1 != null)
		{
			return _0024bYB(p1);
		}
		return false;
	}

	public void _0024Nyd(string p1)
	{
		_0024Geb._0024NFD(p1);
	}
}
