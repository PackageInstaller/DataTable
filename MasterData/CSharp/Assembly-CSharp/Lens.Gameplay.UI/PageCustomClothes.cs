using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Timeline;
using Azur.Gameplay.UI;
using Azur.Perf;
using Cinemachine;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Manager.GamepadLight;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Avatar;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageCustomClothes")]
public class PageCustomClothes : Page, IEscSystem, IUISystem, ITopBarRefreshable, ICheckable, IUpdateSystem
{
	private enum SelectionMode
	{
		Single = 1,
		Mutiple
	}

	private struct TabConfig
	{
		public SelectionMode selectionMode;

		public bool isLongItem;
	}

	private enum ClothesEditValueType
	{
		Clothing,
		Color,
		ColorFormula,
		Stocking
	}

	private readonly struct ClothesEditEntry(int typeId, int clothingId, ClothesEditValueType valueType, uint index = 0u, int value = 0, int extraValue = 0) : IEquatable<ClothesEditEntry>
	{
		private readonly int m_typeId = typeId;

		private readonly int m_clothingId = clothingId;

		private readonly ClothesEditValueType m_valueType = valueType;

		private readonly uint m_index = index;

		private readonly int m_value = value;

		private readonly int m_extraValue = extraValue;

		public bool Equals(ClothesEditEntry other)
		{
			if (m_typeId == other.m_typeId && m_clothingId == other.m_clothingId && m_valueType == other.m_valueType && m_index == other.m_index && m_value == other.m_value)
			{
				return m_extraValue == other.m_extraValue;
			}
			return false;
		}
	}

	protected const string TXT_NAME = "txt_name";

	protected const string TXT_DESC = "txt_desc";

	protected const string TXT_DETAIL = "txt_detail";

	protected const string TXT_WAY = "txt_way";

	protected const string GO_WAY = "go_way";

	protected const string GO_COLOR = "go_color";

	protected const string ON_CLICK_SAVE = "onClick_save";

	protected const string ON_CLICK_AVATAR = "onClick_avatar";

	protected const string ON_CLICK_RESET = "onClick_reset";

	protected const string ON_CLICK_BG = "onClick_bg";

	protected const string ON_CLICK_EMPTY = "onClick_empty";

	protected const string GO_EMPTY = "go_empty";

	protected const string GO_CLOTH_DETAIL = "go_clothDetail";

	protected const string TXT_TITLE = "txt_title";

	protected const string GO_SILK = "go_silk";

	protected const string GO_HIDE_ALL = "go_hideAll";

	protected const string GO_WEAPON_MODE = "go_weaponMode";

	protected const string TOGGLE_WEAPON = "toggle_weapon";

	protected const string ON_TOGGLE_WEAPON = "onToggle_weapon";

	protected const string GO_ROOT = "go_root";

	protected const string GO_BG_BLUE = "go_bg_blue";

	protected const string ON_CLICK_GOTO = "onClick_goto";

	protected const string GO_BG_YELLOW = "go_bg_yellow";

	protected const string GO_EMPTY_LIST = "go_empty_list";

	protected const string CUSTOM_COLOR_LIST = "customColorList";

	protected const string GO_CUSTOM_COLOR = "go_customColor";

	protected const string BTN_COLOR_PALETTE = "btn_color_palette";

	protected const string STOCKING_LIST = "stockingList";

	protected const string GO_STOCK = "go_stock";

	protected const string SLIDER_FILL_AMOUNT = "slider_fill_amount";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDetail;

	protected LTextMeshProUGUIBinderWrap<string> m_txtWay;

	protected GameObjectBinderWrapBool m_goWay;

	protected GameObjectBinderWrapBool m_goColor;

	protected LButtonBinderWrap<UnityAction> m_onClickSave;

	protected LButtonBinderWrap<UnityAction> m_onClickAvatar;

	protected LButtonBinderWrap<UnityAction> m_onClickReset;

	protected LButtonBinderWrap<UnityAction> m_onClickBg;

	protected LButtonBinderWrap<UnityAction> m_onClickEmpty;

	protected GameObjectBinderWrapBool m_goEmpty;

	protected GameObjectBinderWrapBool m_goClothDetail;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected GameObjectBinderWrapBool m_goSilk;

	protected GameObjectBinderWrapBool m_goHideAll;

	protected GameObjectBinderWrapBool m_goWeaponMode;

	protected LToggleBinderWrapBool m_toggleWeapon;

	protected LToggleBinderWrap<UnityAction<bool>> m_onToggleWeapon;

	protected GameObjectBinderWrapBool m_goRoot;

	protected GameObjectBinderWrapBool m_goBgBlue;

	protected LButtonBinderWrap<UnityAction> m_onClickGoto;

	protected GameObjectBinderWrapBool m_goBgYellow;

	protected GameObjectBinderWrapBool m_goEmptyList;

	protected GameObjectBinderWrapBool m_goCustomColor;

	protected LButtonBinderWrap<UnityAction> m_onClickColorPalette;

	protected GameObjectBinderWrapBool m_goStock;

	protected LImageBinderWrapFloat m_silderFillAmount;

	protected const string SILK_SLIDER = "silkSlider";

	protected const string COLOR_SCHEME_TIP = "colorSchemeTip";

	protected const string MODULE_CLOTH_PREVIEW_TRANS = "moduleClothPreviewTrans";

	protected const string DRAG_BUTTON = "dragButton";

	protected const string MODULE_AVATAR_CAPTURE_TRANS = "moduleAvatarCaptureTrans";

	protected const string TAB_LIST = "tabList";

	protected const string CELL_TAB = "cellTab";

	protected const string CLOTH_LIST_LONG = "clothListLong";

	protected const string COLOR_LIST = "colorList";

	protected const string CLOTH_LIST = "clothList";

	protected const string MODULE_CHANGE_BG_TRANS = "moduleChangeBgTrans";

	protected const string RECOMMEND_GRID_LAYOUT = "recommenGridLayout";

	protected const string COLOR_LIST_LAYOUT_ELEMENT = "colorListLayoutElement";

	protected const string MODULE_CUSTOM_REGION_COLOR_TRANS = "moduleCustomRegionColor";

	protected const string BOARD = "board";

	protected LSlider m_silkSlider;

	protected RectTransform m_colorSchemeTip;

	protected RectTransform m_moduleClothPreviewTrans;

	protected LDragButton m_dragButton;

	protected RectTransform m_moduleAvatarCaptureTrans;

	protected RectTransform m_tabList;

	protected RectTransform m_cellTab;

	protected LGridView m_clothListLong;

	protected LList m_colorList;

	protected LGridView m_clothList;

	protected RectTransform m_moduleChangeBgTrans;

	protected GridLayoutGroup m_recommendGridLayout;

	protected LayoutElement m_colorListLayoutElement;

	protected RectTransform m_moduleCustomRegionColorTrans;

	protected ModuleCustomRegionColor m_moduleCustomRegionColor;

	protected RectTransform m_board;

	protected LList m_stockingList;

	protected LList m_customColorList;

	private WaitComponent m_wait;

	private TableComponent<CellClothTabItem> m_TabTableComp;

	private TableComponent<CellClothesItem> m_ClothTableComp;

	private TableComponent<CellColorItem> m_ColorTableComp;

	private CustomClothesTimeline m_contextService;

	private AvatarData m_cachedAvatarData;

	private bool m_timelineReleased;

	private int m_coverCleanLv = 1;

	private ModuleChangeBg moduleChangeBg;

	private ModuleAvatarCapture moduleAvatarCapture;

	private ModuleClothPreview moduleClothPreview;

	private Dictionary<int, List<CellClothesItemParams>> m_clothDataDict;

	private CellClothesItemParams m_curData;

	private bool m_isShowSwitchBg;

	private int m_curBgId;

	private int m_curTab;

	private bool m_isMale;

	private bool m_isClothesDirty;

	private List<ClothesEditEntry> m_clothesEditBaseline;

	private bool m_isWeaponMode;

	private bool m_isMoveLeft;

	private bool m_isActorPosTransitioning;

	private Vector3 m_actorPosTransitionFrom;

	private ClothesOutlineHelper m_outlineHelper;

	private Dictionary<int, PresetClothColorData> m_customColorPresetDict = new Dictionary<int, PresetClothColorData>();

	private List<string> m_editingChannelColors;

	private List<string> m_presetColorSnapshot;

	private List<int> m_stockingIdList;

	private LGridView m_curClothList;

	private GameObject m_FxGo;

	private Dictionary<int, List<int>> m_snapshotClothesDict;

	private Dictionary<int, int> m_snapshotClothesPresetIds;

	private Dictionary<int, List<int>> m_snapshotClothesColorFormulaIds;

	private Dictionary<int, List<ColorPair>> m_snapshotClothesColorPair;

	private Dictionary<int, ClothesControl.SStockingInfo> m_snapshotSilkValueDict;

	private const float DragRotateScale = 0.3f;

	private Vector2 m_lastDragPos;

	private float m_rotateY;

	private Transform m_actorTransform;

	private readonly Dictionary<Renderer, bool> m_actorRendererStates = new Dictionary<Renderer, bool>();

	private Transform m_weaponFollowTransform;

	private FollowTargetList m_weaponFollowTarget;

	private Vector3 m_weaponFollowInitialPos;

	private Quaternion m_weaponFollowInitialRot;

	private Vector3 m_weaponCenterPoint;

	private static int MaleclothRegionTabBase = 510;

	private static int FemaleclothRegionTabBase = 520;

	private static int RecommenColorBuffer = 100;

	private static int CustomPresetColorBuffer = 200;

	private const string INPUT_AREA_TIP1 = "TipArea1";

	private const string INPUT_AREA_TIP2 = "TipArea2";

	private const string INPUT_AREA_TIP3 = "TipArea3";

	private const string INPUT_AREA_PARTCOSTUMES = "PartCostumes";

	private const string INPUT_AREA_COLORPICK = "ColorPick";

	private string[] m_tipAreaNames;

	private readonly Dictionary<int, TabConfig> m_tabConfig = new Dictionary<int, TabConfig>
	{
		[1] = new TabConfig
		{
			selectionMode = SelectionMode.Single,
			isLongItem = true
		},
		[5] = new TabConfig
		{
			selectionMode = SelectionMode.Single,
			isLongItem = false
		},
		[4] = new TabConfig
		{
			selectionMode = SelectionMode.Mutiple,
			isLongItem = false
		},
		[3] = new TabConfig
		{
			selectionMode = SelectionMode.Mutiple,
			isLongItem = false
		},
		[2] = new TabConfig
		{
			selectionMode = SelectionMode.Mutiple,
			isLongItem = false
		}
	};

	private float m_lastSlideAudioTime;

	private const float SLIDE_AUDIO_INTERVAL = 0.1f;

	private InputAction m_gamepadStickAction;

	private const string COMMON_RSTICK_MOVE = "GamepadUI/Common_RStickMove";

	private const float GAMEPAD_ROTATE_SPEED = -90f;

	private const string FX_PATH_CHANGE_01 = "Assets/Arts/Effect/Prefab/Timeline/Avatar/LOD/pre_character_dressup_change_01.prefab";

	private const string FX_PATH_CHANGE_02 = "Assets/Arts/Effect/Prefab/Timeline/Avatar/LOD/pre_character_dressup_change_02.prefab";

	private const string FX_PATH_CHANGE_03 = "Assets/Arts/Effect/Prefab/Timeline/Avatar/LOD/pre_character_dressup_change_03.prefab";

	private const string FX_PATH_CHANGE_04 = "Assets/Arts/Effect/Prefab/Timeline/Avatar/LOD/pre_character_dressup_change_04.prefab";

	private const float DECORATE_SMALL_SIZE_THRESHOLD = 0.35f;

	private bool m_needPlayWeaponFx;

	public override void BindComponent()
	{
		base.BindComponent();
		m_silkSlider = bind.GetComponent<LSlider>("silkSlider");
		m_colorSchemeTip = bind.GetComponent<RectTransform>("colorSchemeTip");
		m_moduleClothPreviewTrans = bind.GetComponent<RectTransform>("moduleClothPreviewTrans");
		m_dragButton = bind.GetComponent<LDragButton>("dragButton");
		m_moduleAvatarCaptureTrans = bind.GetComponent<RectTransform>("moduleAvatarCaptureTrans");
		m_tabList = bind.GetComponent<RectTransform>("tabList");
		m_cellTab = bind.GetComponent<RectTransform>("cellTab");
		m_clothListLong = bind.GetComponent<LGridView>("clothListLong");
		m_colorList = bind.GetComponent<LList>("colorList");
		m_clothList = bind.GetComponent<LGridView>("clothList");
		m_moduleChangeBgTrans = bind.GetComponent<RectTransform>("moduleChangeBgTrans");
		m_recommendGridLayout = bind.GetComponent<GridLayoutGroup>("recommenGridLayout");
		m_colorListLayoutElement = bind.GetComponent<LayoutElement>("colorListLayoutElement");
		m_moduleCustomRegionColorTrans = bind.GetComponent<RectTransform>("moduleCustomRegionColor");
		m_board = bind.GetComponent<RectTransform>("board");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_txtDetail = new LTextMeshProUGUIBinderWrap<string>("txt_detail", bind);
		m_txtWay = new LTextMeshProUGUIBinderWrap<string>("txt_way", bind);
		m_goWay = new GameObjectBinderWrapBool("go_way", bind);
		m_goColor = new GameObjectBinderWrapBool("go_color", bind);
		m_onClickSave = new LButtonBinderWrap<UnityAction>("onClick_save", bind);
		m_onClickAvatar = new LButtonBinderWrap<UnityAction>("onClick_avatar", bind);
		m_onClickReset = new LButtonBinderWrap<UnityAction>("onClick_reset", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_onClickEmpty = new LButtonBinderWrap<UnityAction>("onClick_empty", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_goClothDetail = new GameObjectBinderWrapBool("go_clothDetail", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_goSilk = new GameObjectBinderWrapBool("go_silk", bind);
		m_goHideAll = new GameObjectBinderWrapBool("go_hideAll", bind);
		m_goWeaponMode = new GameObjectBinderWrapBool("go_weaponMode", bind);
		m_toggleWeapon = new LToggleBinderWrapBool("toggle_weapon", bind);
		m_onToggleWeapon = new LToggleBinderWrap<UnityAction<bool>>("onToggle_weapon", bind);
		m_goRoot = new GameObjectBinderWrapBool("go_root", bind);
		m_goBgBlue = new GameObjectBinderWrapBool("go_bg_blue", bind);
		m_onClickGoto = new LButtonBinderWrap<UnityAction>("onClick_goto", bind);
		m_goBgYellow = new GameObjectBinderWrapBool("go_bg_yellow", bind);
		m_goEmptyList = new GameObjectBinderWrapBool("go_empty_list", bind);
		m_customColorList = bind.GetComponent<LList>("customColorList");
		m_goCustomColor = new GameObjectBinderWrapBool("go_customColor", bind);
		m_onClickColorPalette = new LButtonBinderWrap<UnityAction>("btn_color_palette", bind);
		m_stockingList = bind.GetComponent<LList>("stockingList");
		m_goStock = new GameObjectBinderWrapBool("go_stock", bind);
		m_silderFillAmount = new LImageBinderWrapFloat("slider_fill_amount", bind);
	}

	public override void Created()
	{
		UISceneManager.SetSceneVisible(UISceneManager.ESceneVisibleState.Hidden);
		m_wait = AddComponent<WaitComponent>();
		m_TabTableComp = AddComponent<TableComponent<CellClothTabItem>>();
		m_ClothTableComp = AddComponent<TableComponent<CellClothesItem>>();
		m_ColorTableComp = AddComponent<TableComponent<CellColorItem>>();
		moduleChangeBg = AddModule<ModuleChangeBg, GameObject>(this, m_moduleChangeBgTrans.gameObject);
		moduleChangeBg?.SetSystemOnShelveKey(ESystemOnshelveKey.Clothing);
		moduleAvatarCapture = AddModule<ModuleAvatarCapture, GameObject>(this, m_moduleAvatarCaptureTrans.gameObject);
		moduleClothPreview = AddModule<ModuleClothPreview, GameObject>(this, m_moduleClothPreviewTrans.gameObject);
		m_moduleCustomRegionColor = AddModule<ModuleCustomRegionColor, GameObject>(this, m_moduleCustomRegionColorTrans.gameObject);
		LGridView clothList = m_clothList;
		clothList.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(clothList.cellOnUseDelegate, new CellOnUseDelegate(OnClothingCellUse));
		LGridView clothListLong = m_clothListLong;
		clothListLong.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(clothListLong.cellOnUseDelegate, new CellOnUseDelegate(OnClothingCellUse));
		LGridView clothList2 = m_clothList;
		clothList2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(clothList2.refreshCellsFinish, new RefreshCellsFinish(OnClothListRefreshFinish));
		LGridView clothListLong2 = m_clothListLong;
		clothListLong2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(clothListLong2.refreshCellsFinish, new RefreshCellsFinish(OnClothListLongRefreshFinish));
		LList colorList = m_colorList;
		colorList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(colorList.onAddHandler, new Action<GameObject, int, bool>(OnColorCellAdd));
		LList customColorList = m_customColorList;
		customColorList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(customColorList.onAddHandler, new Action<GameObject, int, bool>(OnCustomColorCellAdd));
		LList stockingList = m_stockingList;
		stockingList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(stockingList.onAddHandler, new Action<GameObject, int, bool>(OnAddStockItem));
		m_dragButton.onDragBegin.AddListener(OnDragRotateBegin);
		m_dragButton.onDrag.AddListener(OnDragRotate);
		m_dragButton.onDragEnd.AddListener(OnDragRotateEnd);
		m_dragButton.dragCancelClick = true;
		m_onClickSave.Add = OnClickSave;
		m_onClickReset.Add = OnClickReset;
		m_onClickAvatar.Add = OnClickAvatar;
		m_onClickBg.Add = OnClickBg;
		m_onClickGoto.Add = OnClickGoto;
		m_onClickEmpty.Add = OnClickEmpty;
		m_onToggleWeapon.Add = OnWeaponModeChange;
		m_onClickColorPalette.Add = OnClickColorPalette;
		m_silkSlider.minValue = 0f;
		m_silkSlider.maxValue = 100f;
		m_silkSlider.wholeNumbers = true;
		m_silkSlider.onValueChanged.AddListener(OnSilkValueChanged);
		InitGamepadRotate();
		m_tipAreaNames = new string[3] { "TipArea1", "TipArea2", "TipArea3" };
		ConvertLuaOptions();
		m_contextService = AddModule<CustomClothesTimeline>(this);
		if (options is PageCustomClothesParams { isPreviewMode: not false })
		{
			m_contextService.Init(PreviewInit, null, GetInitialTimelineTab());
		}
		else
		{
			m_contextService.Init(Init, null, GetInitialTimelineTab());
		}
		foreach (KeyValuePair<int, TDClothingWardrobeScene> item in TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance())
		{
			if (string.Equals(item.Value.sceneResource, m_contextService.GetDefaultScenePath(), StringComparison.OrdinalIgnoreCase))
			{
				m_curBgId = item.Value.id;
			}
		}
	}

	public override void Destroy()
	{
		m_outlineHelper?.Dispose();
		m_outlineHelper = null;
		m_contextService = null;
		m_needPlayWeaponFx = false;
		ClearFx();
		base.Destroy();
		UISceneManager.SetSceneVisible();
	}

	private void ConvertLuaOptions()
	{
		if (options is LuaUIOptions luaUIOptions)
		{
			PageCustomClothesParams pageCustomClothesParams = new PageCustomClothesParams();
			pageCustomClothesParams.clothingId = luaUIOptions.Get<int>("clothingId");
			pageCustomClothesParams.isPreviewMode = luaUIOptions.Get<bool>("isPreviewMode");
			options = pageCustomClothesParams;
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_coverCleanLv = MemoryCachePolicy.sceneCoverCleanLv;
		if (m_coverCleanLv < 1)
		{
			m_coverCleanLv = 1;
		}
		UISceneManager.SetSceneVisible(UISceneManager.ESceneVisibleState.Hidden);
		UISceneManager.SetUISceneEntryType(EUISceneType.CustomClothes);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		NetManager.AddListener(CSProtoIDType.SCProtoClothesInfoSync, OnClothesOwnershipSync);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_L1, OnL1Pressed);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_R1, OnR1Pressed);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "PartCostumes", EInputKeyType.EGamepadUI_L1, OnL1Pressed);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "PartCostumes", EInputKeyType.EGamepadUI_R1, OnR1Pressed);
		string[] tipAreaNames = m_tipAreaNames;
		foreach (string areaName in tipAreaNames)
		{
			UIPageAreaStateMachine.instance.AddKeyListener(name, areaName, EInputKeyType.EGamepadUI_L2_Down, OnL2Decrease);
			UIPageAreaStateMachine.instance.AddKeyListener(name, areaName, EInputKeyType.EGamepadUI_L2_Up, OnL2Decrease);
			UIPageAreaStateMachine.instance.AddKeyListener(name, areaName, EInputKeyType.EGamepadUI_R2_Down, OnR2Decrease);
			UIPageAreaStateMachine.instance.AddKeyListener(name, areaName, EInputKeyType.EGamepadUI_R2_Up, OnR2Decrease);
		}
	}

	public override void OnHide()
	{
		EndActorPosTransition();
		if (m_contextService != null)
		{
			m_contextService.SetVisible(visible: false);
		}
		base.OnHide();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshUnlockState();
		if (m_contextService != null)
		{
			m_contextService.SetVisible(visible: true);
			if (!(options is PageCustomClothesParams { isPreviewMode: not false }))
			{
				AvatarData playerModData = GameUtil.GetPlayerModData((int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex);
				if (m_contextService.HasWardrobeChanged(playerModData))
				{
					RefreshAvatarFromPlayerData(playerModData);
				}
			}
		}
		RestoreTimelineIfNeeded();
	}

	public void OnEsc()
	{
		OnClickClose();
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnClickClose);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnFunc(OnClickBackToMain);
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		bool flag = topPage != null && topPage.name == name;
		if (flag && GameUtil.CheckClothingBlocked())
		{
			UIManager.Close("pageCustomClothes");
		}
		else if (flag || topPage == null || UIManager.GetPageConfig(topPage.name).mode != EUIMode.Coexist)
		{
			if (flag)
			{
				RestoreTimelineIfNeeded();
			}
			else if (topLv >= m_coverCleanLv)
			{
				ReleaseTimeline();
			}
		}
	}

	private void ReleaseTimeline()
	{
		EndActorPosTransition();
		if (m_contextService != null)
		{
			m_cachedAvatarData = m_contextService.AvatarCtrl?.AvatarData?.Clone();
			m_contextService.RemoveOnWeaponLoaded(OnWeaponLoadedForOutlineAndFx);
			RestoreActorRenderers();
			m_outlineHelper?.Dispose();
			m_outlineHelper = null;
			m_actorTransform = null;
			m_weaponFollowTransform = null;
			m_weaponFollowTarget = null;
			RemoveModule<CustomClothesTimeline>();
			m_contextService = null;
			m_timelineReleased = true;
			needCutback = true;
			UISceneManager.SetSceneVisible();
		}
	}

	private void RestoreActorRenderers()
	{
		m_contextService?.AvatarCtrl.SetWholeAvatarEnable(enable: true);
	}

	private void RestoreTimelineIfNeeded()
	{
		if (!m_timelineReleased || m_contextService != null)
		{
			return;
		}
		UISceneManager.SetUISceneEntryType(EUISceneType.CustomClothes);
		m_contextService = AddModule<CustomClothesTimeline>(this);
		if (options is PageCustomClothesParams { isPreviewMode: not false })
		{
			m_contextService.Init(PreviewInit, null, m_curTab);
			m_timelineReleased = false;
			return;
		}
		string scenePath = ((m_curBgId > 0) ? TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(m_curBgId).sceneResource : null);
		CustomClothesTimeline timeline = m_contextService;
		timeline.Init(() =>
		{
			if (m_contextService == timeline)
			{
				int sex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
				if (m_isMale != (sex == 1))
				{
					m_cachedAvatarData = null;
					RefreshAvatarFromPlayerData();
				}
				else
				{
					AvatarController avatarCtrl = timeline.AvatarCtrl;
					if (avatarCtrl != null && m_cachedAvatarData != null)
					{
						AvatarData playerModData = GameUtil.GetPlayerModData(sex);
						if (playerModData != null)
						{
							m_cachedAvatarData.CopyPartInfoFrom(playerModData);
						}
						avatarCtrl.SetAvatarData(m_cachedAvatarData, AnimatorControllerType.UIPreview, Array.Empty<string>());
						timeline.ReloadActor(() =>
						{
							RestoreTimelineState(timeline);
						});
					}
					else
					{
						RestoreTimelineState(timeline);
					}
				}
			}
		}, scenePath, m_curTab);
		m_timelineReleased = false;
	}

	private void RestoreTimelineState(CustomClothesTimeline timeline)
	{
		if (m_contextService == timeline)
		{
			if (m_curTab >= 0)
			{
				timeline.SwitchTab(m_curTab);
			}
			InitOutlineHelper();
			RestoreSelectedWeapon(timeline);
			ResetActorTransform();
			float rotateY = m_rotateY;
			OnWeaponModeChange(m_isWeaponMode);
			m_rotateY = rotateY;
			ApplyRotateY();
			if (m_curData != null)
			{
				m_outlineHelper?.ApplyOutline((ClothesControl.EClothesRegion)m_curTab, m_curData.clothingId);
			}
			m_cachedAvatarData = null;
			RefreshUnlockState();
			UIManager.CloseCutin();
		}
	}

	private void RestoreSelectedWeapon(CustomClothesTimeline timeline)
	{
		AvatarData avatarData = timeline.AvatarCtrl?.AvatarData;
		int key = 5;
		if (avatarData != null && avatarData.ClothesDict.TryGetValue(key, out var value) && value.Count > 0)
		{
			timeline.SwitchWeapon(value.get_Item(0));
		}
	}

	public override void OnClose()
	{
		NetManager.RemoveListener(CSProtoIDType.SCProtoClothesInfoSync, OnClothesOwnershipSync);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_L1, OnL1Pressed);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_R1, OnR1Pressed);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "PartCostumes", EInputKeyType.EGamepadUI_L1, OnL1Pressed);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "PartCostumes", EInputKeyType.EGamepadUI_R1, OnR1Pressed);
		string[] tipAreaNames = m_tipAreaNames;
		foreach (string areaName in tipAreaNames)
		{
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, areaName, EInputKeyType.EGamepadUI_L2_Down, OnL2Decrease);
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, areaName, EInputKeyType.EGamepadUI_L2_Up, OnL2Decrease);
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, areaName, EInputKeyType.EGamepadUI_R2_Down, OnR2Decrease);
			UIPageAreaStateMachine.instance.RemoveKeyListener(name, areaName, EInputKeyType.EGamepadUI_R2_Up, OnR2Decrease);
		}
		LGridView clothList = m_clothList;
		clothList.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(clothList.refreshCellsFinish, new RefreshCellsFinish(OnClothListRefreshFinish));
		LGridView clothListLong = m_clothListLong;
		clothListLong.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(clothListLong.refreshCellsFinish, new RefreshCellsFinish(OnClothListLongRefreshFinish));
		ReleaseTimeline();
		base.OnClose();
		if (options is PageCustomClothesParams { onClose: { } onClose })
		{
			onClose();
		}
	}

	private void Init()
	{
		UISceneManager.SetSceneVisible(UISceneManager.ESceneVisibleState.Hidden);
		InitTabList();
		SaveClothesSnapshot();
		ResetActorTransform();
		InitOutlineHelper();
		if (options is PageCustomClothesParams { isPreviewMode: false, clothingId: >0 } && m_curData != null)
		{
			UpdateAvatar(m_curData);
			UpdateListState();
			RefreshClothList();
			if (m_curTab == 1)
			{
				m_contextService?.ReloadActor();
				ResetActorTransform();
			}
		}
		else if (m_curData != null)
		{
			UpdateAvatar(m_curData);
		}
		RefreshMagica();
		m_wait.WaitOver();
		UIManager.CloseCutin();
	}

	private void InitOutlineHelper()
	{
		GameObject timelineRoot = m_contextService?.GetTimelineRoot();
		m_outlineHelper = new ClothesOutlineHelper();
		m_outlineHelper.Init(timelineRoot);
		m_contextService?.RemoveOnWeaponLoaded(OnWeaponLoadedForOutlineAndFx);
		m_contextService?.AddOnWeaponLoaded(OnWeaponLoadedForOutlineAndFx);
	}

	private void RefreshAvatarFromPlayerData(AvatarData wardrobeData = null)
	{
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController == null)
		{
			return;
		}
		int sex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
		bool flag = sex == 1;
		if (m_isMale == flag)
		{
			AvatarData avatarData = wardrobeData ?? GameUtil.GetPlayerModData(sex);
			if (avatarData == null)
			{
				return;
			}
			avatarController.AvatarData.CopyPartInfoFrom(avatarData);
			m_contextService?.ReloadActor(() =>
			{
				ResetActorTransform();
				OnWeaponModeChange(m_isWeaponMode);
				if (m_curData != null)
				{
					m_outlineHelper?.ApplyOutline((ClothesControl.EClothesRegion)m_curTab, m_curData.clothingId);
					if (m_curData.colorPresetIndex != -1)
					{
						SetClothesCustomColor(m_curData.clothingId, m_curData.colorPresetIndex);
					}
				}
				RefreshMagica();
			});
			return;
		}
		m_isMale = flag;
		m_goHideAll.Value = true;
		string scenePath = ((m_curBgId > 0) ? TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(m_curBgId).sceneResource : null);
		ResetCustomParams();
		RemoveModule<CustomClothesTimeline>();
		m_contextService = AddModule<CustomClothesTimeline>(this);
		m_contextService.Init(() =>
		{
			m_clothDataDict.Clear();
			int curTab = m_curTab;
			m_curTab = -1;
			EnsureClothList(curTab, selectEquipped: true);
			SwitchTab(curTab);
			RefreshMagica();
			ResetActorTransform();
			OnWeaponModeChange(m_isWeaponMode);
			InitOutlineHelper();
			if (m_curData != null)
			{
				m_outlineHelper?.ApplyOutline((ClothesControl.EClothesRegion)m_curTab, m_curData.clothingId);
			}
			SaveClothesSnapshot();
			m_goHideAll.Value = false;
			UIManager.CloseCutin();
		}, scenePath, m_curTab);
	}

	private int GetInitialTimelineTab()
	{
		if (options is PageCustomClothesParams { clothingId: >0 } pageCustomClothesParams)
		{
			return TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(pageCustomClothesParams.clothingId).typeId;
		}
		return 1;
	}

	private void InitTabList()
	{
		int num = 0;
		foreach (KeyValuePair<int, TDClothingTab> item in TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance())
		{
			Transform child = m_tabList.GetChild(num);
			if (child != null)
			{
				GameObject go = UnityEngine.Object.Instantiate(m_cellTab.gameObject, child);
				m_TabTableComp.Spawn(go, num).SetData(item.Key);
			}
			num++;
		}
		int typeId = ((!(options is PageCustomClothesParams pageCustomClothesParams)) ? TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().First().Value.typeId : TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(pageCustomClothesParams.clothingId).typeId);
		SwitchTab(typeId);
	}

	private void UpdateTabSelected(int typeId)
	{
		for (int i = 0; i < TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().count; i++)
		{
			if (m_TabTableComp.TryGetCell(i, out var cell))
			{
				cell.UpdateSelected(typeId);
			}
		}
	}

	public void SwitchTab(int typeId)
	{
		if (m_curTab != typeId && (m_contextService == null || !m_contextService.IsTransition()))
		{
			EndActorPosTransition();
			Vector3 fromPos = ((m_actorTransform != null) ? m_actorTransform.localPosition : Vector3.zero);
			m_outlineHelper?.ClearOutline();
			m_curTab = typeId;
			m_txtTitle.Value = TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetData(typeId).name.ToString();
			SwitchCurList(typeId);
			UpdateTabSelected(typeId);
			EnsureClothList(typeId);
			List<CellClothesItemParams> list = m_clothDataDict.get_Item(typeId);
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i).appearAnimIndex = i;
			}
			RefreshClothList();
			RefreshClickedCloth();
			RefreshWeaponBtn(typeId);
			m_contextService?.SwitchTab(typeId);
			BeginActorPosTransition(fromPos);
			if (m_curData != null)
			{
				m_outlineHelper?.ApplyOutline((ClothesControl.EClothesRegion)m_curTab, m_curData.clothingId);
			}
		}
	}

	public void HoverTab(int typeId)
	{
		if (m_curTab != typeId)
		{
			AudioManager.Play("Play_SFX_System_UI_Dressing_Glance_L3");
		}
	}

	private void OnL1Pressed(bool isPress)
	{
		if (TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().count > 0)
		{
			TDClothingTab value = TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().First().Value;
			if (m_curTab != value.typeId)
			{
				ClickCellTabItem(m_curTab - 1);
			}
		}
	}

	private void OnR1Pressed(bool isPress)
	{
		if (TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().count > 0)
		{
			TDClothingTab value = TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().Last().Value;
			if (m_curTab != value.typeId)
			{
				ClickCellTabItem(m_curTab + 1);
			}
		}
	}

	private void ClickCellTabItem(int typeId)
	{
		for (int i = 0; i < TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().count; i++)
		{
			if (m_TabTableComp.TryGetCell(i, out var cell))
			{
				cell.TryClickBtn(typeId);
			}
		}
	}

	private void OnL2Decrease(bool isPress)
	{
		if (!(m_silkSlider == null))
		{
			m_silkSlider.SetAutoDeltaValue(isPress ? (-1f) : 0f);
		}
	}

	private void OnR2Decrease(bool isPress)
	{
		if (!(m_silkSlider == null))
		{
			m_silkSlider.SetAutoDeltaValue(isPress ? 1f : 0f);
		}
	}

	private void FixMobileActorPos(bool moveLeft)
	{
		m_isMoveLeft = moveLeft;
		if (AppConfigManager.IsMobilePlatformForUI && m_actorTransform != null && !m_isActorPosTransitioning)
		{
			m_actorTransform.localPosition = GetMobileActorPos(moveLeft);
		}
	}

	private Vector3 GetMobileActorPos(bool moveLeft)
	{
		if (!moveLeft)
		{
			return Vector3.zero;
		}
		return new Vector3(0.5f, 0f, 0f);
	}

	private void BeginActorPosTransition(Vector3 fromPos)
	{
		if (AppConfigManager.IsMobilePlatformForUI && !(m_actorTransform == null) && m_contextService != null && m_contextService.IsTransition())
		{
			m_actorPosTransitionFrom = fromPos;
			m_isActorPosTransitioning = true;
			m_actorTransform.localPosition = fromPos;
			CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdatedForActorPos);
		}
	}

	private void EndActorPosTransition()
	{
		if (m_isActorPosTransitioning && m_actorTransform != null)
		{
			m_actorTransform.localPosition = GetMobileActorPos(m_isMoveLeft);
		}
		m_isActorPosTransitioning = false;
		CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdatedForActorPos);
	}

	private void OnCameraUpdatedForActorPos(CinemachineBrain brain)
	{
		UpdateActorPosTransition();
	}

	private void UpdateActorPosTransition()
	{
		if (!m_isActorPosTransitioning)
		{
			return;
		}
		if (m_actorTransform == null || m_contextService == null)
		{
			EndActorPosTransition();
			return;
		}
		Vector3 mobileActorPos = GetMobileActorPos(m_isMoveLeft);
		PlayableDirector playableDirector = (m_contextService.IsTransition() ? m_contextService.GetActivePlayableDirector() : null);
		if (playableDirector == null || playableDirector.duration <= 0.0)
		{
			EndActorPosTransition();
			m_actorTransform.localPosition = mobileActorPos;
		}
		else
		{
			float cameraTransitionProgress = m_contextService.GetCameraTransitionProgress(playableDirector);
			m_actorTransform.localPosition = Vector3.Lerp(m_actorPosTransitionFrom, mobileActorPos, cameraTransitionProgress);
		}
	}

	private void SwitchCurList(int typeId)
	{
		if (m_tabConfig.get_Item(typeId).isLongItem)
		{
			m_clothListLong.gameObject.SetActive(value: true);
			m_clothList.gameObject.SetActive(value: false);
			m_curClothList = m_clothListLong;
		}
		else
		{
			m_clothListLong.gameObject.SetActive(value: false);
			m_clothList.gameObject.SetActive(value: true);
			m_curClothList = m_clothList;
		}
	}

	private void RefreshClickedCloth()
	{
		CellClothesItemParams cellClothesItemParams = null;
		foreach (CellClothesItemParams item in m_clothDataDict.get_Item(m_curTab))
		{
			if (item.isClicked)
			{
				cellClothesItemParams = item;
				break;
			}
		}
		m_curData = cellClothesItemParams;
		RefreshClothDetail(cellClothesItemParams);
		RefreshColorPopWindow(cellClothesItemParams);
		UpdateWeapon(cellClothesItemParams);
	}

	private void RefreshWeaponBtn(int typeId)
	{
		bool flag = typeId == 5;
		m_goWeaponMode.Value = flag;
		ResetActorTransform();
		if (!flag)
		{
			m_toggleWeapon.Value = false;
			OnWeaponModeChange(isWeaponMode: false);
		}
	}

	private void EnsureClothList(int typeId, bool selectEquipped = false)
	{
		if (m_clothDataDict == null)
		{
			m_clothDataDict = new Dictionary<int, List<CellClothesItemParams>>();
		}
		if (m_clothDataDict.TryGetValue(typeId, out var value))
		{
			return;
		}
		int sex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
		m_isMale = sex == 1;
		value = new List<CellClothesItemParams>();
		m_clothDataDict.Add(typeId, value);
		foreach (TDClothingItem item in TDClothingItemTable.GetClothItemsByType(typeId))
		{
			bool isShowInAvatar = GetIsShowInAvatar(typeId, item.id);
			CellClothesItemParams cellClothesItemParams = new CellClothesItemParams
			{
				clothingId = item.id,
				typeId = item.typeId,
				clothingName = (m_isMale ? item.nameM.ToString() : item.nameF.ToString()),
				iconPath = (m_isMale ? item.previewM.SafeGetDataSlient(0) : item.previewF.SafeGetDataSlient(0)),
				description = (m_isMale ? item.funcDescM.ToString() : item.funcDescF.ToString()),
				detail = (m_isMale ? item.descM.ToString() : item.descF.ToString()),
				isClicked = false,
				isSelected = isShowInAvatar,
				isEquipped = isShowInAvatar,
				isUnlocked = GetIsUnlocked(item.id),
				order = item.order,
				color = (m_isMale ? item.maleColor : item.femaleColor),
				way = item.GetWayList().SafeGetDataSlient(0, 0),
				wayDesc = item.GetWayDescList().SafeGetDataSlient(0).ToString()
			};
			cellClothesItemParams.colorIndex = GetColorIndexByAvatar(item.id, cellClothesItemParams.color);
			cellClothesItemParams.colorPresetIndex = GetPresetIndexByAvatar(item.id);
			cellClothesItemParams.stockingIndex = GetStockingIndexByAvatar(item.id);
			value.Add(cellClothesItemParams);
		}
		value.Sort(ComparisonClothesItem);
		if (!selectEquipped && options is PageCustomClothesParams pageCustomClothesParams)
		{
			{
				foreach (CellClothesItemParams item2 in m_clothDataDict.get_Item(typeId))
				{
					if (item2.clothingId == pageCustomClothesParams.clothingId)
					{
						item2.isClicked = true;
						break;
					}
				}
				return;
			}
		}
		foreach (CellClothesItemParams item3 in m_clothDataDict.get_Item(typeId))
		{
			if (item3.isEquipped)
			{
				item3.isClicked = true;
				break;
			}
		}
	}

	private void RefreshClothList()
	{
		List<CellClothesItemParams> list = m_clothDataDict.get_Item(m_curTab);
		if (list.Count > 0)
		{
			m_goEmptyList.Value = false;
			m_curClothList.gameObject.SetActive(value: true);
			m_curClothList.totalCount = list.Count;
			m_curClothList.ReloadData();
		}
		else
		{
			m_goEmptyList.Value = true;
			m_curClothList.gameObject.SetActive(value: false);
		}
	}

	private int ComparisonClothesItem(CellClothesItemParams x, CellClothesItemParams y)
	{
		if (x.isEquipped && !y.isEquipped)
		{
			return -1;
		}
		if (!x.isEquipped && y.isEquipped)
		{
			return 1;
		}
		int num = x.order.CompareTo(y.order);
		if (num != 0)
		{
			return num;
		}
		return x.clothingId.CompareTo(y.clothingId);
	}

	private void OnClothingCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellClothesItem cellClothesItem = m_ClothTableComp.Spawn(cell.gameObject, cell.id);
		CellClothesItemParams data = m_clothDataDict.get_Item(m_curTab).get_Item(cell.id);
		cellClothesItem.SetData(data);
	}

	private void OnClothListRefreshFinish()
	{
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "PartCostumes", isReplace: true);
		if ((bool)navigationBinding)
		{
			navigationBinding.ResetCurrentArea();
		}
	}

	private void OnClothListLongRefreshFinish()
	{
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: true);
		if ((bool)navigationBinding)
		{
			navigationBinding.ResetCurrentArea();
		}
	}

	public void OnClothesItemClick(CellClothesItemParams clothesData)
	{
		if (m_tabConfig.get_Item(m_curTab).selectionMode == SelectionMode.Single && m_curData == clothesData)
		{
			return;
		}
		m_curData = clothesData;
		UpdateClicked(clothesData.clothingId);
		UpdateAvatar(clothesData);
		UpdateWeapon(clothesData);
		UpdateListState();
		RefreshVisibleClothCells();
		RefreshClothDetail(clothesData);
		RefreshClickedCloth();
		m_outlineHelper?.ApplyOutline((ClothesControl.EClothesRegion)m_curTab, clothesData.clothingId);
		if (m_curTab == 1)
		{
			m_contextService?.ReloadActor(() =>
			{
				PlayClothFx();
				RefreshMagica();
			});
			ResetActorTransform();
		}
		else if (m_curTab == 5 && m_isWeaponMode)
		{
			ResetActorTransform();
			SetupWeaponMode();
		}
		if (m_curTab != 1)
		{
			RefreshMagica();
		}
	}

	private void UpdateClicked(int clothingId)
	{
		foreach (CellClothesItemParams item in m_clothDataDict.get_Item(m_curTab))
		{
			item.isClicked = item.clothingId == clothingId;
		}
	}

	private void UpdateAvatar(CellClothesItemParams clothesData)
	{
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController == null)
		{
			return;
		}
		bool flag = !avatarController.AvatarData.ClothesDict.TryGetValue(m_curTab, out var value) || !value.Contains(clothesData.clothingId);
		if (avatarController.AvatarData.ClothesDict.TryGetValue(m_curTab, out value) && value.Contains(clothesData.clothingId))
		{
			if (m_tabConfig.get_Item(m_curTab).selectionMode == SelectionMode.Mutiple)
			{
				MyPlayerHelper.RemoveClothByAvatarCtrl(avatarController, clothesData.clothingId);
			}
		}
		else
		{
			MyPlayerHelper.SetClothByAvatarCtrl(avatarController, clothesData.clothingId);
		}
		SetClothesCustomColor(clothesData.clothingId, m_curData.colorPresetIndex);
		if (flag && m_curTab != 1 && m_curTab != 5)
		{
			PlayDecorateFx(clothesData.clothingId);
		}
		RefreshClothesDirty();
	}

	private void UpdateWeapon(CellClothesItemParams clothesData)
	{
		if (m_curTab == 5)
		{
			PlayWeaponFx();
			m_contextService.SwitchWeapon(clothesData.clothingId);
		}
	}

	private void ReapplyClothesFromUI(AvatarController avatarCtrl)
	{
		if (m_clothDataDict == null)
		{
			return;
		}
		foreach (List<CellClothesItemParams> value in m_clothDataDict.Values)
		{
			foreach (CellClothesItemParams item in value)
			{
				if (item.isSelected)
				{
					MyPlayerHelper.SetClothByAvatarCtrl(avatarCtrl, item.clothingId);
				}
				if (item.color != null && item.colorIndex >= 0 && item.colorIndex < item.color.Count)
				{
					int colorId = item.color.get_Item(item.colorIndex);
					MyPlayerHelper.SetClothColorByAvatarCtrl(avatarCtrl, item.clothingId, colorId);
				}
			}
		}
	}

	private void UpdateListState()
	{
		foreach (CellClothesItemParams item in m_clothDataDict.get_Item(m_curTab))
		{
			item.isSelected = GetIsShowInAvatar(m_curTab, item.clothingId);
		}
	}

	private void RefreshVisibleClothCells()
	{
		List<CellClothesItemParams> list = m_clothDataDict.get_Item(m_curTab);
		for (int i = 0; i < list.Count; i++)
		{
			if (m_ClothTableComp.TryGetCell(i, out var cell))
			{
				cell.SetData(list.get_Item(i));
			}
		}
	}

	private bool GetIsShowInAvatar(int typeId, int clothingId)
	{
		bool result = false;
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController != null && avatarController.AvatarData.ClothesDict.TryGetValue(typeId, out var value) && value.Contains(clothingId))
		{
			result = true;
		}
		return result;
	}

	private int GetColorIndexByAvatar(int clothingId, List<int> colors)
	{
		int result = 0;
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController != null && avatarController.AvatarData.ClothesColorFormula.TryGetValue(clothingId, out var value))
		{
			if (value.Count <= 0)
			{
				return result;
			}
			int num = value.get_Item(0);
			if (colors == null)
			{
				return result;
			}
			for (int i = 0; i < colors.Count; i++)
			{
				if (colors.get_Item(i) == num)
				{
					return i;
				}
			}
		}
		return result;
	}

	private int GetPresetIndexByAvatar(int clothingId)
	{
		int result = -1;
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController != null && avatarController.AvatarData.Clothes2PresetId.TryGetValue(clothingId, out var value))
		{
			result = value;
		}
		return result;
	}

	private int GetStockingIndexByAvatar(int clothingId)
	{
		int result = 0;
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController != null)
		{
			ClothesControl.SStockingInfo silkValue = avatarController.AvatarData.GetSilkValue(clothingId);
			TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothingId);
			if (data != null && data.stocks && data.stockingRecommendIds.Contains(silkValue.configId))
			{
				result = data.stockingRecommendIds.IndexOf(silkValue.configId);
			}
		}
		return result;
	}

	private bool GetIsUnlocked(int clothingId)
	{
		return AzurWorld.playerMgr.myPlayerData.unlockedClothes.Contains(clothingId);
	}

	private void OnClothesOwnershipSync(int errorCode, object msgData)
	{
		if (errorCode == 0 && msgData is SCClothesInfo)
		{
			RefreshUnlockState();
		}
	}

	private void RefreshUnlockState()
	{
		if (m_clothDataDict == null)
		{
			return;
		}
		bool flag = false;
		foreach (List<CellClothesItemParams> value in m_clothDataDict.Values)
		{
			foreach (CellClothesItemParams item in value)
			{
				bool isUnlocked = GetIsUnlocked(item.clothingId);
				if (item.isUnlocked != isUnlocked)
				{
					item.isUnlocked = isUnlocked;
					flag = true;
				}
			}
		}
		if (flag)
		{
			RefreshVisibleClothCells();
			RefreshClothDetail(m_curData);
		}
	}

	private void RefreshColorPopWindow(CellClothesItemParams data)
	{
		m_goColor.Value = false;
		FixMobileActorPos(moveLeft: false);
		if (m_curData != null && m_curData.isUnlocked && m_curTab == 1)
		{
			RefreshColor(data);
			RefreshCustomColorList();
			RefreshStockingList();
		}
	}

	private void RefreshColor(CellClothesItemParams data)
	{
		if (data == null || data.color == null || data.color.Count == 0)
		{
			m_colorList.totalCount = 0;
			m_colorList.ReloadData();
			if (m_colorListLayoutElement != null)
			{
				m_colorListLayoutElement.preferredHeight = -1f;
			}
		}
		else
		{
			m_goColor.Value = true;
			FixMobileActorPos(moveLeft: true);
			m_colorList.totalCount = data.color.Count;
			m_colorList.ReloadData();
			RefreshColorListPreferredHeight(data.color.Count);
		}
	}

	private void RefreshSilkSlider(int clothId)
	{
		ClothesControl.SStockingInfo silkValue = m_contextService.AvatarCtrl.AvatarData.GetSilkValue(clothId);
		float num = Mathf.InverseLerp(AvatarManager.GetLowerBound(), AvatarManager.GetUpperBound(), AvatarManager.SilkIntToFloat(silkValue.value));
		m_silkSlider.SetValueWithoutNotify(num * 100f);
		m_silderFillAmount.Value = num;
	}

	private void RefreshColorListPreferredHeight(int totalCount)
	{
		if (m_recommendGridLayout == null || m_colorListLayoutElement == null)
		{
			return;
		}
		int constraintCount = m_recommendGridLayout.constraintCount;
		if (constraintCount > 0 && totalCount > 0)
		{
			int num = Mathf.CeilToInt((float)totalCount / (float)constraintCount);
			int num2 = Mathf.Min(num, 3);
			float y = m_recommendGridLayout.cellSize.y;
			float y2 = m_recommendGridLayout.spacing.y;
			RectOffset rectOffset = m_recommendGridLayout.padding ?? new RectOffset();
			int num3 = 80;
			if (num > 3)
			{
				m_colorListLayoutElement.preferredHeight = y * (float)num2 + y2 * (float)(num2 - 1) + (float)rectOffset.top + (float)rectOffset.bottom + (float)num3;
			}
			else
			{
				m_colorListLayoutElement.preferredHeight = y * (float)num2 + y2 * (float)(num2 - 1) + (float)rectOffset.top + (float)rectOffset.bottom;
			}
		}
	}

	private void OnColorCellAdd(GameObject go, int index, bool isAnim)
	{
		CellColorItem cellColorItem = m_ColorTableComp.Spawn(go, index);
		List<int> list = m_curData?.color;
		if (list != null && list.Count > index)
		{
			cellColorItem.SetData(list.get_Item(index), index);
			cellColorItem.SetSelected(index == m_curData.colorIndex && m_curData.colorPresetIndex == -1);
			if (index == m_curData.colorIndex && m_curData.colorPresetIndex == -1)
			{
				OnClickColorItem(index);
			}
		}
	}

	public void OnClickColorItem(int colorIndex)
	{
		m_curData.colorIndex = colorIndex;
		foreach (CellColorItem item in m_ColorTableComp)
		{
			if (!item.IsStocking)
			{
				item.SetSelected(item.index == colorIndex && !item.IsCustomPreset);
			}
		}
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController != null)
		{
			int colorId = m_curData.color.get_Item(m_curData.colorIndex);
			MyPlayerHelper.SetClothColorByAvatarCtrl(avatarController, m_curData.clothingId, colorId);
			m_curData.colorPresetIndex = -1;
			m_contextService.AvatarCtrl?.AvatarData.SetPresetIdByClothId(m_curData.clothingId, -1);
			RefreshClothesDirty();
		}
	}

	public void OnSilkValueChanged(float value)
	{
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController != null && m_curData != null)
		{
			if (Time.unscaledTime - m_lastSlideAudioTime >= 0.1f)
			{
				m_lastSlideAudioTime = Time.unscaledTime;
				GameAudioManager.PlaySound("Play_SFX_System_UI_General_Slide_L1");
			}
			m_silderFillAmount.Value = value / 100f;
			int silkValue = AvatarManager.SilkFloatToInt(Mathf.Lerp(AvatarManager.GetLowerBound(), AvatarManager.GetUpperBound(), value / 100f));
			int num = 0;
			if (m_stockingIdList.Count > m_curData.stockingIndex && m_curData.stockingIndex >= 0)
			{
				num = m_stockingIdList.get_Item(m_curData.stockingIndex);
				MyPlayerHelper.SetSilkValueByAvatarCtrl(avatarController, m_curData.clothingId, num, silkValue);
				RefreshClothesDirty();
			}
		}
	}

	private void RefreshCustomColorList()
	{
		m_goColor.Value = true;
		FixMobileActorPos(moveLeft: true);
		int sex = (m_isMale ? 1 : 2);
		if (m_curData == null)
		{
			return;
		}
		int clothingId = m_curData.clothingId;
		m_customColorPresetDict = new Dictionary<int, PresetClothColorData>();
		IReadOnlyDictionary<int, PresetClothColorData> presetClothesInfosBySex = StoreManager.GetStore<ModStore>().GetPresetClothesInfosBySex(sex, clothingId);
		if (presetClothesInfosBySex != null)
		{
			foreach (KeyValuePair<int, PresetClothColorData> item in presetClothesInfosBySex)
			{
				m_customColorPresetDict.set_Item(item.Key, item.Value);
			}
		}
		m_customColorList.totalCount = 3;
		m_customColorList.ReloadData();
	}

	private void OnCustomColorCellAdd(GameObject go, int index, bool isAnim)
	{
		CellColorItem cellColorItem = m_ColorTableComp.Spawn(go, index + RecommenColorBuffer);
		int num = index + 1;
		if (m_customColorPresetDict != null && m_customColorPresetDict.TryGetValue(num, out var value))
		{
			List<string> presetColorStrs = ModStore.GetPresetColorStrs(m_curData.clothingId, value);
			cellColorItem.SetDataByColors(presetColorStrs, num, isCustomPreset: true);
		}
		else
		{
			cellColorItem.SetEmpty(num);
		}
		if (m_curData != null)
		{
			cellColorItem.SetSelected(m_curData.colorPresetIndex == num);
		}
	}

	public void OnClickCustomColorItem(int presetKey)
	{
		foreach (CellColorItem item in m_ColorTableComp)
		{
			if (!item.IsStocking)
			{
				item.SetSelected(item.index == presetKey && item.IsCustomPreset);
			}
		}
		if (m_customColorPresetDict == null || !m_customColorPresetDict.ContainsKey(presetKey))
		{
			OnClickColorPalette();
			return;
		}
		m_curData.colorPresetIndex = presetKey;
		m_contextService.AvatarCtrl?.AvatarData.SetPresetIdByClothId(m_curData.clothingId, presetKey);
		SetClothesCustomColor(m_curData.clothingId, presetKey);
	}

	private void SetClothesCustomColor(int clothId, int presetKey)
	{
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController == null || !m_customColorPresetDict.ContainsKey(presetKey))
		{
			return;
		}
		PresetClothColorData presetClothColorData = m_customColorPresetDict.get_Item(presetKey);
		if (presetClothColorData.clothId == clothId && presetClothColorData.colors != null && presetClothColorData.colors.Count > 0)
		{
			avatarController.SetClothAllChannelColors(clothId, presetClothColorData.colors.Select(((uint index, uint colorId) val) => AvatarManager.ColorIntToString((int)val.colorId)).ToList());
			avatarController.AvatarData.SetClothColorFormulaId(clothId, -1);
			RefreshClothesDirty();
		}
	}

	private void OnClickColorPalette()
	{
		FixMobileActorPos(moveLeft: false);
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: true);
		m_board.gameObject.SetActive(value: false);
		m_moduleCustomRegionColorTrans.gameObject.SetActive(value: true);
		SwitchTopBarTitle(isCustom: true);
		AudioManager.Play("Play_SFX_System_UI_General_Frame_Open");
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "ColorPick", isReplace: true);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		int num = (m_isMale ? MaleclothRegionTabBase : FemaleclothRegionTabBase);
		if (m_curData != null && m_customColorPresetDict != null && m_customColorPresetDict.TryGetValue(m_curData.colorPresetIndex, out var value))
		{
			if (value.colors != null && value.colors.Count > 0)
			{
				foreach (var color in value.colors)
				{
					list.Add(AvatarManager.ColorIntToString((int)color.colorId));
					list2.Add(TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetData(num + (int)color.index + 1).name.ToString());
				}
			}
		}
		else
		{
			AvatarController avatarController = m_contextService?.AvatarCtrl;
			if (avatarController != null)
			{
				List<int> value3;
				if (avatarController.AvatarData.ClothesColorPair.TryGetValue(m_curData.clothingId, out var value2) && value2.Count > 0)
				{
					foreach (ColorPair item in value2)
					{
						list.Add(AvatarManager.ColorIntToString((int)item.colorId));
						list2.Add(TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetData(num + (int)item.index + 1).name.ToString());
					}
				}
				else if (avatarController.AvatarData.ClothesColorFormula.TryGetValue(m_curData.clothingId, out value3) && value3.Count > 0)
				{
					TDColorFormula data = TDBaseTable<TDColorFormulaTable, TDColorFormula, int>.GetData(value3.get_Item(0));
					if (data != null)
					{
						if (!string.IsNullOrEmpty(data.color1))
						{
							list.Add(data.color1);
							list2.Add(TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetData(num + list.Count).name.ToString());
						}
						if (!string.IsNullOrEmpty(data.color2))
						{
							list.Add(data.color2);
							list2.Add(TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetData(num + list.Count).name.ToString());
						}
						if (!string.IsNullOrEmpty(data.color3))
						{
							list.Add(data.color3);
							list2.Add(TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetData(num + list.Count).name.ToString());
						}
						if (!string.IsNullOrEmpty(data.color4))
						{
							list.Add(data.color4);
							list2.Add(TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetData(num + list.Count).name.ToString());
						}
					}
				}
				else
				{
					TDClothingItem data2 = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(m_curData.clothingId);
					if (data2 != null)
					{
						List<int> list3 = (m_isMale ? data2.maleColor : data2.femaleColor);
						if (list3.Count > 0)
						{
							List<string> presetColors = TDColorFormulaTable.GetPresetColors(list3.get_Item(0));
							for (int i = 0; i < presetColors.Count; i++)
							{
								list.Add(presetColors.get_Item(i));
								list2.Add(TDBaseTable<TDWardrobeTabSecondTable, TDWardrobeTabSecond, int>.GetData(num + i + 1).name.ToString());
							}
						}
					}
				}
			}
		}
		if (list.Count == 0)
		{
			int num2 = (m_isMale ? 4 : 3);
			for (int j = 0; j < num2; j++)
			{
				list.Add("#FFFFFF");
				list2.Add(TDWordsTable.Get("customclothes_channel", j + 1));
			}
		}
		m_presetColorSnapshot = new List<string>(list);
		m_editingChannelColors = new List<string>(list);
		ModuleCustomRegionColorOptions colorSettings = new ModuleCustomRegionColorOptions(list, list2, 0, OnPresetColorChanged, OnPresetColorSave, OnPresetColorCancel);
		m_moduleCustomRegionColor.SetColorSettings(colorSettings);
	}

	private void OnPresetColorChanged(int regionIndex, string colorStr)
	{
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController != null && m_curData != null)
		{
			colorStr = "#" + colorStr;
			if (m_editingChannelColors != null && regionIndex < m_editingChannelColors.Count)
			{
				m_editingChannelColors.set_Item(regionIndex, colorStr);
			}
			avatarController.SetClothAllChannelColors(m_curData.clothingId, m_editingChannelColors);
			RefreshClothesDirty();
		}
	}

	private void OnPresetColorSave()
	{
		PageClothesPresetSaveParams pageClothesPresetSaveParams = ClassManager.Get<PageClothesPresetSaveParams>();
		pageClothesPresetSaveParams.editingChannelColors = new List<string>(m_editingChannelColors);
		pageClothesPresetSaveParams.presetDict = ((m_customColorPresetDict != null) ? new Dictionary<int, PresetClothColorData>(m_customColorPresetDict) : null);
		pageClothesPresetSaveParams.clothId = m_curData.clothingId;
		pageClothesPresetSaveParams.isMale = m_isMale;
		pageClothesPresetSaveParams.onConfirm = OnPresetSaveConfirmed;
		UIManager.Open("pageClothesPresetSave", pageClothesPresetSaveParams);
	}

	private void OnPresetSaveConfirmed(int selectedPresetId)
	{
		ClothesInfo clothesInfo = ProtoFactory.Get<ClothesInfo>();
		clothesInfo.sex = (m_isMale ? 1u : 2u);
		clothesInfo.present = (uint)selectedPresetId;
		if (m_editingChannelColors != null && m_curData != null)
		{
			PartInfo partInfo = ProtoFactory.Get<PartInfo>();
			partInfo.type = 1u;
			partInfo.id = (uint)m_curData.clothingId;
			for (int i = 0; i < m_editingChannelColors.Count; i++)
			{
				ColorPair colorPair = ProtoFactory.Get<ColorPair>();
				colorPair.index = (uint)i;
				colorPair.colorId = (uint)AvatarManager.ColorStringToInt(m_editingChannelColors.get_Item(i));
				partInfo.colors.Add(colorPair);
			}
			clothesInfo.parts.Add(partInfo);
			clothesInfo.clothesid = (uint)m_curData.clothingId;
		}
		StoreManager.GetStore<ModStore>().ReqUploadPresetClothesInfo(clothesInfo, (int errCode) =>
		{
			if (errCode == 0)
			{
				if (m_curData != null)
				{
					m_curData.colorPresetIndex = selectedPresetId;
					m_contextService.AvatarCtrl?.AvatarData.SetPresetIdByClothId(m_curData.clothingId, selectedPresetId);
				}
				RefreshCustomColorList();
			}
		});
		m_moduleCustomRegionColorTrans.gameObject.SetActive(value: false);
		SwitchTopBarTitle(isCustom: false);
		m_board.gameObject.SetActive(value: true);
		RestorePageAreaFromColorPick();
	}

	private void OnPresetColorCancel()
	{
		if (CheckIsCutomColorChanged())
		{
			ShowCommonTips("ui_notice_avatar_quit_custom", () =>
			{
				BackCustom();
			}, null, "ui_wardrobe_custom_exit_text", null, isCustom: true);
		}
		else
		{
			BackCustom();
		}
	}

	private void BackCustom()
	{
		FixMobileActorPos(moveLeft: true);
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController != null && m_presetColorSnapshot != null && m_curData != null)
		{
			avatarController.SetClothAllChannelColors(m_curData.clothingId, m_presetColorSnapshot);
			RefreshClothesDirty();
		}
		m_moduleCustomRegionColorTrans.gameObject.SetActive(value: false);
		AudioManager.Play("Play_SFX_System_UI_General_Frame_Close");
		SwitchTopBarTitle(isCustom: false);
		m_board.gameObject.SetActive(value: true);
		RefreshColorPopWindow(m_curData);
		RestorePageAreaFromColorPick();
	}

	private bool CheckIsCutomColorChanged()
	{
		if (m_editingChannelColors.Count == m_presetColorSnapshot.Count)
		{
			for (int i = 0; i < m_presetColorSnapshot.Count; i++)
			{
				if (m_editingChannelColors.get_Item(i) != m_presetColorSnapshot.get_Item(i))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void RestorePageAreaFromColorPick()
	{
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: true);
		if ((bool)navigationBinding)
		{
			navigationBinding.ResetCurrentArea();
		}
	}

	private void SwitchTopBarTitle(bool isCustom)
	{
		IntegrateModule_TopBar topBarModule = AzurWorld.IntegrateMgr.TopBarModule;
		if (isCustom)
		{
			topBarModule.SetTopBarBackName(TDWordsTable.GetData("ui_wardrobe_custom_title").words.value);
			return;
		}
		TopBarData topBarConfigData = topBarModule.GetTopBarConfigData("pageCustomClothes");
		if (topBarConfigData != null && topBarConfigData.BackName != null)
		{
			topBarModule.SetTopBarBackName(topBarConfigData.BackName.value);
		}
	}

	private List<ColorPair> GetPresetColorPairList(int sex, int clothId, int presetId)
	{
		List<ColorPair> list = new List<ColorPair>();
		IReadOnlyDictionary<int, PresetClothColorData> presetClothesInfosBySex = StoreManager.GetStore<ModStore>().GetPresetClothesInfosBySex(sex, clothId);
		if (presetClothesInfosBySex.ContainsKey(presetId))
		{
			PresetClothColorData presetClothColorData = presetClothesInfosBySex.get_Item(presetId);
			if (presetClothColorData.clothId == clothId && presetClothColorData.colors != null)
			{
				foreach (var color in presetClothColorData.colors)
				{
					ColorPair colorPair = new ColorPair();
					(colorPair.index, colorPair.colorId) = color;
					list.Add(colorPair);
				}
			}
		}
		return list;
	}

	private void ResetCustomParams()
	{
		if (m_curData != null)
		{
			m_curData.colorPresetIndex = -1;
		}
		m_presetColorSnapshot?.Clear();
		m_editingChannelColors?.Clear();
	}

	private void RefreshStockingList()
	{
		if (!m_isMale && m_curData != null)
		{
			bool stocks = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(m_curData.clothingId).stocks;
			m_goSilk.Value = stocks;
			if (stocks)
			{
				EnsureStockingList();
				RefreshSilkSlider(m_curData.clothingId);
				if (m_stockingIdList.Count > 0)
				{
					m_goColor.Value = true;
					FixMobileActorPos(moveLeft: true);
					m_stockingList.totalCount = m_stockingIdList.Count;
					m_stockingList.ReloadData();
					m_goStock.Value = true;
					return;
				}
			}
		}
		m_goStock.Value = false;
		m_goSilk.Value = false;
	}

	private void EnsureStockingList()
	{
		m_stockingIdList = new List<int>();
		if (!m_isMale && m_curData != null)
		{
			TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(m_curData.clothingId);
			if (data.stocks && data.stockingRecommendIds.Count > 0)
			{
				m_stockingIdList.AddRange(data.stockingRecommendIds);
			}
		}
	}

	private void OnAddStockItem(GameObject go, int index, bool isAnim)
	{
		CellColorItem cellColorItem = m_ColorTableComp.Spawn(go, index + CustomPresetColorBuffer);
		if (index < m_stockingIdList.Count)
		{
			cellColorItem.SetStockingColor(index, m_stockingIdList.get_Item(index));
		}
		if (m_curData != null)
		{
			cellColorItem.SetSelected(index == m_curData.stockingIndex);
		}
	}

	public void OnClickStockItem(int index)
	{
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController == null || m_curData == null)
		{
			return;
		}
		m_curData.stockingIndex = index;
		int num = 0;
		if (m_stockingIdList.Count <= m_curData.stockingIndex || m_curData.stockingIndex < 0)
		{
			return;
		}
		num = m_stockingIdList.get_Item(m_curData.stockingIndex);
		foreach (CellColorItem item in m_ColorTableComp)
		{
			if (item.IsStocking)
			{
				item.SetSelected(item.index == m_curData.stockingIndex);
			}
		}
		ClothesControl.SStockingInfo silkValue = avatarController.AvatarData.GetSilkValue(m_curData.clothingId, num);
		avatarController.SetSilkValue(m_curData.clothingId, num, silkValue.value);
		RefreshSilkSlider(m_curData.clothingId);
		RefreshClothesDirty();
	}

	private void OnClickClose()
	{
		if (m_moduleCustomRegionColorTrans.gameObject.activeSelf)
		{
			OnPresetColorCancel();
			return;
		}
		if (m_contextService?.AvatarCtrl == null || m_snapshotClothesDict == null)
		{
			UIManager.Close("pageCustomClothes");
			return;
		}
		if (!m_isClothesDirty)
		{
			UIManager.Close("pageCustomClothes");
			return;
		}
		ShowCommonTips("notice_avatar_quit", () =>
		{
			UIManager.Close("pageCustomClothes");
		});
	}

	private void OnClickBackToMain()
	{
		if (m_contextService?.AvatarCtrl == null || m_snapshotClothesDict == null)
		{
			UIManager.BackToRoot();
			return;
		}
		if (!m_isClothesDirty)
		{
			UIManager.BackToRoot();
			return;
		}
		ShowCommonTips("notice_avatar_quit", () =>
		{
			UIManager.BackToRoot();
		});
	}

	private void OnClickSave()
	{
		if (GameUtil.CheckClothingBlocked())
		{
			return;
		}
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController == null || m_snapshotClothesDict == null)
		{
			return;
		}
		if (!m_isClothesDirty)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_avatar_no_modify"));
			return;
		}
		var (flag, typeId) = HasTryOnItem(avatarController.AvatarData);
		if (flag)
		{
			ShowCommonTips("ui_clothing_window_text", SaveData, () =>
			{
				SwitchTab(typeId);
			}, "ui_clothing_window_confirm", "ui_clothing_window_adjust");
		}
		else
		{
			SaveData();
		}
	}

	private (bool, int) HasTryOnItem(AvatarData currentData)
	{
		foreach (KeyValuePair<int, List<int>> item in currentData.ClothesDict)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				int clothingId = item.Value.get_Item(i);
				if (!GetIsUnlocked(clothingId))
				{
					return (true, item.Key);
				}
			}
		}
		return (false, -1);
	}

	private void SaveData()
	{
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController == null)
		{
			return;
		}
		ClothesInfo clothesInfo = ProtoFactory.Get<ClothesInfo>();
		clothesInfo.parts.Clear();
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, List<int>> item in avatarController.AvatarData.ClothesDict)
		{
			SelectionMode selectionMode = m_tabConfig.get_Item(item.Key).selectionMode;
			dictionary.set_Item(item.Key, new List<int>());
			switch (selectionMode)
			{
			case SelectionMode.Mutiple:
				foreach (int item2 in item.Value)
				{
					if (GetIsUnlocked(item2))
					{
						dictionary.get_Item(item.Key).Add(item2);
					}
				}
				break;
			case SelectionMode.Single:
			{
				int num = item.Value.First();
				if (GetIsUnlocked(num))
				{
					dictionary.get_Item(item.Key).Add(num);
					break;
				}
				num = m_snapshotClothesDict.get_Item(item.Key).First();
				dictionary.get_Item(item.Key).Add(num);
				break;
			}
			}
		}
		foreach (KeyValuePair<int, List<int>> item3 in dictionary)
		{
			foreach (int item4 in item3.Value)
			{
				PartInfo partInfo = new PartInfo();
				partInfo.type = (uint)item3.Key;
				partInfo.id = (uint)item4;
				if (avatarController.AvatarData.ClothesColorFormula.TryGetValue(item4, out var value))
				{
					partInfo.colorFormularIds = (from formulaId in value
						where formulaId != -1
						select (uint)formulaId).ToArray();
				}
				if (partInfo.type == 1 && m_curData.colorPresetIndex != -1 && m_curData.clothingId == item4)
				{
					partInfo.colors.Clear();
					partInfo.colors.AddRange(GetPresetColorPairList(m_isMale ? 1 : 2, item4, m_curData.colorPresetIndex));
				}
				clothesInfo.parts.Add(partInfo);
			}
			if (item3.Key == 1 && item3.Value.Count > 0 && TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(item3.Value.get_Item(0)).stocks && avatarController.AvatarData.GetSilkValue(item3.Value.get_Item(0)).bUse)
			{
				ClothesControl.SStockingInfo silkValue = avatarController.AvatarData.GetSilkValue(item3.Value.get_Item(0));
				PartInfo partInfo2 = new PartInfo();
				partInfo2.type = 99u;
				partInfo2.id = (uint)silkValue.configId;
				partInfo2.stocks = (uint)silkValue.value;
				clothesInfo.parts.Add(partInfo2);
			}
		}
		clothesInfo.sex = (m_isMale ? 1u : 2u);
		clothesInfo.present = (uint)m_curData.colorPresetIndex;
		clothesInfo.clothesid = (uint)m_curData.clothingId;
		ulong heroUid = AzurWorld.heroMgr.GetDefaultHeroGuid();
		int heroId = GameUtil.GetDefaultHeroId(m_isMale ? 1 : 2);
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerClothesInfoChange, clothesInfo, (int errorCode, object rspData) =>
		{
			if (errorCode == 0)
			{
				GamepadLightController.Play(heroUid, heroId);
				AzurWorld.playerMgr.myPlayerUnitAdapter.RecreateFormationEntity(AzurWorld.heroMgr.GetDefaultHeroGuid(), 0uL);
				AzurWorld.heroMgr.DispatchRefreshMainPlayer();
				StartCapture();
			}
			else
			{
				MJLog.LogError("配饰保存失败");
			}
		});
	}

	private void OnClickReset()
	{
		AvatarController avatarCtrl = m_contextService?.AvatarCtrl;
		if (avatarCtrl == null || m_snapshotClothesDict == null)
		{
			return;
		}
		if (!m_isClothesDirty)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_avatar_no_modify"));
			return;
		}
		ShowCommonTips("notice_avatar_reset", () =>
		{
			RestoreClothesData(avatarCtrl);
			m_isClothesDirty = false;
			if (m_curData != null)
			{
				m_curData.colorIndex = GetColorIndexByAvatar(m_curData.clothingId, m_curData.color);
				m_curData.colorPresetIndex = GetPresetIndexByAvatar(m_curData.clothingId);
				m_curData.stockingIndex = GetStockingIndexByAvatar(m_curData.clothingId);
				RefreshColorPopWindow(m_curData);
			}
			m_contextService?.ReloadActor(() =>
			{
				ResetActorTransform();
				m_clothDataDict = null;
				m_curTab = -1;
				TDClothingTab value = TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetInstance().First().Value;
				SwitchTab(value.typeId);
			});
		});
	}

	private void OnClickAvatar()
	{
		if (m_contextService?.AvatarCtrl == null || m_snapshotClothesDict == null)
		{
			return;
		}
		if (!m_isClothesDirty)
		{
			UIManager.Open("pageCustomPlayer");
			return;
		}
		ShowCommonTips("notice_avatar_quit", () =>
		{
			UIManager.Open("pageCustomPlayer");
		});
	}

	private void OnClickGoto()
	{
		int way = m_curData.way;
		if (way > 0)
		{
			AzurWorld.JumpMgr.JumpToCs(way);
		}
		else
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_clothing_cannot_get"));
		}
	}

	public void OnClickBg()
	{
		m_isShowSwitchBg = !m_isShowSwitchBg;
		moduleChangeBg.SetVisible(m_isShowSwitchBg);
		m_goEmpty.Value = m_isShowSwitchBg;
		if (m_moduleChangeBgTrans != null)
		{
			UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_moduleChangeBgTrans.gameObject, m_isShowSwitchBg);
		}
	}

	private void OnClickEmpty()
	{
		if (m_isShowSwitchBg)
		{
			OnClickBg();
		}
	}

	private void ShowCommonTips(string langStr, Action callback, Action closeCallback = null, string txtConfirm = null, string txtCancel = null, bool isCustom = false)
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		if (isCustom)
		{
			pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_wardrobe_custom_title");
		}
		pageCommonTipParams.txtContent = TDWordsTable.GetValue(langStr);
		pageCommonTipParams.showNoMoreType = EShowNoMoreType.CurLogin;
		pageCommonTipParams.showNoMoreKey = "PageStoryCustomPlayer" + langStr;
		pageCommonTipParams.overrideSortingOrder = 1000;
		pageCommonTipParams.confirmCallback = ParamCallback;
		pageCommonTipParams.cancelCallback = closeCallback;
		pageCommonTipParams.closeCallback = closeCallback;
		pageCommonTipParams.autoClose = false;
		if (txtConfirm != null)
		{
			pageCommonTipParams.txtConfirm = TDWordsTable.GetValue(txtConfirm);
		}
		if (txtCancel != null)
		{
			pageCommonTipParams.txtCancel = TDWordsTable.GetValue(txtCancel);
		}
		GameUtil.ShowCommonTip(pageCommonTipParams);
		void ParamCallback()
		{
			UIManager.Close<PageCommonTip>();
			callback?.Invoke();
		}
	}

	public void ChangeBg(int bgId, Action callback = null)
	{
		m_curBgId = bgId;
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(bgId);
		switch (bgId)
		{
		case 1:
			m_goBgBlue.Value = true;
			m_goBgYellow.Value = false;
			break;
		case 2:
			m_goBgBlue.Value = false;
			m_goBgYellow.Value = true;
			break;
		case 3:
			m_goBgBlue.Value = false;
			m_goBgYellow.Value = false;
			break;
		}
		string sceneResource = data.sceneResource;
		m_contextService.SwitchScene(sceneResource, callback);
	}

	private void RefreshClothDetail(CellClothesItemParams data)
	{
		if (data == null)
		{
			m_goClothDetail.Value = false;
			return;
		}
		m_goClothDetail.Value = true;
		m_txtName.Value = data.clothingName;
		m_txtDesc.Value = data.description;
		m_txtDetail.Value = data.detail;
		m_goWay.Value = !data.isUnlocked;
		if (!data.isUnlocked)
		{
			m_txtWay.Value = data.wayDesc;
		}
	}

	private void SaveClothesSnapshot()
	{
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController != null)
		{
			m_snapshotClothesDict = DeepCloneClothesDict(avatarController.AvatarData.ClothesDict);
			m_snapshotClothesPresetIds = avatarController.AvatarData.Clothes2PresetId.ToDictionary((KeyValuePair<int, int> kv) => kv.Key, (KeyValuePair<int, int> kv) => kv.Value);
			m_snapshotClothesColorPair = DeepCloneClothesColorPair(avatarController.AvatarData.ClothesColorPair);
			m_snapshotClothesColorFormulaIds = DeepCloneClothesColorFormulaIds(avatarController.AvatarData.ClothesColorFormula);
			SetDefaultClothesColorAndFormula(m_snapshotClothesColorPair, m_snapshotClothesColorFormulaIds);
			m_snapshotSilkValueDict = DeepCloneSilkValueDict(avatarController.AvatarData.GetSilkValueDict());
			m_clothesEditBaseline = BuildClothesEditState(avatarController.AvatarData);
			m_isClothesDirty = false;
		}
	}

	private void RefreshClothesDirty()
	{
		AvatarData avatarData = m_contextService?.AvatarCtrl?.AvatarData;
		if (avatarData != null && m_clothesEditBaseline != null)
		{
			m_isClothesDirty = !m_clothesEditBaseline.SequenceEqual(BuildClothesEditState(avatarData));
		}
	}

	private List<ClothesEditEntry> BuildClothesEditState(AvatarData avatarData)
	{
		List<ClothesEditEntry> list = new List<ClothesEditEntry>();
		foreach (KeyValuePair<int, List<int>> item in avatarData.ClothesDict.OrderBy((KeyValuePair<int, List<int>> kv) => kv.Key))
		{
			foreach (int item2 in item.Value.OrderBy((int id) => id))
			{
				list.Add(new ClothesEditEntry(item.Key, item2, ClothesEditValueType.Clothing));
				TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(item2);
				List<int> list2 = ((avatarData.Sex == 1) ? data.maleColor : data.femaleColor);
				int num = ((list2.Count > 0) ? list2.get_Item(0) : 0);
				List<ColorPair> list3 = BuildColorPairs(num);
				List<ColorPair> list4 = (avatarData.ClothesColorPair.TryGetValue(item2, out var value) ? (from cp in value
					orderby cp.index, cp.colorId
					select cp).ToList() : new List<ColorPair>());
				bool flag = list4.Count > 0;
				if (list4.Count == 0)
				{
					list4 = list3;
				}
				foreach (ColorPair item3 in list4)
				{
					list.Add(new ClothesEditEntry(item.Key, item2, ClothesEditValueType.Color, item3.index, (int)item3.colorId));
				}
				List<int> list5 = (avatarData.ClothesColorFormula.TryGetValue(item2, out var value2) ? (from id in value2
					where id > 0
					orderby id
					select id).ToList() : new List<int>());
				bool flag2 = value2?.Contains(-1) ?? false;
				if (list5.Count == 0 && !flag2 && !flag && num > 0)
				{
					list5.Add(num);
				}
				foreach (int item4 in list5)
				{
					list.Add(new ClothesEditEntry(item.Key, item2, ClothesEditValueType.ColorFormula, 0u, item4));
				}
				if (data.stocks)
				{
					ClothesControl.SStockingInfo silkValue = avatarData.GetSilkValue(item2);
					list.Add(new ClothesEditEntry(item.Key, item2, ClothesEditValueType.Stocking, 0u, silkValue.configId, silkValue.value));
				}
			}
		}
		return list;
	}

	private List<ColorPair> BuildColorPairs(int formulaId)
	{
		List<ColorPair> list = new List<ColorPair>();
		if (formulaId <= 0)
		{
			return list;
		}
		List<string> presetColors = TDColorFormulaTable.GetPresetColors(formulaId);
		for (int i = 0; i < presetColors.Count; i++)
		{
			list.Add(new ColorPair
			{
				index = (uint)i,
				colorId = (uint)AvatarManager.ColorStringToInt(presetColors.get_Item(i))
			});
		}
		return list;
	}

	private void SetDefaultClothesColorAndFormula(Dictionary<int, List<ColorPair>> clothesColorPair, Dictionary<int, List<int>> clothesColorFormulaIds)
	{
		Dictionary<int, List<ColorPair>> dictionary = new Dictionary<int, List<ColorPair>>();
		foreach (KeyValuePair<int, List<ColorPair>> item in clothesColorPair)
		{
			if (item.Value.Count != 0)
			{
				continue;
			}
			TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(item.Key);
			List<int> list = (m_isMale ? data.maleColor : data.femaleColor);
			dictionary.set_Item(item.Key, new List<ColorPair>());
			if (list.Count > 0)
			{
				int num = list.get_Item(0);
				if (!clothesColorFormulaIds.ContainsKey(item.Key))
				{
					clothesColorFormulaIds.set_Item(item.Key, new List<int>());
					clothesColorFormulaIds.get_Item(item.Key).Add(num);
				}
				List<string> presetColors = TDColorFormulaTable.GetPresetColors(num);
				for (int i = 0; i < presetColors.Count; i++)
				{
					ColorPair colorPair = new ColorPair();
					colorPair.index = (uint)i;
					colorPair.colorId = (uint)AvatarManager.ColorStringToInt(presetColors.get_Item(i));
					dictionary.get_Item(item.Key).Add(colorPair);
				}
			}
		}
		foreach (KeyValuePair<int, List<ColorPair>> item2 in dictionary)
		{
			clothesColorPair.set_Item(item2.Key, item2.Value);
		}
	}

	private void RestoreClothesData(AvatarController avatarCtrl)
	{
		AvatarData avatarData = avatarCtrl.AvatarData.Clone();
		avatarData.ClearClothes();
		foreach (KeyValuePair<int, List<int>> item in m_snapshotClothesDict)
		{
			foreach (int item2 in item.Value)
			{
				avatarData.SetClothesId(item2);
			}
		}
		foreach (KeyValuePair<int, List<ColorPair>> item3 in m_snapshotClothesColorPair)
		{
			foreach (ColorPair item4 in item3.Value)
			{
				avatarData.SetClothColor(item3.Key, (int)item4.index, (int)item4.colorId);
			}
		}
		foreach (KeyValuePair<int, List<int>> snapshotClothesColorFormulaId in m_snapshotClothesColorFormulaIds)
		{
			foreach (int item5 in snapshotClothesColorFormulaId.Value)
			{
				avatarData.SetClothColorFormulaId(snapshotClothesColorFormulaId.Key, item5);
			}
		}
		if (m_snapshotClothesDict.TryGetValue(1, out var value))
		{
			foreach (int item6 in value)
			{
				avatarData.SetPresetIdByClothId(item6, m_snapshotClothesPresetIds.GetValueOrDefault(item6, -1));
			}
		}
		foreach (KeyValuePair<int, ClothesControl.SStockingInfo> item7 in m_snapshotSilkValueDict)
		{
			avatarData.SetSilkValue(item7.Key, item7.Value.configId, item7.Value.value);
		}
		avatarCtrl.SetAvatarData(avatarData, AnimatorControllerType.UIPreview, new string[1] { "Idle" });
	}

	private Dictionary<int, List<int>> DeepCloneClothesDict(IReadOnlyDictionary<int, List<int>> source)
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, List<int>> item in source)
		{
			dictionary.set_Item(item.Key, new List<int>(item.Value));
		}
		return dictionary;
	}

	private Dictionary<int, List<ColorPair>> DeepCloneClothesColorPair(IReadOnlyDictionary<int, List<ColorPair>> source)
	{
		Dictionary<int, List<ColorPair>> dictionary = new Dictionary<int, List<ColorPair>>();
		foreach (KeyValuePair<int, List<ColorPair>> item in source)
		{
			List<ColorPair> list = new List<ColorPair>(item.Value.Count);
			foreach (ColorPair item2 in item.Value)
			{
				list.Add(new ColorPair
				{
					index = item2.index,
					colorId = item2.colorId
				});
			}
			dictionary.set_Item(item.Key, list);
		}
		return dictionary;
	}

	private Dictionary<int, List<int>> DeepCloneClothesColorFormulaIds(IReadOnlyDictionary<int, List<int>> source)
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, List<int>> item in source)
		{
			List<int> list = new List<int>(item.Value.Count);
			foreach (int item2 in item.Value)
			{
				list.Add(item2);
			}
			dictionary.set_Item(item.Key, list);
		}
		return dictionary;
	}

	private Dictionary<int, ClothesControl.SStockingInfo> DeepCloneSilkValueDict(IReadOnlyDictionary<int, ClothesControl.SStockingInfo> source)
	{
		Dictionary<int, ClothesControl.SStockingInfo> dictionary = new Dictionary<int, ClothesControl.SStockingInfo>();
		foreach (KeyValuePair<int, ClothesControl.SStockingInfo> item in source)
		{
			dictionary.set_Item(item.Key, new ClothesControl.SStockingInfo
			{
				configId = item.Value.configId,
				value = item.Value.value
			});
		}
		return dictionary;
	}

	private void StartCapture()
	{
		m_contextService?.SetAssetActive(EAssetType.Actor, active: false);
		m_contextService?.SetAssetActive(EAssetType.TimelinePrefab, active: false);
		m_contextService?.ShutDownVolume();
		m_goHideAll.Value = true;
		m_contextService?.SwitchAndReleaseOtherScene(m_contextService?.GetDefaultCaptureScenePath(), () =>
		{
			m_contextService?.ShutDownVolume();
			AvatarCaptureConfig avatarCaptureConfig = new AvatarCaptureConfig
			{
				captureAll = true,
				isPreset = false,
				uploadCDN = true,
				onCaptureComplete = OnCaptureCompleted,
				onUploadComplete = (CaptureResult result) =>
				{
					OnCaptureFinished(result);
				},
				onCaptureFail = (string msg) =>
				{
					MJLog.LogError("PageCustomClothes capture failed: {0}", msg);
					m_contextService?.SetAssetActive(EAssetType.Actor, active: true);
					m_contextService?.SetAssetActive(EAssetType.TimelinePrefab, active: true);
					m_contextService?.SetVisible(visible: true);
					ChangeBg(m_curBgId, () =>
					{
						m_contextService.RevertVolume();
					});
					m_goHideAll.Value = false;
					WorldAdapter.ShowFlyMsg("notice_network_timeOut", isWordsKey: true);
				}
			};
			AvatarData selfData = AzurWorld.avatarMgr.GetSelfData();
			moduleAvatarCapture.StartCapture(avatarCaptureConfig, selfData);
		});
	}

	private void OnCaptureCompleted()
	{
		m_contextService.ReleaseAllScenes();
	}

	private void OnCaptureFinished(CaptureResult captureResult)
	{
		AvatarController avatarController = m_contextService?.AvatarCtrl;
		if (avatarController == null)
		{
			EndCapture();
			return;
		}
		ModStore.TrySendStatisticPointRoleFaceRcmd(avatarController.AvatarData);
		Dictionary<string, string> dictionary = ((captureResult != null) ? captureResult.urlData : new Dictionary<string, string>());
		string presetUrl = ((captureResult != null) ? captureResult.presetUrl : "");
		PlayerWardrobeData avatarData = AzurWorld.playerMgr.myPlayerData.avatarData;
		string[] oldPhotoUrls = new string[7] { avatarData.headImgUrl, avatarData.halfBodyUrl, avatarData.battleHeadUrl, avatarData.halfsHeadUrl, avatarData.circleHeadUrl, avatarData.paintUrl, avatarData.bodyUrl };
		List<string> newPhotoUrls = dictionary.Values.ToList();
		WardrobeInfo captureInfo = StoreManager.GetStore<ModStore>().GetCaptureInfo(avatarController.AvatarData, dictionary, presetUrl);
		StoreManager.GetStore<ModStore>().ReqUpdatePlayerWardrobeData(captureInfo, (int errorCode, bool isSuccess) =>
		{
			if (isSuccess)
			{
				LuaShitManager.PhotoManager.DoAction("checkHeadTex");
				moduleAvatarCapture.DeleteLocalPhotos(oldPhotoUrls);
			}
			else
			{
				moduleAvatarCapture.DeleteLocalPhotos(newPhotoUrls);
				string nameByErrCode = TDErrorCodeTable.GetNameByErrCode(errorCode);
				AzurWorld.FlymsgManager.ShowNormalMsg(nameByErrCode);
			}
			EndCapture();
		});
	}

	private void EndCapture()
	{
		Action action = () =>
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.RecreateFormationEntity(AzurWorld.heroMgr.GetDefaultHeroGuid(), 0uL);
			AzurWorld.heroMgr.DispatchRefreshMainPlayer();
			UIManager.Close("pageCustomClothes", null, () =>
			{
				m_goHideAll.Value = false;
			}, igNoreAnim: true);
			CameraManager.mainCamera.GetComponent<CinemachineBrain>().ManualUpdate();
		};
		m_contextService?.SetAssetActive(EAssetType.Actor, active: true);
		m_contextService?.SetAssetActive(EAssetType.TimelinePrefab, active: true);
		action();
	}

	private void ResetActorTransform()
	{
		GameObject timelineRoot = m_contextService.GetTimelineRoot();
		m_actorTransform = timelineRoot.transform.Find("[assets]/Actor");
		if (m_actorTransform != null)
		{
			FixMobileActorPos(m_isMoveLeft);
		}
		m_rotateY = 0f;
		if (m_isWeaponMode && m_weaponFollowTransform != null)
		{
			m_weaponFollowTransform.position = m_weaponFollowInitialPos;
			m_weaponFollowTransform.rotation = m_weaponFollowInitialRot;
		}
		ApplyRotateY();
	}

	private void OnDragRotateBegin(Vector2 pos)
	{
		m_lastDragPos = pos;
	}

	private void OnDragRotate(Vector2 pos)
	{
		float num = pos.x - m_lastDragPos.x;
		m_lastDragPos = pos;
		m_rotateY += (0f - num) * 0.3f;
		ApplyRotateY();
	}

	private void OnDragRotateEnd(Vector2 pos)
	{
		float num = pos.x - m_lastDragPos.x;
		m_lastDragPos = pos;
		m_rotateY += (0f - num) * 0.3f;
		ApplyRotateY();
	}

	private void ApplyRotateY()
	{
		if (m_isWeaponMode)
		{
			if (!(m_weaponFollowTransform == null))
			{
				m_weaponFollowTransform.position = m_weaponFollowInitialPos;
				m_weaponFollowTransform.rotation = m_weaponFollowInitialRot;
				m_weaponFollowTransform.RotateAround(m_weaponCenterPoint, Vector3.up, m_rotateY);
			}
		}
		else if (!(m_actorTransform == null))
		{
			Vector3 localEulerAngles = m_actorTransform.localEulerAngles;
			localEulerAngles.y = m_rotateY;
			m_actorTransform.localEulerAngles = localEulerAngles;
		}
	}

	private void InitGamepadRotate()
	{
		InputActionAsset inputActionAsset = InputManager.PlayerInput?.actions;
		if ((bool)inputActionAsset)
		{
			m_gamepadStickAction = inputActionAsset.FindAction("GamepadUI/Common_RStickMove");
		}
	}

	public void OnUpdate(float time)
	{
		if (InputManager.IsEnableGamePad && m_gamepadStickAction != null && !(m_actorTransform == null))
		{
			Vector2 vector = m_gamepadStickAction.ReadValue<Vector2>();
			float defaultDeadzoneMin = InputSystem.settings.defaultDeadzoneMin;
			float x = vector.x;
			if (!(Mathf.Abs(x) < defaultDeadzoneMin))
			{
				m_rotateY += x * -90f * time;
				ApplyRotateY();
			}
		}
	}

	public void OnWeaponModeChange(bool isWeaponMode)
	{
		m_isWeaponMode = isWeaponMode;
		GameObject timelineRoot = m_contextService.GetTimelineRoot();
		m_actorTransform = timelineRoot.transform.Find("[assets]/Actor");
		if (isWeaponMode)
		{
			if (m_actorTransform != null)
			{
				FixMobileActorPos(m_isMoveLeft);
				HideActorRenderers();
			}
			SetupWeaponMode();
			m_rotateY = 0f;
			return;
		}
		RestoreActorRenderers();
		if (m_weaponFollowTransform != null)
		{
			m_weaponFollowTransform.position = m_weaponFollowInitialPos;
			m_weaponFollowTransform.rotation = m_weaponFollowInitialRot;
		}
		if (m_weaponFollowTarget != null)
		{
			m_weaponFollowTarget.enabled = true;
		}
		m_rotateY = 0f;
	}

	private void HideActorRenderers()
	{
		m_contextService?.AvatarCtrl.SetWholeAvatarEnable(enable: false);
	}

	private void SetupWeaponMode()
	{
		GameObject timelineRoot = m_contextService.GetTimelineRoot();
		Transform transform = timelineRoot.transform.Find("[assets]/weapon_battle_19900201");
		if (transform == null)
		{
			MJLog.LogError("武器节点查找失败");
			return;
		}
		m_weaponFollowTarget = transform.GetComponentInChildren<FollowTargetList>();
		if (m_weaponFollowTarget == null)
		{
			MJLog.LogError("武器节点查找失败");
			return;
		}
		m_weaponFollowTransform = m_weaponFollowTarget.transform;
		Transform transform2 = timelineRoot.transform.Find("[assets]/weapon_showMode_slot");
		if (transform2 == null)
		{
			MJLog.LogError("武器挂点查找失败");
			return;
		}
		m_weaponFollowTransform.position = transform2.position;
		m_weaponFollowTransform.rotation = transform2.rotation;
		m_weaponFollowTarget.enabled = false;
		m_weaponFollowInitialPos = m_weaponFollowTransform.position;
		m_weaponFollowInitialRot = m_weaponFollowTransform.rotation;
		m_weaponCenterPoint = CalculateWeaponMeshCenter(transform);
	}

	private Vector3 CalculateWeaponMeshCenter(Transform weaponTransform)
	{
		if (weaponTransform == null)
		{
			return Vector3.zero;
		}
		Bounds? bounds = null;
		MeshRenderer[] componentsInChildren = weaponTransform.GetComponentsInChildren<MeshRenderer>();
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			if (!bounds.HasValue)
			{
				bounds = meshRenderer.bounds;
			}
			else
			{
				bounds.Value.Encapsulate(meshRenderer.bounds);
			}
		}
		SkinnedMeshRenderer[] componentsInChildren2 = weaponTransform.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren2)
		{
			if (!bounds.HasValue)
			{
				bounds = skinnedMeshRenderer.bounds;
			}
			else
			{
				bounds.Value.Encapsulate(skinnedMeshRenderer.bounds);
			}
		}
		return bounds?.center ?? weaponTransform.position;
	}

	private void PreviewInit()
	{
		int clothingId = ((PageCustomClothesParams)options).clothingId;
		CellClothesItemParams data = MakePreviewData(clothingId);
		int typeId = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothingId).typeId;
		bool isLongItem = m_tabConfig.get_Item(typeId).isLongItem;
		m_curTab = typeId;
		AvatarController avatarCtrl = m_contextService.AvatarCtrl;
		MyPlayerHelper.SetClothByAvatarCtrl(avatarCtrl, clothingId);
		if (typeId == 1 || typeId == 5)
		{
			foreach (KeyValuePair<int, TDClothingItem> item in TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetInstance())
			{
				TDClothingItem value = item.Value;
				if (value.typeId != 1 && value.typeId != 5)
				{
					MyPlayerHelper.RemoveClothByAvatarCtrl(avatarCtrl, value.id);
				}
			}
		}
		UpdateWeapon(data);
		m_contextService.ReloadActor(() =>
		{
			m_contextService?.SwitchTab(typeId);
			InitOutlineHelper();
			m_outlineHelper?.ApplyOutline((ClothesControl.EClothesRegion)typeId, data.clothingId);
			UIManager.CloseCutin();
		});
		OnWeaponModeChange(isWeaponMode: false);
		m_goRoot.Value = false;
		moduleClothPreview.gameObject.SetActive(value: true);
		moduleClothPreview.SetData(data, isLongItem);
		m_colorSchemeTip.SetParent(moduleClothPreview.GetColorTipRoot());
		m_colorSchemeTip.anchoredPosition = Vector2.zero;
		m_colorSchemeTip.localScale = Vector3.one;
		m_curData = data;
		RefreshColorPopWindow(data);
		m_wait.WaitOver();
	}

	private CellClothesItemParams MakePreviewData(int clothingdId)
	{
		int sex = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
		m_isMale = sex == 1;
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothingdId);
		return new CellClothesItemParams
		{
			clothingId = data.id,
			typeId = data.typeId,
			clothingName = (m_isMale ? data.nameM.ToString() : data.nameF.ToString()),
			iconPath = (m_isMale ? data.iconM.SafeGetDataSlient(0) : data.iconF.SafeGetDataSlient(0)),
			description = (m_isMale ? data.funcDescM.ToString() : data.funcDescF.ToString()),
			detail = (m_isMale ? data.descM.ToString() : data.descF.ToString()),
			order = data.order,
			color = (m_isMale ? data.maleColor : data.femaleColor),
			colorIndex = 0,
			way = data.GetWayList().SafeGetDataSlient(0, 0),
			wayDesc = data.GetWayDescList().SafeGetDataSlient(0).ToString(),
			isClicked = false,
			isSelected = false,
			isEquipped = false,
			isUnlocked = true
		};
	}

	private void PlayClothFx()
	{
		if (!(m_actorTransform == null))
		{
			ClearFx();
			m_FxGo = loader.Load("Assets/Arts/Effect/Prefab/Timeline/Avatar/LOD/pre_character_dressup_change_01.prefab", m_actorTransform);
			m_FxGo.transform.localPosition = Vector3.zero;
			m_FxGo.transform.localRotation = Quaternion.identity;
			m_FxGo.transform.localScale = Vector3.one;
			PlayFxInternal();
		}
	}

	private void PlayWeaponFx()
	{
		m_needPlayWeaponFx = true;
	}

	private void OnWeaponLoadedForOutlineAndFx(Transform weaponTransform)
	{
		m_outlineHelper?.OnWeaponLoaded(weaponTransform);
		if (m_isWeaponMode)
		{
			SetupWeaponMode();
			ApplyRotateY();
		}
		if (m_needPlayWeaponFx)
		{
			m_needPlayWeaponFx = false;
			Transform transform = weaponTransform;
			if (transform == null)
			{
				transform = m_weaponFollowTransform;
			}
			if (transform == null)
			{
				transform = m_actorTransform;
			}
			if (!(transform == null))
			{
				ClearFx();
				m_FxGo = loader.Load("Assets/Arts/Effect/Prefab/Timeline/Avatar/LOD/pre_character_dressup_change_04.prefab", transform);
				m_FxGo.transform.localPosition = Vector3.zero;
				m_FxGo.transform.localRotation = Quaternion.identity;
				m_FxGo.transform.localScale = Vector3.one;
				PlayFxInternal();
				AudioManager.Play("Play_SFX_System_UI_Dressing_Weapon_Switch");
			}
		}
	}

	private void PlayDecorateFx(int clothingId)
	{
		ClearFx();
		ClothesControl.EClothesRegion curTab = (ClothesControl.EClothesRegion)m_curTab;
		ClothesControl clothesControl = GetClothesControl();
		if (clothesControl == null)
		{
			return;
		}
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(clothingId);
		if (!(data == null))
		{
			string prefabPath = ((AzurWorld.playerMgr.myPlayerData.baseInfoData.sex == EPlayerSexType.Male) ? data.resPathM : data.resPathF);
			GameObject clothesPrefab = clothesControl.GetClothesPrefab(curTab, prefabPath);
			if (!(clothesPrefab == null))
			{
				float num = CalculateBoundsSize(clothesPrefab);
				string path = ((num <= 0.35f) ? "Assets/Arts/Effect/Prefab/Timeline/Avatar/LOD/pre_character_dressup_change_03.prefab" : "Assets/Arts/Effect/Prefab/Timeline/Avatar/LOD/pre_character_dressup_change_02.prefab");
				m_FxGo = loader.Load(path, clothesPrefab.transform);
				m_FxGo.transform.localPosition = Vector3.zero;
				m_FxGo.transform.localRotation = Quaternion.identity;
				float num2 = ((!(num < 0.35f)) ? (num / 0.35f) : (num / 0.35f * 2f));
				m_FxGo.transform.localScale = new Vector3(num2, num2, num2);
				PlayFxInternal();
			}
		}
	}

	private void PlayFxInternal()
	{
		if (m_FxGo != null)
		{
			m_FxGo.SetActive(value: false);
			m_FxGo.SetActive(value: true);
		}
	}

	private void ClearFx()
	{
		if (m_FxGo != null)
		{
			UnityEngine.Object.Destroy(m_FxGo);
			m_FxGo = null;
		}
	}

	private float CalculateBoundsSize(GameObject go)
	{
		if (go == null)
		{
			return 0f;
		}
		MeshRenderer[] componentsInChildren = go.GetComponentsInChildren<MeshRenderer>();
		SkinnedMeshRenderer[] componentsInChildren2 = go.GetComponentsInChildren<SkinnedMeshRenderer>();
		Bounds bounds = default;
		bool flag = false;
		MeshRenderer[] array = componentsInChildren;
		foreach (MeshRenderer meshRenderer in array)
		{
			if (!flag)
			{
				bounds = meshRenderer.bounds;
				flag = true;
			}
			else
			{
				bounds.Encapsulate(meshRenderer.bounds);
			}
		}
		SkinnedMeshRenderer[] array2 = componentsInChildren2;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array2)
		{
			if (!flag)
			{
				bounds = skinnedMeshRenderer.bounds;
				flag = true;
			}
			else
			{
				bounds.Encapsulate(skinnedMeshRenderer.bounds);
			}
		}
		if (!flag)
		{
			return 0f;
		}
		return bounds.size.magnitude;
	}

	private ClothesControl GetClothesControl()
	{
		GameObject gameObject = m_contextService?.GetTimelineRoot()?.transform.Find("[assets]/Actor")?.gameObject;
		return ((gameObject != null) ? gameObject.GetComponentInChildren<BiologyAvatar>(includeInactive: true) : null)?.decorateControlModel?.m_clothesControl;
	}

	public bool Check(UIOptions options)
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.checkAndTip(731);
	}

	private void RefreshMagica()
	{
		BiologyAvatar biologyAvatar = m_contextService?.AvatarCtrl.BiologyData;
		if (!(biologyAvatar != null) || m_curData == null)
		{
			return;
		}
		TDClothingItem data = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(m_curData.clothingId);
		if (data != null)
		{
			List<float> list = (m_isMale ? data.blend_weight_boy : data.blend_weight_girl);
			List<float> list2 = (m_isMale ? data.local_inertia_boy : data.local_inertia_girl);
			if (list.Count >= 4 && list2.Count >= 4)
			{
				biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Cloth, BiologyAvatar.MagicaClothParamType.BlendWeight, list.get_Item(0));
				biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Hair, BiologyAvatar.MagicaClothParamType.BlendWeight, list.get_Item(1));
				biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Tail, BiologyAvatar.MagicaClothParamType.BlendWeight, list.get_Item(2));
				biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Breast, BiologyAvatar.MagicaClothParamType.BlendWeight, list.get_Item(3));
				biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Cloth, BiologyAvatar.MagicaClothParamType.LocalIntertia, list2.get_Item(0));
				biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Hair, BiologyAvatar.MagicaClothParamType.LocalIntertia, list2.get_Item(1));
				biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Tail, BiologyAvatar.MagicaClothParamType.LocalIntertia, list2.get_Item(2));
				biologyAvatar.SetMagicaClothParam_OnlyUI(EMagicClothType.Breast, BiologyAvatar.MagicaClothParamType.LocalIntertia, list2.get_Item(3));
				biologyAvatar.magicaClothActive = true;
			}
		}
	}
}
