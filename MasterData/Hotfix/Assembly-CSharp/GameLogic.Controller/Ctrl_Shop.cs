using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Shop : UIController<ShopModel>
{
	private Dictionary<int, List<CSV_shop>> _dicAllShopData = new Dictionary<int, List<CSV_shop>>();

	private Dictionary<int, List<CSV_shopMall>> _dicAllMallData = new Dictionary<int, List<CSV_shopMall>>();

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__FinishBuy>(CallBack_FinishBuy);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__FinishBuy>(CallBack_FinishBuy);
	}

	public void InitShopItemList(ProtoData_history[] protoData, ProtoData_payInfo payInfo)
	{
		Model.InitShopHistoryData(protoData);
		Model.GetPayShopItem();
		Model.UpdatePayInfo(payInfo);
		Model.InitShopTypeList();
		_dicAllShopData.Clear();
	}

	public void InitFirstRechargeRewardRecord(int[] days, int maxDay)
	{
		Model.FirstRechargeRewardGotList.Clear();
		for (int i = 0; i < days.Length; i++)
		{
			Model.FirstRechargeRewardGotList.Add(days[i]);
		}
		Model.FirstRechargeRewardMaxDay = maxDay;
	}

	public void RP_RequestShopData()
	{
		List<CSV_shop> all_shop = ClientCsvCacheSystem.GetAll_shop();
		InitShopData(all_shop);
	}

	public void Proto_GetFirstRechargeReward(int shopId, int day)
	{
		string url = Proto_Shop_Recharge_getReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_Recharge_getReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (!Model.FirstRechargeRewardGotList.Contains(day))
				{
					Model.FirstRechargeRewardGotList.Add(day);
				}
				if (proto.DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
					CommonUI.ShowRewardList(proto.DATA);
					Singleton<SignalManager>.Get().Find<Signal_Flush_FirstRecharge_AfterGetReward>()?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, shopId, day);
	}

	public void Proto_RefreshFirstRechargeReward(int shopId)
	{
		string url = Proto_Shop_Recharge_getInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Shop_Recharge_getInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				InitFirstRechargeRewardRecord(proto.DATA.days, proto.DATA.curRewardDay);
				Singleton<SignalManager>.Get().Find<Signal_Flush_FirstRecharge_RefreshRewardState>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, shopId);
	}

	private void CallBack_FinishBuy(int itemId, int num)
	{
		Model.RefreshHistoryLimitBuyNum(itemId, num);
		FlushData_SetResource();
	}

	private void InitShopData(List<CSV_shop> data_Shop)
	{
		InitShopItemList(data_Shop);
		RefreshPayList();
	}

	private void InitShopItemList(List<CSV_shop> data_Shop)
	{
		foreach (KeyValuePair<int, List<CSV_shop>> dicAllShopDatum in _dicAllShopData)
		{
			dicAllShopDatum.Value.Clear();
		}
		foreach (CSV_shop item in data_Shop)
		{
			int shop_id = item.shop_id;
			if (_dicAllShopData.ContainsKey(shop_id))
			{
				_dicAllShopData.get_Item(shop_id).Add(item);
				continue;
			}
			_dicAllShopData.Add(shop_id, new List<CSV_shop> { item });
		}
	}

	private bool CheckBuddyShardIsMax(CSV_shop csvShop)
	{
		if (csvShop.ArrItems != null)
		{
			for (int i = 0; i < csvShop.ArrItems.Length; i++)
			{
				int cItemId = csvShop.ArrItems[i].cItemId;
				int itemNum = csvShop.ArrItems[i].itemNum;
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
				if (data != null && data.itemType == 33)
				{
					int characterAwakenMaxNeedShard = DataMisc.GetCharacterAwakenMaxNeedShard(cItemId);
					if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(cItemId) + itemNum > characterAwakenMaxNeedShard)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CheckShopItemShouldBeShow(CSV_shop csvShop)
	{
		bool flag = true;
		long serverTime_tsMs = Misc.GetServerTime_tsMs();
		flag = (csvShop.sell_start_at == 0L || (serverTime_tsMs >= csvShop.sell_start_at && serverTime_tsMs <= csvShop.sell_end_at)) && flag;
		if (csvShop.characterId > 0 && Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(csvShop.characterId) == null)
		{
			return false;
		}
		return flag;
	}

	private bool CheckShopItemLinkOther(CSV_shop shopItem)
	{
		if (shopItem.link_id != 0)
		{
			ProtoData_history shopHistory = Model.GetShopHistory(shopItem.link_id);
			if (shopHistory == null || shopHistory.num <= 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckShopItemLevelLimit(CSV_shop csvShop)
	{
		if (csvShop.limitInt > 0 && csvShop.limitInt > Singleton<PlayerManager>.Get().Master.Level)
		{
			return true;
		}
		return false;
	}

	private bool CheckShopItemForeverLimitBuy(CSV_shop csvShop)
	{
		ProtoData_history shopHistory = Model.GetShopHistory(csvShop.id);
		if (shopHistory != null && csvShop.terms_count != 0 && shopHistory.num == csvShop.terms_count && csvShop.terms_type == 99)
		{
			return true;
		}
		return false;
	}

	private bool CheckShopItemLimitBuy(CSV_shop csvShop)
	{
		ProtoData_history shopHistory = GetBindModel().GetShopHistory(csvShop.id);
		if (shopHistory != null && csvShop.terms_count != 0 && shopHistory.num == csvShop.terms_count)
		{
			return true;
		}
		return false;
	}

	public bool CheckShopItemCanBuy(CSV_shop csvShop)
	{
		if (csvShop == null)
		{
			return false;
		}
		if (CheckShopItemLimitBuy(csvShop))
		{
			return false;
		}
		if (!CheckShopItemShouldBeShow(csvShop))
		{
			return false;
		}
		if (CheckShopItemLinkOther(csvShop))
		{
			return false;
		}
		if (CheckShopItemLevelLimit(csvShop))
		{
			return false;
		}
		return true;
	}

	public bool CheckShopItemIsBuy(CSV_shop csvShop)
	{
		ProtoData_history shopHistory = Model.GetShopHistory(csvShop.id);
		if (shopHistory != null && shopHistory.num > 0)
		{
			return true;
		}
		return false;
	}

	public List<int> GetFirstRechargeRecord()
	{
		return Model.FirstRechargeRewardGotList;
	}

	public int GetFirstRechargeMaxDay()
	{
		return Model.FirstRechargeRewardMaxDay;
	}

	public List<CSV_shopType> GetShopTypeList(ShopType type, bool all = false)
	{
		List<CSV_shopType> list = new List<CSV_shopType>();
		for (int i = 0; i < Model.CsvShopTypes.Count; i++)
		{
			if (Model.CsvShopTypes.get_Item(i).shop_type == (int)type && (all || !CheckShopItemIsEmpty(Model.CsvShopTypes.get_Item(i))))
			{
				list.Add(Model.CsvShopTypes.get_Item(i));
			}
		}
		list.Sort((CSV_shopType left, CSV_shopType right) =>
		{
			if (left.shop_prior > right.shop_prior)
			{
				return 1;
			}
			return (left != right) ? (-1) : 0;
		});
		return list;
	}

	private bool CheckShopItemIsEmpty(CSV_shopType shopType)
	{
		if (GetShopData(shopType.id).Count <= 0)
		{
			return true;
		}
		return false;
	}

	public List<CSV_shop> GetShopData(int shopId, bool getAll = false)
	{
		if (_dicAllShopData.ContainsKey(shopId))
		{
			List<CSV_shop> list = _dicAllShopData.get_Item(shopId);
			List<CSV_shop> list2 = new List<CSV_shop>();
			{
				foreach (CSV_shop item in list)
				{
					if (CheckShopItemShouldBeShow(item) && (!CheckShopItemForeverLimitBuy(item) || getAll) && !CheckBuddyShardIsMax(item) && !CheckShopItemLinkOther(item))
					{
						list2.Add(item);
					}
				}
				return list2;
			}
		}
		return new List<CSV_shop>();
	}

	public Dictionary<int, int> GetShopHistoryBought(int shopId)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (_dicAllShopData.ContainsKey(shopId))
		{
			List<CSV_shop> list = _dicAllShopData.get_Item(shopId);
			for (int i = 0; i < list.Count; i++)
			{
				ProtoData_history shopHistory = Model.GetShopHistory(list.get_Item(i).id);
				if (shopHistory != null && !dictionary.ContainsKey(shopHistory.id))
				{
					dictionary.Add(shopHistory.id, shopHistory.num);
				}
			}
		}
		return dictionary;
	}

	public void FlushData_SetResource()
	{
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		Singleton<SignalManager>.Get().Find<Signal_Flush_MainMenu_SetResource>()?.Invoke(master.Stamina, master.MaxStaminia, master.Gold, master.Gem, master.RmbGem);
	}

	public List<int> GetShopPayItemType(int shopId)
	{
		List<int> list = new List<int>();
		if (!_dicAllShopData.ContainsKey(shopId))
		{
			return list;
		}
		List<CSV_shop> list2 = _dicAllShopData.get_Item(shopId);
		for (int i = 0; i < list2.Count; i++)
		{
			int pay_item_id = list2.get_Item(i).pay_item_id;
			if (list.IndexOf(pay_item_id) == -1)
			{
				list.Add(pay_item_id);
			}
		}
		if (shopId == 999 || shopId == 201 || shopId == 202)
		{
			list.Clear();
			list.Add(1);
			list.Add(5);
		}
		list.Sort((int left, int right) =>
		{
			if (left > right)
			{
				return 1;
			}
			return (left != right) ? (-1) : 0;
		});
		return list;
	}

	public List<int> GetFirstRechargeList()
	{
		List<int> result = new List<int>();
		if (Model.PayInfo != null && Model.PayInfo.firstPayInfo != null)
		{
			result = new List<int>(Model.PayInfo.firstPayInfo);
		}
		return result;
	}

	public CSV_shopType GetShopTypeData(int shopTypeId)
	{
		return ClientCsvCacheSystem.Get_shopType(shopTypeId);
	}

	private void RefreshPayList()
	{
		ProtoData_Pay__produceListData[] payShopDatas = GetBindModel().PayShopDatas;
		if (payShopDatas != null && payShopDatas.Length != 0 && _dicAllShopData.ContainsKey(999))
		{
			List<CSV_shop> list = new List<CSV_shop>();
			for (int i = 0; i < payShopDatas.Length; i++)
			{
				CSV_shop item = new CSV_shop
				{
					name = payShopDatas[i].product_name + "|" + payShopDatas[i].icon,
					pay_value = payShopDatas[i].amount,
					shop_id = 999
				};
				list.Add(item);
			}
			_dicAllShopData.set_Item(999, list);
		}
	}

	public void ShowRewardList(ProtoData_Item[] getItemList, ProtoData_UseItem[] useItemList)
	{
		if (getItemList == null)
		{
			return;
		}
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		List<ProtoData_Item> allGetItemList = new List<ProtoData_Item>();
		bool flag = false;
		for (int i = 0; i < getItemList.Length; i++)
		{
			if (getItemList[i].Csv != null && getItemList[i].Csv.forceUse == 1)
			{
				flag = true;
			}
			else
			{
				allGetItemList.Add(getItemList[i]);
			}
		}
		master.PackageSubSystem.UpdateData_numIncrease(getItemList, (ProtoData_Item[] getList) =>
		{
			for (int j = 0; j < getList.Length; j++)
			{
				allGetItemList.Add(getList[j]);
			}
			CommonUI.ShowRewardList(allGetItemList, null, null, null, isMerge: true, inDungeon: true);
		});
		master.PackageSubSystem.UpdateData_numDecrease(useItemList);
		if (!flag)
		{
			CommonUI.ShowRewardList(new List<ProtoData_Item>(getItemList), null, null, null, isMerge: true, inDungeon: true);
		}
	}

	public void BuyShopDailyGift(int id, Action action)
	{
		Model.proto_Shop_DailyGift(id, () =>
		{
			action?.Invoke();
		});
	}

	public void UpdateShopItemHistory(ProtoData_vrPay__shopInfo shopInfo)
	{
		if (shopInfo != null)
		{
			Model.RefreshHistoryLimitBuyNum(shopInfo.shop_id, shopInfo.num);
		}
	}

	public void UpdateFristRechargeHistory(CSV_shopPay shopPay)
	{
		if (shopPay != null && shopPay.double_num > 0)
		{
			Model.UpdateFirstPayInfo(shopPay.id);
		}
	}

	public void UpdateTotalRecharge(int total)
	{
		Model.UpdateTotalRecharge(total);
	}

	public void UpdateTotalRechargeCNY(int total)
	{
		Model.UpdateTotalRechargeCNY(total);
	}

	public void UpdateTotalRechargeHistory(int id)
	{
		Model.UpdateTotalRechargeHistory(id);
	}

	public bool CheckIsGettedTotalRechargeReward(int id)
	{
		if (Model.PayInfo != null && Model.PayInfo.payRewards != null)
		{
			return Model.PayInfo.payRewards.Contains(id);
		}
		return false;
	}

	public bool CheckIsGettedAnyTotalRechargeReward()
	{
		if (Model.PayInfo != null && Model.PayInfo.payRewards != null)
		{
			return Model.PayInfo.payRewards.Length != 0;
		}
		return false;
	}

	public int GetTotalRechargeNum()
	{
		if (Model.PayInfo != null)
		{
			return Model.PayInfo.amount_cny;
		}
		return 0;
	}

	public bool CheckIsShopType(int shopId)
	{
		return Model.ShopTypeIds.Contains(shopId);
	}

	public bool CheckIsMallType(int shopId)
	{
		return Model.MallTypeIds.Contains(shopId);
	}
}
