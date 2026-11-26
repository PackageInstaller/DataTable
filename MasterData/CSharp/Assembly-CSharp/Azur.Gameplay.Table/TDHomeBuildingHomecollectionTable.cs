using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDHomeBuildingHomecollectionTable : TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>
{
	private Dictionary<int, int> m_GroupId2Id;

	protected override string tableName => "home_building_homecollection";

	protected override string fingerprint => "f336e0dd0beb9a4908ac6ae5ef6a6287";

	protected override void ClearExtend()
	{
		m_GroupId2Id = null;
	}

	private static List<int> GetPlanProducts(uint planId)
	{
		List<int> list = new List<int>();
		if (planId == 0)
		{
			MJLog.LogError("GetPlanProducts: planId is 0, plan not selected!", ELogModule.Home);
			return list;
		}
		TDHomeBuildingCollectionplan data = TDBaseTable<TDHomeBuildingCollectionplanTable, TDHomeBuildingCollectionplan, int>.GetData((int)planId);
		if (data.id == 0)
		{
			MJLog.LogError("GetPlanProducts: plan not found, planId:{0}", planId, ELogModule.Home);
			return list;
		}
		if (data.products != null)
		{
			list.AddRange(data.products);
		}
		return list;
	}

	public static List<int> GetDefaultShowProducts(int buildId, uint planId, bool includeExtra = true)
	{
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		if (TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(buildId).id == 0)
		{
			MJLog.LogError("TDHomeBuildingHomecollectionTable no find this data, buildId:{0}", buildId);
			return list;
		}
		foreach (int planProduct in GetPlanProducts(planId))
		{
			int dropShowKey = GetDropShowKey(planProduct);
			if (dropShowKey != 0 && !hashSet.Contains(dropShowKey))
			{
				list.Add(planProduct);
				hashSet.Add(dropShowKey);
			}
		}
		return list;
	}

	public static List<HomeCollectionDropShow> GetAllShowProducts(int homeCollectionId, uint planId)
	{
		List<HomeCollectionDropShow> list = new List<HomeCollectionDropShow>();
		List<HomeCollectionDropShow> list2 = new List<HomeCollectionDropShow>();
		List<HomeCollectionDropShow> list3 = new List<HomeCollectionDropShow>();
		HashSet<int> productIdSet = new HashSet<int>();
		if (TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(homeCollectionId).id == 0)
		{
			MJLog.LogError("TDHomeBuildingHomecollectionTable no find this data, homeBuildingHomecollectionId:{0}", homeCollectionId);
			return list;
		}
		List<int> planProducts = GetPlanProducts(planId);
		if (planProducts.Count > 0)
		{
			AddDropShowsFromProducts(planProducts, productIdSet, list, list2);
		}
		AddWildCollectionDropShows(homeCollectionId, planId, productIdSet, list, list3);
		list.AddRange(list2);
		list.AddRange(list3);
		return list;
	}

	private static void AddDropShowsFromProducts(IEnumerable<int> productIds, HashSet<int> productIdSet, List<HomeCollectionDropShow> unlockList, List<HomeCollectionDropShow> lockList)
	{
		foreach (int productId in productIds)
		{
			TDProductsCollection data = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(productId);
			int dropShowKeyByTD = GetDropShowKeyByTD(data);
			if (dropShowKeyByTD != 0 && !productIdSet.Contains(dropShowKeyByTD))
			{
				bool flag = data.dropUnlockLevelShow <= 1;
				HomeCollectionDropShow item = new HomeCollectionDropShow
				{
					productCollectionId = productId,
					bIsUnlocked = flag,
					bIsFromWildCollection = false
				};
				if (flag)
				{
					unlockList.Add(item);
				}
				else
				{
					lockList.Add(item);
				}
				productIdSet.Add(dropShowKeyByTD);
			}
		}
	}

	private static void AddWildCollectionDropShows(int homeCollectionId, uint planId, HashSet<int> productIdSet, List<HomeCollectionDropShow> unlockList, List<HomeCollectionDropShow> firstWildUnlockDropShows)
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		List<RelatedWildCollectionInfo> allRelatedWildCollections = store.HomeCollectModule.GetAllRelatedWildCollections(homeCollectionId);
		allRelatedWildCollections.Sort((RelatedWildCollectionInfo infoA, RelatedWildCollectionInfo infoB) => (infoA.isUnlocked != infoB.isUnlocked) ? ((!infoA.isUnlocked) ? 1 : (-1)) : infoA.worldData.id.CompareTo(infoB.worldData.id));
		for (int num = 0; num < allRelatedWildCollections.Count; num++)
		{
			RelatedWildCollectionInfo relatedWildCollectionInfo = allRelatedWildCollections.get_Item(num);
			TDHomeBuildingCollection tDHomeBuildingCollection = ((!relatedWildCollectionInfo.isUnlocked) ? TDHomeBuildingCollectionTable.OnGetConfigByCollectBuildId(relatedWildCollectionInfo.worldData.id, 1) : TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(store.WorldCollectModule.OnGetDataByCollectBuildId(relatedWildCollectionInfo.worldData.id).BuildCollectionId));
			if (tDHomeBuildingCollection.id == 0 || tDHomeBuildingCollection.buffParamsId == null)
			{
				continue;
			}
			foreach (int item2 in tDHomeBuildingCollection.buffParamsId)
			{
				TDHomeBuffParams data = TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetData(item2);
				if (data.id == 0 || data.buffId == null)
				{
					continue;
				}
				List<List<int>> buffCondition = data.buffCondition;
				if (buffCondition != null && buffCondition.Count > 0)
				{
					bool flag = false;
					bool flag2 = false;
					foreach (List<int> item3 in buffCondition)
					{
						if (item3 != null && item3.Count >= 2 && item3.get_Item(0) == 2036)
						{
							flag2 = true;
							if (planId == (uint)item3.get_Item(1))
							{
								flag = true;
								break;
							}
						}
					}
					if (flag2 && !flag)
					{
						continue;
					}
				}
				foreach (int item4 in data.buffId)
				{
					if ((item4 != 2028 && item4 != 2029) || data.buffParams == null)
					{
						continue;
					}
					foreach (List<int> buffParam in data.buffParams)
					{
						if (buffParam == null || buffParam.Count == 0)
						{
							continue;
						}
						int num2 = buffParam.get_Item(0);
						int dropShowKeyByTD = GetDropShowKeyByTD(TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(num2));
						if (dropShowKeyByTD == 0 || productIdSet.Contains(dropShowKeyByTD))
						{
							continue;
						}
						bool isUnlocked = relatedWildCollectionInfo.isUnlocked;
						if (isUnlocked || firstWildUnlockDropShows.Count <= 0 || firstWildUnlockDropShows.get_Item(0).homeCollectionWorldId == relatedWildCollectionInfo.worldData.id)
						{
							HomeCollectionDropShow item = new HomeCollectionDropShow
							{
								productCollectionId = num2,
								bIsUnlocked = isUnlocked,
								bIsFromWildCollection = true,
								homeCollectionWorldId = relatedWildCollectionInfo.worldData.id
							};
							if (isUnlocked)
							{
								unlockList.Add(item);
							}
							else
							{
								firstWildUnlockDropShows.Add(item);
							}
							productIdSet.Add(dropShowKeyByTD);
						}
					}
				}
			}
		}
	}

	private static int GetDropShowKey(int productId)
	{
		TDProductsCollection data = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(productId);
		if (data.id == 0)
		{
			return 0;
		}
		string dropShow = data.dropShow;
		List<List<int>> retList = new List<List<int>>();
		dropShow.ToListList(ref retList);
		if (retList.Count > 0 && retList.get_Item(0).Count > 1)
		{
			return retList.get_Item(0).get_Item(1);
		}
		return 0;
	}

	private static int GetDropShowKeyByTD(TDProductsCollection tdProductCollection)
	{
		if (tdProductCollection.id == 0)
		{
			return 0;
		}
		string dropShow = tdProductCollection.dropShow;
		List<List<int>> retList = new List<List<int>>();
		dropShow.ToListList(ref retList);
		if (retList.Count > 0 && retList.get_Item(0).Count > 1)
		{
			return retList.get_Item(0).get_Item(1);
		}
		return 0;
	}

	public static int GetHomeCollectionExpGains(int buildId, ulong petGuid, int homeBuildingHomeCollectionId, uint planId)
	{
		float num = 0f;
		if (petGuid == 0L)
		{
			return Mathf.RoundToInt(num);
		}
		foreach (TDHomeDrop item in GetHomeLevelExpDrop(buildId, planId))
		{
			int dropTime = item.dropTime;
			if (dropTime != 0)
			{
				float num2 = 3600f / (float)dropTime;
				float num3 = (float)item.minValue * num2;
				num += num3;
			}
		}
		return Mathf.RoundToInt(num);
	}

	public static List<TDHomeDrop> GetHomeLevelExpDrop(int buildId, uint planId)
	{
		List<TDHomeDrop> list = new List<TDHomeDrop>();
		foreach (int planProduct in GetPlanProducts(planId))
		{
			TDHomeDrop data = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(planProduct).homeDropId);
			if (HomeUtil.IsHomeLevelExp((uint)data.itemType, (uint)data.itemId.SafeGetData(0)))
			{
				list.Add(data);
			}
		}
		return list;
	}

	public static int GetHomeCollectionExpGainsWithBuff(int buildId, ulong petGuid, int homeBuildingHomeCollectionId, uint planId)
	{
		float num = 0f;
		if (TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(buildId).id == 0)
		{
			MJLog.LogError("TDHomeBuildingHomecollectionTable no find this data, buildId:{0}", buildId);
			return Mathf.RoundToInt(num);
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (petGuid == 0L)
		{
			return Mathf.RoundToInt(num);
		}
		foreach (int planProduct in GetPlanProducts(planId))
		{
			list.Add(planProduct);
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		store.WorldCollectModule.GetWildCollectionProductsByHomeCollectionId(homeBuildingHomeCollectionId, list, list2);
		HomeCollectionBuffContext ctx = store.HomeBuffModule.PrepareBuffContext(homeBuildingHomeCollectionId, petGuid, planId);
		foreach (int item in list)
		{
			TDProductsCollection data = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(item);
			if (data.id != 0)
			{
				int rareDropTime = data.rareDropTime;
				if (rareDropTime != 0)
				{
					float num2 = HomeStoreModule_HomeBuff.CalcTimeWithContext(rareDropTime, item, in ctx);
					float num3 = 3600f / num2;
					TDHomeDrop data2 = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(data.homeDropId);
					int home_exp = data2.home_exp;
					float num4 = (float)data2.rate / 10000f;
					float num5 = (float)home_exp * num3 * num4;
					num += num5;
				}
			}
		}
		foreach (int item2 in list2)
		{
			TDProductsCollection data3 = TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(item2);
			if (data3.id != 0)
			{
				int rareDropTime2 = data3.rareDropTime;
				if (rareDropTime2 != 0)
				{
					float num6 = 3600f / (float)rareDropTime2;
					TDHomeDrop data4 = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(data3.homeDropId);
					int home_exp2 = data4.home_exp;
					float num7 = (float)data4.rate / 10000f;
					num += (float)home_exp2 * num6 * num7;
				}
			}
		}
		return Mathf.RoundToInt(num);
	}

	public static int GetDefaultHomeCollectionIdByGroupId(int groupId)
	{
		if (TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().m_GroupId2Id == null)
		{
			TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().EnsureDataParsed();
			TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().m_GroupId2Id = new Dictionary<int, int>();
			Dictionary<int, int> groupId2Id = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().m_GroupId2Id;
			foreach (KeyValuePair<int, TDHomeBuildingHomecollection> item in TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance())
			{
				TDHomeBuildingHomecollection value = item.Value;
				int groupId2 = value.groupId;
				if (!groupId2Id.TryGetValue(groupId2, out var _))
				{
					groupId2Id.set_Item(groupId2, value.id);
				}
			}
		}
		if (TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetInstance().m_GroupId2Id.TryGetValue(groupId, out var value3))
		{
			return value3;
		}
		MJLog.LogError("TDHomeBuildingHomecollection no find this data, groupId:{0}", groupId);
		return 0;
	}

	protected override TDHomeBuildingHomecollection OnGenData(TDHomeBuildingHomecollection data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(27)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "petCapacity", 2 },
			{ "petSize", 3 },
			{ "isNeedPet", 4 },
			{ "frameTexture", 5 },
			{ "pixelIcon", 6 },
			{ "time", 7 },
			{ "revenuetime", 8 },
			{ "miniIcon", 9 },
			{ "icon", 10 },
			{ "name", 11 },
			{ "laborType", 12 },
			{ "planID", 13 },
			{ "productsTimeMutiple", 14 },
			{ "type", 15 },
			{ "petPosition", 16 },
			{ "petRotation", 17 },
			{ "cameraDistance", 18 },
			{ "cameraVerticalAngle", 19 },
			{ "cameraHorizontalAngle", 20 },
			{ "objectOffset", 21 },
			{ "storageMax", 22 },
			{ "decoration", 23 },
			{ "collectionlimit", 24 },
			{ "collectionlatticelimit", 25 },
			{ "collectiontype", 26 }
		};
	}
}
