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

public class UI_WeeklyRecharge : UIBase
{
	private static readonly float _PANEL_START_Y = -176f;

	private static readonly float _PANEL_STEP_Y = 523f;

	public UIPanel uiPanel;

	public UILayoutTable uiLayout;

	public UIComponent_weeklyRecharge uiComp_basePrefab;

	private List<UIComponent_weeklyRecharge> _listComp = new List<UIComponent_weeklyRecharge>();

	private float _panel_offset_max_y;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Shop__RefreshInfoAfterBuy>(sig_Shop__RefreshInfoAfterBuy);
	}

	public override void RequestData()
	{
		base.RequestData();
		refresh();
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

	private void refresh()
	{
		_listComp.Clear();
		Misc.ClearAllChildren(uiLayout.transform);
		RefreshData();
		uiLayout.Reposition();
		refresh_bought();
	}

	private void RefreshData()
	{
		List<CSV_shopType> shopTypeList = ctrl_Shop.GetShopTypeList(ShopType.WeeklyRecharge);
		if (shopTypeList.Count <= 0 || shopTypeList.get_Item(0) == null)
		{
			return;
		}
		int id = shopTypeList.get_Item(0).id;
		List<CSV_shop> shopData = ctrl_Shop.GetShopData(id, getAll: true);
		Dictionary<int, int> shopHistoryBought = ctrl_Shop.GetShopHistoryBought(id);
		for (int i = 0; i < shopData.Count; i++)
		{
			GameObject gameObject = Object.Instantiate(uiComp_basePrefab.gameObject, uiLayout.transform);
			if (gameObject != null)
			{
				UIComponent_weeklyRecharge component = gameObject.GetComponent<UIComponent_weeklyRecharge>();
				if (component != null)
				{
					bool in_isPreBought = i == 0 || _listComp.get_Item(i - 1).IsBought();
					int id2 = shopData.get_Item(i).id;
					int boughtCount = (shopHistoryBought.ContainsKey(id2) ? shopHistoryBought.get_Item(id2) : 0);
					component.RefreshData(shopData.get_Item(i));
					component.RefreshState(boughtCount, in_isPreBought, i != shopData.Count - 1);
					GLMisc.SetActive(component, in_enable: true);
					_listComp.Add(component);
				}
			}
		}
		_panel_offset_max_y = (float)_listComp.Count * _PANEL_STEP_Y - uiPanel.height;
	}

	private void RefreshState()
	{
		ctrl_Shop.RP_RequestShopData();
		List<CSV_shopType> shopTypeList = ctrl_Shop.GetShopTypeList(ShopType.WeeklyRecharge);
		if (shopTypeList.Count > 0 && shopTypeList.get_Item(0) != null)
		{
			int id = shopTypeList.get_Item(0).id;
			Dictionary<int, int> shopHistoryBought = ctrl_Shop.GetShopHistoryBought(id);
			for (int i = 0; i < _listComp.Count; i++)
			{
				bool in_isPreBought = i == 0 || _listComp.get_Item(i - 1).IsBought();
				int id2 = _listComp.get_Item(i).Csv.id;
				int boughtCount = (shopHistoryBought.ContainsKey(id2) ? shopHistoryBought.get_Item(id2) : 0);
				_listComp.get_Item(i).RefreshState(boughtCount, in_isPreBought, i != _listComp.Count - 1);
			}
		}
	}

	private void refresh_bought()
	{
		int num = 0;
		for (int i = 0; i < _listComp.Count; i++)
		{
			if (_listComp.get_Item(i).IsBought() && i != _listComp.Count - 1)
			{
				num++;
			}
		}
		float num2 = Mathf.Min((float)Mathf.Clamp(num, 0, _listComp.Count - 1) * _PANEL_STEP_Y, _panel_offset_max_y);
		uiPanel.transform.localPosition = new Vector3(0f, num2 + _PANEL_START_Y, 0f);
		uiPanel.clipOffset = new Vector3(0f, 0f - num2, 0f);
	}

	private void sig_Shop__RefreshInfoAfterBuy()
	{
		RefreshState();
		refresh_bought();
	}
}
