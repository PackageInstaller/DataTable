using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

public class Page_LevelGift : MonoBehaviour
{
	public Animation _animation;

	[Header("免费")]
	public UILabel label_freeTitle;

	public UILabel label_freeLv;

	public UI2DSprite sprite_freeIcon;

	public UIGrid grid_freeItemList;

	public Transform trans_freeItemPrefab;

	public GameObject uiObj_freeBuy;

	public GameObject uiObj_freeMask;

	public GameObject uiObj_freeSoldOut;

	[Header("付费")]
	public UILabel label_payTitle;

	public UILabel label_payLv;

	public UI2DSprite sprite_payIcon;

	public UIGrid grid_payItemList;

	public Transform trans_payItemPrefab;

	public GameObject uiObj_payBuy;

	public GameObject uiObj_payCoin;

	public UILabel label_payCoin;

	public UI2DSprite sprite_payCoinIcon;

	public GameObject uiObj_payCurrency;

	public UILabel label_price;

	public GameObject uiObj_payMask;

	public GameObject uiObj_paySoldOut;

	private CSV_shop _freeShopData;

	private CSV_shop _payShopData;

	public void RefreshPage(List<CSV_shop> listItem, Dictionary<int, int> dictBoughtCount)
	{
		_animation?.Play("UI_Mall_LevelGift");
		if (dictBoughtCount == null)
		{
			dictBoughtCount = new Dictionary<int, int>();
		}
		int level = Singleton<PlayerManager>.Get().Master.Level;
		List<CSV_shop> list = new List<CSV_shop>();
		List<CSV_shop> list2 = new List<CSV_shop>();
		for (int i = 0; i < listItem.Count; i++)
		{
			if (listItem.get_Item(i).pay_value == 0)
			{
				list.Add(listItem.get_Item(i));
			}
			else
			{
				list2.Add(listItem.get_Item(i));
			}
		}
		list.Sort((CSV_shop x, CSV_shop y) => x.limitInt.CompareTo(y.limitInt));
		list2.Sort((CSV_shop x, CSV_shop y) => x.limitInt.CompareTo(y.limitInt));
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = (dictBoughtCount.ContainsKey(list.get_Item(num).id) ? dictBoughtCount.get_Item(list.get_Item(num).id) : 0);
			if ((level >= list.get_Item(num).limitInt && num2 <= 0) || num == list.Count - 1)
			{
				RefreshFreeGift(list.get_Item(num), num2 > 0, level);
				break;
			}
		}
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			int num4 = (dictBoughtCount.ContainsKey(list2.get_Item(num3).id) ? dictBoughtCount.get_Item(list2.get_Item(num3).id) : 0);
			if ((level >= list2.get_Item(num3).limitInt && num4 <= 0) || num3 == list2.Count - 1)
			{
				RefreshPayGift(list2.get_Item(num3), num4 > 0, level);
				break;
			}
		}
	}

	public void RefreshFreeGift(CSV_shop csvShop, bool isGetted, int level)
	{
		_freeShopData = csvShop;
		GLMisc.SetText(label_freeLv, "LV." + csvShop.limitInt);
		if (isGetted)
		{
			GLMisc.SetActive(uiObj_freeBuy, in_enable: false);
			GLMisc.SetActive(uiObj_freeSoldOut, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_freeSoldOut, in_enable: false);
			if (level >= csvShop.limitInt)
			{
				GLMisc.SetActive(uiObj_freeBuy, in_enable: true);
				GLMisc.SetActive(uiObj_freeMask, in_enable: false);
				GLMisc.SetRedPoint(uiObj_freeBuy.transform, active: true, 180, 70);
			}
			else
			{
				GLMisc.SetActive(uiObj_freeBuy, in_enable: false);
				GLMisc.SetActive(uiObj_freeMask, in_enable: true);
			}
		}
		if (csvShop.ArrItems == null || csvShop.ArrItems.Length == 0)
		{
			return;
		}
		int cItemId = csvShop.ArrItems[0].cItemId;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data != null)
		{
			GLMisc.SetUI2DSprite_Item(sprite_freeIcon, data.icon);
			GLMisc.SetText(label_freeTitle, data.name);
		}
		GLMisc.ReleaseChildItems(grid_freeItemList.transform);
		List<VecInt2> giftList = GetGiftList(cItemId);
		for (int i = 0; i < giftList.Count; i++)
		{
			int x = giftList.get_Item(i).x;
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data2 != null)
			{
				UINode_LevelGift component = GLMisc.GetChildWithClone(grid_freeItemList.transform, i.ToString(), trans_freeItemPrefab).GetComponent<UINode_LevelGift>();
				if (component != null)
				{
					component.RefreshData(data2, giftList.get_Item(i).y);
					component.PlayShowAnim(0.2f + (float)i * 0.05f);
				}
			}
		}
		grid_freeItemList.Reposition();
	}

	public void RefreshPayGift(CSV_shop csvShop, bool isGetted, int level)
	{
		_payShopData = csvShop;
		GLMisc.SetText(label_payLv, "LV." + csvShop.limitInt);
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(csvShop.id);
		if (cSV_shopPay != null && csvShop.is_pay == 1)
		{
			GLMisc.SetActive(uiObj_payCoin, in_enable: false);
			GLMisc.SetActive(uiObj_payCurrency, in_enable: true);
			ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay);
			if (productModel != null)
			{
				GLMisc.SetText(label_price, productModel.formatterPrice);
			}
			else
			{
				GLMisc.SetText(label_price, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay.amount_cny / 100f).ToString("F2"));
			}
		}
		else if (cSV_shopPay != null && csvShop.is_pay == 0)
		{
			GLMisc.SetActive(uiObj_payCoin, in_enable: false);
			GLMisc.SetActive(uiObj_payCurrency, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_payCoin, in_enable: true);
			GLMisc.SetActive(uiObj_payCurrency, in_enable: false);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(csvShop.pay_item_id);
			if (data == null)
			{
				return;
			}
			GLMisc.SetUI2DSprite_Coin(sprite_payCoinIcon, data.icon);
			GLMisc.SetText(label_payCoin, csvShop.pay_value.ToString());
		}
		if (isGetted)
		{
			GLMisc.SetActive(uiObj_payBuy, in_enable: false);
			GLMisc.SetActive(uiObj_paySoldOut, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_paySoldOut, in_enable: false);
			if (level >= csvShop.limitInt)
			{
				GLMisc.SetActive(uiObj_payBuy, in_enable: true);
				GLMisc.SetActive(uiObj_payMask, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_payBuy, in_enable: false);
				GLMisc.SetActive(uiObj_payMask, in_enable: true);
			}
		}
		if (csvShop.ArrItems == null || csvShop.ArrItems.Length == 0)
		{
			return;
		}
		int cItemId = csvShop.ArrItems[0].cItemId;
		GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data2 != null)
		{
			GLMisc.SetUI2DSprite_Item(sprite_payIcon, data2.icon);
			GLMisc.SetText(label_payTitle, data2.name);
		}
		GLMisc.ReleaseChildItems(grid_payItemList.transform);
		List<VecInt2> giftList = GetGiftList(cItemId);
		for (int i = 0; i < giftList.Count; i++)
		{
			int x = giftList.get_Item(i).x;
			GameData_Item data3 = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data3 != null)
			{
				UINode_LevelGift component = GLMisc.GetChildWithClone(grid_payItemList.transform, i.ToString(), trans_payItemPrefab).GetComponent<UINode_LevelGift>();
				if (component != null)
				{
					component.RefreshData(data3, giftList.get_Item(i).y);
					component.PlayShowAnim(0.2f + (float)i * 0.05f);
				}
			}
		}
		grid_payItemList.Reposition();
	}

	public void CB_ClickPayBuyBtn()
	{
		if (_payShopData != null)
		{
			CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(_payShopData.id);
			if (cSV_shopPay != null)
			{
				Singleton<PayManager>.Get().CreatePayOrder(cSV_shopPay.id);
			}
			else
			{
				GLMisc.BuyItem(_payShopData.id, 1);
			}
		}
	}

	public void CB_ClickFreeBuyBtn()
	{
		if (_freeShopData != null)
		{
			GLMisc.BuyItem(_freeShopData.id, 1);
		}
	}

	private List<VecInt2> GetGiftList(int itemId)
	{
		List<VecInt2> list = new List<VecInt2>();
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemId);
		if (data != null)
		{
			string extraTip = data.extraTip;
			if (!string.IsNullOrEmpty(extraTip))
			{
				string[] array = GLMisc.ParseCsvContent(extraTip);
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = GLMisc.ParseCsvContent(array[i], ';');
					try
					{
						int in_x = int.Parse(array2[0]);
						int in_y = int.Parse(array2[1]);
						list.Add(new VecInt2(in_x, in_y));
					}
					catch
					{
						Debug.LogError($"是不是表配错了，看看Item表id:{data.ID}的_extra_tip, id和数量必须要有");
					}
				}
			}
		}
		return list;
	}
}
