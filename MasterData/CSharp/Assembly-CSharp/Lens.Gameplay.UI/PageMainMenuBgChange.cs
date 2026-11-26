using System;
using Azur.Gameplay;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.MainCity;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageMainMenuBgChange")]
public class PageMainMenuBgChange : Page, ITopBarRefreshable, IEscSystem, IUISystem
{
	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string MODULE_BG_NAME = "moduleBgName";

	protected const string TAB_BG_GROUP_ID = "tabBgGroupId";

	protected const string TAB_BG_ON_SELECT = "tabBgOnSelect";

	protected const string ON_CLICK_DORMITORY = "onClick_dormitory";

	protected const string ON_CLICK_HIDE = "onClick_hide";

	protected const string ON_CLICK_SHOW = "onClick_show";

	protected const string ACTIVE_SHOW = "activeShow";

	protected const string ACTIVE_UI_ROOT = "activeUIRoot";

	protected const string ACTIVE_HIDE = "activeHide";

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LDynamicModuleBinderWrap<string> m_moduleBgName;

	protected LTabGroupBinderWrapInt m_tabBgGroupId;

	protected LTabGroupBinderWrap<UnityAction<int>> m_tabBgOnSelect;

	protected LButtonBinderWrap<UnityAction> m_onClickDormitory;

	protected LButtonBinderWrap<UnityAction> m_onClickHide;

	protected LButtonBinderWrap<UnityAction> m_onClickShow;

	protected GameObjectBinderWrapBool m_activeShow;

	protected GameObjectBinderWrapBool m_activeUIRoot;

	protected GameObjectBinderWrapBool m_activeHide;

	private const string ModuleKeyDefault = "moduleMenuBgChangeDefalt";

	private const string ModuleKeyHeroSoul = "moduleMenuBgChangeHeroSoul";

	private const string ModuleKeyStoryCg = "moduleMenuBgChangeStoryCg";

	private const string ModuleKeyDormitory = "moduleMenuBgChangeDormitory";

	private const string ModuleAssetDefault = "UI/Pages/Main/moduleMenuBgChangeDefalt";

	private const string ModuleAssetMenuBgChangeCommon = "UI/Pages/Main/moduleMenuBgChangeCommon";

	private const string ModuleAssetDormitory = "UI/Pages/Main/moduleMenuBgChangeDormitory";

	private LDynamicModule m_dynamicModule;

	private LuaUIOptions m_openLuaOptions;

	private EMainMenuBgTabType m_previewTab;

	private bool m_mainUiContentVisible = true;

	private static PageMainMenuBgChange s_pageSession;

	internal static EMainMenuBgTabType PendingMenuBgCommonTab { get; set; } = EMainMenuBgTabType.HeroSoul;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_moduleBgName = new LDynamicModuleBinderWrap<string>("moduleBgName", bind);
		m_tabBgGroupId = new LTabGroupBinderWrapInt("tabBgGroupId", bind);
		m_tabBgOnSelect = new LTabGroupBinderWrap<UnityAction<int>>("tabBgOnSelect", bind);
		m_onClickDormitory = new LButtonBinderWrap<UnityAction>("onClick_dormitory", bind);
		m_onClickHide = new LButtonBinderWrap<UnityAction>("onClick_hide", bind);
		m_onClickShow = new LButtonBinderWrap<UnityAction>("onClick_show", bind);
		m_activeShow = new GameObjectBinderWrapBool("activeShow", bind);
		m_activeUIRoot = new GameObjectBinderWrapBool("activeUIRoot", bind);
		m_activeHide = new GameObjectBinderWrapBool("activeHide", bind);
	}

	internal static void NotifyBackgroundSlotDraftChangedFromModule(bool hasAnyNonEmptySlot)
	{
		s_pageSession?.RefreshActiveHideVisible(hasAnyNonEmptySlot);
	}

	public override void Created()
	{
		m_dynamicModule = bind.Get<LDynamicModule>("moduleBgName");
		RegisterToggleModules();
		m_onClickClose.Add = OnClickClose;
		m_tabBgOnSelect.Add = OnSelectBackgroundTab;
		m_onClickDormitory.Add = OnClickDormitory;
		m_onClickHide.Add = OnClickHideMainUi;
		m_onClickShow.Add = OnClickShowMainUi;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		s_pageSession = this;
		MainMenuStore.BeginMainMenuBgChangePageSession();
		MainMenuBgPreviewAudio.OnBgChangePageOpened();
		ModuleMenuBgShow.NotifyBgChangePageOpened();
		m_openLuaOptions = options as LuaUIOptions;
		m_previewTab = MainMenuBgChangeState.CurrentTab;
		ApplyModuleForTab(m_previewTab);
		SyncBackgroundTabGroupSelection();
		ApplyMainUiContentVisible(mainVisible: true);
		MainMenuStore.EscBackgroundSyncedFromServer -= OnEscBackgroundSyncedFromServerForBgChangePage;
		MainMenuStore.EscBackgroundSyncedFromServer += OnEscBackgroundSyncedFromServerForBgChangePage;
	}

	public override void OnClose()
	{
		MainMenuStore.EndMainMenuBgChangePageSession();
		if (s_pageSession == this)
		{
			s_pageSession = null;
		}
		MainMenuStore.EscBackgroundSyncedFromServer -= OnEscBackgroundSyncedFromServerForBgChangePage;
		m_onClickClose.Remove = OnClickClose;
		m_tabBgOnSelect.Remove = OnSelectBackgroundTab;
		m_onClickDormitory.Remove = OnClickDormitory;
		m_onClickHide.Remove = OnClickHideMainUi;
		m_onClickShow.Remove = OnClickShowMainUi;
		TryInvokeLuaCloseCallback();
		base.OnClose();
		ModuleMenuBgShow.NotifyBgChangePageClosed();
	}

	private static void CloseBgChangePage()
	{
		if (MainMenuStore.IsMainMenuBgChangePageSessionActive)
		{
			MainMenuStore.EndMainMenuBgChangePageSession();
		}
		UIManager.Close("pageMainMenuBgChange");
	}

	private void TryInvokeLuaCloseCallback()
	{
		LuaUIOptions openLuaOptions = m_openLuaOptions;
		m_openLuaOptions = null;
		if (openLuaOptions == null || openLuaOptions.table == null || !openLuaOptions.table.ContainsKey("closeCallback"))
		{
			return;
		}
		try
		{
			openLuaOptions.table.Get<LuaFunction>("closeCallback").Action();
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString(), ELogModule.UIMgr);
		}
	}

	private void RegisterToggleModules()
	{
		if (!(m_dynamicModule == null))
		{
			m_dynamicModule.AddToggleModuleDef("moduleMenuBgChangeDefalt", "UI/Pages/Main/moduleMenuBgChangeDefalt");
			m_dynamicModule.AddToggleModuleDef("moduleMenuBgChangeHeroSoul", "UI/Pages/Main/moduleMenuBgChangeCommon");
			m_dynamicModule.AddToggleModuleDef("moduleMenuBgChangeStoryCg", "UI/Pages/Main/moduleMenuBgChangeCommon");
		}
	}

	private static string GetModuleKey(EMainMenuBgTabType tab)
	{
		return tab switch
		{
			EMainMenuBgTabType.Default => "moduleMenuBgChangeDefalt", 
			EMainMenuBgTabType.HeroSoul => "moduleMenuBgChangeHeroSoul", 
			EMainMenuBgTabType.StoryCg => "moduleMenuBgChangeStoryCg", 
			_ => "moduleMenuBgChangeDefalt", 
		};
	}

	private static bool ShouldEnableBlurBackground(EMainMenuBgTabType tab)
	{
		if (tab != EMainMenuBgTabType.HeroSoul)
		{
			return tab == EMainMenuBgTabType.StoryCg;
		}
		return true;
	}

	private void ApplyBlurBackgroundForTab(EMainMenuBgTabType tab)
	{
		if (!(blurBackground == null))
		{
			bool flag = (isBlurBackgroundEnabled = ShouldEnableBlurBackground(tab));
			if (blurBackground.enabled != flag)
			{
				blurBackground.enabled = flag;
			}
		}
	}

	private static bool HasAnyNonEmptyBackgroundSlot(EMainMenuBgTabType tab)
	{
		int[] modifiedBackgroundSlotTableIds = MainMenuStore.GetModifiedBackgroundSlotTableIds(tab);
		for (int i = 0; i < modifiedBackgroundSlotTableIds.Length; i++)
		{
			if (modifiedBackgroundSlotTableIds[i] > 0)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshActiveHideVisible(bool? hasAnyNonEmptySlotFromModule = null)
	{
		bool value;
		switch (m_previewTab)
		{
		case EMainMenuBgTabType.Default:
			value = true;
			break;
		case EMainMenuBgTabType.HeroSoul:
		case EMainMenuBgTabType.StoryCg:
			value = hasAnyNonEmptySlotFromModule ?? HasAnyNonEmptyBackgroundSlot(m_previewTab);
			break;
		default:
			value = false;
			break;
		}
		m_activeHide.Value = value;
	}

	private void ApplyModuleForTab(EMainMenuBgTabType tab)
	{
		ApplyBlurBackgroundForTab(tab);
		if (m_dynamicModule == null)
		{
			return;
		}
		string moduleKey = GetModuleKey(tab);
		bool syncUiRootVisible = m_mainUiContentVisible;
		EMainMenuBgTabType eMainMenuBgTabType = tab;
		if ((uint)(eMainMenuBgTabType - 1) <= 1u)
		{
			if (m_dynamicModule.GetCurrentModule().IsValid() && m_dynamicModule.GetCurrentUIModule() is ModuleMenuBgChangeCommon moduleMenuBgChangeCommon)
			{
				moduleMenuBgChangeCommon.StopPreviewAudioForTabSwitch();
			}
			PendingMenuBgCommonTab = tab;
			m_dynamicModule.SetCurrentModuleByKey(this, moduleKey, ELPrefabLoadType.ForceSync, (ModuleMenuBgChangeCommon m) =>
			{
				m?.SetBackgroundTab(tab);
				ApplyDynamicModuleActiveUIRootVisible(syncUiRootVisible);
				m?.RefreshActiveStateAfterPageOpen();
				RefreshActiveHideVisible();
			});
		}
		else
		{
			if (m_dynamicModule.GetCurrentModule().IsValid() && m_dynamicModule.GetCurrentUIModule() is ModuleMenuBgChangeCommon moduleMenuBgChangeCommon2)
			{
				moduleMenuBgChangeCommon2.ClearPrefabCgDisplay();
			}
			m_dynamicModule.SetCurrentModuleByKey(this, moduleKey, ELPrefabLoadType.ForceSync, (ModuleMenuBgChangeDefalt m) =>
			{
				ApplyDynamicModuleActiveUIRootVisible(syncUiRootVisible);
				m?.RefreshActiveStateAfterPageOpen();
				RefreshActiveHideVisible();
			});
		}
		RefreshActiveHideVisible();
	}

	private void OnClickHideMainUi()
	{
		ApplyMainUiContentVisible(mainVisible: false);
	}

	private void OnClickShowMainUi()
	{
		ApplyMainUiContentVisible(mainVisible: true);
	}

	private void ApplyMainUiContentVisible(bool mainVisible)
	{
		m_mainUiContentVisible = mainVisible;
		m_activeUIRoot.Value = mainVisible;
		m_activeShow.Value = !mainVisible;
		ApplyDynamicModuleActiveUIRootVisible(mainVisible);
	}

	private void ApplyDynamicModuleActiveUIRootVisible(bool visible)
	{
		if (!(m_dynamicModule == null) && m_dynamicModule.GetCurrentModule().IsValid() && m_dynamicModule.GetCurrentUIModule() is IModuleMenuBgChangeMainUiVisibility moduleMenuBgChangeMainUiVisibility)
		{
			moduleMenuBgChangeMainUiVisibility.SetMainUiContentVisible(visible);
		}
	}

	private void OnSelectBackgroundTab(int tabId)
	{
		if (Enum.IsDefined(typeof(EMainMenuBgTabType), tabId))
		{
			if (m_previewTab != (EMainMenuBgTabType)tabId)
			{
				SelectBackgroundTab((EMainMenuBgTabType)tabId, syncTabGroupVisual: false);
			}
		}
	}

	private void SelectBackgroundTab(EMainMenuBgTabType tab, bool syncTabGroupVisual = true)
	{
		m_previewTab = tab;
		ApplyModuleForTab(tab);
		if (syncTabGroupVisual)
		{
			SyncBackgroundTabGroupSelection();
		}
	}

	private void SyncBackgroundTabGroupSelection()
	{
		m_tabBgGroupId.Value = (int)m_previewTab;
	}

	private void OnEscBackgroundSyncedFromServerForBgChangePage(EMainMenuBgTabType tab)
	{
		if (m_previewTab != tab)
		{
			SelectBackgroundTab(tab);
		}
	}

	private void OnClickDormitory()
	{
		ShowComingSoonTip();
	}

	private static void ShowComingSoonTip()
	{
		WorldAdapter.ShowFlyMsg("multiteamhub_ui_lock_1", isWordsKey: true);
	}

	private void OnClickClose()
	{
		TryClosePageMainMenuBgChange();
	}

	public void OnEsc()
	{
		TryClosePageMainMenuBgChange();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarCloseFunc(TryClosePageMainMenuBgChange);
		AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarMainBtnFunc(TryClosePageMainMenuBgChange);
	}

	private void TryClosePageMainMenuBgChange()
	{
		if (!MainMenuStore.HasBackgroundSlotDraftDiffForTab(m_previewTab) && !MainMenuStore.HasBackgroundPlayModeDraftDiffForTab(m_previewTab))
		{
			CloseBgChangePage();
			return;
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_escbackground_3");
		pageCommonTipParams.confirmCallback = CloseBgChangePage;
		pageCommonTipParams.cancelCallback = () =>
		{
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}
}
