using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Shop;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageShopUI")]
public class PageShopUI : Page, ICheckable, ITopBarRefreshable
{
	private const string ON_SHOP_MODEL = "on_shop_model";

	private const string ON_SHOP_TABGROUP = "on_shop_tabgroup";

	private const string ON_SHOP_SUMTABGROUP = "on_shop_sumtabgroup";

	private const string ON_SHOP_SUMTABGROUP_POS = "on_shop_sumtabgroup_pos";

	private const string ON_SHOP_CONTENT_ROOT = "on_shop_content_root";

	private const string ON_SHOP_CONTENT_ROOT_POS = "on_shop_content_root_pos";

	private const string ON_SHOP_ANIM_TEST_PANEL = "on_shop_anim_test_panel";

	private const string ON_CLICK_TOUCH = "on_click_touch";

	private const string ACTIVE_SUM_TAB = "active_sumTab";

	private const string TRANS_SUM_TAB = "trans_sumTab";

	private const string MODULE_SHOP_DORM_ENTRY = "module_shop_dorm_entry";

	protected const string ACTIVE_ARROW = "active_arrow";

	protected const string ON_SCROLL_VALUE_CHANGE = "onScrollValueChange";

	protected const string ACTIVE_REDDOT = "active_reddot";

	protected const string RECT_TAB_VIEWPORT = "rect_tabViewport";

	protected const string RECT_TAB_CONTENT = "rect_tabContent";

	private LButtonBinderWrap<UnityAction> m_onClickTouch;

	private RectTransformBinderWrapVector3 m_activeSumTab;

	private UIBindingBinderWrap<ModuleShopDormEntry> m_moduleShopDormEntry;

	private ModuleShopModel m_shopModel;

	private ModuleShopAnimTestPanel m_animTestPanel;

	private ModuleShopTabGroup m_onShopTabgroup;

	private ModuleShopSumTabGroup m_onShopSumTabgroup;

	private RectTransformBinderWrapVector2 m_shopSumTabGroupPos;

	private ModuleShopContentRoot m_shopContentRoot;

	private RectTransformBinderWrapVector2 m_shopContentRootPos;

	protected GameObjectBinderWrapBool m_activeArrow;

	protected LScrollViewBinderWrap<UnityAction<Vector2>> m_onScrollValueChange;

	protected GameObjectBinderWrapBool m_activeReddot;

	protected RectTransform m_rectTabViewport;

	protected RectTransform m_rectTabContent;

	private const string REDDOT_NORMAL_APPLICATION = "reddotNormal_application";

	protected const string ARROW_ANIM = "arrow_anim";

	protected const string RECHARGE_ANIM = "recharge_anim";

	private RectTransform m_reddotNormalApplication;

	protected Animator m_arrowAnim;

	protected Animator m_rechargeAnim;

	protected RectTransform m_rectSumTab;

	private int m_sumTabResource;

	private Vector3 m_sumTabScale = new Vector3(1f, 1f, 1f);

	public float m_tab_arrowShow_max = 0.9f;

	private UIInputActionBinding m_inputActionBinding;

	private int m_targetSumTabIdOnOpen = -1;

	private int m_timerId = -1;

	private readonly int MIN_ARROW_NUM = 5;

	private readonly float ARROW_ANIM_TIME = 0.5f;

	private int m_mainTabNum;

	public GameObject PreviewSceneGo => m_shopModel?.PreviewSceneGo;

	private ShopStore mShopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickTouch = new LButtonBinderWrap<UnityAction>("on_click_touch", bind);
		m_activeSumTab = new RectTransformBinderWrapVector3("active_sumTab", bind);
		m_shopModel = AddModule<ModuleShopModel, GameObject>(this, bind.Get<UIBinding>("on_shop_model")?.gameObject);
		m_onShopTabgroup = AddModule<ModuleShopTabGroup, GameObject>(this, bind.Get<UIBinding>("on_shop_tabgroup")?.gameObject);
		m_onShopSumTabgroup = AddModule<ModuleShopSumTabGroup, GameObject>(this, bind.Get<UIBinding>("on_shop_sumtabgroup")?.gameObject);
		m_shopSumTabGroupPos = new RectTransformBinderWrapVector2("on_shop_sumtabgroup_pos", bind);
		m_shopContentRoot = AddModule<ModuleShopContentRoot, GameObject>(this, bind.Get<UIBinding>("on_shop_content_root")?.gameObject);
		m_shopContentRootPos = new RectTransformBinderWrapVector2("on_shop_content_root_pos", bind);
		m_animTestPanel = AddModule<ModuleShopAnimTestPanel, GameObject>(this, bind.Get<UIBinding>("on_shop_anim_test_panel")?.gameObject);
		m_animTestPanel?.SetShopModel(m_shopModel);
		m_reddotNormalApplication = bind.GetComponent<RectTransform>("reddotNormal_application");
		m_arrowAnim = bind.GetComponent<Animator>("arrow_anim");
		m_rechargeAnim = bind.GetComponent<Animator>("recharge_anim");
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
		m_onScrollValueChange = new LScrollViewBinderWrap<UnityAction<Vector2>>("onScrollValueChange", bind);
		m_moduleShopDormEntry = new UIBindingBinderWrap<ModuleShopDormEntry>("module_shop_dorm_entry", bind, this);
		m_rectSumTab = bind.GetComponent<RectTransform>("trans_sumTab");
		m_activeReddot = new GameObjectBinderWrapBool("active_reddot", bind);
		m_rectTabViewport = bind.GetComponent<RectTransform>("rect_tabViewport");
		m_rectTabContent = bind.GetComponent<RectTransform>("rect_tabContent");
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.RefreshMainTab, RefreshMainTab);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		RemoveModule<ModuleShopAnimTestPanel>();
		m_animTestPanel = null;
		RemoveModule<ModuleShopModel>();
		m_shopModel = null;
		RemoveModule<ModuleShopTabGroup>();
		m_onShopTabgroup = null;
		RemoveModule<ModuleShopSumTabGroup>();
		m_onShopSumTabgroup = null;
		RemoveModule<ModuleShopContentRoot>();
		m_shopContentRoot = null;
		m_moduleShopDormEntry.Dispose();
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.RefreshMainTab, RefreshMainTab);
	}

	public override void Created()
	{
		m_activeReddot.Value = false;
		m_onClickTouch.Add = OnTouch;
		mShopStore.m_enterMall = true;
		mShopStore.EnterMallStaticPoint();
		m_inputActionBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		ModuleShopSumTabGroup.OnSetDataComplete += ReinitAllAreaTabGroups;
		ShowOrHideShortcut(isShow: true);
		m_onScrollValueChange.Add = OnScrollValueChange;
		BindAllMainTabReddotForArrowReddot();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		mShopStore.RefreshMainTab();
		mShopStore.SetLatestNonMallRefreshAlarm();
		m_sumTabScale = m_rectSumTab.localScale;
		m_activeSumTab.Value = m_sumTabScale;
		UISceneManager.SetUISceneEntryType(EUISceneType.ShopUI);
		m_arrowAnim.SetLayerWeight(1, 1f);
		m_arrowAnim.Play("Arrow_loop", 0, 0f);
		AzurWorld.JumpMgr.LockJumpByCommon(name);
	}

	private void RefreshMainTab(EShopEvent id, VarList args)
	{
		InitTabData();
	}

	public void checkNeedsSumTab(int mainTabId)
	{
		TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(mainTabId);
		if (!(data == null))
		{
			m_activeSumTab.Value = (data.showSubTab ? m_sumTabScale : new Vector3(0f, 0f, 0f));
		}
	}

	private void UpdateResourceBar(int sumTabId)
	{
		List<int> list;
		if (mShopStore.IsShopMall(sumTabId))
		{
			TDMallShop data = TDBaseTable<TDMallShopTable, TDMallShop, int>.GetData(sumTabId, showErrorTips: false);
			list = ((data != null) ? data.resourceBar : null);
		}
		else
		{
			TDShop data2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(sumTabId, showErrorTips: false);
			list = ((data2.rowOffset != 0) ? data2.resourceBar : null);
		}
		if (list != null && list.Count > 0)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetResourceVisible(isShow: true);
			AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(list);
		}
		else
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetResourceVisible(isShow: false);
		}
		m_sumTabResource = sumTabId;
	}

	private void InitTabData()
	{
		int defaultSelectTabId = -1;
		int num = -1;
		if (options is ShopUIOptions shopUIOptions)
		{
			defaultSelectTabId = shopUIOptions.mainTabId;
			num = shopUIOptions.sumTabId;
		}
		m_targetSumTabIdOnOpen = num;
		List<int> list = FilterMainTabSpecialType(mShopStore.MainTabIds);
		m_tab_arrowShow_max = GetTabListLastArrowPercent();
		m_onShopTabgroup?.SetData(list, OnMainTabSelected, 0, defaultSelectTabId, num);
		m_activeArrow.Value = list.Count >= MIN_ARROW_NUM;
	}

	private List<int> FilterMainTabSpecialType(IReadOnlyList<int> mainTabIds)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < mainTabIds.Count; i++)
		{
			TDMallShopGroup data = TDBaseTable<TDMallShopGroupTable, TDMallShopGroup, int>.GetData(mainTabIds.get_Item(i), showErrorTips: false);
			if (data == null || data.shopType != 5)
			{
				list.Add(mainTabIds.get_Item(i));
			}
		}
		m_mainTabNum = list.Count;
		return list;
	}

	private void OnMainTabSelected(int shopGroupId, int sumTabId = -1)
	{
		if (!ShopStore.IsTabCanEnter(shopGroupId))
		{
			mShopStore.ShowTabCantEnterTip(shopGroupId);
			return;
		}
		if (sumTabId == -1)
		{
			int subTabIndex = mShopStore.GetSubTabIndex(shopGroupId);
			m_targetSumTabIdOnOpen = subTabIndex;
		}
		else
		{
			m_targetSumTabIdOnOpen = sumTabId;
		}
		SetSumTabDataForMainTab(shopGroupId, m_targetSumTabIdOnOpen);
		checkNeedsSumTab(shopGroupId);
	}

	private void SetSumTabDataForMainTab(int shopGroupId, int defaultSelectSumTabId = -1)
	{
		List<int> list = mShopStore.GetSubTabIds(shopGroupId);
		if (list != null && list.Count == 0)
		{
			list = null;
		}
		m_onShopSumTabgroup?.SetData(shopGroupId, list, OnSumTabSelected, 0, defaultSelectSumTabId);
		if (list == null || list.Count <= 0)
		{
			m_shopContentRoot?.SwitchToShopBySumTab(-1);
		}
		if (m_inputActionBinding != null && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState)
		{
			m_inputActionBinding.FindAreaByName(pageAreaState.areaName)?.ReInitLTabGroupChildren();
		}
	}

	private void OnSumTabSelected(int sumTabId)
	{
		m_shopContentRoot?.SwitchToShopBySumTab(sumTabId);
		UpdateResourceBar(sumTabId);
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (BattleManager.IsInBossBattle())
		{
			return false;
		}
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckIsDisableSystem(44))
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(44))
		{
			return false;
		}
		return true;
	}

	public override void OnShow()
	{
		base.OnShow();
		AzurWorld.HUDMgr?.SetAllVisible(visible: false, "pageShopUI");
		mShopStore.m_enterMall = true;
		CheckReddotStatus();
		UISceneManager.SetUISceneEntryType(EUISceneType.ShopUI);
	}

	public override void RefreshPagePanel()
	{
		if (options is ShopUIOptions { mainTabId: var mainTabId, sumTabId: var sumTabId })
		{
			mShopStore.JumpToOtherMainTab(mainTabId, sumTabId);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		LuaShitManager.L_HeroVoiceManager.DoAction("stopHeroVoice");
		mShopStore.m_enterMall = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		mShopStore.CancelGoodsAlarm();
		ShowOrHideShortcut(isShow: false);
		AzurWorld.JumpMgr.UnlockJumpByCommon(name);
	}

	public override void Destroy()
	{
		m_onScrollValueChange.Remove = OnScrollValueChange;
		StopCountdown();
		ModuleShopSumTabGroup.OnSetDataComplete -= ReinitAllAreaTabGroups;
		UnBindAllMainTabReddotForArrowReddot();
		base.Destroy();
	}

	private void EscHandle()
	{
		UIManager.Close(name);
	}

	public void OnTouch()
	{
		EventAdapter<EShopEvent>.instance.DispatchEvent(EShopEvent.TouchMove);
	}

	public static void OpenWithTarget(int mainTabId, int sumTabId = -1)
	{
		ShopUIOptions shopUIOptions = ClassManager.Get<ShopUIOptions>().Init(mainTabId, sumTabId);
		UIManager.Open("PageShopUI", shopUIOptions);
	}

	private void BindAllMainTabReddotForArrowReddot()
	{
		foreach (int mainTabId in mShopStore.MainTabIds)
		{
			string mainTabReddotKey = mShopStore.GetMainTabReddotKey(mainTabId);
			AzurWorld.RedDotMgr.BindRedDotAction(mainTabReddotKey, OnMainTabRedDotStatusChanged);
		}
	}

	private void UnBindAllMainTabReddotForArrowReddot()
	{
		foreach (int mainTabId in mShopStore.MainTabIds)
		{
			string mainTabReddotKey = mShopStore.GetMainTabReddotKey(mainTabId);
			AzurWorld.RedDotMgr.UnBindRedDotAction(mainTabReddotKey, OnMainTabRedDotStatusChanged);
		}
	}

	private void OnMainTabRedDotStatusChanged(bool state)
	{
		CheckReddotStatus();
	}

	protected virtual void CheckReddotStatus()
	{
		List<int> list = FilterMainTabSpecialType(mShopStore.MainTabIds);
		if (list.Count < MIN_ARROW_NUM)
		{
			m_activeReddot.Value = false;
			return;
		}
		for (int i = math.max(MIN_ARROW_NUM, GetLastVisibleTab()) - 1; i < list.Count; i++)
		{
			int mallGroupId = list.get_Item(i);
			string mainTabReddotKey = mShopStore.GetMainTabReddotKey(mallGroupId);
			if (AzurWorld.RedDotMgr.GetRedDotState(mainTabReddotKey))
			{
				m_activeReddot.Value = true;
				return;
			}
		}
		m_activeReddot.Value = false;
	}

	public int GetLastVisibleTab()
	{
		float num = 490f;
		if (AppConfigManager.IsMobilePlatform)
		{
			num = 385f;
		}
		float num2 = 0f;
		float num3 = 0f;
		int count = FilterMainTabSpecialType(mShopStore.MainTabIds).Count;
		if (m_rectTabContent == null || m_rectTabViewport == null || count <= 0)
		{
			return 0;
		}
		float num4 = num + num2;
		return Mathf.Clamp(Mathf.CeilToInt((math.abs(m_rectTabContent.anchoredPosition.x) + m_rectTabViewport.rect.width - num3 - 0.001f) / num4), 0, count);
	}

	public float GetTabListLastArrowPercent()
	{
		int count = FilterMainTabSpecialType(mShopStore.MainTabIds).Count;
		return (float)((double)count - 0.5) / (float)count;
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarCloseFunc(EscHandle);
		if (m_sumTabResource != 0)
		{
			UpdateResourceBar(m_sumTabResource);
		}
	}

	private void ShowOrHideShortcut(bool isShow)
	{
		ModuleShortcutGuidePcUiPanelEventArgs e = new ModuleShortcutGuidePcUiPanelEventArgs();
		e.m_shortcutGuidePcUiPanel = ShortcutGuidePcUIPanel.PageShopUI;
		if (isShow)
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcShowUiPanel, e);
		}
		else
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcHideUiPanel, e);
		}
	}

	public void OnScrollValueChange(Vector2 pos)
	{
		if (m_arrowAnim == null || m_mainTabNum < MIN_ARROW_NUM || Mathf.Approximately(pos.x, 1f))
		{
			return;
		}
		if (m_activeArrow.Value)
		{
			CheckReddotStatus();
		}
		if (pos.x > m_tab_arrowShow_max && m_activeArrow.Value && m_timerId < 0)
		{
			m_arrowAnim.SetLayerWeight(1, 0f);
			m_arrowAnim.Play("Arrow_out", 0, 0f);
			m_timerId = TimerMgr.instance.Once((float detalTime) =>
			{
				m_activeArrow.Value = false;
				m_activeReddot.Value = false;
				m_timerId = -1;
			}, ARROW_ANIM_TIME);
		}
		if (pos.x < m_tab_arrowShow_max && !m_activeArrow.Value)
		{
			m_activeArrow.Value = true;
			m_arrowAnim.SetLayerWeight(1, 1f);
			m_arrowAnim.Play("Arrow_loop", 0, 0f);
		}
	}

	private void StopCountdown()
	{
		if (m_timerId >= 0)
		{
			TimerMgr.instance.Stop(m_timerId);
			m_timerId = -1;
		}
	}

	private void ReinitAllAreaTabGroups()
	{
		if (m_inputActionBinding == null || !(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState))
		{
			return;
		}
		m_inputActionBinding.FindAreaByName(pageAreaState.areaName)?.ReInitLTabGroupChildren();
		foreach (UIInputActionBinding.BindAreaConfig inputActionModuleArea in pageAreaState.inputActionModuleAreas)
		{
			inputActionModuleArea.ReInitLTabGroupChildren();
		}
	}
}
