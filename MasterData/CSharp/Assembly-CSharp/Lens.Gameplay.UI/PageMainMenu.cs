using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.MainCity;
using Lens.Gameplay.UI.Util;
using Lens.Gameplay.World;
using ProximaWebSocketSharp;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageMainMenu")]
public class PageMainMenu : Page, ICheckable, IEscSystem, IUISystem, ITopBarRefreshable
{
	public struct ButtonItem(int systemId, bool open, bool showButton, int order)
	{
		public readonly int m_systemId = systemId;

		public readonly bool m_open = open;

		public readonly bool m_showButton = showButton;

		public readonly int m_order = order;
	}

	private enum EMainMenuNavigationGroup
	{
		LeftTop,
		LeftMiddle,
		Bottom,
		RightMiddle,
		RightTop
	}

	private struct MainMenuNavigationEntry
	{
		public LSelectable selectable;

		public Vector2 position;

		public EMainMenuNavigationGroup group;
	}

	protected const string ACTIVE_NORMAL_ROOT = "active_normal_root";

	protected const string ACTIVE_FULL_OVERLAY_BTN = "active_full_overlay_btn";

	protected const string MODULE_NORMAL_GROUP_RIGHT_TOP = "module_normal_group_right_top";

	protected const string MODULE_NORMAL_BASE_INFO = "module_normal_base_info";

	protected const string MODULE_NORMAL_GROUP_LEFT_TOP = "module_normal_group_left_top";

	protected const string MODULE_NORMAL_GROUP_RIGHT = "module_normal_group_right";

	protected const string ONCLICK_NORMAL_CLOSE_BTN = "onclick_normal_close_btn";

	protected const string DY_MODULE_BG = "dyModule_bg";

	protected const string DY_MODULE_EXPEND = "dyModule_expend";

	protected const string ONCLICK_BG_CHANGE_BTN = "onclick_bgChange_btn";

	protected const string MODULE_NORMAL_GROUP_BOTTOM = "module_normal_group_bottom";

	protected const string ONCLICK_FULL_OVERLAY_BTN = "onclick_full_overlay_btn";

	protected const string ONCLICK_HIDE_UI_BTN = "onclick_hide_ui_btn";

	protected const string ACTIVE_BASE_INFO_MODULE = "active_base_info_module";

	protected const string ACTIVE_BG_CHANGE_BTN = "active_bg_change_btn";

	protected const string ACTIVE_BG = "active_bg";

	protected const string ACTIVE_TIME_DAY = "active_timeDay";

	protected const string ACTIVE_TIME_NIGHT = "active_timeNight";

	protected const string ONCLICK_TIME = "onclick_time";

	protected const string ACTIVE_TIME_ROOT = "active_timeRoot";

	protected const string ANCHOR_GAMEPAD_LEFT_TOP = "anchor_gamepad_leftTop";

	protected const string JOURNEY_ICON = "journeyIcon";

	protected const string ALPHA = "alpha";

	protected GameObjectBinderWrapBool m_activeNormalRoot;

	protected GameObjectBinderWrapBool m_activeFullOverlayBtn;

	protected UIBindingBinderWrap<ModuleMainMenuRightTopGroup> m_moduleNormalGroupRightTop;

	protected UIBindingBinderWrap<ModuleMainMenuBaseInfo> m_moduleNormalBaseInfo;

	protected UIBindingBinderWrap<ModuleMainMenuLeftTopGroup> m_moduleNormalGroupLeftTop;

	protected UIBindingBinderWrap<ModuleMainMenuRightGroup> m_moduleNormalGroupRight;

	protected LButtonBinderWrap<UnityAction> m_onclickNormalCloseBtn;

	protected LDynamicModuleBinderWrap<string> m_dyModuleBg;

	protected LButtonBinderWrap<UnityAction> m_onclickBgChangeBtn;

	protected UIBindingBinderWrap<ModuleMainMenuBottomGroup> m_moduleNormalGroupBottom;

	protected LButtonBinderWrap<UnityAction> m_onclickFullOverlayBtn;

	protected LButtonBinderWrap<UnityAction> m_onclickHideUiBtn;

	protected GameObjectBinderWrapBool m_activeBaseInfoModule;

	protected GameObjectBinderWrapBool m_activeBgChangeBtn;

	protected GameObjectBinderWrapBool m_activeBg;

	protected GameObjectBinderWrapBool m_activeTimeDay;

	protected GameObjectBinderWrapBool m_activeTimeNight;

	protected LButtonBinderWrap<UnityAction> m_onclickTime;

	protected GameObjectBinderWrapBool m_activeTimeRoot;

	protected RectTransformBinderWrapVector2 m_anchorGamepadLeftTop;

	protected LImageBinderWrap<string> m_journeyIcon;

	protected CanvasGroupBinderWrapFloat m_alpha;

	protected const string MORE_ANIMATION = "more_animation";

	protected const string EFFECT_ANIM = "effectAnim";

	protected const string BLUR_BACKGROUND = "blurBackground";

	protected const string RECT_TIME_ARROW = "rect_timeArrow";

	protected const string NAVIGATION_BINDING = "navigationBinding";

	protected const string TRANS_LOOK_AT_POINT = "trans_lookAtPoint";

	protected const string VIRTUAL_CAM_MENU_VIRTUAL_CAMERA = "virtualCam_menuVirtualCamera";

	protected Animation m_moreAnimation;

	protected LAnimationEffectShow m_effectAnim;

	protected LBlurBackground m_blurBackground;

	protected RectTransform m_rectTimeArrow;

	protected UINavigationBinding m_navigationBinding;

	protected Transform m_transLookAtPoint;

	protected CinemachineVirtualCamera m_virtualCamMenuVirtualCamera;

	public const string FullOverlayBtnReasonHideUI = "FullOverlayBtnReasonHideUI";

	public const string FullOverlayBtnReasonShowHelpContent = "FullOverlayBtnReasonShowHelpContent";

	private string m_showFullOverlayBtnReason = "";

	private const string ModuleKeyMenuBgShow = "moduleMenuBgShow";

	private const string ModuleAssetMenuBgShow = "UI/Pages/Main/moduleMenuBgShow";

	private const string ModuleKeyDormitoryBG = "ModuleKeyDormitoryBG";

	private const string ModuleAssetDormitoryBG = "UI/Pages/Main/moduleMainMenuDormitoryBG";

	private const string KeyModuleMainMenuExpend = "moduleMainMenuExpend";

	private const string AssetModuleMainMenuExpend = "UI/Pages/Main/moduleMainMenuExpend";

	private const string ExpandTopBarCloseBtnHideSource = "PageMainMenu.Expand";

	private LDynamicModule m_bgDynamicModule;

	private MenuCameraTacticsManager m_cameraTactics;

	private float m_deltaPosYBetweenEntityAndNode;

	private RedDotNode m_petCatalogRedDot;

	private float _halfDayHour1;

	private float _halfDayHour2;

	private bool _isNotNight;

	private bool _needsToPlayBottomButtonAnim;

	private bool m_appliedOpenStateInPreOpen;

	private const string NAV_AREA_EXPEND = "ExpendBtns";

	private const string NAV_AREA_BOTTOM = "BottomBtns";

	private bool m_isExpendOpen;

	private List<ButtonItem> m_extendItemList;

	private LDynamicModule m_expendDynamicModule;

	private const string GAMEPAD_CUTS_GROUP_MAIN = "Main";

	private static readonly Vector2 TIME_ROOT_NO_ACTIVE_GAMEPAD_ANCHOR = new Vector2(380f, -50f);

	private static readonly Vector2 TIME_ROOT_ACTIVE_GAMEPAD_ANCHOR = new Vector2(470f, 0f);

	private bool bCacheBattlePassIsShowing;

	private float _curTime;

	private readonly Transform[] m_horizontalNavigationRoots = new Transform[5];

	private readonly List<LSelectable> m_horizontalNavigationTargets = new List<LSelectable>(32);

	private readonly List<MainMenuNavigationEntry> m_horizontalCandidates = new List<MainMenuNavigationEntry>(32);

	private readonly List<MainMenuNavigationEntry> m_horizontalBottom = new List<MainMenuNavigationEntry>(12);

	private readonly List<MainMenuNavigationEntry> m_horizontalOrder = new List<MainMenuNavigationEntry>(32);

	private readonly List<CanvasGroup> m_horizontalCanvasGroups = new List<CanvasGroup>(8);

	private Transform m_horizontalNavigationRoot;

	private Transform m_horizontalLinkPowerRoot;

	private UINavigationBinding.NavigationArea m_horizontalNavigationArea;

	private LSelectable.HorizontalNavigationHandler m_horizontalNavigationHandler;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moreAnimation = bind.GetComponent<Animation>("more_animation");
		m_effectAnim = bind.GetComponent<LAnimationEffectShow>("effectAnim");
		m_blurBackground = bind.GetComponent<LBlurBackground>("blurBackground");
		m_rectTimeArrow = bind.GetComponent<RectTransform>("rect_timeArrow");
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("navigationBinding");
		m_transLookAtPoint = bind.GetComponent<Transform>("trans_lookAtPoint");
		m_virtualCamMenuVirtualCamera = bind.GetComponent<CinemachineVirtualCamera>("virtualCam_menuVirtualCamera");
		m_activeNormalRoot = new GameObjectBinderWrapBool("active_normal_root", bind);
		m_activeFullOverlayBtn = new GameObjectBinderWrapBool("active_full_overlay_btn", bind);
		m_moduleNormalGroupRightTop = new UIBindingBinderWrap<ModuleMainMenuRightTopGroup>("module_normal_group_right_top", bind, this);
		m_moduleNormalBaseInfo = new UIBindingBinderWrap<ModuleMainMenuBaseInfo>("module_normal_base_info", bind, this);
		m_moduleNormalGroupLeftTop = new UIBindingBinderWrap<ModuleMainMenuLeftTopGroup>("module_normal_group_left_top", bind, this);
		m_moduleNormalGroupRight = new UIBindingBinderWrap<ModuleMainMenuRightGroup>("module_normal_group_right", bind, this);
		m_onclickNormalCloseBtn = new LButtonBinderWrap<UnityAction>("onclick_normal_close_btn", bind);
		m_dyModuleBg = new LDynamicModuleBinderWrap<string>("dyModule_bg", bind);
		m_onclickBgChangeBtn = new LButtonBinderWrap<UnityAction>("onclick_bgChange_btn", bind);
		m_moduleNormalGroupBottom = new UIBindingBinderWrap<ModuleMainMenuBottomGroup>("module_normal_group_bottom", bind, this);
		m_onclickFullOverlayBtn = new LButtonBinderWrap<UnityAction>("onclick_full_overlay_btn", bind);
		m_onclickHideUiBtn = new LButtonBinderWrap<UnityAction>("onclick_hide_ui_btn", bind);
		m_activeBaseInfoModule = new GameObjectBinderWrapBool("active_base_info_module", bind);
		m_activeBgChangeBtn = new GameObjectBinderWrapBool("active_bg_change_btn", bind);
		m_activeBg = new GameObjectBinderWrapBool("active_bg", bind);
		m_activeTimeDay = new GameObjectBinderWrapBool("active_timeDay", bind);
		m_activeTimeNight = new GameObjectBinderWrapBool("active_timeNight", bind);
		m_onclickTime = new LButtonBinderWrap<UnityAction>("onclick_time", bind);
		m_activeTimeRoot = new GameObjectBinderWrapBool("active_timeRoot", bind);
		m_anchorGamepadLeftTop = new RectTransformBinderWrapVector2("anchor_gamepad_leftTop", bind);
		m_journeyIcon = new LImageBinderWrap<string>("journeyIcon", bind);
		m_alpha = new CanvasGroupBinderWrapFloat("alpha", bind);
	}

	public override void UnBindComponent()
	{
		UnregisterMainMenuHorizontalNavigation();
		m_onclickNormalCloseBtn.Remove = OnCloseBtnClick;
		m_onclickBgChangeBtn.Remove = OnClickChangeBg;
		m_onclickFullOverlayBtn.Remove = OnFullOverlayBtnClick;
		m_onclickHideUiBtn.Remove = OnHideUIBtnClick;
		m_onclickTime.Remove = OnTimeClick;
		base.UnBindComponent();
		m_moduleNormalGroupRightTop.Dispose();
		m_moduleNormalBaseInfo.Dispose();
		m_moduleNormalGroupLeftTop.Dispose();
		m_moduleNormalGroupRight.Dispose();
		m_moduleNormalGroupBottom.Dispose();
	}

	public override void Created()
	{
		m_onclickNormalCloseBtn.Add = OnCloseBtnClick;
		m_onclickBgChangeBtn.Add = OnClickChangeBg;
		m_onclickFullOverlayBtn.Add = OnFullOverlayBtnClick;
		m_onclickHideUiBtn.Add = OnHideUIBtnClick;
		m_onclickTime.Add = OnTimeClick;
		m_activeNormalRoot.Value = true;
		m_bgDynamicModule = bind.Get<LDynamicModule>("dyModule_bg");
		m_bgDynamicModule.AddToggleModuleDef("moduleMenuBgShow", "UI/Pages/Main/moduleMenuBgShow");
		m_bgDynamicModule.AddToggleModuleDef("ModuleKeyDormitoryBG", "UI/Pages/Main/moduleMainMenuDormitoryBG");
		m_expendDynamicModule = bind.Get<LDynamicModule>("dyModule_expend");
		m_expendDynamicModule.AddToggleModuleDef("moduleMainMenuExpend", "UI/Pages/Main/moduleMainMenuExpend");
		IReadOnlyList<float> readOnlyList = TDGameTable.GetData("TIME_LOOP_BREAKPOINT").floatListVal();
		_halfDayHour1 = readOnlyList.get_Item(0);
		_halfDayHour2 = readOnlyList.get_Item(1);
		_needsToPlayBottomButtonAnim = true;
	}

	private void OnTimeClick()
	{
		int num = 95;
		bool flag = LuaShitManager.SystemBreakManager.DoFunc<int, bool>("checkBanSystemAndTip", num);
		bool flag2 = AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(num);
		if (!flag & flag2)
		{
			Azur.Gameplay.UI.UIManager.Open("pageTimeLoop");
		}
	}

	private void CheckTimeChangeLock()
	{
		int systemId = 95;
		bool flag = AzurWorld.IntegrateMgr.SystemUnlockModule.Check(systemId) && !AzurWorld.HomeDormMgr.IsInDorm;
		m_activeTimeRoot.Value = flag;
		m_anchorGamepadLeftTop.Value = (flag ? TIME_ROOT_ACTIVE_GAMEPAD_ANCHOR : TIME_ROOT_NO_ACTIVE_GAMEPAD_ANCHOR);
	}

	public bool Check(UIOptions options)
	{
		bool flag = AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1);
		if (!flag)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_systemMessage_04"));
		}
		return flag;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		bCacheBattlePassIsShowing = BattlePassStore.CheckShowBattlePass();
		m_cameraTactics = CameraManager.CreateMenuTactics(m_virtualCamMenuVirtualCamera.gameObject);
		m_cameraTactics.SetEnabled(isEnable: true);
		m_deltaPosYBetweenEntityAndNode = m_cameraTactics.CameraSearchPos(m_transLookAtPoint, m_deltaPosYBetweenEntityAndNode);
		ShowOrHideShortcut(isShow: true);
		LuaShitManager.PhotoManager.DoMgrAddListenerFunc("pagePhotoOpen", OnPagePhotoOpen);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.FullInfoSync, OnBattlePassFullInfoSync);
		MainMenuStore.EscBackgroundSyncedFromServer -= OnEscBackgroundSyncedFromServerForMainMenuDisplay;
		MainMenuStore.EscBackgroundSyncedFromServer += OnEscBackgroundSyncedFromServerForMainMenuDisplay;
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnEventDayTimeRefreshWrap);
		AzurWorld.HUDMgr.SetAllVisible(visible: false, "esc");
		Lens.Gameplay.Modules.BigWorld.UI.UIManager.GMSetUIShowState(showState: false);
		if (m_petCatalogRedDot == null)
		{
			m_petCatalogRedDot = AzurWorld.RedDotMgr.RegistRedDot("1001", null, null, null, isRefresh: true);
		}
		ApplyMainMenuBackgroundModule();
		m_showFullOverlayBtnReason = string.Empty;
		m_isExpendOpen = false;
		m_activeFullOverlayBtn.Value = false;
		RefreshUnlockActive();
		RefreshSystemButtons();
		InitJourneyEntryIconBind();
		OnEventDayTimeRefresh();
		CheckTimeChangeLock();
		m_appliedOpenStateInPreOpen = true;
		if (_needsToPlayBottomButtonAnim)
		{
			m_effectAnim.Open();
			_needsToPlayBottomButtonAnim = false;
		}
	}

	private void OnEventDayTimeRefreshWrap(EWorldEvent id, VarList args)
	{
		OnEventDayTimeRefresh();
	}

	private void OnEventDayTimeRefresh()
	{
		float virMinute = GameTime.GetVirMinute();
		if (!(math.abs(_curTime - virMinute) < 1f))
		{
			_curTime = virMinute;
			float num = virMinute / 60f;
			float z = -90f - virMinute / 1440f * 2f * 360f;
			m_rectTimeArrow.localEulerAngles = new Vector3(0f, 0f, z);
			bool flag = num >= _halfDayHour1 && num <= _halfDayHour2;
			if (_isNotNight != flag)
			{
				_isNotNight = flag;
				m_activeTimeDay.Value = _isNotNight;
				m_activeTimeNight.Value = !_isNotNight;
			}
		}
	}

	private void OnPagePhotoOpen()
	{
		m_cameraTactics?.SetEnabled(isEnable: false);
	}

	public void SetAlpha(float alpha)
	{
		m_alpha.Value = alpha;
	}

	private void OnBattlePassFullInfoSync(EBattlePassStoreEvent id, VarList args)
	{
		bool flag = BattlePassStore.CheckShowBattlePass();
		if (bCacheBattlePassIsShowing != flag)
		{
			bCacheBattlePassIsShowing = flag;
			RefreshSystemButtons();
		}
	}

	private void OnEscBackgroundSyncedFromServerForMainMenuDisplay(EMainMenuBgTabType tab)
	{
		if (!MainMenuStore.IsMainMenuBgChangePageSessionActive)
		{
			RefreshBackgroundModuleFromCurrentPrefs();
		}
	}

	private void RefreshUnlockActive()
	{
		m_activeBgChangeBtn.Value = AzurWorld.IntegrateMgr.SystemUnlockModule.getOnlySystemUnlock(3006);
		m_activeBaseInfoModule.Value = true;
	}

	public override void OnShow()
	{
		base.OnShow();
		ScreenTouch.AddForbidTouchType(ScreenTouchType.Pinch);
		if (!m_appliedOpenStateInPreOpen)
		{
			ApplyMainMenuBackgroundModule();
		}
		RefreshUnlockActive();
		if (m_cameraTactics != null)
		{
			m_cameraTactics.RefreshLookAndFollow(m_transLookAtPoint);
			m_deltaPosYBetweenEntityAndNode = m_cameraTactics.CameraSearchPos(m_transLookAtPoint, m_deltaPosYBetweenEntityAndNode);
			m_cameraTactics.SetEnabled(isEnable: true);
		}
		if (!m_appliedOpenStateInPreOpen)
		{
			AzurWorld.HUDMgr.SetAllVisible(visible: false, "esc");
			Lens.Gameplay.Modules.BigWorld.UI.UIManager.GMSetUIShowState(showState: false);
		}
		AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: false, "pageMainMenu");
		if (!m_appliedOpenStateInPreOpen)
		{
			OnEventDayTimeRefresh();
			CheckTimeChangeLock();
		}
		m_appliedOpenStateInPreOpen = false;
		StopTimer("arrowTimer");
		NewOrResetTimer("arrowTimer", (float _) =>
		{
			OnEventDayTimeRefresh();
		}, 2f, -1);
		if (_needsToPlayBottomButtonAnim)
		{
			m_effectAnim.Open();
			_needsToPlayBottomButtonAnim = false;
		}
		InputManager.SetGamepadUIInputMap("pageMainMenu", isEnable: true);
		RegisterMainMenuHorizontalNavigation();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("PageMainMenu.Expand", m_isExpendOpen);
	}

	public override void OnHide()
	{
		UnregisterMainMenuHorizontalNavigation();
		base.OnHide();
		m_effectAnim.Close();
		_needsToPlayBottomButtonAnim = true;
		ScreenTouch.RemoveForbidTouchType(ScreenTouchType.Pinch);
		AzurWorld.HUDMgr.SetAllVisible(visible: true, "esc");
		AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible: true, "pageMainMenu");
		StopTimer("arrowTimer");
		InputManager.SetGamepadUIInputMap("pageMainMenu", isEnable: false);
	}

	public override void OnClose()
	{
		UnregisterMainMenuHorizontalNavigation();
		m_appliedOpenStateInPreOpen = false;
		StopTimer("arrowTimer");
		if (m_transLookAtPoint != null)
		{
			Object.Destroy(m_transLookAtPoint.gameObject);
		}
		CameraManager.DeactivateTactics(ECameraType.Menu);
		m_cameraTactics = null;
		m_petCatalogRedDot = null;
		AzurWorld.RedDotMgr.UnRegistRedDot("1001");
		LuaShitManager.PhotoManager.DoMgrRemoveListenerFunc("pagePhotoOpen", OnPagePhotoOpen);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.FullInfoSync, OnBattlePassFullInfoSync);
		MainMenuStore.EscBackgroundSyncedFromServer -= OnEscBackgroundSyncedFromServerForMainMenuDisplay;
		AzurWorld.HUDMgr.SetAllVisible(visible: true, "esc");
		Lens.Gameplay.Modules.BigWorld.UI.UIManager.GMSetUIShowState(showState: true);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnEventDayTimeRefreshWrap);
		ShowOrHideShortcut(isShow: false);
		MainEntryIconManager.UnbindOwner(this);
		base.OnClose();
	}

	private void ApplyMainMenuBackgroundModule()
	{
		if (!(m_bgDynamicModule == null))
		{
			if (MainMenuBgChangeState.CurrentTab == EMainMenuBgTabType.Default)
			{
				m_bgDynamicModule.SetCurrentModule(string.Empty);
			}
			else
			{
				m_bgDynamicModule.SetCurrentModuleByKey<ModuleMenuBgShow>(this, "moduleMenuBgShow");
			}
		}
	}

	public void RefreshBackgroundModuleFromCurrentPrefs()
	{
		ApplyMainMenuBackgroundModule();
		if (MainMenuBgChangeState.CurrentTab != EMainMenuBgTabType.Default)
		{
			ModuleMenuBgShow.ApplyShowTableIdsFromMainMenuStore();
		}
	}

	public static void TryRefreshBackgroundModuleFromCurrentPrefs()
	{
		(Azur.Gameplay.UI.UIManager.GetPage("pageMainMenu") as PageMainMenu)?.RefreshBackgroundModuleFromCurrentPrefs();
	}

	private void OnClickChangeBg()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.checkAndTip(3006))
		{
			Azur.Gameplay.UI.UIManager.Open("pageMainMenuBgChange");
			GameAudioManager.PlaySound("Play_SFX_System_UI_General_Icon_Dot_Filter_Click");
		}
	}

	private void OnCloseBtnClick()
	{
		m_effectAnim.Close();
		Azur.Gameplay.UI.UIManager.Close(name);
	}

	private void InitJourneyEntryIconBind()
	{
		MainEntryIconManager.BindEntry(this, 57, (string icon) =>
		{
			m_journeyIcon.Value = icon;
		});
	}

	private void RefreshSystemButtons()
	{
		bool systemIsOpen = AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(3005);
		List<ButtonItem> list = new List<ButtonItem>();
		List<ButtonItem> list2 = new List<ButtonItem>();
		foreach (KeyValuePair<int, TDMainBottomButtons> item in TDBaseTable<TDMainBottomButtonsTable, TDMainBottomButtons, int>.GetInstance())
		{
			int key = item.Key;
			bool flag = CheckButtonCanShow(key, out var buttonShow);
			if (!(flag | buttonShow))
			{
				continue;
			}
			TDMainBottomButtons value = item.Value;
			int bottomOrder = value.bottomOrder;
			if (bottomOrder > 0)
			{
				list.Add(new ButtonItem(key, flag, buttonShow, bottomOrder));
			}
			if (systemIsOpen)
			{
				int extendOrder = value.extendOrder;
				if (extendOrder > 0)
				{
					list2.Add(new ButtonItem(key, flag, buttonShow, extendOrder));
				}
			}
		}
		m_moduleNormalGroupBottom.Value.BuildButtons(list, systemIsOpen);
		m_extendItemList = (systemIsOpen ? list2 : null);
		if (systemIsOpen)
		{
			GetLoadedExpendModule()?.BuildButtons(list2);
		}
		RefreshLeftTopButtons();
	}

	private void RefreshLeftTopButtons()
	{
		List<ButtonItem> list = new List<ButtonItem>();
		foreach (KeyValuePair<int, TDEscLefttopButtons> item in TDBaseTable<TDEscLefttopButtonsTable, TDEscLefttopButtons, int>.GetInstance())
		{
			int key = item.Key;
			int bottomOrder = item.Value.bottomOrder;
			if (bottomOrder > 0)
			{
				list.Add(new ButtonItem(key, open: true, showButton: true, bottomOrder));
			}
		}
		m_moduleNormalGroupLeftTop.Value.BuildButtons(list);
	}

	public override GameObject FindTargetCellItem(int guideSerializeId, int guideParam)
	{
		if (guideSerializeId == 8)
		{
			GameObject btnGoById = m_moduleNormalGroupBottom.Value.GetBtnGoById(guideParam);
			if (btnGoById != null)
			{
				return btnGoById;
			}
			btnGoById = GetLoadedExpendModule()?.GetBtnGoById(guideParam);
			if (btnGoById != null)
			{
				return btnGoById;
			}
			btnGoById = m_moduleNormalGroupLeftTop.Value.GetBtnGoById(guideParam);
			if (btnGoById != null)
			{
				return btnGoById;
			}
		}
		return null;
	}

	private bool CheckButtonCanShow(int systemId, out bool buttonShow)
	{
		buttonShow = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId).buttonShow == 1;
		if (systemId == 2000)
		{
			buttonShow = GameUtil.CheckGameCondition("ESC_MULTITEAM_SHOWCONDITION");
		}
		SystemUnlockStore store = StoreManager.GetStore<SystemUnlockStore>();
		if (!store.GetSystemIsOpen(systemId) && !store.IsUnlockedButGmBanned(systemId))
		{
			return false;
		}
		if (systemId == 3008)
		{
			return !TDCloudgameChannelsDisabledTable.Match();
		}
		return true;
	}

	private ModuleMainMenuExpend GetLoadedExpendModule()
	{
		if (m_expendDynamicModule == null || !m_expendDynamicModule.IsModuleRegister("moduleMainMenuExpend"))
		{
			return null;
		}
		return m_expendDynamicModule.GetRegisteredModule<ModuleMainMenuExpend>("moduleMainMenuExpend");
	}

	public void ChangeExpandState(bool expand, bool navigationAreaChanged = true)
	{
		m_isExpendOpen = expand;
		m_activeNormalRoot.Value = !expand;
		m_blurBackground.enabled = expand;
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("PageMainMenu.Expand", expand);
		if (expand)
		{
			ModuleMainMenuExpend expendModule = null;
			m_expendDynamicModule.SetCurrentModuleByKey(this, "moduleMainMenuExpend", ELPrefabLoadType.ForceSync, (ModuleMainMenuExpend m) =>
			{
				expendModule = m;
			});
			if (expendModule == null)
			{
				m_isExpendOpen = false;
				m_activeNormalRoot.Value = true;
				m_blurBackground.enabled = false;
				AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("PageMainMenu.Expand", hidden: false);
				return;
			}
			if (m_extendItemList != null)
			{
				expendModule.BuildButtons(m_extendItemList, playAnim: true);
			}
		}
		if (!navigationAreaChanged)
		{
			if (!expand)
			{
				m_expendDynamicModule?.SetCurrentModule(null);
			}
		}
		else if (expand)
		{
			m_moreAnimation.Play("anim_mainmenu_more_open");
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "ExpendBtns", isReplace: true);
		}
		else
		{
			m_moreAnimation.Play("anim_mainmenu_more_close");
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "BottomBtns", isReplace: true);
			m_expendDynamicModule?.SetCurrentModule(null);
		}
	}

	public void ShowFullOverlayBtn(string reason)
	{
		m_activeFullOverlayBtn.Value = true;
		m_showFullOverlayBtnReason = reason;
	}

	private void OnFullOverlayBtnClick()
	{
		string showFullOverlayBtnReason = m_showFullOverlayBtnReason;
		if (!(showFullOverlayBtnReason == "FullOverlayBtnReasonHideUI"))
		{
			if (showFullOverlayBtnReason == "FullOverlayBtnReasonShowHelpContent")
			{
				m_moduleNormalBaseInfo.Value.HideHelpContent();
			}
		}
		else
		{
			m_activeBg.Value = true;
			ChangeExpandState(expand: false, navigationAreaChanged: false);
			EventAdapter<EMainMenuEvents>.instance.Dispatch(EMainMenuEvents.ShowAllUI);
			if ((bool)inputActionBinding)
			{
				inputActionBinding.SetBottomCutsGroupInitName("Main", "Default", bDispatchEvent: true);
			}
		}
		m_activeFullOverlayBtn.Value = false;
		m_showFullOverlayBtnReason = string.Empty;
	}

	private void OnHideUIBtnClick()
	{
		m_isExpendOpen = false;
		m_expendDynamicModule?.SetCurrentModule(null);
		m_activeNormalRoot.Value = false;
		m_activeBg.Value = false;
		ShowFullOverlayBtn("FullOverlayBtnReasonHideUI");
		GameAudioManager.PlaySound("Play_SFX_System_UI_General_Icon_Dot_Filter_Click");
		EventAdapter<EMainMenuEvents>.instance.Dispatch(EMainMenuEvents.HideAllUI);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnHidden("PageMainMenu.Expand", hidden: false);
		if ((bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName(null, "Default", bDispatchEvent: true);
		}
	}

	private void ShowOrHideShortcut(bool isShow)
	{
		ModuleShortcutGuidePcUiPanelEventArgs e = new ModuleShortcutGuidePcUiPanelEventArgs();
		e.m_shortcutGuidePcUiPanel = ShortcutGuidePcUIPanel.PageMainMenu;
		if (isShow)
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcShowUiPanel, e);
		}
		else
		{
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcHideUiPanel, e);
		}
	}

	public void OnEsc()
	{
		if (m_isExpendOpen)
		{
			ChangeExpandState(expand: false);
			GameAudioManager.PlaySound("Play_SFX_System_UI_MainMenu_Overflow_Close");
		}
		else if (InputManager.IsEnableGamePad && !m_showFullOverlayBtnReason.IsNullOrEmpty())
		{
			OnFullOverlayBtnClick();
		}
		else
		{
			Azur.Gameplay.UI.UIManager.Close(name);
		}
	}

	private void RegisterMainMenuHorizontalNavigation()
	{
		UnregisterMainMenuHorizontalNavigation();
		if (!m_navigationBinding)
		{
			return;
		}
		m_horizontalNavigationRoot = m_navigationBinding.transform.Find("board/normal_root");
		UINavigationBinding.NavigationArea navigationArea = m_navigationBinding.FindAreaByName("BottomBtns");
		if ((bool)m_horizontalNavigationRoot && navigationArea?.bindingConfigs != null)
		{
			m_horizontalNavigationRoots[0] = m_horizontalNavigationRoot.Find("TopLeftRoot");
			m_horizontalNavigationRoots[1] = m_horizontalNavigationRoot.Find("LeftRoot");
			m_horizontalNavigationRoots[2] = m_horizontalNavigationRoot.Find("group_botomBtn");
			m_horizontalNavigationRoots[3] = m_horizontalNavigationRoot.Find("group_rightBtn");
			m_horizontalNavigationRoots[4] = m_horizontalNavigationRoot.Find("TopRightBtnRoot");
			m_horizontalLinkPowerRoot = m_horizontalNavigationRoot.Find("TopLeftRoot/AnimRoot/module_base_info/linkPower");
			m_horizontalNavigationArea = navigationArea;
			if (m_horizontalNavigationHandler == null)
			{
				m_horizontalNavigationHandler = TryFindMainMenuHorizontalTarget;
			}
			UINavigationBinding.NavigationBindingConfig[] bindingConfigs = navigationArea.bindingConfigs;
			foreach (UINavigationBinding.NavigationBindingConfig obj in bindingConfigs)
			{
				obj.OnSelectableInited += RegisterMainMenuHorizontalTarget;
				obj.OnContainerReady += RegisterMainMenuHorizontalContainerTargets;
			}
			RegisterMainMenuHorizontalContainerTargets();
		}
	}

	private void RegisterMainMenuHorizontalContainerTargets()
	{
		if (m_horizontalNavigationArea == null)
		{
			return;
		}
		UINavigationBinding.NavigationBindingConfig[] bindingConfigs = m_horizontalNavigationArea.bindingConfigs;
		foreach (UINavigationBinding.NavigationBindingConfig navigationBindingConfig in bindingConfigs)
		{
			if (navigationBindingConfig.objectType == ENavigationObjectType.Selectable)
			{
				RegisterMainMenuHorizontalTarget(navigationBindingConfig.bindObject as Selectable);
				continue;
			}
			for (int j = 0; j < navigationBindingConfig.cachedSelectables.Count; j++)
			{
				RegisterMainMenuHorizontalTarget(navigationBindingConfig.cachedSelectables.get_Item(j));
			}
		}
	}

	private void RegisterMainMenuHorizontalTarget(Selectable selectable)
	{
		if (selectable is LSelectable lSelectable && (bool)lSelectable && TryGetMainMenuNavigationGroup(lSelectable.transform, out var _) && (lSelectable.horizontalNavigationOverride == null || !(lSelectable.horizontalNavigationOverride != m_horizontalNavigationHandler)))
		{
			lSelectable.horizontalNavigationOverride = m_horizontalNavigationHandler;
			if (!m_horizontalNavigationTargets.Contains(lSelectable))
			{
				m_horizontalNavigationTargets.Add(lSelectable);
			}
		}
	}

	private void UnregisterMainMenuHorizontalNavigation()
	{
		if (m_horizontalNavigationArea != null)
		{
			UINavigationBinding.NavigationBindingConfig[] bindingConfigs = m_horizontalNavigationArea.bindingConfigs;
			foreach (UINavigationBinding.NavigationBindingConfig obj in bindingConfigs)
			{
				obj.OnSelectableInited -= RegisterMainMenuHorizontalTarget;
				obj.OnContainerReady -= RegisterMainMenuHorizontalContainerTargets;
			}
			m_horizontalNavigationArea = null;
		}
		foreach (LSelectable horizontalNavigationTarget in m_horizontalNavigationTargets)
		{
			if ((bool)horizontalNavigationTarget && horizontalNavigationTarget.horizontalNavigationOverride == m_horizontalNavigationHandler)
			{
				horizontalNavigationTarget.horizontalNavigationOverride = null;
			}
		}
		m_horizontalNavigationTargets.Clear();
		m_horizontalCandidates.Clear();
		m_horizontalBottom.Clear();
		m_horizontalOrder.Clear();
		m_horizontalCanvasGroups.Clear();
		m_horizontalNavigationRoot = null;
		m_horizontalLinkPowerRoot = null;
		for (int j = 0; j < m_horizontalNavigationRoots.Length; j++)
		{
			m_horizontalNavigationRoots[j] = null;
		}
	}

	private bool TryFindMainMenuHorizontalTarget(LSelectable source, MoveDirection direction, out Selectable target)
	{
		target = null;
		if (!InputManager.IsEnableGamePad || !m_navigationBinding || !m_navigationBinding.navigationEnabled || m_navigationBinding.currentAreaName != "BottomBtns" || m_horizontalNavigationArea == null || !m_horizontalNavigationArea.navigationEnabled || !m_horizontalNavigationRoot || !m_horizontalNavigationRoot.gameObject.activeInHierarchy || source.navigation.mode == Navigation.Mode.None || !TryGetMainMenuNavigationGroup(source.transform, out var _) || !(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || pageAreaState.pageName != name || pageAreaState.areaName != "BottomBtns")
		{
			return false;
		}
		BuildMainMenuHorizontalOrder();
		target = source;
		for (int i = 0; i < m_horizontalOrder.Count; i++)
		{
			MainMenuNavigationEntry mainMenuNavigationEntry = m_horizontalOrder.get_Item(i);
			if (mainMenuNavigationEntry.selectable != source)
			{
				continue;
			}
			int num = ((direction == MoveDirection.Left) ? (i - 1) : (i + 1));
			if (direction == MoveDirection.Right && mainMenuNavigationEntry.group == EMainMenuNavigationGroup.LeftTop && (num >= m_horizontalOrder.Count || m_horizontalOrder.get_Item(num).group != mainMenuNavigationEntry.group))
			{
				num = m_horizontalOrder.FindIndex((MainMenuNavigationEntry entry) => entry.group == EMainMenuNavigationGroup.RightTop);
			}
			else if (direction == MoveDirection.Left && mainMenuNavigationEntry.group == EMainMenuNavigationGroup.RightTop && (num < 0 || m_horizontalOrder.get_Item(num).group != mainMenuNavigationEntry.group))
			{
				num = m_horizontalOrder.FindLastIndex((MainMenuNavigationEntry entry) => entry.group == EMainMenuNavigationGroup.LeftTop);
			}
			if (num >= 0 && num < m_horizontalOrder.Count)
			{
				target = m_horizontalOrder.get_Item(num).selectable;
			}
			break;
		}
		return true;
	}

	private void BuildMainMenuHorizontalOrder()
	{
		m_horizontalCandidates.Clear();
		m_horizontalBottom.Clear();
		m_horizontalOrder.Clear();
		foreach (LSelectable horizontalNavigationTarget in m_horizontalNavigationTargets)
		{
			if (!IsMainMenuNavigationTargetAvailable(horizontalNavigationTarget) || !TryGetMainMenuNavigationGroup(horizontalNavigationTarget.transform, out var group))
			{
				continue;
			}
			RectTransform rectTransform = horizontalNavigationTarget.transform as RectTransform;
			MainMenuNavigationEntry item = new MainMenuNavigationEntry
			{
				selectable = horizontalNavigationTarget,
				group = group,
				position = m_horizontalNavigationRoot.InverseTransformPoint(rectTransform.TransformPoint(rectTransform.rect.center))
			};
			if (group == EMainMenuNavigationGroup.Bottom)
			{
				int num = m_horizontalBottom.Count;
				while (num > 0 && m_horizontalBottom.get_Item(num - 1).position.x > item.position.x)
				{
					num--;
				}
				m_horizontalBottom.Insert(num, item);
			}
			else
			{
				m_horizontalCandidates.Add(item);
			}
		}
		Vector2 origin = ((m_horizontalBottom.Count > 0) ? m_horizontalBottom.get_Item(0).position : Vector2.zero);
		Vector2 origin2 = ((m_horizontalBottom.Count > 0) ? m_horizontalBottom.get_Item(m_horizontalBottom.Count - 1).position : Vector2.zero);
		AppendMainMenuNavigationGroup(EMainMenuNavigationGroup.LeftMiddle, ref origin);
		AppendMainMenuNavigationGroup(EMainMenuNavigationGroup.LeftTop, ref origin);
		m_horizontalOrder.Reverse();
		m_horizontalOrder.AddRange(m_horizontalBottom);
		AppendMainMenuNavigationGroup(EMainMenuNavigationGroup.RightMiddle, ref origin2);
		AppendMainMenuNavigationGroup(EMainMenuNavigationGroup.RightTop, ref origin2);
	}

	private void AppendMainMenuNavigationGroup(EMainMenuNavigationGroup group, ref Vector2 origin)
	{
		while (true)
		{
			int num = -1;
			float num2 = float.PositiveInfinity;
			for (int i = 0; i < m_horizontalCandidates.Count; i++)
			{
				MainMenuNavigationEntry mainMenuNavigationEntry = m_horizontalCandidates.get_Item(i);
				if (mainMenuNavigationEntry.group == group)
				{
					float num3;
					switch (group)
					{
					default:
						num3 = (mainMenuNavigationEntry.position - origin).sqrMagnitude;
						break;
					case EMainMenuNavigationGroup.LeftMiddle:
						num3 = mainMenuNavigationEntry.position.y;
						break;
					case EMainMenuNavigationGroup.RightMiddle:
					case EMainMenuNavigationGroup.RightTop:
						num3 = mainMenuNavigationEntry.position.x;
						break;
					case EMainMenuNavigationGroup.LeftTop:
						num3 = 0f - mainMenuNavigationEntry.position.x;
						break;
					}
					float num4 = num3;
					if (!(num4 >= num2))
					{
						num2 = num4;
						num = i;
					}
				}
			}
			if (num < 0)
			{
				break;
			}
			MainMenuNavigationEntry item = m_horizontalCandidates.get_Item(num);
			m_horizontalOrder.Add(item);
			origin = item.position;
			m_horizontalCandidates.RemoveAt(num);
		}
	}

	private bool TryGetMainMenuNavigationGroup(Transform target, out EMainMenuNavigationGroup group)
	{
		if ((bool)m_horizontalLinkPowerRoot && target.IsChildOf(m_horizontalLinkPowerRoot))
		{
			group = EMainMenuNavigationGroup.LeftMiddle;
			return true;
		}
		for (int i = 0; i < m_horizontalNavigationRoots.Length; i++)
		{
			if ((bool)m_horizontalNavigationRoots[i] && target.IsChildOf(m_horizontalNavigationRoots[i]))
			{
				group = (EMainMenuNavigationGroup)i;
				return true;
			}
		}
		group = EMainMenuNavigationGroup.LeftTop;
		return false;
	}

	private bool IsMainMenuNavigationTargetAvailable(LSelectable target)
	{
		if (!target || !target.isActiveAndEnabled || !target.IsInteractable() || !target.ShouldBeManaged() || target.navigation.mode == Navigation.Mode.None || !(target.transform is RectTransform) || UINavigationBinding.NavigationBindingConfig.HasZeroScaleParent(target.transform))
		{
			return false;
		}
		target.GetComponentsInParent(includeInactive: false, m_horizontalCanvasGroups);
		foreach (CanvasGroup horizontalCanvasGroup in m_horizontalCanvasGroups)
		{
			if (horizontalCanvasGroup.isActiveAndEnabled && horizontalCanvasGroup.alpha <= 0f)
			{
				return false;
			}
		}
		return true;
	}
}
