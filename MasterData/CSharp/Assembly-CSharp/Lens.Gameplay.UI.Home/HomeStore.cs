using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.Home;

public class HomeStore : BaseStore
{
	private struct PickMsgCache
	{
		public uint blockId;

		public uint guid;

		public bool isEgg;

		public Action callback;
	}

	private Dictionary<string, string> _serverSaveData = new Dictionary<string, string>();

	private List<PickMsgCache> pickDataCaches = new List<PickMsgCache>();

	private PickMsgCache pickingData;

	private bool requstingRefresh;

	private Dictionary<uint, HomeRanchData> ranchs = new Dictionary<uint, HomeRanchData>();

	private Dictionary<int, HomeBagBuildData> m_buildId2HomeBagBuildData = new Dictionary<int, HomeBagBuildData>();

	private Dictionary<uint, HomeBuildData> m_builds = new Dictionary<uint, HomeBuildData>();

	private Dictionary<uint, HomeBuildData> m_delBuilds = new Dictionary<uint, HomeBuildData>();

	private Dictionary<uint, HashSet<uint>> m_recentProductionMap;

	private Dictionary<HomeHubTabType, List<HomeHubWorkingBuildingInfo>> m_homeHubTabType2WorkingBuildingInfoList = new Dictionary<HomeHubTabType, List<HomeHubWorkingBuildingInfo>>();

	private List<ulong> m_homeHubStationedPetGuidList = new List<ulong>();

	private bool isHomeStoreDatasInit;

	private readonly Dictionary<HomeShortcutBarType, int[]> m_beltItems = new Dictionary<HomeShortcutBarType, int[]>();

	private readonly Dictionary<HomeShortcutBarType, int> m_beltPage = new Dictionary<HomeShortcutBarType, int>
	{
		{
			HomeShortcutBarType.HsbtBuild,
			1
		},
		{
			HomeShortcutBarType.HsbtCrop,
			1
		}
	};

	public HomeStoreModule_WorldCollect WorldCollectModule { get; private set; }

	public HomeStoreModule_HomeCollect HomeCollectModule { get; private set; }

	public HomeStoreModule_HomeTree HomeTreeModule { get; private set; }

	public HomeStoreModule_ParticleStore ParticleStoreModule { get; private set; }

	public HomeStoreModule_Exchange ExchangeModule { get; private set; }

	public HomeStoreModule_Order OrderModule { get; private set; }

	public HomeStoreModule_Satiety satietyModule { get; private set; }

	public HomeStoreModule_CultivationLevel LevelModule { get; private set; }

	public HomeStoreModule_Crop cropModule { get; private set; }

	public HomeStoreModule_Product ProductModule { get; private set; }

	public HomeStoreModule_ProductAccessory accessoryModule { get; private set; }

	public HomeStoreModule_HomeBuff HomeBuffModule { get; private set; }

	public Dictionary<uint, HomeRanchData> HomeRanchDataDic => ranchs;

	public IReadOnlyList<ulong> HomeHubStationedPetGuidReadOnlyList => m_homeHubStationedPetGuidList.AsReadOnly();

	public bool IsHomeStoreDatasInit => isHomeStoreDatasInit;

	public static HomeStore GetStore()
	{
		return StoreManager.GetStore<HomeStore>();
	}

	public override void Initialize()
	{
		LevelModule = new HomeStoreModule_CultivationLevel();
		WorldCollectModule = new HomeStoreModule_WorldCollect();
		HomeCollectModule = new HomeStoreModule_HomeCollect();
		HomeTreeModule = new HomeStoreModule_HomeTree();
		ParticleStoreModule = new HomeStoreModule_ParticleStore();
		if (ExchangeModule == null)
		{
			HomeStoreModule_Exchange homeStoreModule_Exchange = (ExchangeModule = new HomeStoreModule_Exchange());
		}
		if (OrderModule == null)
		{
			HomeStoreModule_Order homeStoreModule_Order = (OrderModule = new HomeStoreModule_Order());
		}
		satietyModule = new HomeStoreModule_Satiety();
		cropModule = new HomeStoreModule_Crop();
		ProductModule = new HomeStoreModule_Product();
		ProductModule.OnInit();
		accessoryModule = new HomeStoreModule_ProductAccessory();
		HomeBuffModule = new HomeStoreModule_HomeBuff();
	}

	public override void Clear()
	{
		AzurWorld.RedDotMgr.UnRegistRedDot("Home_Main");
		AzurWorld.RedDotMgr.UnRegistRedDot("HomeCenter");
		List<uint> list = AzurCollectionPool<List<uint>, uint>.Get();
		list.Clear();
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			uint key = build.Key;
			list.Add(key);
		}
		m_builds.Clear();
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeBuildSync, VarList.Get() < list);
		m_homeHubTabType2WorkingBuildingInfoList.Clear();
		m_homeHubStationedPetGuidList.Clear();
		ranchs.Clear();
		pickDataCaches.Clear();
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeRanchSync);
		WorldCollectModule.OnClear();
		HomeTreeModule.OnClear();
		ParticleStoreModule.OnClear();
		ExchangeModule.OnClear();
		OrderModule.OnClear();
		satietyModule.OnClear();
		cropModule.OnClear();
		LevelModule.OnClear();
		ProductModule.OnClear();
		accessoryModule.OnClear();
		ClearShortcutBarData();
		m_buildId2HomeBagBuildData.Clear();
		AzurCollectionPool<List<uint>, uint>.Release(list);
	}

	public void RegisterEvent(EHomeStoreEvent eHomeStoreEvent, IEventDispatcher<EHomeStoreEvent>.Listener listener)
	{
		EventAdapter<EHomeStoreEvent>.instance.Listen(eHomeStoreEvent, listener);
	}

	public void UnregisterEvent(EHomeStoreEvent eHomeStoreEvent, IEventDispatcher<EHomeStoreEvent>.Listener listener)
	{
		EventAdapter<EHomeStoreEvent>.instance.Cancel(eHomeStoreEvent, listener);
	}

	public HomeStoreProductData GetHomeStoreProductData()
	{
		return ProductModule.GetHomeStoreProductData();
	}

	public void SyncServerHomeSettings(GameClientSetting setting)
	{
		_serverSaveData.Clear();
		if (setting == null || setting.entries == null)
		{
			return;
		}
		foreach (GameClientSetting.SettingEntry entry in setting.entries)
		{
			string key = entry.key;
			string val = entry.val;
			_serverSaveData.set_Item(key, val);
		}
	}

	public void SaveCustomData(string key, string value)
	{
		_serverSaveData.set_Item(key, value);
		GameClientSetting gameClientSetting = ProtoFactory.Get<GameClientSetting>();
		GameClientSetting.SettingEntry settingEntry = ProtoFactory.Get<GameClientSetting.SettingEntry>();
		settingEntry.key = key;
		settingEntry.val = value;
		gameClientSetting.entries.Add(settingEntry);
		NetManager.SendMessage(CSProtoIDType.CSProtoSetHomeSetting, gameClientSetting);
	}

	public string TryGetCustomData(string key, string defaultValue = "")
	{
		if (_serverSaveData.TryGetValue(key, out var value))
		{
			return value;
		}
		return defaultValue;
	}

	public int GetHadNumWithProductQueueByProductId(int productId)
	{
		int num = 0;
		if (m_builds == null)
		{
			return num;
		}
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			HomeBuildData value = build.Value;
			if (value.status != WorldMapBuildStatusType.WmbstProduct)
			{
				continue;
			}
			foreach (HomeBuildProductData product in value.products)
			{
				if (product.productId == productId)
				{
					num += (int)product.totalCount;
				}
			}
		}
		return num;
	}

	public int GetElementUpperLimit(int etype)
	{
		int num = 0;
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)build.Value.buildId);
			if (!(data != null) || data.groupId != 8001)
			{
				continue;
			}
			DataConst.tempListListInt.Clear();
			foreach (List<int> item in data.elementalCurrencyLimitIncrease)
			{
				if (item.Count >= 2)
				{
					int num2 = item.get_Item(0);
					int num3 = item.get_Item(1);
					if (num2 == etype)
					{
						num += num3;
					}
				}
			}
		}
		DataConst.tempListListInt.Clear();
		return num;
	}

	public void OnSCHome_6102(int errorCode, SCHomeSync data)
	{
		if (errorCode != 0 || data == null)
		{
			return;
		}
		AzurWorld.HomeMgr.OnSetHomeLevel((int)data.homeLv);
		LevelModule.OnSyncHomeStore(data);
		WorldCollectModule.OnSyncHomeStore(data);
		HomeCollectModule.OnSyncHomeStore(data);
		HomeTreeModule.OnSyncHomeStore(data);
		ParticleStoreModule.OnSyncHomeStore(data);
		satietyModule.OnSyncHomeStore(data);
		cropModule.OnSyncHomeStore(data);
		if (data.builds != null && data.builds.Count > 0)
		{
			foreach (Build build in data.builds)
			{
				int buildId = (int)build.buildId;
				HomeBagBuildData value = default;
				value.Populate(build);
				m_buildId2HomeBagBuildData.set_Item(buildId, value);
			}
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.RefreshBuildingBag);
		}
		if (data.formulas != null && data.formulas.Count > 0)
		{
			ProductModule.OnSyncHomeFormulaInfo(data.formulas);
		}
		List<ulong> list = AzurCollectionPool<List<ulong>, ulong>.Get();
		list.Clear();
		if (data.homeHub != null)
		{
			ulong[] stationPets = data.homeHub.stationPets;
			foreach (ulong homeHubStationedPetGuidReadOnly in HomeHubStationedPetGuidReadOnlyList)
			{
				bool flag = false;
				if (stationPets != null)
				{
					ulong[] array = stationPets;
					foreach (ulong num in array)
					{
						if (homeHubStationedPetGuidReadOnly == num)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					list.Add(homeHubStationedPetGuidReadOnly);
				}
			}
		}
		SyncHomeBuild(data);
		if (list.Count > 0)
		{
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeHubRefresh, VarList.Get() < list);
		}
		AzurCollectionPool<List<ulong>, ulong>.Release(list);
		foreach (WorldMapHomeBuild homeBuild in data.homeBuilds)
		{
			if (homeBuild.buildType == 53)
			{
				HomeRanchPetWorkInfo ranchPetWorkInfo = homeBuild.ranchPetWorkInfo;
				if (!ranchs.ContainsKey(ranchPetWorkInfo.blockId))
				{
					ranchs.Add(ranchPetWorkInfo.blockId, new HomeRanchData());
				}
				ranchs.get_Item(ranchPetWorkInfo.blockId).Populate(ranchPetWorkInfo);
				EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeRanchSync);
			}
		}
		if (data.shortcutBars != null && data.shortcutBars.Count > 0)
		{
			SyncShortcutBars(data.shortcutBars);
		}
		if (AzurWorld.RedDotMgr.GetRedDot("HomeCenter") != null)
		{
			AzurWorld.RedDotMgr.MarkDirty("HomeCenter");
		}
		else
		{
			AzurWorld.RedDotMgr.RegistRedDot("HomeCenter", CheckHomeCenterRedDot, isRefresh: true, 165);
		}
	}

	public HomeRanchData GetRanchData(uint blockId)
	{
		if (!ranchs.ContainsKey(blockId))
		{
			return null;
		}
		return ranchs.get_Item(blockId);
	}

	public void ReqRanchStoredRewards(uint blockId, OnNetMsgCallback cb)
	{
		CSUint32 cSUint = new CSUint32();
		cSUint.SetU32(blockId);
		NetManager.SendMessage(CSProtoIDType.CSProtoRanchGetStoreReward, cSUint, cb);
	}

	public void ReqSetProductPet(uint blockId, uint slot, ulong petGuid, OnNetMsgCallback netMsgCallback)
	{
		AzurWorld.HomeMgr.PerformanceModule.SetIsPlayerActivelyChangeSetPass();
		CSHomeRanchSetPetOption cSHomeRanchSetPetOption = new CSHomeRanchSetPetOption();
		cSHomeRanchSetPetOption.blockId = blockId;
		cSHomeRanchSetPetOption.slot = slot;
		cSHomeRanchSetPetOption.petGuid = petGuid;
		cSHomeRanchSetPetOption.workType = 1u;
		NetManager.SendMessage(CSProtoIDType.CSProtoRanchSetPetOption, cSHomeRanchSetPetOption, netMsgCallback, isMask: false);
	}

	public void ReqSetGatherPet(uint blockId, ulong petGuid, OnNetMsgCallback netMsgCallback, bool isOutHomeHub = false)
	{
		AzurWorld.HomeMgr.PerformanceModule.SetIsPlayerActivelyChangeSetPass();
		CSHomeRanchSetPetOption cSHomeRanchSetPetOption = new CSHomeRanchSetPetOption();
		cSHomeRanchSetPetOption.blockId = blockId;
		cSHomeRanchSetPetOption.slot = 0u;
		cSHomeRanchSetPetOption.petGuid = petGuid;
		cSHomeRanchSetPetOption.workType = 2u;
		cSHomeRanchSetPetOption.outHub = isOutHomeHub;
		NetManager.SendMessage(CSProtoIDType.CSProtoRanchSetPetOption, cSHomeRanchSetPetOption, netMsgCallback);
	}

	public void Req_PickRanchDrop(uint blockId, uint guid, bool isEgg, Action callback)
	{
		pickDataCaches.Add(new PickMsgCache
		{
			blockId = blockId,
			guid = guid,
			isEgg = isEgg,
			callback = callback
		});
		_CheckPickCache();
	}

	public void Req_ExitHome()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldQuitHome);
	}

	public void Req_ExitDorm()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeDormQuit);
	}

	public void Req_PickRanchDropByPet(uint blockId, uint guid)
	{
		CSHomeRanchPetAutoGetReward cSHomeRanchPetAutoGetReward = ProtoFactory.Get<CSHomeRanchPetAutoGetReward>();
		cSHomeRanchPetAutoGetReward.blockId = blockId;
		cSHomeRanchPetAutoGetReward.rewardGuid = guid;
		NetManager.SendMessage(CSProtoIDType.CSProtoRanchPetAutoGetReward, cSHomeRanchPetAutoGetReward, null, isMask: false);
	}

	private void _CheckPickCache()
	{
		if (pickingData.callback == null && pickDataCaches.Count > 0)
		{
			pickingData = pickDataCaches.get_Item(0);
			pickDataCaches.RemoveAt(0);
			CSHomeRanchPlayerGetReward cSHomeRanchPlayerGetReward = ProtoFactory.Get<CSHomeRanchPlayerGetReward>();
			cSHomeRanchPlayerGetReward.blockId = pickingData.blockId;
			if (pickingData.isEgg)
			{
				cSHomeRanchPlayerGetReward.eggGuids = new uint[1] { pickingData.guid };
			}
			else
			{
				cSHomeRanchPlayerGetReward.rewardGuids = new uint[1] { pickingData.guid };
			}
			NetManager.SendMessage(CSProtoIDType.CSProtoRanchPlayerGetReward, cSHomeRanchPlayerGetReward, _OnRanchPickResponse);
		}
	}

	private void _OnRanchPickResponse(int arg1, object arg2)
	{
		pickingData.callback?.Invoke();
		pickingData = default;
		_CheckPickCache();
	}

	public HomeBagBuildData GetHomeBagBuildData(int buildId)
	{
		if (!m_buildId2HomeBagBuildData.ContainsKey(buildId))
		{
			return new HomeBagBuildData
			{
				IsValid = false
			};
		}
		return m_buildId2HomeBagBuildData.get_Item(buildId);
	}

	public bool IsRanchCanReward()
	{
		uint blockId = TDHomeBlockTable.GetIdsByBlockType(2).get_Item(0);
		return GetRanchData(blockId)?.CanReward() ?? false;
	}

	public void SyncHomeBuild(SCHomeSync data)
	{
		if (data.homeBuilds == null)
		{
			return;
		}
		List<uint> list = AzurCollectionPool<List<uint>, uint>.Get();
		list.Clear();
		List<uint> list2 = AzurCollectionPool<List<uint>, uint>.Get();
		list2.Clear();
		List<uint> list3 = AzurCollectionPool<List<uint>, uint>.Get();
		list3.Clear();
		List<uint> list4 = AzurCollectionPool<List<uint>, uint>.Get();
		list4.Clear();
		if (data.homeHub != null)
		{
			RefreshHomeHubData(data.homeHub);
		}
		if (data.delBuilds != null)
		{
			uint[] delBuilds = data.delBuilds;
			foreach (uint num in delBuilds)
			{
				m_delBuilds.set_Item(num, m_builds.get_Item(num));
				m_builds.Remove(num);
				list.Add(num);
				list3.Add(num);
				list4.Add(num);
			}
		}
		foreach (WorldMapHomeBuild homeBuild in data.homeBuilds)
		{
			if (homeBuild.buildType != 53 && homeBuild.buildType != 55 && homeBuild.buildId != 0)
			{
				uint guid = homeBuild.guid;
				if (!m_builds.TryGetValue(guid, out var value))
				{
					value = new HomeBuildData();
					m_builds.Add(guid, value);
					list2.Add(guid);
				}
				if (value.OnCheckBuildPosChange(homeBuild))
				{
					list4.Add(guid);
				}
				value.Populate(homeBuild);
				list.Add(value.guid);
			}
		}
		if (list2.Count > 0)
		{
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeBuildAdd, VarList.Get() < list2);
		}
		if (list3.Count > 0)
		{
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeBuildDel, VarList.Get() < list3);
		}
		if (list.Count > 0)
		{
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeBuildSync, VarList.Get() < list);
		}
		if (list4.Count > 0)
		{
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeBuildPosSync, VarList.Get() < list4);
		}
		if (data.recentProducts != null)
		{
			if (m_recentProductionMap == null)
			{
				m_recentProductionMap = new Dictionary<uint, HashSet<uint>>();
			}
			for (int j = 0; j < data.recentProducts.Count; j++)
			{
				HomeRecentProduction homeRecentProduction = data.recentProducts.get_Item(j);
				if (homeRecentProduction == null || homeRecentProduction.products == null)
				{
					continue;
				}
				foreach (RecentProductInfo product in homeRecentProduction.products)
				{
					if (product != null)
					{
						uint buildId = product.buildId;
						uint productId = product.productId;
						if (!m_recentProductionMap.TryGetValue(buildId, out var value2))
						{
							value2 = new HashSet<uint>();
							m_recentProductionMap.set_Item(buildId, value2);
						}
						value2.Add(productId);
					}
				}
			}
		}
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeProductSync);
		AzurCollectionPool<List<uint>, uint>.Release(list);
		AzurCollectionPool<List<uint>, uint>.Release(list2);
		AzurCollectionPool<List<uint>, uint>.Release(list3);
		AzurCollectionPool<List<uint>, uint>.Release(list4);
		if (AzurWorld.RedDotMgr.GetRedDot("Home_Main") != null)
		{
			AzurWorld.RedDotMgr.MarkDirty("Home_Main");
		}
		else
		{
			AzurWorld.RedDotMgr.RegistRedDotWithPrefix("Home_Main", CheckHomeMainRedDot, isRefresh: true, 7);
		}
	}

	public List<uint> GetRecentProductData(uint build_id)
	{
		if (m_recentProductionMap == null)
		{
			return null;
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		HomeBuildData buildData = store.GetBuildData(build_id);
		if (buildData == null)
		{
			return null;
		}
		int groupId = buildData.GetBuildConfig().groupId;
		if (groupId == 0)
		{
			return null;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			HomeBuildData buildData2 = store.GetBuildData(build.Value.guid);
			if (buildData2 != null && buildData2.GetBuildConfig().groupId == groupId && m_recentProductionMap.TryGetValue(buildData2.guid, out var value) && value != null)
			{
				hashSet.AddRange(value);
			}
		}
		if (hashSet.Count == 0)
		{
			return null;
		}
		return new List<uint>(hashSet);
	}

	public Dictionary<uint, HomeBuildData> GetBuildDatas()
	{
		return m_builds;
	}

	public void GetAllBuildCropState(Dictionary<uint, HomeCropState> stateDict)
	{
		Action<uint, HomeCropState> action = (uint buildId, HomeCropState value) =>
		{
			if (!stateDict.ContainsKey(buildId) || stateDict.get_Item(buildId) == HomeCropState.NONE)
			{
				stateDict.set_Item(buildId, value);
			}
		};
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			if (build.Value.crop == null)
			{
				continue;
			}
			HomeCropState state = build.Value.crop.GetState();
			action(build.Value.guid, state);
			foreach (uint followedBuildGuid in build.Value.crop.homeBuildCropNxNData.followedBuildGuidList)
			{
				action(followedBuildGuid, state);
			}
		}
	}

	public HomeBuildData GetBuildData(uint guid)
	{
		if (m_builds.TryGetValue(guid, out var value))
		{
			return value;
		}
		return null;
	}

	public HomeBuildData GetBuildDataWithDel(uint guid)
	{
		if (m_builds.TryGetValue(guid, out var value))
		{
			return value;
		}
		if (m_delBuilds.TryGetValue(guid, out var value2))
		{
			return value2;
		}
		return null;
	}

	public uint GetMaxLvBuildIdByGroup(int group)
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		uint result = 0u;
		int num = -1;
		AzurCollectionPool<List<uint>, uint>.Get();
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			HomeBuildData buildData = store.GetBuildData(build.Value.guid);
			if (buildData != null)
			{
				TDHomeBuilding buildConfig = buildData.GetBuildConfig();
				if (buildConfig.groupId == group && buildConfig.level > num)
				{
					num = buildConfig.level;
					result = build.Value.guid;
				}
			}
		}
		return result;
	}

	public void RefreshHomeHubData(HomeHub homeHubData)
	{
		m_homeHubTabType2WorkingBuildingInfoList.Clear();
		m_homeHubStationedPetGuidList.Clear();
		if (homeHubData != null)
		{
			List<buildsInfo> posInfos = homeHubData.posInfos;
			for (int i = 0; i < posInfos.Count; i++)
			{
				buildsInfo buildsInfo2 = posInfos.get_Item(i);
				HomeHubTabType buildType = (HomeHubTabType)buildsInfo2.buildType;
				List<buildPosInfo> builds = buildsInfo2.builds;
				List<HomeHubWorkingBuildingInfo> list = new List<HomeHubWorkingBuildingInfo>();
				for (int j = 0; j < builds.Count; j++)
				{
					list.Add(new HomeHubWorkingBuildingInfo
					{
						homeHubTabType = buildType,
						index = builds.get_Item(j).pos,
						guid = builds.get_Item(j).buildGuid
					});
				}
				m_homeHubTabType2WorkingBuildingInfoList.set_Item(buildType, list);
			}
			if (homeHubData.stationPets != null)
			{
				for (int k = 0; k < homeHubData.stationPets.Length; k++)
				{
					m_homeHubStationedPetGuidList.Add(homeHubData.stationPets[k]);
				}
			}
		}
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeHubSync);
	}

	public List<HomeHubWorkingBuildingInfo> GetHomeHubWorkingBuildingInfoListByTabType(HomeHubTabType homeHubTabType)
	{
		if (m_homeHubTabType2WorkingBuildingInfoList.ContainsKey(homeHubTabType))
		{
			return m_homeHubTabType2WorkingBuildingInfoList.get_Item(homeHubTabType);
		}
		return null;
	}

	public List<ulong> GetHomeHubStationedPetGuidList()
	{
		return m_homeHubStationedPetGuidList;
	}

	public void ReqPetStationHomeHub(ulong petGuid, OnNetMsgCallback netMsgCallback)
	{
		AzurWorld.HomeMgr.PerformanceModule.SetIsPlayerActivelyChangeSetPass();
		CSPetStationedHomeHub cSPetStationedHomeHub = new CSPetStationedHomeHub();
		cSPetStationedHomeHub.petGuid = petGuid;
		cSPetStationedHomeHub.type = 0u;
		NetManager.SendMessage(CSProtoIDType.CSProtoPetStationInHomeHub, cSPetStationedHomeHub, netMsgCallback, isMask: false);
	}

	public void ReqPetExitHomeHub(ulong petGuid, OnNetMsgCallback netMsgCallback)
	{
		AzurWorld.HomeMgr.PerformanceModule.SetIsPlayerActivelyChangeSetPass();
		CSPetStationedHomeHub cSPetStationedHomeHub = new CSPetStationedHomeHub();
		cSPetStationedHomeHub.petGuid = petGuid;
		cSPetStationedHomeHub.type = 1u;
		NetManager.SendMessage(CSProtoIDType.CSProtoPetStationInHomeHub, cSPetStationedHomeHub, netMsgCallback, isMask: false);
	}

	public void ReqChangeHomeHubBuildingPos(HomeHubTabType homeHubTabType, uint sourcePos, uint targetPos)
	{
		CSChangeHomeHubPos cSChangeHomeHubPos = new CSChangeHomeHubPos();
		cSChangeHomeHubPos.type = (uint)homeHubTabType;
		cSChangeHomeHubPos.sourcePos = sourcePos;
		cSChangeHomeHubPos.targetPos = targetPos;
		NetManager.SendMessage(CSProtoIDType.CSProtoChangeHomeHubPos, cSChangeHomeHubPos);
	}

	public void GetAllRewardInHomeCenter(List<CommonItem> rewards)
	{
		WorldCollectModule.GetAllCollectReward(rewards);
		foreach (KeyValuePair<HomeHubTabType, List<HomeHubWorkingBuildingInfo>> homeHubTabType2WorkingBuildingInfo in m_homeHubTabType2WorkingBuildingInfoList)
		{
			List<HomeHubWorkingBuildingInfo> value = homeHubTabType2WorkingBuildingInfo.Value;
			switch (homeHubTabType2WorkingBuildingInfo.Key)
			{
			case HomeHubTabType.HhttProduct:
			{
				for (int j = 0; j < value.Count; j++)
				{
					uint guid2 = value.get_Item(j).guid;
					HomeBuildData buildData2 = GetBuildData(guid2);
					if (TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData2.buildId).groupId != 3023)
					{
						buildData2.GetRewards(rewards);
					}
				}
				break;
			}
			case HomeHubTabType.HhttAutoWork:
			{
				for (int i = 0; i < value.Count; i++)
				{
					uint guid = value.get_Item(i).guid;
					HomeBuildData buildData = GetBuildData(guid);
					rewards.AddRange(buildData.auto.rewards);
				}
				break;
			}
			}
		}
	}

	public long GetAllExpHomeCenterReward()
	{
		long num = 0L;
		foreach (KeyValuePair<HomeHubTabType, List<HomeHubWorkingBuildingInfo>> homeHubTabType2WorkingBuildingInfo in m_homeHubTabType2WorkingBuildingInfoList)
		{
			List<HomeHubWorkingBuildingInfo> value = homeHubTabType2WorkingBuildingInfo.Value;
			switch (homeHubTabType2WorkingBuildingInfo.Key)
			{
			case HomeHubTabType.HhttProduct:
			{
				for (int j = 0; j < value.Count; j++)
				{
					uint guid2 = value.get_Item(j).guid;
					if (HomeCollectModule.IsCanCollectCommonItemReward(guid2))
					{
						int collectRewardExp = HomeCollectModule.GetCollectRewardExp(guid2);
						num += collectRewardExp;
					}
				}
				break;
			}
			case HomeHubTabType.HhttAutoWork:
			{
				for (int i = 0; i < value.Count; i++)
				{
					uint guid = value.get_Item(i).guid;
					long rewardExp = GetBuildData(guid).GetRewardExp();
					num += rewardExp;
				}
				break;
			}
			}
		}
		return num;
	}

	public bool QueryCanReceiveAnyRewardInHomeCenter()
	{
		foreach (KeyValuePair<HomeHubTabType, List<HomeHubWorkingBuildingInfo>> homeHubTabType2WorkingBuildingInfo in m_homeHubTabType2WorkingBuildingInfoList)
		{
			List<HomeHubWorkingBuildingInfo> value = homeHubTabType2WorkingBuildingInfo.Value;
			switch (homeHubTabType2WorkingBuildingInfo.Key)
			{
			case HomeHubTabType.HhttProduct:
			{
				for (int j = 0; j < value.Count; j++)
				{
					uint guid2 = value.get_Item(j).guid;
					HomeBuildData buildData = GetBuildData(guid2);
					if (TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData.buildId).groupId != 3023 && buildData.CanReward())
					{
						return true;
					}
				}
				break;
			}
			case HomeHubTabType.HhttAutoWork:
			{
				for (int i = 0; i < value.Count; i++)
				{
					uint guid = value.get_Item(i).guid;
					if (GetBuildData(guid).auto.rewards.Count > 0)
					{
						return true;
					}
				}
				break;
			}
			}
		}
		return false;
	}

	public void ReqReceiveAllBuildingDataInHomeCenter(Action sendCallback = null)
	{
		bool flag = false;
		bool flag2 = false;
		Dictionary<int, long> currencyCache = new Dictionary<int, long>();
		List<uint> list = new List<uint>();
		Dictionary<int, List<uint>> buildingGroup2Product = AzurCollectionPool<Dictionary<int, List<uint>>, KeyValuePair<int, List<uint>>>.Get();
		foreach (KeyValuePair<HomeHubTabType, List<HomeHubWorkingBuildingInfo>> homeHubTabType2WorkingBuildingInfo in m_homeHubTabType2WorkingBuildingInfoList)
		{
			List<HomeHubWorkingBuildingInfo> value = homeHubTabType2WorkingBuildingInfo.Value;
			switch (homeHubTabType2WorkingBuildingInfo.Key)
			{
			case HomeHubTabType.HhttCollect:
			{
				for (int j = 0; j < value.Count; j++)
				{
					uint guid2 = value.get_Item(j).guid;
					WorldCollectBuildData worldCollectBuildData = WorldCollectModule.OnGetDataByBuildId((int)guid2);
					if (worldCollectBuildData == null)
					{
						MJLog.LogError("野外采集建筑 buildingGuid:{0} 在家园中枢内，但homeStore中没有该采集建筑数据", guid2);
					}
					else if (worldCollectBuildData.CanReceiveReward())
					{
						list.Add(guid2);
						if (!flag)
						{
							flag = HomeUtil.CheckCurrencyExceed(worldCollectBuildData.CollectItemList, currencyCache);
						}
					}
				}
				break;
			}
			case HomeHubTabType.HhttProduct:
			{
				for (int k = 0; k < value.Count; k++)
				{
					uint guid3 = value.get_Item(k).guid;
					HomeBuildData buildData2 = GetBuildData(guid3);
					TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData2.buildId);
					int groupId = data.groupId;
					if (groupId == 3023)
					{
						continue;
					}
					if (data.objId == 2021 && ProductModule.CheckElementCurrencyExceed(guid3))
					{
						flag = true;
					}
					if (!buildData2.CanReward())
					{
						continue;
					}
					if (buildData2.GetBuildType() == WorldMapBuildType.WmbtHomeCollect && HomeCollectModule.CheckCollectCurrencyExceedState(guid3) == ECurrencyExceedState.Partial)
					{
						flag2 = true;
					}
					list.Add(guid3);
					List<uint> list2 = new List<uint>();
					foreach (HomeBuildProductData product in buildData2.products)
					{
						if (product.finishCount != 0)
						{
							list2.Add(product.productId);
						}
					}
					if (list2.Count > 0)
					{
						buildingGroup2Product.TryAdd(groupId, list2);
					}
				}
				break;
			}
			case HomeHubTabType.HhttAutoWork:
			{
				for (int i = 0; i < value.Count; i++)
				{
					uint guid = value.get_Item(i).guid;
					HomeBuildData buildData = GetBuildData(guid);
					if (buildData.auto.rewards.Count != 0)
					{
						list.Add(guid);
						if (!flag)
						{
							flag = HomeUtil.CheckCurrencyExceed(buildData.auto?.rewards, currencyCache);
						}
					}
				}
				break;
			}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		CSGetAllBuildRewardReq msg = new CSGetAllBuildRewardReq
		{
			buildGuids = list.ToArray()
		};
		if (flag | flag2)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			if (flag2)
			{
				pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_home_elementcurrencystore_reachlimit_title");
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_home_elementcurrencystore_partialreceive");
			}
			else
			{
				pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_home_elementcurrencystore_reachlimit_title");
				pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_home_elementcurrencystore_reachlimit");
			}
			pageCommonTipParams.confirmCallback = DoRequest;
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			DoRequest();
		}
		void DoRequest()
		{
			sendCallback?.Invoke();
			uint oldExp = StoreManager.GetStore<HomeStore>().LevelModule.GetCurHomeLevelExp();
			uint oldLevel = StoreManager.GetStore<HomeStore>().LevelModule.GetCurHomeLevel();
			NetManager.SendMessage(CSProtoIDType.CSProtoGetAllBuildReward, msg, (int errCode, object msgData) =>
			{
				HomeUtil.OnHandleShowReapRewardsPanel(oldLevel, oldExp, msgData, WorldMapBuildType.WmbtHouse);
				if (errCode != 0)
				{
					return;
				}
				foreach (KeyValuePair<int, List<uint>> item in buildingGroup2Product)
				{
					foreach (uint item2 in item.Value)
					{
						EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeBuildProductGuide, VarList.Get().AddInt(item.Key).AddUint(item2));
					}
				}
			});
		}
	}

	public int GetBuildNumOfPlow()
	{
		int num = 0;
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			if ((int)build.Value.buildId == HomeConst.HomeBuildIdOfDryFarmLand)
			{
				num++;
			}
		}
		return num;
	}

	public int GetBuildNumById(int buildId)
	{
		int num = 0;
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			HomeBuildData value = build.Value;
			if (buildId == (int)value.buildId)
			{
				num++;
			}
		}
		return num;
	}

	public List<int> GetAllBuildGuidByGroupId(int buildGroupId)
	{
		List<int> list = new List<int>(4);
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			HomeBuildData value = build.Value;
			if (value.GetBuildGroupId() == buildGroupId)
			{
				list.Add((int)value.guid);
			}
		}
		return list;
	}

	public int GetBuildCountByGroupId(int buildGroupId)
	{
		int num = 0;
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			if (build.Value.GetBuildGroupId() == buildGroupId)
			{
				num++;
			}
		}
		return num;
	}

	public List<int> GetAllBuildGuidByBuildType(WorldMapBuildType buildType)
	{
		List<int> list = new List<int>(4);
		foreach (KeyValuePair<uint, HomeBuildData> build in m_builds)
		{
			HomeBuildData value = build.Value;
			if (value.GetBuildType() == buildType)
			{
				list.Add((int)value.guid);
			}
		}
		return list;
	}

	public bool IsBuildingCountOutLimit(uint guid = 0u)
	{
		if (m_builds.ContainsKey(guid))
		{
			return false;
		}
		int num = TDGameTable.QueryInt(ConstType.HOME_BUILDING_NUM_MAX);
		return m_builds.Count >= num;
	}

	public bool OnCheckPlayerIsInDorm(ulong playerGuid)
	{
		List<int> allBuildGuidByBuildType = GetAllBuildGuidByBuildType(WorldMapBuildType.WmbtDorm);
		if (allBuildGuidByBuildType == null || allBuildGuidByBuildType.Count == 0)
		{
			return false;
		}
		foreach (int item in allBuildGuidByBuildType)
		{
			List<ulong> list = GetBuildData((uint)item)?.GetHomeDormHeroGuidList();
			if (list == null)
			{
				continue;
			}
			foreach (ulong item2 in list)
			{
				if (item2 == playerGuid)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool OnCheckPlayerIsInDormFLSF(ulong playerGuid)
	{
		List<int> allBuildGuidByGroupId = GetAllBuildGuidByGroupId(5002);
		if (allBuildGuidByGroupId == null || allBuildGuidByGroupId.Count == 0)
		{
			return false;
		}
		foreach (int item in allBuildGuidByGroupId)
		{
			List<ulong> list = GetBuildData((uint)item)?.GetHomeDormHeroGuidList();
			if (list == null)
			{
				continue;
			}
			foreach (ulong item2 in list)
			{
				if (item2 == playerGuid)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool OnCheckPlayerIsInDormById(int playerId)
	{
		HeroData heroByConfigId = AzurWorld.heroMgr.GetHeroByConfigId(playerId);
		if (heroByConfigId == null)
		{
			return false;
		}
		if (!OnCheckPlayerIsInDorm(heroByConfigId.guid))
		{
			return OnCheckPlayerIsInDormFLSF(heroByConfigId.guid);
		}
		return true;
	}

	public bool OnCheckHadPlayerInDormByBuildGuid(uint buildGuid)
	{
		HomeBuildData buildData = GetBuildData(buildGuid);
		if (buildData == null || buildData.GetBuildType() != WorldMapBuildType.WmbtDorm)
		{
			return false;
		}
		return buildData.GetHomeDormHeroGuidList().Count > 0;
	}

	private bool CheckHomeMainRedDot(RedDotNode node)
	{
		foreach (HomeBuildData value in m_builds.Values)
		{
			if (value.CanReward())
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckHomeCenterRedDot(RedDotNode node)
	{
		if (HomeConst.IsHomeCenterRedPointInCD())
		{
			return false;
		}
		if (QueryCanReceiveAnyRewardInHomeCenter())
		{
			return true;
		}
		return IsRanchCanReward();
	}

	private static int QueryGameConstInt(string key, int defaultValue = 0)
	{
		TDGame data = TDGameTable.GetData(key);
		if (data.rowOffset != 0)
		{
			return data.intVal;
		}
		return defaultValue;
	}

	public int GetBeltTotalMaxNum()
	{
		int val = QueryGameConstInt("HOME_BELT_NUM_PC", 16);
		int val2 = QueryGameConstInt("HOME_BELT_NUM_MOBILE", 8);
		return Math.Max(val, val2);
	}

	public int GetBeltTotalNum()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			return QueryGameConstInt("HOME_BELT_NUM_MOBILE", 8);
		}
		return QueryGameConstInt("HOME_BELT_NUM_PC", 16);
	}

	public int GetBeltMaxPage()
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			return QueryGameConstInt("HOME_BELT_PAGE_MOBILE", 1);
		}
		return QueryGameConstInt("HOME_BELT_PAGE_PC", 2);
	}

	public int GetLineGridNum()
	{
		int beltTotalNum = GetBeltTotalNum();
		int beltMaxPage = GetBeltMaxPage();
		if (beltMaxPage <= 0)
		{
			return beltTotalNum;
		}
		return beltTotalNum / beltMaxPage;
	}

	public int GetBeltPage(HomeShortcutBarType beltType)
	{
		if (!m_beltPage.TryGetValue(beltType, out var value))
		{
			return 1;
		}
		return value;
	}

	public void SetBeltPage(HomeShortcutBarType beltType, int pageNum)
	{
		int beltMaxPage = GetBeltMaxPage();
		if (beltMaxPage > 0)
		{
			m_beltPage.set_Item(beltType, (pageNum - 1) % beltMaxPage + 1);
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.RefreshBelt);
		}
	}

	public int[] GetBeltItems(HomeShortcutBarType beltType)
	{
		int[] array = new int[GetBeltTotalMaxNum() + 1];
		if (m_beltItems.TryGetValue(beltType, out var value) && value != null)
		{
			int length = Math.Min(value.Length, array.Length);
			Array.Copy(value, array, length);
		}
		return array;
	}

	public int[] CloneBeltItems(HomeShortcutBarType beltType)
	{
		int[] beltItems = GetBeltItems(beltType);
		int[] array = new int[beltItems.Length];
		Array.Copy(beltItems, array, beltItems.Length);
		return array;
	}

	public void ReqChangeBelt(HomeShortcutBarType beltType, int[] list, Action callback = null)
	{
		CSShortcutBarChange cSShortcutBarChange = ProtoFactory.Get<CSShortcutBarChange>();
		ShortcutBar shortcutBar = ProtoFactory.Get<ShortcutBar>();
		shortcutBar.SetType((uint)beltType);
		int beltTotalMaxNum = GetBeltTotalMaxNum();
		int[] array = new int[beltTotalMaxNum];
		for (int i = 0; i < beltTotalMaxNum; i++)
		{
			int num = i + 1;
			array[i] = ((list != null && num < list.Length) ? list[num] : 0);
		}
		shortcutBar.itemIds = array;
		cSShortcutBarChange.shortcutBars.Add(shortcutBar);
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeShortcutChange, cSShortcutBarChange, (int _, object __) =>
		{
			callback?.Invoke();
		});
	}

	private void SyncShortcutBars(IList<ShortcutBar> shortcutBars)
	{
		if (shortcutBars == null || shortcutBars.Count == 0)
		{
			return;
		}
		foreach (ShortcutBar shortcutBar in shortcutBars)
		{
			HomeShortcutBarType type = (HomeShortcutBarType)shortcutBar.type;
			int[] array = new int[GetBeltTotalMaxNum() + 1];
			if (shortcutBar.itemIds != null)
			{
				for (int i = 0; i < shortcutBar.itemIds.Length; i++)
				{
					array[i + 1] = shortcutBar.itemIds[i];
				}
			}
			m_beltItems.set_Item(type, array);
		}
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.RefreshBelt);
	}

	private void ClearShortcutBarData()
	{
		m_beltItems.Clear();
		m_beltPage.set_Item(HomeShortcutBarType.HsbtBuild, 1);
		m_beltPage.set_Item(HomeShortcutBarType.HsbtCrop, 1);
	}

	public IReadOnlyDictionary<int, HomeBagBuildData> GetAllHomeBagBuildData()
	{
		return m_buildId2HomeBagBuildData;
	}
}
