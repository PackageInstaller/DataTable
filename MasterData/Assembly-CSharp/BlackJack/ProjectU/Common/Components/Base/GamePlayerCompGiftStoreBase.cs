using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompGiftStoreBase : GamePlayerCompBase, IGamePlayerCompGiftStoreBase, IGamePlayerComp, IGamePlayerGiftStoreBase, IGameEventPipeListener
{
	private IGiftStoreDataContainerBase _0024lmb;

	private IGamePlayerCompBasicCtxBase _0024Lmb;

	private IGamePlayerCompResourceBase _0024mmb;

	private IGamePlayerCompBattlePassBase _0024Mmb;

	private IGamePlayerCompPrestigeBase _0024nmb;

	private IGamePlayerCompWorldMapBase _0024Nmb;

	private IGamePlayerCompHomeBase _0024omb;

	private IGamePlayerCompOperationalActivityBase _0024Omb;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	private IGamePlayerCompFundBase _0024pmb;

	private IGamePlayerCompMissionBase _0024Pmb;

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
		_0024lmb = _0024fQB()._0024oqd();
		_0024Lmb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024mmb = _0024fQB()._0024ypD<IGamePlayerCompResourceBase>("Resource");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Mmb = _0024fQB()._0024ypD<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024Omb = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024pmb = _0024fQB()._0024ypD<IGamePlayerCompFundBase>("Fund");
		_0024nmb = _0024fQB()._0024ypD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024Nmb = _0024fQB()._0024ypD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024omb = _0024fQB()._0024ypD<IGamePlayerCompHomeBase>("Home");
		_0024Pmb = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compEventPipeBase._0024PsD(this);
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024Lmb.EventOnDailyRefresh += () =>
		{
			DateTime dateTime = _0024Lmb._0024NTd();
			_0024tXB(dateTime);
			_0024TXB(dateTime);
		};
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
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
			_0024uXB(_1 as GameEventDefault);
		}
		else if (GameEventIdDefine.FundIdChanged == _1.m_eventId)
		{
			_0024UXB(_1 as GameEventDefault);
		}
	}

	public GiftStoreItem _0024lzD(int _1)
	{
		return _0024lmb._0024nZe(_1);
	}

	public int _0024mzD(int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo == null)
		{
			return 0;
		}
		int giftParams = configDataGiftStoreItemInfo.GiftParams1;
		return _0024mmb._0024nKe(giftParams);
	}

	private bool _0024pXB(ConfigDataGiftStoreItemInfo _1)
	{
		bool result = true;
		switch (_1.StoreItemUnlockType)
		{
		case StoreItemUnlockType.StoreItemUnlockType_None:
			result = false;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
			result = (int)_0024nmb._0024IxD((DistrictType)_1.StoreItemUnlockParam1) < _1.StoreItemUnlockParam2;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
			result = _0024Lmb._0024uiD() < _1.StoreItemUnlockParam1;
			break;
		case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
			result = !_0024Nmb._0024dWD(_1.StoreItemUnlockParam1);
			break;
		case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
		{
			IHomeBuilding homeBuilding = _0024omb._0024ZAe<IHomeBuilding>(_1.StoreItemUnlockParam1);
			if (homeBuilding != null)
			{
				result = homeBuilding.GetLevel() < _1.StoreItemUnlockParam2;
			}
			break;
		}
		case StoreItemUnlockType.StoreItemUnlockType_NewPlayer:
		{
			int storeItemUnlockParam = _1.StoreItemUnlockParam1;
			DateTime dateTime = _0024Lmb._0024DID(_0024Lmb._0024cID()).AddDays(storeItemUnlockParam);
			result = _0024Lmb._0024NTd() >= dateTime;
			break;
		}
		}
		return result;
	}

	protected bool _0024PXB(ConfigDataGiftStoreItemInfo _1)
	{
		bool result = false;
		switch (_1.StoreItemShowType)
		{
		case StoreItemShowType.StoreItemShowType_None:
			result = true;
			break;
		case StoreItemShowType.StoreItemShowType_PrestigeLevel:
			result = (int)_0024nmb._0024IxD((DistrictType)_1.StoreItemShowParam1) >= _1.StoreItemShowParam2;
			break;
		case StoreItemShowType.StoreItemShowType_PlayerLevel:
			result = _0024Lmb._0024uiD() >= _1.StoreItemShowParam1;
			break;
		case StoreItemShowType.StoreItemShowType_WayPointEvent:
			result = _0024Nmb._0024dWD(_1.StoreItemShowParam1);
			break;
		case StoreItemShowType.StoreItemShowType_BuildingLevel:
		{
			IHomeBuilding homeBuilding = _0024omb._0024ZAe<IHomeBuilding>(_1.StoreItemShowParam1);
			if (homeBuilding != null)
			{
				result = homeBuilding.GetLevel() >= _1.StoreItemShowParam2;
			}
			break;
		}
		case StoreItemShowType.StoreItemShowType_NewPlayer:
		{
			int storeItemShowParam = _1.StoreItemShowParam1;
			DateTime dateTime = _0024Lmb._0024DID(_0024Lmb._0024cID()).AddDays(storeItemShowParam);
			result = _0024Lmb._0024NTd() < dateTime;
			break;
		}
		case StoreItemShowType.StoreItemShowType_BackFlowOfflineDays:
			if (!_0024Omb._0024azD() && _0024Omb._0024UYD(OperationalActivityType.OperationalActivityType_BackFlow, ActivtyOpenLimitFlag.InOperation) is ILBBackFlowOperationalActivityBase iLBBackFlowOperationalActivityBase)
			{
				int offlineDays = iLBBackFlowOperationalActivityBase._0024fIe().OfflineDays;
				result = _1.StoreItemShowParam1 <= offlineDays && offlineDays < _1.StoreItemShowParam2;
			}
			break;
		}
		return result;
	}

	public virtual bool _0024LzD(int _1, out int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo == null)
		{
			_1 = 7102;
			return false;
		}
		if (_0024pXB(configDataGiftStoreItemInfo))
		{
			_1 = 7115;
			return false;
		}
		if (!_0024PXB(configDataGiftStoreItemInfo))
		{
			_1 = 5001;
			return false;
		}
		if (_0024Lmb._0024uiD() < configDataGiftStoreItemInfo.PlayerBuyMinLevel)
		{
			_1 = 7103;
			return false;
		}
		DateTime dateTime = _0024Lmb._0024NTd();
		if (!_0024vXB(configDataGiftStoreItemInfo.ShowStartDateTime, configDataGiftStoreItemInfo.ShowEndDateTime, dateTime))
		{
			_1 = 7107;
			return false;
		}
		if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_MonthCard)
		{
			int giftParams = configDataGiftStoreItemInfo.GiftParams1;
			if (_0024mmb._0024nKe(giftParams) >= configDataGiftStoreItemInfo.Count)
			{
				_1 = 7108;
				return false;
			}
		}
		else
		{
			GiftStoreItem giftStoreItem = _0024lzD(_1);
			if (configDataGiftStoreItemInfo.SubGroup != 0)
			{
				if (giftStoreItem != null && giftStoreItem.NextRefreshTime > dateTime && configDataGiftStoreItemInfo.Count != 0 && configDataGiftStoreItemInfo.Count <= giftStoreItem.BoughtNum)
				{
					_1 = 7106;
					return false;
				}
				GiftStoreItem giftStoreItem2 = _0024lmb._0024nZe(configDataGiftStoreItemInfo.SubGroup);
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
				GiftStoreItem giftStoreItem3 = _0024lmb._0024nZe(configDataGiftStoreItemInfo.Group);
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
				if (!_0024QXB(configDataGiftStoreItemInfo, out _1))
				{
					return false;
				}
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Fund && !_0024qXB(configDataGiftStoreItemInfo, out _1))
			{
				return false;
			}
			if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_RechargeSign)
			{
				if (!_0024rXB(configDataGiftStoreItemInfo, out _1))
				{
					return false;
				}
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_NoviceLevelMission && !_0024RXB(configDataGiftStoreItemInfo, out _1))
			{
				return false;
			}
			if ((configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BackFlow || configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BackFlowCardPool) && !_0024sXB(configDataGiftStoreItemInfo, out _1))
			{
				return false;
			}
			if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_LinearActivity && !_0024SXB(configDataGiftStoreItemInfo, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024nzD(int _1, out int _1)
	{
		if (!_0024LzD(_1, out _1))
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
				if (!m_compBagBase._0024WhD(needItem.ItemType, needItem.ItemId, needItem.Count))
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

	private bool _0024qXB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		FundInfo fundInfo = _0024pmb._0024dUD();
		if (fundInfo.Id <= 0)
		{
			_1 = 7114;
			return false;
		}
		ConfigDataFundInfo configDataFundInfo = ConfigDataLoader.Instance.GetConfigDataFundInfo(fundInfo.Id);
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024Omb._0024VYD(configDataFundInfo.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 7114;
			return false;
		}
		DateTime dateTime = _0024Lmb._0024NTd();
		if (dateTime < iLBOperationalActivityBase._0024RIe() || dateTime > iLBOperationalActivityBase._0024sIe())
		{
			_1 = 7114;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual void _0024YFe()
	{
		DateTime dateTime = _0024Lmb._0024NTd();
		_0024tXB(dateTime);
		_0024TXB(dateTime);
	}

	protected bool _0024QXB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		int num = _0024Mmb._0024NJD();
		if (num == 0)
		{
			_1 = 7111;
			return false;
		}
		DateTime dateTime = _0024Lmb._0024NTd();
		ConfigDataBattlePassInfo configDataBattlePassInfo = ConfigDataLoader.Instance.GetConfigDataBattlePassInfo(num);
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024Omb._0024VYD(configDataBattlePassInfo.ActivityId);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 7111;
			return false;
		}
		if (dateTime < iLBOperationalActivityBase._0024rIe() || dateTime > iLBOperationalActivityBase._0024SIe())
		{
			_1 = 7111;
			return false;
		}
		if (_1.GiftParams1 != 0 && _0024lmb._0024nZe(_1.GiftParams1) == null)
		{
			_1 = 7112;
			return false;
		}
		if (_1.GiftParams2 != 0 && _0024lmb._0024nZe(_1.GiftParams2) != null)
		{
			_1 = 7113;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024rXB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		if (_1.GiftType != GiftType.GiftType_RechargeSign)
		{
			_1 = int.MinValue;
			return false;
		}
		DateTime dateTime = _0024Lmb._0024NTd();
		if (!(_0024Omb._0024xYD(OperationalActivityType.OperationalActivityType_RechargeSign) is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase))
		{
			_1 = 6906;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024tIe(dateTime))
		{
			_1 = 6907;
			return false;
		}
		if (lBRechargeSignOperationalActivityBase._0024Eje(_1.GiftParams1))
		{
			_1 = 7120;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024RXB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		return _0024Pmb._0024OxD(out _1);
	}

	protected bool _0024sXB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		if (_1.GiftType != GiftType.GiftType_BackFlow && _1.GiftType != GiftType.GiftType_BackFlowCardPool)
		{
			_1 = int.MinValue;
			return false;
		}
		if (_0024Omb._0024azD())
		{
			_1 = 6924;
			return false;
		}
		DateTime dateTime = _0024Lmb._0024NTd();
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024Omb._0024xYD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		if (!iLBOperationalActivityBase._0024tIe(dateTime))
		{
			_1 = 6907;
			return false;
		}
		if (_1.GiftType == GiftType.GiftType_BackFlow)
		{
			ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024Wjb(iLBOperationalActivityBase._0024pIe(), BackFlowType.BackFlowType_Gift);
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
			ConfigDataBackFlowActivity backFlowActivityInfo = ConfigDataLoader.Instance.GetBackFlowActivityInfo(iLBOperationalActivityBase._0024pIe(), BackFlowType.BackFlowType_SelectCardGift);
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
			DateTime dateTime2 = UnnaturalTimeCalculator._0024vMb(iLBOperationalActivityBase._0024RIe()).AddDays(configDataBackFlowCardPoolGiftItemInfo.LimitDays);
			if (dateTime >= dateTime2)
			{
				_1 = 7107;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024SXB(ConfigDataGiftStoreItemInfo _1, out int _1)
	{
		if (_1.GiftType != GiftType.GiftType_LinearActivity)
		{
			_1 = int.MinValue;
			return false;
		}
		DateTime dateTime = _0024Lmb._0024NTd();
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024Omb._0024TYD(OperationalActivityType.OperationalActivityType_LinearGift);
		ILBLinearGiftOperationalActivityBase iLBLinearGiftOperationalActivityBase = null;
		LinearGiftItem linearGiftItem = null;
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (item is LBLinearGiftOperationalActivityBase lBLinearGiftOperationalActivityBase)
			{
				LinearGiftItem linearGiftItem2 = lBLinearGiftOperationalActivityBase._0024dje().Find((LinearGiftItem linearGiftItem3) => linearGiftItem3.GiftId == _1.ID);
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
		if (!iLBLinearGiftOperationalActivityBase._0024tIe(dateTime))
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

	private void _0024tXB(DateTime _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (GiftStoreItem item in _0024lmb._0024mZe())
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
			_0024lmb._0024oZe(hashSet);
		}
	}

	private void _0024TXB(DateTime _1)
	{
		foreach (GiftStoreItem item in _0024lmb._0024mZe())
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo != null && !(item.NextRefreshTime > _1))
			{
				DateTime dateTime = StoreItemRefreshHelper._0024pdb(configDataGiftStoreItemInfo.StoreItemRefreshType, configDataGiftStoreItemInfo.StoreItemRefreshParam, _1, item.NextRefreshTime.Ticks);
				_0024lmb._0024NZe(item.Id, dateTime);
			}
		}
	}

	private void _0024uXB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		IEnumerable<GiftStoreItem> enumerable = _0024lmb._0024mZe();
		List<int> list = new List<int>();
		foreach (GiftStoreItem item in enumerable)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo == null)
			{
				_0024gQB("GamePlayerCompGiftStore::OnNewBattlePassSeasonStart invalid conf, itemId:{0}", item.Id);
				list.Add(item.Id);
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_BattlePass)
			{
				_0024gQB("GamePlayerCompGiftStore::OnNewBattlePassSeasonStart is old season item, itemId:{0},userId:{1},currSeasonId:{2}", configDataGiftStoreItemInfo.ID, _0024Lmb._0024ojD(), p);
				list.Add(item.Id);
			}
		}
		_0024lmb._0024oZe(list);
	}

	private void _0024UXB(GameEventDefault _1)
	{
		int p = _1.m_p1;
		IEnumerable<GiftStoreItem> enumerable = _0024lmb._0024mZe();
		List<int> list = new List<int>();
		foreach (GiftStoreItem item in enumerable)
		{
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(item.Id);
			if (configDataGiftStoreItemInfo == null)
			{
				_0024gQB("GamePlayerCompGiftStore::OnFundSeasonStart invalid conf, itemId:{0}", item.Id);
				list.Add(item.Id);
			}
			else if (configDataGiftStoreItemInfo.GiftType == GiftType.GiftType_Fund)
			{
				_0024gQB("GamePlayerCompGiftStore::OnFundSeasonStart is old season item, itemId:{0},userId:{1},currSeasonId:{2}", configDataGiftStoreItemInfo.ID, _0024Lmb._0024ojD(), p);
				list.Add(item.Id);
			}
		}
		_0024lmb._0024oZe(list);
	}

	protected bool _0024vXB(DateTime _1, DateTime _1, DateTime _1)
	{
		if (_1 < _1 || _1 >= _1)
		{
			return false;
		}
		return true;
	}

	public void _0024MzD(int _1)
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
		_0024lmb._0024oZe(list);
	}

	protected void _0024VXB(int _1)
	{
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.BuyItemFromGiftStore, _1));
	}
}
