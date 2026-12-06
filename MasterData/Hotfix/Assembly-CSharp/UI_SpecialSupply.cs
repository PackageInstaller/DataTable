using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_SpecialSupply : UIBase
{
	public GameObject uiObj_effect;

	public UILabel uiLabel_number;

	public UILabel uiLabel_pricePrefix;

	public UILabel uiLabel_priceNumber;

	public static bool NeedShow;

	private static Ctrl_Shop ctrl_Shop => MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		refresh();
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__RefreshInfoAfterBuy>(sig_Shop__RefreshInfoAfterBuy);
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__RefreshInfoAfterBuy>(sig_Shop__RefreshInfoAfterBuy);
	}

	public static void ShouldShowSpecialSupplyBought()
	{
	}

	public void CB_buy()
	{
		CSV_shop csv = getCsv();
		if (csv != null)
		{
			CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(csv.id);
			if (cSV_shopPay != null && csv.is_pay == 1)
			{
				Singleton<PayManager>.Get().CreatePayOrder(cSV_shopPay.id);
			}
		}
	}

	public void CB_todayNotShow()
	{
	}

	private void refresh()
	{
		CSV_shop csv = getCsv();
		if (csv == null)
		{
			return;
		}
		if (csv.ArrItems != null && csv.ArrItems.Length != 0 && csv.ArrItems[0] != null)
		{
			ProtoData_UseItem protoData_UseItem = csv.ArrItems[0];
			uiLabel_number.text = "x" + protoData_UseItem.itemNum;
		}
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(csv.id);
		if (cSV_shopPay != null && csv.is_pay == 1)
		{
			ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay);
			if (productModel != null)
			{
				GLMisc.SetText(uiLabel_priceNumber, productModel.formatterPrice);
			}
			else
			{
				GLMisc.SetText(uiLabel_priceNumber, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay.amount_cny / 100f).ToString("F2"));
			}
		}
	}

	private static CSV_shop getCsv()
	{
		ctrl_Shop.RP_RequestShopData();
		List<CSV_shopType> shopTypeList = ctrl_Shop.GetShopTypeList(ShopType.SpecialSupply, all: true);
		if (shopTypeList.Count > 0 && shopTypeList.get_Item(0) != null)
		{
			int id = shopTypeList.get_Item(0).id;
			List<CSV_shop> shopData = ctrl_Shop.GetShopData(id, getAll: true);
			if (shopData.Count > 0 && shopData.get_Item(0) != null)
			{
				return shopData.get_Item(0);
			}
		}
		return null;
	}

	private static int getBuyCount()
	{
		CSV_shop csv = getCsv();
		if (csv != null)
		{
			Dictionary<int, int> shopHistoryBought = ctrl_Shop.GetShopHistoryBought(csv.shop_id);
			if (shopHistoryBought != null && shopHistoryBought.ContainsKey(csv.id))
			{
				return shopHistoryBought.get_Item(csv.id);
			}
		}
		return 0;
	}

	private void sig_Shop__RefreshInfoAfterBuy()
	{
		if (getBuyCount() > 0)
		{
			closeMe();
		}
	}
}
