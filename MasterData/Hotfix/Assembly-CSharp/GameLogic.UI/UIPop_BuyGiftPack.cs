using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_BuyGiftPack : UIBase
{
	private int _MAX_BUY_COUNT = 10;

	[Header("基础信息")]
	public UI2DSprite uiSprite_Rarity;

	[Header("普通礼包")]
	public UILabel label_name;

	public UILabel label_desc;

	public UI2DSprite uiSprite_Icon;

	public Transform trans_Remain;

	public UILabel uiLabel_Remain;

	[Header("价格")]
	public Transform trans_directPurchase;

	public UILabel uiLabel_directPrice;

	public UILabel uiLbale_currency;

	public Transform trans_coin;

	public UILabel uiLabel_coinPrice;

	public UI2DSprite sprite_coin;

	public GameObject uiObj_buyBtn;

	[Header("奖励展示")]
	public UILayoutTable uILayoutTable;

	public GameObject uiObj_nowTitle;

	public UILabel label_getNow;

	public Transform trans_getItem;

	public UIGrid grid_getNow;

	public GameObject uiObj_dailyTitle;

	public UILabel label_getDaily;

	public UIGrid grid_getDaily;

	[Header("限时")]
	public GameObject TimeCountNode;

	public UILabel uiLabel_TimeCount;

	private Ctrl_Shop _ctrlShop;

	private long _endTimeStamp = -1L;

	private int _buyCount = 1;

	private int _perPrice;

	private int _costOwnNum;

	private CSV_shop _data;

	private int BuyCount
	{
		get
		{
			return _buyCount;
		}
		set
		{
			_buyCount = value;
		}
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Mall__refreshBuyPop>(refreshData);
		_ctrlShop = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Mall__refreshBuyPop>(refreshData);
	}

	private void Update()
	{
		if (_endTimeStamp != -1)
		{
			SetTimeCount();
		}
	}

	public void refreshData(CSV_shop shopData, List<VecInt2> showItemList = null, int limit = -1, int usedCount = 0)
	{
		_data = shopData;
		if (_data != null)
		{
			SetItemType(shopData);
			SetPrice(shopData);
			SetBuyInfo(shopData, usedCount);
			SetTimeCount();
		}
	}

	private void SetItemType(CSV_shop shopData)
	{
		if (shopData.ArrItems != null && shopData.ArrItems.Length != 0)
		{
			int cItemId = shopData.ArrItems[0].cItemId;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
			if (data != null)
			{
				SetItemBase(data);
				List<VecInt2> giftList = GetGiftList(data.extraTip);
				List<VecInt2> dailyGiftList = GetDailyGiftList(shopData);
				SetGetItemNowAndDailyDesc(shopData);
				SetGetItemList(giftList, dailyGiftList);
				SetGetItemDesc(data);
			}
		}
	}

	private void SetItemBase(GameData_Item item)
	{
		if (item != null)
		{
			GLMisc.SetUI2DSprite(uiSprite_Icon, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(item.icon));
			int rarity = ((item.rare == 0) ? 1 : item.rare);
			SetRarity(rarity);
			GLMisc.SetText(label_name, item.name);
		}
	}

	private void SetRarity(int rarity)
	{
		GLMisc.SetColor(uiSprite_Rarity, CommonColor.GetRarity(rarity));
	}

	private void SetPrice(CSV_shop shopData)
	{
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(shopData.id);
		GLMisc.SetActive(uiObj_buyBtn, in_enable: true);
		if (cSV_shopPay != null && shopData.is_pay == 1)
		{
			GLMisc.SetActive(trans_directPurchase, in_enable: true);
			GLMisc.SetActive(trans_coin, in_enable: false);
			ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay);
			if (productModel != null)
			{
				GLMisc.SetText(uiLabel_directPrice, productModel.formatterPrice);
			}
			else
			{
				GLMisc.SetText(uiLabel_directPrice, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay.amount_cny / 100f).ToString("F2"));
			}
			return;
		}
		if (shopData.pay_value == 0)
		{
			GLMisc.SetActive(trans_directPurchase, in_enable: false);
			GLMisc.SetActive(trans_coin, in_enable: false);
			return;
		}
		if (cSV_shopPay != null && shopData.is_pay == 0)
		{
			GLMisc.SetActive(uiObj_buyBtn, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_directPurchase, in_enable: false);
		GLMisc.SetActive(trans_coin, in_enable: true);
		_perPrice = ((shopData.sale_value == 0 || !DataMisc.CheckShopItemBeingDiscount(shopData)) ? shopData.pay_value : shopData.sale_value);
		GLMisc.SetText(uiLabel_coinPrice, GLMisc.DealItemNum(_perPrice));
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(shopData.pay_item_id);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(sprite_coin, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(data.icon));
		}
	}

	private void SetBuyInfo(CSV_shop shopData, int usedCount)
	{
		int num = (_costOwnNum = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(shopData.pay_item_id));
		if (shopData.terms_count == 0)
		{
			_MAX_BUY_COUNT = num / _perPrice;
			GLMisc.SetActive(trans_Remain, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_Remain, in_enable: true);
		_MAX_BUY_COUNT = shopData.terms_count - usedCount;
		string arg = null;
		if (shopData.terms_type == 1)
		{
			arg = Localization.Get("UI_Shop_LimitTypeDay");
		}
		else if (shopData.terms_type == 2)
		{
			arg = Localization.Get("UI_Shop_LimitTypeWeek");
		}
		else if (shopData.terms_type == 3)
		{
			arg = Localization.Get("UI_Shop_LimitTypeMonth");
		}
		else if (shopData.terms_type == 99)
		{
			arg = Localization.Get("UI_Shop_LimitTypeForever");
		}
		GLMisc.SetText(uiLabel_Remain, $"{arg}{usedCount}/{shopData.terms_count}");
	}

	private void SetGetItemNowAndDailyDesc(CSV_shop shopData)
	{
		if (shopData.gift_type == 1)
		{
			GLMisc.SetText(label_getNow, GLMisc.StringText("UI_Radom_Gift_Package"));
			GLMisc.SetText(label_getDaily, GLMisc.StringText("UIPop_BuyGiftPack_AutoExportText91"));
		}
		else
		{
			GLMisc.SetText(label_getNow, GLMisc.StringText("UIPop_BuyGiftPack_AutoExportText89"));
			GLMisc.SetText(label_getDaily, GLMisc.StringText("UIPop_BuyGiftPack_AutoExportText91"));
		}
	}

	private void SetGetItemList(List<VecInt2> showItemList, List<VecInt2> dailyItemList)
	{
		if (showItemList != null)
		{
			GLMisc.SetActive(grid_getNow, in_enable: true);
			GLMisc.SetActive(uiObj_nowTitle, in_enable: true);
			GLMisc.HideAllChild(grid_getNow.transform);
			for (int i = 0; i < showItemList.Count; i++)
			{
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(showItemList.get_Item(i).x);
				Transform childWithClone = GLMisc.GetChildWithClone(grid_getNow.transform, i.ToString(), trans_getItem);
				if (!(childWithClone == null) && data != null)
				{
					childWithClone.GetComponent<Component_GiftItem>()?.RefreshData(data, showItemList.get_Item(i).y);
				}
			}
			grid_getNow.Reposition();
		}
		else
		{
			GLMisc.SetActive(grid_getNow, in_enable: false);
			GLMisc.SetActive(uiObj_nowTitle, in_enable: false);
		}
		if (dailyItemList != null && dailyItemList.Count > 0)
		{
			GLMisc.SetActive(grid_getDaily, in_enable: true);
			GLMisc.SetActive(uiObj_dailyTitle, in_enable: true);
			GLMisc.HideAllChild(grid_getDaily.transform);
			for (int j = 0; j < dailyItemList.Count; j++)
			{
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(dailyItemList.get_Item(j).x);
				Transform childWithClone2 = GLMisc.GetChildWithClone(grid_getDaily.transform, j.ToString(), trans_getItem);
				if (!(childWithClone2 == null) && data2 != null)
				{
					childWithClone2.GetComponent<Component_GiftItem>()?.RefreshData(data2, dailyItemList.get_Item(j).y);
				}
			}
			grid_getDaily.Reposition();
		}
		else
		{
			GLMisc.SetActive(grid_getDaily, in_enable: false);
			GLMisc.SetActive(uiObj_dailyTitle, in_enable: false);
		}
		uILayoutTable.Reposition();
	}

	private void SetGetItemDesc(GameData_Item itemData)
	{
		if (itemData != null && itemData.itemType == 106)
		{
			GLMisc.SetText(label_desc, GLMisc.StringText("UIPop_BuyGiftPack_OptionalGift"));
		}
	}

	public void SetTimeCount()
	{
		if (_data.sell_end_at != 0L)
		{
			GLMisc.SetActive(TimeCountNode, in_enable: true);
			long timestamp = Misc.GetTimestamp();
			_endTimeStamp = _data.sell_end_at;
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(_endTimeStamp) - TimeSpan.FromSeconds(timestamp);
			int days = timeSpan.Days;
			int hours = timeSpan.Hours;
			int minutes = timeSpan.Minutes;
			int seconds = timeSpan.Seconds;
			if (days >= 1)
			{
				uiLabel_TimeCount.text = days + Localization.Get("CS_AutoExportText188");
				return;
			}
			uiLabel_TimeCount.text = string.Format("{0}{1}:{2}:{3}", GLMisc.StringText("UIPop_BuyGiftPack_LimitTime"), hours, minutes, seconds);
		}
		else
		{
			GLMisc.SetActive(TimeCountNode, in_enable: false);
		}
	}

	public void btn_buy()
	{
		if (_data == null)
		{
			return;
		}
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(_data.id);
		if (cSV_shopPay != null && _data.is_pay == 1)
		{
			Singleton<PayManager>.Get().CreatePayOrder(cSV_shopPay.id);
		}
		else if (cSV_shopPay == null && _data.is_pay == 0)
		{
			int num = _perPrice * BuyCount;
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(_data.pay_item_id);
			if (num > itemNumber)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_ShopText1"));
				return;
			}
			GLMisc.BuyItem(_data.id, BuyCount);
		}
		CloseNowUI();
	}

	public void CloseNowUI()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_BuyGiftPack });
	}

	private List<VecInt2> GetGiftList(string extraTip)
	{
		List<VecInt2> list = new List<VecInt2>();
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
					Debug.LogError("是不是表配错了，看看");
				}
			}
		}
		return list;
	}

	private List<VecInt2> GetDailyGiftList(CSV_shop shopData)
	{
		List<VecInt2> result = new List<VecInt2>();
		if (shopData.type == 4)
		{
			CSV_shopDailyGift cSV_shopDailyGift = ClientCsvCacheSystem.Get_ShopDailyGift(shopData.id);
			if (cSV_shopDailyGift != null)
			{
				result = GLMisc.ParseMultiVec2FromStr_noCache(cSV_shopDailyGift.itemsStr);
			}
		}
		return result;
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
