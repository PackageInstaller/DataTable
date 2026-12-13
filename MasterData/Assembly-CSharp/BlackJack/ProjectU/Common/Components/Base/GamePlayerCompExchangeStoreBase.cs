using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompExchangeStoreBase : GamePlayerCompBase, IGamePlayerCompExchangeStoreBase, IGamePlayerComp, IGamePlayerExchangeStoreBase, IGameEventPipeListener
{
	private IGamePlayerCompBagBase _0024Ckb;

	private IGamePlayerCompBasicCtxBase _0024dkb;

	private IGamePlayerCompPrestigeBase _0024Dkb;

	private IGamePlayerCompWorldMapBase _0024ekb;

	private IGamePlayerCompPeakArenaBase _0024Ekb;

	private IGamePlayerCompHomeBase _0024fkb;

	private IGamePlayerCompRiftBase _0024Fkb;

	private IGamePlayerCompSecretsDailyCopyBase _0024gkb;

	private IGamePlayerCompEventPipeBase _0024Gkb;

	private IGamePlayerCompOperationalActivityBase _0024hkb;

	private IGamePlayerCompDataStatisticsBase _0024Hkb;

	private IGamePlayerCompFuncOpenBase _0024ikb;

	private IGamePlayerCompConditionBase _0024Ikb;

	private IExchangeStoreDataContainerBase _0024jkb;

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
		_0024Ckb = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		_0024dkb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024ekb = _0024fQB()._0024ypD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024Dkb = _0024fQB()._0024ypD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024Gkb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024hkb = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024Ekb = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024ikb = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024fkb = _0024fQB()._0024ypD<IGamePlayerCompHomeBase>("Home");
		_0024Fkb = _0024fQB()._0024ypD<IGamePlayerCompRiftBase>("Rift");
		_0024gkb = _0024fQB()._0024ypD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		_0024Hkb = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024Ikb = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		_0024jkb = _0024fQB()._0024Qqd();
		_0024Gkb._0024PsD(this);
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024zsB();
		_0024aSB();
		return true;
	}

	public bool _0024SsD(int _1, int _1, int _1, out ExchangeStoreItem _1, out int _1)
	{
		_1 = null;
		if (_0024Ckb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		ExchangeStore exchangeStore = _0024jkb._0024qXe(_1);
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
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024hkb._0024VYD(exchangeStore.Conf.ActivityID);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024VIe(_0024dkb._0024NTd()))
			{
				_1 = 5010;
				return false;
			}
		}
		if (ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_OmnipotentExchangeStoreID) == _1 && !_0024ikb._0024bUD(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, out _1))
		{
			return false;
		}
		_1 = exchangeStore._0024Vhb(_1);
		if (_1 == null)
		{
			_1 = 5001;
			return false;
		}
		ItemType itemType = _1._0024ihb().ItemType;
		if (itemType == ItemType.ItemType_Soul && _0024Ckb._0024QhD(BagType.BagType_Soul))
		{
			_1 = 3015;
			return false;
		}
		if (itemType == ItemType.ItemType_EnchantmentScroll && _0024Ckb._0024QhD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3018;
			return false;
		}
		int num = _0024dkb._0024uiD();
		if (!_1._0024Thb(num, _1, out _1))
		{
			return false;
		}
		foreach (ItemInfo item in _1._0024Ihb())
		{
			if (!_0024Ckb._0024WhD(item.ItemType, item.ItemId, item.Count * _1))
			{
				_1 = 5603;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024tsD(int _1, Dictionary<int, int> _1, out Dictionary<int, ItemInfo> _1, out Dictionary<int, ItemInfo> _1, out int _1)
	{
		_1 = new Dictionary<int, ItemInfo>();
		_1 = new Dictionary<int, ItemInfo>();
		if (_0024Ckb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		ExchangeStore exchangeStore = _0024jkb._0024qXe(_1);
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
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024hkb._0024VYD(exchangeStore.Conf.ActivityID);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024VIe(_0024dkb._0024NTd()))
			{
				_1 = 5010;
				return false;
			}
		}
		if (ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_OmnipotentExchangeStoreID) == _1 && !_0024ikb._0024bUD(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, out _1))
		{
			return false;
		}
		int num = _0024dkb._0024uiD();
		foreach (KeyValuePair<int, int> item in _1)
		{
			ExchangeStoreItem exchangeStoreItem = exchangeStore._0024Vhb(item.Key);
			if (exchangeStoreItem == null)
			{
				_1 = 5001;
				return false;
			}
			ItemType itemType = exchangeStoreItem._0024ihb().ItemType;
			if (itemType == ItemType.ItemType_Soul && _0024Ckb._0024QhD(BagType.BagType_Soul))
			{
				_1 = 3015;
				return false;
			}
			if (itemType == ItemType.ItemType_EnchantmentScroll && _0024Ckb._0024QhD(BagType.BagType_EnchantmentScroll))
			{
				_1 = 3018;
				return false;
			}
			if (!exchangeStoreItem._0024Thb(num, item.Value, out _1))
			{
				return false;
			}
			foreach (ItemInfo item2 in exchangeStoreItem._0024Ihb())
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
			ItemInfo itemInfo = exchangeStoreItem._0024ihb();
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
			if (!_0024Ckb._0024WhD(item3.Value.ItemType, item3.Value.ItemId, item3.Value.Count))
			{
				_1 = 5603;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024TsD(int _1, out int _1)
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
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024hkb._0024VYD(configDataStoreInfo.ActivityID);
			if (iLBOperationalActivityBase == null)
			{
				_1 = 5013;
				return false;
			}
			DateTime dateTime = _0024dkb._0024NTd();
			if (!iLBOperationalActivityBase._0024VIe(dateTime))
			{
				_1 = 5010;
				return false;
			}
			if (iLBOperationalActivityBase._0024uIe(dateTime))
			{
				_1 = 5011;
				return false;
			}
		}
		if (configDataStoreSweepInfo.OpenCondition != null && configDataStoreSweepInfo.OpenCondition.Count > 0 && !_0024Ikb._0024aPD(configDataStoreSweepInfo.OpenCondition, out _1))
		{
			return false;
		}
		if (_0024Ckb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (configDataStoreSweepInfo.UseEnergy > 0 && !_0024dkb._0024ZiD(configDataStoreSweepInfo.UseEnergy))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	protected void _0024xsB(int _1)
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
				_0024dkb._0024bjD(configDataStoreSweepInfo.PlayerExp, GameFunctionType.GameFunctionType_ExchangeStore, configDataStoreInfo.SweepId.ToString());
			}
			if (configDataStoreSweepInfo.UseEnergy > 0)
			{
				_0024dkb._0024BjD(-configDataStoreSweepInfo.UseEnergy, GameFunctionType.GameFunctionType_ExchangeStore, _1: false, configDataStoreInfo.SweepId.ToString());
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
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
			_0024zsB();
			_0024aSB();
			break;
		case GameEventIdDefine.OperationalActivityRemoved:
			_0024XsB(((GameEventDefault)_1).m_p1);
			break;
		case GameEventIdDefine.EnergyChange:
			_0024BSB(((GameEventDefault)_1).m_p1);
			break;
		}
	}

	private void _0024XsB(int _1)
	{
		_0024YsB(_1);
		_0024ysB(_1);
	}

	private void _0024ysB(int _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = _0024CSB(_1, StoreType.StoreType_Exchange);
		if (configDataStoreInfo != null)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BackFlow && configDataStoreInfo.Type == StoreType.StoreType_Exchange)
			{
				_0024Hkb._0024NPD(StatisticalDataType.CurrencyGot, 23, 0L);
			}
		}
	}

	private void _0024YsB(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataStoreInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStoreInfo())
		{
			if (item.Value.ActivityID == _1)
			{
				_0024UsD(item.Key, out var _);
			}
		}
	}

	public void _0024usD(int _1)
	{
		_0024jkb._0024QXe(_1);
		_0024jkb._0024rXe(_1);
	}

	private void _0024zsB()
	{
		foreach (ExchangeStore item in _0024jkb._0024PXe())
		{
			_0024ZsB(item);
		}
	}

	private void _0024ZsB(ExchangeStore _1)
	{
		foreach (ExchangeStoreItem item in _1._0024vhb())
		{
			bool flag = false;
			switch (item._0024nhb())
			{
			case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
				flag = (int)_0024Dkb._0024IxD((DistrictType)item._0024Nhb()) < item._0024Ohb();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
				flag = _0024dkb._0024uiD() < item._0024Nhb();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
				flag = !_0024ekb._0024dWD(item._0024Nhb());
				break;
			case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024fkb._0024ZAe<IHomeBuilding>(item._0024Nhb());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() < item._0024Ohb();
				}
				break;
			}
			case StoreItemUnlockType.StoreItemUnlockType_Rift:
				flag = !_0024Fkb._0024RWD(item._0024Nhb());
				break;
			case StoreItemUnlockType.StoreItemUnlockType_SpiritLight:
				flag = !_0024gkb._0024YXD(SecretsCopyType.SecretsCopyType_SpiritLight, item._0024Nhb());
				break;
			}
			if (flag)
			{
				item._0024Phb(item._0024nhb());
			}
			else
			{
				item._0024phb();
			}
		}
	}

	protected void _0024aSB()
	{
		foreach (ExchangeStore item in _0024jkb._0024PXe())
		{
			_0024ASB(item);
		}
	}

	protected void _0024ASB(ExchangeStore _1)
	{
		foreach (ExchangeStoreItem item in _1._0024vhb())
		{
			bool flag = false;
			switch (item._0024Qhb())
			{
			case StoreItemShowType.StoreItemShowType_None:
				flag = true;
				break;
			case StoreItemShowType.StoreItemShowType_PrestigeLevel:
				flag = (int)_0024Dkb._0024IxD((DistrictType)item._0024rhb()) >= item._0024Rhb();
				break;
			case StoreItemShowType.StoreItemShowType_PlayerLevel:
				flag = _0024dkb._0024uiD() >= item._0024rhb();
				break;
			case StoreItemShowType.StoreItemShowType_WayPointEvent:
				flag = _0024ekb._0024dWD(item._0024rhb());
				break;
			case StoreItemShowType.StoreItemShowType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024fkb._0024ZAe<IHomeBuilding>(item._0024rhb());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() >= item._0024Rhb();
				}
				break;
			}
			case StoreItemShowType.StoreItemShowType_NewPlayer:
			{
				int num = item._0024rhb();
				DateTime dateTime = _0024dkb._0024DID(_0024dkb._0024cID()).AddDays(num);
				flag = _0024dkb._0024NTd() < dateTime;
				break;
			}
			case StoreItemShowType.StoreItemShowType_BackFlowOfflineDays:
				if (!_0024hkb._0024azD() && _0024hkb._0024UYD(OperationalActivityType.OperationalActivityType_BackFlow, ActivtyOpenLimitFlag.InOperation) is ILBBackFlowOperationalActivityBase iLBBackFlowOperationalActivityBase)
				{
					int offlineDays = iLBBackFlowOperationalActivityBase._0024fIe().OfflineDays;
					flag = item._0024Hhb().StoreItemShowParam1 <= offlineDays && offlineDays < item._0024Hhb().StoreItemShowParam2;
				}
				break;
			}
			if (flag)
			{
				item._0024thb();
			}
			else
			{
				item._0024Shb();
			}
		}
	}

	private void _0024bSB()
	{
		foreach (KeyValuePair<int, ConfigDataStoreInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStoreInfo())
		{
			int activityID = item.Value.ActivityID;
			if (activityID != 0 && _0024hkb._0024VYD(activityID) == null)
			{
				_0024UsD(item.Value.ID, out var _);
			}
		}
	}

	protected virtual bool _0024UsD(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ExchangeItemInfo item in configDataStoreInfo.ItemRecycleRule)
		{
			int num = 0;
			if (item.ItemType == ItemType.ItemType_Currency)
			{
				num = (int)_0024dkb._0024ajD((CurrencyType)item.ItemId);
			}
			else
			{
				BagItem bagItem = _0024Ckb._0024jhD<BagItem>(item.ItemType, item.ItemId);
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
		_0024Ckb._0024PhD(list, GameFunctionType.GameFunctionType_ExchangeStoreRecycle, _1.ToString());
		return true;
	}

	protected void _0024BSB(int _1)
	{
		if (_1 >= 0)
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024hkb._0024xYD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase != null && _0024CSB(iLBOperationalActivityBase._0024pIe(), StoreType.StoreType_Exchange) != null)
		{
			int num = -_1;
			int num2 = 0;
			int num3 = 0;
			ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024Wjb(iLBOperationalActivityBase._0024pIe(), BackFlowType.BackFlowType_ExchangeStore);
			if (configDataBackFlowActivity != null && configDataBackFlowActivity.OperationalActivityParms.Count > 0)
			{
				num2 = configDataBackFlowActivity.OperationalActivityParms.get_Item(0).P1;
				num3 = configDataBackFlowActivity.OperationalActivityParms.get_Item(0).P2;
			}
			int num4 = 0;
			int num5 = (int)_0024Hkb._0024oPD(StatisticalDataType.EnergyConsume);
			if (num5 < num2)
			{
				num4 = Math.Min(num2 - num5, num);
			}
			int num6 = num - num4;
			_0024cSB(num4, num3);
			_0024cSB(num6, 1);
		}
	}

	private void _0024cSB(int _1, int _1)
	{
		if (_1 > 0 && _1 > 0)
		{
			_0024dkb._0024eID(CurrencyType.CurrencyType_BackFlow, _1 * _1, GameFunctionType.GameFunctionType_ExchangeStore);
		}
	}

	protected ConfigDataStoreInfo _0024CSB(int _1, StoreType _1)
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
