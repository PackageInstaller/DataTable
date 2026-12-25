using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompExchangeStoreBase : GamePlayerCompBase, IGamePlayerCompExchangeStoreBase, IGamePlayerComp, IGamePlayerExchangeStoreBase, IGameEventPipeListener
{
	private IGamePlayerCompBagBase _0024aKb;

	private IGamePlayerCompBasicCtxBase _0024AKb;

	private IGamePlayerCompPrestigeBase _0024bKb;

	private IGamePlayerCompWorldMapBase _0024BKb;

	private IGamePlayerCompPeakArenaBase _0024cKb;

	private IGamePlayerCompHomeBase _0024CKb;

	private IGamePlayerCompRiftBase _0024dKb;

	private IGamePlayerCompSecretsDailyCopyBase _0024DKb;

	private IGamePlayerCompEventPipeBase _0024eKb;

	private IGamePlayerCompOperationalActivityBase _0024EKb;

	private IGamePlayerCompDataStatisticsBase _0024fKb;

	private IGamePlayerCompFuncOpenBase _0024FKb;

	private IGamePlayerCompConditionBase _0024gKb;

	private IExchangeStoreDataContainerBase _0024GKb;

	protected GamePlayerCompExchangeStoreBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024aKb = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		_0024AKb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024BKb = _0024NrB()._0024aQD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024bKb = _0024NrB()._0024aQD<IGamePlayerCompPrestigeBase>("Prestige");
		_0024eKb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024EKb = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024cKb = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024FKb = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024CKb = _0024NrB()._0024aQD<IGamePlayerCompHomeBase>("Home");
		_0024dKb = _0024NrB()._0024aQD<IGamePlayerCompRiftBase>("Rift");
		_0024DKb = _0024NrB()._0024aQD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		_0024fKb = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024gKb = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		_0024GKb = _0024NrB()._0024Srd();
		_0024eKb._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024HtB();
		_0024ItB();
		return true;
	}

	public bool _0024UtD(int p1, int p2, int p3, out ExchangeStoreItem p4, out int p5)
	{
		p4 = null;
		if (_0024aKb._0024TiD())
		{
			p5 = 3001;
			return false;
		}
		ExchangeStore exchangeStore = _0024GKb._0024fze(p1);
		if (exchangeStore == null)
		{
			p5 = 5000;
			return false;
		}
		if (exchangeStore.Conf.Disable)
		{
			p5 = 5014;
			return false;
		}
		if (exchangeStore.Conf.ActivityID != 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024EKb._0024XZD(exchangeStore.Conf.ActivityID);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024Kke(_0024AKb._0024PUd()))
			{
				p5 = 5010;
				return false;
			}
		}
		if (ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_OmnipotentExchangeStoreID) == p1 && !_0024FKb._0024dVD(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, out p5))
		{
			return false;
		}
		p4 = exchangeStore._0024Bib(p2);
		if (p4 == null)
		{
			p5 = 5001;
			return false;
		}
		ItemType itemType = p4._0024oHb().ItemType;
		if (itemType == ItemType.ItemType_Soul && _0024aKb._0024SiD(BagType.BagType_Soul))
		{
			p5 = 3015;
			return false;
		}
		if (itemType == ItemType.ItemType_EnchantmentScroll && _0024aKb._0024SiD(BagType.BagType_EnchantmentScroll))
		{
			p5 = 3018;
			return false;
		}
		int p6 = _0024AKb._0024wjD();
		if (!p4._0024ZHb(p6, p3, out p5))
		{
			return false;
		}
		foreach (ItemInfo item in p4._0024OHb())
		{
			if (!_0024aKb._0024YiD(item.ItemType, item.ItemId, item.Count * p3))
			{
				p5 = 5603;
				return false;
			}
		}
		p5 = 0;
		return true;
	}

	public bool _0024vtD(int p1, Dictionary<int, int> p2, out Dictionary<int, ItemInfo> p3, out Dictionary<int, ItemInfo> p4, out int p5)
	{
		p3 = new Dictionary<int, ItemInfo>();
		p4 = new Dictionary<int, ItemInfo>();
		if (_0024aKb._0024TiD())
		{
			p5 = 3001;
			return false;
		}
		ExchangeStore exchangeStore = _0024GKb._0024fze(p1);
		if (exchangeStore == null)
		{
			p5 = 5000;
			return false;
		}
		if (exchangeStore.Conf.Disable)
		{
			p5 = 5014;
			return false;
		}
		if (exchangeStore.Conf.ActivityID != 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024EKb._0024XZD(exchangeStore.Conf.ActivityID);
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024Kke(_0024AKb._0024PUd()))
			{
				p5 = 5010;
				return false;
			}
		}
		if (ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_OmnipotentExchangeStoreID) == p1 && !_0024FKb._0024dVD(GameFunctionType.GameFunctionType_OmnipotentExchangeStore, out p5))
		{
			return false;
		}
		int p6 = _0024AKb._0024wjD();
		foreach (KeyValuePair<int, int> item in p2)
		{
			ExchangeStoreItem exchangeStoreItem = exchangeStore._0024Bib(item.Key);
			if (exchangeStoreItem == null)
			{
				p5 = 5001;
				return false;
			}
			ItemType itemType = exchangeStoreItem._0024oHb().ItemType;
			if (itemType == ItemType.ItemType_Soul && _0024aKb._0024SiD(BagType.BagType_Soul))
			{
				p5 = 3015;
				return false;
			}
			if (itemType == ItemType.ItemType_EnchantmentScroll && _0024aKb._0024SiD(BagType.BagType_EnchantmentScroll))
			{
				p5 = 3018;
				return false;
			}
			if (!exchangeStoreItem._0024ZHb(p6, item.Value, out p5))
			{
				return false;
			}
			foreach (ItemInfo item2 in exchangeStoreItem._0024OHb())
			{
				if (p3.ContainsKey(item2.ItemId))
				{
					p3.get_Item(item2.ItemId).Count += item2.Count * item.Value;
				}
				else
				{
					p3.set_Item(item2.ItemId, item2 * item.Value);
				}
			}
			ItemInfo itemInfo = exchangeStoreItem._0024oHb();
			if (p4.ContainsKey(itemInfo.ItemId))
			{
				p4.get_Item(itemInfo.ItemId).Count += itemInfo.Count * item.Value;
			}
			else
			{
				p4.set_Item(itemInfo.ItemId, itemInfo * item.Value);
			}
		}
		foreach (KeyValuePair<int, ItemInfo> item3 in p3)
		{
			if (!_0024aKb._0024YiD(item3.Value.ItemType, item3.Value.ItemId, item3.Value.Count))
			{
				p5 = 5603;
				return false;
			}
		}
		p5 = 0;
		return true;
	}

	public bool _0024VtD(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null)
		{
			p2 = 5000;
			return false;
		}
		if (configDataStoreInfo.Disable)
		{
			p2 = 5014;
			return false;
		}
		ConfigDataStoreSweepInfo configDataStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(configDataStoreInfo.SweepId);
		if (configDataStoreSweepInfo == null)
		{
			p2 = 5012;
			return false;
		}
		if (configDataStoreInfo.ActivityID > 0)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024EKb._0024XZD(configDataStoreInfo.ActivityID);
			if (iLBOperationalActivityBase == null)
			{
				p2 = 5013;
				return false;
			}
			DateTime p3 = _0024AKb._0024PUd();
			if (!iLBOperationalActivityBase._0024Kke(p3))
			{
				p2 = 5010;
				return false;
			}
			if (iLBOperationalActivityBase._0024jke(p3))
			{
				p2 = 5011;
				return false;
			}
		}
		if (configDataStoreSweepInfo.OpenCondition != null && configDataStoreSweepInfo.OpenCondition.Count > 0 && !_0024gKb._0024cQD(configDataStoreSweepInfo.OpenCondition, out p2))
		{
			return false;
		}
		if (_0024aKb._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		if (configDataStoreSweepInfo.UseEnergy > 0 && !_0024AKb._0024BJD(configDataStoreSweepInfo.UseEnergy))
		{
			p2 = 2005;
			return false;
		}
		return true;
	}

	protected void _0024FtB(int p1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null)
		{
			return;
		}
		ConfigDataStoreSweepInfo configDataStoreSweepInfo = ConfigDataLoader.Instance.GetConfigDataStoreSweepInfo(configDataStoreInfo.SweepId);
		if (configDataStoreSweepInfo != null)
		{
			if (configDataStoreSweepInfo.PlayerExp > 0)
			{
				_0024AKb._0024dkD(configDataStoreSweepInfo.PlayerExp, GameFunctionType.GameFunctionType_ExchangeStore, configDataStoreInfo.SweepId.ToString());
			}
			if (configDataStoreSweepInfo.UseEnergy > 0)
			{
				_0024AKb._0024DkD(-configDataStoreSweepInfo.UseEnergy, GameFunctionType.GameFunctionType_ExchangeStore, p3: false, configDataStoreInfo.SweepId.ToString());
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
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

	public void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
		case GameEventIdDefine.RiftSectionPass:
		case GameEventIdDefine.DistrictPrestigeLevelUp:
		case GameEventIdDefine.SecretsVictory:
		case GameEventIdDefine.CompleteWayPointEvent:
		case GameEventIdDefine.PeakArenaGradeUp:
		case GameEventIdDefine.HomeStoreLevelUpgrade:
			_0024HtB();
			_0024ItB();
			break;
		case GameEventIdDefine.OperationalActivityRemoved:
			_0024gtB(((GameEventDefault)p1).m_p1);
			break;
		case GameEventIdDefine.EnergyChange:
			_0024ktB(((GameEventDefault)p1).m_p1);
			break;
		}
	}

	private void _0024gtB(int p1)
	{
		_0024htB(p1);
		_0024GtB(p1);
	}

	private void _0024GtB(int p1)
	{
		ConfigDataStoreInfo configDataStoreInfo = _0024ltB(p1, StoreType.StoreType_Exchange);
		if (configDataStoreInfo != null)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1);
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BackFlow && configDataStoreInfo.Type == StoreType.StoreType_Exchange)
			{
				_0024fKb._0024PQD(StatisticalDataType.CurrencyGot, 23, 0L);
			}
		}
	}

	private void _0024htB(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataStoreInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStoreInfo())
		{
			if (item.Value.ActivityID == p1)
			{
				_0024WtD(item.Key, out var _);
			}
		}
	}

	public void _0024wtD(int p1)
	{
		_0024GKb._0024Fze(p1);
		_0024GKb._0024gze(p1);
	}

	private void _0024HtB()
	{
		foreach (ExchangeStore item in _0024GKb._0024Eze())
		{
			_0024itB(item);
		}
	}

	private void _0024itB(ExchangeStore p1)
	{
		foreach (ExchangeStoreItem item in p1._0024bib())
		{
			bool flag = false;
			switch (item._0024tHb())
			{
			case StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel:
				flag = (int)_0024bKb._0024KyD((DistrictType)item._0024THb()) < item._0024UHb();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_PlayerLevel:
				flag = _0024AKb._0024wjD() < item._0024THb();
				break;
			case StoreItemUnlockType.StoreItemUnlockType_WayPointEvent:
				flag = !_0024BKb._0024fXD(item._0024THb());
				break;
			case StoreItemUnlockType.StoreItemUnlockType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024CKb._0024Bce<IHomeBuilding>(item._0024THb());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() < item._0024UHb();
				}
				break;
			}
			case StoreItemUnlockType.StoreItemUnlockType_Rift:
				flag = !_0024dKb._0024TXD(item._0024THb());
				break;
			case StoreItemUnlockType.StoreItemUnlockType_SpiritLight:
				flag = !_0024DKb._0024AzD(SecretsCopyType.SecretsCopyType_SpiritLight, item._0024THb());
				break;
			}
			if (flag)
			{
				item._0024VHb(item._0024tHb());
			}
			else
			{
				item._0024vHb();
			}
		}
	}

	protected void _0024ItB()
	{
		foreach (ExchangeStore item in _0024GKb._0024Eze())
		{
			_0024jtB(item);
		}
	}

	protected void _0024jtB(ExchangeStore p1)
	{
		foreach (ExchangeStoreItem item in p1._0024bib())
		{
			bool flag = false;
			switch (item._0024WHb())
			{
			case StoreItemShowType.StoreItemShowType_None:
				flag = true;
				break;
			case StoreItemShowType.StoreItemShowType_PrestigeLevel:
				flag = (int)_0024bKb._0024KyD((DistrictType)item._0024xHb()) >= item._0024XHb();
				break;
			case StoreItemShowType.StoreItemShowType_PlayerLevel:
				flag = _0024AKb._0024wjD() >= item._0024xHb();
				break;
			case StoreItemShowType.StoreItemShowType_WayPointEvent:
				flag = _0024BKb._0024fXD(item._0024xHb());
				break;
			case StoreItemShowType.StoreItemShowType_BuildingLevel:
			{
				IHomeBuilding homeBuilding = _0024CKb._0024Bce<IHomeBuilding>(item._0024xHb());
				if (homeBuilding != null)
				{
					flag = homeBuilding.GetLevel() >= item._0024XHb();
				}
				break;
			}
			case StoreItemShowType.StoreItemShowType_NewPlayer:
			{
				int num = item._0024xHb();
				DateTime dateTime = _0024AKb._0024FJD(_0024AKb._0024eJD()).AddDays(num);
				flag = _0024AKb._0024PUd() < dateTime;
				break;
			}
			case StoreItemShowType.StoreItemShowType_BackFlowOfflineDays:
				if (!_0024EKb._0024cae() && _0024EKb._0024WZD(OperationalActivityType.OperationalActivityType_BackFlow, ActivtyOpenLimitFlag.InOperation) is ILBBackFlowOperationalActivityBase iLBBackFlowOperationalActivityBase)
				{
					int offlineDays = iLBBackFlowOperationalActivityBase._0024uJe().OfflineDays;
					flag = item._0024NHb().StoreItemShowParam1 <= offlineDays && offlineDays < item._0024NHb().StoreItemShowParam2;
				}
				break;
			}
			if (flag)
			{
				item._0024zHb();
			}
			else
			{
				item._0024YHb();
			}
		}
	}

	private void _0024JtB()
	{
		foreach (KeyValuePair<int, ConfigDataStoreInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStoreInfo())
		{
			int activityID = item.Value.ActivityID;
			if (activityID != 0 && _0024EKb._0024XZD(activityID) == null)
			{
				_0024WtD(item.Value.ID, out var _);
			}
		}
	}

	protected virtual bool _0024WtD(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ExchangeItemInfo item in configDataStoreInfo.ItemRecycleRule)
		{
			int num = 0;
			if (item.ItemType == ItemType.ItemType_Currency)
			{
				num = (int)_0024AKb._0024ckD((CurrencyType)item.ItemId);
			}
			else
			{
				BagItem bagItem = _0024aKb._0024liD<BagItem>(item.ItemType, item.ItemId);
				if (bagItem != null)
				{
					num = bagItem.m_count;
				}
			}
			if (num > 0)
			{
				p2 += num * item.GoldRate;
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
		_0024aKb._0024RiD(list, GameFunctionType.GameFunctionType_ExchangeStoreRecycle, p1.ToString());
		return true;
	}

	protected void _0024ktB(int p1)
	{
		if (p1 >= 0)
		{
			return;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024EKb._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow);
		if (iLBOperationalActivityBase != null && _0024ltB(iLBOperationalActivityBase._0024eke(), StoreType.StoreType_Exchange) != null)
		{
			int num = -p1;
			int num2 = 0;
			int p2 = 0;
			ConfigDataBackFlowActivity configDataBackFlowActivity = OperationalActivityHelper._0024Ckb(iLBOperationalActivityBase._0024eke(), BackFlowType.BackFlowType_ExchangeStore);
			if (configDataBackFlowActivity != null && configDataBackFlowActivity.OperationalActivityParms.Count > 0)
			{
				num2 = configDataBackFlowActivity.OperationalActivityParms.get_Item(0).P1;
				p2 = configDataBackFlowActivity.OperationalActivityParms.get_Item(0).P2;
			}
			int num3 = 0;
			int num4 = (int)_0024fKb._0024qQD(StatisticalDataType.EnergyConsume);
			if (num4 < num2)
			{
				num3 = Math.Min(num2 - num4, num);
			}
			int p3 = num - num3;
			_0024KtB(num3, p2);
			_0024KtB(p3, 1);
		}
	}

	private void _0024KtB(int p1, int p2)
	{
		if (p1 > 0 && p2 > 0)
		{
			_0024AKb._0024gJD(CurrencyType.CurrencyType_BackFlow, p1 * p2, GameFunctionType.GameFunctionType_ExchangeStore);
		}
	}

	protected ConfigDataStoreInfo _0024ltB(int p1, StoreType p2)
	{
		if (p1 <= 0)
		{
			return null;
		}
		foreach (KeyValuePair<int, ConfigDataStoreInfo> item in ConfigDataLoader.Instance.GetAllConfigDataStoreInfo())
		{
			ConfigDataStoreInfo value = item.Value;
			if (value.Type == p2 && value.ActivityID == p1)
			{
				return value;
			}
		}
		return null;
	}
}
