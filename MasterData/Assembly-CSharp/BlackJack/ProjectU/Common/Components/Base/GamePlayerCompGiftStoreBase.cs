using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompGiftStoreBase : GamePlayerCompBase, IGamePlayerCompGiftStoreBase, IGamePlayerComp, IGamePlayerGiftStoreBase, IGameEventPipeListener
{
	private IGiftStoreDataContainerBase _0024Jkb;

	private IGamePlayerCompBasicCtxBase _0024kkb;

	private IGamePlayerCompResourceBase _0024Kkb;

	private IGamePlayerCompBattlePassBase _0024lkb;

	private IGamePlayerCompPrestigeBase _0024Lkb;

	private IGamePlayerCompWorldMapBase _0024mkb;

	private IGamePlayerCompHomeBase _0024Mkb;

	private IGamePlayerCompOperationalActivityBase _0024nkb;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	private IGamePlayerCompFundBase _0024Nkb;

	private IGamePlayerCompMissionBase _0024okb;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected GamePlayerCompGiftStoreBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		_0024Jkb = _0024kPB()._0024lLd();
		_0024kkb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024Kkb = _0024kPB()._0024ikD<IGamePlayerCompResourceBase>("Resource");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024lkb = _0024kPB()._0024ikD<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024nkb = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024Nkb = _0024kPB()._0024ikD<IGamePlayerCompFundBase>("Fund");
		_0024Lkb = _0024kPB()._0024ikD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024mkb = _0024kPB()._0024ikD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024Mkb = _0024kPB()._0024ikD<IGamePlayerCompHomeBase>("Home");
		_0024okb = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compEventPipeBase._0024ZMD(this);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024kkb.EventOnDailyRefresh += () =>
		{
			DateTime dateTime = _0024kkb._0024Jpd();
			_0024tWB(dateTime);
			_0024TWB(dateTime);
		};
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.BattlePassStart,
			GameEventIdDefine.FundIdChanged
		};
	}

	public void OnEvent(GameEvent _1)
	{
		if (GameEventIdDefine.BattlePassStart == _1.m_eventId)
		{
			_0024uWB(_1 as GameEventDefault);
		}
		else if (GameEventIdDefine.FundIdChanged == _1.m_eventId)
		{
			_0024UWB(_1 as GameEventDefault);
		}
	}

	public GiftStoreItem _0024TTD(int _1)
	{
		return _0024Jkb._0024tte(_1);
	}

	public int _0024UTD(int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo == null)
		{
			return 0;
		}
		int giftParams = configDataGiftStoreItemInfo.GiftParams1;
		return _0024Kkb._0024bEe(giftParams);
	}

	private bool _0024pWB(ConfigDataGiftStoreItemInfo _1)
	{
		bool result = true;
		switch (_1.StoreItemUnlockType)
		{
		case StoreItemUnlockType.StoreItemUnlockType_None:
			result = false;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
			result = (int)_0024Lkb._0024rRD((DistrictType)_1.StoreItemUnlockParam1) < _1.StoreItemUnlockParam2;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
			result = _0024kkb._0024VdD() < _1.StoreItemUnlockParam1;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
			result = !_0024mkb._0024LrD(_1.StoreItemUnlockParam1);
			break;
		case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
		{
			IHomeBuilding homeBuilding = _0024Mkb._0024iVD<IHomeBuilding>(_1.StoreItemUnlockParam1);
			if (homeBuilding != null)
			{
				result = homeBuilding.GetLevel() < _1.StoreItemUnlockParam2;
			}
			break;
		}
		case StoreItemUnlockType.StoreItemUnlockType_NewPlayer:
		{
			int storeItemUnlockParam = _1.StoreItemUnlockParam1;
			DateTime dateTime = _0024kkb._0024fDD(_0024kkb._0024DDD()).AddDays(storeItemUnlockParam);
			result = _0024kkb._0024Jpd() >= dateTime;
			break;
		}
		}
		return result;
	}

	protected bool _0024PWB(ConfigDataGiftStoreItemInfo _1)
	{
		bool result = false;
		switch (_1.StoreItemShowType)
		{
		case StoreItemShowType.StoreItemShowType_None:
			result = true;
			break;
		case StoreItemShowType.StoreItemShowType_PrestigeLevel:
			result = (int)_0024Lkb._0024rRD((DistrictType)_1.StoreItemShowParam1) >= _1.StoreItemShowParam2;
			break;
		case StoreItemShowType.StoreItemShowType_PlayerLevel:
			result = _0024kkb._0024VdD() >= _1.StoreItemShowParam1;
			break;
		case StoreItemShowType.StoreItemShowType_WayPointEvent:
			result = _0024mkb._0024LrD(_1.StoreItemShowParam1);
			break;
		case StoreItemShowType.StoreItemShowType_BuildingLevel:
		{
			IHomeBuilding homeBuilding = _0024Mkb._0024iVD<IHomeBuilding>(_1.StoreItemShowParam1);
			if (homeBuilding != null)
			{
				result = homeBuilding.GetLevel() >= _1.StoreItemShowParam2;
			}
			break;
		}
		case StoreItemShowType.StoreItemShowType_NewPlayer:
		{
			int storeItemShowParam = _1.StoreItemShowParam1;
			DateTime dateTime = _0024kkb._0024fDD(_0024kkb._0024DDD()).AddDays(storeItemShowParam);
			result = _0024kkb._0024Jpd() < dateTime;
			break;
		}
		case StoreItemShowType.StoreItemShowType_BackFlowOfflineDays:
			if (!_0024nkb._0024ITD() && _0024nkb._0024dTD(OperationalActivityType.OperationalActivityType_BackFlow, ActivtyOpenLimitFlag.InOperation) is ILBBackFlowOperationalActivityBase iLBBackFlowOperationalActivityBase)
			{
				int offlineDays = iLBBackFlowOperationalActivityBase._0024tce().OfflineDays;
				result = _1.StoreItemShowParam1 <= offlineDays && offlineDays < _1.StoreItemShowParam2;
			}
			break;
		}
		return result;
	}

	public virtual bool _0024uTD(int _1, out int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo == null)
		{
			_1 = 7102;
			return false;
		}
		if (_0024pWB(configDataGiftStoreItemInfo))
		{
			_1 = 7115;
			return false;
		}
		if (!_0024PWB(configDataGiftStoreItemInfo))
		{
			_1 = 5001;
			return false;
		}
		if (_0024kkb._0024VdD() < configDataGiftStoreItemInfo.PlayerBuyMinLevel)
		{
			_1 = 7103;
			return false;
		}
		DateTime dateTime = _0024kkb._0024Jpd();
		if (!_0024vWB(configDataGiftStoreItemInfo.ShowStartDateTime, configDataGiftStoreItemInfo.ShowEndDateTime, dateTime))
		{
			_1 = 7107;
			return false;
		}
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			int giftParams = configDataGiftStoreItemInfo.GiftParams1;
			if (_0024Kkb._0024bEe(giftParams) >= configDataGiftStoreItemInfo.Count)
			{
				_1 = 7108;
				return false;
			}
		}
		else
		{
			GiftStoreItem giftStoreItem = _0024TTD(_1);
			if (configDataGiftStoreItemInfo.SubGroup != 0)
			{
				if (giftStoreItem != null && giftStoreItem.NextRefreshTime > dateTime && configDataGiftStoreItemInfo.Count != 0 && configDataGiftStoreItemInfo.Count <= giftStoreItem.BoughtNum)
				{
					_1 = 7106;
					return false;
				}
				GiftStoreItem giftStoreItem2 = _0024Jkb._0024tte(configDataGiftStoreItemInfo.SubGroup);
				if (giftStoreItem2 != null && giftStoreItem2.NextRefreshTime > dateTime && giftStoreItem2.BoughtNum > 0)
				{
					_1 = 7109;
					return false;
				}
			}
			else if (configDataGiftStoreItemInfo.Group != 0)
			{
				if (giftStoreItem != null && giftStoreItem.NextRefreshTime > dateTime && configDataGiftStoreItemInfo.Count != 0 && configDataGiftStoreItemInfo.Count <= giftStoreItem.BoughtNum)
				{
					_1 = 7109;
					return false;
				}
				GiftStoreItem giftStoreItem3 = _0024Jkb._0024tte(configDataGiftStoreItemInfo.Group);
				if (giftStoreItem3 != null && giftStoreItem3.NextRefreshTime > dateTime && giftStoreItem3.BoughtNum > 0)
				{
					_1 = 7110;
					return false;
				}
			}
			else if (giftStoreItem != null && giftStoreItem.NextRefreshTime > dateTime && configDataGiftStoreItemInfo.Count != 0 && configDataGiftStoreItemInfo.Count <= giftStoreItem.BoughtNum)
			{
				_1 = 7104;
				return false;
			}
			if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BattlePass)
			{
				if (!_0024QWB(configDataGiftStoreItemInfo, out _1))
				{
					return false;
				}
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Fund && !_0024qWB(configDataGiftStoreItemInfo, out _1))
			{
				return false;
			}
			if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_RechargeSign)
			{
				if (!_0024rWB(configDataGiftStoreItemInfo, out _1))
				{
					return false;
				}
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_NoviceLevelMission && !_0024RWB(configDataGiftStoreItemInfo, out _1))
			{
				return false;
			}
			if ((configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BackFlow || configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BackFlowCardPool) && !_0024sWB(configDataGiftStoreItemInfo, out _1))
			{
				return false;
			}
			if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_LinearActivity && !_0024SWB(configDataGiftStoreItemInfo, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024VTD(int _1, out int _1)
	{
		if (!_0024uTD(_1, out _1))
		{
			return false;
		}
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(configDataGiftStoreItemInfo.GiftParams1);
			if (configDataMonthCardInfo == null)
			{
				_1 = 7401;
				return false;
			}
			if (configDataMonthCardInfo.NeedItems.Count == 0)
			{
				_1 = 7123;
				return false;
			}
			foreach (ItemInfo needItem in configDataMonthCardInfo.NeedItems)
			{
				if (!m_compBagBase._0024ycD(needItem.ItemType, needItem.ItemId, needItem.Count))
				{
					_1 = 5002;
					return false;
				}
			}
			return true;
		}
		_1 = 7123;
		return false;
	}

	private bool _0024qWB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		FundInfo fundInfo = _0024Nkb._0024npD();
		if (fundInfo.Id <= 0)
		{
			_1 = 7114;
			return false;
		}
		ConfigDataFundInfo configDataFundInfo = ConfigDataLoader.Instance.GetConfigDataFundInfo(fundInfo.Id);
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024nkb._0024eTD(configDataFundInfo.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 7114;
			return false;
		}
		DateTime dateTime = _0024kkb._0024Jpd();
		if (dateTime < iLBOperationalActivityBase._0024FCe() || dateTime > iLBOperationalActivityBase._0024gCe())
		{
			_1 = 7114;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual void _0024Bae()
	{
		DateTime dateTime = _0024kkb._0024Jpd();
		_0024tWB(dateTime);
		_0024TWB(dateTime);
	}

	protected bool _0024QWB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		int num = _0024lkb._0024pED();
		if (num == 0)
		{
			_1 = 7111;
			return false;
		}
		DateTime dateTime = _0024kkb._0024Jpd();
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(num);
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024nkb._0024eTD(configDataBattlePassInfo.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 7111;
			return false;
		}
		if (dateTime < iLBOperationalActivityBase._0024fCe() || dateTime > iLBOperationalActivityBase._0024GCe())
		{
			_1 = 7111;
			return false;
		}
		if (_1.GiftParams1 != 0 && _0024Jkb._0024tte(_1.GiftParams1) == null)
		{
			_1 = 7112;
			return false;
		}
		if (_1.GiftParams2 != 0 && _0024Jkb._0024tte(_1.GiftParams2) != null)
		{
			_1 = 7113;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024rWB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		if (_1.GiftType != GiftType.GiftType_RechargeSign)
		{
			_1 = int.MinValue;
			return false;
		}
		DateTime dateTime = _0024kkb._0024Jpd();
		if (!(_0024nkb._0024FTD(OperationalActivityType.OperationalActivityType_RechargeSign) is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase))
		{
			_1 = 6906;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024hCe(dateTime))
		{
			_1 = 6907;
			return false;
		}
		if (lBRechargeSignOperationalActivityBase._0024SCe(_1.GiftParams1))
		{
			_1 = 7120;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024RWB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		return _0024okb._0024xRD(out _1);
	}

	protected bool _0024sWB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		if (_1.GiftType != GiftType.GiftType_BackFlow && _1.GiftType != GiftType.GiftType_BackFlowCardPool)
		{
			_1 = int.MinValue;
			return false;
		}
		if (_0024nkb._0024ITD())
		{
			_1 = 6924;
			return false;
		}
		DateTime dateTime = _0024kkb._0024Jpd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024nkb._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		if (!iLBOperationalActivityBase._0024hCe(dateTime))
		{
			_1 = 6907;
			return false;
		}
		if (_1.GiftType == GiftType.GiftType_BackFlow)
		{
			ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024tjb(iLBOperationalActivityBase._0024dCe(), BackFlowType.BackFlowType_Gift);
			if (configDataBackFlowActivity == null)
			{
				_1 = 13203;
				return false;
			}
			if (configDataBackFlowActivity.OperationalActivityParms.All((ActivityParam activityParam) => activityParam.P1 != _1.ID))
			{
				_1 = 13204;
				return false;
			}
		}
		if (_1.GiftType == GiftType.GiftType_BackFlowCardPool)
		{
			ConfigDataBackFlowActivity backFlowActivityInfo = ConfigDataLoader.Instance.GetBackFlowActivityInfo(iLBOperationalActivityBase._0024dCe(), BackFlowType.BackFlowType_SelectCardGift);
			if (backFlowActivityInfo == null)
			{
				_1 = -111;
				return false;
			}
			if (!backFlowActivityInfo.OperationalActivityParms.Exists((ActivityParam activityParam) => activityParam.P1 == _1.ID))
			{
				_1 = -111;
				return false;
			}
			ConfigDataBackFlowCardPoolGiftItemInfo configDataBackFlowCardPoolGiftItemInfo = ConfigDataLoader.Instance.GetConfigDataBackFlowCardPoolGiftItemInfo(_1.GiftParams1);
			DateTime dateTime2 = UnnaturalTimeCalculator._0024RMb(iLBOperationalActivityBase._0024FCe()).AddDays(configDataBackFlowCardPoolGiftItemInfo.LimitDays);
			if (dateTime >= dateTime2)
			{
				_1 = 7107;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024SWB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		if (_1.GiftType != GiftType.GiftType_LinearActivity)
		{
			_1 = int.MinValue;
			return false;
		}
		DateTime dateTime = _0024kkb._0024Jpd();
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024nkb._0024cTD(OperationalActivityType.OperationalActivityType_LinearGift);
		ILBLinearGiftOperationalActivityBase iLBLinearGiftOperationalActivityBase = null;
		LinearGiftItem linearGiftItem = null;
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (item is LBLinearGiftOperationalActivityBase lBLinearGiftOperationalActivityBase)
			{
				LinearGiftItem linearGiftItem2 = lBLinearGiftOperationalActivityBase._0024rCe().Find((LinearGiftItem linearGiftItem3) => linearGiftItem3.GiftId == _1.ID);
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
			_1 = 6906;
			return false;
		}
		if (!iLBLinearGiftOperationalActivityBase._0024hCe(dateTime))
		{
			_1 = 6907;
			return false;
		}
		if (!linearGiftItem.IsUnlocked)
		{
			_1 = 7112;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024tWB(DateTime _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (GiftStoreItem item in _0024Jkb._0024ste())
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo == null)
			{
				hashSet.Add(item.Id);
			}
			else if (configDataGiftStoreItemInfo.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_DiscontinuousFixedTime && item.NextRefreshTime <= _1)
			{
				hashSet.Add(item.Id);
			}
		}
		if (hashSet.Count > 0)
		{
			_0024Jkb._0024ute(hashSet);
		}
	}

	private void _0024TWB(DateTime _1)
	{
		foreach (GiftStoreItem item in _0024Jkb._0024ste())
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo != null && !(item.NextRefreshTime > _1))
			{
				DateTime dateTime = StoreItemRefreshHelper._0024Ndb(configDataGiftStoreItemInfo.StoreItemRefreshType, configDataGiftStoreItemInfo.StoreItemRefreshParam, _1, item.NextRefreshTime.Ticks);
				_0024Jkb._0024Tte(item.Id, dateTime);
			}
		}
	}

	private void _0024uWB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		IEnumerable<GiftStoreItem> enumerable = _0024Jkb._0024ste();
		List<int> list = new List<int>();
		foreach (GiftStoreItem item in enumerable)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo == null)
			{
				_0024lPB("GamePlayerCompGiftStore::OnNewBattlePassSeasonStart invalid conf, itemId:{0}", item.Id);
				list.Add(item.Id);
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BattlePass)
			{
				_0024lPB("GamePlayerCompGiftStore::OnNewBattlePassSeasonStart is old season item, itemId:{0},userId:{1},currSeasonId:{2}", configDataGiftStoreItemInfo.ID, _0024kkb._0024PeD(), p);
				list.Add(item.Id);
			}
		}
		_0024Jkb._0024ute(list);
	}

	private void _0024UWB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		IEnumerable<GiftStoreItem> enumerable = _0024Jkb._0024ste();
		List<int> list = new List<int>();
		foreach (GiftStoreItem item in enumerable)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo == null)
			{
				_0024lPB("GamePlayerCompGiftStore::OnFundSeasonStart invalid conf, itemId:{0}", item.Id);
				list.Add(item.Id);
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Fund)
			{
				_0024lPB("GamePlayerCompGiftStore::OnFundSeasonStart is old season item, itemId:{0},userId:{1},currSeasonId:{2}", configDataGiftStoreItemInfo.ID, _0024kkb._0024PeD(), p);
				list.Add(item.Id);
			}
		}
		_0024Jkb._0024ute(list);
	}

	protected bool _0024vWB(DateTime _1, DateTime _1, DateTime _1)
	{
		if (_1 < _1 || _1 >= _1)
		{
			return false;
		}
		return true;
	}

	public void _0024vTD(int _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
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
				if (value.BackFlowID != _1 || (value.ActivityType != BackFlowType.BackFlowType_Gift && value.ActivityType != BackFlowType.BackFlowType_SelectCardGift))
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
		_0024Jkb._0024ute(list);
	}

	protected void _0024VWB(int _1)
	{
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.BuyItemFromGiftStore, _1));
	}
}
