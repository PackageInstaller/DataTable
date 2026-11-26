using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeBuildingManager")]
public class PageHomeBuildingManager : Page, IModuleEventSystem<PageHomeBuildingManager.E_Event, int>, IUISystem
{
	public enum E_Event
	{
		PageToggle
	}

	public enum E_RewardTab
	{
		CAN_REWARD = 1,
		EMPTY,
		LOCK
	}

	protected const string TOGGLE_MODULE = "toggleModule";

	protected const string TOGGLE_MODULE_NAME = "toggleModuleName";

	protected const string LIST_TOGGLE = "list_toggle";

	protected const string ON_CLICK_BTN_RECEIVE_ALL = "onClick_btn_receiveAll";

	protected const string HOME_EXP_PREVIEW = "homeExpPreview";

	protected const string MODULE_REWARD_BOX = "moduleRewardBox";

	protected LDynamicModuleBinderWrap<string> m_toggleModuleName;

	protected LListBinderModuleWrap<CellPageHomeBuildingManageToggle> m_listToggle;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnReceiveAll;

	protected UIBindingBinderWrap<ModuleHomeExpLabel> m_homeExpPreview;

	protected UIBindingBinderWrap<ModuleRewardBox> m_moduleRewardBox;

	protected const string TOGGLE_MODULE_PART = "toggleModulePart";

	protected const string TOP_BAR_ROOT = "topBarRoot";

	protected LDynamicModule m_toggleModulePart;

	protected RectTransform m_topBarRoot;

	private List<PageHomeBuildingManageToggleConfig> m_Cfg = new List<PageHomeBuildingManageToggleConfig>
	{
		new PageHomeBuildingManageToggleConfig
		{
			AssetName = "ui/pages/home/homeCenter/moduleHomeCenterProduction/moduleHomeCenterProductionNew",
			ToggleName = TDWordsTable.GetValue("notice_homeProduction_18"),
			ModuleName = "moduleHomeCenterProduction",
			SystemId = 166,
			Index = 0
		},
		new PageHomeBuildingManageToggleConfig
		{
			AssetName = "ui/pages/home/homeCenter/moduleHomeCenterCrop/moduleHomeCenterCrop",
			ToggleName = TDWordsTable.GetValue("notice_homeProduction_20"),
			ModuleName = "moduleHomeCenterCrop",
			SystemId = 167,
			Index = 1
		}
	};

	private PageHomeBuildingManagerData m_UIData;

	private int m_CurToggleIndex = -1;

	public override Transform topBarRoot => m_topBarRoot;

	public override void BindComponent()
	{
		base.BindComponent();
		m_toggleModulePart = bind.GetComponent<LDynamicModule>("toggleModulePart");
		m_topBarRoot = bind.GetComponent<RectTransform>("topBarRoot");
		m_toggleModuleName = new LDynamicModuleBinderWrap<string>("toggleModuleName", bind);
		m_listToggle = new LListBinderModuleWrap<CellPageHomeBuildingManageToggle>("list_toggle", bind, this);
		m_onClickBtnReceiveAll = new LButtonBinderWrap<UnityAction>("onClick_btn_receiveAll", bind);
		m_homeExpPreview = new UIBindingBinderWrap<ModuleHomeExpLabel>("homeExpPreview", bind, this);
		m_moduleRewardBox = new UIBindingBinderWrap<ModuleRewardBox>("moduleRewardBox", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listToggle.Dispose();
		m_homeExpPreview.Dispose();
		m_moduleRewardBox.Dispose();
	}

	public override void Created()
	{
		m_onClickBtnReceiveAll.Add = OnClickBtnReceiveAll;
		m_listToggle.SetOnAddAction(OnListToggleItemAdded);
		foreach (PageHomeBuildingManageToggleConfig item in m_Cfg)
		{
			m_toggleModulePart.AddToggleModuleDef(item.ModuleName, item.AssetName);
		}
		LDynamicModule toggleModulePart = m_toggleModulePart;
		toggleModulePart.onActivateModule = (UnityAction<string>)Delegate.Combine(toggleModulePart.onActivateModule, new UnityAction<string>(OnActivateModule));
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeBuildSync, OnHomeStoreEventCallback);
		EventAdapter<EHomeStoreEvent>.instance.Listen(EHomeStoreEvent.HomeHomeCollectRefreshCollection, OnHomeStoreEventCallback);
	}

	private void OnHomeStoreEventCallback(EHomeStoreEvent id, VarList args)
	{
		RefreshCenReceive();
	}

	private void OnPlayerAttributesChanged(EPlayerEvent id, VarList args)
	{
		if (args == null || args.count <= 0)
		{
			return;
		}
		HomeStore store = StoreManager.GetStore<HomeStore>();
		for (int i = 0; i < args.count; i++)
		{
			if (store.ParticleStoreModule.IsElementCurrency(args.GetInt(i)))
			{
				RefreshCenReceive();
				break;
			}
		}
	}

	public override void OnPreOpen()
	{
		RefreshData();
		RefreshUI();
	}

	public override void OnOpen()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
	}

	public override void OnShow()
	{
		RefreshData();
		RefreshUI();
		InputManager.AddKeyListener(EInputKeyType.ECommonPrevTab, OnPrevTab);
		InputManager.AddKeyListener(EInputKeyType.ECommonNextTab, OnNextTab);
	}

	public override void OnClose()
	{
		AzurWorld.RedDotMgr.UnRegistRedDot("HomeCenter_BuildingManage_ReceiveAll");
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeStoreEventCallback);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeHomeCollectRefreshCollection, OnHomeStoreEventCallback);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerAttributeChangeEvent, OnPlayerAttributesChanged);
		InputManager.RemoveKeyListener(EInputKeyType.ECommonPrevTab, OnPrevTab);
		InputManager.RemoveKeyListener(EInputKeyType.ECommonNextTab, OnNextTab);
	}

	private void OnClickBtnReceiveAll()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		bool flag = store.QueryCanReceiveAnyRewardInHomeCenter();
		bool flag2 = m_moduleRewardBox.Value.IsState(typeof(HarvestBoxIdle)) || m_moduleRewardBox.Value.IsState(typeof(HarvestBoxShake));
		if (flag)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Box_Full_Click");
			store.ReqReceiveAllBuildingDataInHomeCenter(RefreshCenReceive);
		}
		else if (flag2)
		{
			m_moduleRewardBox.Value.Shake();
		}
	}

	private void OnActivateModule(string arg0)
	{
	}

	private void OnListToggleItemAdded(GameObject go, int idx, bool arg2, CellPageHomeBuildingManageToggle cell)
	{
		cell.RefreshView(m_Cfg.get_Item(idx), idx);
	}

	public void OnModuleEvent(UIEntity sender, E_Event eve, int index)
	{
		if (eve == E_Event.PageToggle)
		{
			ChangeToModule(index);
		}
	}

	private void ChangeToModule(int idx)
	{
		if (m_CurToggleIndex != idx)
		{
			CellPageHomeBuildingManageToggle cellPageHomeBuildingManageToggle = null;
			if (m_CurToggleIndex >= 0)
			{
				cellPageHomeBuildingManageToggle = m_listToggle.ModuleTable.GetCellByIndex(m_CurToggleIndex);
			}
			m_CurToggleIndex = idx;
			PageHomeBuildingManageToggleConfig pageHomeBuildingManageToggleConfig = m_Cfg.get_Item(idx);
			if (pageHomeBuildingManageToggleConfig.ModuleName == "moduleHomeCenterProduction")
			{
				m_toggleModulePart.SetCurrentModuleByKey<ModuleHomeBuildingProduction>(this, "moduleHomeCenterProduction");
			}
			else if (pageHomeBuildingManageToggleConfig.ModuleName == "moduleHomeCenterCrop")
			{
				m_toggleModulePart.SetCurrentModuleByKey<ModuleHomeCenterCrop>(this, "moduleHomeCenterCrop");
			}
			else if (pageHomeBuildingManageToggleConfig.ModuleName == "moduleHomeCenterCollection")
			{
				m_toggleModulePart.SetCurrentModuleByKey<ModuleHomeCenterCollection>(this, "moduleHomeCenterCollection");
			}
			m_listToggle.ModuleTable.GetCellByIndex(m_CurToggleIndex).PlayActove();
			cellPageHomeBuildingManageToggle?.PlayInactive();
			UINavigationBinding uINavigationBinding = m_toggleModulePart.GetCurrentModule().go?.GetComponent<UINavigationBinding>();
			if ((bool)uINavigationBinding)
			{
				uINavigationBinding.navigationEnabled = true;
			}
		}
	}

	private void RefreshUI()
	{
		m_listToggle.Count = m_Cfg.Count;
		if (m_CurToggleIndex < 0)
		{
			foreach (KeyValuePair<GameObject, CellPageHomeBuildingManageToggle> cell in m_listToggle.ModuleTable.GetCells())
			{
				if (cell.Value.SystemUnlocked())
				{
					ChangeToModule(cell.Value.m_Cfg.Index);
					break;
				}
			}
		}
		RefreshCenReceive();
	}

	private void RefreshCenReceive()
	{
		if (StoreManager.GetStore<HomeStore>().QueryCanReceiveAnyRewardInHomeCenter())
		{
			RefreshHomeExp();
			return;
		}
		m_moduleRewardBox.Value.SetReward(hasReward: false);
		m_homeExpPreview.Value.gameObject.SetActive(value: false);
	}

	private void RefreshHomeExp()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		List<CommonItem> list = AzurCollectionPool<List<CommonItem>, CommonItem>.Get();
		store.GetAllRewardInHomeCenter(list);
		long allExpHomeCenterReward = store.GetAllExpHomeCenterReward();
		m_homeExpPreview.Value.SetExp(allExpHomeCenterReward);
		m_homeExpPreview.Value.gameObject.SetActive(allExpHomeCenterReward != 0);
		m_moduleRewardBox.Value.SetReward(hasReward: true);
		AzurCollectionPool<List<CommonItem>, CommonItem>.Release(list);
	}

	private void RefreshData()
	{
	}

	private void OnPrevTab(bool bPress)
	{
		if (bPress && UIManager.GetTopPage(EUIGroup.Stack) == this)
		{
			int idx = (m_CurToggleIndex - 1 + m_listToggle.Count) % m_listToggle.Count;
			ChangeToModule(idx);
		}
	}

	private void OnNextTab(bool bPress)
	{
		if (bPress && UIManager.GetTopPage(EUIGroup.Stack) == this)
		{
			int idx = (m_CurToggleIndex + 1 + m_listToggle.Count) % m_listToggle.Count;
			ChangeToModule(idx);
		}
	}
}
