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

	private IGamePlayerCompOperationalActivityBase _0024NLb;

	protected IGamePlayerConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected GamePlayerCompGiftStoreBase m_compGiftStoreBase;

	protected GamePlayerCompResourceBase m_compResourceBase;

	public const int TenSelectNumber = 10;

	public const int OneSelectNumber = 1;

	public GamePlayerCompSelectCardBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_dcBase = _0024kPB()._0024Uld();
		m_compBagBase = _0024kPB()._0024ikD<GamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024kPB()._0024ikD<GamePlayerCompCharacterBase>("Character");
		_0024NLb = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compGiftStoreBase = _0024kPB()._0024ikD<GamePlayerCompGiftStoreBase>("GiftStore");
		m_compResourceBase = _0024kPB()._0024ikD<GamePlayerCompResourceBase>("Resource");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			m_dcBase.ClearDailySelectedPoolIds();
			m_dcBase.ResetBackFlowGiftUsedFreeTimes();
			m_dcBase.SetSelectTimesByMonthCardDailyFree(0);
		};
		_0024WCc();
		m_compEventPipeBase._0024ZMD(this);
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		_0024OCc();
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.PlayerLevelUp };
	}

	public void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.PlayerLevelUp)
		{
			_0024WCc();
		}
	}

	protected void _0024OCc()
	{
		DateTime dateTime = m_compBasicBase._0024Jpd();
		foreach (KeyValuePair<int, CardPoolInfo> cardPool in m_dcBase.GetCardPools())
		{
			CardPoolInfo value = cardPool.Value;
			DateTime dateTime2 = _0024hRD(cardPool.Key);
			if (value.LastSelectTime < dateTime2)
			{
				m_dcBase.SetLastSelectTime(value.Id, dateTime2);
			}
			DateTime dateTime3 = _0024HRD(cardPool.Key);
			if (value.LastSelectTime < dateTime3 && dateTime > dateTime3)
			{
				m_dcBase.SetLastSelectTime(value.Id, dateTime3);
			}
		}
	}

	protected void _0024pCc()
	{
		m_dcBase.ClearDailySelectedPoolIds();
		m_dcBase.ResetBackFlowGiftUsedFreeTimes();
		m_dcBase.SetSelectTimesByMonthCardDailyFree(0);
	}

	public bool _0024eRD(int _1, bool _1, DateTime _1, out SelectCardCostTypeResult _1, out int _1)
	{
		_1 = new SelectCardCostTypeResult();
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		if (configDataCardPoolInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (_0024PCc(_1))
		{
			CardPoolInfo cardPoolInfo = _0024IRD(_1);
			if (cardPoolInfo != null && cardPoolInfo._0024NKb())
			{
				_1 = 3604;
				return false;
			}
		}
		int selectedTimes = m_dcBase.GetSelectedTimes(_1, _1);
		if (_1 && selectedTimes >= configDataCardPoolInfo.SingleSelectTimesMax && configDataCardPoolInfo.SingleSelectTimesMax != -1)
		{
			_1 = 3606;
			return false;
		}
		if (!_1 && selectedTimes >= configDataCardPoolInfo.TenSelectTimesMax && configDataCardPoolInfo.TenSelectTimesMax != -1)
		{
			_1 = 3607;
			return false;
		}
		if (!_0024qCc(configDataCardPoolInfo, out _1))
		{
			return false;
		}
		_1 = _0024FRD(_1, _1, _1);
		if (!_1.CanSelect)
		{
			_1 = 3602;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		CardPoolInfo cardPoolInfo2 = _0024QCc(_1);
		if (cardPoolInfo2._0024LKb() && !cardPoolInfo2._0024nKb().Any())
		{
			_1 = 3613;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024PCc(int _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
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

	private bool _0024qCc(ConfigDataCardPoolInfo _1, out int _1)
	{
		int iD = _1.ID;
		if (_1.PoolType == CardPoolType.CardPoolType_Omen)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024NLb._0024Pde(iD);
			if (iLBOperationalActivityBase == null)
			{
				_1 = 3611;
				return false;
			}
			if (iLBOperationalActivityBase._0024lCe())
			{
				_1 = 3610;
				return false;
			}
			if (!iLBOperationalActivityBase._0024LCe())
			{
				_1 = 3612;
				return false;
			}
		}
		DateTime dateTime = m_compBasicBase._0024Jpd();
		if (_0024hRD(iD) > dateTime || _0024HRD(iD) < dateTime)
		{
			_1 = 3604;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ERD(int _1, IReadOnlyList<int> _1, out int _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		if (configDataCardPoolInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024qCc(configDataCardPoolInfo, out _1))
		{
			return false;
		}
		CardPoolInfo cardPoolInfo = _0024QCc(_1);
		if (!cardPoolInfo._0024LKb())
		{
			_1 = 3615;
			return false;
		}
		if (cardPoolInfo._0024nKb().Any())
		{
			_1 = 3617;
			return false;
		}
		if (_1.Distinct().Count() != Enumerable.Count(_1))
		{
			_1 = 3616;
			return false;
		}
		int count = _1.Count;
		int customSelectCountForActivePool = cardPoolInfo.Config.CustomSelectCountForActivePool;
		int num = cardPoolInfo._0024MKb();
		if (customSelectCountForActivePool > 0)
		{
			if (count != customSelectCountForActivePool && count != num)
			{
				_1 = 3616;
				return false;
			}
		}
		else if (count != num)
		{
			_1 = 3616;
			return false;
		}
		foreach (int item in _1)
		{
			if (!cardPoolInfo._0024mKb().Contains(item))
			{
				_1 = 3616;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024fRD(int _1, out int _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		if (configDataCardPoolInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024qCc(configDataCardPoolInfo, out _1))
		{
			return false;
		}
		CardPoolInfo cardPoolInfo = _0024QCc(_1);
		if (!cardPoolInfo._0024LKb())
		{
			_1 = 3615;
			return false;
		}
		if (!cardPoolInfo._0024nKb().Any())
		{
			_1 = 3613;
			return false;
		}
		if (cardPoolInfo._0024PKb() >= cardPoolInfo._0024qKb())
		{
			_1 = 3618;
			return false;
		}
		_1 = 0;
		return true;
	}

	public CardPoolInfo _0024QCc(int _1)
	{
		CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(_1);
		if (cardPoolInfo == null)
		{
			cardPoolInfo = new CardPoolInfo(_1);
			m_dcBase.AddCardPoolInfo(cardPoolInfo);
		}
		return cardPoolInfo;
	}

	protected int _0024rCc(int _1, int _1, int _1, string _1 = null)
	{
		BagItem bagItem = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_Item, _1);
		if (bagItem == null)
		{
			return 0;
		}
		int num = Math.Min(_1, bagItem.m_count);
		m_compBagBase._0024ocD(ItemType.ItemType_Item, _1, num, GameFunctionType.GameFunctionType_CharacterSelect, _1.ToString(), _1);
		return num;
	}

	protected void _0024RCc(int _1, bool _1, DateTime _1, SelectCardCostTypeResult _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		int num = (_1 ? 1 : 10);
		switch (_1.CostType)
		{
		case SelectCardCostType.DailyFirstFree:
			m_dcBase.AddDailySelectedPoolId(_1);
			break;
		case SelectCardCostType.ActivityFreeTen:
			_0024NLb._0024CDe(_1);
			break;
		case SelectCardCostType.SpecialTicket:
		{
			string text2 = _0024uCc(_1, _1);
			SpecialTicketInfo specialTicketInfo = configDataCardPoolInfo.SpecialTickets.FirstOrDefault((SpecialTicketInfo specialTicketInfo2) => specialTicketInfo2.Ticket == _1.SpecialTicketId);
			int num5 = ((specialTicketInfo == null || !specialTicketInfo.IsSingle) ? 1 : num);
			int num6 = _0024rCc(_1, _1.SpecialTicketId, num5, text2);
			if (num6 != num5)
			{
				_0024MPB("Deduct special ticket not match needCount={0} deductedCount={1}", num5, num6);
			}
			break;
		}
		case SelectCardCostType.BackFlowGiftFree:
			m_dcBase.AddBackFlowGiftUsedFreeTimes(_1.GiftId);
			break;
		case SelectCardCostType.MonthCardSingleSelectFree:
			m_dcBase.SetSelectTimesByMonthCardDailyFree(m_dcBase.GetSelectTimesByMonthCardDailyFree() + 1);
			break;
		default:
		{
			string text = _0024uCc(_1, _1);
			int num2 = _0024rCc(_1, configDataCardPoolInfo.Ticket, num, text);
			int num3 = num - num2;
			if (num3 > 0)
			{
				int num4 = -configDataCardPoolInfo.TicketPrice * num3;
				m_compBasicBase._0024FDD(CurrencyType.CurrencyType_Crystal, num4, GameFunctionType.GameFunctionType_CharacterSelect, _1.ToString(), _1: false, text);
			}
			break;
		}
		}
	}

	public SelectCardCostTypeResult _0024FRD(int _1, bool _1, DateTime _1)
	{
		SelectCardCostTypeResult selectCardCostTypeResult = new SelectCardCostTypeResult
		{
			CanSelect = true,
			IsSingle = _1
		};
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		if (configDataCardPoolInfo == null)
		{
			selectCardCostTypeResult.CanSelect = false;
			return selectCardCostTypeResult;
		}
		if (_1 && configDataCardPoolInfo.DailyFirstFree && !m_dcBase.GetDailySelectedPoolIds().Contains(_1))
		{
			selectCardCostTypeResult.CostType = SelectCardCostType.DailyFirstFree;
			return selectCardCostTypeResult;
		}
		if (_0024NLb._0024mTD(_1, _1, _1, out var _2))
		{
			selectCardCostTypeResult.CostType = SelectCardCostType.ActivityFreeTen;
			return selectCardCostTypeResult;
		}
		if (_0024VCc(_1, _1, _1, selectCardCostTypeResult, out _2))
		{
			return selectCardCostTypeResult;
		}
		if (_0024wCc(_1, selectCardCostTypeResult, out _2))
		{
			return selectCardCostTypeResult;
		}
		int num = (_1 ? 1 : 10);
		foreach (SpecialTicketInfo specialTicket in configDataCardPoolInfo.SpecialTickets)
		{
			if (specialTicket.IsSingle == _1 && m_compBagBase._0024ycD(ItemType.ItemType_Item, specialTicket.Ticket, 1))
			{
				selectCardCostTypeResult.CostType = SelectCardCostType.SpecialTicket;
				selectCardCostTypeResult.SpecialTicketId = specialTicket.Ticket;
				return selectCardCostTypeResult;
			}
		}
		if (!_1)
		{
			foreach (SpecialTicketInfo specialTicket2 in configDataCardPoolInfo.SpecialTickets)
			{
				if (specialTicket2.IsSingle && m_compBagBase._0024ycD(ItemType.ItemType_Item, specialTicket2.Ticket, num))
				{
					selectCardCostTypeResult.CostType = SelectCardCostType.SpecialTicket;
					selectCardCostTypeResult.SpecialTicketId = specialTicket2.Ticket;
					return selectCardCostTypeResult;
				}
			}
		}
		if (m_compBagBase._0024ycD(ItemType.ItemType_Item, configDataCardPoolInfo.Ticket, num))
		{
			selectCardCostTypeResult.CostType = SelectCardCostType.OnlyNormalTicket;
			return selectCardCostTypeResult;
		}
		int num2 = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_Item, configDataCardPoolInfo.Ticket)?.m_count ?? 0;
		int num3 = num - num2;
		if (m_compBasicBase._0024reD(CurrencyType.CurrencyType_Crystal, num3 * configDataCardPoolInfo.TicketPrice))
		{
			selectCardCostTypeResult.CostType = SelectCardCostType.NormalTicketAndCrystal;
			return selectCardCostTypeResult;
		}
		selectCardCostTypeResult.CanSelect = false;
		return selectCardCostTypeResult;
	}

	public bool _0024sCc(int _1, out int _1)
	{
		ConfigDataSelectTimesExchangeInfo configDataSelectTimesExchangeInfo = ConfigDataLoader.Instance.GetConfigDataSelectTimesExchangeInfo(_1);
		if (configDataSelectTimesExchangeInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (m_dcBase.GetExchangeRewardTimes(_1) >= configDataSelectTimesExchangeInfo.ExchangeTimes)
		{
			_1 = 3608;
			return false;
		}
		if (!_0024iRD(configDataSelectTimesExchangeInfo.CardPoolId))
		{
			_1 = 3604;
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
			_1 = 3605;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024GRD(int _1)
	{
		int exchangeRewardTimes = m_dcBase.GetExchangeRewardTimes(_1);
		m_dcBase.SetExchangeRewardTimes(_1, exchangeRewardTimes + 1);
		ConfigDataSelectTimesExchangeInfo configDataSelectTimesExchangeInfo = ConfigDataLoader.Instance.GetConfigDataSelectTimesExchangeInfo(_1);
		int num = 0;
		CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(configDataSelectTimesExchangeInfo.CardPoolId);
		if (cardPoolInfo != null)
		{
			num = cardPoolInfo.NoExchangeSelectTimesInCurOpen;
		}
		m_dcBase.SetNoExchangeSelectTimesInCurOpen(configDataSelectTimesExchangeInfo.CardPoolId, num - configDataSelectTimesExchangeInfo.NeedSelectTimes);
	}

	public DateTime _0024hRD(int _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		if (configDataCardPoolInfo == null)
		{
			return DateTime.MaxValue;
		}
		switch (configDataCardPoolInfo.PoolType)
		{
		case CardPoolType.CardPoolType_Omen:
			return _0024NLb._0024Pde(_1)?._0024FCe() ?? DateTime.MaxValue;
		case CardPoolType.CardPoolType_Activity:
		{
			CardPoolInfo cardPoolInfo2 = m_dcBase.GetCardPoolInfo(_1);
			if (_0024PCc(_1) && cardPoolInfo2 != null && cardPoolInfo2._0024NKb())
			{
				return DateTime.MaxValue;
			}
			return _0024NLb._0024FTD(OperationalActivityType.OperationalActivityType_SelectCard, (ILBOperationalActivityBase iLBOperationalActivityBase) => _0024SCc(iLBOperationalActivityBase, _1))?._0024FCe() ?? DateTime.MaxValue;
		}
		case CardPoolType.CardPoolType_Condition:
			return m_dcBase.GetCondCardPoolUnlockInfo(_1)?.StartTime ?? DateTime.MaxValue;
		case CardPoolType.CardPoolType_BackFlow:
			return _0024NLb._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow, (ILBOperationalActivityBase iLBOperationalActivityBase) => _0024tCc(iLBOperationalActivityBase, _1))?._0024FCe() ?? DateTime.MaxValue;
		case CardPoolType.CardPoolType_CustomActive:
		{
			ConfigDataCardPoolInfo sourcePoolConf = configDataCardPoolInfo.CustomActiveSourcePoolConfig;
			if (sourcePoolConf == null)
			{
				return DateTime.MaxValue;
			}
			CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(sourcePoolConf.ID);
			if (cardPoolInfo == null || !cardPoolInfo._0024NKb())
			{
				return DateTime.MaxValue;
			}
			return _0024NLb._0024FTD(OperationalActivityType.OperationalActivityType_SelectCard, (ILBOperationalActivityBase iLBOperationalActivityBase) => _0024SCc(iLBOperationalActivityBase, sourcePoolConf.ID))?._0024FCe() ?? DateTime.MaxValue;
		}
		default:
			return configDataCardPoolInfo.StartTime;
		}
	}

	public DateTime _0024HRD(int _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		if (configDataCardPoolInfo == null)
		{
			return DateTime.MinValue;
		}
		switch (configDataCardPoolInfo.PoolType)
		{
		case CardPoolType.CardPoolType_Omen:
			return _0024NLb._0024Pde(_1)?._0024gCe() ?? DateTime.MinValue;
		case CardPoolType.CardPoolType_Activity:
		{
			CardPoolInfo cardPoolInfo2 = m_dcBase.GetCardPoolInfo(_1);
			if (_0024PCc(_1) && cardPoolInfo2 != null && cardPoolInfo2._0024NKb())
			{
				return DateTime.MinValue;
			}
			return _0024NLb._0024FTD(OperationalActivityType.OperationalActivityType_SelectCard, (ILBOperationalActivityBase iLBOperationalActivityBase) => _0024SCc(iLBOperationalActivityBase, _1))?._0024gCe() ?? DateTime.MinValue;
		}
		case CardPoolType.CardPoolType_Condition:
			return m_dcBase.GetCondCardPoolUnlockInfo(_1)?.EndTime ?? DateTime.MinValue;
		case CardPoolType.CardPoolType_BackFlow:
			return _0024NLb._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow, (ILBOperationalActivityBase iLBOperationalActivityBase) => _0024tCc(iLBOperationalActivityBase, _1))?._0024gCe() ?? DateTime.MinValue;
		case CardPoolType.CardPoolType_CustomActive:
		{
			ConfigDataCardPoolInfo sourcePoolConf = configDataCardPoolInfo.CustomActiveSourcePoolConfig;
			if (sourcePoolConf == null)
			{
				return DateTime.MinValue;
			}
			CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(sourcePoolConf.ID);
			if (cardPoolInfo == null || !cardPoolInfo._0024NKb())
			{
				return DateTime.MinValue;
			}
			return _0024NLb._0024FTD(OperationalActivityType.OperationalActivityType_SelectCard, (ILBOperationalActivityBase iLBOperationalActivityBase) => _0024SCc(iLBOperationalActivityBase, sourcePoolConf.ID))?._0024gCe() ?? DateTime.MinValue;
		}
		default:
			return configDataCardPoolInfo.EndTime;
		}
	}

	private bool _0024SCc(ILBOperationalActivityBase _1, int _1)
	{
		int num = _1._0024dCe();
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(num);
		if (configDataOperationalActivityInfo == null)
		{
			return false;
		}
		if (configDataOperationalActivityInfo.OperationalActivityParms.Count <= 0)
		{
			return false;
		}
		return configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == _1;
	}

	private bool _0024tCc(ILBOperationalActivityBase _1, int _1)
	{
		int num = _1._0024dCe();
		if (ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(num) == null)
		{
			return false;
		}
		ConfigDataBackFlowActivity backFlowActivityInfo = ConfigDataLoader.Instance.GetBackFlowActivityInfo(num, BackFlowType.BackFlowType_SelectCardPool);
		if (backFlowActivityInfo == null)
		{
			return false;
		}
		if (backFlowActivityInfo.OperationalActivityParms.Count <= 0)
		{
			return false;
		}
		return backFlowActivityInfo.OperationalActivityParms.Exists((ActivityParam activityParam) => activityParam != null && activityParam.P1 == _1);
	}

	public bool _0024iRD(int _1)
	{
		DateTime dateTime = m_compBasicBase._0024Jpd();
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		if (configDataCardPoolInfo == null)
		{
			return false;
		}
		if (configDataCardPoolInfo.PoolType == CardPoolType.CardPoolType_Omen)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024NLb._0024Pde(_1);
			if (iLBOperationalActivityBase == null)
			{
				return false;
			}
			if (iLBOperationalActivityBase._0024lCe())
			{
				return false;
			}
			if (!iLBOperationalActivityBase._0024LCe())
			{
				return false;
			}
			if (dateTime <= iLBOperationalActivityBase._0024FCe())
			{
				return false;
			}
			if (dateTime >= iLBOperationalActivityBase._0024gCe())
			{
				return false;
			}
			return true;
		}
		if (dateTime >= _0024hRD(_1))
		{
			return dateTime <= _0024HRD(_1);
		}
		return false;
	}

	public CardPoolInfo _0024IRD(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1) == null)
		{
			return null;
		}
		return _0024QCc(_1);
	}

	public bool _0024jRD(int _1, bool _1, int _1, int _1, out int _1)
	{
		if (_1)
		{
			ConfigDataCardPoolExchangeNewInfo configDataCardPoolExchangeNewInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeNewInfo(_1);
			if (configDataCardPoolExchangeNewInfo == null)
			{
				_1 = 3101;
				return false;
			}
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(configDataCardPoolExchangeNewInfo.CardPoolId);
			if (configDataCardPoolInfo == null)
			{
				_1 = 3101;
				return false;
			}
			bool flag = false;
			List<ItemInfo> list = new List<ItemInfo>();
			if (_1 > 0)
			{
				flag = true;
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
				if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_CharacterFragment)
				{
					_1 = 3101;
					return false;
				}
				if (!configDataCardPoolExchangeNewInfo.ExchangeItemIds.Contains(_1))
				{
					_1 = 3628;
					return false;
				}
				if (configDataCardPoolInfo.IsCustom)
				{
					CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(configDataCardPoolInfo.ID);
					if (cardPoolInfo == null)
					{
						_1 = 3613;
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
								if (configDataCharacterBaseInfo != null && configDataCharacterBaseInfo.FragmentItem_ID == _1)
								{
									flag2 = true;
								}
							}
						}
					}
					if (!flag2)
					{
						_1 = 3628;
						return false;
					}
				}
				if (_1 <= 0)
				{
					_1 = -33;
					return false;
				}
				list.Add(new ItemInfo
				{
					ItemType = configDataItemInfo.ItemType,
					ItemId = configDataItemInfo.ID,
					Count = configDataCardPoolExchangeNewInfo.ItemNum
				});
			}
			if (_1 > 0)
			{
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
				if (configDataItemInfo2 == null || configDataItemInfo2.ItemType != ItemType.ItemType_CharacterFragment)
				{
					_1 = 3101;
					return false;
				}
				if (!configDataCardPoolExchangeNewInfo.ExchangeItemIds.Contains(_1))
				{
					_1 = 3628;
					return false;
				}
				if (_1 <= 0)
				{
					_1 = -33;
					return false;
				}
				if (configDataCardPoolInfo.IsCustom)
				{
					CardPoolInfo cardPoolInfo2 = m_dcBase.GetCardPoolInfo(configDataCardPoolInfo.ID);
					if (cardPoolInfo2 == null)
					{
						_1 = 3613;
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
								if (configDataCharacterBaseInfo2 != null && configDataCharacterBaseInfo2.FragmentItem_ID == _1)
								{
									flag3 = true;
								}
							}
						}
					}
					if (!flag3)
					{
						_1 = 3628;
						return false;
					}
				}
			}
			if (m_dcBase.GetNewExchangeItemTimes(configDataCardPoolExchangeNewInfo.ID, _1, _1) >= configDataCardPoolExchangeNewInfo.ExchangeTimes)
			{
				_1 = 3609;
				return false;
			}
			if (!m_compBagBase._0024ucD(configDataCardPoolExchangeNewInfo.OtherConsumeItems))
			{
				_1 = 3002;
				return false;
			}
			if (!m_compBagBase._0024ucD(list))
			{
				_1 = 3002;
				return false;
			}
			if (flag && configDataCardPoolExchangeNewInfo.IsStarFull)
			{
				if (!ConfigDataBagInfo.CharFragmentID2CharID.TryGetValue(_1, out var value))
				{
					_1 = 3017;
					return false;
				}
				IStaticActor staticActor = m_compCharacterBase._0024ahD(value);
				if (staticActor == null || !staticActor._0024dGd())
				{
					_1 = 3017;
					return false;
				}
			}
		}
		else
		{
			ConfigDataCardPoolExchangeInfo configDataCardPoolExchangeInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeInfo(_1);
			if (configDataCardPoolExchangeInfo == null)
			{
				_1 = 3101;
				return false;
			}
			if (m_dcBase.GetExchangeItemTimes(_1) >= configDataCardPoolExchangeInfo.ExchangeTimes)
			{
				_1 = 3609;
				return false;
			}
			if (!m_compBagBase._0024ucD(configDataCardPoolExchangeInfo.BeforeExchangeItems))
			{
				_1 = 3002;
				return false;
			}
			if (!m_compConditionBase._0024kkD(configDataCardPoolExchangeInfo.ExchangeCondList, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public int _0024JRD(int _1)
	{
		return m_dcBase.GetExchangeItemTimes(_1);
	}

	public int _0024kRD(int _1, int _1, int _1)
	{
		return m_dcBase.GetNewExchangeItemTimes(_1, _1, _1);
	}

	public void _0024KRD(int _1)
	{
		foreach (ItemInfo beforeExchangeItem in ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeInfo(_1).BeforeExchangeItems)
		{
			m_compBagBase._0024qcD(beforeExchangeItem, GameFunctionType.GameFunctionType_CardPoolExchange, _1.ToString());
		}
		int exchangeItemTimes = m_dcBase.GetExchangeItemTimes(_1);
		m_dcBase.SetExchangeItemTimes(_1, exchangeItemTimes + 1);
	}

	public void _0024lRD(int _1, int _1, int _1)
	{
		ConfigDataCardPoolExchangeNewInfo configDataCardPoolExchangeNewInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolExchangeNewInfo(_1);
		if (_1 > 0)
		{
			ItemInfo itemInfo = new ItemInfo
			{
				ItemType = ItemType.ItemType_CharacterFragment,
				ItemId = _1,
				Count = configDataCardPoolExchangeNewInfo.ItemNum
			};
			m_compBagBase._0024qcD(itemInfo, GameFunctionType.GameFunctionType_CardPoolExchange, _1.ToString());
		}
		if (configDataCardPoolExchangeNewInfo.OtherConsumeItems.Count > 0)
		{
			m_compBagBase._0024rcD(configDataCardPoolExchangeNewInfo.OtherConsumeItems, GameFunctionType.GameFunctionType_CardPoolExchange, _1.ToString());
		}
		int newExchangeItemTimes = m_dcBase.GetNewExchangeItemTimes(configDataCardPoolExchangeNewInfo.ID, _1, _1);
		m_dcBase.SetNewExchangeItemTimes(configDataCardPoolExchangeNewInfo.ID, _1, _1, newExchangeItemTimes + 1);
	}

	public bool _0024LRD(int _1, out int _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		if (configDataCardPoolInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!configDataCardPoolInfo.NeedManualUnlock)
		{
			_1 = 3624;
			return false;
		}
		if (m_dcBase.GetCondCardPoolUnlockInfo(_1) != null)
		{
			_1 = 3625;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataCardPoolInfo.UnLockCondition, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024TCc(int _1)
	{
		ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		DateTime startTime = m_compBasicBase._0024Jpd();
		m_dcBase.SetCondCardPoolUnlockInfo(_1, new CondCardPoolUnlockInfo
		{
			StartTime = startTime,
			EndTime = startTime.AddDays(configDataCardPoolInfo.Duration)
		});
	}

	protected string _0024uCc(int _1, SelectCardCostTypeResult _1)
	{
		Dictionary<string, object> dictionary = null;
		CardPoolInfo cardPoolInfo = _0024IRD(_1);
		if (cardPoolInfo != null && cardPoolInfo._0024LKb())
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, object>();
			}
			dictionary.Add("heros", cardPoolInfo.CustomCardIds);
		}
		if (_1 != null)
		{
			int num = 0;
			if (_1.CostType == SelectCardCostType.DailyFirstFree)
			{
				num = 1;
			}
			else if (_1.CostType == SelectCardCostType.ActivityFreeTen && _1.IsSingle)
			{
				num = 2;
			}
			else if (_1.CostType == SelectCardCostType.MonthCardSingleSelectFree)
			{
				num = 2;
			}
			else if (_1.CostType == SelectCardCostType.ActivityFreeTen && !_1.IsSingle)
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

	protected virtual void _0024Bfe(int _1, bool _1, List<int> _1, DateTime _1, SelectCardCostTypeResult _1)
	{
		m_dcBase.IncreaseCardPoolSelectedTimes(_1, _1);
		m_dcBase.SetLastSelectTime(_1, m_compBasicBase._0024Jpd());
		_0024RCc(_1, _1, _1, _1);
		ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(_1);
		int num = (_1 ? 1 : 10);
		EnumableGameEvent enumableGameEvent = new EnumableGameEvent(GameEventIdDefine.SelectCard, _1, _1 ? 1 : 0, num, 0, 0, 0, _1);
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(enumableGameEvent);
	}

	protected void _0024UCc(int _1, IReadOnlyList<int> _1)
	{
		m_dcBase.SetCustomCardIds(_1, _1);
		CardPoolInfo cardPoolInfo = m_dcBase.GetCardPoolInfo(_1);
		if (!_0024PCc(_1) || !cardPoolInfo._0024NKb())
		{
			return;
		}
		foreach (int item in cardPoolInfo.Config.CustomActivePool)
		{
			_0024QCc(item);
			m_dcBase.SetCustomCardIds(item, _1);
		}
	}

	protected void _0024vCc(int _1)
	{
		m_dcBase.CustomReset(_1);
		if (!_0024PCc(_1))
		{
			return;
		}
		foreach (int item in m_dcBase.GetCardPoolInfo(_1).Config.CustomActivePool)
		{
			_0024QCc(item);
			m_dcBase.CustomReset(item);
		}
	}

	public bool _0024gRD(int _1)
	{
		return m_dcBase.GetDailySelectedPoolIds().Contains(_1);
	}

	public void _0024cfe(int _1)
	{
		m_dcBase.GMReset(_1);
	}

	public void _0024Cfe(int _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.ActivityType != OperationalActivityType.OperationalActivityType_BackFlow)
		{
			return;
		}
		ConfigDataBackFlowActivity backFlowActivityInfo = ConfigDataLoader.Instance.GetBackFlowActivityInfo(_1, BackFlowType.BackFlowType_SelectCardPool);
		if (backFlowActivityInfo == null)
		{
			return;
		}
		foreach (ActivityParam operationalActivityParm in backFlowActivityInfo.OperationalActivityParms)
		{
			m_dcBase.ResetBackFlowCardPool(operationalActivityParm.P1);
			_0024lPB("TryResetBackFlowCardPool ActivityId={0} CardPoolId={1}", _1, operationalActivityParm.P1);
		}
	}

	public void _0024dfe(int _1, int _1)
	{
		m_dcBase.SetNoExchangeSelectTimesInCurOpen(_1, _1);
	}

	protected bool _0024VCc(int _1, bool _1, DateTime _1, SelectCardCostTypeResult _1, out int _1)
	{
		if (_0024NLb._0024ITD())
		{
			_1 = 6924;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024NLb._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null || iLBOperationalActivityBase._0024iCe(_1))
		{
			_1 = 6924;
			return false;
		}
		ConfigDataBackFlowActivity backFlowActivityInfo = ConfigDataLoader.Instance.GetBackFlowActivityInfo(iLBOperationalActivityBase._0024dCe(), BackFlowType.BackFlowType_SelectCardGift);
		if (backFlowActivityInfo == null)
		{
			_1 = 6924;
			return false;
		}
		foreach (ActivityParam operationalActivityParm in backFlowActivityInfo.OperationalActivityParms)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(operationalActivityParm.P1);
			ConfigDataBackFlowCardPoolGiftItemInfo configDataBackFlowCardPoolGiftItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowCardPoolGiftItemInfo(configDataGiftStoreItemInfo.GiftParams1);
			if (configDataBackFlowCardPoolGiftItemInfo == null || configDataBackFlowCardPoolGiftItemInfo.IsSingleSelect != _1 || !configDataBackFlowCardPoolGiftItemInfo.CardPoolIdList.Contains(_1))
			{
				continue;
			}
			GiftStoreItem giftStoreItem = m_compGiftStoreBase._0024TTD(configDataGiftStoreItemInfo.ID);
			if (giftStoreItem == null)
			{
				continue;
			}
			DateTime dateTime = UnnaturalTimeCalculator._0024RMb(giftStoreItem.BoughtTime).AddDays(configDataBackFlowCardPoolGiftItemInfo.DurationDays);
			if (!(_1 >= dateTime))
			{
				Dictionary<int, int> backFlowGiftId2UsedFreeTimes = m_dcBase.GetBackFlowGiftId2UsedFreeTimes();
				int num = (backFlowGiftId2UsedFreeTimes.ContainsKey(configDataGiftStoreItemInfo.ID) ? backFlowGiftId2UsedFreeTimes.get_Item(configDataGiftStoreItemInfo.ID) : 0);
				if (num < configDataBackFlowCardPoolGiftItemInfo.DailyFreeTimes)
				{
					_1.CanSelect = true;
					_1.CostType = SelectCardCostType.BackFlowGiftFree;
					_1.LeftFreeTimes = configDataBackFlowCardPoolGiftItemInfo.DailyFreeTimes - num;
					_1.GiftId = configDataGiftStoreItemInfo.ID;
					_1 = 0;
					return true;
				}
			}
		}
		_1 = 3623;
		return false;
	}

	protected bool _0024wCc(bool _1, SelectCardCostTypeResult _1, out int _1)
	{
		if (!_1)
		{
			_1 = 3626;
			return false;
		}
		int num = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_DailyFreeSingleSelectCard);
		if (num <= 0)
		{
			_1 = 3627;
			return false;
		}
		if (m_dcBase.GetSelectTimesByMonthCardDailyFree() >= num)
		{
			_1 = 3627;
			return false;
		}
		_1.CanSelect = true;
		_1.CostType = SelectCardCostType.MonthCardSingleSelectFree;
		_1 = 0;
		return true;
	}

	private void _0024WCc()
	{
		foreach (KeyValuePair<int, ConfigDataCardPoolInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCardPoolInfo())
		{
			ConfigDataCardPoolInfo value = item.Value;
			if (value.PoolType == CardPoolType.CardPoolType_Condition && !value.NeedManualUnlock && m_dcBase.GetCondCardPoolUnlockInfo(value.ID) == null && m_compConditionBase._0024kkD(value.UnLockCondition, out var _))
			{
				DateTime startTime = m_compBasicBase._0024Jpd();
				m_dcBase.SetCondCardPoolUnlockInfo(value.ID, new CondCardPoolUnlockInfo
				{
					StartTime = startTime,
					EndTime = startTime.AddDays(value.Duration)
				});
			}
		}
	}
}
