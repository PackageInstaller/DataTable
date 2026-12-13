using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompExchangeStoreBase : GamePlayerCompBase, IGamePlayerCompExchangeStoreBase, IGamePlayerComp, IGamePlayerExchangeStoreBase, IGameEventPipeListener
{
	private IGamePlayerCompBagBase _0024Cib;

	private IGamePlayerCompBasicCtxBase _0024dib;

	private IGamePlayerCompPrestigeBase _0024Dib;

	private IGamePlayerCompWorldMapBase _0024eib;

	private IGamePlayerCompPeakArenaBase _0024Eib;

	private IGamePlayerCompHomeBase _0024fib;

	private IGamePlayerCompRiftBase _0024Fib;

	private IGamePlayerCompSecretsDailyCopyBase _0024gib;

	private IGamePlayerCompEventPipeBase _0024Gib;

	private IGamePlayerCompOperationalActivityBase _0024hib;

	private IGamePlayerCompDataStatisticsBase _0024Hib;

	private IGamePlayerCompFuncOpenBase _0024iib;

	private IGamePlayerCompConditionBase _0024Iib;

	private IExchangeStoreDataContainerBase _0024jib;

	protected GamePlayerCompExchangeStoreBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "ExchangeStore";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Cib = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		_0024dib = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024eib = _0024kPB()._0024ikD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024Dib = _0024kPB()._0024ikD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024Gib = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024hib = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024Eib = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024iib = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024fib = _0024kPB()._0024ikD<IGamePlayerCompHomeBase>("Home");
		_0024Fib = _0024kPB()._0024ikD<IGamePlayerCompRiftBase>("Rift");
		_0024gib = _0024kPB()._0024ikD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		_0024Hib = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024Iib = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		_0024jib = _0024kPB()._0024NLd();
		_0024Gib._0024ZMD(this);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024eRB();
		_0024fRB();
		return true;
	}

	public bool _0024CnD(int _1, int _1, int _1, out ExchangeStoreItem _1, out int _1)
	{
		_1 = null;
		if (_0024Cib._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		ExchangeStore exchangeStore = _0024jib._0024wre(_1);
		if (exchangeStore == null)
		{
			_1 = 5000;
			return false;
		}
		if (exchangeStore.Conf.Disable)
		{
			_1 = 5014;
			return false;
		}
		if (exchangeStore.Conf.ActivityID != 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024hib._0024eTD(exchangeStore.Conf.ActivityID);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024JCe(_0024dib._0024Jpd()))
			{
				_1 = 5010;
				return false;
			}
		}
		if (ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_OmnipotentExchangeStoreID) == _1 && !_0024iib._0024lpD(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, out _1))
		{
			return false;
		}
		_1 = exchangeStore._0024thb(_1);
		if (_1 == null)
		{
			_1 = 5001;
			return false;
		}
		ItemType itemType = _1._0024Fhb().ItemType;
		if (itemType == ItemType.ItemType_Soul && _0024Cib._0024scD(BagType.BagType_Soul))
		{
			_1 = 3015;
			return false;
		}
		if (itemType == ItemType.ItemType_EnchantmentScroll && _0024Cib._0024scD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3018;
			return false;
		}
		int num = _0024dib._0024VdD();
		if (!_1._0024rhb(num, _1, out _1))
		{
			return false;
		}
		foreach (ItemInfo item in _1._0024ghb())
		{
			if (!_0024Cib._0024ycD(item.ItemType, item.ItemId, item.Count * _1))
			{
				_1 = 5603;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024dnD(int _1, Dictionary<int, int> _1, out Dictionary<int, ItemInfo> _1, out Dictionary<int, ItemInfo> _1, out int _1)
	{
		_1 = new Dictionary<int, ItemInfo>();
		_1 = new Dictionary<int, ItemInfo>();
		if (_0024Cib._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		ExchangeStore exchangeStore = _0024jib._0024wre(_1);
		if (exchangeStore == null)
		{
			_1 = 5000;
			return false;
		}
		if (exchangeStore.Conf.Disable)
		{
			_1 = 5014;
			return false;
		}
		if (exchangeStore.Conf.ActivityID != 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024hib._0024eTD(exchangeStore.Conf.ActivityID);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024JCe(_0024dib._0024Jpd()))
			{
				_1 = 5010;
				return false;
			}
		}
		if (ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_OmnipotentExchangeStoreID) == _1 && !_0024iib._0024lpD(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, out _1))
		{
			return false;
		}
		int num = _0024dib._0024VdD();
		foreach (KeyValuePair<int, int> item in _1)
		{
			ExchangeStoreItem exchangeStoreItem = exchangeStore._0024thb(item.Key);
			if (exchangeStoreItem == null)
			{
				_1 = 5001;
				return false;
			}
			ItemType itemType = exchangeStoreItem._0024Fhb().ItemType;
			if (itemType == ItemType.ItemType_Soul && _0024Cib._0024scD(BagType.BagType_Soul))
			{
				_1 = 3015;
				return false;
			}
			if (itemType == ItemType.ItemType_EnchantmentScroll && _0024Cib._0024scD(BagType.BagType_EnchantmentScroll))
			{
				_1 = 3018;
				return false;
			}
			if (!exchangeStoreItem._0024rhb(num, item.Value, out _1))
			{
				return false;
			}
			foreach (ItemInfo item2 in exchangeStoreItem._0024ghb())
			{
				if (_1.ContainsKey(item2.ItemId))
				{
					_1.get_Item(item2.ItemId).Count += item2.Count * item.Value;
				}
				else
				{
					_1.set_Item(item2.ItemId, item2 * item.Value);
				}
			}
			ItemInfo itemInfo = exchangeStoreItem._0024Fhb();
			if (_1.ContainsKey(itemInfo.ItemId))
			{
				_1.get_Item(itemInfo.ItemId).Count += itemInfo.Count * item.Value;
			}
			else
			{
				_1.set_Item(itemInfo.ItemId, itemInfo * item.Value);
			}
		}
		foreach (KeyValuePair<int, ItemInfo> item3 in _1)
		{
			if (!_0024Cib._0024ycD(item3.Value.ItemType, item3.Value.ItemId, item3.Value.Count))
			{
				_1 = 5603;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024DnD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null)
		{
			_1 = 5000;
			return false;
		}
		if (configDataStoreInfo.Disable)
		{
			_1 = 5014;
			return false;
		}
		ConfigDataStoreSweepInfo configDataStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(configDataStoreInfo.SweepId);
		if (configDataStoreSweepInfo == null)
		{
			_1 = 5012;
			return false;
		}
		if (configDataStoreInfo.ActivityID > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024hib._0024eTD(configDataStoreInfo.ActivityID);
			if (iLBOperationalActivityBase == null)
			{
				_1 = 5013;
				return false;
			}
			DateTime dateTime = _0024dib._0024Jpd();
			if (!iLBOperationalActivityBase._0024JCe(dateTime))
			{
				_1 = 5010;
				return false;
			}
			if (iLBOperationalActivityBase._0024iCe(dateTime))
			{
				_1 = 5011;
				return false;
			}
		}
		if (configDataStoreSweepInfo.OpenCondition != null && configDataStoreSweepInfo.OpenCondition.Count > 0 && !_0024Iib._0024kkD(configDataStoreSweepInfo.OpenCondition, out _1))
		{
			return false;
		}
		if (_0024Cib._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		if (configDataStoreSweepInfo.UseEnergy > 0 && !_0024dib._0024bDD(configDataStoreSweepInfo.UseEnergy))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	protected void _0024cRB(int _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null)
		{
			return;
		}
		ConfigDataStoreSweepInfo configDataStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(configDataStoreInfo.SweepId);
		if (configDataStoreSweepInfo != null)
		{
			if (configDataStoreSweepInfo.PlayerExp > 0)
			{
				_0024dib._0024CeD(configDataStoreSweepInfo.PlayerExp, GameFunctionType.GameFunctionType_ExchangeStore, configDataStoreInfo.SweepId.ToString());
			}
			if (configDataStoreSweepInfo.UseEnergy > 0)
			{
				_0024dib._0024deD(-configDataStoreSweepInfo.UseEnergy, GameFunctionType.GameFunctionType_ExchangeStore, _1: false, configDataStoreInfo.SweepId.ToString());
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.PlayerLevelUp,
			GameEventIdDefine.DistrictPrestigeLevelUp,
			GameEventIdDefine.CompleteWayPointEvent,
			GameEventIdDefine.PeakArenaGradeUp,
			GameEventIdDefine.HomeStoreLevelUpgrade,
			GameEventIdDefine.RiftSectionPass,
			GameEventIdDefine.SecretsVictory,
			GameEventIdDefine.OperationalActivityRemoved
		};
	}

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.RiftSectionPass:
		case GameEventIdDefine.DistrictPrestigeLevelUp:
		case GameEventIdDefine.SecretsVictory:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.PeakArenaGradeUp:
		case GameEventIdDefine.HomeStoreLevelUpgrade:
			_0024eRB();
			_0024fRB();
			break;
		case GameEventIdDefine.OperationalActivityRemoved:
			_0024CRB(((GameEventDefault)_1).m_p1);
			break;
		case GameEventIdDefine.EnergyChange:
			_0024GRB(((GameEventDefault)_1).m_p1);
			break;
		}
	}

	private void _0024CRB(int _1)
	{
		_0024DRB(_1);
		_0024dRB(_1);
	}

	private void _0024dRB(int _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = _0024HRB(_1, StoreType.StoreType_Exchange);
		if (configDataStoreInfo != null)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BackFlow && configDataStoreInfo.Type == StoreType.StoreType_Exchange)
			{
				_0024Hib._0024XkD(StatisticalDataType.CurrencyGot, 23, 0L);
			}
		}
	}

	private void _0024DRB(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataStoreInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStoreInfo())
		{
			if (item.Value.ActivityID == _1)
			{
				_0024EnD(item.Key, out var _);
			}
		}
	}

	public void _0024enD(int _1)
	{
		_0024jib._0024Wre(_1);
		_0024jib._0024xre(_1);
	}

	private void _0024eRB()
	{
		foreach (ExchangeStore item in _0024jib._0024Vre())
		{
			_0024ERB(item);
		}
	}

	private void _0024ERB(ExchangeStore _1)
	{
		foreach (ExchangeStoreItem item in _1._0024Shb())
		{
			bool flag = false;
			switch (item._0024Khb())
			{
			case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
				flag = (int)_0024Dib._0024rRD((DistrictType)item._0024lhb()) < item._0024mhb();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
				flag = _0024dib._0024VdD() < item._0024lhb();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
				flag = !_0024eib._0024LrD(item._0024lhb());
				break;
			case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024fib._0024iVD<IHomeBuilding>(item._0024lhb());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() < item._0024mhb();
				}
				break;
			}
			case StoreItemUnlockType.StoreItemUnlockType_Rift:
				flag = !_0024Fib._0024aRD(item._0024lhb());
				break;
			case StoreItemUnlockType.StoreItemUnlockType_SpiritLight:
				flag = !_0024gib._0024hSD(SecretsCopyType.SecretsCopyType_SpiritLight, item._0024lhb());
				break;
			}
			if (flag)
			{
				item._0024nhb(item._0024Khb());
			}
			else
			{
				item._0024Mhb();
			}
		}
	}

	protected void _0024fRB()
	{
		foreach (ExchangeStore item in _0024jib._0024Vre())
		{
			_0024FRB(item);
		}
	}

	protected void _0024FRB(ExchangeStore _1)
	{
		foreach (ExchangeStoreItem item in _1._0024Shb())
		{
			bool flag = false;
			switch (item._0024ohb())
			{
			case StoreItemShowType.StoreItemShowType_None:
				flag = true;
				break;
			case StoreItemShowType.StoreItemShowType_PrestigeLevel:
				flag = (int)_0024Dib._0024rRD((DistrictType)item._0024Ohb()) >= item._0024phb();
				break;
			case StoreItemShowType.StoreItemShowType_PlayerLevel:
				flag = _0024dib._0024VdD() >= item._0024Ohb();
				break;
			case StoreItemShowType.StoreItemShowType_WayPointEvent:
				flag = _0024eib._0024LrD(item._0024Ohb());
				break;
			case StoreItemShowType.StoreItemShowType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024fib._0024iVD<IHomeBuilding>(item._0024Ohb());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() >= item._0024phb();
				}
				break;
			}
			case StoreItemShowType.StoreItemShowType_NewPlayer:
			{
				int num = item._0024Ohb();
				DateTime dateTime = _0024dib._0024fDD(_0024dib._0024DDD()).AddDays(num);
				flag = _0024dib._0024Jpd() < dateTime;
				break;
			}
			case StoreItemShowType.StoreItemShowType_BackFlowOfflineDays:
				if (!_0024hib._0024ITD() && _0024hib._0024dTD(OperationalActivityType.OperationalActivityType_BackFlow, ActivtyOpenLimitFlag.InOperation) is ILBBackFlowOperationalActivityBase iLBBackFlowOperationalActivityBase)
				{
					int offlineDays = iLBBackFlowOperationalActivityBase._0024tce().OfflineDays;
					flag = item._0024fhb().StoreItemShowParam1 <= offlineDays && offlineDays < item._0024fhb().StoreItemShowParam2;
				}
				break;
			}
			if (flag)
			{
				item._0024Qhb();
			}
			else
			{
				item._0024qhb();
			}
		}
	}

	private void _0024gRB()
	{
		foreach (KeyValuePair<int, ConfigDataStoreInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStoreInfo())
		{
			int activityID = item.Value.ActivityID;
			if (activityID != 0 && _0024hib._0024eTD(activityID) == null)
			{
				_0024EnD(item.Value.ID, out var _);
			}
		}
	}

	protected virtual bool _0024EnD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ExchangeItemInfo item in configDataStoreInfo.ItemRecycleRule)
		{
			int num = 0;
			if (item.ItemType == ItemType.ItemType_Currency)
			{
				num = (int)_0024dib._0024BeD((CurrencyType)item.ItemId);
			}
			else
			{
				BagItem bagItem = _0024Cib._0024KcD<BagItem>(item.ItemType, item.ItemId);
				if (bagItem != null)
				{
					num = bagItem.m_count;
				}
			}
			if (num > 0)
			{
				_1 += num * item.GoldRate;
				list.Add(new ItemInfo
				{
					ItemType = item.ItemType,
					ItemId = item.ItemId,
					Count = num
				});
			}
		}
		if (!list.Any())
		{
			return false;
		}
		_0024Cib._0024rcD(list, GameFunctionType.GameFunctionType_ExchangeStoreRecycle, _1.ToString());
		return true;
	}

	protected void _0024GRB(int _1)
	{
		if (_1 >= 0)
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024hib._0024FTD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase != null && _0024HRB(iLBOperationalActivityBase._0024dCe(), StoreType.StoreType_Exchange) != null)
		{
			int num = -_1;
			int num2 = 0;
			int num3 = 0;
			ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024tjb(iLBOperationalActivityBase._0024dCe(), BackFlowType.BackFlowType_ExchangeStore);
			if (configDataBackFlowActivity != null && configDataBackFlowActivity.OperationalActivityParms.Count > 0)
			{
				num2 = configDataBackFlowActivity.OperationalActivityParms.get_Item(0).P1;
				num3 = configDataBackFlowActivity.OperationalActivityParms.get_Item(0).P2;
			}
			int num4 = 0;
			int num5 = (int)_0024Hib._0024ykD(StatisticalDataType.EnergyConsume);
			if (num5 < num2)
			{
				num4 = Math.Min(num2 - num5, num);
			}
			int num6 = num - num4;
			_0024hRB(num4, num3);
			_0024hRB(num6, 1);
		}
	}

	private void _0024hRB(int _1, int _1)
	{
		if (_1 > 0 && _1 > 0)
		{
			_0024dib._0024FDD(CurrencyType.CurrencyType_BackFlow, _1 * _1, GameFunctionType.GameFunctionType_ExchangeStore);
		}
	}

	protected ConfigDataStoreInfo _0024HRB(int _1, StoreType _1)
	{
		if (_1 <= 0)
		{
			return null;
		}
		foreach (KeyValuePair<int, ConfigDataStoreInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStoreInfo())
		{
			ConfigDataStoreInfo value = item.Value;
			if (value.Type == _1 && value.ActivityID == _1)
			{
				return value;
			}
		}
		return null;
	}
}
