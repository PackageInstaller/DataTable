using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_DailyRecharge : UIBase
{
	private static readonly float _GRID_STEP_X = -420f;

	public UIGrid uiGrid;

	public UIComponent_dailyRecharge uiComp_basePrefab;

	public GameObject uiObj_effect;

	private List<UIComponent_dailyRecharge> _listComp = new List<UIComponent_dailyRecharge>();

	private Ctrl_Shop ctrl_Shop => MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();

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
		ctrl_Shop.RP_RequestShopData();
		refresh(in_clear: true);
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

	private void refresh(bool in_clear)
	{
		if (in_clear)
		{
			_listComp.Clear();
			Misc.ClearAllChildren(uiGrid.transform);
			List<CSV_shopType> shopTypeList = ctrl_Shop.GetShopTypeList(ShopType.DailyRecharge);
			if (shopTypeList.Count > 0 && shopTypeList.get_Item(0) != null)
			{
				int id = shopTypeList.get_Item(0).id;
				List<CSV_shop> shopData = ctrl_Shop.GetShopData(id, getAll: true);
				Dictionary<int, int> shopHistoryBought = ctrl_Shop.GetShopHistoryBought(id);
				for (int i = -1; i < shopData.Count; i++)
				{
					GameObject gameObject = Object.Instantiate(uiComp_basePrefab.gameObject, uiGrid.transform);
					if (!(gameObject != null))
					{
						continue;
					}
					UIComponent_dailyRecharge component = gameObject.GetComponent<UIComponent_dailyRecharge>();
					if (component != null)
					{
						if (i == -1)
						{
							component.RefreshData(null, shopHistoryBought, in_isPreBought: false);
						}
						else
						{
							component.RefreshData(shopData.get_Item(i), shopHistoryBought, _listComp.get_Item(i).IsBought());
						}
						_listComp.Add(component);
					}
				}
			}
			uiGrid.Reposition();
		}
		else
		{
			ctrl_Shop.RP_RequestShopData();
			List<CSV_shopType> shopTypeList2 = ctrl_Shop.GetShopTypeList(ShopType.DailyRecharge);
			if (shopTypeList2.Count > 0 && shopTypeList2.get_Item(0) != null)
			{
				int id2 = shopTypeList2.get_Item(0).id;
				List<CSV_shop> shopData2 = ctrl_Shop.GetShopData(id2, getAll: true);
				Dictionary<int, int> shopHistoryBought2 = ctrl_Shop.GetShopHistoryBought(id2);
				for (int j = 1; j < _listComp.Count; j++)
				{
					int num = j - 1;
					if (num < shopData2.Count)
					{
						_listComp.get_Item(j).RefreshData(shopData2.get_Item(num), shopHistoryBought2, _listComp.get_Item(j - 1).IsBought());
					}
				}
			}
		}
		refresh_bought();
	}

	private void refresh_bought()
	{
		int num = 0;
		for (int i = 1; i < _listComp.Count; i++)
		{
			if (_listComp.get_Item(i).IsBought() && i != _listComp.Count - 1)
			{
				num++;
			}
		}
		GLMisc.SetLocalX(uiGrid.transform, (float)num * _GRID_STEP_X);
		if (_listComp.Count > 0)
		{
			bool flag = !_listComp.get_Item(_listComp.Count - 1).IsBought();
			uiObj_effect.SetActive(flag);
			if (flag && num + 1 < _listComp.Count)
			{
				uiObj_effect.transform.parent = _listComp.get_Item(num + 1).transform;
				uiObj_effect.transform.localPosition = Vector3.zero;
			}
		}
	}

	private void sig_Shop__RefreshInfoAfterBuy()
	{
		refresh(in_clear: false);
	}
}
