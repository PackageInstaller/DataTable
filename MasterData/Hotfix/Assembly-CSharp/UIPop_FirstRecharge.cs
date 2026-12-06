using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_FirstRecharge : UIBase
{
	public UILabel label_desc;

	public UIGrid grid_reward;

	public UILabel label_price;

	public GameObject uiObj_buyBtn;

	public DEffect_Toggle toggle_page;

	private Ctrl_Shop _ctrl_shop;

	private int _page;

	private int _payOrder;

	private List<UIComponent_recharge> _listRecharge = new List<UIComponent_recharge>();

	private List<UIComponent_rechargeGift> _listGift = new List<UIComponent_rechargeGift>();

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__RefreshInfoAfterBuy>(CallBack_AfterBuy);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_FirstRecharge_AfterGetReward>(CallBack_RefreshRewardState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_FirstRecharge_RefreshRewardState>(CallBack_RefreshRewardState);
		_ctrl_shop = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
		_page = 0;
		_payOrder = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SHOP_FIRST_RECHARGE_ID);
		RefreshUIPanel();
		RefreshItemData();
		RefreshItemState();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Shop__RefreshInfoAfterBuy>(CallBack_AfterBuy);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_FirstRecharge_AfterGetReward>(CallBack_RefreshRewardState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_FirstRecharge_RefreshRewardState>(CallBack_RefreshRewardState);
		GLMisc.ReleaseChildItems(grid_reward.transform);
		_listRecharge.Clear();
		_listGift.Clear();
	}

	public void CB_ClickBuy()
	{
		if (_payOrder > 0)
		{
			CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(_payOrder);
			if (cSV_shopPay != null)
			{
				Singleton<PayManager>.Get().CreatePayOrder(cSV_shopPay.id);
			}
		}
	}

	public void CB_ToggleFirstRecharge()
	{
		if (_page != 0)
		{
			toggle_page.SwitchTo(0, () =>
			{
				_page = 0;
				_payOrder = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SHOP_FIRST_RECHARGE_ID);
				RefreshUIPanel();
				RefreshItemData();
				RefreshItemState();
			});
		}
	}

	public void CB_ToggleLuxuryGift()
	{
		if (_page != 1)
		{
			toggle_page.SwitchTo(1, () =>
			{
				_page = 1;
				_payOrder = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_SHOP_LUXURY_GIFT_ID);
				RefreshUIPanel();
				RefreshItemData();
				RefreshItemState();
			});
		}
	}

	private void CallBack_AfterBuy()
	{
		CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(_payOrder);
		if (cSV_shop != null)
		{
			if (!_ctrl_shop.CheckShopItemIsBuy(cSV_shop))
			{
				GLMisc.SetActive(uiObj_buyBtn, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_buyBtn, in_enable: false);
			}
			if (_page == 0)
			{
				_ctrl_shop.Proto_RefreshFirstRechargeReward(_payOrder);
			}
			else
			{
				RefreshItemState();
			}
		}
	}

	private void CallBack_RefreshRewardState()
	{
		RefreshItemState();
	}

	private void RefreshUIPanel()
	{
		CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(_payOrder);
		if (cSV_shop != null)
		{
			CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByShopId(_payOrder);
			ProductModel productModel = Singleton<PayManager>.Get().GetProductModel(cSV_shopPay);
			if (productModel != null)
			{
				GLMisc.SetText(label_price, productModel.formatterPrice);
			}
			else if (cSV_shopPay != null)
			{
				GLMisc.SetText(label_price, PayManager.PAY_CURRENCY + " " + ((float)cSV_shopPay.amount_cny / 100f).ToString("F2"));
			}
			else
			{
				GLMisc.SetText(label_price, "");
			}
			if (!_ctrl_shop.CheckShopItemIsBuy(cSV_shop))
			{
				GLMisc.SetActive(uiObj_buyBtn, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_buyBtn, in_enable: false);
			}
			if (_page == 0)
			{
				label_desc.text = Localization.Get("UIPop_FirstRechargeText3");
			}
			else if (_page == 1)
			{
				label_desc.text = Localization.Get("UIPop_FirstRechargeText4");
			}
		}
	}

	private void RefreshItemData()
	{
		CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(_payOrder);
		if (cSV_shop == null)
		{
			return;
		}
		GLMisc.ReleaseChildItems(grid_reward.transform);
		_listRecharge.Clear();
		_listGift.Clear();
		if (_page == 0)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_Recharge> dataList);
			List<GameData_Recharge> list = new List<GameData_Recharge>();
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).shopId == _payOrder)
				{
					list.Add(dataList.get_Item(i));
				}
			}
			List<(GameData_Item, int)> list2 = new List<(GameData_Item, int)>();
			for (int j = 0; j < list.Count; j++)
			{
				list2.Clear();
				List<VecInt2> list3 = GLMisc.ParseMultiVec2FromStr_noCache(list.get_Item(j).items);
				for (int k = 0; k < list3.Count; k++)
				{
					int x = list3.get_Item(k).x;
					int y = list3.get_Item(k).y;
					GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
					if (data != null)
					{
						list2.Add((data, y));
					}
				}
				UIComponent_recharge uIComponent = GLMisc.GetUIComponent<UIComponent_recharge>(Name_UIComponent.UIComponent_recharge, grid_reward.transform);
				_listRecharge.Add(uIComponent);
				uIComponent.Hide();
				uIComponent.RefreshData(list2, list.get_Item(j).day, (int day) =>
				{
					_ctrl_shop.Proto_GetFirstRechargeReward(_payOrder, day);
				});
				uIComponent.Play(0.12f);
			}
			grid_reward.cellWidth = 340f;
			grid_reward.Reposition();
		}
		else
		{
			if (_page != 1 || cSV_shop.ArrItems == null || cSV_shop.ArrItems.Length == 0)
			{
				return;
			}
			for (int num = 0; num < cSV_shop.ArrItems.Length; num++)
			{
				int cItemId = cSV_shop.ArrItems[num].cItemId;
				int itemNum = cSV_shop.ArrItems[num].itemNum;
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
				if (data2 == null)
				{
					return;
				}
				UIComponent_rechargeGift uIComponent2 = GLMisc.GetUIComponent<UIComponent_rechargeGift>(Name_UIComponent.UIComponent_rechargeGift, grid_reward.transform);
				_listGift.Add(uIComponent2);
				uIComponent2.Hide();
				uIComponent2.RefreshData(new List<(GameData_Item, int)> { (data2, itemNum) }, 0, null);
				uIComponent2.Play(0.12f);
			}
			grid_reward.cellWidth = 266f;
			grid_reward.Reposition();
		}
	}

	private void RefreshItemState()
	{
		CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(_payOrder);
		if (cSV_shop == null)
		{
			return;
		}
		if (_page == 0)
		{
			if (_ctrl_shop.CheckShopItemIsBuy(cSV_shop))
			{
				List<int> firstRechargeRecord = _ctrl_shop.GetFirstRechargeRecord();
				int firstRechargeMaxDay = _ctrl_shop.GetFirstRechargeMaxDay();
				for (int i = 0; i < _listRecharge.Count; i++)
				{
					if (_listRecharge.get_Item(i).Day <= firstRechargeMaxDay)
					{
						if (firstRechargeRecord.Contains(_listRecharge.get_Item(i).Day))
						{
							_listRecharge.get_Item(i).RefreshState(RewardGet.Got);
						}
						else
						{
							_listRecharge.get_Item(i).RefreshState(RewardGet.CanGet);
						}
					}
					else
					{
						_listRecharge.get_Item(i).RefreshState(RewardGet.None);
					}
				}
			}
			else
			{
				for (int j = 0; j < _listRecharge.Count; j++)
				{
					_listRecharge.get_Item(j).RefreshState(RewardGet.None);
				}
			}
		}
		else
		{
			if (_page != 1)
			{
				return;
			}
			if (_ctrl_shop.CheckShopItemIsBuy(cSV_shop))
			{
				for (int k = 0; k < _listGift.Count; k++)
				{
					_listGift.get_Item(k).RefreshState(RewardGet.Got);
				}
			}
			else
			{
				for (int l = 0; l < _listGift.Count; l++)
				{
					_listGift.get_Item(l).RefreshState(RewardGet.None);
				}
			}
		}
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
