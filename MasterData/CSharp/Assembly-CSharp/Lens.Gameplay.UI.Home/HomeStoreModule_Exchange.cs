using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_Exchange : HomeStoreModuleBase
{
	public enum EExchangePriceState
	{
		Unchanged,
		Lower,
		Upper
	}

	private struct ExchangeJumpProduct
	{
		public int productId;

		public bool canMake;

		public bool hasPlacedBuilding;

		public int mainRewardPrice;
	}

	private const string LocalKey_NewsOpenTime = "home_exchange_news_open_time";

	private const string LocalKey_IncomeHistoryTime = "home_exchange_income_history_open_time";

	private HomeExchangeInfoData _exchangeInfoData;

	private HomeExchangeBoxData _exchangeBoxData;

	private HomeExchangeHistoryData _exchangeHistoryData;

	public double dayRefreshSecond;

	public int weekLimitIncome = int.MaxValue;

	private Dictionary<int, Dictionary<int, TDHomeExchangeItem>> type2ItemIdTplDIc;

	private Dictionary<long, int> m_priceChangeCache;

	public HomeExchangeInfoData ExchangeInfoData => _exchangeInfoData;

	public HomeExchangeBoxData ExchangeBoxData => _exchangeBoxData;

	public HomeExchangeHistoryData ExchangeHistoryData => _exchangeHistoryData;

	public override void OnInit()
	{
		base.OnInit();
		_exchangeInfoData = new HomeExchangeInfoData();
		_exchangeBoxData = new HomeExchangeBoxData();
		type2ItemIdTplDIc = new Dictionary<int, Dictionary<int, TDHomeExchangeItem>>();
		m_priceChangeCache = new Dictionary<long, int>();
		_exchangeHistoryData = new HomeExchangeHistoryData();
		foreach (var (_, value) in TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetInstance())
		{
			if (!type2ItemIdTplDIc.TryGetValue(value.type, out var value2))
			{
				value2 = new Dictionary<int, TDHomeExchangeItem>();
				type2ItemIdTplDIc.Add(value.type, value2);
			}
			if (!value2.ContainsKey(value.itemId))
			{
				value2.Add(value.itemId, value);
			}
		}
		weekLimitIncome = TDGameExtend.intVal(TDGameTable.GetData("HOME_EXCHANGE_SELL_LIMIT"));
		dayRefreshSecond = TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME")) * 3600;
	}

	public override void OnClear()
	{
		m_priceChangeCache?.Clear();
	}

	public void OnSCHome_6219(int errorCode, HomeExchangeNewInfo data)
	{
		if (data != null)
		{
			if (_exchangeInfoData == null)
			{
				_exchangeInfoData = new HomeExchangeInfoData();
			}
			_exchangeInfoData.Populate(data);
			m_priceChangeCache?.Clear();
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeExchangeInfoRefresh);
			LuaShitManager.GetTable("L_HomeStore").DoAction("call", "homeStore_refreshExchangeInfo");
		}
	}

	public void OnSCHome_ExchangeInfo_6228(int errorCode, SCHomeExchangeInfo data)
	{
		if (_exchangeHistoryData == null)
		{
			_exchangeHistoryData = new HomeExchangeHistoryData();
		}
		if (data.history != null)
		{
			_exchangeHistoryData.Populate(data.history);
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeExchangeHistoryRefresh);
		}
	}

	public void OnSCHome_ExchangeObj_6229(int errorCode, SCExchangeObj data)
	{
		DealSCExchangeObj(data);
	}

	public void ReqAddExchangeBoxItem(int id, int num, int guid, Action cb = null)
	{
		CSAddExchangeObj cSAddExchangeObj = ProtoFactory.Get<CSAddExchangeObj>();
		cSAddExchangeObj.id = (uint)id;
		cSAddExchangeObj.num = (uint)num;
		cSAddExchangeObj.guid = (uint)guid;
		cSAddExchangeObj.type = (uint)TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetData(id).type;
		NetManager.SendMessage(CSProtoIDType.CSProtoCSAddExchangeObj, cSAddExchangeObj, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				cb?.Invoke();
			}
		});
	}

	public void ReqRemoveExchangeBoxItem(int id, int guid, Action cb = null)
	{
		CSCancelExangeObj cSCancelExangeObj = ProtoFactory.Get<CSCancelExangeObj>();
		cSCancelExangeObj.id = (uint)id;
		cSCancelExangeObj.guid = (uint)guid;
		NetManager.SendMessage(CSProtoIDType.CSProtoCSCancelExangeObj, cSCancelExangeObj, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				cb?.Invoke();
			}
		});
	}

	public void ReqSettleImmediately(Action cb = null)
	{
		CSSettleImmediately data = ProtoFactory.Get<CSSettleImmediately>();
		NetManager.SendMessage(CSProtoIDType.CSProtoCSSettleImmediately, data, (int errorCode, object msgData) =>
		{
			if (errorCode == 0 && msgData is SCSettleImmediatelyAward sCSettleImmediatelyAward)
			{
				DealSCExchangeObj(sCSettleImmediatelyAward.objInfo);
				WorldAdapter.ShowFullPageReward(sCSettleImmediatelyAward.award.rewards, null, null);
				cb?.Invoke();
			}
		});
	}

	public void ReqClearExchangeBoxItem(Action cb = null)
	{
		CSCancelAllObj data = ProtoFactory.Get<CSCancelAllObj>();
		NetManager.SendMessage(CSProtoIDType.CSProtoCSCancelAllObj, data, (int errorCode, object msgData) =>
		{
			if (errorCode == 0)
			{
				cb?.Invoke();
			}
		});
	}

	private void DealSCExchangeObj(SCExchangeObj exchangeObj)
	{
		if (exchangeObj != null)
		{
			_exchangeBoxData.Populate(exchangeObj);
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeExchangeBoxItemRefresh);
		}
	}

	public void ReqGetIncomeHistory(Action cb = null)
	{
		CSHistoryReport data = ProtoFactory.Get<CSHistoryReport>();
		NetManager.SendMessage(CSProtoIDType.CSProtoCSHistoryReport, data, (int errorCode, object msgData) =>
		{
			if (errorCode == 0 && msgData is SCHistoryReport sData)
			{
				if (_exchangeHistoryData == null)
				{
					_exchangeHistoryData = new HomeExchangeHistoryData();
				}
				_exchangeHistoryData.Populate(sData);
				cb?.Invoke();
			}
		});
	}

	public int GetPriceChange(int id)
	{
		if (ExchangeInfoData.priceInfoDic.TryGetValue(id, out var value))
		{
			return value.priceChangePercent;
		}
		return 0;
	}

	private static long MakePriceChangeCacheKey(int itemType, int itemId)
	{
		return ((long)itemType << 32) + itemId;
	}

	public int GetPriceChangeByItem(int itemType, int itemId)
	{
		long key = MakePriceChangeCacheKey(itemType, itemId);
		if (m_priceChangeCache != null && m_priceChangeCache.TryGetValue(key, out var value))
		{
			return value;
		}
		int num = 0;
		if (type2ItemIdTplDIc != null && type2ItemIdTplDIc.TryGetValue(itemType, out var value2) && value2.TryGetValue(itemId, out var value3))
		{
			num = GetPriceChange(value3.id);
		}
		if (m_priceChangeCache == null)
		{
			m_priceChangeCache = new Dictionary<long, int>();
		}
		m_priceChangeCache.set_Item(key, num);
		return num;
	}

	public bool IsPriceUpByItemId(int itemId, int itemType)
	{
		if (IsItemPriceUpByTag(itemId, itemType))
		{
			return true;
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId, showErrorTips: false);
		if (data == null || data.type != 310)
		{
			return false;
		}
		TDHomeSeeds data2 = TDBaseTable<TDHomeSeedsTable, TDHomeSeeds, int>.GetData(data.subId, showErrorTips: false);
		if (data2 == null)
		{
			return false;
		}
		List<int> homeDropId = data2.homeDropId;
		if (homeDropId == null || homeDropId.Count == 0)
		{
			return false;
		}
		TDHomeDrop data3 = TDBaseTable<TDHomeDropTable, TDHomeDrop, int>.GetData(homeDropId.get_Item(0), showErrorTips: false);
		if (data3 == null)
		{
			return false;
		}
		List<int> itemId2 = data3.itemId;
		if (itemId2 == null || itemId2.Count == 0)
		{
			return false;
		}
		return IsItemPriceUpByTag(itemId2.get_Item(0), data3.itemType);
	}

	private bool IsItemPriceUpByTag(int itemId, int itemType)
	{
		if (type2ItemIdTplDIc == null || !type2ItemIdTplDIc.TryGetValue(itemType, out var value) || !value.TryGetValue(itemId, out var value2))
		{
			return false;
		}
		List<int> tag = value2.tag;
		if (tag == null || tag.Count == 0)
		{
			return false;
		}
		List<int> list = ExchangeInfoData?.riseTags;
		if (list == null || list.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < tag.Count; i++)
		{
			if (list.Contains(tag.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public int GetPriceAndStateByProductId(int productId, out EExchangePriceState priceState)
	{
		priceState = EExchangePriceState.Unchanged;
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
		if (data == null)
		{
			return 0;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
		return GetPriceAndStateByItemId(list.get_Item(0).itemId, list.get_Item(0).itemType, out priceState);
	}

	public int GetPriceAndStateByItemId(int itemId, int resType, out EExchangePriceState priceState)
	{
		priceState = EExchangePriceState.Unchanged;
		if (type2ItemIdTplDIc.TryGetValue(resType, out var value) && value.TryGetValue(itemId, out var value2))
		{
			int priceChange = GetPriceChange(value2.id);
			if (priceChange > 0)
			{
				priceState = EExchangePriceState.Upper;
			}
			else if (priceChange < 0)
			{
				priceState = EExchangePriceState.Lower;
			}
			return Mathf.CeilToInt((float)(value2.price * (100 + priceChange)) / 100f);
		}
		return -1;
	}

	public int GetMaxAddableNum(HomeExchangeBagItemData itemData)
	{
		int priceChange = GetPriceChange(itemData.id);
		int num = Mathf.CeilToInt((float)(itemData.config.price * (100 + priceChange)) / 100f);
		int sameItemNum = 0;
		int num2 = _exchangeBoxData.CalculateItemsPriceExcludeItem(itemData, out sameItemNum);
		return Mathf.Min((weekLimitIncome - num2 - _exchangeBoxData.weekIncome) / num - sameItemNum, itemData.num);
	}

	public void FillAllExchangeItem(List<HomeExchangeBagItemData> result)
	{
		result.Clear();
		GetAccessoryList(result);
		BagManager bagMgr = AzurWorld.BagMgr;
		foreach (var (id, config) in TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetInstance())
		{
			if (config.type != 15)
			{
				int itemNumByItemId = bagMgr.getItemNumByItemId(config.itemId);
				if (itemNumByItemId > 0)
				{
					result.Add(new HomeExchangeBagItemData
					{
						id = id,
						config = config,
						finalPriceChangePercent = GetPriceChange(id),
						num = itemNumByItemId
					});
				}
			}
		}
	}

	public List<HomeExchangeBagItemData> GetAllExchangeItem()
	{
		List<HomeExchangeBagItemData> result = new List<HomeExchangeBagItemData>();
		FillAllExchangeItem(result);
		return result;
	}

	private void GetAccessoryList(List<HomeExchangeBagItemData> productList)
	{
		if (!type2ItemIdTplDIc.ContainsKey(15))
		{
			return;
		}
		Dictionary<int, TDHomeExchangeItem> dictionary = type2ItemIdTplDIc.get_Item(15);
		foreach (CellBasicItemParams accessoryData in AzurWorld.BagMgr.GetAccessoryDataList())
		{
			if (dictionary.TryGetValue(accessoryData.itemId, out var value))
			{
				productList.Add(new HomeExchangeBagItemData
				{
					id = value.id,
					guid = (int)accessoryData.guid,
					config = value,
					finalPriceChangePercent = GetPriceChange(value.id),
					num = 1
				});
			}
		}
	}

	public void RecordNewsPanelOpenTime()
	{
		GameUtil.SetLocalValue("home_exchange_news_open_time", (int)TimeUtility.NowServer);
	}

	public bool IsNewsPanelOpenedToday()
	{
		int localIntVal = GameUtil.GetLocalIntVal("home_exchange_news_open_time");
		if (localIntVal <= 0)
		{
			return false;
		}
		return TimeUtility.IsSameDay(localIntVal, TimeUtility.NowServer);
	}

	public void RecordIncomeHistoryPanelOpenTime()
	{
		GameUtil.SetLocalValue("home_exchange_income_history_open_time", (int)TimeUtility.NowServer);
	}

	public bool IsIncomeHistoryOpenedToday()
	{
		int localIntVal = GameUtil.GetLocalIntVal("home_exchange_income_history_open_time");
		if (localIntVal <= 0)
		{
			return false;
		}
		return TimeUtility.IsSameDay((double)localIntVal - dayRefreshSecond, TimeUtility.NowServer - dayRefreshSecond);
	}

	public void OpenHistoyPanel(bool needTip = true, Action<bool> callback = null)
	{
		if (_exchangeHistoryData == null || _exchangeHistoryData.NeedReqData)
		{
			ReqGetIncomeHistory(() =>
			{
				if (!PageHomeExchangeIncomeHistory.Check())
				{
					if (needTip)
					{
						AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get("notice_exchange_financialreport_empty_tips"));
					}
					callback?.Invoke(obj: false);
				}
				else
				{
					callback?.Invoke(obj: true);
					UIManager.Open(PageHomeExchangeIncomeHistory.PageName);
				}
			});
		}
		else if (!PageHomeExchangeIncomeHistory.Check())
		{
			if (needTip)
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get("notice_exchange_financialreport_empty_tips"));
			}
			callback?.Invoke(obj: false);
		}
		else
		{
			callback?.Invoke(obj: true);
			UIManager.Open(PageHomeExchangeIncomeHistory.PageName);
		}
	}

	public void JumpToMakeProductByTag(int tagId)
	{
		if (LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			return;
		}
		List<ExchangeJumpProduct> list = new List<ExchangeJumpProduct>();
		HashSet<int> placedProdGroups = GetPlacedProdGroups();
		foreach (var (_, tDHomeExchangeItem2) in TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetInstance())
		{
			List<int> tag = tDHomeExchangeItem2.tag;
			if (tag == null || !tag.Contains(tagId))
			{
				continue;
			}
			List<int> list2 = FindProductIdsByMainReward(tDHomeExchangeItem2.type, tDHomeExchangeItem2.itemId);
			if (list2.Count == 0)
			{
				continue;
			}
			int priceChangeByItem = GetPriceChangeByItem(tDHomeExchangeItem2.type, tDHomeExchangeItem2.itemId);
			int mainRewardPrice = (int)((float)tDHomeExchangeItem2.price * ((float)(100 + priceChangeByItem) / 100f));
			for (int i = 0; i < list2.Count; i++)
			{
				if (!IsProductUnlockedId(list2.get_Item(i)))
				{
					continue;
				}
				List<int> list3 = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(list2.get_Item(i), showErrorTips: false).group;
				bool hasPlacedBuilding = false;
				if (list3 != null)
				{
					for (int j = 0; j < list3.Count; j++)
					{
						if (placedProdGroups.Contains(list3.get_Item(j)))
						{
							hasPlacedBuilding = true;
							break;
						}
					}
				}
				list.Add(new ExchangeJumpProduct
				{
					productId = list2.get_Item(i),
					canMake = IsProductMaterialEnough(list2.get_Item(i)),
					hasPlacedBuilding = hasPlacedBuilding,
					mainRewardPrice = mainRewardPrice
				});
			}
		}
		if (list.Count == 0)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get("notice_home_skip_exchange_no_unlock_product"));
			return;
		}
		list.Sort((ExchangeJumpProduct a, ExchangeJumpProduct b) =>
		{
			if (a.hasPlacedBuilding != b.hasPlacedBuilding)
			{
				if (!a.hasPlacedBuilding)
				{
					return 1;
				}
				return -1;
			}
			if (a.canMake != b.canMake)
			{
				if (!a.canMake)
				{
					return 1;
				}
				return -1;
			}
			return (a.mainRewardPrice != b.mainRewardPrice) ? b.mainRewardPrice.CompareTo(a.mainRewardPrice) : a.productId.CompareTo(b.productId);
		});
		TryJumpToProductByProductId(list.get_Item(0).productId, showMissingTips: true);
	}

	private static List<int> FindProductIdsByMainReward(int rewardItemType, int rewardItemId)
	{
		List<int> list = new List<int>();
		List<TDProducts> productsByRewardType = TDProductsTable.GetProductsByRewardType(rewardItemType);
		if (productsByRewardType == null)
		{
			return list;
		}
		for (int i = 0; i < productsByRewardType.Count; i++)
		{
			List<RewardData> list2 = DataUtil.ParseRewardConfig(productsByRewardType.get_Item(i).rewardId);
			if (list2 != null && list2.Count > 0 && list2.get_Item(0).itemId == rewardItemId)
			{
				list.Add(productsByRewardType.get_Item(i).id);
			}
		}
		return list;
	}

	private static bool IsProductUnlockedId(int productId)
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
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

	private static HashSet<int> GetPlacedProdGroups()
	{
		HashSet<int> hashSet = new HashSet<int>();
		HomeStore store = HomeStore.GetStore();
		foreach (var (_, tDHomeBuildingProduction2) in TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance())
		{
			TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(tDHomeBuildingProduction2.id, showErrorTips: false);
			if (data.id > 0 && store.GetBuildCountByGroupId(data.groupId) > 0)
			{
				hashSet.Add(tDHomeBuildingProduction2.groupId);
			}
		}
		return hashSet;
	}

	private bool IsProductMaterialEnough(int productId)
	{
		HomeStoreModule_Product productModule = HomeStore.GetStore().ProductModule;
		int configIdByProductId = TDProductsMultiQualityTable.GetConfigIdByProductId(productId);
		if (configIdByProductId != 0)
		{
			return productModule.IsFoodMaterialEnough(configIdByProductId);
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
		if (data.id <= 0)
		{
			return false;
		}
		if (!productModule.IsMaterialEnough(Singleton<TableMgr>.Instance.GetListListInt(data.materialVStr)))
		{
			return false;
		}
		List<int> materialSelect = data.materialSelect;
		if (materialSelect == null || materialSelect.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < materialSelect.Count; i++)
		{
			bool flag = false;
			List<TDProductsMaterialGroup> materialGroupsByGroupID = TDProductsMaterialGroupTable.GetMaterialGroupsByGroupID(materialSelect.get_Item(i));
			for (int j = 0; j < materialGroupsByGroupID.Count; j++)
			{
				if (productModule.IsMaterialEnough(Singleton<TableMgr>.Instance.GetListListInt(materialGroupsByGroupID.get_Item(j).materialVStr)))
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

	private bool TryJumpToProductByProductId(int productId, bool showMissingTips)
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
		if (data.id <= 0)
		{
			return false;
		}
		List<int> list = data.group;
		if (list == null || list.Count == 0)
		{
			return false;
		}
		List<RewardData> list2 = DataUtil.ParseRewardConfig(data.rewardId);
		if (list2 == null || list2.Count == 0)
		{
			return false;
		}
		return TryJumpToProductByGroups(new HashSet<int>(list), list2.get_Item(0).itemId, showMissingTips);
	}

	private bool TryJumpToProductByGroups(HashSet<int> prodGroups, int rewardItemId, bool showMissingTips)
	{
		List<int> buildingIdsByProdGroups = GetBuildingIdsByProdGroups(prodGroups);
		if (buildingIdsByProdGroups.Count == 0)
		{
			return false;
		}
		if (TrySelectPlacedBuilding(buildingIdsByProdGroups, out var guid, out var buildingId))
		{
			DoJump(guid, buildingId, rewardItemId);
			return true;
		}
		if (showMissingTips)
		{
			ShowMissingBuildingTips(buildingIdsByProdGroups);
		}
		return false;
	}

	private HashSet<int> GetProdGroupsByMainReward(int rewardItemType, int rewardItemId)
	{
		HashSet<int> hashSet = new HashSet<int>();
		List<int> list = FindProductIdsByMainReward(rewardItemType, rewardItemId);
		for (int i = 0; i < list.Count; i++)
		{
			TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(list.get_Item(i), showErrorTips: false);
			if (data.id <= 0)
			{
				continue;
			}
			List<int> list2 = data.group;
			if (list2 != null)
			{
				for (int j = 0; j < list2.Count; j++)
				{
					hashSet.Add(list2.get_Item(j));
				}
			}
		}
		return hashSet;
	}

	private List<int> GetBuildingIdsByProdGroups(HashSet<int> prodGroups)
	{
		List<int> list = new List<int>();
		if (prodGroups == null || prodGroups.Count == 0)
		{
			return list;
		}
		foreach (var (_, tDHomeBuildingProduction2) in TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetInstance())
		{
			if (prodGroups.Contains(tDHomeBuildingProduction2.groupId) && !list.Contains(tDHomeBuildingProduction2.id))
			{
				list.Add(tDHomeBuildingProduction2.id);
			}
		}
		return list;
	}

	private bool TrySelectPlacedBuilding(List<int> buildingIds, out int guid, out int buildingId)
	{
		guid = 0;
		buildingId = 0;
		HomeStore store = HomeStore.GetStore();
		for (int i = 0; i < buildingIds.Count; i++)
		{
			TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingIds.get_Item(i), showErrorTips: false);
			if (data.id <= 0)
			{
				continue;
			}
			List<int> allBuildGuidByGroupId = store.GetAllBuildGuidByGroupId(data.groupId);
			if (allBuildGuidByGroupId == null || allBuildGuidByGroupId.Count == 0)
			{
				continue;
			}
			if (buildingId == 0)
			{
				guid = allBuildGuidByGroupId.get_Item(0);
				buildingId = buildingIds.get_Item(i);
			}
			for (int j = 0; j < allBuildGuidByGroupId.Count; j++)
			{
				if (store.ProductModule.CheckProduceQueueAvaliable((uint)allBuildGuidByGroupId.get_Item(j)))
				{
					guid = allBuildGuidByGroupId.get_Item(j);
					buildingId = buildingIds.get_Item(i);
					return true;
				}
			}
		}
		return guid != 0;
	}

	private void DoJump(int buildingGuid, int buildingId, int rewardItemId)
	{
		int groupId = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingId, showErrorTips: false).groupId;
		int productIdByGroupAndReward = TDProductsTable.GetProductIdByGroupAndReward(TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData(buildingId, showErrorTips: false).groupId, rewardItemId);
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productIdByGroupAndReward, showErrorTips: false);
		PageProduct.PageProductOptions options = new PageProduct.PageProductOptions
		{
			BuildingGuid = (uint)buildingGuid,
			BuildingId = (uint)buildingId,
			BuildingType = TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(groupId, showErrorTips: false).type,
			IsFromHomeCenter = true,
			SelectTabId = ((data.id > 0) ? data.tabId : 0),
			SelProductId = productIdByGroupAndReward,
			JumpTab = new PageProduct.PageProductOptions.JumpTabParam
			{
				ItemId = rewardItemId
			}
		};
		if (UIManager.GetPage("pageProduct") != null)
		{
			UIManager.Close("pageProduct");
		}
		UIManager.Open("pageProduct", options);
	}

	private void ShowMissingBuildingTips(List<int> buildingIds)
	{
		HomeStore store = HomeStore.GetStore();
		int num = 0;
		for (int i = 0; i < buildingIds.Count; i++)
		{
			HomeBagBuildData homeBagBuildData = store.GetHomeBagBuildData(buildingIds.get_Item(i));
			if (homeBagBuildData.IsValid && homeBagBuildData.TotalNum > 0 && (num == 0 || buildingIds.get_Item(i) < num))
			{
				num = buildingIds.get_Item(i);
			}
		}
		if (num != 0)
		{
			string value = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(num, showErrorTips: false).name.value;
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get("notice_home_skip_building_unbulit", value));
			return;
		}
		int num2 = buildingIds.get_Item(0);
		for (int j = 1; j < buildingIds.Count; j++)
		{
			if (buildingIds.get_Item(j) < num2)
			{
				num2 = buildingIds.get_Item(j);
			}
		}
		string value2 = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(num2, showErrorTips: false).name.value;
		List<int> buildingIdsByProdGroups = GetBuildingIdsByProdGroups(GetProdGroupsByMainReward(13, num2));
		string arg = string.Empty;
		if (buildingIdsByProdGroups.Count > 0)
		{
			arg = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingIdsByProdGroups.get_Item(0), showErrorTips: false).name.value;
			if (TrySelectPlacedBuilding(buildingIdsByProdGroups, out var guid, out var buildingId))
			{
				arg = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(buildingId, showErrorTips: false).name.value;
				AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get("notice_home_skip_building_missing", value2, arg));
				DoJump(guid, buildingId, num2);
				return;
			}
		}
		AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.Get("notice_home_skip_building_missing", value2, arg));
	}
}
