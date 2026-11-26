using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_ParticleStore : HomeStoreModuleBase
{
	private Dictionary<uint, int> cacheBuildGUID2StoreNum = new Dictionary<uint, int>();

	private Dictionary<uint, int> cacheBuildGUID2MaxStoreNum = new Dictionary<uint, int>();

	private Dictionary<int, int> cacheBuildCfgId2StoreNum = new Dictionary<int, int>();

	private HashSet<int> cacheElementCurrencyIdSet = new HashSet<int>();

	private bool bElemntCurrencyIdSetInited;

	private Dictionary<int, bool> _cachedCurrencyAtMax = new Dictionary<int, bool>();

	private bool _currencyAtMaxDirty = true;

	public override void OnInit()
	{
		RegisterEvents();
	}

	public override void OnSyncHomeStore(SCHomeSync data)
	{
	}

	public override void OnClear()
	{
		UnRegisterEvents();
		bElemntCurrencyIdSetInited = false;
		cacheBuildGUID2StoreNum.Clear();
		cacheBuildGUID2MaxStoreNum.Clear();
		cacheElementCurrencyIdSet.Clear();
		_cachedCurrencyAtMax.Clear();
		_currencyAtMaxDirty = true;
	}

	private void RegisterEvents()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
	}

	private void UnRegisterEvents()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
		EventAdapter<EHomeStoreEvent>.instance.Cancel(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
	}

	private void OnPlayerAttributesChanged(EPlayerEvent id, VarList args)
	{
		InitElementCurrencyIdSet();
		bool flag = false;
		for (int i = 0; i < args.count; i++)
		{
			int item = args.GetInt(i);
			if (cacheElementCurrencyIdSet.Contains(item))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_currencyAtMaxDirty = true;
			RefreshInfo(checkInHome: true);
		}
	}

	private void OnHomeBuildSync(EHomeStoreEvent id, VarList args)
	{
		if (args == null || args.count <= 0)
		{
			return;
		}
		bool flag = false;
		HomeStore store = StoreManager.GetStore<HomeStore>();
		for (int i = 0; i < args.count; i++)
		{
			uint guid = args.GetUint(i);
			HomeBuildData buildData = store.GetBuildData(guid);
			if (buildData != null && buildData.GetBuildType() == WorldMapBuildType.WmbtParticleStore)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			RefreshInfo(checkInHome: true);
		}
	}

	public void OnEnterHomeScene()
	{
		RefreshInfo();
	}

	private void RefreshInfo(bool checkInHome = false)
	{
		if (!checkInHome || AzurWorld.HomeMgr.isInHome)
		{
			ReCalculateParticleStoreInfo();
		}
	}

	private void InitElementCurrencyIdSet()
	{
		if (bElemntCurrencyIdSetInited)
		{
			return;
		}
		cacheElementCurrencyIdSet.Clear();
		foreach (int item in TDGameTable.GetData("ELEMENT_CURRENCY_SINGLE").listVal)
		{
			cacheElementCurrencyIdSet.Add(item);
		}
		bElemntCurrencyIdSetInited = true;
	}

	public bool IsElementCurrency(int currencyId)
	{
		InitElementCurrencyIdSet();
		return cacheElementCurrencyIdSet.Contains(currencyId);
	}

	public bool IsElementCurrencyAtMax(int currencyId)
	{
		if (_currencyAtMaxDirty)
		{
			RecalculateCurrencyAtMaxCache();
			_currencyAtMaxDirty = false;
		}
		bool value;
		return _cachedCurrencyAtMax.TryGetValue(currencyId, out value) & value;
	}

	private void RecalculateCurrencyAtMaxCache()
	{
		InitElementCurrencyIdSet();
		_cachedCurrencyAtMax.Clear();
		foreach (int item in cacheElementCurrencyIdSet)
		{
			long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(item);
			long elementCurrencyMaxNum = AzurWorld.playerMgr.myPlayerData.GetElementCurrencyMaxNum(item);
			_cachedCurrencyAtMax.set_Item(item, elementCurrencyMaxNum > 0 && currencyNum >= elementCurrencyMaxNum);
		}
	}

	public int GetParticleStoreCurStoreNum(uint guid)
	{
		if (!cacheBuildGUID2StoreNum.TryGetValue(guid, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetParticleStoreMaxStoreNum(uint guid)
	{
		if (!cacheBuildGUID2MaxStoreNum.TryGetValue(guid, out var value))
		{
			return 0;
		}
		return value;
	}

	private static int CompareByGuid(BaseHomeBuild infoA, BaseHomeBuild infoB)
	{
		return infoA.guid.CompareTo(infoB.guid);
	}

	private void ReCalculateParticleStoreInfo()
	{
		InitElementCurrencyIdSet();
		cacheBuildGUID2StoreNum.Clear();
		cacheBuildGUID2MaxStoreNum.Clear();
		List<BaseHomeBuild> homeBuildsByType = AzurWorld.HomeMgr.GetHomeBuildsByType(WorldMapBuildType.WmbtParticleStore);
		homeBuildsByType.Sort(CompareByGuid);
		int num = 0;
		List<int> list = new List<int>();
		foreach (BaseHomeBuild item in homeBuildsByType)
		{
			int num2 = 0;
			int buildId = (int)item.buildId;
			if (!cacheBuildCfgId2StoreNum.TryGetValue(buildId, out var value))
			{
				value = 0;
				List<List<int>> elementalCurrencyLimitIncrease = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)item.buildId).elementalCurrencyLimitIncrease;
				if (elementalCurrencyLimitIncrease != null && elementalCurrencyLimitIncrease.Count > 0)
				{
					foreach (List<int> item2 in elementalCurrencyLimitIncrease)
					{
						if (item2.Count >= 2)
						{
							item2.get_Item(0);
							int num3 = item2.get_Item(1);
							value += num3;
						}
					}
				}
				cacheBuildCfgId2StoreNum.set_Item(buildId, value);
			}
			num2 += value;
			num += value;
			list.Add(num2);
		}
		long num4 = 0L;
		long num5 = 0L;
		foreach (int item3 in cacheElementCurrencyIdSet)
		{
			long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(item3);
			long elementCurrencyMaxNum = AzurWorld.playerMgr.myPlayerData.GetElementCurrencyMaxNum(item3);
			num4 += currencyNum;
			num5 += elementCurrencyMaxNum;
		}
		long num6 = num4 - (num5 - num);
		if (num6 > 0)
		{
			for (int i = 0; i < homeBuildsByType.Count; i++)
			{
				int num7 = list.get_Item(i);
				long num8 = ((num6 > num7) ? num7 : num6);
				num6 -= num8;
				uint guid = homeBuildsByType.get_Item(i).guid;
				cacheBuildGUID2StoreNum.set_Item(guid, (int)num8);
				cacheBuildGUID2MaxStoreNum.set_Item(guid, num7);
			}
		}
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.ParticleStoreInfoUpdate);
	}
}
