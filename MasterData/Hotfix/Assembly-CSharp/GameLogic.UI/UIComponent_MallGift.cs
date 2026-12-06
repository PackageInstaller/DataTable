using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_MallGift : UIComponentBase
{
	public UI2DSprite sprite_icon;

	public UILabel label_name;

	public UILabel label_count;

	[Header("剩余")]
	public GameObject uiObj_limit;

	public UILabel label_limit;

	[Header("货币")]
	public GameObject uiObj_coin;

	public UI2DSprite sprite_coin;

	public UILabel label_coin;

	public GameObject uiObj_currency;

	public UILabel label_currency;

	public UILabel label_price;

	public GameObject uiObj_free;

	[Header("限时")]
	public GameObject uiObj_limitTime;

	public UILabel label_limitTime;

	[Header("售空")]
	public Transform trans_soldOut;

	[Header("红点")]
	public Transform trans_red;

	private CSV_shop csv_shop;

	private int _boughtCount;

	private bool _isSoldOut;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		if (_isSoldOut)
		{
			string text = Localization.Get("CS_AutoExportText164");
			if (csv_shop.terms_type == 2)
			{
				text = Localization.Get("CS_AutoExportText165");
			}
			else if (csv_shop.terms_type == 3)
			{
				text = Localization.Get("CS_AutoExportText166");
			}
			CommonUI.ShowFloatText(text);
		}
		else
		{
			BuyClick();
		}
	}

	public void RefreshData(CSV_shop csv, int boughtCount)
	{
		csv_shop = csv;
		_boughtCount = boughtCount;
		if (csv_shop != null)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(csv.ArrItems[0].cItemId);
			if (data != null)
			{
				RefreshName(data.name);
				RefreshIcon(data);
				RefreshCount();
				RefreshSoldOut(csv, boughtCount);
				RefreshLimitTime();
				RefreshPrice(csv_shop);
				SetRedPoint();
			}
		}
	}

	public void RefreshName(string name)
	{
		GLMisc.SetText(label_name, GLMisc.StringText(name));
	}

	public void RefreshIcon(GameData_Item itemData)
	{
		if (itemData.itemType == 103)
		{
			GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(itemData.icon));
		}
		else if (itemData.itemType == 102)
		{
			GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(itemData.icon));
		}
		else
		{
			GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(itemData.icon));
		}
	}

	public void RefreshCount()
	{
		if (label_count != null && label_count.transform.parent != null)
		{
			GLMisc.SetActive(label_count.transform.parent, in_enable: false);
		}
	}

	public void RefreshPrice(CSV_shop csv)
	{
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(csv.id);
		if (cSV_shopPay != null && csv.is_pay == 1)
		{
			GLMisc.SetActive(uiObj_free, in_enable: false);
			GLMisc.SetActive(uiObj_coin, in_enable: false);
			GLMisc.SetActive(uiObj_currency, in_enable: true);
			ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay);
			if (productModel != null)
			{
				GLMisc.SetText(label_price, productModel.formatterPrice);
			}
			else
			{
				GLMisc.SetText(label_price, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay.amount_cny / 100f).ToString("F2"));
			}
			return;
		}
		if (csv.pay_value == 0)
		{
			GLMisc.SetActive(uiObj_free, in_enable: true);
			GLMisc.SetActive(uiObj_coin, in_enable: false);
			GLMisc.SetActive(uiObj_currency, in_enable: false);
			return;
		}
		if (cSV_shopPay != null && csv.is_pay == 0)
		{
			GLMisc.SetActive(uiObj_free, in_enable: false);
			GLMisc.SetActive(uiObj_coin, in_enable: false);
			GLMisc.SetActive(uiObj_currency, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_free, in_enable: false);
		GLMisc.SetActive(uiObj_coin, in_enable: true);
		GLMisc.SetActive(uiObj_currency, in_enable: false);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(csv.pay_item_id);
		if (data != null)
		{
			GLMisc.SetUI2DSprite_Coin(sprite_coin, data.icon);
			GLMisc.SetText(label_coin, csv.pay_value.ToString());
		}
	}

	public void RefreshSoldOut(CSV_shop csv, int boughtCount)
	{
		if (csv.terms_count > boughtCount)
		{
			_isSoldOut = false;
			GLMisc.SetActive(trans_soldOut, in_enable: false);
			GLMisc.SetActive(uiObj_limit, in_enable: true);
			string text = (csv.terms_count - boughtCount).ToString();
			string text2 = null;
			if (csv_shop.terms_type == 1)
			{
				text2 = Localization.Get("UI_Shop_LimitTypeDay");
			}
			else if (csv_shop.terms_type == 2)
			{
				text2 = Localization.Get("UI_Shop_LimitTypeWeek");
			}
			else if (csv_shop.terms_type == 3)
			{
				text2 = Localization.Get("UI_Shop_LimitTypeMonth");
			}
			else if (csv_shop.terms_type == 99)
			{
				text2 = Localization.Get("UI_Shop_LimitTypeForever");
			}
			GLMisc.SetText(label_limit, text2 + text);
		}
		else
		{
			_isSoldOut = true;
			GLMisc.SetActive(trans_soldOut, in_enable: true);
			GLMisc.SetActive(uiObj_limit, in_enable: false);
		}
	}

	public void RefreshLimitTime()
	{
		GLMisc.SetActive(uiObj_limitTime, in_enable: false);
		if (csv_shop != null && csv_shop.sell_end_at > 0)
		{
			GLMisc.SetActive(uiObj_limitTime, in_enable: true);
			if (csv_shop.terms_type == 1)
			{
				GLMisc.SetText(label_limitTime, GLMisc.ParseTimeStrDH(Misc.GetNextDayZero()));
			}
			else if (csv_shop.terms_type == 2)
			{
				GLMisc.SetText(label_limitTime, GLMisc.ParseTimeStrDH(Misc.GetNextWeekZero()));
			}
			else if (csv_shop.terms_type == 3)
			{
				GLMisc.SetText(label_limitTime, GLMisc.ParseTimeStrDH(Misc.GetNextMonthZero()));
			}
			else if (csv_shop.terms_type == 99)
			{
				long timestamp = Misc.GetTimestamp();
				TimeSpan timeSpan = TimeSpan.FromMilliseconds(csv_shop.sell_end_at) - TimeSpan.FromSeconds(timestamp);
				GLMisc.SetText(label_limitTime, GLMisc.ParseTimeStrDH(timeSpan));
			}
		}
	}

	private void BuyClick()
	{
		CommonUI.OpenMallItemBuyGiftPack(csv_shop, null, csv_shop.terms_count, _boughtCount);
	}

	public void SetRedPoint()
	{
		bool flag = Singleton<RedManager>.Get().CheckShopItemRed(csv_shop);
		bool flag2 = Singleton<RedManager>.Get().CheckShopNewItemRed(csv_shop);
		GLMisc.SetRedPoint(trans_red, flag | flag2);
		if (flag2)
		{
			Singleton<RedManager>.Get().RemoveShopNewItemRed(csv_shop);
			Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Shop>()?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_Mall_RefreshNewItemRedPoint>()?.Invoke();
		}
	}
}
