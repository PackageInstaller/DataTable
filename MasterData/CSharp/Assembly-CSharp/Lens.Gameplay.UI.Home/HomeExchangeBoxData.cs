using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI.Home;

public class HomeExchangeBoxData
{
	public bool IsValid;

	public List<HomeExchangeBoxItemData> itemList = new List<HomeExchangeBoxItemData>();

	public int weekIncome;

	public double lastUpdtaTime;

	public bool NeedReqData
	{
		get
		{
			if (IsValid)
			{
				return !TimeUtility.IsSameDay(lastUpdtaTime, TimeUtility.Now);
			}
			return true;
		}
	}

	public void Populate(SCExchangeObj sData)
	{
		if (sData.objInfoes == null)
		{
			return;
		}
		lastUpdtaTime = TimeUtility.Now;
		IsValid = true;
		weekIncome = (int)sData.settleNum;
		int count = itemList.Count;
		int count2 = sData.objInfoes.Count;
		for (int i = 0; i < count2; i++)
		{
			if (i < count)
			{
				HomeExchangeBoxItemData value = itemList.get_Item(i);
				value.Populate(sData.objInfoes.get_Item(i));
				itemList.set_Item(i, value);
			}
			else
			{
				HomeExchangeBoxItemData item = default;
				item.Populate(sData.objInfoes.get_Item(i));
				itemList.Add(item);
			}
		}
		if (count > count2)
		{
			for (int num = count - 1; num >= count2; num--)
			{
				itemList.RemoveAt(num);
			}
		}
	}

	public int CalculateItemsPrice()
	{
		HomeStoreModule_Exchange exchangeModule = StoreManager.GetStore<HomeStore>().ExchangeModule;
		int num = 0;
		foreach (HomeExchangeBoxItemData item in itemList)
		{
			int priceChange = exchangeModule.GetPriceChange(item.exchangeItemId);
			TDHomeExchangeItem exchangeTpl = item.exchangeTpl;
			int num2 = Mathf.CeilToInt((float)(exchangeTpl.price * (100 + priceChange)) / 100f) * item.num;
			num += num2;
		}
		return num;
	}

	public int CalculateItemsPriceExcludeItem(HomeExchangeBagItemData itemData, out int sameItemNum)
	{
		sameItemNum = 0;
		if (itemData.config.type == 15)
		{
			return CalculateItemsPrice();
		}
		HomeStoreModule_Exchange exchangeModule = StoreManager.GetStore<HomeStore>().ExchangeModule;
		int num = 0;
		foreach (HomeExchangeBoxItemData item in itemList)
		{
			if (item.exchangeItemId == itemData.id)
			{
				sameItemNum = item.num;
				continue;
			}
			int priceChange = exchangeModule.GetPriceChange(item.exchangeItemId);
			TDHomeExchangeItem exchangeTpl = item.exchangeTpl;
			int num2 = Mathf.CeilToInt((float)(exchangeTpl.price * (100 + priceChange)) / 100f) * item.num;
			num += num2;
		}
		return num;
	}
}
