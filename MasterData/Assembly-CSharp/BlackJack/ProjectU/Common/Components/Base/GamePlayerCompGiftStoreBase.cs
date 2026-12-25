using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompGiftStoreBase : GamePlayerCompBase, IGamePlayerCompGiftStoreBase, IGamePlayerComp, IGamePlayerGiftStoreBase, IGameEventPipeListener
{
	private IGiftStoreDataContainerBase _0024IMb;

	private IGamePlayerCompBasicCtxBase _0024jMb;

	private IGamePlayerCompResourceBase _0024JMb;

	private IGamePlayerCompBattlePassBase _0024kMb;

	private IGamePlayerCompPrestigeBase _0024KMb;

	private IGamePlayerCompWorldMapBase _0024lMb;

	private IGamePlayerCompHomeBase _0024LMb;

	private IGamePlayerCompOperationalActivityBase _0024mMb;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	private IGamePlayerCompFundBase _0024MMb;

	private IGamePlayerCompMissionBase _0024nMb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected GamePlayerCompGiftStoreBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "GiftStore";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024IMb = _0024NrB()._0024qrd();
		_0024jMb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024JMb = _0024NrB()._0024aQD<IGamePlayerCompResourceBase>("Resource");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024kMb = _0024NrB()._0024aQD<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024mMb = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024MMb = _0024NrB()._0024aQD<IGamePlayerCompFundBase>("Fund");
		_0024KMb = _0024NrB()._0024aQD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024lMb = _0024NrB()._0024aQD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024LMb = _0024NrB()._0024aQD<IGamePlayerCompHomeBase>("Home");
		_0024nMb = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compEventPipeBase._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024jMb.EventOnDailyRefresh += () =>
		{
			DateTime p = _0024jMb._0024PUd();
			_0024EYB(p);
			_0024fYB(p);
		};
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.BattlePassStart,
			GameEventIdDefine.FundIdChanged
		};
	}

	public void OnEvent(GameEvent p1)
	{
		if (GameEventIdDefine.BattlePassStart == p1.m_eventId)
		{
			_0024FYB(p1 as GameEventDefault);
		}
		else if (GameEventIdDefine.FundIdChanged == p1.m_eventId)
		{
			_0024gYB(p1 as GameEventDefault);
		}
	}

	public GiftStoreItem _0024nae(int p1)
	{
		return _0024IMb._0024cbE(p1);
	}

	public int _0024oae(int p1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
		if (configDataGiftStoreItemInfo == null)
		{
			return 0;
		}
		int giftParams = configDataGiftStoreItemInfo.GiftParams1;
		return _0024JMb._0024cme(giftParams);
	}

	private bool _0024AYB(ConfigDataGiftStoreItemInfo p1)
	{
		bool result = true;
		switch (p1.StoreItemUnlockType)
		{
		case StoreItemUnlockType.StoreItemUnlockType_None:
			result = false;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
			result = (int)_0024KMb._0024KyD((DistrictType)p1.StoreItemUnlockParam1) < p1.StoreItemUnlockParam2;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
			result = _0024jMb._0024wjD() < p1.StoreItemUnlockParam1;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
			result = !_0024lMb._0024fXD(p1.StoreItemUnlockParam1);
			break;
		case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
		{
			IHomeBuilding homeBuilding = _0024LMb._0024Bce<IHomeBuilding>(p1.StoreItemUnlockParam1);
			if (homeBuilding != null)
			{
				result = homeBuilding.GetLevel() < p1.StoreItemUnlockParam2;
			}
			break;
		}
		case StoreItemUnlockType.StoreItemUnlockType_NewPlayer:
		{
			int storeItemUnlockParam = p1.StoreItemUnlockParam1;
			DateTime dateTime = _0024jMb._0024FJD(_0024jMb._0024eJD()).AddDays(storeItemUnlockParam);
			result = _0024jMb._0024PUd() >= dateTime;
			break;
		}
		}
		return result;
	}

	protected bool _0024bYB(ConfigDataGiftStoreItemInfo p1)
	{
		bool result = false;
		switch (p1.StoreItemShowType)
		{
		case StoreItemShowType.StoreItemShowType_None:
			result = true;
			break;
		case StoreItemShowType.StoreItemShowType_PrestigeLevel:
			result = (int)_0024KMb._0024KyD((DistrictType)p1.StoreItemShowParam1) >= p1.StoreItemShowParam2;
			break;
		case StoreItemShowType.StoreItemShowType_PlayerLevel:
			result = _0024jMb._0024wjD() >= p1.StoreItemShowParam1;
			break;
		case StoreItemShowType.StoreItemShowType_WayPointEvent:
			result = _0024lMb._0024fXD(p1.StoreItemShowParam1);
			break;
		case StoreItemShowType.StoreItemShowType_BuildingLevel:
		{
			IHomeBuilding homeBuilding = _0024LMb._0024Bce<IHomeBuilding>(p1.StoreItemShowParam1);
			if (homeBuilding != null)
			{
				result = homeBuilding.GetLevel() >= p1.StoreItemShowParam2;
			}
			break;
		}
		case StoreItemShowType.StoreItemShowType_NewPlayer:
		{
			int storeItemShowParam = p1.StoreItemShowParam1;
			DateTime dateTime = _0024jMb._0024FJD(_0024jMb._0024eJD()).AddDays(storeItemShowParam);
			result = _0024jMb._0024PUd() < dateTime;
			break;
		}
		case StoreItemShowType.StoreItemShowType_BackFlowOfflineDays:
			if (!_0024mMb._0024cae() && _0024mMb._0024WZD(OperationalActivityType.OperationalActivityType_BackFlow, ActivtyOpenLimitFlag.InOperation) is ILBBackFlowOperationalActivityBase iLBBackFlowOperationalActivityBase)
			{
				int offlineDays = iLBBackFlowOperationalActivityBase._0024uJe().OfflineDays;
				result = p1.StoreItemShowParam1 <= offlineDays && offlineDays < p1.StoreItemShowParam2;
			}
			break;
		}
		return result;
	}

	public virtual bool _0024Nae(int p1, out int p2)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
		if (configDataGiftStoreItemInfo == null)
		{
			p2 = 7102;
			return false;
		}
		if (_0024AYB(configDataGiftStoreItemInfo))
		{
			p2 = 7115;
			return false;
		}
		if (!_0024bYB(configDataGiftStoreItemInfo))
		{
			p2 = 5001;
			return false;
		}
		if (_0024jMb._0024wjD() < configDataGiftStoreItemInfo.PlayerBuyMinLevel)
		{
			p2 = 7103;
			return false;
		}
		DateTime dateTime = _0024jMb._0024PUd();
		if (!_0024GYB(configDataGiftStoreItemInfo.ShowStartDateTime, configDataGiftStoreItemInfo.ShowEndDateTime, dateTime))
		{
			p2 = 7107;
			return false;
		}
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			int giftParams = configDataGiftStoreItemInfo.GiftParams1;
			if (_0024JMb._0024cme(giftParams) >= configDataGiftStoreItemInfo.Count)
			{
				p2 = 7108;
				return false;
			}
		}
		else
		{
			GiftStoreItem giftStoreItem = _0024nae(p1);
			if (configDataGiftStoreItemInfo.SubGroup != 0)
			{
				if (giftStoreItem != null && giftStoreItem.NextRefreshTime > dateTime && configDataGiftStoreItemInfo.Count != 0 && configDataGiftStoreItemInfo.Count <= giftStoreItem.BoughtNum)
				{
					p2 = 7106;
					return false;
				}
				GiftStoreItem giftStoreItem2 = _0024IMb._0024cbE(configDataGiftStoreItemInfo.SubGroup);
				if (giftStoreItem2 != null && giftStoreItem2.NextRefreshTime > dateTime && giftStoreItem2.BoughtNum > 0)
				{
					p2 = 7109;
					return false;
				}
			}
			else if (configDataGiftStoreItemInfo.Group != 0)
			{
				if (giftStoreItem != null && giftStoreItem.NextRefreshTime > dateTime && configDataGiftStoreItemInfo.Count != 0 && configDataGiftStoreItemInfo.Count <= giftStoreItem.BoughtNum)
				{
					p2 = 7109;
					return false;
				}
				GiftStoreItem giftStoreItem3 = _0024IMb._0024cbE(configDataGiftStoreItemInfo.Group);
				if (giftStoreItem3 != null && giftStoreItem3.NextRefreshTime > dateTime && giftStoreItem3.BoughtNum > 0)
				{
					p2 = 7110;
					return false;
				}
			}
			else if (giftStoreItem != null && giftStoreItem.NextRefreshTime > dateTime && configDataGiftStoreItemInfo.Count != 0 && configDataGiftStoreItemInfo.Count <= giftStoreItem.BoughtNum)
			{
				p2 = 7104;
				return false;
			}
			if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BattlePass)
			{
				if (!_0024cYB(configDataGiftStoreItemInfo, out p2))
				{
					return false;
				}
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Fund && !_0024BYB(configDataGiftStoreItemInfo, out p2))
			{
				return false;
			}
			if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_RechargeSign)
			{
				if (!_0024CYB(configDataGiftStoreItemInfo, out p2))
				{
					return false;
				}
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_NoviceLevelMission && !_0024dYB(configDataGiftStoreItemInfo, out p2))
			{
				return false;
			}
			if ((configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BackFlow || configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BackFlowCardPool) && !_0024DYB(configDataGiftStoreItemInfo, out p2))
			{
				return false;
			}
			if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_LinearActivity && !_0024eYB(configDataGiftStoreItemInfo, out p2))
			{
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public bool _0024pae(int p1, out int p2)
	{
		if (!_0024Nae(p1, out p2))
		{
			return false;
		}
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(configDataGiftStoreItemInfo.GiftParams1);
			if (configDataMonthCardInfo == null)
			{
				p2 = 7401;
				return false;
			}
			if (configDataMonthCardInfo.NeedItems.Count == 0)
			{
				p2 = 7123;
				return false;
			}
			foreach (ItemInfo needItem in configDataMonthCardInfo.NeedItems)
			{
				if (!m_compBagBase._0024YiD(needItem.ItemType, needItem.ItemId, needItem.Count))
				{
					p2 = 5002;
					return false;
				}
			}
			return true;
		}
		p2 = 7123;
		return false;
	}

	private bool _0024BYB(ConfigDataGiftStoreItemInfo p1, out int p2)
	{
		FundInfo fundInfo = _0024MMb._0024fVD();
		if (fundInfo.Id <= 0)
		{
			p2 = 7114;
			return false;
		}
		ConfigDataFundInfo configDataFundInfo = ConfigDataLoader.Instance.GetConfigDataFundInfo(fundInfo.Id);
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024mMb._0024XZD(configDataFundInfo.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 7114;
			return false;
		}
		DateTime dateTime = _0024jMb._0024PUd();
		if (dateTime < iLBOperationalActivityBase._0024Gke() || dateTime > iLBOperationalActivityBase._0024hke())
		{
			p2 = 7114;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected virtual void _0024jhe()
	{
		DateTime p = _0024jMb._0024PUd();
		_0024EYB(p);
		_0024fYB(p);
	}

	protected bool _0024cYB(ConfigDataGiftStoreItemInfo p1, out int p2)
	{
		int num = _0024kMb._0024PKD();
		if (num == 0)
		{
			p2 = 7111;
			return false;
		}
		DateTime dateTime = _0024jMb._0024PUd();
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(num);
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024mMb._0024XZD(configDataBattlePassInfo.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 7111;
			return false;
		}
		if (dateTime < iLBOperationalActivityBase._0024gke() || dateTime > iLBOperationalActivityBase._0024Hke())
		{
			p2 = 7111;
			return false;
		}
		if (p1.GiftParams1 != 0 && _0024IMb._0024cbE(p1.GiftParams1) == null)
		{
			p2 = 7112;
			return false;
		}
		if (p1.GiftParams2 != 0 && _0024IMb._0024cbE(p1.GiftParams2) != null)
		{
			p2 = 7113;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected bool _0024CYB(ConfigDataGiftStoreItemInfo p1, out int p2)
	{
		if (p1.GiftType != GiftType.GiftType_RechargeSign)
		{
			p2 = int.MinValue;
			return false;
		}
		DateTime p3 = _0024jMb._0024PUd();
		if (!(_0024mMb._0024zZD(OperationalActivityType.OperationalActivityType_RechargeSign) is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase))
		{
			p2 = 6906;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024ike(p3))
		{
			p2 = 6907;
			return false;
		}
		if (lBRechargeSignOperationalActivityBase._0024Tke(p1.GiftParams1))
		{
			p2 = 7120;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected bool _0024dYB(ConfigDataGiftStoreItemInfo p1, out int p2)
	{
		return _0024nMb._0024QyD(out p2);
	}

	protected bool _0024DYB(ConfigDataGiftStoreItemInfo p1, out int p2)
	{
		if (p1.GiftType != GiftType.GiftType_BackFlow && p1.GiftType != GiftType.GiftType_BackFlowCardPool)
		{
			p2 = int.MinValue;
			return false;
		}
		if (_0024mMb._0024cae())
		{
			p2 = 6924;
			return false;
		}
		DateTime dateTime = _0024jMb._0024PUd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024mMb._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6906;
			return false;
		}
		if (!iLBOperationalActivityBase._0024ike(dateTime))
		{
			p2 = 6907;
			return false;
		}
		if (p1.GiftType == GiftType.GiftType_BackFlow)
		{
			ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024Ckb(iLBOperationalActivityBase._0024eke(), BackFlowType.BackFlowType_Gift);
			if (configDataBackFlowActivity == null)
			{
				p2 = 13203;
				return false;
			}
			if (configDataBackFlowActivity.OperationalActivityParms.All((ActivityParam activityParam) => activityParam.P1 != p1.ID))
			{
				p2 = 13204;
				return false;
			}
		}
		if (p1.GiftType == GiftType.GiftType_BackFlowCardPool)
		{
			ConfigDataBackFlowActivity backFlowActivityInfo = ConfigDataLoader.Instance.GetBackFlowActivityInfo(iLBOperationalActivityBase._0024eke(), BackFlowType.BackFlowType_SelectCardGift);
			if (backFlowActivityInfo == null)
			{
				p2 = -111;
				return false;
			}
			if (!backFlowActivityInfo.OperationalActivityParms.Exists((ActivityParam activityParam) => activityParam.P1 == p1.ID))
			{
				p2 = -111;
				return false;
			}
			ConfigDataBackFlowCardPoolGiftItemInfo configDataBackFlowCardPoolGiftItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowCardPoolGiftItemInfo(p1.GiftParams1);
			DateTime dateTime2 = UnnaturalTimeCalculator._0024bNb(iLBOperationalActivityBase._0024Gke()).AddDays(configDataBackFlowCardPoolGiftItemInfo.LimitDays);
			if (dateTime >= dateTime2)
			{
				p2 = 7107;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	protected bool _0024eYB(ConfigDataGiftStoreItemInfo p1, out int p2)
	{
		if (p1.GiftType != GiftType.GiftType_LinearActivity)
		{
			p2 = int.MinValue;
			return false;
		}
		DateTime p3 = _0024jMb._0024PUd();
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024mMb._0024VZD(OperationalActivityType.OperationalActivityType_LinearGift);
		ILBLinearGiftOperationalActivityBase iLBLinearGiftOperationalActivityBase = null;
		LinearGiftItem linearGiftItem = null;
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (item is LBLinearGiftOperationalActivityBase lBLinearGiftOperationalActivityBase)
			{
				LinearGiftItem linearGiftItem2 = lBLinearGiftOperationalActivityBase._0024ske().Find((LinearGiftItem linearGiftItem3) => linearGiftItem3.GiftId == p1.ID);
				if (linearGiftItem2 != null)
				{
					iLBLinearGiftOperationalActivityBase = lBLinearGiftOperationalActivityBase;
					linearGiftItem = linearGiftItem2;
					break;
				}
			}
		}
		if (iLBLinearGiftOperationalActivityBase == null)
		{
			p2 = 6906;
			return false;
		}
		if (!iLBLinearGiftOperationalActivityBase._0024ike(p3))
		{
			p2 = 6907;
			return false;
		}
		if (!linearGiftItem.IsUnlocked)
		{
			p2 = 7112;
			return false;
		}
		p2 = 0;
		return true;
	}

	private void _0024EYB(DateTime p1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (GiftStoreItem item in _0024IMb._0024bbE())
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo == null)
			{
				hashSet.Add(item.Id);
			}
			else if (configDataGiftStoreItemInfo.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_DiscontinuousFixedTime && item.NextRefreshTime <= p1)
			{
				hashSet.Add(item.Id);
			}
		}
		if (hashSet.Count > 0)
		{
			_0024IMb._0024dbE(hashSet);
		}
	}

	private void _0024fYB(DateTime p1)
	{
		foreach (GiftStoreItem item in _0024IMb._0024bbE())
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo != null && !(item.NextRefreshTime > p1))
			{
				DateTime p2 = StoreItemRefreshHelper._0024UDb(configDataGiftStoreItemInfo.StoreItemRefreshType, configDataGiftStoreItemInfo.StoreItemRefreshParam, p1, item.NextRefreshTime.Ticks);
				_0024IMb._0024CbE(item.Id, p2);
			}
		}
	}

	private void _0024FYB(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		IEnumerable<GiftStoreItem> enumerable = _0024IMb._0024bbE();
		List<int> list = new List<int>();
		foreach (GiftStoreItem item in enumerable)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo == null)
			{
				_0024OrB("GamePlayerCompGiftStore::OnNewBattlePassSeasonStart invalid conf, itemId:{0}", item.Id);
				list.Add(item.Id);
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BattlePass)
			{
				_0024OrB("GamePlayerCompGiftStore::OnNewBattlePassSeasonStart is old season item, itemId:{0},userId:{1},currSeasonId:{2}", configDataGiftStoreItemInfo.ID, _0024jMb._0024qkD(), p2);
				list.Add(item.Id);
			}
		}
		_0024IMb._0024dbE(list);
	}

	private void _0024gYB(GameEventDefault p1)
	{
		int p2 = p1.m_p1;
		IEnumerable<GiftStoreItem> enumerable = _0024IMb._0024bbE();
		List<int> list = new List<int>();
		foreach (GiftStoreItem item in enumerable)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo == null)
			{
				_0024OrB("GamePlayerCompGiftStore::OnFundSeasonStart invalid conf, itemId:{0}", item.Id);
				list.Add(item.Id);
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Fund)
			{
				_0024OrB("GamePlayerCompGiftStore::OnFundSeasonStart is old season item, itemId:{0},userId:{1},currSeasonId:{2}", configDataGiftStoreItemInfo.ID, _0024jMb._0024qkD(), p2);
				list.Add(item.Id);
			}
		}
		_0024IMb._0024dbE(list);
	}

	protected bool _0024GYB(DateTime p1, DateTime p2, DateTime p3)
	{
		if (p3 < p1 || p3 >= p2)
		{
			return false;
		}
		return true;
	}

	public void _0024Oae(int p1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1);
		if (configDataOperationalActivityInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		switch (configDataOperationalActivityInfo.ActivityType)
		{
		default:
			return;
		case OperationalActivityType.OperationalActivityType_BackFlow:
			foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity())
			{
				ConfigDataBackFlowActivity value = item.Value;
				if (value.BackFlowID != p1 || (value.ActivityType != BackFlowType.BackFlowType_Gift && value.ActivityType != BackFlowType.BackFlowType_SelectCardGift))
				{
					continue;
				}
				foreach (ActivityParam operationalActivityParm in value.OperationalActivityParms)
				{
					list.Add(operationalActivityParm.P1);
				}
			}
			break;
		case OperationalActivityType.OperationalActivityType_RechargeSign:
			foreach (ActivityParam operationalActivityParm2 in configDataOperationalActivityInfo.OperationalActivityParms)
			{
				if (operationalActivityParm2.P2 == 4)
				{
					list.Add(operationalActivityParm2.P1);
				}
			}
			break;
		}
		_0024IMb._0024dbE(list);
	}

	protected void _0024hYB(int p1)
	{
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.BuyItemFromGiftStore, p1));
	}
}
