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

public class UIPop_BuyPropsGift : UIBase
{
	private int _MAX_BUY_COUNT = 10;

	[Header("道具详情")]
	public UILabel uiLabel_title;

	public UILabel uiLabel_Name;

	public UI2DSprite uiSprite_Icon;

	public UI2DSprite uiSprite_Rarity;

	[Header("库存数量")]
	public UILabel uiLabel_Remain;

	[Header("价格按钮")]
	public Transform trans_price;

	public UILabel uiLabel_Price;

	public UI2DSprite uiSprite_PayItemIcon;

	public Transform trans_priceDiscount;

	public UILabel uiLabel_Price2;

	public UILabel uiLabel_PriceDiscount;

	public UI2DSprite uiSprite_PayItemIcon2;

	public Transform trans_free;

	[Header("奖励展示")]
	public Transform trans_getNowList;

	public Transform trans_getItem;

	public UIGrid grid_getNow;

	public Transform trans_getDaily;

	public UILabel label_getDaily;

	public UIGrid grid_getDaily;

	public Transform trans_getDailyList;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__refreshBuyPop>(refreshData);
		_ctrlShop = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__refreshBuyPop>(refreshData);
	}

	private void Update()
	{
		if (_endTimeStamp != -1)
		{
			SetTimeCount();
		}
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
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(shopData.ArrItems[0].cItemId);
			if (data != null)
			{
				SetItemBase(data);
				SetPrice(shopData);
				SetBuyInfo(shopData, usedCount);
				SetLimitBuyCount(usedCount);
				SetGetItemList();
				SetTimeCount();
			}
		}
	}

	private void SetItemBase(GameData_Item item)
	{
		GLMisc.SetUI2DSprite(uiSprite_Icon, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(item.icon));
		int rarity = ((item.rare == 0) ? 1 : item.rare);
		uiSprite_Rarity.color = CommonColor.GetRarity(rarity);
		GLMisc.SetText(uiLabel_Name, item.name);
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
		GLMisc.SetText(uiLabel_Price, GLMisc.DealItemNum(_perPrice));
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(shopData.pay_item_id);
		if (data != null)
		{
			Sprite sprite = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
			GLMisc.SetUI2DSprite(uiSprite_PayItemIcon, sprite);
			GLMisc.SetUI2DSprite(uiSprite_PayItemIcon2, sprite);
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
			_MAX_BUY_COUNT = shopData.terms_count - usedCount;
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
			GLMisc.SetActive(uiLabel_Remain, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiLabel_Remain, in_enable: true);
		string text = (_data.terms_count - usedCount).ToString();
		GLMisc.SetText(_text: (_data.terms_type == 1) ? (Localization.Get("UI_Shop_LimitBuyDay") + text) : ((_data.terms_type == 2) ? (Localization.Get("UI_Shop_LimitBuyWeek") + text) : ((_data.terms_type != 3) ? (Localization.Get("UI_Shop_LimitBuyForever") + text) : (Localization.Get("UI_Shop_LimitBuyMonth") + text))), uiLabel: uiLabel_Remain);
	}

	private void SetGetItemList()
	{
		GLMisc.HideAllChild(trans_getNowList);
		List<VecInt2> giftList = GetGiftList();
		for (int i = 0; i < giftList.Count; i++)
		{
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(giftList.get_Item(i).x);
			Transform childWithClone = GLMisc.GetChildWithClone(trans_getNowList, i.ToString(), trans_getItem);
			if (!(childWithClone == null) && data != null)
			{
				GLMisc.SetUI2DSprite(childWithClone, "spriteIcon", MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon));
				_ = data.rare;
				GLMisc.SetText(childWithClone, "label_number", "x" + giftList.get_Item(i).y);
				GLMisc.SetText(childWithClone, "label_itemName", data.name);
			}
		}
		grid_getNow.Reposition();
		List<VecInt2> list = null;
		if (list != null)
		{
			GLMisc.SetActive(trans_getDaily, in_enable: true);
			Vector3 localPosition = trans_getDaily.localPosition;
			localPosition.y = -57 - giftList.Count * 91;
			GLMisc.HideAllChild(trans_getDailyList);
			for (int j = 0; j < list.Count; j++)
			{
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(list.get_Item(j).x);
				Transform childWithClone2 = GLMisc.GetChildWithClone(trans_getDailyList, j.ToString(), trans_getItem);
				if (!(childWithClone2 == null) && data2 != null)
				{
					GLMisc.SetUI2DSprite(childWithClone2, "spriteIcon", MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data2.icon));
					int rare = data2.rare;
					GLMisc.SetUI2DSprite(childWithClone2, "spriteRarity", MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite("RewardBg" + ((rare == 0) ? 1 : rare)));
					GLMisc.SetText(childWithClone2, "label_number", "x" + list.get_Item(j).y);
					GLMisc.SetText(childWithClone2, "label_itemName", data2.name);
				}
			}
			grid_getDaily.Reposition();
		}
		else
		{
			GLMisc.SetActive(trans_getDaily, in_enable: false);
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
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_BuyPropsGift });
	}

	private List<VecInt2> GetGiftList()
	{
		List<VecInt2> list = new List<VecInt2>();
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(_data.ArrItems[0].cItemId);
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
		return list;
	}
}
