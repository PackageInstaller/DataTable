using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_ActivityCharacterShopSup : UIController<ActivityCharacterShopSupModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Item__Change>(CallBack_UpdateCoin);
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__FinishBuy>(CallBack_FinishBuy);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Item__Change>(CallBack_UpdateCoin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__FinishBuy>(CallBack_FinishBuy);
	}

	public void InitShopItemList(ProtoData_history[] protoData)
	{
		Model.InitShopHistoryData(protoData);
	}

	public void RP_RequestShopData()
	{
		FlushData_RefreshInfo();
		FlushData_RefreshShopItem();
		FlushData_SetCoin();
	}

	private void CallBack_UpdateCoin(int cItemId)
	{
		FlushData_SetCoin();
	}

	private void CallBack_FinishBuy(int itemId, int num)
	{
		Model.RefreshHistoryLimitBuyNum(itemId, num);
		FlushData_RefreshShopItem();
		FlushData_SetCoin();
	}

	private void FlushData_RefreshInfo()
	{
		if (Model.CsvShopType != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Shop_RefreshShopInfo>()?.Invoke(Model.CsvShopType, Model.ActivityData);
		}
	}

	private void FlushData_RefreshShopItem()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Shop_RefreshInfoAfterBuy>()?.Invoke(Model.ShopDataList, Model.DictShopHistory);
	}

	private void FlushData_SetCoin()
	{
		if (Model.ShopDataList == null || Model.ShopDataList.Count == 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Shop_RefreshCoinInfo>()?.Invoke(null);
			return;
		}
		List<int> list = new List<int>();
		List<CSV_shop> shopDataList = Model.ShopDataList;
		for (int i = 0; i < shopDataList.Count; i++)
		{
			if (!list.Contains(shopDataList.get_Item(i).pay_item_id))
			{
				list.Add(shopDataList.get_Item(i).pay_item_id);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCharacterSup_Shop_RefreshCoinInfo>()?.Invoke(list);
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
		ProtoData_history shopHistory = Model.GetShopHistory(csvShop.id);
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
		return true;
	}
}
