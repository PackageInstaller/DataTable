using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_RogueShop : UIBase
{
	[Header("商店列表")]
	public UIComponent_RogueShopItem[] shopItems = new UIComponent_RogueShopItem[6];

	public UIGrid grid_shopItem;

	[Header("货币")]
	public UILabel label_coinNum;

	[Header("刷新消耗")]
	public UILabel label_refreshCost;

	private Ctrl_Rogue _ctrl_rogue;

	private int _shopIndex = -1;

	private int _haveNum;

	private int _refreshCost;

	private float _discount = 1f;

	private UIComponent_RogueShopItem _currSelectItem;

	private int _itemCost;

	private ProtoData_Rogue_challengeStart__baseShop[] shopDatas;

	private ProtoData_Rogue_challengeStart__baseShop _currentShopData;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueShop_RefreshShopItem>(CallBack_RefreshShopItem);
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
		_refreshCost = GlobalConfig.Get("GLOBAL_CONFIG_ROGUE_SHOP_FRESH_COST");
		_discount = Singleton<RogueManager>.Get().GetRoguePriceDiscount();
		GLMisc.SetText(label_refreshCost, _refreshCost.ToString());
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueShop_RefreshShopItem>(CallBack_RefreshShopItem);
	}

	public void CallBack_RefreshShopItem(ProtoData_Rogue_challengeStart__base baseData)
	{
		if (baseData == null || baseData.shop == null)
		{
			return;
		}
		RefreshCoin(baseData.bag.money);
		_shopIndex = -1;
		shopDatas = baseData.shop;
		for (int i = 0; i < shopItems.Length; i++)
		{
			if (i < baseData.shop.Length)
			{
				ProtoData_Rogue_challengeStart__baseShop protoData_Rogue_challengeStart__baseShop = baseData.shop[i];
				int id = protoData_Rogue_challengeStart__baseShop.id;
				int index = i;
				if (protoData_Rogue_challengeStart__baseShop.type == 0)
				{
					GLMisc.SetActive(shopItems[i], in_enable: false);
					continue;
				}
				GLMisc.SetActive(shopItems[i], in_enable: true);
				if (protoData_Rogue_challengeStart__baseShop.type == 1)
				{
					GameData_RoguePlugin data = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(id);
					if (data != null)
					{
						float cost = (float)data.Cost * _discount;
						shopItems[i].RefreshShopData(data, () =>
						{
							SelectShopItem(shopItems[index]);
							_shopIndex = index;
							_itemCost = Convert.ToInt32(cost);
						});
						string cost2 = ((cost > (float)_haveNum) ? CommonColor.WRed(cost.ToString()) : cost.ToString());
						shopItems[i].RefreshCost(cost2);
					}
				}
				else
				{
					if (protoData_Rogue_challengeStart__baseShop.type != 2)
					{
						continue;
					}
					GameData_RogueSupply data2 = Singleton<DataHub>.Get().GetData<GameData_RogueSupply>(id);
					if (data2 != null)
					{
						float cost3 = (float)data2.Cost * _discount;
						shopItems[i].RefreshShopData(data2, () =>
						{
							SelectShopItem(shopItems[index]);
							_shopIndex = index;
							_itemCost = Convert.ToInt32(cost3);
						});
						string cost4 = ((cost3 > (float)_haveNum) ? CommonColor.WRed(cost3.ToString()) : cost3.ToString());
						shopItems[i].RefreshCost(cost4);
					}
				}
			}
			else
			{
				GLMisc.SetActive(shopItems[i], in_enable: false);
			}
		}
		grid_shopItem.Reposition();
	}

	private void SelectShopItem(UIComponent_RogueShopItem shopItem)
	{
		_currSelectItem?.RefreshSelect(isSelect: false);
		_currSelectItem = shopItem;
		_currSelectItem?.RefreshSelect(isSelect: true);
	}

	public void RefreshCoin(int coinNum)
	{
		_haveNum = coinNum;
		GLMisc.SetText(label_coinNum, coinNum.ToString());
	}

	public void CB_ClickRefreshBtn()
	{
		if (_haveNum < _refreshCost)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("CS_AutoExportText_1020"));
		}
		else
		{
			_ctrl_rogue.RP_ShopRefresh(null);
		}
	}

	public void CB_ClickViewBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueCollect });
	}

	public void CB_ClickSureBtn()
	{
		if (_shopIndex == -1)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("CS_AutoExportText_1021"));
		}
		else if (_shopIndex != -2)
		{
			if (_haveNum < _itemCost)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("CS_AutoExportText_1020"));
				return;
			}
			_currentShopData = shopDatas[_shopIndex];
			_ctrl_rogue.RP_ShopBuy(_shopIndex, ReportRogueSelectRogueBuff);
			_shopIndex = -2;
		}
	}

	private void ReportRogueSelectRogueBuff()
	{
		if (_currentShopData == null)
		{
			return;
		}
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		int id = _currentShopData.id;
		if (_currentShopData.type == 1)
		{
			GameData_RoguePlugin data = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(id);
			if (data != null)
			{
				SSReport.RogueSelectRogueBuff(challengeBase, data.ID, data.Name, data.Quality, "商店购买");
			}
		}
		else
		{
			GameData_RogueSupply data2 = Singleton<DataHub>.Get().GetData<GameData_RogueSupply>(id);
			if (data2 != null)
			{
				SSReport.RogueSelectRogueBuff(challengeBase, data2.ID, data2.Name, data2.Quality, "商店购买");
			}
		}
	}

	public override void CB_BottomBack()
	{
		base.CB_BottomBack();
		_ctrl_rogue.RP_ShopClose(null);
	}

	public void CB_ShowMenu()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Menu_CN });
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
