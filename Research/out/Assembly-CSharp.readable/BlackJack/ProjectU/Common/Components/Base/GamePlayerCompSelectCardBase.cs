using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Newtonsoft.Json;
using ProjectU.LogicComp.DC.Base;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompSelectCardBase : GamePlayerCompBase, IGamePlayerCompSelectCardBase, IGamePlayerSelectCardBase, IGamePlayerComp, IGameEventPipeListener
{
	protected ISelectCardDataContainerBase m_dcBase;

	protected GamePlayerCompBagBase m_compBagBase;

	protected GamePlayerCompBasicCtxBase m_compBasicBase;

	protected GamePlayerCompCharacterBase m_compCharacterBase;

	private IGamePlayerCompOperationalActivityBase _0024LOb;

	protected IGamePlayerConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected GamePlayerCompGiftStoreBase m_compGiftStoreBase;

	protected GamePlayerCompResourceBase m_compResourceBase;

	public const int TenSelectNumber = 10;

	public const int OneSelectNumber = 1;

	public GamePlayerCompSelectCardBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "SelectCard";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024ZQd();
		m_compBagBase = _0024NrB()._0024aQD<GamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024NrB()._0024aQD<GamePlayerCompCharacterBase>("Character");
		_0024LOb = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compGiftStoreBase = _0024NrB()._0024aQD<GamePlayerCompGiftStoreBase>("GiftStore");
		m_compResourceBase = _0024NrB()._0024aQD<GamePlayerCompResourceBase>("Resource");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			m_dcBase.ClearDailySelectedPoolIds();
			m_dcBase.ResetBackFlowGiftUsedFreeTimes();
			m_dcBase.SetSelectTimesByMonthCardDailyFree(0);
		};
		_0024kgc();
		m_compEventPipeBase._0024RtD(this);
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		_0024cgc();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.PlayerLevelUp };
	}

	public void OnEvent(GameEvent p1)
	{
		if (p1.m_eventId == GameEventIdDefine.PlayerLevelUp)
		{
			_0024kgc();
		}
	}

	protected void _0024cgc()
	{
		DateTime dateTime = m_compBasicBase._0024PUd();
		foreach (KeyValuePair<int, CardPoolInfo> cardPool in m_dcBase.GetCardPools())
		{
			CardPoolInfo value = cardPool.Value;
			DateTime dateTime2 = _0024AyD(cardPool.Key);
			if (value.LastSelectTime < dateTime2)
			{
				m_dcBase.SetLastSelectTime(value.Id, dateTime2);
			}
			DateTime dateTime3 = _0024byD(cardPool.Key);
			if (value.LastSelectTime < dateTime3 && dateTime > dateTime3)
			{
				m_dcBase.SetLastSelectTime(value.Id, dateTime3);
			}
		}
	}

	protected void _0024Cgc()
	{
		m_dcBase.ClearDailySelectedPoolIds();
		m_dcBase.ResetBackFlowGiftUsedFreeTimes();
		m_dcBase.SetSelectTimesByMonthCardDailyFree(0);
	}

	public bool _0024XXD(int p1, bool p2, DateTime p3, out SelectCardCostTypeResult p4, out int p5)
	{
		p4 = new SelectCardCostTypeResult();
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		if (configDataCardPoolInfo == null)
		{
			p5 = 3101;
			return false;
		}
		if (_0024dgc(p1))
		{
			CardPoolInfo cardPoolInfo = _0024cyD(p1);
			if (cardPoolInfo != null && cardPoolInfo._0024xlb())
			{
				p5 = 3604;
				return false;
			}
		}
		int selectedTimes = m_dcBase.GetSelectedTimes(p1, p2);
		if (p2 && selectedTimes >= configDataCardPoolInfo.SingleSelectTimesMax && configDataCardPoolInfo.SingleSelectTimesMax != -1)
		{
			p5 = 3606;
			return false;
		}
		if (!p2 && selectedTimes >= configDataCardPoolInfo.TenSelectTimesMax && configDataCardPoolInfo.TenSelectTimesMax != -1)
		{
			p5 = 3607;
			return false;
		}
		if (!_0024Dgc(configDataCardPoolInfo, out p5))
		{
			return false;
		}
		p4 = _0024zXD(p1, p2, p3);
		if (!p4.CanSelect)
		{
			p5 = 3602;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p5 = 3001;
			return false;
		}
		CardPoolInfo cardPoolInfo2 = _0024egc(p1);
		if (cardPoolInfo2._0024vlb() && !cardPoolInfo2._0024Wlb().Any())
		{
			p5 = 3613;
			return false;
		}
		p5 = 0;
		return true;
	}

	protected bool _0024dgc(int p1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		if (configDataCardPoolInfo == null)
		{
			return false;
		}
		if (configDataCardPoolInfo.IsCustom && configDataCardPoolInfo.CustomActivePool.Count > 0)
		{
			return true;
		}
		return false;
	}

	private bool _0024Dgc(ConfigDataCardPoolInfo p1, out int p2)
	{
		int iD = p1.ID;
		if (p1.PoolType == CardPoolType.CardPoolType_Omen)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024LOb._0024QKe(iD);
			if (iLBOperationalActivityBase == null)
			{
				p2 = 3611;
				return false;
			}
			if (iLBOperationalActivityBase._0024mke())
			{
				p2 = 3610;
				return false;
			}
			if (!iLBOperationalActivityBase._0024Mke())
			{
				p2 = 3612;
				return false;
			}
		}
		DateTime dateTime = m_compBasicBase._0024PUd();
		if (_0024AyD(iD) > dateTime || _0024byD(iD) < dateTime)
		{
			p2 = 3604;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024yXD(int p1, IReadOnlyList<int> p2, out int p3)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		if (configDataCardPoolInfo == null)
		{
			p3 = 3101;
			return false;
		}
		if (!_0024Dgc(configDataCardPoolInfo, out p3))
		{
			return false;
		}
		CardPoolInfo cardPoolInfo = _0024egc(p1);
		if (!cardPoolInfo._0024vlb())
		{
			p3 = 3615;
			return false;
		}
		if (cardPoolInfo._0024Wlb().Any())
		{
			p3 = 3617;
			return false;
		}
		if (p2.Distinct().Count() != Enumerable.Count(p2))
		{
			p3 = 3616;
			return false;
		}
		int count = p2.Count;
		int customSelectCountForActivePool = cardPoolInfo.Config.CustomSelectCountForActivePool;
		int num = cardPoolInfo._0024wlb();
		if (customSelectCountForActivePool > 0)
		{
			if (count != customSelectCountForActivePool && count != num)
			{
				p3 = 3616;
				return false;
			}
		}
		else if (count != num)
		{
			p3 = 3616;
			return false;
		}
		foreach (int item in p2)
		{
			if (!cardPoolInfo._0024Vlb().Contains(item))
			{
				p3 = 3616;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024YXD(int p1, out int p2)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		if (configDataCardPoolInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024Dgc(configDataCardPoolInfo, out p2))
		{
			return false;
		}
		CardPoolInfo cardPoolInfo = _0024egc(p1);
		if (!cardPoolInfo._0024vlb())
		{
			p2 = 3615;
			return false;
		}
		if (!cardPoolInfo._0024Wlb().Any())
		{
			p2 = 3613;
			return false;
		}
		if (cardPoolInfo._0024zlb() >= cardPoolInfo._0024Zlb())
		{
			p2 = 3618;
			return false;
		}
		p2 = 0;
		return true;
	}

	public CardPoolInfo _0024egc(int p1)
	{
		CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(p1);
		if (cardPoolInfo == null)
		{
			cardPoolInfo = new CardPoolInfo(p1);
			m_dcBase.AddCardPoolInfo(cardPoolInfo);
		}
		return cardPoolInfo;
	}

	protected int _0024Egc(int p1, int p2, int p3, string p4 = null)
	{
		BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_Item, p2);
		if (bagItem == null)
		{
			return 0;
		}
		int num = Math.Min(p3, bagItem.m_count);
		m_compBagBase._0024OiD(ItemType.ItemType_Item, p2, num, GameFunctionType.GameFunctionType_CharacterSelect, p1.ToString(), p4);
		return num;
	}

	protected void _0024fgc(int p1, bool p2, DateTime p3, SelectCardCostTypeResult p4)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		int num = (p2 ? 1 : 10);
		switch (p4.CostType)
		{
		case SelectCardCostType.DailyFirstFree:
			m_dcBase.AddDailySelectedPoolId(p1);
			break;
		case SelectCardCostType.ActivityFreeTen:
			_0024LOb._0024Dle(p3);
			break;
		case SelectCardCostType.SpecialTicket:
		{
			string p5 = _0024Hgc(p1, p4);
			SpecialTicketInfo specialTicketInfo = configDataCardPoolInfo.SpecialTickets.FirstOrDefault((SpecialTicketInfo specialTicketInfo2) => specialTicketInfo2.Ticket == p4.SpecialTicketId);
			int num5 = ((specialTicketInfo == null || !specialTicketInfo.IsSingle) ? 1 : num);
			int num6 = _0024Egc(p1, p4.SpecialTicketId, num5, p5);
			if (num6 != num5)
			{
				_0024qrB("Deduct special ticket not match needCount={0} deductedCount={1}", num5, num6);
			}
			break;
		}
		case SelectCardCostType.BackFlowGiftFree:
			m_dcBase.AddBackFlowGiftUsedFreeTimes(p4.GiftId);
			break;
		case SelectCardCostType.MonthCardSingleSelectFree:
			m_dcBase.SetSelectTimesByMonthCardDailyFree(m_dcBase.GetSelectTimesByMonthCardDailyFree() + 1);
			break;
		default:
		{
			string text = _0024Hgc(p1, p4);
			int num2 = _0024Egc(p1, configDataCardPoolInfo.Ticket, num, text);
			int num3 = num - num2;
			if (num3 > 0)
			{
				int num4 = -configDataCardPoolInfo.TicketPrice * num3;
				m_compBasicBase._0024gJD(CurrencyType.CurrencyType_Crystal, num4, GameFunctionType.GameFunctionType_CharacterSelect, p1.ToString(), p5: false, text);
			}
			break;
		}
		}
	}

	public SelectCardCostTypeResult _0024zXD(int p1, bool p2, DateTime p3)
	{
		SelectCardCostTypeResult selectCardCostTypeResult = new SelectCardCostTypeResult
		{
			CanSelect = true,
			IsSingle = p2
		};
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		if (configDataCardPoolInfo == null)
		{
			selectCardCostTypeResult.CanSelect = false;
			return selectCardCostTypeResult;
		}
		if (p2 && configDataCardPoolInfo.DailyFirstFree && !m_dcBase.GetDailySelectedPoolIds().Contains(p1))
		{
			selectCardCostTypeResult.CostType = SelectCardCostType.DailyFirstFree;
			return selectCardCostTypeResult;
		}
		if (_0024LOb._0024Fae(p1, p2, p3, out var p4))
		{
			selectCardCostTypeResult.CostType = SelectCardCostType.ActivityFreeTen;
			return selectCardCostTypeResult;
		}
		if (_0024jgc(p1, p2, p3, selectCardCostTypeResult, out p4))
		{
			return selectCardCostTypeResult;
		}
		if (_0024Jgc(p2, selectCardCostTypeResult, out p4))
		{
			return selectCardCostTypeResult;
		}
		int num = (p2 ? 1 : 10);
		foreach (SpecialTicketInfo specialTicket in configDataCardPoolInfo.SpecialTickets)
		{
			if (specialTicket.IsSingle == p2 && m_compBagBase._0024YiD(ItemType.ItemType_Item, specialTicket.Ticket, 1))
			{
				selectCardCostTypeResult.CostType = SelectCardCostType.SpecialTicket;
				selectCardCostTypeResult.SpecialTicketId = specialTicket.Ticket;
				return selectCardCostTypeResult;
			}
		}
		if (!p2)
		{
			foreach (SpecialTicketInfo specialTicket2 in configDataCardPoolInfo.SpecialTickets)
			{
				if (specialTicket2.IsSingle && m_compBagBase._0024YiD(ItemType.ItemType_Item, specialTicket2.Ticket, num))
				{
					selectCardCostTypeResult.CostType = SelectCardCostType.SpecialTicket;
					selectCardCostTypeResult.SpecialTicketId = specialTicket2.Ticket;
					return selectCardCostTypeResult;
				}
			}
		}
		if (m_compBagBase._0024YiD(ItemType.ItemType_Item, configDataCardPoolInfo.Ticket, num))
		{
			selectCardCostTypeResult.CostType = SelectCardCostType.OnlyNormalTicket;
			return selectCardCostTypeResult;
		}
		int num2 = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_Item, configDataCardPoolInfo.Ticket)?.m_count ?? 0;
		int num3 = num - num2;
		if (m_compBasicBase._0024RkD(CurrencyType.CurrencyType_Crystal, num3 * configDataCardPoolInfo.TicketPrice))
		{
			selectCardCostTypeResult.CostType = SelectCardCostType.NormalTicketAndCrystal;
			return selectCardCostTypeResult;
		}
		selectCardCostTypeResult.CanSelect = false;
		return selectCardCostTypeResult;
	}

	public bool _0024Fgc(int p1, out int p2)
	{
		ConfigDataSelectTimesExchangeInfo configDataSelectTimesExchangeInfo = ConfigDataLoader.Instance.GetConfigDataSelectTimesExchangeInfo(p1);
		if (configDataSelectTimesExchangeInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (m_dcBase.GetExchangeRewardTimes(p1) >= configDataSelectTimesExchangeInfo.ExchangeTimes)
		{
			p2 = 3608;
			return false;
		}
		if (!_0024ByD(configDataSelectTimesExchangeInfo.CardPoolId))
		{
			p2 = 3604;
			return false;
		}
		int num = 0;
		CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(configDataSelectTimesExchangeInfo.CardPoolId);
		if (cardPoolInfo != null)
		{
			num = cardPoolInfo.NoExchangeSelectTimesInCurOpen;
		}
		if (configDataSelectTimesExchangeInfo.NeedSelectTimes > num)
		{
			p2 = 3605;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024ayD(int p1)
	{
		int exchangeRewardTimes = m_dcBase.GetExchangeRewardTimes(p1);
		m_dcBase.SetExchangeRewardTimes(p1, exchangeRewardTimes + 1);
		ConfigDataSelectTimesExchangeInfo configDataSelectTimesExchangeInfo = ConfigDataLoader.Instance.GetConfigDataSelectTimesExchangeInfo(p1);
		int num = 0;
		CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(configDataSelectTimesExchangeInfo.CardPoolId);
		if (cardPoolInfo != null)
		{
			num = cardPoolInfo.NoExchangeSelectTimesInCurOpen;
		}
		m_dcBase.SetNoExchangeSelectTimesInCurOpen(configDataSelectTimesExchangeInfo.CardPoolId, num - configDataSelectTimesExchangeInfo.NeedSelectTimes);
	}

	public DateTime _0024AyD(int p1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		if (configDataCardPoolInfo == null)
		{
			return DateTime.MaxValue;
		}
		switch (configDataCardPoolInfo.PoolType)
		{
		case CardPoolType.CardPoolType_Omen:
			return _0024LOb._0024QKe(p1)?._0024Gke() ?? DateTime.MaxValue;
		case CardPoolType.CardPoolType_Activity:
		{
			CardPoolInfo cardPoolInfo2 = m_dcBase.GetCardPoolInfo(p1);
			if (_0024dgc(p1) && cardPoolInfo2 != null && cardPoolInfo2._0024xlb())
			{
				return DateTime.MaxValue;
			}
			return _0024LOb._0024zZD(OperationalActivityType.OperationalActivityType_SelectCard, (ILBOperationalActivityBase p2) => _0024ggc(p2, p1))?._0024Gke() ?? DateTime.MaxValue;
		}
		case CardPoolType.CardPoolType_Condition:
			return m_dcBase.GetCondCardPoolUnlockInfo(p1)?.StartTime ?? DateTime.MaxValue;
		case CardPoolType.CardPoolType_BackFlow:
			return _0024LOb._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow, (ILBOperationalActivityBase p2) => _0024Ggc(p2, p1))?._0024Gke() ?? DateTime.MaxValue;
		case CardPoolType.CardPoolType_CustomActive:
		{
			ConfigDataCardPoolInfo sourcePoolConf = configDataCardPoolInfo.CustomActiveSourcePoolConfig;
			if (sourcePoolConf == null)
			{
				return DateTime.MaxValue;
			}
			CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(sourcePoolConf.ID);
			if (cardPoolInfo == null || !cardPoolInfo._0024xlb())
			{
				return DateTime.MaxValue;
			}
			return _0024LOb._0024zZD(OperationalActivityType.OperationalActivityType_SelectCard, (ILBOperationalActivityBase p2) => _0024ggc(p2, sourcePoolConf.ID))?._0024Gke() ?? DateTime.MaxValue;
		}
		default:
			return configDataCardPoolInfo.StartTime;
		}
	}

	public DateTime _0024byD(int p1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		if (configDataCardPoolInfo == null)
		{
			return DateTime.MinValue;
		}
		switch (configDataCardPoolInfo.PoolType)
		{
		case CardPoolType.CardPoolType_Omen:
			return _0024LOb._0024QKe(p1)?._0024hke() ?? DateTime.MinValue;
		case CardPoolType.CardPoolType_Activity:
		{
			CardPoolInfo cardPoolInfo2 = m_dcBase.GetCardPoolInfo(p1);
			if (_0024dgc(p1) && cardPoolInfo2 != null && cardPoolInfo2._0024xlb())
			{
				return DateTime.MinValue;
			}
			return _0024LOb._0024zZD(OperationalActivityType.OperationalActivityType_SelectCard, (ILBOperationalActivityBase p2) => _0024ggc(p2, p1))?._0024hke() ?? DateTime.MinValue;
		}
		case CardPoolType.CardPoolType_Condition:
			return m_dcBase.GetCondCardPoolUnlockInfo(p1)?.EndTime ?? DateTime.MinValue;
		case CardPoolType.CardPoolType_BackFlow:
			return _0024LOb._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow, (ILBOperationalActivityBase p2) => _0024Ggc(p2, p1))?._0024hke() ?? DateTime.MinValue;
		case CardPoolType.CardPoolType_CustomActive:
		{
			ConfigDataCardPoolInfo sourcePoolConf = configDataCardPoolInfo.CustomActiveSourcePoolConfig;
			if (sourcePoolConf == null)
			{
				return DateTime.MinValue;
			}
			CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(sourcePoolConf.ID);
			if (cardPoolInfo == null || !cardPoolInfo._0024xlb())
			{
				return DateTime.MinValue;
			}
			return _0024LOb._0024zZD(OperationalActivityType.OperationalActivityType_SelectCard, (ILBOperationalActivityBase p2) => _0024ggc(p2, sourcePoolConf.ID))?._0024hke() ?? DateTime.MinValue;
		}
		default:
			return configDataCardPoolInfo.EndTime;
		}
	}

	private bool _0024ggc(ILBOperationalActivityBase p1, int p2)
	{
		int p3 = p1._0024eke();
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p3);
		if (configDataOperationalActivityInfo == null)
		{
			return false;
		}
		if (configDataOperationalActivityInfo.OperationalActivityParms.Count <= 0)
		{
			return false;
		}
		return configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == p2;
	}

	private bool _0024Ggc(ILBOperationalActivityBase p1, int p2)
	{
		int p3 = p1._0024eke();
		if (ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p3) == null)
		{
			return false;
		}
		ConfigDataBackFlowActivity backFlowActivityInfo = ConfigDataLoader.Instance.GetBackFlowActivityInfo(p3, BackFlowType.BackFlowType_SelectCardPool);
		if (backFlowActivityInfo == null)
		{
			return false;
		}
		if (backFlowActivityInfo.OperationalActivityParms.Count <= 0)
		{
			return false;
		}
		return backFlowActivityInfo.OperationalActivityParms.Exists((ActivityParam activityParam) => activityParam != null && activityParam.P1 == p2);
	}

	public bool _0024ByD(int p1)
	{
		DateTime dateTime = m_compBasicBase._0024PUd();
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		if (configDataCardPoolInfo == null)
		{
			return false;
		}
		if (configDataCardPoolInfo.PoolType == CardPoolType.CardPoolType_Omen)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024LOb._0024QKe(p1);
			if (iLBOperationalActivityBase == null)
			{
				return false;
			}
			if (iLBOperationalActivityBase._0024mke())
			{
				return false;
			}
			if (!iLBOperationalActivityBase._0024Mke())
			{
				return false;
			}
			if (dateTime <= iLBOperationalActivityBase._0024Gke())
			{
				return false;
			}
			if (dateTime >= iLBOperationalActivityBase._0024hke())
			{
				return false;
			}
			return true;
		}
		if (dateTime >= _0024AyD(p1))
		{
			return dateTime <= _0024byD(p1);
		}
		return false;
	}

	public CardPoolInfo _0024cyD(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1) == null)
		{
			return null;
		}
		return _0024egc(p1);
	}

	public bool _0024CyD(int p1, bool p2, int p3, int p4, out int p5)
	{
		if (p2)
		{
			ConfigDataCardPoolExchangeNewInfo configDataCardPoolExchangeNewInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeNewInfo(p1);
			if (configDataCardPoolExchangeNewInfo == null)
			{
				p5 = 3101;
				return false;
			}
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(configDataCardPoolExchangeNewInfo.CardPoolId);
			if (configDataCardPoolInfo == null)
			{
				p5 = 3101;
				return false;
			}
			bool flag = false;
			List<ItemInfo> list = new List<ItemInfo>();
			if (p3 > 0)
			{
				flag = true;
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3);
				if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_CharacterFragment)
				{
					p5 = 3101;
					return false;
				}
				if (!configDataCardPoolExchangeNewInfo.ExchangeItemIds.Contains(p3))
				{
					p5 = 3628;
					return false;
				}
				if (configDataCardPoolInfo.IsCustom)
				{
					CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(configDataCardPoolInfo.ID);
					if (cardPoolInfo == null)
					{
						p5 = 3613;
						return false;
					}
					bool flag2 = false;
					foreach (int customCardId in cardPoolInfo.CustomCardIds)
					{
						ConfigDataCardItemsInfo configDataCardItemsInfo = ConfigDataLoader.Instance.GetConfigDataCardItemsInfo(customCardId);
						if (configDataCardItemsInfo == null)
						{
							continue;
						}
						foreach (ItemInfo cardItem in configDataCardItemsInfo.CardItems)
						{
							if (cardItem.ItemType == ItemType.ItemType_Character)
							{
								ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(cardItem.ItemId);
								if (configDataCharacterBaseInfo != null && configDataCharacterBaseInfo.FragmentItem_ID == p3)
								{
									flag2 = true;
								}
							}
						}
					}
					if (!flag2)
					{
						p5 = 3628;
						return false;
					}
				}
				if (p4 <= 0)
				{
					p5 = -33;
					return false;
				}
				list.Add(new ItemInfo
				{
					ItemType = configDataItemInfo.ItemType,
					ItemId = configDataItemInfo.ID,
					Count = configDataCardPoolExchangeNewInfo.ItemNum
				});
			}
			if (p4 > 0)
			{
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(p4);
				if (configDataItemInfo2 == null || configDataItemInfo2.ItemType != ItemType.ItemType_CharacterFragment)
				{
					p5 = 3101;
					return false;
				}
				if (!configDataCardPoolExchangeNewInfo.ExchangeItemIds.Contains(p4))
				{
					p5 = 3628;
					return false;
				}
				if (p3 <= 0)
				{
					p5 = -33;
					return false;
				}
				if (configDataCardPoolInfo.IsCustom)
				{
					CardPoolInfo cardPoolInfo2 = m_dcBase.GetCardPoolInfo(configDataCardPoolInfo.ID);
					if (cardPoolInfo2 == null)
					{
						p5 = 3613;
						return false;
					}
					bool flag3 = false;
					foreach (int customCardId2 in cardPoolInfo2.CustomCardIds)
					{
						ConfigDataCardItemsInfo configDataCardItemsInfo2 = ConfigDataLoader.Instance.GetConfigDataCardItemsInfo(customCardId2);
						if (configDataCardItemsInfo2 == null)
						{
							continue;
						}
						foreach (ItemInfo cardItem2 in configDataCardItemsInfo2.CardItems)
						{
							if (cardItem2.ItemType == ItemType.ItemType_Character)
							{
								ConfigDataCharacterBaseInfo configDataCharacterBaseInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(cardItem2.ItemId);
								if (configDataCharacterBaseInfo2 != null && configDataCharacterBaseInfo2.FragmentItem_ID == p4)
								{
									flag3 = true;
								}
							}
						}
					}
					if (!flag3)
					{
						p5 = 3628;
						return false;
					}
				}
			}
			if (m_dcBase.GetNewExchangeItemTimes(configDataCardPoolExchangeNewInfo.ID, p3, p4) >= configDataCardPoolExchangeNewInfo.ExchangeTimes)
			{
				p5 = 3609;
				return false;
			}
			if (!m_compBagBase._0024UiD(configDataCardPoolExchangeNewInfo.OtherConsumeItems))
			{
				p5 = 3002;
				return false;
			}
			if (!m_compBagBase._0024UiD(list))
			{
				p5 = 3002;
				return false;
			}
			if (flag && configDataCardPoolExchangeNewInfo.IsStarFull)
			{
				if (!ConfigDataBagInfo.CharFragmentID2CharID.TryGetValue(p3, out var value))
				{
					p5 = 3017;
					return false;
				}
				IStaticActor staticActor = m_compCharacterBase._0024snD(value);
				if (staticActor == null || !staticActor._0024Hmd())
				{
					p5 = 3017;
					return false;
				}
			}
		}
		else
		{
			ConfigDataCardPoolExchangeInfo configDataCardPoolExchangeInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeInfo(p1);
			if (configDataCardPoolExchangeInfo == null)
			{
				p5 = 3101;
				return false;
			}
			if (m_dcBase.GetExchangeItemTimes(p1) >= configDataCardPoolExchangeInfo.ExchangeTimes)
			{
				p5 = 3609;
				return false;
			}
			if (!m_compBagBase._0024UiD(configDataCardPoolExchangeInfo.BeforeExchangeItems))
			{
				p5 = 3002;
				return false;
			}
			if (!m_compConditionBase._0024cQD(configDataCardPoolExchangeInfo.ExchangeCondList, out p5))
			{
				return false;
			}
		}
		p5 = 0;
		return true;
	}

	public int _0024dyD(int p1)
	{
		return m_dcBase.GetExchangeItemTimes(p1);
	}

	public int _0024DyD(int p1, int p2, int p3)
	{
		return m_dcBase.GetNewExchangeItemTimes(p1, p2, p3);
	}

	public void _0024eyD(int p1)
	{
		foreach (ItemInfo beforeExchangeItem in ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeInfo(p1).BeforeExchangeItems)
		{
			m_compBagBase._0024QiD(beforeExchangeItem, GameFunctionType.GameFunctionType_CardPoolExchange, p1.ToString());
		}
		int exchangeItemTimes = m_dcBase.GetExchangeItemTimes(p1);
		m_dcBase.SetExchangeItemTimes(p1, exchangeItemTimes + 1);
	}

	public void _0024EyD(int p1, int p2, int p3)
	{
		ConfigDataCardPoolExchangeNewInfo configDataCardPoolExchangeNewInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeNewInfo(p1);
		if (p2 > 0)
		{
			ItemInfo p4 = new ItemInfo
			{
				ItemType = ItemType.ItemType_CharacterFragment,
				ItemId = p2,
				Count = configDataCardPoolExchangeNewInfo.ItemNum
			};
			m_compBagBase._0024QiD(p4, GameFunctionType.GameFunctionType_CardPoolExchange, p1.ToString());
		}
		if (configDataCardPoolExchangeNewInfo.OtherConsumeItems.Count > 0)
		{
			m_compBagBase._0024RiD(configDataCardPoolExchangeNewInfo.OtherConsumeItems, GameFunctionType.GameFunctionType_CardPoolExchange, p1.ToString());
		}
		int newExchangeItemTimes = m_dcBase.GetNewExchangeItemTimes(configDataCardPoolExchangeNewInfo.ID, p2, p3);
		m_dcBase.SetNewExchangeItemTimes(configDataCardPoolExchangeNewInfo.ID, p2, p3, newExchangeItemTimes + 1);
	}

	public bool _0024fyD(int p1, out int p2)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		if (configDataCardPoolInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!configDataCardPoolInfo.NeedManualUnlock)
		{
			p2 = 3624;
			return false;
		}
		if (m_dcBase.GetCondCardPoolUnlockInfo(p1) != null)
		{
			p2 = 3625;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataCardPoolInfo.UnLockCondition, out p2))
		{
			return false;
		}
		return true;
	}

	protected void _0024hgc(int p1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		DateTime startTime = m_compBasicBase._0024PUd();
		m_dcBase.SetCondCardPoolUnlockInfo(p1, new CondCardPoolUnlockInfo
		{
			StartTime = startTime,
			EndTime = startTime.AddDays(configDataCardPoolInfo.Duration)
		});
	}

	protected string _0024Hgc(int p1, SelectCardCostTypeResult p2)
	{
		Dictionary<string, object> dictionary = null;
		CardPoolInfo cardPoolInfo = _0024cyD(p1);
		if (cardPoolInfo != null && cardPoolInfo._0024vlb())
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
			}
			dictionary.Add("heros", cardPoolInfo.CustomCardIds);
		}
		if (p2 != null)
		{
			int num = 0;
			if (p2.CostType == SelectCardCostType.DailyFirstFree)
			{
				num = 1;
			}
			else if (p2.CostType == SelectCardCostType.ActivityFreeTen && p2.IsSingle)
			{
				num = 2;
			}
			else if (p2.CostType == SelectCardCostType.MonthCardSingleSelectFree)
			{
				num = 2;
			}
			else if (p2.CostType == SelectCardCostType.ActivityFreeTen && !p2.IsSingle)
			{
				num = 4;
			}
			if (num != 0)
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, object>();
				}
				dictionary.set_Item("source", (object)num);
			}
		}
		if (dictionary == null)
		{
			return null;
		}
		return JsonConvert.SerializeObject(dictionary);
	}

	protected virtual void _0024CMe(int p1, bool p2, List<int> p3, DateTime p4, SelectCardCostTypeResult p5)
	{
		m_dcBase.IncreaseCardPoolSelectedTimes(p1, p2);
		m_dcBase.SetLastSelectTime(p1, m_compBasicBase._0024PUd());
		_0024fgc(p1, p2, p4, p5);
		ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(p1);
		int p6 = (p2 ? 1 : 10);
		EnumableGameEvent p7 = new EnumableGameEvent(GameEventIdDefine.SelectCard, p1, p2 ? 1 : 0, p6, 0, 0, 0, p3);
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(p7);
	}

	protected void _0024igc(int p1, IReadOnlyList<int> p2)
	{
		m_dcBase.SetCustomCardIds(p1, p2);
		CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(p1);
		if (!_0024dgc(p1) || !cardPoolInfo._0024xlb())
		{
			return;
		}
		foreach (int item in cardPoolInfo.Config.CustomActivePool)
		{
			_0024egc(item);
			m_dcBase.SetCustomCardIds(item, p2);
		}
	}

	protected void _0024Igc(int p1)
	{
		m_dcBase.CustomReset(p1);
		if (!_0024dgc(p1))
		{
			return;
		}
		foreach (int item in m_dcBase.GetCardPoolInfo(p1).Config.CustomActivePool)
		{
			_0024egc(item);
			m_dcBase.CustomReset(item);
		}
	}

	public bool _0024ZXD(int p1)
	{
		return m_dcBase.GetDailySelectedPoolIds().Contains(p1);
	}

	public void _0024dMe(int p1)
	{
		m_dcBase.GMReset(p1);
	}

	public void _0024DMe(int p1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1);
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.ActivityType != OperationalActivityType.OperationalActivityType_BackFlow)
		{
			return;
		}
		ConfigDataBackFlowActivity backFlowActivityInfo = ConfigDataLoader.Instance.GetBackFlowActivityInfo(p1, BackFlowType.BackFlowType_SelectCardPool);
		if (backFlowActivityInfo == null)
		{
			return;
		}
		foreach (ActivityParam operationalActivityParm in backFlowActivityInfo.OperationalActivityParms)
		{
			m_dcBase.ResetBackFlowCardPool(operationalActivityParm.P1);
			_0024OrB("TryResetBackFlowCardPool ActivityId={0} CardPoolId={1}", p1, operationalActivityParm.P1);
		}
	}

	public void _0024eMe(int p1, int p2)
	{
		m_dcBase.SetNoExchangeSelectTimesInCurOpen(p1, p2);
	}

	protected bool _0024jgc(int p1, bool p2, DateTime p3, SelectCardCostTypeResult p4, out int p5)
	{
		if (_0024LOb._0024cae())
		{
			p5 = 6924;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024LOb._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024jke(p3))
		{
			p5 = 6924;
			return false;
		}
		ConfigDataBackFlowActivity backFlowActivityInfo = ConfigDataLoader.Instance.GetBackFlowActivityInfo(iLBOperationalActivityBase._0024eke(), BackFlowType.BackFlowType_SelectCardGift);
		if (backFlowActivityInfo == null)
		{
			p5 = 6924;
			return false;
		}
		foreach (ActivityParam operationalActivityParm in backFlowActivityInfo.OperationalActivityParms)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(operationalActivityParm.P1);
			ConfigDataBackFlowCardPoolGiftItemInfo configDataBackFlowCardPoolGiftItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowCardPoolGiftItemInfo(configDataGiftStoreItemInfo.GiftParams1);
			if (configDataBackFlowCardPoolGiftItemInfo == null || configDataBackFlowCardPoolGiftItemInfo.IsSingleSelect != p2 || !configDataBackFlowCardPoolGiftItemInfo.CardPoolIdList.Contains(p1))
			{
				continue;
			}
			GiftStoreItem giftStoreItem = m_compGiftStoreBase._0024nae(configDataGiftStoreItemInfo.ID);
			if (giftStoreItem == null)
			{
				continue;
			}
			DateTime dateTime = UnnaturalTimeCalculator._0024bNb(giftStoreItem.BoughtTime).AddDays(configDataBackFlowCardPoolGiftItemInfo.DurationDays);
			if (!(p3 >= dateTime))
			{
				Dictionary<int, int> backFlowGiftId2UsedFreeTimes = m_dcBase.GetBackFlowGiftId2UsedFreeTimes();
				int num = (backFlowGiftId2UsedFreeTimes.ContainsKey(configDataGiftStoreItemInfo.ID) ? backFlowGiftId2UsedFreeTimes.get_Item(configDataGiftStoreItemInfo.ID) : 0);
				if (num < configDataBackFlowCardPoolGiftItemInfo.DailyFreeTimes)
				{
					p4.CanSelect = true;
					p4.CostType = SelectCardCostType.BackFlowGiftFree;
					p4.LeftFreeTimes = configDataBackFlowCardPoolGiftItemInfo.DailyFreeTimes - num;
					p4.GiftId = configDataGiftStoreItemInfo.ID;
					p5 = 0;
					return true;
				}
			}
		}
		p5 = 3623;
		return false;
	}

	protected bool _0024Jgc(bool p1, SelectCardCostTypeResult p2, out int p3)
	{
		if (!p1)
		{
			p3 = 3626;
			return false;
		}
		int num = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_DailyFreeSingleSelectCard);
		if (num <= 0)
		{
			p3 = 3627;
			return false;
		}
		if (m_dcBase.GetSelectTimesByMonthCardDailyFree() >= num)
		{
			p3 = 3627;
			return false;
		}
		p2.CanSelect = true;
		p2.CostType = SelectCardCostType.MonthCardSingleSelectFree;
		p3 = 0;
		return true;
	}

	private void _0024kgc()
	{
		foreach (KeyValuePair<int, ConfigDataCardPoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCardPoolInfo())
		{
			ConfigDataCardPoolInfo value = item.Value;
			if (value.PoolType == CardPoolType.CardPoolType_Condition && !value.NeedManualUnlock && m_dcBase.GetCondCardPoolUnlockInfo(value.ID) == null && m_compConditionBase._0024cQD(value.UnLockCondition, out var _))
			{
				DateTime startTime = m_compBasicBase._0024PUd();
				m_dcBase.SetCondCardPoolUnlockInfo(value.ID, new CondCardPoolUnlockInfo
				{
					StartTime = startTime,
					EndTime = startTime.AddDays(value.Duration)
				});
			}
		}
	}
}
