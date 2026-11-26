using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleCommonTopBar : UIModule
{
	public enum ModuleInsertPosition
	{
		First,
		Last
	}

	protected const string HELP_BTN = "helpBtn";

	protected const string MAIN_BTN = "mainBtn";

	protected const string TXT_NAME_LIGHT = "txtNameLight";

	protected const string BOARD_ACTIVE = "boardActive";

	protected const string CLOSE_BTN = "closeBtn";

	protected const string RES_LIST_SHOW = "resListShow";

	protected const string GO_CLOSE_BTN = "go_closeBtn";

	protected const string GO_HELP_BTN = "go_helpBtn";

	protected const string GO_MAIN_BTN = "go_mainBtn";

	protected const string INTERACTIVE = "interactive";

	protected const string TXT_NAME_DARK = "txtNameDark";

	protected const string PAGE_TITLE = "pageTitle";

	protected const string PLACEHOLD_LINE = "placeholdLine";

	protected const string PLACEHOLD1 = "placehold1";

	protected const string GO_LEFT_BG = "go_leftBg";

	protected LButtonBinderWrap<UnityAction> m_helpBtn;

	protected LButtonBinderWrap<UnityAction> m_mainBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameLight;

	protected GameObjectBinderWrapBool m_boardActive;

	protected LButtonBinderWrap<UnityAction> m_closeBtn;

	protected GameObjectBinderWrapBool m_resListShow;

	protected GameObjectBinderWrapBool m_goCloseBtn;

	protected GameObjectBinderWrapBool m_goHelpBtn;

	protected GameObjectBinderWrapBool m_goMainBtn;

	protected CanvasGroupBinderWrapBool m_interactive;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameDark;

	protected GameObjectBinderWrapBool m_pageTitle;

	protected GameObjectBinderWrapBool m_placeholdLine;

	protected GameObjectBinderWrapBool m_placehold1;

	protected GameObjectBinderWrapBool m_goLeftBg;

	protected const string RES_LIST_NAVI_SHORTCUT_LOC = "resListNaviShortcutLoc";

	protected const string THEME_CONCTROLLER = "themeConctroller";

	protected const string NAVIGATION_BINDING = "navigationBinding";

	protected const string RECT_RIGHT_LAYOUT = "rect_rightLayout";

	protected const string RES_LIST = "resList";

	protected const string ANIMATION = "animation";

	protected const string CANVAS = "canvas";

	protected const string SORTING_ORDER_FROM_CANVAS = "sortingOrderFromCanvas";

	protected const string IMG_ICON = "imgIcon";

	protected const string IMG_ICON2 = "imgIcon2";

	protected RectTransform m_resListNaviShortcutLoc;

	protected LUIStateController m_themeConctroller;

	protected UINavigationBinding m_navigationBinding;

	protected RectTransform m_rectRightLayout;

	protected LList m_resList;

	protected Animation m_animation;

	protected Canvas m_canvas;

	protected LSortingOrderFromCanvas m_sortingOrderFromCanvas;

	protected LImage m_imgIcon;

	protected LImage m_imgIcon2;

	private const string defaultState = "light";

	private const string DefaultIconPath = "Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mainui_icon_esc01.png";

	private const string IconPathFormat = "Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/{0}.png";

	private static readonly Dictionary<int, string> theme2State = new Dictionary<int, string>
	{
		{ 0, "light" },
		{ 1, "light-dark" },
		{ 2, "dark-light" },
		{ 3, "dark" }
	};

	private TopBarData m_data;

	private string m_currentIconPath;

	private TimerComponent m_timer;

	private bool m_mainBtnClick;

	private TableComponent<ModuleResourceTitle> m_resListTable;

	private Dictionary<UIEntity, GameObject> m_addModuleDict;

	private bool bEnableClick = true;

	private bool m_isNumString;

	private bool m_showCloseButton;

	private bool m_showMainButton;

	private readonly HashSet<string> m_closeBtnHideSources = new HashSet<string>();

	private readonly HashSet<string> m_mainBtnHideSources = new HashSet<string>();

	private CanvasGroup m_closeBtnCanvasGroup;

	private CanvasGroup m_mainBtnCanvasGroup;

	private Dictionary<Type, UIEntity> m_topBarRefreshableMap = new Dictionary<Type, UIEntity>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_resListNaviShortcutLoc = bind.GetComponent<RectTransform>("resListNaviShortcutLoc");
		m_themeConctroller = bind.GetComponent<LUIStateController>("themeConctroller");
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("navigationBinding");
		m_rectRightLayout = bind.GetComponent<RectTransform>("rect_rightLayout");
		m_resList = bind.GetComponent<LList>("resList");
		m_animation = bind.GetComponent<Animation>("animation");
		m_canvas = bind.GetComponent<Canvas>("canvas");
		m_sortingOrderFromCanvas = bind.GetComponent<LSortingOrderFromCanvas>("sortingOrderFromCanvas");
		m_imgIcon = bind.GetComponent<LImage>("imgIcon");
		m_imgIcon2 = bind.GetComponent<LImage>("imgIcon2");
		m_helpBtn = new LButtonBinderWrap<UnityAction>("helpBtn", bind);
		m_mainBtn = new LButtonBinderWrap<UnityAction>("mainBtn", bind);
		m_txtNameLight = new LTextMeshProUGUIBinderWrap<string>("txtNameLight", bind);
		m_boardActive = new GameObjectBinderWrapBool("boardActive", bind);
		m_closeBtn = new LButtonBinderWrap<UnityAction>("closeBtn", bind);
		m_resListShow = new GameObjectBinderWrapBool("resListShow", bind);
		m_goCloseBtn = new GameObjectBinderWrapBool("go_closeBtn", bind);
		m_goHelpBtn = new GameObjectBinderWrapBool("go_helpBtn", bind);
		m_goMainBtn = new GameObjectBinderWrapBool("go_mainBtn", bind);
		m_interactive = new CanvasGroupBinderWrapBool("interactive", bind);
		m_txtNameDark = new LTextMeshProUGUIBinderWrap<string>("txtNameDark", bind);
		m_pageTitle = new GameObjectBinderWrapBool("pageTitle", bind);
		m_placeholdLine = new GameObjectBinderWrapBool("placeholdLine", bind);
		m_placehold1 = new GameObjectBinderWrapBool("placehold1", bind);
		m_goLeftBg = new GameObjectBinderWrapBool("go_leftBg", bind);
	}

	public void CustomBind(GameObject p1, TopBarData topBarData)
	{
		gameObject = p1;
		m_addModuleDict = new Dictionary<UIEntity, GameObject>();
		bind = AddComponent<BindDataComponent, GameObject>(p1);
		if (gameObject.GetComponent<LBlendDefinition>() != null)
		{
			transition = AddComponent<TransitionComponent, GameObject>(p1);
		}
		bind.Initialize(gameObject);
		BindComponent();
		Created();
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("refreshAttr", OnEnvetRefreshResHandle_Lua);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.BagChange, onEvent_refreshBag);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.DebtChange, onEvent_refreshBag);
		m_data = topBarData;
	}

	public void onEvent_refreshBag(EBagEvent events, VarList varList)
	{
		OnEnvetRefreshResHandle_Lua();
	}

	public void CustomUnbind()
	{
		base.Destroy();
		foreach (KeyValuePair<Type, UIEntity> item in m_topBarRefreshableMap)
		{
			if (item.Value is UIModule uIModule)
			{
				RemoveModuleMulti(uIModule.gameObject, item.Key);
			}
		}
		m_topBarRefreshableMap.Clear();
		BoundGameObject.UnbindByUIBinding(gameObject);
		m_addModuleDict.Clear();
		m_addModuleDict = null;
		if (options != null)
		{
			ClassManager.Free(options);
			options = null;
		}
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("refreshAttr", OnEnvetRefreshResHandle_Lua);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.BagChange, onEvent_refreshBag);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.DebtChange, onEvent_refreshBag);
		m_data = null;
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_resListTable = AddComponent<TableComponent<ModuleResourceTitle>>();
		LList resList = m_resList;
		resList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(resList.onAddHandler, new Action<GameObject, int, bool>(OnResListCell));
		m_closeBtn.Add = OnClickCloseCurPageBtn;
		m_helpBtn.Add = OnClickHelpBtn;
		m_mainBtn.Add = OnClickCloseCurPageBtn;
		ShowEmpty();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_interactive.Value = true;
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	public void RefreshView()
	{
		if (m_data != null)
		{
			if (m_data.BackName == null || string.IsNullOrEmpty(m_data.BackName.value))
			{
				m_pageTitle.Value = false;
			}
			else
			{
				m_pageTitle.Value = true;
				m_txtNameLight.Value = m_data.BackName.value;
				m_txtNameDark.Value = m_data.BackName.value;
			}
			m_showCloseButton = m_data.CloseBtnShow;
			m_showMainButton = m_data.returnBtn;
			m_closeBtnHideSources.Clear();
			m_mainBtnHideSources.Clear();
			RefreshCloseBtnVisible();
			RefreshMainBtnVisible();
			m_goHelpBtn.Value = m_data.HelpBtnShow;
			m_placeholdLine.Value = (m_data.CloseBtnShow || m_data.returnBtn) && m_data.HelpBtnShow;
			m_placehold1.Value = m_data.CloseBtnShow || m_data.HelpBtnShow || m_data.returnBtn;
			SetResources(m_data.Resource);
			UpdateTopbarClickable(enableClick: true);
			SetInteractable(enableClick: true);
			SetReturnBtnInteractable(isInteractable: true);
			m_currentIconPath = GetConfigIconPath();
			SetThemeColor(m_data.PageName);
		}
	}

	public void SetBackName(string txtName)
	{
		bool flag = string.IsNullOrEmpty(txtName);
		m_pageTitle.Value = !flag;
		if (!flag)
		{
			m_txtNameLight.Value = txtName;
			m_txtNameDark.Value = txtName;
		}
	}

	public void SetIcon(string iconPath)
	{
		m_currentIconPath = (string.IsNullOrEmpty(iconPath) ? GetConfigIconPath() : iconPath);
		RefreshIcon();
	}

	private string GetConfigIconPath()
	{
		if (!string.IsNullOrEmpty(m_data?.Icon))
		{
			return StringTool.Format("Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/{0}.png", m_data.Icon);
		}
		return "Assets/Arts/UI/IconNotDynamicAtlas/MainUIIcon/tex_mainui_icon_esc01.png";
	}

	private void RefreshIcon()
	{
		string path = (string.IsNullOrEmpty(m_currentIconPath) ? GetConfigIconPath() : m_currentIconPath);
		m_imgIcon.ClearLoadSpriteData();
		m_imgIcon2.ClearLoadSpriteData();
		m_imgIcon.LoadSprite(path);
		m_imgIcon2.LoadSprite(path);
	}

	public void SetCloseBtnVisible(bool isShow)
	{
		m_showCloseButton = isShow;
		RefreshCloseBtnVisible();
	}

	public void SetMainBtnVisible(bool isShow)
	{
		m_showMainButton = isShow;
		RefreshMainBtnVisible();
	}

	public void SetMainBtnHidden(string source, bool hidden)
	{
		if (string.IsNullOrEmpty(source))
		{
			MJLog.LogError("SetMainBtnHidden：发起方不能为空", ELogModule.CommonTopBar);
			return;
		}
		if (hidden)
		{
			m_mainBtnHideSources.Add(source);
		}
		else
		{
			m_mainBtnHideSources.Remove(source);
		}
		RefreshMainBtnVisible();
	}

	public void SetCloseBtnHidden(string source, bool hidden)
	{
		if (string.IsNullOrEmpty(source))
		{
			MJLog.LogError("SetCloseBtnHidden：发起方不能为空", ELogModule.CommonTopBar);
			return;
		}
		if (hidden)
		{
			m_closeBtnHideSources.Add(source);
		}
		else
		{
			m_closeBtnHideSources.Remove(source);
		}
		RefreshCloseBtnVisible();
	}

	private void RefreshCloseBtnVisible()
	{
		bool showCloseButton = m_showCloseButton;
		bool flag = m_closeBtnHideSources.Count == 0;
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		if ((!showCloseButton || !flag) | isEnableGamePad)
		{
			m_goCloseBtn.Value = false;
		}
		else
		{
			m_goCloseBtn.Value = true;
		}
	}

	private void RefreshMainBtnVisible()
	{
		bool showMainButton = m_showMainButton;
		bool flag = m_mainBtnHideSources.Count == 0;
		bool visible = !InputManager.IsEnableGamePad;
		if (!showMainButton || !flag)
		{
			m_goMainBtn.Value = false;
			return;
		}
		m_goMainBtn.Value = true;
		SetBtnVisualActive(ref m_mainBtnCanvasGroup, m_goMainBtn.bindData.obj as GameObject, m_mainBtn.bindData.obj as LButton, visible);
	}

	private void SetBtnVisualActive(ref CanvasGroup group, GameObject go, LButton btn, bool visible)
	{
		if (go == null)
		{
			return;
		}
		if (group == null)
		{
			group = go.GetComponent<CanvasGroup>();
			if (group == null)
			{
				group = go.AddComponent<CanvasGroup>();
			}
		}
		group.alpha = (visible ? 1f : 0f);
		group.interactable = visible;
		group.blocksRaycasts = visible;
		btn?.SetNavigation(visible);
	}

	public void SetReturnBtnInteractable(bool isInteractable)
	{
		((LButton)m_closeBtn.bindData.obj).interactable = isInteractable;
	}

	public void SetHelpBtnVisible(bool isShow)
	{
		m_goHelpBtn.Value = isShow;
		m_placeholdLine.Value = isShow;
	}

	public void SetLeftBgVisible(bool isShow)
	{
		m_goLeftBg.Value = isShow;
	}

	public void SetCloseFunc(Action closeFunc)
	{
		m_data.CloseFunc = closeFunc;
	}

	public void SetHelpBtnFunc(Action helpFunc)
	{
		m_data.HelpBtnFunc = helpFunc;
	}

	public void SetMainBtnFunc(Action mainFunc)
	{
		m_data.MainBtnFunc = mainFunc;
	}

	public void SetVisible(bool isShow)
	{
		if (m_data != null && (m_data.CloseFunc != null || !string.IsNullOrEmpty(m_data.PageName)))
		{
			m_boardActive.Value = isShow;
		}
	}

	public void SetResourceVisible(bool isShow)
	{
		m_resListShow.Value = isShow;
	}

	public void SetIgnoreParentLayer(bool bIgnore)
	{
		m_sortingOrderFromCanvas.ignoreParentLayer = bIgnore;
	}

	public void SetLayer(string layerName)
	{
		int num = LayerMask.NameToLayer(layerName);
		if (num < 0)
		{
			return;
		}
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			if (transform != null)
			{
				transform.gameObject.layer = num;
			}
		}
	}

	public void SetCanvasSortOrder(int sortOrder)
	{
		if (m_canvas != null)
		{
			m_canvas.overrideSorting = true;
			m_canvas.sortingOrder = sortOrder;
		}
	}

	public void SetSortingOrderOffset(int offset)
	{
		if (m_sortingOrderFromCanvas != null)
		{
			m_sortingOrderFromCanvas.additionalOrderOffset = offset;
		}
	}

	public void SetTopRightXAnchoredPos(float xOffset)
	{
		Vector2 anchoredPosition = m_rectRightLayout.anchoredPosition;
		m_rectRightLayout.SetAnchoredPosition(xOffset, anchoredPosition.y);
	}

	public void SetResourceNumString(bool isNumString)
	{
		m_isNumString = isNumString;
		m_resList.ReloadData();
	}

	public void SetResListNavigationShortcutIconVisibility(bool visible)
	{
		m_resListNaviShortcutLoc.SetActive(visible);
	}

	public void SetResListNavigationActivity(bool active)
	{
		m_navigationBinding.navigationEnabled = active;
	}

	public void SetThemeColor(string pageName)
	{
		int themeStyle = 0;
		if (!string.IsNullOrEmpty(pageName) && TDUiTopBarTable.TryGetDataByPageName(pageName, out var cfgData))
		{
			themeStyle = cfgData.titleBarColorStyle;
		}
		SetThemeStyle(themeStyle);
	}

	public void SetThemeStyle(int themeStyle)
	{
		string toUIState = (theme2State.TryGetValue(themeStyle, out var value) ? value : "light");
		m_themeConctroller.SetToUIState(toUIState);
		RefreshIcon();
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshCloseBtnVisible();
		RefreshMainBtnVisible();
	}

	public void UpdateTopbarClickable(bool enableClick)
	{
		bEnableClick = enableClick;
	}

	public void SetInteractable(bool enableClick)
	{
		m_interactive.Value = enableClick;
	}

	public bool IsInteractable()
	{
		return ((CanvasGroup)m_interactive.bindData.obj).interactable;
	}

	public void ResetModulePos()
	{
		if (gameObject != null)
		{
			RectTransform component = gameObject.GetComponent<RectTransform>();
			if (component != null)
			{
				component.offsetMin = Vector2.zero;
				component.offsetMax = Vector2.zero;
				component.anchoredPosition = Vector2.zero;
				component.anchoredPosition3D = Vector3.zero;
				component.localScale = Vector3.one;
			}
		}
	}

	public void RefreshTopBarResources(TDUiTopBar tplSystem)
	{
		if (tplSystem.resourceBar == null || tplSystem.resourceBar.Count == 0)
		{
			m_resList.totalCount = 0;
			m_resList.ReloadData();
		}
		else
		{
			List<int> resources = tplSystem.resourceBar.get_Item(0);
			SetResources(resources);
		}
	}

	public void SetResources(List<int> res)
	{
		if (res == null || res.Count == 0)
		{
			m_resList.totalCount = 0;
			m_resList.ReloadData();
			SetResListNavigationShortcutIconVisibility(visible: false);
			return;
		}
		m_data.Resource = res;
		m_resList.totalCount = res.Count;
		m_resList.ReloadData();
		bool resListNavigationShortcutIconVisibility = res.Exists((int i) => i != 0);
		SetResListNavigationShortcutIconVisibility(resListNavigationShortcutIconVisibility);
	}

	public T AddModuleMultiToBar<T>(string path, ModuleInsertPosition position = ModuleInsertPosition.Last) where T : UIEntity
	{
		GameObject gameObject = UIManager.uiLoader.Spawn(path, m_rectRightLayout, defaultActive: true, EAssetOperationModule.UI);
		T val = AddModuleMulti<T, GameObject>(this, gameObject);
		if (position == ModuleInsertPosition.First)
		{
			gameObject.transform.SetAsFirstSibling();
		}
		m_topBarRefreshableMap.TryAdd(typeof(T), val);
		if (val is UIModule uIModule)
		{
			uIModule.OnPreOpen();
		}
		else
		{
			MJLog.LogError($"AddModuleMultiToBar：添加的类型不是 {typeof(T)} UIModule", ELogModule.CommonTopBar);
		}
		return val;
	}

	public void RemoveModuleMultiToBar<T>(GameObject go) where T : UIEntity
	{
		if ((bool)go)
		{
			if (GetModuleMulti<T>(go) is UIModule uIModule)
			{
				uIModule.OnClose();
			}
			else
			{
				MJLog.LogError($"AddModuleMultiToBar：添加的类型不是 {typeof(T)} UIModule", ELogModule.CommonTopBar);
			}
			m_topBarRefreshableMap.TryRemove(typeof(T));
			RemoveModuleMulti(go, typeof(T));
			if (go != null)
			{
				PrefabManager.Instance.RecycleByLoader(go);
			}
		}
	}

	private void ShowEmpty()
	{
		m_goCloseBtn.Value = false;
		m_goHelpBtn.Value = false;
		m_goMainBtn.Value = false;
		m_pageTitle.Value = false;
		m_placeholdLine.Value = false;
		m_placehold1.Value = false;
	}

	private void OnResListCell(GameObject go, int index, bool isAnim)
	{
		if (m_data.Resource != null && index < m_data.Resource.Count)
		{
			int num = m_data.Resource.get_Item(index);
			if (num == 0)
			{
				m_resList.totalCount = 0;
				m_resList.ReloadData();
			}
			else
			{
				ModuleResourceTitle moduleResourceTitle = m_resListTable.Spawn(go, index);
				AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(num);
				moduleResourceTitle.RefreshData(num, m_isNumString);
			}
		}
	}

	public void PlayOpen()
	{
		if (m_timer.FindTimer("CloseTimer"))
		{
			m_timer.RemoveTimer("CloseTimer");
		}
		m_boardActive.Value = true;
		m_animation.Play("anim_commontop_show");
		ReBindGamepadComponent(m_data.PageName);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public void PlayTopbarAnimation(string animation)
	{
		m_animation.Play(animation);
	}

	public void PlayClose()
	{
		m_closeBtnHideSources.Clear();
		m_mainBtnHideSources.Clear();
		m_data.CloseBtnShow = false;
		m_data.HelpBtnShow = false;
		m_data.returnBtn = false;
		m_data.CloseFunc = null;
		m_data.HelpBtnFunc = null;
		m_data.MainBtnFunc = null;
		m_data.PageName = null;
		m_data.IntroId = 0;
		m_data.Resource = null;
		m_animation.Play("anim_commontop_hide");
		AudioManager.Play("Play_SFX_System_UI_General_Frame_Close");
		float closeAnimationTime = AzurWorld.IntegrateMgr.TopBarModule.GetCloseAnimationTime();
		m_timer.AddTimerOnce("CloseTimer", (float dt) =>
		{
			if (this != null && !(gameObject == null))
			{
				m_boardActive.Value = false;
			}
		}, closeAnimationTime);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	private void OnEventRefreshResHandle(EPlayerEvent id, VarList args = null)
	{
		foreach (KeyValuePair<GameObject, ModuleResourceTitle> cell in m_resListTable.GetCells())
		{
			cell.Value.RefreshNum();
		}
	}

	private void OnEnvetRefreshResHandle_Lua()
	{
		foreach (KeyValuePair<GameObject, ModuleResourceTitle> cell in m_resListTable.GetCells())
		{
			cell.Value.RefreshNum();
		}
	}

	private bool CanHandleInput()
	{
		if (bEnableClick)
		{
			return IsInteractable();
		}
		return false;
	}

	private void OnClickCloseCurPageBtn()
	{
		if (CanHandleInput())
		{
			if (m_data.CloseFunc != null)
			{
				m_data.CloseFunc();
			}
			else if (!string.IsNullOrEmpty(m_data.PageName))
			{
				UIManager.Close(m_data.PageName);
			}
		}
	}

	private void OnClickHelpBtn()
	{
		if (CanHandleInput())
		{
			if (m_data.HelpBtnFunc != null)
			{
				m_data.HelpBtnFunc();
			}
			else if (m_data.IntroId != 0)
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("groupId", m_data.IntroId);
				UIManager.Open("pageCommonIntroduction", luaOptions);
			}
		}
	}
}
