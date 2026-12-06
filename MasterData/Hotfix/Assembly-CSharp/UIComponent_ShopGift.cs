using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_ShopGift : UIComponentBase
{
	[Header("物品背景品级")]
	public UI2DSprite uiSprite_RarityBG;

	[Header("物品图标")]
	public UI2DSprite uiSprite_Item;

	public UILabel uiLabel_ItemName;

	[Header("限时消息")]
	public GameObject uiObj_BottomTip;

	public UILabel uiLabel_BottomTip;

	[Header("价格")]
	public GameObject uiObj_Price;

	public Transform trans_price;

	public UI2DSprite uiSprite_priceIcon;

	public UILabel uiLabel_price;

	public Transform trans_free;

	[Header("折扣")]
	public Transform trans_discount;

	public Transform trans_priceDiscount;

	public UI2DSprite uiSprite_priceIconDiscount;

	public UILabel uiLabel_priceBefore;

	public UILabel uiLabel_priceNow;

	[Header("数量")]
	public UILabel uiLabel_ItemNum;

	public UI2DSprite sprite_CountBg;

	[Header("遮罩")]
	public GameObject uiObj_mask;

	public UILabel uiLabel_unlockLevel;

	public Transform trans_soldOut;

	[Header("遮罩隐藏列表")]
	public GameObject[] arrObj_maskHidden;

	[Header("限购数量")]
	public GameObject uiObj_limitBuy;

	[Header("红点")]
	public Transform trans_redPoint;

	public UILabel uiLabel_limitBuy;

	private long _endTimeStamp = -1L;

	private int _limit = -1;

	private bool _isLock;

	private bool _isSellOut;

	private int _boughtCount;

	public GameData_Item CItem { get; private set; }

	public CSV_shop Data { get; private set; }

	public new void Update()
	{
		if (_endTimeStamp != -1)
		{
			SetBottomTip();
		}
	}

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		if (_isLock)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("UI_PlayerLevel_NotEnough"),
				string.Empty
			});
		}
		else if (_isSellOut)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Localization.Get("CS_AutoExportText166"),
				string.Empty
			});
		}
		else
		{
			BuyClick();
		}
	}

	public void RefreshData(CSV_shop protoData, int boughtCount)
	{
		Data = protoData;
		_boughtCount = boughtCount;
		if (Data.ArrItems != null && Data.ArrItems.Length != 0)
		{
			GameData_Item gameData_Item = (CItem = Singleton<DataHub>.Get().GetData<GameData_Item>(Data.ArrItems[0].cItemId));
			if (gameData_Item != null)
			{
				SetItemBase();
				SetItemIcon(uiSprite_Item, gameData_Item);
				SetRarity(gameData_Item.rare);
				SetAmount();
				SetDiscountInfo(Data.discount_info, Data.pay_value, Data.sale_value);
				SetFree(Data.pay_value);
				SetLimitBuy(boughtCount);
				SetSellOut();
				SetLimitTime();
				SetMask();
				SetRedPoint();
			}
		}
	}

	private void SetItemBase()
	{
		if (CItem != null)
		{
			GLMisc.SetText(uiLabel_ItemName, CItem.name);
		}
	}

	private void SetRarity(int rarity)
	{
		GLMisc.SetUI2DSprite(uiSprite_RarityBG, MonoSingleton<UIAtlasMgr>.Get().Shop.GetSprite("Shop_Gift_Bg" + rarity));
	}

	private void SetAmount()
	{
		int itemNum = Data.ArrItems[0].itemNum;
		if (itemNum >= 1000)
		{
			sprite_CountBg.width = 59 + 14 * (itemNum.ToString().Length - 3);
			uiLabel_ItemNum.pivot = UIWidget.Pivot.Right;
			uiLabel_ItemNum.transform.localPosition = new Vector3(127f, -55f, 0f);
		}
		else
		{
			sprite_CountBg.width = 59;
			uiLabel_ItemNum.pivot = UIWidget.Pivot.Center;
			uiLabel_ItemNum.transform.localPosition = new Vector3(104f, -55f, 0f);
		}
		uiLabel_ItemNum.text = itemNum.ToString();
	}

	private void SetDiscountInfo(string discountInfo, int normalPrice, int discountPrice)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(Data.pay_item_id);
		if (data != null)
		{
			SetPriceIcon(uiSprite_priceIcon, data);
			SetPriceIcon(uiSprite_priceIconDiscount, data);
		}
		if (Data.sale_end_at != 0L)
		{
			GLMisc.SetActive(trans_priceDiscount, in_enable: true);
			GLMisc.SetActive(trans_discount, in_enable: true);
			GLMisc.SetActive(trans_price, in_enable: false);
			long timestamp = Misc.GetTimestamp();
			long num = Data.sale_end_at / 1000;
			if (timestamp >= num)
			{
				Data.discount_info = (discountInfo = "100%");
				Data.sale_value = Data.pay_value;
			}
			GLMisc.SetText(uiLabel_priceNow, GLMisc.DealItemNum(discountPrice));
			GLMisc.SetText(uiLabel_priceBefore, "[s]" + GLMisc.DealItemNum(normalPrice) + "[/s]");
		}
		if (discountPrice == 0 || !DataMisc.CheckShopItemBeingDiscount(Data))
		{
			GLMisc.SetActive(trans_discount, in_enable: false);
			GLMisc.SetActive(trans_priceDiscount, in_enable: false);
			GLMisc.SetActive(trans_price, in_enable: true);
			GLMisc.SetText(uiLabel_price, GLMisc.DealItemNum(normalPrice));
		}
	}

	private void SetFree(int normalPrice)
	{
		if (normalPrice == 0)
		{
			GLMisc.SetActive(trans_free, in_enable: true);
			GLMisc.SetActive(trans_priceDiscount, in_enable: false);
			GLMisc.SetActive(trans_price, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_free, in_enable: false);
		}
	}

	private void SetLimitBuy(int boughtCount)
	{
		GLMisc.SetActive(uiObj_limitBuy, Data.terms_count != 0);
		string text = null;
		if (Data.terms_type == 1)
		{
			text = Localization.Get("UI_Shop_LimitTypeDay");
		}
		else if (Data.terms_type == 2)
		{
			text = Localization.Get("UI_Shop_LimitTypeWeek");
		}
		else if (Data.terms_type == 3)
		{
			text = Localization.Get("UI_Shop_LimitTypeMonth");
		}
		else if (Data.terms_type == 99)
		{
			text = Localization.Get("UI_Shop_LimitTypeForever");
		}
		uiLabel_limitBuy.text = text + ((Data.terms_count == 0) ? 999 : (Data.terms_count - boughtCount));
	}

	private void SetLimitTime()
	{
		if (Data.sell_end_at != 0L)
		{
			_endTimeStamp = Data.sell_end_at;
			SetBottomTip();
			uiObj_Price.transform.localPosition = new Vector3(-40f, -178f, 0f);
		}
		else
		{
			GLMisc.SetActive(uiObj_BottomTip, in_enable: false);
			uiObj_Price.transform.localPosition = new Vector3(-40f, -196f, 0f);
		}
	}

	private void SetBottomTip()
	{
		long timestamp = Misc.GetTimestamp();
		if (timestamp >= Data.sale_start_at / 1000 && timestamp <= Data.sale_end_at / 1000)
		{
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(Data.sale_end_at) - TimeSpan.FromSeconds(timestamp);
			int days = timeSpan.Days;
			int hours = timeSpan.Hours;
			int minutes = timeSpan.Minutes;
			int seconds = timeSpan.Seconds;
			if (days >= 1)
			{
				uiLabel_BottomTip.text = Localization.Get("CS_AutoExportText170") + days + Localization.Get("CS_AutoExportText142");
			}
			else
			{
				uiLabel_BottomTip.text = Localization.Get("CS_AutoExportText170") + $"{hours:D2}:{minutes:D2}:{seconds:D2}";
			}
		}
		else
		{
			TimeSpan timeSpan2 = TimeSpan.FromMilliseconds(_endTimeStamp) - TimeSpan.FromSeconds(timestamp);
			int days2 = timeSpan2.Days;
			int hours2 = timeSpan2.Hours;
			int minutes2 = timeSpan2.Minutes;
			int seconds2 = timeSpan2.Seconds;
			if (days2 >= 1)
			{
				uiLabel_BottomTip.text = Localization.Get("CS_AutoExportText173") + days2 + Localization.Get("CS_AutoExportText142");
			}
			else
			{
				uiLabel_BottomTip.text = Localization.Get("CS_AutoExportText173") + $"{hours2:D2}:{minutes2:D2}:{seconds2:D2}";
			}
		}
	}

	private void SetMask()
	{
		int limitInt = Data.limitInt;
		if (Singleton<PlayerManager>.Get().Master.Level < limitInt)
		{
			_isLock = true;
			GLMisc.SetActive(uiObj_mask, in_enable: true);
			GLMisc.SetActive(arrObj_maskHidden, in_enable: false);
			GLMisc.SetText(uiLabel_unlockLevel, string.Format(Localization.Get("CS_AutoExportText187"), limitInt));
		}
		else
		{
			_isLock = false;
			GLMisc.SetActive(uiObj_mask, in_enable: false);
		}
	}

	private void SetSellOut()
	{
		if (Data.terms_count != 0 && Data.terms_count <= _boughtCount)
		{
			_isSellOut = true;
			GLMisc.SetActive(trans_soldOut, in_enable: true);
			GLMisc.SetActive(arrObj_maskHidden, in_enable: false);
		}
		else
		{
			_isSellOut = false;
			GLMisc.SetActive(trans_soldOut, in_enable: false);
		}
	}

	private void BuyClick()
	{
		_ = _limit;
	}

	private void SetItemIcon(UI2DSprite sprite, GameData_Item itemData)
	{
		if (itemData.itemType == 103)
		{
			GLMisc.SetUI2DSprite(sprite, MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(itemData.icon));
		}
		else if (itemData.itemType == 102)
		{
			GLMisc.SetUI2DSprite(sprite, MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(itemData.icon));
		}
		else
		{
			GLMisc.SetUI2DSprite(sprite, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(itemData.icon));
		}
	}

	private void SetPriceIcon(UI2DSprite sprite, GameData_Item itemData)
	{
		GLMisc.SetUI2DSprite(sprite, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(itemData.icon));
	}

	private void SetRedPoint()
	{
		bool active = Singleton<RedManager>.Get().CheckShopFreeItemCanBuy(Data);
		GLMisc.SetRedPoint(trans_redPoint, active, 27, 27);
	}
}
