using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Core.MMap;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Manager.Reward;
using Lens.Gameplay.UI.Util;
using LitJson;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_Product : HomeStoreModuleBase
{
	private ProductCombineLink combineLink = new ProductCombineLink();

	private HomeStoreProductData homeStoreProductData = new HomeStoreProductData();

	private readonly Dictionary<int, int> m_frameCachedInProductBuildCount = new Dictionary<int, int>();

	private int m_buildCountCacheFrame = -1;

	private readonly Dictionary<int, bool> s_productIsBuildingReward = new Dictionary<int, bool>();

	private const string ui_notice_mount_skill = "ui_notice_mount_skill";

	private Dictionary<int, int> m_ProductHadNumRecordDic = new Dictionary<int, int>();

	private Dictionary<int, uint> m_CacheAccessorySelectedUid = new Dictionary<int, uint>();

	private Dictionary<int, Dictionary<int, int>> m_CacheViewIndex2GroupDataIndex = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<uint, Dictionary<int, int>> m_CachedProduceOnceTime = new Dictionary<uint, Dictionary<int, int>>();

	private readonly List<int> m_CurBuildingIdList = new List<int>();

	private readonly Dictionary<int, Dictionary<int, List<ProductConfigData>>> m_CachedBuildingIdAndTabId2ProductConfigDataList = new Dictionary<int, Dictionary<int, List<ProductConfigData>>>();

	private readonly List<QuickProductConfigData> m_CachedQuickProductConfigDataList = new List<QuickProductConfigData>();

	private bool m_QuickProductConfigDataPreloaded;

	private readonly Dictionary<int, RewardData> m_CachedProductRewardItemData = new Dictionary<int, RewardData>();

	private readonly Dictionary<int, int> m_ProductProduceTimeConditions = new Dictionary<int, int>();

	public HomeStoreProductData GetHomeStoreProductData()
	{
		return homeStoreProductData;
	}

	public override void OnInit()
	{
		homeStoreProductData.Initialize();
		InitInfoData();
		RegisterManagerEvents();
		InitManagerData();
	}

	public override void OnClear()
	{
		homeStoreProductData.Clear();
		ClearInfoData();
		UnRegisterManagerEvents();
		ClearManagerData();
		ClearCacheData();
	}

	public void PushCombineLink(ProductCombineLinkNode node)
	{
		if (combineLink.IsMax())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_notice_mount_skill"));
		}
		else
		{
			combineLink.Add(node);
		}
	}

	public void ClearCombineLink()
	{
		combineLink.Clear();
	}

	public void PushCombineLink(LuaTable table)
	{
		if (combineLink.IsMax())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_notice_mount_skill"));
			return;
		}
		int itemID = table.SafeGet<int>("itemId");
		if (combineLink.Find((ProductCombineLinkNode productCombineLinkNode) => productCombineLinkNode.ItemID == itemID) != null)
		{
			MJLog.LogError("已有此节点：ItemID:{0}", itemID, ELogModule.Home);
			return;
		}
		int itemType = table.SafeGet<int>("itemType");
		int parentID = table.SafeGet<int>("parentId");
		int parentPageGUID = table.SafeGet<int>("parentPageGuid");
		int fromBuildingID = table.SafeGet<int>("fromBuildId");
		ProductCombineLinkNode node = new ProductCombineLinkNode
		{
			ItemID = itemID,
			ItemType = itemType,
			ParentID = parentID,
			ParentPageGUID = parentPageGUID,
			FromBuildingID = fromBuildingID
		};
		PushCombineLink(node);
	}

	public void RemoveCombineLinkToNode(LuaTable table, bool includeSelf)
	{
		ProductCombineLinkNode data = new ProductCombineLinkNode
		{
			ItemID = table.SafeGet<int>("itemId"),
			ParentID = table.SafeGet<int>("parentId"),
			ParentPageGUID = table.SafeGet<int>("parentPageGuid"),
			FromBuildingID = table.SafeGet<int>("fromBuildId")
		};
		combineLink.RemoveTo(data, includeSelf);
	}

	public void RemoveCombineLinkToNode(ProductCombineLinkNode node, bool includeSelf)
	{
		combineLink.RemoveTo(node, includeSelf);
	}

	public List<ProductCombineLinkNode> GetCombineLinkList()
	{
		return combineLink.ToList();
	}

	public void GetIsExistMaxProductLimitById(int productId, bool excludeQueue, out bool isHadMax, out int canProductMaxNum)
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
		GetIsExistMaxProductLimitByTpl(data, excludeQueue, out isHadMax, out canProductMaxNum);
	}

	public void GetIsExistMaxProductLimitByTpl(TDProducts productTpl, bool excludeQueue, out bool isHadMax, out int canProductMaxNum)
	{
		canProductMaxNum = 0;
		int maxLimit = productTpl.maxLimit;
		isHadMax = maxLimit > 0;
		if (isHadMax)
		{
			int hadProductRecordNumById = GetHadProductRecordNumById(productTpl.id);
			if (hadProductRecordNumById < maxLimit)
			{
				canProductMaxNum = maxLimit - hadProductRecordNumById;
			}
			if (canProductMaxNum > 0 && !excludeQueue)
			{
				int hadNumWithProductQueueByProductId = StoreManager.GetStore<HomeStore>().GetHadNumWithProductQueueByProductId(productTpl.id);
				canProductMaxNum -= hadNumWithProductQueueByProductId;
			}
		}
	}

	public void GetLimitForBuildingItem(int productId, out int count, out int limitCnt)
	{
		count = 0;
		limitCnt = 0;
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
		if (data == null)
		{
			return;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
		if (list == null || list.Count == 0)
		{
			return;
		}
		RewardData rewardData = list.get_Item(0);
		if ((long)rewardData.itemType == 13)
		{
			TDHomeBuilding data2 = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(rewardData.itemId, showErrorTips: false);
			if (!(data2 == null))
			{
				int groupId = data2.groupId;
				limitCnt = HomeUtil.GetBuildingCount(groupId);
				count = GetCurNumByBuildingGroupId(groupId);
			}
		}
	}

	private bool IsProductRewardHomeBuilding(int productId)
	{
		if (s_productIsBuildingReward.TryGetValue(productId, out var value))
		{
			return value;
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
		if (data.id == 0)
		{
			s_productIsBuildingReward.set_Item(productId, false);
			return false;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
		bool flag = list != null && list.Count > 0 && list.get_Item(0).itemType == 13;
		s_productIsBuildingReward.set_Item(productId, flag);
		return flag;
	}

	public int GetCurNumByBuildingGroupId(int groupId)
	{
		int num = 0;
		HomeStore store = StoreManager.GetStore<HomeStore>();
		List<int> buildingsByGroup = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetBuildingsByGroup(groupId);
		if (buildingsByGroup != null)
		{
			for (int i = 0; i < buildingsByGroup.Count; i++)
			{
				HomeBagBuildData homeBagBuildData = store.GetHomeBagBuildData(buildingsByGroup.get_Item(i));
				if (homeBagBuildData.IsValid)
				{
					num += homeBagBuildData.TotalNum;
				}
			}
		}
		EnsureBuildCountCache(store);
		if (m_frameCachedInProductBuildCount.TryGetValue(groupId, out var value))
		{
			num += value;
		}
		return num;
	}

	private void EnsureBuildCountCache(HomeStore homeStore)
	{
		int frameCount = Time.frameCount;
		if (m_buildCountCacheFrame == frameCount)
		{
			return;
		}
		m_buildCountCacheFrame = frameCount;
		m_frameCachedInProductBuildCount.Clear();
		foreach (KeyValuePair<uint, HomeBuildData> buildData in homeStore.GetBuildDatas())
		{
			List<HomeBuildProductData> products = buildData.Value.products;
			if (products == null)
			{
				continue;
			}
			for (int i = 0; i < products.Count; i++)
			{
				HomeBuildProductData homeBuildProductData = products.get_Item(i);
				if (!IsProductRewardHomeBuilding((int)homeBuildProductData.productId))
				{
					continue;
				}
				List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)homeBuildProductData.productId).rewardId);
				if (list == null || list.Count <= 0)
				{
					continue;
				}
				RewardData rewardData = list.get_Item(0);
				if (rewardData.itemType == 13)
				{
					TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(rewardData.itemId);
					int num = (int)(homeBuildProductData.totalCount + homeBuildProductData.finishCount);
					if (m_frameCachedInProductBuildCount.TryGetValue(data.groupId, out var value))
					{
						m_frameCachedInProductBuildCount.set_Item(data.groupId, value + num);
					}
					else
					{
						m_frameCachedInProductBuildCount.set_Item(data.groupId, num);
					}
				}
			}
		}
	}

	public int GetHadProductRecordNumById(int productId)
	{
		if (m_ProductHadNumRecordDic == null)
		{
			return 0;
		}
		if (!m_ProductHadNumRecordDic.TryGetValue(productId, out var value))
		{
			return 0;
		}
		return value;
	}

	public bool SetHadProductRecordNumList(LuaTable dateList)
	{
		if (dateList == null)
		{
			return false;
		}
		bool flag = false;
		foreach (int key2 in dateList.GetKeys<int>())
		{
			LuaTable luaTable = dateList.Get<LuaTable>(key2);
			if (luaTable == null)
			{
				continue;
			}
			int key = (int)luaTable.Get<uint>("product_id");
			int value = (int)luaTable.Get<uint>("craft_count");
			m_ProductHadNumRecordDic.set_Item(key, value);
			if (!flag)
			{
				TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(key);
				if (data != null && data.maxLimit > 0)
				{
					flag = true;
				}
			}
			luaTable.Dispose();
		}
		return flag;
	}

	public Dictionary<uint, List<HomeBuildProductData>> GetHomeProductMap()
	{
		Dictionary<uint, List<HomeBuildProductData>> dictionary = new Dictionary<uint, List<HomeBuildProductData>>();
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			if (buildData.Value?.products != null)
			{
				dictionary.set_Item(buildData.Key, buildData.Value.products);
			}
		}
		return dictionary;
	}

	public FastProductData GetFastProductByIndex(int index)
	{
		return homeStoreProductData.GetFastProductDataByIndex(index);
	}

	public Dictionary<int, FastProductData> GetFastProductMap()
	{
		return homeStoreProductData.GetProductGuid2FastProductDataDic();
	}

	public List<Rewards> GetFastProductRewards()
	{
		return homeStoreProductData.GetFastProductRewardsList();
	}

	public void ClearFastProductRewards()
	{
		homeStoreProductData.ClearFastProductRewardsList();
	}

	public LuaTable CheckProductCurrencyNumExceed(LuaTable productIdList, LuaTable finishNumList)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		if (productIdList == null || finishNumList == null)
		{
			return luaTable;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (int key in productIdList.GetKeys<int>())
		{
			list.Add((int)productIdList.Get<uint>(key));
			list2.Add((int)finishNumList.Get<uint>(key));
		}
		foreach (KeyValuePair<int, bool> item in CheckProductCurrencyNumExceed(list, list2))
		{
			luaTable.Set(item.Key + 1, value: true);
		}
		return luaTable;
	}

	public Dictionary<int, bool> CheckProductCurrencyNumExceed(List<int> productIdList, List<int> finishNumList)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		if (productIdList == null || finishNumList == null)
		{
			return dictionary;
		}
		Dictionary<int, long> dictionary2 = new Dictionary<int, long>();
		int num = Math.Min(productIdList.Count, finishNumList.Count);
		for (int i = 0; i < num; i++)
		{
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productIdList.get_Item(i), showErrorTips: false);
			if (data == null)
			{
				continue;
			}
			List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
			if (list == null || list.Count == 0)
			{
				continue;
			}
			RewardData rewardData = list.get_Item(0);
			if (rewardData.itemType == 10)
			{
				long num2 = (long)rewardData.itemNum * (long)finishNumList.get_Item(i);
				long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(rewardData.itemId);
				long elementCurrencyMaxNum = AzurWorld.playerMgr.myPlayerData.GetElementCurrencyMaxNum(rewardData.itemId);
				dictionary2.TryGetValue(rewardData.itemId, out var value);
				if (currencyNum + value + num2 > elementCurrencyMaxNum)
				{
					dictionary.set_Item(i, true);
				}
				else
				{
					dictionary2.set_Item(rewardData.itemId, value + num2);
				}
			}
		}
		return dictionary;
	}

	public Dictionary<int, uint> GetCacheAccessorySelectedUid()
	{
		return m_CacheAccessorySelectedUid;
	}

	public uint GetCacheAccessorySelectedUid(int itemId)
	{
		m_CacheAccessorySelectedUid.TryGetValue(itemId, out var value);
		return value;
	}

	public void SetCacheAccessorySelectedUid(int itemId, uint selectedUid)
	{
		m_CacheAccessorySelectedUid.set_Item(itemId, selectedUid);
	}

	public Dictionary<int, Dictionary<int, int>> GetCacheViewIndex2GroupDataIndex()
	{
		return m_CacheViewIndex2GroupDataIndex;
	}

	public void SetCacheViewIndex2GroupDataIndex(int itemId, int index, int itemValue)
	{
		if (!m_CacheViewIndex2GroupDataIndex.TryGetValue(itemId, out var value))
		{
			value = new Dictionary<int, int>();
			m_CacheViewIndex2GroupDataIndex.set_Item(itemId, value);
		}
		value.set_Item(index, itemValue);
	}

	public void ClearCacheData()
	{
		m_CacheAccessorySelectedUid.Clear();
		m_CacheViewIndex2GroupDataIndex.Clear();
	}

	public void ReqAccessoryProductStart(uint buildGuid, uint productId, uint ornamentGuid, Action<int> callback)
	{
		CSProductOrnament cSProductOrnament = ProtoFactory.Get<CSProductOrnament>();
		cSProductOrnament.buildGuid = buildGuid;
		cSProductOrnament.productId = productId;
		cSProductOrnament.ornamentGuid = ornamentGuid;
		NetManager.SendMessage(CSProtoIDType.CSProtoProductOrnamentStart, cSProductOrnament, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode);
		});
	}

	public void ReqNormalProductStart(uint guid, uint productId, uint count, uint[] selectMaterial, Action<int> callback)
	{
		CSProductStart cSProductStart = ProtoFactory.Get<CSProductStart>();
		cSProductStart.buildGuid = guid;
		cSProductStart.productId = productId;
		cSProductStart.count = count;
		cSProductStart.selectMaterials = selectMaterial;
		NetManager.SendMessage(CSProtoIDType.CSProtoProductStart, cSProductStart, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode);
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeProductStartCb);
		});
	}

	public void ReqProductStartImmediately(uint guid, uint productId, uint count, Action<int> callback)
	{
		CSProductStart cSProductStart = ProtoFactory.Get<CSProductStart>();
		cSProductStart.buildGuid = guid;
		cSProductStart.productId = productId;
		cSProductStart.count = count;
		NetManager.SendMessage(CSProtoIDType.CSProtoProductStart, cSProductStart, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode);
		});
	}

	public void ReqProductFinish(uint buildingGuid, Action<int, SCProductFinish> callback)
	{
		CSProductsOps cSProductsOps = ProtoFactory.Get<CSProductsOps>();
		cSProductsOps.guid = buildingGuid;
		cSProductsOps.isAll = true;
		NetManager.SendMessage(CSProtoIDType.CSProtoProductFinish, cSProductsOps, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData as SCProductFinish);
		});
	}

	public void ReqProductFinishByPGuidList(uint buildingGuid, uint[] productGuids, Action<int, SCProductFinish> callback)
	{
		CSProductsOps cSProductsOps = ProtoFactory.Get<CSProductsOps>();
		cSProductsOps.guid = buildingGuid;
		cSProductsOps.productGuids = productGuids;
		cSProductsOps.isAll = false;
		NetManager.SendMessage(CSProtoIDType.CSProtoProductFinish, cSProductsOps, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode, msgData as SCProductFinish);
		});
	}

	public void ReqProductCancel(uint buildingGuid, uint[] productGuids, Action<int> callback)
	{
		CSProductsOps cSProductsOps = ProtoFactory.Get<CSProductsOps>();
		cSProductsOps.guid = buildingGuid;
		cSProductsOps.productGuids = productGuids;
		cSProductsOps.isAll = false;
		NetManager.SendMessage(CSProtoIDType.CSProtoProductCancel, cSProductsOps, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode);
		});
	}

	public void ReqSimpleProductStart(uint productId, uint count, uint[] selectMaterial, Action callback)
	{
		CSProductStart cSProductStart = ProtoFactory.Get<CSProductStart>();
		cSProductStart.buildGuid = 0u;
		cSProductStart.productId = productId;
		cSProductStart.count = count;
		cSProductStart.selectMaterials = selectMaterial;
		NetManager.SendMessage(CSProtoIDType.CSProtoSimpleProductStart, cSProductStart, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke();
			}
		});
	}

	public void ReqSimpleProductCancel(uint index, Action callback)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = index;
		NetManager.SendMessage(CSProtoIDType.CSProtoSimpleProductCancel, cSUint, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke();
			}
		});
	}

	public void OnSyncHomeFormulaInfo(List<HomeFormulaInfo> formulaList)
	{
		if (formulaList == null || formulaList.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (HomeFormulaInfo formula in formulaList)
		{
			int productId = (int)formula.productId;
			int craftCount = (int)formula.craftCount;
			m_ProductHadNumRecordDic.set_Item(productId, craftCount);
			if (!flag)
			{
				TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
				if (data != null && data.maxLimit > 0)
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeProductMaxLimitFormulaRefresh);
			LuaShitManager.L_ProductStore.DoAction("call", "productStore_refreshMaxLimitProductFormulaInfo");
		}
	}

	public void OnPetHandingProductSync_6550(int errorCode, SCPetHandingProduct data)
	{
		OnPetFinishProduct(errorCode, data);
	}

	private void OnPetFinishProduct(int errorCode, SCPetHandingProduct data)
	{
		if (errorCode == 0 && data != null && data.reward != null)
		{
			ShowPetFinishMsg(data.petGuid, data.reward);
		}
	}

	public void ReqCook(uint guid, uint cookId, uint count, uint[] itemIds, uint[] itemNums, Action<int> callback)
	{
		CSCookRequest cSCookRequest = ProtoFactory.Get<CSCookRequest>();
		cSCookRequest.buildGuid = guid;
		cSCookRequest.cookId = cookId;
		cSCookRequest.cookCount = count;
		if (itemIds != null && itemNums != null)
		{
			int num = ((itemIds.Length < itemNums.Length) ? itemIds.Length : itemNums.Length);
			for (int i = 0; i < num; i++)
			{
				SimpleItem simpleItem = ProtoFactory.Get<SimpleItem>();
				simpleItem.itemId = itemIds[i];
				simpleItem.itemNum = itemNums[i];
				cSCookRequest.cookMaterials.Add(simpleItem);
			}
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoCookRequest, cSCookRequest, (int errorCode, object msgData) =>
		{
			callback?.Invoke(errorCode);
		});
	}

	private void InitInfoData()
	{
		m_ProductHadNumRecordDic.Clear();
		m_CacheAccessorySelectedUid.Clear();
		m_CacheViewIndex2GroupDataIndex.Clear();
	}

	private void ClearInfoData()
	{
		m_ProductHadNumRecordDic.Clear();
		m_CacheAccessorySelectedUid.Clear();
		m_CacheViewIndex2GroupDataIndex.Clear();
	}

	public void InitManagerData()
	{
		m_CachedProduceOnceTime.Clear();
		m_CurBuildingIdList.Clear();
		m_CachedBuildingIdAndTabId2ProductConfigDataList.Clear();
		m_CachedQuickProductConfigDataList.Clear();
		m_QuickProductConfigDataPreloaded = false;
		m_CachedProductRewardItemData.Clear();
	}

	public void ClearManagerData()
	{
		ResetCachedData();
		m_CurBuildingIdList.Clear();
		m_CachedBuildingIdAndTabId2ProductConfigDataList.Clear();
		m_CachedQuickProductConfigDataList.Clear();
		m_QuickProductConfigDataPreloaded = false;
		m_CachedProductRewardItemData.Clear();
	}

	public void ResetCachedData()
	{
		m_CachedProduceOnceTime.Clear();
	}

	public void RegisterManagerEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildAdd, OnHomeBuildSync);
		UIManager.RegisterEvent(EUIStatus.Showed, OnEventMessageUIShowed);
		UIManager.RegisterEvent(EUIStatus.Closed, OnEventMessageUIClosed);
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.refreshPet, OnRefreshPetDatasEvent);
		EventAdapter<ETechnologyEvent>.instance.RegisterEvent(ETechnologyEvent.SyncTechInfo, OnRefreshTechnologyEvent);
	}

	public void UnRegisterManagerEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildAdd, OnHomeBuildSync);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnEventMessageUIShowed);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnEventMessageUIClosed);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.refreshPet, OnRefreshPetDatasEvent);
		EventAdapter<ETechnologyEvent>.instance.UnregisterEvent(ETechnologyEvent.SyncTechInfo, OnRefreshTechnologyEvent);
	}

	private void OnHomeBuildSync(EHomeStoreEvent id, VarList args = null)
	{
		ResetCachedData();
		PreloadAllProductConfigDataForBuildingByCurHomeBuildingIdList();
	}

	private void OnEventMessageUIShowed(EUIStatus euiStatus, VarList varList)
	{
		OnEventMessageUIShowed(varList.GetString(0));
	}

	public void OnEventMessageUIShowed(string pageName)
	{
		if (pageName == "pageMainCity")
		{
			OnShowAllFastProductRewards();
		}
	}

	private void OnEventMessageUIClosed(EUIStatus euiStatus, VarList varList)
	{
		if (varList.GetString(0) == "pageReward")
		{
			OnShowAllFastProductRewards();
		}
	}

	private void OnRefreshPetDatasEvent(EPetStoreEvent id, VarList args = null)
	{
		OnRefreshPetDatas();
	}

	private void OnRefreshTechnologyEvent(ETechnologyEvent id, VarList args = null)
	{
		OnRefreshTechnology();
	}

	public void OnRefreshPetDatas()
	{
		ResetCachedData();
	}

	public void OnRefreshTechnology()
	{
		ResetCachedData();
	}

	public void ReqCancelProduct(uint buildingGuid, uint productGuid, Action callback)
	{
		ReqProductCancel(buildingGuid, new uint[1] { productGuid }, (int errorCode) =>
		{
			if (errorCode == 0)
			{
				callback?.Invoke();
			}
			else
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_product_get_receive_first"));
			}
		});
	}

	public void ReqCollectProduct(uint buildingGuid, bool ignoreShowReward = false, Action<bool, uint[]> tipCallBack = null, Action<int, SCProductFinish> responseCallback = null)
	{
		List<ProductQueueData> produceQueueForBuilding = GetProduceQueueForBuilding(buildingGuid);
		if (produceQueueForBuilding == null || produceQueueForBuilding.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		List<int> sendProductList = new List<int>();
		List<int> list2 = new List<int>();
		List<uint> list3 = new List<uint>();
		for (int i = 0; i < produceQueueForBuilding.Count; i++)
		{
			HomeBuildProductData productData = produceQueueForBuilding.get_Item(i).ProductData;
			if (!produceQueueForBuilding.get_Item(i).IsEmpty && productData != null && productData.productId != 0 && productData.finishCount != 0)
			{
				list.Add((int)productData.productId);
				sendProductList.Add((int)productData.productId);
				list2.Add((int)productData.finishCount);
				list3.Add(productData.guid);
			}
		}
		Action<int, SCProductFinish> processCallback = (int errorCode, SCProductFinish rspData) =>
		{
			responseCallback?.Invoke(errorCode, rspData);
			if (errorCode == 0 && rspData != null)
			{
				HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
				if (buildData != null)
				{
					TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildData.buildId, showErrorTips: false);
					if (data.id > 0)
					{
						int groupId = data.groupId;
						VarList varList = VarList.Get() < groupId < sendProductList;
						EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeProductFinishGuide, varList);
						LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
						for (int j = 0; j < sendProductList.Count; j++)
						{
							luaTable.Set(j + 1, sendProductList.get_Item(j));
						}
						LuaShitManager.L_ProductStore.DoAction("call", "productStore_productFinishGuide", groupId, luaTable);
					}
				}
			}
		};
		Dictionary<int, bool> dictionary = CheckProductCurrencyNumExceed(list, list2);
		if (dictionary.Count > 0)
		{
			List<uint> sendGuidList = new List<uint>();
			sendProductList.Clear();
			for (int num = 0; num < list3.Count; num++)
			{
				if (!dictionary.ContainsKey(num))
				{
					sendGuidList.Add(list3.get_Item(num));
					sendProductList.Add(list.get_Item(num));
				}
			}
			GameUtil.ShowCommonTip(new PageCommonTipParams
			{
				txtTitle = TDWordsTable.GetValue("notice_home_elementcurrencystore_reachlimit_title"),
				txtContent = TDWordsTable.GetValue("notice_home_elementcurrencystore_reachlimit"),
				confirmCallback = () =>
				{
					tipCallBack?.Invoke(arg1: false, null);
					InternalReqCSProtoProductFinish(buildingGuid, processCallback, ignoreShowReward);
				},
				cancelCallback = () =>
				{
					tipCallBack?.Invoke(arg1: true, sendGuidList.ToArray());
					InternalReqCSProtoProductFinish(buildingGuid, processCallback, ignoreShowReward, sendGuidList.ToArray());
				}
			});
		}
		else
		{
			tipCallBack?.Invoke(arg1: false, null);
			InternalReqCSProtoProductFinish(buildingGuid, processCallback, ignoreShowReward);
		}
	}

	public void InternalReqCSProtoProductFinish(uint buildingGuid, Action<int, SCProductFinish> callback = null, bool ignoreShowReward = false, uint[] sendGuidList = null)
	{
		Action<int, SCProductFinish> callback2 = (int errorCode, SCProductFinish rspData) =>
		{
			if (errorCode == 0 && rspData != null)
			{
				PlayProductHarvestVoice(rspData.reward);
				if (!ignoreShowReward)
				{
					ShowProductFinishReward(rspData.reward, rspData.specialReward);
				}
			}
			callback?.Invoke(errorCode, rspData);
		};
		if (sendGuidList != null)
		{
			ReqProductFinishByPGuidList(buildingGuid, sendGuidList, callback2);
		}
		else
		{
			ReqProductFinish(buildingGuid, callback2);
		}
	}

	public void ShowProductFinishReward(Rewards reward, Rewards specialReward = null, bool ignoreQueueCheck = false)
	{
		if (reward != null)
		{
			RewardShowBundle rewardShowBundle = RewardShowBundle.Create(reward);
			rewardShowBundle.ignoreQueueCheck = ignoreQueueCheck;
			AzurWorld.RewardManager.ShowReward(rewardShowBundle, isOne: false, null);
		}
		if (specialReward != null)
		{
			RewardShowBundle rewardShowBundle2 = RewardShowBundle.Create(specialReward);
			rewardShowBundle2.ignoreQueueCheck = ignoreQueueCheck;
			AzurWorld.RewardManager.ShowReward(rewardShowBundle2, isOne: false, null);
		}
	}

	public void ShowPetFinishMsg(ulong petGuid, Rewards protoRewards)
	{
		if (protoRewards?.rewards == null)
		{
			return;
		}
		PetData petItem = AzurWorld.petMgr.GetPetItem(petGuid);
		if (petItem == null)
		{
			return;
		}
		foreach (Protocal.Cs.CommonItem reward in protoRewards.rewards)
		{
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig((int)reward.itemtype, (int)reward.itemid);
			string name = string.Format(TDWordsTable.GetValue("notice_productManager"), petItem.petName, itemConfig?.name ?? "");
			CellRewardParamOptions rewardParam = CellRewardParamOptions.GetRewardParam((int)reward.itemid, (int)reward.itemtype, (int)reward.itemnum);
			rewardParam.name = name;
			AzurWorld.FlymsgManager.Enqueue("rewardMsg_flyMsg", rewardParam);
			JsonData jsonData = new JsonData();
			jsonData.set_Item("pet_id", (JsonData)petItem.configId.ToString());
			jsonData.set_Item("pet_guid", (JsonData)petGuid.ToString());
			jsonData.set_Item("item_id", (JsonData)(int)reward.itemid);
			jsonData.set_Item("item_num", (JsonData)(int)reward.itemnum);
			jsonData.set_Item("item_type", (JsonData)(int)reward.itemtype);
			GameUtil.LogEvent("pet_carry", jsonData);
		}
	}

	public bool IsProductRewarded(uint buildingGuid)
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
		if (buildData == null || buildData.status != WorldMapBuildStatusType.WmbstProduct || buildData.products == null || buildData.products.Count == 0)
		{
			return false;
		}
		return buildData.products.get_Item(0).finishCount != 0;
	}

	public bool CheckProductBuildingPetSize(TDHomeBuildingProduction production, int size)
	{
		return production.petSize?.Contains(size) ?? false;
	}

	public int GetMaxproduceQueueNum(int buildingId)
	{
		return HomeUtil.GetMaxproduceQueueNum(buildingId);
	}

	public bool CheckQueueNumValid(int buildingId, int checkLevel)
	{
		int unlockLevel;
		return CheckQueueNumValid(buildingId, checkLevel, out unlockLevel);
	}

	public bool CheckQueueNumValid(int buildingId, int checkLevel, out int unlockLevel)
	{
		unlockLevel = int.MaxValue;
		int productionQueueNum = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(buildingId, showErrorTips: false).productionQueueNum;
		if (checkLevel <= productionQueueNum)
		{
			return true;
		}
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingId, showErrorTips: false);
		if (data.id <= 0)
		{
			return false;
		}
		List<int> buildingsByGroup = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetBuildingsByGroup(data.groupId);
		if (buildingsByGroup == null)
		{
			return false;
		}
		for (int i = 0; i < buildingsByGroup.Count; i++)
		{
			int productionQueueNum2 = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(buildingsByGroup.get_Item(i), showErrorTips: false).productionQueueNum;
			if (checkLevel <= productionQueueNum2)
			{
				TDHomeBuilding data2 = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingsByGroup.get_Item(i), showErrorTips: false);
				unlockLevel = ((data2.id > 0) ? data2.level : int.MaxValue);
				return false;
			}
		}
		return false;
	}

	public RewardData GetProductRewardItemData(int productId)
	{
		if (m_CachedProductRewardItemData.TryGetValue(productId, out var value))
		{
			return value;
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
		if (data.id <= 0 || string.IsNullOrEmpty(data.rewardId))
		{
			return default;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
		value = ((list != null && list.Count > 0) ? list.get_Item(0) : default(RewardData));
		m_CachedProductRewardItemData.set_Item(productId, value);
		return value;
	}

	public bool IsBuildingOnProducing(uint buildingGuid)
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
		if (buildData != null)
		{
			return buildData.status == WorldMapBuildStatusType.WmbstProduct;
		}
		return false;
	}

	public bool IsBuildingHasPet(uint buildingGuid)
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
		if (buildData != null)
		{
			return buildData.petGuid != 0;
		}
		return false;
	}

	public List<ProductQueueData> GetProduceQueueForBuilding(uint buildingGuid)
	{
		List<ProductQueueData> list = new List<ProductQueueData>();
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
		if (buildData == null)
		{
			return list;
		}
		int buildId = (int)buildData.buildId;
		int maxproduceQueueNum = GetMaxproduceQueueNum(buildId);
		List<HomeBuildProductData> products = buildData.products;
		for (int i = 1; i <= maxproduceQueueNum; i++)
		{
			bool isUnlock = CheckQueueNumValid(buildId, i, out var unlockLevel);
			bool flag = products == null || products.Count < i || products.get_Item(i - 1).productId == 0;
			ulong weight = (ulong)(i * 100000000000L);
			HomeBuildProductData homeBuildProductData = null;
			if (!flag)
			{
				homeBuildProductData = products.get_Item(i - 1);
				weight = homeBuildProductData.guid;
			}
			list.Add(new ProductQueueData
			{
				Index = i,
				IsUnlock = isUnlock,
				UnlockLevel = unlockLevel,
				ProductData = homeBuildProductData,
				IsEmpty = flag,
				BuildingGuid = buildingGuid,
				BuildingId = buildId,
				Weight = weight
			});
		}
		list.Sort((ProductQueueData a, ProductQueueData b) => a.Weight.CompareTo(b.Weight));
		return list;
	}

	public uint GetProductGuidBySpecialGuid(uint buildGuid, ulong specialGuid)
	{
		List<HomeBuildProductData> list = StoreManager.GetStore<HomeStore>().GetBuildData(buildGuid)?.products;
		if (list == null)
		{
			return 0u;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).specialGuid == specialGuid)
			{
				return list.get_Item(i).guid;
			}
		}
		return 0u;
	}

	public HomeBuildProductData GetProductByGuid(uint buildingGuid, uint productGuid)
	{
		List<HomeBuildProductData> list = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid)?.products;
		if (list == null)
		{
			return null;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).guid == productGuid)
			{
				return list.get_Item(i);
			}
		}
		return null;
	}

	public HomeBuildProductState GetProductState(uint buildingGuid, uint productGuid)
	{
		bool petIsEating;
		return GetProductState(buildingGuid, productGuid, out petIsEating);
	}

	public HomeBuildProductState GetProductState(uint buildingGuid, uint productGuid, out bool petIsEating)
	{
		petIsEating = false;
		HomeBuildProductData productByGuid = GetProductByGuid(buildingGuid, productGuid);
		if (productByGuid == null)
		{
			return HomeBuildProductState.NONE;
		}
		if (productByGuid.totalCount == 0)
		{
			return HomeBuildProductState.FINISH;
		}
		uint num = (uint)TimeUtility.NowServer;
		if (productByGuid.startTime == 0 || productByGuid.startTime > num)
		{
			HomeStore store = StoreManager.GetStore<HomeStore>();
			HomeBuildData buildData = store.GetBuildData(buildingGuid);
			ulong petGuid = ((buildData != null && buildData.stationedPetGuidList.Count > 0) ? buildData.stationedPetGuidList.get_Item(0) : 0);
			petIsEating = store.satietyModule.IsEating(petGuid);
			if (petIsEating || store.satietyModule.IsSatietyPause(buildingGuid, productGuid))
			{
				return HomeBuildProductState.PAUSE;
			}
			return HomeBuildProductState.WAITNIG;
		}
		return HomeBuildProductState.RUNNING;
	}

	public bool CheckProduceQueueAvaliable(uint buildingGuid)
	{
		List<ProductQueueData> produceQueueForBuilding = GetProduceQueueForBuilding(buildingGuid);
		for (int i = 0; i < produceQueueForBuilding.Count; i++)
		{
			if (produceQueueForBuilding.get_Item(i).IsEmpty && produceQueueForBuilding.get_Item(i).IsUnlock)
			{
				return true;
			}
		}
		return false;
	}

	public ProductProduceInfo GetProductProduceInfo(uint buildingGuid, HomeBuildProductData productData)
	{
		if (productData == null)
		{
			return default;
		}
		int num;
		if (HomeUtil.GetBuildingType(buildingGuid) == 12)
		{
			int petEggConfigId = (int)(StoreManager.GetStore<PetStore>().GetEggData(productData.specialGuid)?.configId ?? 0);
			num = StoreManager.GetStore<PetStore>().GetEggIncubationTime(petEggConfigId, buildingGuid, isProduct: false, 0uL);
		}
		else
		{
			num = GetProduceOnceTime(buildingGuid, (int)productData.productId);
		}
		if (productData.startTime == 0)
		{
			return new ProductProduceInfo
			{
				FinishCount = 0,
				TotalCount = (int)productData.totalCount,
				Progress = 0f
			};
		}
		uint num2 = (uint)TimeUtility.NowServer;
		int num3 = (int)(productData.totalCount + productData.finishCount);
		if (num <= 0)
		{
			num = TDGameTable.GetData("HOME_PROCESS_PRODUCT_TIME").intVal;
		}
		if (StoreManager.GetStore<HomeStore>().satietyModule.IsBuildingPause(buildingGuid))
		{
			return new ProductProduceInfo
			{
				FinishCount = (int)productData.finishCount,
				TotalCount = num3,
				Progress = ((num3 > 0) ? ((float)productData.finishCount / (float)num3) : 0f)
			};
		}
		float progress = ((num3 > 0) ? Math.Min(((float)productData.finishCount + (float)(num2 - productData.startTime) / (float)num) / (float)num3, 1f) : 0f);
		return new ProductProduceInfo
		{
			FinishCount = (int)productData.finishCount,
			TotalCount = num3,
			Progress = progress
		};
	}

	public int GetProduceOnceTimeWithPetGuid(uint buildingGuid, int productId, bool isProduct = false, ulong previewPetGuid = 0uL)
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
		if (buildData == null)
		{
			return 0;
		}
		TDHomeBuildingProduction data = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData((int)buildData.buildId);
		if (data.id <= 0)
		{
			return 0;
		}
		m_ProductProduceTimeConditions.set_Item(2021, data.type);
		HomeGetBuffParam param = new HomeGetBuffParam
		{
			petGuid = previewPetGuid,
			talentIds = GetPetTalentIds(previewPetGuid),
			laborTypes = data.laborType,
			isProduct = isProduct,
			buildType = HomeUtil.GetBuildingType(buildingGuid)
		};
		return StoreManager.GetStore<HomeStore>().HomeBuffModule.GetProductProduceTime(productId, m_ProductProduceTimeConditions, param);
	}

	public int GetProduceOnceTime(uint buildingGuid, int productId, bool isProduct = false)
	{
		if (!isProduct && m_CachedProduceOnceTime.TryGetValue(buildingGuid, out var value) && value.TryGetValue(productId, out var value2))
		{
			return value2;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
		if (buildData == null)
		{
			return 0;
		}
		TDHomeBuildingProduction data = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData((int)buildData.buildId);
		if (data.id <= 0)
		{
			return 0;
		}
		m_ProductProduceTimeConditions.set_Item(2021, data.type);
		HomeGetBuffParam param = new HomeGetBuffParam
		{
			petGuid = buildData.petGuid,
			talentIds = GetPetTalentIds(buildData.petGuid),
			laborTypes = data.laborType,
			isProduct = isProduct,
			buildType = HomeUtil.GetBuildingType(buildingGuid)
		};
		int productProduceTime = StoreManager.GetStore<HomeStore>().HomeBuffModule.GetProductProduceTime(productId, m_ProductProduceTimeConditions, param);
		if (!m_CachedProduceOnceTime.TryGetValue(buildingGuid, out value))
		{
			value = new Dictionary<int, int>();
			m_CachedProduceOnceTime.set_Item(buildingGuid, value);
		}
		value.set_Item(productId, productProduceTime);
		return productProduceTime;
	}

	private List<int> GetPetTalentIds(ulong petGuid)
	{
		if (petGuid == 0L)
		{
			return null;
		}
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		if (pet == null || pet.talentIds.Count <= 0)
		{
			return null;
		}
		List<int> list = new List<int>(pet.talentIds.Count);
		foreach (uint talentId in pet.talentIds)
		{
			list.Add((int)talentId);
		}
		return list;
	}

	public int GetFastProduceOnceTime(int productId)
	{
		return TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: true).time;
	}

	public List<ProductConfigData> GetProductDataListForPageProduct(int buildingId, int tabId = -1)
	{
		return GetProductDataListForPageProductByProductConfigDataList(CloneProductConfigDataList(GetProductConfigDataListForPageProductByBuildingIdTabId(buildingId, tabId)));
	}

	private List<ProductConfigData> GetProductConfigDataListForPageProductByBuildingIdTabId(int buildingId, int tabId = -1)
	{
		if (tabId == 0)
		{
			tabId = -1;
		}
		if (!m_CachedBuildingIdAndTabId2ProductConfigDataList.TryGetValue(buildingId, out var value))
		{
			value = new Dictionary<int, List<ProductConfigData>>();
			m_CachedBuildingIdAndTabId2ProductConfigDataList.set_Item(buildingId, value);
		}
		if (value.TryGetValue(tabId, out var value2))
		{
			return value2;
		}
		int groupId = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(buildingId).groupId;
		List<ProductConfigData> list = new List<ProductConfigData>();
		if (groupId == 0)
		{
			value.set_Item(tabId, list);
			return list;
		}
		CollectSingleQualityProductConfigData(list, buildingId, tabId, groupId);
		CollectMultiQualityProductConfigData(list, buildingId, tabId, groupId);
		value.set_Item(tabId, list);
		return list;
	}

	private void CollectSingleQualityProductConfigData(List<ProductConfigData> result, int buildingId, int tabId, int buildingProductionGroup)
	{
		foreach (KeyValuePair<int, TDProducts> item in TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance())
		{
			TDProducts value = item.Value;
			if (value.group != null && value.group.Contains(buildingProductionGroup) && (tabId == -1 || tabId == value.tabId || tabId == 201 || tabId == 207) && CheckIsSingleQualityProduct(value))
			{
				List<RewardData> list = DataUtil.ParseRewardConfig(value.rewardId);
				if (list != null && list.Count != 0)
				{
					RewardData itemData = list.get_Item(0);
					ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(itemData.itemType, itemData.itemId);
					result.Add(new ProductConfigData
					{
						Id = value.id,
						Quality = (itemConfig?.quality ?? 0),
						ProductId = value.id,
						LockIconActive = false,
						UnlockText = TDWordsTable.Get("home_product_unlock_condition", 0),
						PetNeededIconActive = value.isNeedPet,
						ItemData = itemData,
						ItemName = itemConfig?.name,
						BuildingId = buildingId,
						TabId = tabId,
						IsLock = false
					});
				}
			}
		}
	}

	public bool CheckIsSingleQualityProduct(TDProducts tdProduct)
	{
		if (string.IsNullOrEmpty(tdProduct.material))
		{
			if (tdProduct.materialSelect != null)
			{
				return tdProduct.materialSelect.Count > 0;
			}
			return false;
		}
		return true;
	}

	public void CollectMultiQualityProductConfigData(List<ProductConfigData> result, int buildingId, int tabId, int buildingProductionGroup)
	{
		foreach (KeyValuePair<int, TDProductsMultiQuality> item in TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance())
		{
			int key = item.Key;
			int defaultProductId = TDProductsMultiQualityTable.GetDefaultProductId(key);
			if (defaultProductId == 0)
			{
				continue;
			}
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(defaultProductId, showErrorTips: false);
			if (data.id > 0 && data.group != null && data.group.Contains(buildingProductionGroup))
			{
				int commonItemIdByProductId = TDProductsMultiQualityTable.GetCommonItemIdByProductId(defaultProductId);
				int foodType = 0;
				int quality = 0;
				string commonIcon = string.Empty;
				if (commonItemIdByProductId != 0)
				{
					foodType = TDBaseTable<TDFoodTable, TDFood, int>.GetData(commonItemIdByProductId, showErrorTips: false).foodType;
					TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(commonItemIdByProductId, showErrorTips: false);
					quality = data2.rarity;
					commonIcon = ((data2.icon != null && data2.icon.Length != 0) ? data2.icon[0] : string.Empty);
				}
				if (tabId == -1 || tabId == 201 || tabId == 207 || IsFoodTabMatched(tabId, foodType))
				{
					List<int> allProductIds = GetAllProductIds(key);
					result.Add(new ProductConfigData
					{
						IsFood = true,
						Id = key,
						Quality = quality,
						FoodGroupId = key,
						ProductIdList = allProductIds,
						LockIconActive = false,
						UnlockText = string.Empty,
						PetNeededIconActive = data.isNeedPet,
						ItemName = item.Value.name.value,
						BuildingId = buildingId,
						TabId = tabId,
						IsLock = false,
						FoodType = foodType,
						DefaultCommonItemId = commonItemIdByProductId,
						CommonIcon = commonIcon
					});
				}
			}
		}
	}

	public List<ProductConfigData> GetProductDataListForPageProductByProductConfigDataList(List<ProductConfigData> productConfigDataList)
	{
		List<ProductConfigData> list = new List<ProductConfigData>();
		for (int i = 0; i < productConfigDataList.Count; i++)
		{
			ProductConfigData productConfigData = productConfigDataList.get_Item(i);
			if (CheckAbleToShow(productConfigData, isQuickProduct: false, out var isComplete))
			{
				productConfigData.IsLock = !isComplete;
				if (productConfigData.TabId != 207 || CheckIsRecentProduct(productConfigData))
				{
					list.Add(productConfigData);
				}
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (!list.get_Item(j).IsFood)
			{
				SetDynamicData2SingleQualityProductConfigData(list.get_Item(j));
			}
			else
			{
				SetDynamicData2MultiQualityProductConfigData(list.get_Item(j));
			}
			list.get_Item(j).IsGray |= list.get_Item(j).IsLock;
		}
		SortProductDataListForPageProduct(list);
		HomeStoreModule_Exchange exchangeModule = StoreManager.GetStore<HomeStore>().ExchangeModule;
		for (int k = 0; k < list.Count; k++)
		{
			ProductConfigData productConfigData2 = list.get_Item(k);
			if (productConfigData2.IsFood && productConfigData2.ProductIdList != null && productConfigData2.ProductIdList.Count > 0)
			{
				int num = 0;
				for (int l = 0; l < productConfigData2.ProductIdList.Count; l++)
				{
					int priceChangePercentByProductId = GetPriceChangePercentByProductId(exchangeModule, productConfigData2.ProductIdList.get_Item(l));
					if (priceChangePercentByProductId > num)
					{
						num = priceChangePercentByProductId;
					}
				}
				productConfigData2.PriceChangePercent = num;
			}
			else
			{
				productConfigData2.PriceChangePercent = GetPriceChangePercentByProductId(exchangeModule, productConfigData2.ProductId);
			}
		}
		return list;
	}

	private int GetPriceChangePercentByProductId(HomeStoreModule_Exchange exchangeModule, int productId)
	{
		if (productId <= 0)
		{
			return 0;
		}
		RewardData productRewardItemData = GetProductRewardItemData(productId);
		if (productRewardItemData.itemId == 0)
		{
			return 0;
		}
		return exchangeModule.GetPriceChangeByItem(productRewardItemData.itemType, productRewardItemData.itemId);
	}

	public int GetConditionTechTreeId(int productId)
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
		if (data.id <= 0)
		{
			return 0;
		}
		List<List<int>> retList = new List<List<int>>();
		TDProductsTable.GetUnlockCondition(data).ToListList(ref retList);
		for (int i = 0; i < retList.Count; i++)
		{
			if (retList.get_Item(i).Count > 1 && retList.get_Item(i).get_Item(0) == 11012)
			{
				return retList.get_Item(i).get_Item(1);
			}
		}
		return 0;
	}

	public bool CheckIsUnlockConditionComplete(ProductConfigData productConfigData)
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData((!productConfigData.IsFood) ? productConfigData.Id : (productConfigData.ProductIdList?.get_Item(0) ?? 0), showErrorTips: false);
		if (data.id <= 0)
		{
			return false;
		}
		string unlockCondition = TDProductsTable.GetUnlockCondition(data);
		if (!string.IsNullOrEmpty(unlockCondition))
		{
			return WorldAdapter.CheckConditionIsComplete(unlockCondition, isGroup: true);
		}
		return true;
	}

	public bool CheckAbleToShow(ProductConfigData productConfigData, bool isQuickProduct)
	{
		bool isComplete;
		return CheckAbleToShow(productConfigData, isQuickProduct, out isComplete);
	}

	public bool CheckAbleToShow(ProductConfigData productConfigData, bool isQuickProduct, out bool isComplete)
	{
		isComplete = CheckIsUnlockConditionComplete(productConfigData);
		int num = ((!productConfigData.IsFood) ? productConfigData.ProductId : (productConfigData.ProductIdList?.get_Item(0) ?? 0));
		bool flag = num != 0 && StoreManager.GetStore<TechnologyStore>().IsProductUnlockable(num);
		bool flag2 = isComplete | flag;
		if (flag2)
		{
			GetIsExistMaxProductLimitById(num, excludeQueue: true, out var isHadMax, out var canProductMaxNum);
			if (isHadMax && canProductMaxNum <= 0)
			{
				List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(num).rewardId);
				if (list != null && list.Count > 0 && list.get_Item(0).itemType == 3)
				{
					flag2 = false;
				}
			}
		}
		return flag2;
	}

	public bool CheckAbleToShow(QuickProductConfigData data, out bool isComplete)
	{
		isComplete = string.IsNullOrEmpty(data.UnlockCondition) || WorldAdapter.CheckConditionIsComplete(data.UnlockCondition, isGroup: true);
		bool flag = StoreManager.GetStore<TechnologyStore>().IsProductUnlockable(data.ProductId);
		bool flag2 = isComplete | flag;
		if (flag2)
		{
			GetIsExistMaxProductLimitById(data.ProductId, excludeQueue: true, out var isHadMax, out var canProductMaxNum);
			if (isHadMax && canProductMaxNum <= 0)
			{
				List<RewardData> list = DataUtil.ParseRewardConfig(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(data.ProductId).rewardId);
				if (list != null && list.Count > 0 && list.get_Item(0).itemType == 3)
				{
					flag2 = false;
				}
			}
		}
		return flag2;
	}

	public bool CheckIsRecentProduct(ProductConfigData productConfigData)
	{
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(productConfigData.BuildingId, showErrorTips: false);
		if (data.id <= 0)
		{
			return false;
		}
		uint maxLvBuildIdByGroup = StoreManager.GetStore<HomeStore>().GetMaxLvBuildIdByGroup(data.groupId);
		List<uint> recentProductData = StoreManager.GetStore<HomeStore>().GetRecentProductData(maxLvBuildIdByGroup);
		if (recentProductData == null)
		{
			return false;
		}
		if (!productConfigData.IsFood)
		{
			return recentProductData.Contains((uint)productConfigData.Id);
		}
		for (int i = 0; i < productConfigData.ProductIdList.Count; i++)
		{
			if (recentProductData.Contains((uint)productConfigData.ProductIdList.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public void SetDynamicData2SingleQualityProductConfigData(ProductConfigData productConfigData)
	{
		productConfigData.OverLimit = IsHomeBuildingNumOverLimit(productConfigData.ItemData);
		bool flag = productConfigData.ItemData.itemType == 25 && AzurWorld.mountMgr.GetIdMountSaddleUnlock((uint)productConfigData.ItemData.itemId);
		GetIsExistMaxProductLimitById(productConfigData.Id, excludeQueue: true, out var isHadMax, out var canProductMaxNum);
		bool flag2 = isHadMax && canProductMaxNum <= 0;
		productConfigData.IsGray = (productConfigData.OverLimit | flag | flag2) || !IsProductAllMaterialEnough(productConfigData.Id);
	}

	public bool GetProductGrayState(ProductConfigData productConfigData)
	{
		if (productConfigData == null || productConfigData.Id == 0)
		{
			return false;
		}
		if (productConfigData.IsFood)
		{
			return !IsFoodMaterialEnough(productConfigData.FoodGroupId);
		}
		return GetProductGrayState(productConfigData.Id);
	}

	public bool GetProductGrayState(int productId)
	{
		RewardData productRewardItemData = GetProductRewardItemData(productId);
		bool flag = IsHomeBuildingNumOverLimit(productRewardItemData);
		bool flag2 = productRewardItemData.itemType == 25 && AzurWorld.mountMgr.GetIdMountSaddleUnlock((uint)productRewardItemData.itemId);
		GetIsExistMaxProductLimitById(productId, excludeQueue: true, out var isHadMax, out var canProductMaxNum);
		bool flag3 = isHadMax && canProductMaxNum <= 0;
		if (!(flag | flag2 | flag3))
		{
			return !IsProductAllMaterialEnough(productId);
		}
		return true;
	}

	public void SetDynamicData2MultiQualityProductConfigData(ProductConfigData productConfigData)
	{
		productConfigData.IsGray = !IsFoodMaterialEnough(productConfigData.FoodGroupId);
	}

	public void SortProductDataListForPageProduct(List<ProductConfigData> productConfigDataList)
	{
		productConfigDataList.Sort((ProductConfigData a, ProductConfigData b) => CompareProductData(a, b));
		SpecialSortProductDatas(productConfigDataList);
	}

	public int CompareProductData(ProductConfigData a, ProductConfigData b)
	{
		if (a.IsLock != b.IsLock)
		{
			if (!a.IsLock)
			{
				return -1;
			}
			return 1;
		}
		if (a.IsGray != b.IsGray)
		{
			if (!a.IsGray)
			{
				return -1;
			}
			return 1;
		}
		if (!a.IsFood && !b.IsFood)
		{
			return SingleProductDataSortFunc(a, b);
		}
		if (!a.IsFood && b.IsFood)
		{
			return -1;
		}
		if (a.IsFood && !b.IsFood)
		{
			return 1;
		}
		return MultiProductDataSortFunc(a, b);
	}

	public int SingleProductDataSortFunc(ProductConfigData a, ProductConfigData b)
	{
		if (a.Quality != b.Quality)
		{
			return a.Quality.CompareTo(b.Quality);
		}
		if (a.OverLimit != b.OverLimit)
		{
			if (!a.OverLimit)
			{
				return -1;
			}
			return 1;
		}
		if (a.LockIconActive != b.LockIconActive)
		{
			if (!a.LockIconActive)
			{
				return -1;
			}
			return 1;
		}
		return a.Id.CompareTo(b.Id);
	}

	public int MultiProductDataSortFunc(ProductConfigData a, ProductConfigData b)
	{
		if (a.Quality != b.Quality)
		{
			return a.Quality.CompareTo(b.Quality);
		}
		if (a.LockIconActive != b.LockIconActive)
		{
			if (!a.LockIconActive)
			{
				return -1;
			}
			return 1;
		}
		return a.Id.CompareTo(b.Id);
	}

	public void SpecialSortProductDatas(List<ProductConfigData> targetProductDatas)
	{
		List<ProductConfigData> list = new List<ProductConfigData>();
		int num = 0;
		for (int i = 0; i < targetProductDatas.Count; i++)
		{
			ProductConfigData productConfigData = targetProductDatas.get_Item(i);
			if (CheckIsNeedInsertEndSaddleType(productConfigData))
			{
				list.Add(productConfigData);
			}
			else
			{
				targetProductDatas.set_Item(num++, productConfigData);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			targetProductDatas.set_Item(num++, list.get_Item(j));
		}
	}

	public bool IsAccessoryMaterialEnough(int productId)
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
		if (data.id <= 0)
		{
			return true;
		}
		int num = 0;
		if (data.materialSelect != null)
		{
			for (int i = 0; i < data.materialSelect.Count; i++)
			{
				num++;
				if (num > 4)
				{
					break;
				}
				bool flag = false;
				List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(data.materialSelect.get_Item(i));
				for (int j = 0; j < materialGroupsByGroupID.Count; j++)
				{
					if (IsMaterialEnough(ParseListList(materialGroupsByGroupID.get_Item(j).materialVStr)))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
		}
		List<List<int>> list = ParseListList(data.materialVStr);
		for (int k = 0; k < list.Count; k++)
		{
			num++;
			if (num > 4)
			{
				break;
			}
			List<int> list2 = list.get_Item(k);
			if (list2.Count >= 3 && list2.get_Item(0) != 15 && GetItemNum(list2.get_Item(0), list2.get_Item(1)) < list2.get_Item(2))
			{
				return false;
			}
		}
		for (int l = 0; l < list.Count; l++)
		{
			List<int> list3 = list.get_Item(l);
			if (list3.Count >= 2 && list3.get_Item(0) == 15)
			{
				List<int> accessoryGuidsById = AzurWorld.AccessoryMgr.getAccessoryGuidsById((uint)list3.get_Item(1));
				if (accessoryGuidsById == null || accessoryGuidsById.Count == 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool IsMaterialEnough(List<List<int>> material)
	{
		if (material == null)
		{
			return true;
		}
		for (int i = 0; i < material.Count; i++)
		{
			List<int> list = material.get_Item(i);
			if (list != null && list.Count >= 3)
			{
				int itemType = list.get_Item(0);
				int itemId = list.get_Item(1);
				int num = list.get_Item(2);
				if (GetItemNum(itemType, itemId) < num)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool IsFoodMaterialEnough(int configId)
	{
		if (configId == 0)
		{
			return true;
		}
		List<List<int>> allNeedMaterial = TDProductsMultiQualityTable.GetAllNeedMaterial(configId);
		if (allNeedMaterial == null || allNeedMaterial.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < allNeedMaterial.Count; i++)
		{
			int key = allNeedMaterial.get_Item(i).get_Item(0);
			int num = allNeedMaterial.get_Item(i).get_Item(1);
			TDFoodMaterialGroup data = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetData(key);
			if (data.id <= 0)
			{
				return false;
			}
			bool flag = false;
			foreach (KeyValuePair<int, int> includeItem in data.includeItems)
			{
				if (num <= AzurWorld.BagMgr.getItemNumByItemId(includeItem.Key))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	public FoodGradeResult CalculateFoodGrade(int configId, int[] selectedGrades)
	{
		List<List<int>> calculateNeedMaterial = TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetData(configId, showErrorTips: false).calculateNeedMaterial;
		if (calculateNeedMaterial == null || calculateNeedMaterial.Count == 0)
		{
			return default;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < calculateNeedMaterial.Count; i++)
		{
			int num3 = calculateNeedMaterial.get_Item(i).get_Item(1);
			int num4 = ((selectedGrades != null && i < selectedGrades.Length) ? selectedGrades[i] : 0);
			num += num4 * num3;
			num2 += num3;
		}
		if (num2 == 0)
		{
			return default;
		}
		float num5 = (float)num / (float)num2;
		int num6 = (int)Math.Floor(num5);
		return new FoodGradeResult
		{
			BaseGrade = num6,
			Fraction = num5 - (float)num6
		};
	}

	public List<ProductMaterialData> GetDefaultGradeMaterials(int configId, int targetGrade)
	{
		List<ProductMaterialData> result = new List<ProductMaterialData>();
		TDProductsMultiQuality data = TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetData(configId, showErrorTips: false);
		if (data.id <= 0)
		{
			return result;
		}
		AddDefaultGradeMaterials(result, data.calculateNeedMaterial, targetGrade, useGrade: true);
		AddDefaultGradeMaterials(result, data.uncalculateNeedMaterial, 1, useGrade: false);
		return result;
	}

	public void PreloadAllProductConfigDataForBuildingByCurHomeBuildingIdList()
	{
		m_CurBuildingIdList.Clear();
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			m_CurBuildingIdList.Add((int)buildData.Value.buildId);
		}
		for (int i = 0; i < m_CurBuildingIdList.Count; i++)
		{
			PreloadAllProductConfigForBuilding(m_CurBuildingIdList.get_Item(i));
		}
	}

	public void PreloadAllProductConfigForBuilding(int buildingId)
	{
		TDHomeBuildingProduction data = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(buildingId, showErrorTips: false);
		if (data.id <= 0)
		{
			return;
		}
		List<int> tab = data.tab;
		if (tab != null && tab.Count > 0)
		{
			for (int i = 0; i < tab.Count; i++)
			{
				GetProductConfigDataListForPageProductByBuildingIdTabId(buildingId, tab.get_Item(i));
			}
		}
		else
		{
			GetProductConfigDataListForPageProductByBuildingIdTabId(buildingId);
		}
	}

	public bool GetIsHomeWorkBuildingNeedPet(uint buildingGuid)
	{
		if (buildingGuid == 0)
		{
			return false;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
		if (buildData == null || TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData((int)buildData.buildId, showErrorTips: false) == null)
		{
			return false;
		}
		List<HomeBuildProductData> products = buildData.products;
		if (products == null)
		{
			return false;
		}
		for (int i = 0; i < products.Count; i++)
		{
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)products.get_Item(i).productId, showErrorTips: false);
			if (data.id > 0 && data.isNeedPet)
			{
				return true;
			}
		}
		return false;
	}

	public void PreloadQuickProductConfigData()
	{
		if (m_QuickProductConfigDataPreloaded)
		{
			return;
		}
		m_QuickProductConfigDataPreloaded = true;
		foreach (KeyValuePair<int, TDProducts> item in TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance())
		{
			TDProducts value = item.Value;
			if (value.isQuickProduct)
			{
				List<RewardData> list = DataUtil.ParseRewardConfig(value.rewardId);
				if (list != null && list.Count != 0)
				{
					m_CachedQuickProductConfigDataList.Add(new QuickProductConfigData
					{
						ProductId = value.id,
						ItemId = list.get_Item(0).itemId,
						ItemType = list.get_Item(0).itemType,
						UnlockCondition = TDProductsTable.GetUnlockCondition(value)
					});
				}
			}
		}
	}

	public List<QuickProductConfigData> GetQuickProductDataList()
	{
		PreloadQuickProductConfigData();
		List<QuickProductConfigData> list = CloneQuickProductConfigDataList(m_CachedQuickProductConfigDataList);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (!CheckAbleToShow(list.get_Item(num), out var isComplete))
			{
				list.RemoveAt(num);
			}
			else
			{
				list.get_Item(num).IsLock = !isComplete;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			int productId = list.get_Item(i).ProductId;
			int canProductMaxNum = OnGetMaxCountFastProduct(productId);
			if (canProductMaxNum == 0)
			{
				GetIsExistMaxProductLimitById(productId, excludeQueue: true, out var _, out canProductMaxNum);
			}
			list.get_Item(i).MaxCount = canProductMaxNum;
			int num2 = OnGetAllFastProductCount(productId);
			list.get_Item(i).IsGray = (canProductMaxNum > 0 && num2 >= canProductMaxNum) || list.get_Item(i).IsLock || !IsProductFixedMaterialEnough(productId);
		}
		list.Sort((QuickProductConfigData a, QuickProductConfigData b) =>
		{
			if (a.IsLock != b.IsLock)
			{
				if (!a.IsLock)
				{
					return -1;
				}
				return 1;
			}
			return (a.IsGray != b.IsGray) ? (a.IsGray ? 1 : (-1)) : a.ProductId.CompareTo(b.ProductId);
		});
		return list;
	}

	public HomeBuildFunctionType OnGetHomeBuildFunctionType(HomeBuildGroupType buildGroupType)
	{
		switch (buildGroupType)
		{
		case HomeBuildGroupType.TABLE_CUISINE:
		case HomeBuildGroupType.SHOP_CUISINE:
			return HomeBuildFunctionType.CUISINE;
		case HomeBuildGroupType.TABLE_WEAPON_STATION:
		case HomeBuildGroupType.TABLE_ARMOR:
		case HomeBuildGroupType.SHOP_FORGE:
		case HomeBuildGroupType.SHOP_ARMOR:
			return HomeBuildFunctionType.EQUIP;
		default:
			return HomeBuildFunctionType.PRODUCT;
		}
	}

	public bool OnIsHadIdleQueueWithFastProduct()
	{
		Dictionary<int, FastProductData> fastProductMap = GetFastProductMap();
		if (fastProductMap != null)
		{
			return fastProductMap.Count < 4;
		}
		return true;
	}

	public void OnShowAllFastProductRewards(bool isForce = false)
	{
		if (!isForce)
		{
			Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
			if (topPage == null || topPage.name != "pageMainCity")
			{
				return;
			}
		}
		List<Rewards> fastProductRewards = GetFastProductRewards();
		if (fastProductRewards != null && fastProductRewards.Count != 0)
		{
			for (int i = 0; i < fastProductRewards.Count; i++)
			{
				AzurWorld.RewardManager.ShowReward(fastProductRewards.get_Item(i), isOne: false, null);
			}
			ClearFastProductRewards();
		}
	}

	public bool OnHadInFastProduct(int productId)
	{
		Dictionary<int, FastProductData> fastProductMap = GetFastProductMap();
		if (fastProductMap == null || fastProductMap.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, FastProductData> item in fastProductMap)
		{
			if (item.Value.ProductId == productId)
			{
				return true;
			}
		}
		return false;
	}

	public int OnGetMaxCountFastProduct(int productId)
	{
		RewardData productRewardItemData = GetProductRewardItemData(productId);
		if (productRewardItemData.itemType == 13)
		{
			TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(productRewardItemData.itemId, showErrorTips: false);
			if (data.id > 0)
			{
				int buildingLimitCount = GetBuildingLimitCount(data.groupId, out var hasLimitCount);
				if (hasLimitCount)
				{
					return buildingLimitCount;
				}
			}
		}
		return 0;
	}

	public int OnGetInFastProductCount(int productId)
	{
		Dictionary<int, FastProductData> fastProductMap = GetFastProductMap();
		if (fastProductMap == null || fastProductMap.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, FastProductData> item in fastProductMap)
		{
			if (item.Value.ProductId == productId)
			{
				num += (int)item.Value.TotalCount;
			}
		}
		return num;
	}

	public int OnGetAllFastProductCount(int productId, bool inProduct = false)
	{
		RewardData productRewardItemData = GetProductRewardItemData(productId);
		int num;
		if (productRewardItemData.itemType == 13)
		{
			TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(productRewardItemData.itemId, showErrorTips: false);
			num = ((data.id > 0) ? GetCurNumByBuildingGroupId(data.groupId) : 0);
		}
		else
		{
			num = GetItemNum(productRewardItemData.itemType, productRewardItemData.itemId);
		}
		if (inProduct)
		{
			num += OnGetInFastProductCount(productId);
		}
		return num;
	}

	public void PlayProductHarvestVoice(Rewards reward)
	{
		if (reward == null || reward.rewards == null || reward.rewards.Count == 0)
		{
			return;
		}
		uint itemtype = reward.rewards.get_Item(0).itemtype;
		string text = "";
		int voiceIndex = 0;
		switch (itemtype)
		{
		case 13u:
			text = "Home_ProductionDoneBuilding";
			break;
		case 15u:
			text = "Home_ProductionDoneEquipment";
			break;
		case 3u:
		{
			int num = 0;
			foreach (Protocal.Cs.CommonItem reward2 in reward.rewards)
			{
				int itemid = (int)reward2.itemid;
				TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemid, showErrorTips: false);
				if (data.id > 0)
				{
					if (data.type != 355)
					{
						text = "Home_ProductionDoneBuilding";
						break;
					}
					text = "Home_ProductionDoneFood";
					num = AzurWorld.ItemMgr.GetItemGrade(3, itemid);
				}
			}
			if (!(text == "Home_ProductionDoneFood"))
			{
				break;
			}
			List<int> eventParameter = TDSystemVoiceUnitruleTable.GetData(text).eventParameter;
			for (int i = 0; i < eventParameter.Count; i++)
			{
				if (eventParameter.get_Item(i) == num)
				{
					voiceIndex = i;
					break;
				}
			}
			if (num > eventParameter.Max())
			{
				voiceIndex = eventParameter.Count - 1;
			}
			break;
		}
		}
		if (!string.IsNullOrEmpty(text))
		{
			AliveVoiceManager.PlayEntityVoice(text, isDefaultHero: true, voiceIndex);
		}
	}

	public bool CheckIsNeedInsertEndSaddleType(ProductConfigData saddleTypeProductData)
	{
		if (saddleTypeProductData != null && saddleTypeProductData.ItemData.itemType == 25)
		{
			return AzurWorld.mountMgr.GetIdMountSaddleUnlock((uint)saddleTypeProductData.ItemData.itemId);
		}
		return false;
	}

	public bool CheckElementCurrencyExceed(uint buildingGuid)
	{
		List<ProductQueueData> produceQueueForBuilding = GetProduceQueueForBuilding(buildingGuid);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < produceQueueForBuilding.Count; i++)
		{
			HomeBuildProductData productData = produceQueueForBuilding.get_Item(i).ProductData;
			if (!produceQueueForBuilding.get_Item(i).IsEmpty && productData != null && productData.productId != 0 && productData.finishCount != 0)
			{
				list.Add((int)productData.productId);
				list2.Add((int)productData.finishCount);
			}
		}
		return CheckProductCurrencyNumExceed(list, list2).Count > 0;
	}

	public int GetProductSatietyScore(int productId)
	{
		TDAccessoryProduct data = TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetData(productId, showErrorTips: false);
		if (data.id > 0)
		{
			return data.satietyScore;
		}
		return TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false).satietyScore;
	}

	public int GetMaxCanProductNum(int productId)
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
		if (data.id <= 0)
		{
			return 0;
		}
		int num = int.MaxValue;
		List<List<int>> list = ParseListList(data.materialVStr);
		for (int i = 0; i < list.Count; i++)
		{
			List<int> list2 = list.get_Item(i);
			if (list2.Count >= 3 && list2.get_Item(2) > 0)
			{
				num = Math.Min(num, GetItemNum(list2.get_Item(0), list2.get_Item(1)) / list2.get_Item(2));
			}
		}
		if (num == int.MaxValue)
		{
			num = data.numberLimit;
		}
		GetLimitForBuildingItem(productId, out var count, out var limitCnt);
		if (limitCnt > 0)
		{
			num = Math.Min(num, limitCnt - count);
			if (num == 0)
			{
				num = 1;
			}
		}
		GetIsExistMaxProductLimitByTpl(data, excludeQueue: false, out var isHadMax, out var canProductMaxNum);
		int num2 = data.numberLimit;
		if (isHadMax)
		{
			num2 = ((num2 >= canProductMaxNum) ? canProductMaxNum : num2);
		}
		return Math.Min(num, num2);
	}

	private bool IsProductAllMaterialEnough(int productId)
	{
		if (IsProductFixedMaterialEnough(productId))
		{
			return IsProductSelectMaterialEnough(productId);
		}
		return false;
	}

	private bool IsProductFixedMaterialEnough(int productId)
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
		if (data.id > 0)
		{
			return IsMaterialEnough(ParseListList(data.materialVStr));
		}
		return true;
	}

	private bool IsProductSelectMaterialEnough(int productId)
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
		if (data.id <= 0 || data.materialSelect == null || data.materialSelect.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < data.materialSelect.Count; i++)
		{
			bool flag = false;
			List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(data.materialSelect.get_Item(i));
			for (int j = 0; j < materialGroupsByGroupID.Count; j++)
			{
				List<List<int>> material = ParseListList(materialGroupsByGroupID.get_Item(j).materialVStr);
				if (IsMaterialEnough(material))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	private bool IsHomeBuildingNumOverLimit(RewardData itemData)
	{
		if (itemData.itemType != 13)
		{
			return false;
		}
		TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(itemData.itemId, showErrorTips: false);
		if (data.id <= 0)
		{
			return false;
		}
		int buildingLimitCount = GetBuildingLimitCount(data.groupId, out var hasLimitCount);
		int curNumByBuildingGroupId = GetCurNumByBuildingGroupId(data.groupId);
		if (hasLimitCount)
		{
			return curNumByBuildingGroupId >= buildingLimitCount;
		}
		return false;
	}

	private int GetItemNum(int itemType, int itemId)
	{
		return AzurWorld.ItemMgr.GetItemNum(itemType, itemId);
	}

	private List<List<int>> ParseListList(VString value)
	{
		List<List<int>> retList = new List<List<int>>();
		value.ToListList(ref retList);
		return retList;
	}

	private bool IsFoodTabMatched(int tabId, int foodType)
	{
		if ((tabId != 206 || foodType != 1) && (tabId != 203 || foodType != 4))
		{
			if (tabId == 204)
			{
				return foodType == 3;
			}
			return false;
		}
		return true;
	}

	private List<int> GetAllProductIds(int configId)
	{
		List<int> list = new List<int>();
		TDProductsMultiQuality data = TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetData(configId, showErrorTips: false);
		if (data.productId == null)
		{
			return list;
		}
		for (int i = 0; i < data.productId.Count; i++)
		{
			if (data.productId.get_Item(i).Count > 1)
			{
				list.Add(data.productId.get_Item(i).get_Item(1));
			}
		}
		return list;
	}

	private void AddDefaultGradeMaterials(List<ProductMaterialData> result, List<List<int>> mats, int grade, bool useGrade)
	{
		if (mats == null)
		{
			return;
		}
		for (int i = 0; i < mats.Count; i++)
		{
			int num = mats.get_Item(i).get_Item(0);
			int itemNum = mats.get_Item(i).get_Item(1);
			int num2 = (useGrade ? TDFoodMaterialGroupTable.GetItemId(num, grade) : TDFoodMaterialGroupTable.GetItemId(num, 1));
			if (num2 == 0)
			{
				TDFoodMaterialGroup data = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetData(num, showErrorTips: false);
				if (data.id > 0)
				{
					using Dictionary<int, int>.Enumerator enumerator = data.includeItems.GetEnumerator();
					if (enumerator.MoveNext())
					{
						num2 = enumerator.Current.Key;
					}
				}
			}
			if (num2 != 0)
			{
				result.Add(new ProductMaterialData
				{
					ItemType = 3,
					ItemId = num2,
					ItemNum = itemNum
				});
			}
		}
	}

	private List<ProductConfigData> CloneProductConfigDataList(List<ProductConfigData> source)
	{
		List<ProductConfigData> list = new List<ProductConfigData>();
		for (int i = 0; i < source.Count; i++)
		{
			ProductConfigData productConfigData = source.get_Item(i);
			list.Add(new ProductConfigData
			{
				Id = productConfigData.Id,
				Quality = productConfigData.Quality,
				ProductId = productConfigData.ProductId,
				ProductIdList = ((productConfigData.ProductIdList == null) ? null : new List<int>(productConfigData.ProductIdList)),
				IsFood = productConfigData.IsFood,
				FoodGroupId = productConfigData.FoodGroupId,
				IsLock = productConfigData.IsLock,
				IsGray = productConfigData.IsGray,
				OverLimit = productConfigData.OverLimit,
				LockIconActive = productConfigData.LockIconActive,
				UnlockText = productConfigData.UnlockText,
				PetNeededIconActive = productConfigData.PetNeededIconActive,
				ItemData = productConfigData.ItemData,
				ItemName = productConfigData.ItemName,
				BuildingId = productConfigData.BuildingId,
				TabId = productConfigData.TabId,
				FoodType = productConfigData.FoodType,
				DefaultCommonItemId = productConfigData.DefaultCommonItemId,
				CommonIcon = productConfigData.CommonIcon,
				PriceChangePercent = productConfigData.PriceChangePercent
			});
		}
		return list;
	}

	private List<QuickProductConfigData> CloneQuickProductConfigDataList(List<QuickProductConfigData> source)
	{
		List<QuickProductConfigData> list = new List<QuickProductConfigData>();
		for (int i = 0; i < source.Count; i++)
		{
			list.Add(new QuickProductConfigData
			{
				ProductId = source.get_Item(i).ProductId,
				ItemId = source.get_Item(i).ItemId,
				ItemType = source.get_Item(i).ItemType,
				UnlockCondition = source.get_Item(i).UnlockCondition,
				MaxCount = source.get_Item(i).MaxCount,
				IsLock = source.get_Item(i).IsLock,
				IsGray = source.get_Item(i).IsGray
			});
		}
		return list;
	}

	public int GetBuildingLimitCount(int groupId, out bool hasLimitCount)
	{
		hasLimitCount = false;
		if (!TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetInstance().BuildingGroupMapping.TryGetValue(groupId, out var value) || value == null || value.Count == 0)
		{
			return 0;
		}
		hasLimitCount = true;
		int num = 0;
		for (int i = 0; i < value.Count; i++)
		{
			TDHomeBuildingNum data = TDBaseTable<TDHomeBuildingNumTable, TDHomeBuildingNum, int>.GetData(value.get_Item(i), showErrorTips: false);
			if (AzurWorld.ConditionMgr.CheckCond(data.unlockCondition))
			{
				num += data.addNum;
			}
		}
		return num;
	}
}
