using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine.Pool;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_WorldCollect : HomeStoreModuleBase
{
	private const int COLLECTION_LIMIT = 24;

	private const int COLLECTION_LATTICE_LIMIT = 999;

	private Dictionary<int, WorldCollectBuildData> m_CollectBuildDic;

	private Dictionary<int, List<int>> cacheWildType2HomeCollectionWorldIdListDict = new Dictionary<int, List<int>>();

	private bool bCacheWildType2HomeCollectionWorldIdListInited;

	public override void OnInit()
	{
	}

	public override void OnSyncHomeStore(SCHomeSync data)
	{
		if (m_CollectBuildDic == null)
		{
			m_CollectBuildDic = new Dictionary<int, WorldCollectBuildData>(10);
		}
		bool flag = false;
		List<int> list = CollectionPool<List<int>, int>.Get();
		list.Clear();
		foreach (WorldMapHomeBuild homeBuild in data.homeBuilds)
		{
			if (homeBuild.buildType != 55)
			{
				continue;
			}
			CollectBuildData collectBuildData = homeBuild.collectBuildData;
			if (collectBuildData != null)
			{
				int guid = (int)collectBuildData.guid;
				if (m_CollectBuildDic.TryGetValue(guid, out var value))
				{
					value.Populate(collectBuildData);
				}
				else
				{
					value = new WorldCollectBuildData();
					value.Populate(collectBuildData);
					m_CollectBuildDic.Add(guid, value);
				}
				value.OnSetBuildId((int)homeBuild.guid);
				list.Add(guid);
				flag = true;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnCollectBuildSync, VarList.Get() < value.WorldMapId);
			}
		}
		if (flag)
		{
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeWorldCollectRefreshCollection, VarList.Get() < list);
		}
		CollectionPool<List<int>, int>.Release(list);
	}

	public override void OnClear()
	{
		m_CollectBuildDic = null;
		cacheWildType2HomeCollectionWorldIdListDict.Clear();
		bCacheWildType2HomeCollectionWorldIdListInited = false;
	}

	public Dictionary<int, WorldCollectBuildData> GetAllCollection()
	{
		return m_CollectBuildDic;
	}

	public WorldCollectBuildData OnGetDataByBuildId(int buildId)
	{
		if (m_CollectBuildDic == null)
		{
			return null;
		}
		foreach (WorldCollectBuildData value in m_CollectBuildDic.Values)
		{
			if (value.BuildId == buildId)
			{
				return value;
			}
		}
		return null;
	}

	public WorldCollectBuildData OnGetDataByWorldMapId(int worldMapId)
	{
		if (m_CollectBuildDic == null)
		{
			return null;
		}
		foreach (WorldCollectBuildData value in m_CollectBuildDic.Values)
		{
			if (value.WorldMapId == worldMapId)
			{
				return value;
			}
		}
		return null;
	}

	public WorldCollectBuildData OnGetDataByCollectBuildId(int collectBuildId)
	{
		if (m_CollectBuildDic == null)
		{
			return null;
		}
		if (m_CollectBuildDic.TryGetValue(collectBuildId, out var value))
		{
			return value;
		}
		return null;
	}

	public bool OnIsHadCollectBuild(int collectBuildId)
	{
		if (m_CollectBuildDic == null)
		{
			return false;
		}
		if (m_CollectBuildDic.ContainsKey(collectBuildId))
		{
			return true;
		}
		return false;
	}

	public bool OnIsHadCollectBuildByWorldMapId(int worldMapId)
	{
		WorldCollectBuildData worldCollectBuildData = OnGetDataByWorldMapId(worldMapId);
		if (worldCollectBuildData != null && worldCollectBuildData.WorldMapId == worldMapId)
		{
			return true;
		}
		return false;
	}

	public bool OnIsWorkingByCollectBuildId(int collectBuildId)
	{
		return OnGetDataByCollectBuildId(collectBuildId)?.IsWorking ?? false;
	}

	public int OnGetWorkingCollectBuildCount()
	{
		if (m_CollectBuildDic == null)
		{
			return 0;
		}
		int num = 0;
		foreach (WorldCollectBuildData value in m_CollectBuildDic.Values)
		{
			if (value.IsWorking)
			{
				num++;
			}
		}
		return num;
	}

	public bool OnIsMaxLevelByCollectBuildId(int collectBuildId)
	{
		WorldCollectBuildData worldCollectBuildData = OnGetDataByWorldMapId(collectBuildId);
		if (worldCollectBuildData == null)
		{
			return false;
		}
		int buildLevel = worldCollectBuildData.BuildLevel;
		int num = TDHomeBuildingCollectionTable.OnGetMaxLevelByCollectGroupId(worldCollectBuildData.GroupId);
		return buildLevel >= num;
	}

	public int OnGetCurLevelByCollectBuildId(int collectBuildId)
	{
		return OnGetDataByCollectBuildId(collectBuildId)?.BuildLevel ?? 0;
	}

	public bool OnHadCanReceiveReward()
	{
		if (m_CollectBuildDic == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, WorldCollectBuildData> item in m_CollectBuildDic)
		{
			if (item.Value.CanReceiveReward())
			{
				return true;
			}
		}
		return false;
	}

	public void GetAllCollectReward(List<CommonItem> rewards)
	{
		foreach (KeyValuePair<int, WorldCollectBuildData> item in m_CollectBuildDic)
		{
			foreach (HomeWorldCollectItem collectItem in item.Value.CollectItemList)
			{
				rewards.Add(new CommonItem
				{
					itemId = (uint)collectItem.ItemId,
					itemType = (uint)collectItem.ItemType,
					itemNum = (uint)collectItem.ItemNum
				});
			}
		}
	}

	public int GetMaxCollectionLimit()
	{
		TDGame data = TDGameTable.GetData("COLLECTION_LIMIT");
		if (data.intVal != 0)
		{
			return data.intVal;
		}
		return 24;
	}

	private int GetCollectionLatticeLimit()
	{
		TDGame data = TDGameTable.GetData("COLLECTION_LATTICE_LIMIT");
		if (data.intVal != 0)
		{
			return data.intVal;
		}
		return 999;
	}

	public MapConst.CollectionStatus GetCollectionStatus(int collectionGuid)
	{
		WorldCollectBuildData worldCollectBuildData = OnGetDataByCollectBuildId(collectionGuid);
		if (worldCollectBuildData == null || worldCollectBuildData.BuildId == 0)
		{
			return MapConst.CollectionStatus.UnFixed;
		}
		return MapConst.CollectionStatus.Working;
	}

	public List<CollectRewardItem> GetCollectCommonItemRewardList(int collectionGuid)
	{
		List<CollectRewardItem> list = new List<CollectRewardItem>();
		WorldCollectBuildData worldCollectBuildData = OnGetDataByCollectBuildId(collectionGuid);
		if (worldCollectBuildData?.CollectItemList == null)
		{
			return list;
		}
		int collectionLatticeLimit = GetCollectionLatticeLimit();
		Dictionary<int, int> homeCollectionSpecialItemLimit = HomeConst.GetHomeCollectionSpecialItemLimit();
		foreach (HomeWorldCollectItem collectItem in worldCollectBuildData.CollectItemList)
		{
			if (collectItem.ItemNum <= 0)
			{
				continue;
			}
			int num = collectionLatticeLimit;
			if (homeCollectionSpecialItemLimit != null && homeCollectionSpecialItemLimit.TryGetValue(collectItem.ItemType, out var value))
			{
				num = value;
			}
			if (collectItem.ItemNum <= num)
			{
				list.Add(new CollectRewardItem
				{
					productId = collectItem.SourceProductId,
					collectNum = collectItem.ItemNum,
					itemType = collectItem.ItemType,
					itemId = collectItem.ItemId
				});
				continue;
			}
			int num2 = collectItem.ItemNum % num;
			int num3 = collectItem.ItemNum / num;
			int num4 = ((num2 == 0) ? num3 : (num3 + 1));
			for (int i = 0; i < num4; i++)
			{
				int collectNum = ((i == num4 - 1 && num2 != 0) ? num2 : num);
				list.Add(new CollectRewardItem
				{
					productId = collectItem.SourceProductId,
					collectNum = collectNum,
					itemType = collectItem.ItemType,
					itemId = collectItem.ItemId
				});
			}
		}
		return list;
	}

	public int GetCollectIdByGuid(int collectGuid)
	{
		int result = 0;
		if (m_CollectBuildDic == null)
		{
			return result;
		}
		if (m_CollectBuildDic.TryGetValue(collectGuid, out var value))
		{
			result = value.BuildCollectionId;
		}
		return result;
	}

	public Dictionary<int, int> GetWildBuffBuildObjByScene(int sceneId)
	{
		return GetAllObjByScene(sceneId, 2);
	}

	public Dictionary<int, int> GetCollectionObjByScene(int sceneId)
	{
		return GetAllObjByScene(sceneId, 1);
	}

	public Dictionary<int, int> GetAllObjByScene(int sceneId, int buildType)
	{
		TDHomeCollectionWorldTable instance = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDHomeCollectionWorld> item in instance)
		{
			if (item.Value.type == buildType && TDBaseTable<TDDomainTable, TDDomain, int>.GetData(item.Value.domainId).sceneId == sceneId)
			{
				dictionary.set_Item(item.Value.worldMapObjectUnfixed, item.Value.id);
			}
		}
		return dictionary;
	}

	public List<AffectedHomeBuildingData> GetAffectedHomeCollectionBuildingList(int wildCollectionBuildingId)
	{
		List<AffectedHomeBuildingData> list = new List<AffectedHomeBuildingData>();
		TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(wildCollectionBuildingId);
		if (data.id == 0)
		{
			return list;
		}
		int type = data.type;
		Dictionary<uint, HomeCollectBuildData> dictionary = StoreManager.GetStore<HomeStore>()?.HomeCollectModule?.GetAllCollection();
		if (dictionary == null)
		{
			return list;
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		Dictionary<int, TDHomeBuildingHomecollection> dictionary3 = new Dictionary<int, TDHomeBuildingHomecollection>();
		foreach (KeyValuePair<int, TDHomeBuildingHomecollection> item in TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance())
		{
			TDHomeBuildingHomecollection value = item.Value;
			if (value.collectiontype != null && value.collectiontype.Contains(type))
			{
				dictionary2.set_Item(value.id, 0);
				dictionary3.set_Item(value.id, value);
			}
		}
		foreach (KeyValuePair<uint, HomeCollectBuildData> item2 in dictionary)
		{
			HomeCollectBuildData value2 = item2.Value;
			TDHomeBuildingHomecollection data2 = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(value2.HomeCollectionId);
			if (data2.id != 0 && data2.collectiontype != null && data2.collectiontype.Contains(type))
			{
				int homeCollectionId = value2.HomeCollectionId;
				if (dictionary2.ContainsKey(homeCollectionId))
				{
					dictionary2.get_Item(homeCollectionId)++;
				}
			}
		}
		foreach (KeyValuePair<int, int> item3 in dictionary2)
		{
			dictionary3.get_Item(item3.Key);
			list.Add(new AffectedHomeBuildingData
			{
				homeCollectionId = item3.Key,
				count = item3.Value
			});
		}
		return list;
	}

	public string GetBuffDesc(int homeBuildingCollectionId)
	{
		TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(homeBuildingCollectionId);
		if (data.id != 0 && data.buffParamsId != null && data.buffParamsId.Count > 0)
		{
			List<WildCollectionBuffInfo> buffInfoList = GetBuffInfoList(data.id);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (WildCollectionBuffInfo item in buffInfoList)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append('\n');
				}
				stringBuilder.Append(item.desc);
			}
			return stringBuilder.ToString();
		}
		return "";
	}

	public List<WildCollectionBuffInfo> GetBuffInfoList(int buildingCollectionId)
	{
		List<WildCollectionBuffInfo> list = new List<WildCollectionBuffInfo>();
		TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(buildingCollectionId);
		if (data.id == 0 || data.buffParamsId == null || data.buffParamsId.Count == 0)
		{
			return list;
		}
		foreach (int item in data.buffParamsId)
		{
			WildCollectionBuffInfo buffInfo = GetBuffInfo(item);
			if (buffInfo.buffParamsData.id != 0)
			{
				list.Add(buffInfo);
			}
		}
		return list;
	}

	public WildCollectionBuffInfo GetBuffInfo(int homeBuffParamsId)
	{
		TDHomeBuffParams data = TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetData(homeBuffParamsId);
		if (data.id == 0)
		{
			return default;
		}
		string desc = FormatBuffDesc(data);
		bool isConditionMet = CheckBuffCondition(data);
		int buffType = 0;
		if (data.buffId != null && data.buffId.Count > 0)
		{
			TDHomeBuff data2 = TDBaseTable<TDHomeBuffTable, TDHomeBuff, int>.GetData(data.buffId.get_Item(0));
			buffType = ((data2.id != 0) ? data2.type : 0);
		}
		return new WildCollectionBuffInfo
		{
			desc = desc,
			buffType = buffType,
			isConditionMet = isConditionMet,
			buffParamsData = data
		};
	}

	private static string FormatBuffDesc(TDHomeBuffParams buffParamsTpl)
	{
		return buffParamsTpl.GetFormatBuffDesc();
	}

	private static bool CheckBuffCondition(TDHomeBuffParams buffParamsTpl)
	{
		if (buffParamsTpl.buffCondition != null)
		{
			_ = buffParamsTpl.buffCondition.Count;
		}
		return true;
	}

	public int GetTotalCountByType(int wildType)
	{
		int num = 0;
		foreach (KeyValuePair<int, TDHomeCollectionWorld> item in TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance())
		{
			TDHomeCollectionWorld value = item.Value;
			if (value.collectionType == wildType)
			{
				TDDomain data = TDBaseTable<TDDomainTable, TDDomain, int>.GetData(value.domainId);
				if (data.domainId != 0 && IsAreaUnlocked(data.areaId))
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetUnlockedCountByType(int wildType)
	{
		int num = 0;
		HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = StoreManager.GetStore<HomeStore>()?.WorldCollectModule;
		if (homeStoreModule_WorldCollect == null)
		{
			return 0;
		}
		Dictionary<int, WorldCollectBuildData> allCollection = homeStoreModule_WorldCollect.GetAllCollection();
		if (allCollection == null)
		{
			return 0;
		}
		foreach (KeyValuePair<int, WorldCollectBuildData> item in allCollection)
		{
			TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(item.Value.BuildCollectionId);
			if (data.id != 0 && data.type == wildType)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsAreaUnlocked(int areaId)
	{
		TDArea data = TDBaseTable<TDAreaTable, TDArea, int>.GetData(areaId);
		if (data.areaId == 0)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(data.unlockCondition))
		{
			return WorldAdapter.CheckConditionIsComplete(data.unlockCondition, isGroup: true);
		}
		return true;
	}

	public List<int> GetAllWildCollectionIdByType(int wildCollectionType)
	{
		if (!bCacheWildType2HomeCollectionWorldIdListInited)
		{
			foreach (KeyValuePair<int, TDHomeCollectionWorld> item in TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetInstance())
			{
				TDHomeCollectionWorld value = item.Value;
				int collectionType = value.collectionType;
				if (!cacheWildType2HomeCollectionWorldIdListDict.TryGetValue(collectionType, out var value2))
				{
					value2 = new List<int>();
					cacheWildType2HomeCollectionWorldIdListDict.set_Item(collectionType, value2);
				}
				value2.Add(value.id);
			}
			bCacheWildType2HomeCollectionWorldIdListInited = true;
		}
		if (!cacheWildType2HomeCollectionWorldIdListDict.TryGetValue(wildCollectionType, out var value3))
		{
			return new List<int>();
		}
		return value3;
	}

	public bool IsWildCollectionUnlockProduct(int buildingCollectionId)
	{
		TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(buildingCollectionId);
		if (data.id == 0 || data.buffParamsId == null)
		{
			return false;
		}
		foreach (int item in data.buffParamsId)
		{
			TDHomeBuffParams data2 = TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetData(item);
			if (data2.id == 0 || data2.buffId == null)
			{
				continue;
			}
			foreach (int item2 in data2.buffId)
			{
				if (item2 == 2028 || item2 == 2029)
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<int> GetWildCollectionUnlockProducts(int buildingCollectionId)
	{
		List<int> list = new List<int>();
		TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(buildingCollectionId);
		if (data.id == 0 || data.buffParamsId == null)
		{
			return list;
		}
		foreach (int item in data.buffParamsId)
		{
			TDHomeBuffParams data2 = TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetData(item);
			if (data2.id == 0 || data2.buffId == null)
			{
				continue;
			}
			bool flag = false;
			foreach (int item2 in data2.buffId)
			{
				if (item2 == 2028 || item2 == 2029)
				{
					flag = true;
					break;
				}
			}
			if (!flag || data2.buffParams == null)
			{
				continue;
			}
			foreach (List<int> buffParam in data2.buffParams)
			{
				if (buffParam != null && buffParam.Count != 0)
				{
					list.Add(buffParam.get_Item(0));
				}
			}
		}
		return list;
	}

	public void GetWildCollectionProductsByHomeCollectionId(int homeCollectionId, List<int> unlockProducts, List<int> constProducts)
	{
		List<RelatedWildCollectionInfo> list = StoreManager.GetStore<HomeStore>()?.HomeCollectModule?.GetAllRelatedWildCollections(homeCollectionId);
		if (list == null)
		{
			return;
		}
		foreach (RelatedWildCollectionInfo item in list)
		{
			if (!item.isUnlocked)
			{
				continue;
			}
			TDHomeCollectionWorld worldData = item.worldData;
			TDHomeBuildingCollection data = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(worldData.id);
			if (data.id == 0 || data.buffParamsId == null)
			{
				continue;
			}
			foreach (int item2 in data.buffParamsId)
			{
				TDHomeBuffParams data2 = TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetData(item2);
				if (data2.id == 0 || data2.buffId == null || data2.buffParams == null)
				{
					continue;
				}
				bool flag = false;
				bool flag2 = false;
				foreach (int item3 in data2.buffId)
				{
					switch (item3)
					{
					case 2028:
						flag = true;
						break;
					case 2029:
						flag2 = true;
						break;
					}
				}
				if (!flag && !flag2)
				{
					continue;
				}
				List<int> list2 = (flag ? unlockProducts : constProducts);
				foreach (List<int> buffParam in data2.buffParams)
				{
					if (buffParam != null && buffParam.Count != 0)
					{
						list2.Add(buffParam.get_Item(0));
					}
				}
			}
		}
	}
}
