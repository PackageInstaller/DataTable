using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_ShopItem : UIComponentBase
{
	private static readonly int CROSS_DAY_HOUR = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);

	[Header("物品背景品级")]
	public UI2DSprite uiSprite_rarity;

	public UI2DSprite uiSprite_Bg;

	[Header("物品图标")]
	public UI2DSprite uiSprite_Item;

	public UI2DSprite sprite_stampRank;

	public UI2DSprite sprite_stampTitle;

	public UI2DSprite uiSprite_core;

	public UILabel uiLabel_ItemName;

	[Header("限时消息")]
	public GameObject uiObj_BottomTip;

	public UILabel uiLabel_BottomTip;

	public UI2DSprite sprite_refresh;

	[Header("价格")]
	public UI2DSprite uiSprite_priceIcon;

	public UILabel uiLabel_price;

	public Transform trans_price;

	public Transform trans_free;

	public UILabel label_free;

	[Header("折扣")]
	public GameObject uiObj_discount;

	public UILabel uiLabel_discountTime;

	public UILabel uiLabel_discount;

	public UI2DSprite uiSprite_discountBg;

	[Header("刷新时间")]
	public GameObject uiObj_recover;

	public UILabel uiLabel_recover;

	[Header("数量")]
	public GameObject uiObj_count;

	public UILabel uiLabel_ItemNum;

	[Header("解锁")]
	public GameObject uiObj_lock;

	public UILabel uiLabel_unlockLevel;

	public Transform trans_soldOut;

	[Header("遮罩列表")]
	public GameObject[] arrObj_mask;

	[Header("限购数量")]
	public GameObject uiObj_limitBuy;

	public UILabel uiLabel_limitBuy;

	[Header("超值")]
	public GameObject uiObj_benefit;

	[Header("红点")]
	public Transform trans_redPoint;

	[Header("充值")]
	public Transform trans_recharge;

	public UI2DSprite sprite_rechargeBg;

	public GameObject uiObj_double;

	private bool _expire;

	private bool _isLock;

	private bool _isSellOut;

	private bool _isDiscount;

	private int _boughtCount;

	public GameData_Item CItem { get; private set; }

	public CSV_shop Data { get; private set; }

	public new void Update()
	{
		if (!_expire)
		{
			if (Data.sell_end_at == 0L)
			{
				SetTimeTip();
			}
			if (_isSellOut)
			{
				UpdateSoldOutTime();
			}
			SetDiscountTime();
		}
	}

	public override void Reset()
	{
		CItem = null;
		Data = null;
		_expire = false;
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
			string text = Localization.Get("UIComponent_ShopItem_SellOut");
			if (Data.terms_type == 2)
			{
				text = Localization.Get("CS_AutoExportText165");
			}
			else if (Data.terms_type == 3)
			{
				text = Localization.Get("CS_AutoExportText166");
			}
			else if (Data.terms_type == 1)
			{
				text = Localization.Get("CS_AutoExportText164");
			}
			else if (Data.terms_type == 99)
			{
				text = Localization.Get("UIComponent_ShopItem_SellOut");
			}
			CommonUI.ShowFloatText(text);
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
		GameData_Item gameData_Item = (CItem = Singleton<DataHub>.Get().GetData<GameData_Item>(Data.ArrItems[0].cItemId));
		if (gameData_Item != null)
		{
			SetItemBase();
			SetItemIcon(gameData_Item);
			SetRarity(gameData_Item.rare);
			SetAmount();
			SetDiscountInfo();
			SetDiscountTime();
			SetFree();
			SetLimitBuy();
			SetSoldOut();
			SetTimeTip();
			SetLock();
			SetRedPoint();
			SetBenefit();
			EnableMask();
			SetRecharge(isRecharge: false);
		}
	}

	private void SetItemBase()
	{
		if (CItem != null)
		{
			GLMisc.SetText(uiLabel_ItemName, CItem.name);
		}
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(Data.pay_item_id);
		if (data != null)
		{
			SetPriceIcon(uiSprite_priceIcon, data);
		}
	}

	private void SetRarity(int rarity)
	{
		uiSprite_rarity.color = CommonColor.GetRarity(rarity);
	}

	private void SetAmount()
	{
		GLMisc.SetActive(uiObj_count, in_enable: true);
		int itemNum = Data.ArrItems[0].itemNum;
		uiLabel_ItemNum.text = itemNum.ToString();
	}

	private void SetDiscountInfo()
	{
		if (Data.sale_value == 0 || !DataMisc.CheckShopItemBeingDiscount(Data))
		{
			GLMisc.SetActive(uiObj_discount, in_enable: false);
			GLMisc.SetText(uiLabel_price, GLMisc.DealItemNum(Data.pay_value));
			return;
		}
		GLMisc.SetActive(uiObj_discount, in_enable: true);
		GLMisc.SetText(uiLabel_price, GLMisc.DealItemNum(Data.sale_value));
		uiLabel_discount.text = Data.discount_info;
		if ((Data.sale_start_at == 0L || Data.sale_start_at <= Data.sell_start_at) && (Data.sale_end_at == 0L || Data.sale_end_at >= Data.sell_end_at))
		{
			GLMisc.SetActive(uiLabel_discountTime.gameObject, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiLabel_discountTime.gameObject, in_enable: true);
		}
	}

	private void SetFree()
	{
		if (Data.pay_value == 0)
		{
			GLMisc.SetActive(trans_free, in_enable: true);
			GLMisc.SetActive(trans_price, in_enable: false);
			GLMisc.SetText(label_free, GLMisc.StringText("Prefab_AutoExportText64"));
		}
		else
		{
			GLMisc.SetActive(trans_free, in_enable: false);
			GLMisc.SetActive(trans_price, in_enable: true);
		}
	}

	private void SetLimitBuy()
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
		uiLabel_limitBuy.text = text + _boughtCount + "/" + Data.terms_count;
	}

	private void SetTimeTip()
	{
		if (Data != null)
		{
			if (Data.terms_type == 1)
			{
				GLMisc.SetActive(uiObj_BottomTip, in_enable: true);
				GLMisc.SetText(uiLabel_BottomTip, GLMisc.ParseTimeStrDH(Misc.GetNextDayZero()));
				GLMisc.SetUI2DSprite(sprite_refresh, MonoSingleton<UIAtlasMgr>.Get().Shop.GetSprite("刷新标"));
				sprite_refresh.width = 26;
				sprite_refresh.height = 25;
				GLMisc.SetColor(sprite_refresh, "c1713e");
				GLMisc.SetColor(uiLabel_BottomTip, "c1713e");
			}
			else if (Data.terms_type == 2)
			{
				GLMisc.SetActive(uiObj_BottomTip, in_enable: true);
				GLMisc.SetText(uiLabel_BottomTip, GLMisc.ParseTimeStrDH(Misc.GetNextWeekZero()));
				GLMisc.SetUI2DSprite(sprite_refresh, MonoSingleton<UIAtlasMgr>.Get().Shop.GetSprite("刷新标"));
				sprite_refresh.width = 26;
				sprite_refresh.height = 25;
				GLMisc.SetColor(sprite_refresh, "c1713e");
				GLMisc.SetColor(uiLabel_BottomTip, "c1713e");
			}
			else if (Data.terms_type == 3)
			{
				GLMisc.SetActive(uiObj_BottomTip, in_enable: true);
				GLMisc.SetText(uiLabel_BottomTip, GLMisc.ParseTimeStrDH(Misc.GetNextMonthZero()));
				GLMisc.SetUI2DSprite(sprite_refresh, MonoSingleton<UIAtlasMgr>.Get().Shop.GetSprite("刷新标"));
				sprite_refresh.width = 26;
				sprite_refresh.height = 25;
				GLMisc.SetColor(sprite_refresh, "c1713e");
				GLMisc.SetColor(uiLabel_BottomTip, "c1713e");
			}
			else if ((Data.terms_type == 99 || Data.terms_type == 0) && Data.sell_end_at > 0)
			{
				GLMisc.SetActive(uiObj_BottomTip, in_enable: true);
				long timestamp = Misc.GetTimestamp();
				TimeSpan timeSpan = TimeSpan.FromMilliseconds(Data.sell_end_at) - TimeSpan.FromSeconds(timestamp);
				GLMisc.SetText(uiLabel_BottomTip, GLMisc.ParseTimeStrDH(timeSpan));
				GLMisc.SetUI2DSprite(sprite_refresh, MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite("限时标识-白"));
				sprite_refresh.width = 22;
				sprite_refresh.height = 26;
				GLMisc.SetColor(sprite_refresh, "FF0000");
				GLMisc.SetColor(uiLabel_BottomTip, "FF0000");
			}
			else
			{
				GLMisc.SetActive(uiObj_BottomTip, in_enable: false);
			}
		}
	}

	private void SetDiscountTime()
	{
		bool flag = Data.sale_value > 0 && DataMisc.CheckShopItemBeingDiscount(Data);
		if (flag != _isDiscount)
		{
			SetDiscountInfo();
			_isDiscount = flag;
		}
		if (_isDiscount)
		{
			GLMisc.SetActive(uiObj_discount, in_enable: true);
			long serverTime_tsMs = Misc.GetServerTime_tsMs();
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(Data.sale_end_at) - TimeSpan.FromMilliseconds(serverTime_tsMs);
			if (timeSpan.Days >= 1)
			{
				timeSpan += TimeSpan.FromDays(1.0);
				uiLabel_discountTime.text = string.Format(Localization.Get("UI_Shop_DiscountTime"), timeSpan.ToString(Localization.Get("UI_Dispatch_TimeFormat4")));
			}
			else if (timeSpan.Hours >= 1)
			{
				timeSpan += TimeSpan.FromHours(1.0);
				uiLabel_discountTime.text = string.Format(Localization.Get("UI_Shop_DiscountTime"), timeSpan.ToString(Localization.Get("UI_Dispatch_TimeFormat5")));
			}
			else
			{
				timeSpan += TimeSpan.FromMinutes(1.0);
				uiLabel_discountTime.text = string.Format(Localization.Get("UI_Shop_DiscountTime"), timeSpan.ToString(Localization.Get("UI_Dispatch_TimeFormat2")));
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_discount, in_enable: false);
		}
	}

	private void SetLock()
	{
		int limitInt = Data.limitInt;
		if (Singleton<PlayerManager>.Get().Master.Level < limitInt)
		{
			_isLock = true;
			GLMisc.SetActive(uiObj_lock, in_enable: true);
			GLMisc.SetText(uiLabel_unlockLevel, string.Format(Localization.Get("CS_AutoExportText187"), limitInt));
		}
		else
		{
			_isLock = false;
			GLMisc.SetActive(uiObj_lock, in_enable: false);
		}
	}

	private void SetSoldOut()
	{
		_isSellOut = Data.terms_count != 0 && Data.terms_count <= _boughtCount;
		if (_isSellOut)
		{
			GLMisc.SetActive(trans_soldOut, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(trans_soldOut, in_enable: false);
		}
		GLMisc.SetActive(uiObj_recover, in_enable: false);
	}

	private void UpdateSoldOutTime()
	{
	}

	private void EnableMask()
	{
		bool flag = _isLock || _isSellOut;
		GLMisc.SetActive(arrObj_mask, flag);
		if (flag)
		{
			uiSprite_discountBg.color = GLMisc.Color(83, 102, 60);
			uiLabel_discountTime.effectColor = GLMisc.Color(83, 102, 60);
		}
		else
		{
			uiSprite_discountBg.color = CommonColor.C_D0FF95;
			uiLabel_discountTime.effectColor = CommonColor.C_D0FF95;
		}
	}

	private void BuyClick()
	{
		if (Data.shop_id == 999)
		{
			int cItemId = Data.ArrItems[0].cItemId;
			int itemNum = Data.ArrItems[0].itemNum;
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.Request_Package__add(cItemId, itemNum, 0, 0, 0, () =>
			{
				ProtoData_Item[] listProtoDataItems = new ProtoData_Item[1]
				{
					new ProtoData_Item(cItemId, itemNum)
				};
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(listProtoDataItems);
				Singleton<SignalManager>.Get().Find<Signal_Shop__RefreshInfoAfterBuy>()?.Invoke();
			});
		}
		else
		{
			CommonUI.OpenShopItemBuyProps(Data, null, Data.terms_count, _boughtCount);
		}
	}

	private void SetItemIcon(GameData_Item itemData)
	{
		if (itemData.itemType == 103)
		{
			GLMisc.SetUI2DSprite(uiSprite_Item, MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(itemData.icon));
			GLMisc.SetUI2DSprite(uiSprite_core, null);
			GLMisc.SetUI2DSprite(sprite_stampRank, null);
			GLMisc.SetUI2DSprite(sprite_stampTitle, null);
		}
		else if (itemData.itemType == 102)
		{
			GLMisc.SetUI2DSprite(uiSprite_Item, null);
			GLMisc.SetUI2DSprite(uiSprite_core, MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(itemData.icon));
			GLMisc.SetUI2DSprite(sprite_stampRank, null);
			GLMisc.SetUI2DSprite(sprite_stampTitle, null);
		}
		else if (itemData.itemType == 701)
		{
			GLMisc.SetUI2DSprite(uiSprite_Item, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(itemData.icon));
			GLMisc.SetUI2DSprite(uiSprite_core, null);
			GameData_AbyssStamp abyssStampByCItemId = DataMisc.GetAbyssStampByCItemId(itemData.ID);
			if (abyssStampByCItemId != null)
			{
				GLMisc.SetUI2DSprite(sprite_stampRank, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(abyssStampByCItemId.stage));
				GLMisc.SetUI2DSprite(sprite_stampTitle, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(abyssStampByCItemId.title));
			}
			else
			{
				GLMisc.SetUI2DSprite(sprite_stampRank, null);
				GLMisc.SetUI2DSprite(sprite_stampTitle, null);
			}
		}
		else
		{
			GLMisc.SetUI2DSprite(uiSprite_Item, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(itemData.icon));
			GLMisc.SetUI2DSprite(uiSprite_core, null);
			GLMisc.SetUI2DSprite(sprite_stampRank, null);
			GLMisc.SetUI2DSprite(sprite_stampTitle, null);
		}
	}

	private void SetPriceIcon(UI2DSprite sprite, GameData_Item itemData)
	{
		GLMisc.SetUI2DSprite(sprite, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(itemData.icon));
	}

	private void SetBenefit()
	{
		GLMisc.SetActive(uiObj_benefit, Data.benefit == 1);
	}

	private void SetRedPoint()
	{
		bool active = Singleton<RedManager>.Get().CheckShopFreeItemCanBuy(Data);
		GLMisc.SetRedPoint(trans_redPoint, active);
	}

	private void SetRecharge(bool isRecharge)
	{
		GLMisc.SetActive(trans_recharge, isRecharge);
		GLMisc.SetActive(uiSprite_rarity, !isRecharge);
		GLMisc.SetActive(uiSprite_Bg, !isRecharge);
	}

	private void SetRechargeDouble()
	{
		GLMisc.SetActive(uiObj_double, in_enable: false);
	}
}
