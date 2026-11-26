using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_HomeCollect : HomeStoreModuleBase
{
	private const int COLLECTION_LIMIT = 24;

	private const int COLLECTION_LATTICE_LIMIT = 999;

	private Dictionary<uint, HomeCollectBuildData> m_Guid2HomeCollectData;

	public override void OnInit()
	{
	}

	public override void OnSyncHomeStore(SCHomeSync data)
	{
		if (m_Guid2HomeCollectData == null)
		{
			m_Guid2HomeCollectData = new Dictionary<uint, HomeCollectBuildData>(10);
		}
		foreach (WorldMapHomeBuild homeBuild in data.homeBuilds)
		{
			if (homeBuild.buildType != 24)
			{
				continue;
			}
			uint guid = homeBuild.guid;
			if (homeBuild.collectBuildData != null)
			{
				if (m_Guid2HomeCollectData.TryGetValue(guid, out var value))
				{
					value.Populate(homeBuild);
				}
				else
				{
					value = new HomeCollectBuildData();
					value.Populate(homeBuild);
					m_Guid2HomeCollectData.Add(guid, value);
				}
				EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeHomeCollectRefreshCollection, VarList.Get() < guid);
			}
		}
		if (data.delBuilds != null)
		{
			uint[] delBuilds = data.delBuilds;
			foreach (uint key in delBuilds)
			{
				m_Guid2HomeCollectData.Remove(key);
			}
		}
	}

	public override void OnClear()
	{
		m_Guid2HomeCollectData = null;
	}

	public Dictionary<uint, HomeCollectBuildData> GetAllCollection()
	{
		return m_Guid2HomeCollectData;
	}

	public HomeCollectBuildData GetDataByBuildGuid(uint buildGuid)
	{
		if (m_Guid2HomeCollectData == null)
		{
			return null;
		}
		m_Guid2HomeCollectData.TryGetValue(buildGuid, out var value);
		return value;
	}

	public bool OnHadCanReceiveReward()
	{
		if (m_Guid2HomeCollectData == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, HomeCollectBuildData> guid2HomeCollectDatum in m_Guid2HomeCollectData)
		{
			if (guid2HomeCollectDatum.Value.CanReceiveReward())
			{
				return true;
			}
		}
		return false;
	}

	public int GetMaxCollectionLimit(int homeCollectionBuildId)
	{
		TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(homeCollectionBuildId);
		if (data == null)
		{
			return 0;
		}
		int num = data.collectionlimit;
		List<RelatedWildCollectionInfo> allRelatedWildCollections = GetAllRelatedWildCollections(homeCollectionBuildId);
		HomeStore store = StoreManager.GetStore<HomeStore>();
		for (int i = 0; i < allRelatedWildCollections.Count; i++)
		{
			RelatedWildCollectionInfo relatedWildCollectionInfo = allRelatedWildCollections.get_Item(i);
			if (!relatedWildCollectionInfo.isUnlocked)
			{
				continue;
			}
			TDHomeBuildingCollection data2 = TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(store.WorldCollectModule.OnGetDataByCollectBuildId(relatedWildCollectionInfo.worldData.id).BuildCollectionId);
			if (data2.id == 0 || data2.buffParamsId == null)
			{
				continue;
			}
			foreach (int item in data2.buffParamsId)
			{
				TDHomeBuffParams data3 = TDBaseTable<TDHomeBuffParamsTable, TDHomeBuffParams, int>.GetData(item);
				if (data3.id == 0 || data3.buffId == null)
				{
					continue;
				}
				bool flag = false;
				foreach (int item2 in data3.buffId)
				{
					if (item2 == 4006)
					{
						flag = true;
						break;
					}
				}
				if (!flag || data3.buffCondition == null)
				{
					continue;
				}
				bool flag2 = false;
				foreach (List<int> item3 in data3.buffCondition)
				{
					if (item3 != null && item3.Count >= 2 && item3.get_Item(0) == 2034 && TDHomeBuildingHomecollectionTable.GetDefaultHomeCollectionIdByGroupId(item3.get_Item(1)) == homeCollectionBuildId)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2 || data3.buffParams == null)
				{
					continue;
				}
				foreach (List<int> buffParam in data3.buffParams)
				{
					if (buffParam != null && buffParam.Count != 0)
					{
						num += buffParam.get_Item(0);
					}
				}
			}
		}
		return num;
	}

	private int GetCollectionLatticeLimit(int homeCollectionBuildId)
	{
		TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(homeCollectionBuildId);
		if (data != null)
		{
			return data.collectionlatticelimit;
		}
		return 0;
	}

	public List<CollectRewardItem> GetCollectCommonItemRewardList(uint buildGuid, bool excludeExp = false)
	{
		bool isOccupiedFull;
		return GetCollectCommonItemRewardList(buildGuid, out isOccupiedFull, excludeExp);
	}

	public List<CollectRewardItem> GetCollectCommonItemRewardList(uint buildGuid, out bool isOccupiedFull, bool excludeExp = false)
	{
		isOccupiedFull = false;
		List<CollectRewardItem> list = new List<CollectRewardItem>();
		HomeCollectBuildData dataByBuildGuid = GetDataByBuildGuid(buildGuid);
		if (dataByBuildGuid?.CollectItemList == null)
		{
			return list;
		}
		int collectionLatticeLimit = GetCollectionLatticeLimit(dataByBuildGuid.HomeCollectionId);
		Dictionary<int, int> homeCollectionSpecialItemLimit = HomeConst.GetHomeCollectionSpecialItemLimit();
		bool flag = false;
		foreach (HomeWorldCollectItem collectItem in dataByBuildGuid.CollectItemList)
		{
			if (collectItem.ItemNum <= 0 || (excludeExp && HomeUtil.IsHomeLevelExp((uint)collectItem.ItemType, (uint)collectItem.ItemId)))
			{
				continue;
			}
			int num = collectionLatticeLimit;
			if (homeCollectionSpecialItemLimit != null && homeCollectionSpecialItemLimit.TryGetValue(collectItem.ItemType, out var value))
			{
				num = value;
			}
			if (num > 0 && collectItem.ItemNum % num == 0)
			{
				flag = true;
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
		if (flag)
		{
			int maxCollectionLimit = GetMaxCollectionLimit(dataByBuildGuid.HomeCollectionId);
			isOccupiedFull = list.Count >= maxCollectionLimit;
		}
		return list;
	}

	public bool IsCanCollectCommonItemReward(uint buildGuid)
	{
		HomeCollectBuildData dataByBuildGuid = GetDataByBuildGuid(buildGuid);
		if (dataByBuildGuid?.CollectItemList == null)
		{
			return false;
		}
		if (CheckCollectCurrencyExceedState(buildGuid) == ECurrencyExceedState.AllFull)
		{
			return false;
		}
		foreach (HomeWorldCollectItem collectItem in dataByBuildGuid.CollectItemList)
		{
			if (collectItem.ItemNum > 0 && !HomeUtil.IsHomeLevelExp((uint)collectItem.ItemType, (uint)collectItem.ItemId))
			{
				return true;
			}
		}
		return false;
	}

	public int GetCollectRewardExp(uint buildGuid)
	{
		HomeCollectBuildData dataByBuildGuid = GetDataByBuildGuid(buildGuid);
		if (dataByBuildGuid?.CollectItemList == null)
		{
			return 0;
		}
		return dataByBuildGuid.GetCollectRewardExp();
	}

	public bool IsBuildCollectFull(uint buildGuid)
	{
		if (GetDataByBuildGuid(buildGuid) == null)
		{
			return false;
		}
		GetCollectCommonItemRewardList(buildGuid, out var isOccupiedFull);
		return isOccupiedFull;
	}

	public bool CheckCanFixCollectionBuilding(uint guid)
	{
		foreach (RewardData item in DataUtil.ParseRewardConfig(TDHomeBuildingCollectionTable.OnGetConfigByCollectBuildId((int)guid, 1).material))
		{
			if (AzurWorld.ItemMgr.GetItemNum(item.itemType, item.itemId) < item.itemNum)
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("notice_shortageMaterial"));
				return false;
			}
		}
		return true;
	}

	public void ReqBuildCollect(uint guid, uint sourceBuild, OnNetMsgCallback callback)
	{
		CSCollectBuildCreate cSCollectBuildCreate = new CSCollectBuildCreate();
		cSCollectBuildCreate.collectId = guid;
		cSCollectBuildCreate.sourceBuild = sourceBuild;
		NetManager.SendMessage(CSProtoIDType.CSProtoCollectBuildCreate, cSCollectBuildCreate, callback, isMask: false);
	}

	public void ReqSwitchProduct(uint buildGuid, uint planId, OnNetMsgCallback callback)
	{
		HomeCollectBuildData dataByBuildGuid = GetDataByBuildGuid(buildGuid);
		if (dataByBuildGuid == null)
		{
			MJLog.LogError("ReqSwitchProduct: collectBuild not found, buildGuid:{0}", buildGuid, ELogModule.Home);
			return;
		}
		int homeCollectionPlanChangeCD = HomeConst.GetHomeCollectionPlanChangeCD();
		int switchProductRemainCD = dataByBuildGuid.GetSwitchProductRemainCD(homeCollectionPlanChangeCD);
		if (switchProductRemainCD > 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("notice_homecollect_plan_change", switchProductRemainCD));
			return;
		}
		dataByBuildGuid.MarkSwitchDirty();
		CSCollectSwitchProduct cSCollectSwitchProduct = new CSCollectSwitchProduct();
		cSCollectSwitchProduct.buildGuid = buildGuid;
		cSCollectSwitchProduct.productChooseId = planId;
		OnNetMsgCallback callback2 = (int errorCode, object msgObj) =>
		{
			callback?.Invoke(errorCode, msgObj);
		};
		NetManager.SendMessage(CSProtoIDType.CSProtoHomeCollectBuildSwitchProduct, cSCollectSwitchProduct, callback2, isMask: false);
	}

	public void ReqCollectTarget(uint buildGuid, OnNetMsgCallback customCallback, bool showRewards = true)
	{
		if (customCallback == null)
		{
			customCallback = (int errorCode, object msgObj) =>
			{
				AliveVoiceManager.PlayEntityVoice("Home_GatheringComplete", isDefaultHero: true);
			};
		}
		switch (CheckCollectCurrencyExceedState(buildGuid))
		{
		case ECurrencyExceedState.None:
			DoReqCollect(buildGuid, customCallback, showRewards);
			break;
		case ECurrencyExceedState.Partial:
		{
			PageCommonTipParams pageCommonTipParams2 = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams2.txtTitle = TDWordsTable.GetValue("notice_home_elementcurrencystore_reachlimit_title");
			pageCommonTipParams2.txtContent = TDWordsTable.GetValue("notice_home_elementcurrencystore_partialreceive");
			pageCommonTipParams2.confirmCallback = () =>
			{
				DoReqCollect(buildGuid, customCallback, showRewards);
			};
			GameUtil.ShowCommonTip(pageCommonTipParams2);
			break;
		}
		case ECurrencyExceedState.AllFull:
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("notice_home_elementcurrencystore_reachlimit_title");
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("notice_home_elementcurrencystore_declinereceive");
			GameUtil.ShowCommonTip(pageCommonTipParams);
			break;
		}
		}
	}

	private void DoReqCollect(uint buildGuid, OnNetMsgCallback customCallback, bool showRewards)
	{
		List<uint> list = new List<uint> { buildGuid };
		CSCollectGetReward data = new CSCollectGetReward
		{
			guids = list.ToArray()
		};
		OnNetMsgCallback callback = (int errorCode, object msgObj) =>
		{
			if (errorCode == 0)
			{
				Rewards rewards = msgObj as Rewards;
				if ((rewards.rewards != null) & showRewards)
				{
					HomeUtil.OnHandleShowHomeRewardShowType(errorCode, rewards, 1);
				}
				customCallback?.Invoke(errorCode, msgObj);
			}
		};
		NetManager.SendMessage(CSProtoIDType.CSProtoCollectGetReward, data, callback, isMask: false);
	}

	public bool IsElementAltar(uint buildGuid)
	{
		HomeCollectBuildData dataByBuildGuid = GetDataByBuildGuid(buildGuid);
		if (dataByBuildGuid == null)
		{
			return false;
		}
		TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(dataByBuildGuid.HomeCollectionId);
		if (data.id == 0)
		{
			return false;
		}
		return data.groupId == 13004;
	}

	public ECurrencyExceedState CheckCollectCurrencyExceedState(uint buildGuid)
	{
		if (!IsElementAltar(buildGuid))
		{
			return ECurrencyExceedState.None;
		}
		HomeCollectBuildData dataByBuildGuid = GetDataByBuildGuid(buildGuid);
		if (dataByBuildGuid?.CollectItemList == null)
		{
			return ECurrencyExceedState.None;
		}
		HomeStoreModule_ParticleStore particleStoreModule = StoreManager.GetStore<HomeStore>().ParticleStoreModule;
		Dictionary<int, long> dictionary = new Dictionary<int, long>();
		int num = 0;
		int num2 = 0;
		bool flag = false;
		foreach (HomeWorldCollectItem collectItem in dataByBuildGuid.CollectItemList)
		{
			if (collectItem.ItemNum <= 0 || collectItem.ItemType != 10)
			{
				continue;
			}
			int itemId = collectItem.ItemId;
			if (!particleStoreModule.IsElementCurrency(itemId))
			{
				continue;
			}
			long elementCurrencyMaxNum = AzurWorld.playerMgr.myPlayerData.GetElementCurrencyMaxNum(itemId);
			if (elementCurrencyMaxNum <= 0)
			{
				continue;
			}
			long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(itemId);
			long num3 = (dictionary.TryGetValue(itemId, out var value) ? value : 0) + collectItem.ItemNum;
			if (!dictionary.ContainsKey(itemId))
			{
				num++;
				if (particleStoreModule.IsElementCurrencyAtMax(itemId))
				{
					num2++;
				}
			}
			if (currencyNum + num3 > elementCurrencyMaxNum)
			{
				flag = true;
			}
			dictionary.set_Item(itemId, num3);
		}
		if (num == 0)
		{
			return ECurrencyExceedState.None;
		}
		if (num2 == num)
		{
			return ECurrencyExceedState.AllFull;
		}
		if (flag)
		{
			return ECurrencyExceedState.Partial;
		}
		return ECurrencyExceedState.None;
	}

	public void ReqCollectAll()
	{
	}

	public List<RelatedWildCollectionInfo> GetAllRelatedWildCollections(int homeCollectionId)
	{
		List<RelatedWildCollectionInfo> list = new List<RelatedWildCollectionInfo>();
		TDHomeBuildingHomecollection data = TDBaseTable<TDHomeBuildingHomecollectionTable, TDHomeBuildingHomecollection, int>.GetData(homeCollectionId);
		if (data.id == 0 || data.collectiontype == null)
		{
			return list;
		}
		HomeStoreModule_WorldCollect homeStoreModule_WorldCollect = StoreManager.GetStore<HomeStore>()?.WorldCollectModule;
		if (homeStoreModule_WorldCollect == null)
		{
			return list;
		}
		foreach (int item in data.collectiontype)
		{
			foreach (int item2 in homeStoreModule_WorldCollect.GetAllWildCollectionIdByType(item))
			{
				TDHomeCollectionWorld data2 = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(item2);
				if (data2.id != 0)
				{
					bool isUnlocked = homeStoreModule_WorldCollect.OnGetDataByCollectBuildId(data2.id) != null;
					list.Add(new RelatedWildCollectionInfo
					{
						worldData = data2,
						isUnlocked = isUnlocked
					});
				}
			}
		}
		return list;
	}

	public bool LuaGetHomeCollectionIsWorking(uint buildGuid)
	{
		HomeCollectBuildData dataByBuildGuid = GetDataByBuildGuid(buildGuid);
		if (dataByBuildGuid == null)
		{
			return false;
		}
		ulong petGuid = dataByBuildGuid.PetGuid;
		PetData petItem = AzurWorld.petMgr.GetPetItem(petGuid);
		if (petItem == null)
		{
			return false;
		}
		bool isWorking = dataByBuildGuid.IsWorking;
		bool flag = petItem?.workPause ?? false;
		GetCollectCommonItemRewardList(buildGuid, out var isOccupiedFull);
		if (isOccupiedFull)
		{
			return false;
		}
		if (flag)
		{
			return false;
		}
		return isWorking;
	}
}
