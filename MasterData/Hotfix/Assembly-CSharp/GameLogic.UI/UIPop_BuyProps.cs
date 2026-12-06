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
using Unity.Mathematics;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_BuyProps : UIBase
{
	private int _MAX_BUY_COUNT = 10;

	[Header("道具详情")]
	public UILabel uiLabel_Name;

	public UI2DSprite uiSprite_Icon;

	public UI2DSprite sprite_stampRank;

	public UI2DSprite sprite_stampTitle;

	public UI2DSprite uiSprite_Core;

	public UI2DSprite uiSprite_point;

	public UI2DSprite uiSprite_board;

	public Transform[] trans_starList = new Transform[5];

	[Header("库存数量")]
	public Transform trans_Remain;

	public UILabel uiLabel_Remain;

	[Header("道具描述")]
	public UILabel uiLabel_Description;

	[Header("价格按钮")]
	public Transform trans_price;

	public UILabel uiLabel_Price;

	public UI2DSprite uiSprite_PayItemIcon;

	public Transform trans_priceDiscount;

	public UILabel uiLabel_Price2;

	public UILabel uiLabel_PriceDiscount;

	public UI2DSprite uiSprite_PayItemIcon2;

	public Transform trans_free;

	[Header("限时")]
	public GameObject TimeCountNode;

	public UILabel uiLabel_TimeCount;

	[Header("购买数量")]
	public UILabel uiLabel_buyNum;

	[Header("刷新")]
	public Transform trans_refresh;

	public UILabel label_refresh;

	public UI2DSprite sprite_refresh;

	private Ctrl_Shop _ctrlShop;

	private GameData_Item _itemData;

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
			RefreshBuyCount();
		}
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__refreshBuyPop>(refreshData);
		_ctrlShop = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__refreshBuyPop>(refreshData);
	}

	protected override void UIUpdate()
	{
		SetRefreshTime();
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

	public void refreshData(CSV_shop shopData, List<VecInt2> showItemList = null, int limit = -1, int usedCount = 0)
	{
		_data = shopData;
		if (shopData != null && shopData.ArrItems != null && shopData.ArrItems.Length != 0)
		{
			_itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(shopData.ArrItems[0].cItemId);
			if (_itemData != null)
			{
				SetItemBase(_itemData);
				SetPrice(shopData);
				SetBuyInfo(shopData, usedCount);
				SetLimitBuyCount(usedCount);
				SetRefreshTime();
				RefreshBuyCount();
			}
		}
	}

	private void SetItemBase(GameData_Item item)
	{
		SetItemIcon(item);
		GLMisc.SetText(uiLabel_Name, item.name);
		GLMisc.SetText(uiLabel_Description, item.intro);
		int num = ((item.rare == 0) ? 1 : item.rare);
		Color itemRarityColor = CommonColor.GetItemRarityColor(num);
		GLMisc.SetColor(uiSprite_board, itemRarityColor);
		GLMisc.SetColor(uiSprite_point, itemRarityColor, 128);
		for (int i = 0; i < trans_starList.Length; i++)
		{
			GLMisc.SetActive(trans_starList[i], i < num);
		}
	}

	private void SetPrice(CSV_shop shopData)
	{
		_perPrice = ((shopData.sale_value == 0 || !DataMisc.CheckShopItemBeingDiscount(shopData)) ? shopData.pay_value : shopData.sale_value);
		if (_perPrice == 0)
		{
			GLMisc.SetActive(trans_free, in_enable: true);
			GLMisc.SetActive(trans_price, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_free, in_enable: false);
			GLMisc.SetActive(trans_price, in_enable: true);
		}
		GLMisc.SetText(uiLabel_Price, GLMisc.DealItemNum(_perPrice * _buyCount));
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(shopData.pay_item_id);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(uiSprite_PayItemIcon, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(data.icon));
			GLMisc.SetUI2DSprite(uiSprite_PayItemIcon2, MonoSingleton<UIAtlasMgr>.Get().Coin.GetSprite(data.icon));
		}
	}

	private void SetItemIcon(GameData_Item itemData)
	{
		if (itemData.itemType == 103)
		{
			uiSprite_Icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(itemData.icon);
			uiSprite_Core.sprite2D = null;
			GLMisc.SetUI2DSprite(sprite_stampRank, null);
			GLMisc.SetUI2DSprite(sprite_stampTitle, null);
		}
		else if (itemData.itemType == 102)
		{
			uiSprite_Icon.sprite2D = null;
			uiSprite_Core.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(itemData.icon);
			GLMisc.SetUI2DSprite(sprite_stampRank, null);
			GLMisc.SetUI2DSprite(sprite_stampTitle, null);
		}
		else if (itemData.itemType == 701)
		{
			GLMisc.SetUI2DSprite(uiSprite_Icon, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(itemData.icon));
			uiSprite_Core.sprite2D = null;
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
			uiSprite_Icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(itemData.icon);
			uiSprite_Core.sprite2D = null;
			GLMisc.SetUI2DSprite(sprite_stampRank, null);
			GLMisc.SetUI2DSprite(sprite_stampTitle, null);
		}
	}

	private void SetBuyInfo(CSV_shop shopData, int usedCount)
	{
		int num = (_costOwnNum = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(shopData.pay_item_id));
		if (shopData.terms_count == 0)
		{
			_MAX_BUY_COUNT = num / _perPrice;
		}
		else
		{
			int val = num / _perPrice;
			_MAX_BUY_COUNT = Math.Min(shopData.terms_count - usedCount, val);
		}
		int num2 = CheckBuddyShardMaxBuyCount(_itemData.ID);
		if (num2 != -1)
		{
			_MAX_BUY_COUNT = Math.Min(_MAX_BUY_COUNT, num2);
		}
		int num3 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_MAX_VALUE);
		if (num3 > 0)
		{
			_MAX_BUY_COUNT = Math.Min(_MAX_BUY_COUNT, num3);
		}
		if (_MAX_BUY_COUNT == 1)
		{
			if (_costOwnNum < _perPrice)
			{
				uiLabel_Price.color = Color.red;
			}
		}
		else if (_MAX_BUY_COUNT <= 0)
		{
			uiLabel_Price.color = Color.red;
		}
	}

	public void SetLimitBuyCount(int usedCount)
	{
		if (_data.terms_count == 0)
		{
			GLMisc.SetActive(trans_Remain, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_Remain, in_enable: true);
		string text = GetLimitCount(usedCount).ToString();
		GLMisc.SetText(_text: (_data.terms_type == 1) ? (Localization.Get("UI_Shop_LimitBuyDay") + text) : ((_data.terms_type == 2) ? (Localization.Get("UI_Shop_LimitBuyWeek") + text) : ((_data.terms_type != 3) ? (Localization.Get("UI_Shop_LimitBuyForever") + text) : (Localization.Get("UI_Shop_LimitBuyMonth") + text))), uiLabel: uiLabel_Remain);
	}

	public void SetRefreshTime()
	{
		if (_data != null)
		{
			if (_data.terms_type == 1)
			{
				GLMisc.SetActive(trans_refresh, in_enable: true);
				GLMisc.SetText(label_refresh, GLMisc.StringText("UI_Shop_Refresh") + GLMisc.ParseTimeStrDH(Misc.GetNextDayZero()));
				GLMisc.SetUI2DSprite(sprite_refresh, MonoSingleton<UIAtlasMgr>.Get().Shop.GetSprite("刷新标"));
				sprite_refresh.MakePixelPerfect();
			}
			else if (_data.terms_type == 2)
			{
				GLMisc.SetActive(trans_refresh, in_enable: true);
				GLMisc.SetText(label_refresh, GLMisc.StringText("UI_Shop_Refresh") + GLMisc.ParseTimeStrDH(Misc.GetNextWeekZero()));
				GLMisc.SetUI2DSprite(sprite_refresh, MonoSingleton<UIAtlasMgr>.Get().Shop.GetSprite("刷新标"));
				sprite_refresh.MakePixelPerfect();
			}
			else if (_data.terms_type == 3)
			{
				GLMisc.SetActive(trans_refresh, in_enable: true);
				GLMisc.SetText(label_refresh, GLMisc.StringText("UI_Shop_Refresh") + GLMisc.ParseTimeStrDH(Misc.GetNextMonthZero()));
				GLMisc.SetUI2DSprite(sprite_refresh, MonoSingleton<UIAtlasMgr>.Get().Shop.GetSprite("刷新标"));
				sprite_refresh.MakePixelPerfect();
			}
			else if (_data.terms_type == 99 && _data.sell_end_at > 0)
			{
				GLMisc.SetActive(trans_refresh, in_enable: true);
				long timestamp = Misc.GetTimestamp();
				TimeSpan timeSpan = TimeSpan.FromMilliseconds(_data.sell_end_at) - TimeSpan.FromSeconds(timestamp);
				GLMisc.SetText(label_refresh, GLMisc.StringText("UI_Shop_Remove") + GLMisc.ParseTimeStrDH(timeSpan));
				GLMisc.SetUI2DSprite(sprite_refresh, MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite("限时标识-白"));
				sprite_refresh.MakePixelPerfect();
			}
			else
			{
				GLMisc.SetActive(trans_refresh, in_enable: false);
			}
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
				uiLabel_TimeCount.text = days + Localization.Get("CS_AutoExportText189");
				return;
			}
			uiLabel_TimeCount.text = string.Format("{0}{1}:{2}:{3}", GLMisc.StringText("UIPop_BuyGiftPack_LimitTime"), hours, minutes, seconds);
		}
		else
		{
			GLMisc.SetActive(TimeCountNode, in_enable: false);
		}
	}

	public void RefreshBuyCount()
	{
		GLMisc.SetText(uiLabel_buyNum, _buyCount.ToString());
		GLMisc.SetText(uiLabel_Price, GLMisc.DealItemNum(_perPrice * _buyCount));
	}

	public void CB_SweepDecrease()
	{
		if (((_MAX_BUY_COUNT != 0 && _MAX_BUY_COUNT != 1) || BuyCount != 1) && BuyCount != 1)
		{
			BuyCount--;
		}
	}

	public void CB_SweepIncrease()
	{
		if (((_MAX_BUY_COUNT != 0 && _MAX_BUY_COUNT != 1) || BuyCount < _MAX_BUY_COUNT) && BuyCount < _MAX_BUY_COUNT)
		{
			BuyCount++;
		}
	}

	public void CB_ClickMaxBtn()
	{
		if (((_MAX_BUY_COUNT != 0 && _MAX_BUY_COUNT != 1) || BuyCount < _MAX_BUY_COUNT) && BuyCount < _MAX_BUY_COUNT)
		{
			BuyCount = _MAX_BUY_COUNT;
		}
	}

	public void CB_ClickMinBtn()
	{
		if (((_MAX_BUY_COUNT != 0 && _MAX_BUY_COUNT != 1) || BuyCount != 1) && BuyCount != 1)
		{
			BuyCount = 1;
		}
	}

	public void CB_ClickTipsBtn()
	{
		if (_itemData != null)
		{
			CommonUI.ShowCommonItemTips(_itemData);
		}
	}

	public void btn_buy()
	{
		if (_data != null)
		{
			int num = _perPrice * BuyCount;
			int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(_data.pay_item_id);
			if (num > itemNumber)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_ShopText1"));
			}
			else
			{
				GLMisc.BuyItem(_data.id, BuyCount);
			}
		}
	}

	public void CloseNowUI()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_BuyProps });
	}

	private int CheckBuddyShardMaxBuyCount(int citemId)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(citemId);
		if (data == null || data.itemType != 33)
		{
			return -1;
		}
		int characterAwakenMaxNeedShard = DataMisc.GetCharacterAwakenMaxNeedShard(citemId);
		int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(citemId);
		if (characterAwakenMaxNeedShard > itemNumber)
		{
			return characterAwakenMaxNeedShard - itemNumber;
		}
		return -1;
	}

	private int GetLimitCount(int usedCount)
	{
		int num = CheckBuddyShardMaxBuyCount(_itemData.ID);
		if (num != -1)
		{
			return Math.Min(_data.terms_count - usedCount, num);
		}
		return math.max(_data.terms_count - usedCount, 0);
	}
}
