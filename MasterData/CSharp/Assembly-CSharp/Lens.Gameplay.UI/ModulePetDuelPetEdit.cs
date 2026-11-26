using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.SortFilter;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModulePetDuelPetEdit : UIModule, IPetDuelEditCoreHost
{
	protected const string LIST_PLAYER_PET_FORMATION = "list_playerPetFormation";

	protected const string ACTIVE_LIST_PLAYER_PET = "active_listPlayerPet";

	protected const string TXT_CUR_FORMATION_NAME = "txt_curFormationName";

	protected const string LEFT_BTN_ACTIVE = "leftBtnActive";

	protected const string RIGHT_BTN_ACTIVE = "rightBtnActive";

	protected const string LEFT_PET_GRID = "leftPetGrid";

	protected const string ACTIVE_LEFT_LIST_TIPS = "active_leftList_Tips";

	protected const string ACTIVE_LEFT_LIST_GRID_PET = "active_leftList_GridPet";

	protected const string ACTIVE_LEFT_PET_EMPTY_TIP = "active_leftPetEmptyTip";

	protected const string ACTIVE_PET_EDIT = "active_petEdit";

	protected const string MODULE_PET_BOX_FILTER = "modulePetBoxFilter";

	protected const string MODULE_SORT_FILTER = "module_sortFilter";

	protected const string TOGGLE_IS_ON_FILTER = "toggle_isOnFilter";

	protected const string ACTIVE_BTN_PET_GRID_LEFT = "active_btnPetGridLeft";

	protected const string ACTIVE_BTN_PET_GRID_RIGHT = "active_btnPetGridRight";

	protected const string ACTIVE_BTN_PET_GRID_LEFT_SHORT_KEY = "active_btnPetGridLeft_ShortKey";

	protected const string ACTIVE_BTN_PET_GRID_RIGHT_SHORT_KEY = "active_btnPetGridRight_ShortKey";

	protected const string MODULE_DRAG_KIBO_CARD = "module_DragKiboCard";

	protected const string ACTIVE_DRAG_KIBO_CARD = "active_DragKiboCard";

	protected const string MODULE_KIBO_DUEL_ARENA_NUM = "module_kiboDuelArenaNum";

	protected const string ACTIVE_SAVE_PET_EDIT = "active_savePetEdit";

	protected const string ACTIVE_SAVE_PET_EDIT_GREY = "active_savePetEditGrey";

	protected const string TXT_SAVE_PET_EDIT_TIP = "txt_savePetEditTip";

	protected const string ACTIVE_BTN_CANCEL_EDIT = "active_btnCancelEdit";

	protected const string BTN_MODULE_CANCEL_EDIT = "btnModule_cancelEdit";

	protected const string TXT_SAVE_PET_EDIT = "txt_savePetEdit";

	protected const string MODULE_FORMATION_PET_PROPERTY = "module_formationPetProperty";

	protected const string MODULE_FORMATION_PET_PROPERTY_NAME = "module_formationPetPropertyName";

	protected const string INT_PET_GRID_FOCUS_ITEM_INDEX = "int_petGridFocusItemIndex";

	protected const string ACTIVE_BLOCK_CLICK_WHEN_ANIMATION = "active_blockClickWhenAnimation";

	protected const string ON_CLICK_SAVE_PET_EDIT = "onClick_savePetEdit";

	protected const string ON_CLICK_CHANGE_LEFT_PREVIEW = "onClick_changeLeft_preview";

	protected const string ON_CLICK_CHANGE_RIGHT_PREVIEW = "onClick_changeRight_preview";

	protected const string ON_CLICK_BTN_LEFT = "onClick_btnLeft";

	protected const string ON_CLICK_BTNRIGHT = "onClick_btnright";

	protected const string ON_CLICK_CANCEL_FILTER = "OnClick_cancelFilter";

	protected const string ON_CLICK_EMPTY_AREA = "onClick_emptyArea";

	protected LListBinderModuleWrap<CellIconPetDuelEntranceNew> m_listPlayerPetFormation;

	protected GameObjectBinderWrapBool m_activeListPlayerPet;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurFormationName;

	protected GameObjectBinderWrapBool m_leftBtnActive;

	protected GameObjectBinderWrapBool m_rightBtnActive;

	protected LGridViewBinderModuleWrap<CellIconPetDuelEntranceNew> m_leftPetGrid;

	protected GameObjectBinderWrapBool m_activeLeftListTips;

	protected GameObjectBinderWrapBool m_activeLeftListGridPet;

	protected GameObjectBinderWrapBool m_activeLeftPetEmptyTip;

	protected GameObjectBinderWrapBool m_activePetEdit;

	protected UIBindingBinderWrap<ModulePetBoxFilter> m_modulePetBoxFilter;

	protected UIBindingBinderWrap<ModuleSortFilterCSharp> m_moduleSortFilter;

	protected LToggleBinderWrapBool m_toggleIsOnFilter;

	protected GameObjectBinderWrapBool m_activeBtnPetGridLeft;

	protected GameObjectBinderWrapBool m_activeBtnPetGridRight;

	protected GameObjectBinderWrapBool m_activeBtnPetGridLeftShortKey;

	protected GameObjectBinderWrapBool m_activeBtnPetGridRightShortKey;

	protected UIBindingBinderWrap<CellIconPetDuelEntranceNew> m_moduleDragKiboCard;

	protected GameObjectBinderWrapBool m_activeDragKiboCard;

	protected UIBindingBinderWrap<ModuleKiboDuelArenaNum> m_moduleKiboDuelArenaNum;

	protected GameObjectBinderWrapBool m_activeSavePetEdit;

	protected GameObjectBinderWrapBool m_activeSavePetEditGrey;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSavePetEditTip;

	protected GameObjectBinderWrapBool m_activeBtnCancelEdit;

	protected UIBindingBinderWrap<ModuleBtn> m_btnModuleCancelEdit;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSavePetEdit;

	protected LDynamicModuleBinderWrap<string> m_moduleFormationPetPropertyName;

	protected LGridViewBinderWrapInt m_intPetGridFocusItemIndex;

	protected GameObjectBinderWrapBool m_activeBlockClickWhenAnimation;

	protected LButtonBinderWrap<UnityAction> m_onClickSavePetEdit;

	protected LButtonBinderWrap<UnityAction> m_onClickChangeLeftPreview;

	protected LButtonBinderWrap<UnityAction> m_onClickChangeRightPreview;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnLeft;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnright;

	protected LButtonBinderWrap<UnityAction> m_onClickCancelFilter;

	protected LButtonBinderWrap<UnityAction> m_onClickEmptyArea;

	protected const string CARD_LIST_ROOT_ANIM = "CardListRootAnim";

	protected const string RECT_DRAG = "rect_drag";

	protected const string RECT_CONTENT = "rect_content";

	protected const string SCROLL_PET_GRID = "scroll_petGrid";

	protected const string ROOT_PET_EDIT_ANIM = "root_petEditAnim";

	protected const string PET_EDIT_BG_ANIM = "petEditBGAnim";

	protected Animation m_cardListRootAnim;

	protected RectTransform m_rectDrag;

	protected RectTransform m_rectContent;

	protected LGridView m_scrollPetGrid;

	protected Animation m_rootPetEditAnim;

	protected Animation m_petEditBGAnim;

	private const string SLOT_FORMATION_PET_PROPERTY = "modulePetProperty";

	private const string KEY_FORMATION_PET_PROPERTY = "moduleFormationPetProperty";

	private const string ASSET_FORMATION_PET_PROPERTY = "UI/pages/Formation/moduleFormationPetPropertyNew";

	private const string EVENT_CLOSE_PET_BOX = "closePetBox";

	private const string INPUT_AREA_PET_RIGHT = "petRightArea";

	private const string INPUT_AREA_PET_LEFT = "petLeftArea";

	private const string INPUT_AREA_TIP = "Tip";

	private const string INPUT_AREA_TIP_DETAIL = "Tip2";

	private const string PET_CELL_SELECT_BUTTON = "onClick_select";

	private const string PET_EDIT_ENTER_ANIMATION = "ainm_root_petEdit";

	private const string PET_EDIT_EXIT_ANIMATION = "ainm_root_petEdit_out";

	private const string PET_EDIT_SCENE_HIDE_TIMER = "petEditSceneHide";

	private const string PET_EDIT_ENTER_RESET_TIMER = "petEditEnterReset";

	private const string PET_EDIT_EXIT_TIMER = "petEditExit";

	private PetDuelEditCore m_core;

	private bool m_initialized;

	private int m_levelId;

	private PetDuelGameType m_gameMode = PetDuelGameType.Arena;

	private int m_mode;

	private KiBoDuelStore.KiboDuelLevelType m_levelType;

	private bool m_isFormationPage;

	private bool m_isSubFormation;

	private bool m_saveAndStay;

	private bool m_isFromMapKiboArenaSearch;

	private bool m_pureUIHost;

	private bool m_noSaveConfirm;

	private bool m_editDataSaved;

	private bool m_exitingEdit;

	private bool m_exitNoSave;

	private bool m_waitingToHideScene;

	private float m_petEditSceneHideTime;

	private Action<bool> m_hideCallback;

	private List<CellIconPetDuelEntranceNewData> m_formationItems;

	private List<CellIconPetDuelEntranceNewData> m_poolItems;

	private Action<CellIconPetDuelEntranceNew> m_onClickEditFormationCache;

	private Action<CellIconPetDuelEntranceNew> m_onClickRemoveFromFormationCache;

	private Action<CellIconPetDuelEntranceNew> m_onClickPoolSelectCache;

	private Action<CellIconPetDuelEntranceNew> m_onClickPoolRemoveCache;

	private TimerComponent m_timerComponent;

	private Action m_closePetBoxAction;

	private Action m_petPropertyDetailChangedAction;

	private InputManager.KeyCallback m_touchPadKeyCache;

	private InputManager.KeyCallback m_detailSquareKeyCache;

	private string m_shortcutPageName;

	private PetPropertyPanelBridge m_propertyPanel;

	private LDynamicModule FormationPetPropertyLdm
	{
		get
		{
			if (bind == null)
			{
				return null;
			}
			return bind.Get<LDynamicModule>("module_formationPetProperty");
		}
	}

	public PetDuelEditCore EditCore => m_core;

	public int LevelId => m_levelId;

	public PetDuelGameType GameMode => m_gameMode;

	public int Mode => m_mode;

	public KiBoDuelStore.KiboDuelLevelType LevelType => m_levelType;

	public bool IsFailureJumpFormationLocked => false;

	public bool IsPlayingAnimation => false;

	public bool IsFormationPage => m_isFormationPage;

	public bool IsSubFormation => m_isSubFormation;

	public bool IsBind
	{
		get
		{
			if (bind != null)
			{
				return gameObject != null;
			}
			return false;
		}
	}

	public bool IsPetEditActive => m_activePetEdit.Value;

	public Action<CellIconPetDuelEntranceNew> OnClickPrepareFormation => null;

	public Action<CellIconPetDuelEntranceNew> OnClickEditFormation => m_onClickEditFormationCache;

	public Action<CellIconPetDuelEntranceNew> OnClickRemoveFromFormation => m_onClickRemoveFromFormationCache;

	public Action<CellIconPetDuelEntranceNew> OnClickPoolSelect => m_onClickPoolSelectCache;

	public Action<CellIconPetDuelEntranceNew> OnClickPoolRemove => m_onClickPoolRemoveCache;

	public bool HasArenaCostModule => m_moduleKiboDuelArenaNum.Value != null;

	public Animation CardListRootAnim => m_cardListRootAnim;

	public RectTransform RectDrag => m_rectDrag;

	public RectTransform RectContent => m_rectContent;

	public LGridView ScrollPetGrid => m_scrollPetGrid;

	public CellIconPetDuelEntranceNew DragCardModule => m_moduleDragKiboCard.Value;

	public IModuleSortFilter SortFilterModule => m_moduleSortFilter.Value;

	public IPetDuelPetPropertyPanel PetPropertyPanel => m_propertyPanel;

	public int RealIndex => 0;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cardListRootAnim = bind.GetComponent<Animation>("CardListRootAnim");
		m_rectDrag = bind.GetComponent<RectTransform>("rect_drag");
		m_rectContent = bind.GetComponent<RectTransform>("rect_content");
		m_scrollPetGrid = bind.GetComponent<LGridView>("scroll_petGrid");
		m_rootPetEditAnim = bind.GetComponent<Animation>("root_petEditAnim");
		m_petEditBGAnim = bind.GetComponent<Animation>("petEditBGAnim");
		m_listPlayerPetFormation = new LListBinderModuleWrap<CellIconPetDuelEntranceNew>("list_playerPetFormation", bind, this);
		m_activeListPlayerPet = new GameObjectBinderWrapBool("active_listPlayerPet", bind);
		m_txtCurFormationName = new LTextMeshProUGUIBinderWrap<string>("txt_curFormationName", bind);
		m_leftBtnActive = new GameObjectBinderWrapBool("leftBtnActive", bind);
		m_rightBtnActive = new GameObjectBinderWrapBool("rightBtnActive", bind);
		m_leftPetGrid = new LGridViewBinderModuleWrap<CellIconPetDuelEntranceNew>("leftPetGrid", bind, this);
		m_activeLeftListTips = new GameObjectBinderWrapBool("active_leftList_Tips", bind);
		m_activeLeftListGridPet = new GameObjectBinderWrapBool("active_leftList_GridPet", bind);
		m_activeLeftPetEmptyTip = new GameObjectBinderWrapBool("active_leftPetEmptyTip", bind);
		m_activePetEdit = new GameObjectBinderWrapBool("active_petEdit", bind);
		m_modulePetBoxFilter = new UIBindingBinderWrap<ModulePetBoxFilter>("modulePetBoxFilter", bind, this);
		m_moduleSortFilter = new UIBindingBinderWrap<ModuleSortFilterCSharp>("module_sortFilter", bind, this);
		m_toggleIsOnFilter = new LToggleBinderWrapBool("toggle_isOnFilter", bind);
		m_activeBtnPetGridLeft = new GameObjectBinderWrapBool("active_btnPetGridLeft", bind);
		m_activeBtnPetGridRight = new GameObjectBinderWrapBool("active_btnPetGridRight", bind);
		m_activeBtnPetGridLeftShortKey = new GameObjectBinderWrapBool("active_btnPetGridLeft_ShortKey", bind);
		m_activeBtnPetGridRightShortKey = new GameObjectBinderWrapBool("active_btnPetGridRight_ShortKey", bind);
		m_moduleDragKiboCard = new UIBindingBinderWrap<CellIconPetDuelEntranceNew>("module_DragKiboCard", bind, this);
		m_activeDragKiboCard = new GameObjectBinderWrapBool("active_DragKiboCard", bind);
		m_moduleKiboDuelArenaNum = new UIBindingBinderWrap<ModuleKiboDuelArenaNum>("module_kiboDuelArenaNum", bind, this);
		m_activeSavePetEdit = new GameObjectBinderWrapBool("active_savePetEdit", bind);
		m_activeSavePetEditGrey = new GameObjectBinderWrapBool("active_savePetEditGrey", bind);
		m_txtSavePetEditTip = new LTextMeshProUGUIBinderWrap<string>("txt_savePetEditTip", bind);
		m_activeBtnCancelEdit = new GameObjectBinderWrapBool("active_btnCancelEdit", bind);
		m_btnModuleCancelEdit = new UIBindingBinderWrap<ModuleBtn>("btnModule_cancelEdit", bind, this);
		m_txtSavePetEdit = new LTextMeshProUGUIBinderWrap<string>("txt_savePetEdit", bind);
		m_moduleFormationPetPropertyName = new LDynamicModuleBinderWrap<string>("module_formationPetPropertyName", bind);
		m_intPetGridFocusItemIndex = new LGridViewBinderWrapInt("int_petGridFocusItemIndex", bind);
		m_activeBlockClickWhenAnimation = new GameObjectBinderWrapBool("active_blockClickWhenAnimation", bind);
		m_onClickSavePetEdit = new LButtonBinderWrap<UnityAction>("onClick_savePetEdit", bind);
		m_onClickChangeLeftPreview = new LButtonBinderWrap<UnityAction>("onClick_changeLeft_preview", bind);
		m_onClickChangeRightPreview = new LButtonBinderWrap<UnityAction>("onClick_changeRight_preview", bind);
		m_onClickBtnLeft = new LButtonBinderWrap<UnityAction>("onClick_btnLeft", bind);
		m_onClickBtnright = new LButtonBinderWrap<UnityAction>("onClick_btnright", bind);
		m_onClickCancelFilter = new LButtonBinderWrap<UnityAction>("OnClick_cancelFilter", bind);
		m_onClickEmptyArea = new LButtonBinderWrap<UnityAction>("onClick_emptyArea", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPlayerPetFormation.Dispose();
		m_leftPetGrid.Dispose();
		m_modulePetBoxFilter.Dispose();
		m_moduleSortFilter.Dispose();
		m_moduleDragKiboCard.Dispose();
		m_moduleKiboDuelArenaNum.Dispose();
		m_btnModuleCancelEdit.Dispose();
	}

	public override void Created()
	{
		if (gameObject != null)
		{
			gameObject.SetActive(value: false);
		}
		m_core = new PetDuelEditCore(this);
		m_closePetBoxAction = m_core.OnClosePetBox;
		m_petPropertyDetailChangedAction = OnPetPropertyDetailChanged;
		m_touchPadKeyCache = OnTouchPadKey;
		m_detailSquareKeyCache = OnDetailSquareKey;
		m_onClickEditFormationCache = HandleEditFormationCellClick;
		m_onClickRemoveFromFormationCache = HandleRemoveFromFormationCellClick;
		m_onClickPoolSelectCache = HandlePoolCellSelectClick;
		m_onClickPoolRemoveCache = HandlePoolCellRemoveClick;
		m_listPlayerPetFormation.SetOnAddAction(OnFormationEditCellAdd);
		m_leftPetGrid.SetOnAddAction(OnPoolCellAdd);
		m_onClickSavePetEdit.Add = OnClickSavePetEdit;
		m_onClickChangeLeftPreview.Add = OnClickChangeLeftPreview;
		m_onClickChangeRightPreview.Add = OnClickChangeRightPreview;
		m_onClickBtnLeft.Add = OnClickBtnLeft;
		m_onClickBtnright.Add = OnClickBtnRight;
		m_onClickCancelFilter.Add = OnClickCancelFilter;
		m_onClickEmptyArea.Add = OnClickEmptyArea;
		m_activeListPlayerPet.Value = true;
		m_txtCurFormationName.Value = string.Empty;
		m_leftBtnActive.Value = true;
		m_rightBtnActive.Value = true;
		m_activeLeftListTips.Value = true;
		m_activeLeftListGridPet.Value = true;
		m_activeLeftPetEmptyTip.Value = false;
		m_activePetEdit.Value = false;
		m_toggleIsOnFilter.Value = false;
		m_activeBtnPetGridLeft.Value = true;
		m_activeBtnPetGridRight.Value = true;
		m_activeBtnPetGridLeftShortKey.Value = false;
		m_activeBtnPetGridRightShortKey.Value = false;
		m_activeDragKiboCard.Value = false;
		m_activeSavePetEdit.Value = true;
		m_activeSavePetEditGrey.Value = false;
		m_txtSavePetEditTip.Value = string.Empty;
		m_activeBtnCancelEdit.Value = false;
		m_txtSavePetEdit.Value = string.Empty;
		m_intPetGridFocusItemIndex.Value = 1;
		m_activeBlockClickWhenAnimation.Value = false;
	}

	public override void OnOpen()
	{
		EnsureInitialized();
	}

	private void EnsureInitialized()
	{
		if (!m_initialized)
		{
			m_moduleKiboDuelArenaNum.Value?.InitModule();
			InitModuleFromHost();
			m_core.InitPropertyModule();
			m_core.InitSortFilterModule();
			InitView();
			RefreshKeyboardHintActive();
			m_core.ConfigTouch(register: true);
			LuaShitManager.L_PetStore?.DoStoreListenCallFunc("closePetBox", m_closePetBoxAction);
			m_initialized = true;
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
			}
		}
	}

	public override void OnShow()
	{
		if (!bShow)
		{
			EnsureInitialized();
			if (m_exitingEdit)
			{
				m_moduleKiboDuelArenaNum.Value?.InitModule();
				InitModuleFromHost();
				m_core.InitPropertyModule();
			}
			m_exitingEdit = false;
			m_editDataSaved = false;
			m_hideCallback?.Invoke(obj: true);
			if (!m_pureUIHost)
			{
				PlayEnterTransition();
			}
			RefreshKeyboardHintActive();
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			RegisterShortCut();
		}
	}

	public override void OnHide()
	{
		if (bShow)
		{
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			CancelPetEditTransitionTimers();
			RestorePetEditScene();
			m_core.EndDrag();
			m_hideCallback?.Invoke(obj: false);
			if (m_shortcutPageName != null)
			{
				RemoveGamepadKeyListeners(m_shortcutPageName);
				PetDuelOutsideCompat.RemoveShortCut(m_shortcutPageName);
				m_shortcutPageName = null;
			}
		}
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		CancelPetEditTransitionTimers();
		RestorePetEditScene();
		m_core.ConfigTouch(register: false);
		if (m_shortcutPageName != null)
		{
			RemoveGamepadKeyListeners(m_shortcutPageName);
			PetDuelOutsideCompat.RemoveShortCut(m_shortcutPageName);
			m_shortcutPageName = null;
		}
		if (!m_editDataSaved && m_core.CurFormationPetData != null)
		{
			m_core.SaveFormationInfoNew(isChangeHero: false, applyFormation: true);
			m_editDataSaved = true;
		}
		LuaShitManager.L_PetStore?.DoStoreUnListenCallFunc("closePetBox", m_closePetBoxAction);
		ResetPetPropertyPanel();
		m_core.Dispose();
		m_formationItems = null;
		m_poolItems = null;
		m_hideCallback = null;
		m_initialized = false;
	}

	public override void Destroy()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		CancelPetEditTransitionTimers();
		RestorePetEditScene();
		ResetPetPropertyPanel();
		m_closePetBoxAction = null;
		m_petPropertyDetailChangedAction = null;
		m_touchPadKeyCache = null;
		m_detailSquareKeyCache = null;
		m_core = null;
		base.Destroy();
	}

	private void InitModuleFromHost()
	{
		IPetDuelPetEditHostPage petDuelPetEditHostPage = parent as IPetDuelPetEditHostPage;
		PetDuelEditCore petDuelEditCore = petDuelPetEditHostPage?.EditCore;
		if (petDuelPetEditHostPage == null || petDuelEditCore == null)
		{
			MJLog.LogError("ModulePetDuelPetEdit 宿主页面未实现 IPetDuelPetEditHostPage", ELogModule.KiboDuel);
			return;
		}
		PetDuelPetEditContext petEditContext = petDuelPetEditHostPage.PetEditContext;
		m_levelId = petDuelPetEditHostPage.LevelId;
		m_levelType = petDuelPetEditHostPage.LevelType;
		m_gameMode = petDuelPetEditHostPage.GameMode;
		m_mode = petDuelPetEditHostPage.Mode;
		m_isSubFormation = petDuelPetEditHostPage.IsSubFormation;
		m_hideCallback = petDuelPetEditHostPage.HideCallback;
		m_saveAndStay = petEditContext?.SaveAndStay ?? false;
		m_isFromMapKiboArenaSearch = petEditContext?.IsFromMapKiboArenaSearch ?? false;
		m_pureUIHost = petEditContext?.PureUIHost ?? false;
		m_noSaveConfirm = petEditContext?.NoSaveConfirm ?? false;
		m_editDataSaved = false;
		m_core.ShareDataFrom(petDuelEditCore);
		m_core.SelectFormationSlotId = petDuelEditCore.SelectFormationSlotId;
		m_core.SelectSlotId = ((petEditContext == null || petEditContext.SelectSlotId <= 0) ? 1 : petEditContext.SelectSlotId);
		m_core.SelectHeroGuid = -1L;
		m_isFormationPage = true;
		SetFormationSwitchButtonsActive(m_core.SelectFormationSlotId != 0);
		m_core.InitSortFilterModule();
		m_core.PetBoxGridInited = false;
		SetPetPoolFocusIndex(1);
		m_core.InitModulePetBoxFilter();
		m_core.RefreshCurSlotFormationInfo(petEditContext?.SelectSlotId ?? 0);
		m_core.InitPetList();
		int index = 1;
		if (petEditContext != null && petEditContext.SelectSlotId > 0)
		{
			List<PetDuelEditPetSlot> petsAt = m_core.GetPetsAt(m_core.SelectFormationSlotId);
			PetDuelEditPetSlot petDuelEditPetSlot = ((petsAt != null && m_core.SelectSlotId >= 1 && m_core.SelectSlotId <= petsAt.Count) ? petsAt.get_Item(m_core.SelectSlotId - 1) : null);
			if (petDuelEditPetSlot != null && petDuelEditPetSlot.id != 0 && !petDuelEditPetSlot.isTrial)
			{
				PetData pet = StoreManager.GetStore<PetStore>().GetPet(petDuelEditPetSlot.id);
				if (pet != null)
				{
					index = (int)(pet.boxId / 100);
				}
			}
		}
		PetBoxFilterChangeIndexOutside(index);
		List<PetDuelEditPetSlot> petsAt2 = m_core.GetPetsAt(m_core.SelectFormationSlotId);
		bool flag = petsAt2 != null && m_core.SelectSlotId >= 1 && m_core.SelectSlotId <= petsAt2.Count;
		ulong num = (flag ? petsAt2.get_Item(m_core.SelectSlotId - 1).id : 0);
		if (flag && num != 0 && petEditContext != null && petEditContext.SelectSlotId > 0)
		{
			List<PetDuelEditPetSlot> curPetList = m_core.GetCurPetList();
			for (int i = 0; i < curPetList.Count; i++)
			{
				if (curPetList.get_Item(i).id == num)
				{
					SetPetPoolFocusIndex(i + 1);
					break;
				}
			}
		}
		m_core.PetBoxGridInited = true;
		if (flag)
		{
			m_core.SelectPetGuid = num;
		}
		else
		{
			MJLog.LogError("ModulePetDuelPetEdit 编队数据异常, slot: {0}, selectSlot: {1}", m_core.SelectFormationSlotId, m_core.SelectSlotId, ELogModule.KiboDuel);
		}
		m_activePetEdit.Value = petEditContext?.IsPetEdit ?? true;
	}

	private void InitView()
	{
		m_btnModuleCancelEdit.Value?.Init(TDWordsTable.GetValue("ui_kibo_duel_back"), CancelEdit);
		m_txtSavePetEdit.Value = TDWordsTable.GetValue("ui_kibo_duel_save");
	}

	public void OnEditFormation(bool isEdit, bool noSave)
	{
		if (isEdit || m_exitingEdit)
		{
			return;
		}
		m_exitingEdit = true;
		RestorePetEditScene();
		m_timerComponent?.RemoveTimer("petEditEnterReset");
		m_core.EndDrag();
		if (!noSave)
		{
			m_core.SaveFormationInfoNew(isChangeHero: false, applyFormation: true);
		}
		m_editDataSaved = true;
		if (m_pureUIHost)
		{
			NotifyExit(!noSave);
			return;
		}
		GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_05_SetupCard_Cancel");
		m_cardListRootAnim?.Play("anim_PetDuelMain_CardListRoot_toPrep_out");
		m_rootPetEditAnim?.Play("ainm_root_petEdit_out");
		m_propertyPanel?.ShowModuleInfo(show: false, 0uL);
		m_exitNoSave = noSave;
		if (m_timerComponent == null)
		{
			m_timerComponent = AddComponent<TimerComponent>();
		}
		float a = (m_isFromMapKiboArenaSearch ? 0.05f : 0.25f);
		a = Mathf.Max(a, GetPetEditAnimationDuration("ainm_root_petEdit_out"));
		m_timerComponent.RemoveTimer("petEditExit");
		m_timerComponent.AddTimerOnce("petEditExit", OnExitTransitionTimer, a);
	}

	private void OnExitTransitionTimer(float deltaTime)
	{
		if (IsBind && bShow && m_exitingEdit)
		{
			PopGamepadFormationAreaIfNeeded();
			NotifyExit(!m_exitNoSave);
		}
	}

	private void PopGamepadFormationAreaIfNeeded()
	{
		if (!m_pureUIHost)
		{
			PopPetPropertyArea("Tip2");
			PopPetPropertyArea("Tip");
			if (IsCurrentPetPropertyArea("petRightArea") || IsCurrentPetPropertyArea("petLeftArea"))
			{
				UIPageAreaStateMachine.instance.Pop();
			}
		}
	}

	public void CancelEdit()
	{
		if (m_gameMode == PetDuelGameType.Arena && CheckCostConditionExceeded())
		{
			m_core.ShowCostConfirmTips(OnCancelEditCostConfirm);
		}
		else if (m_noSaveConfirm)
		{
			OnEditFormation(isEdit: false, noSave: false);
		}
		else
		{
			m_core.HandleSaveConfirm();
		}
	}

	private void OnCancelEditCostConfirm()
	{
		m_core.RevertArenaFormationSlotData(m_core.SelectFormationSlotId);
		OnEditFormation(isEdit: false, noSave: true);
	}

	public bool CheckCostConditionExceeded()
	{
		List<PetDuelEditPetSlot> petsAt = m_core.GetPetsAt(m_core.SelectFormationSlotId);
		if (petsAt == null)
		{
			MJLog.LogError("ModulePetDuelPetEdit 编队数据异常, slot: {0}", m_core.SelectFormationSlotId, ELogModule.KiboDuel);
			return false;
		}
		return StoreCheckCostCondition(petsAt);
	}

	private void NotifyExit(bool saved)
	{
		(parent as IPetDuelPetEditHostPage)?.OnModuleEditExit(saved, m_core.SelectFormationSlotId);
	}

	private void PlayEnterTransition()
	{
		if (!IsBind)
		{
			return;
		}
		CancelPetEditTransitionTimers();
		RestorePetEditScene();
		m_petEditBGAnim?.Play("anim_commonbg_in3");
		m_rootPetEditAnim?.Play("ainm_root_petEdit");
		SchedulePetEditSceneHide();
		if (m_cardListRootAnim != null)
		{
			m_cardListRootAnim.Play("anim_PetDuelMain_CardListRoot_toPrep");
			if (m_timerComponent == null)
			{
				m_timerComponent = AddComponent<TimerComponent>();
			}
			m_timerComponent.AddTimerOnce("petEditEnterReset", OnEnterTransitionResetTimer, 0.567f);
		}
		UIPageAreaStateMachine.instance.PushArea(GetParentPageName(), "petRightArea", 0, 0);
	}

	private float GetPetEditAnimationDuration(string animationName)
	{
		AnimationState animationState = ((m_rootPetEditAnim != null) ? m_rootPetEditAnim.get_Item(animationName) : null);
		if (!(animationState != null) || !(animationState.speed > 0f))
		{
			return 0f;
		}
		return animationState.length / animationState.speed;
	}

	private void SchedulePetEditSceneHide()
	{
		if (!(parent is IPetDuelPetEditSceneHost) || m_rootPetEditAnim == null || !m_rootPetEditAnim.IsPlaying("ainm_root_petEdit"))
		{
			return;
		}
		float petEditAnimationDuration = GetPetEditAnimationDuration("ainm_root_petEdit");
		if (!(petEditAnimationDuration <= 0f))
		{
			if (m_timerComponent == null)
			{
				m_timerComponent = AddComponent<TimerComponent>();
			}
			m_waitingToHideScene = true;
			m_petEditSceneHideTime = (float)m_timerComponent.nowTime + petEditAnimationDuration;
			m_timerComponent.AddTimerOnce("petEditSceneHide", OnPetEditSceneHideTimer, petEditAnimationDuration);
		}
	}

	private void OnPetEditSceneHideTimer(float deltaTime)
	{
		if (m_waitingToHideScene && IsBind && bShow && !m_exitingEdit && !((float)m_timerComponent.nowTime < m_petEditSceneHideTime))
		{
			m_waitingToHideScene = false;
			(parent as IPetDuelPetEditSceneHost)?.SetPetEditSceneVisible(visible: false);
		}
	}

	private void RestorePetEditScene()
	{
		m_waitingToHideScene = false;
		m_timerComponent?.RemoveTimer("petEditSceneHide");
		(parent as IPetDuelPetEditSceneHost)?.SetPetEditSceneVisible(visible: true);
	}

	private void CancelPetEditTransitionTimers()
	{
		m_timerComponent?.RemoveTimer("petEditSceneHide");
		m_timerComponent?.RemoveTimer("petEditEnterReset");
		m_timerComponent?.RemoveTimer("petEditExit");
		m_waitingToHideScene = false;
	}

	private void OnEnterTransitionResetTimer(float deltaTime)
	{
		if (IsBind && !m_exitingEdit)
		{
			m_cardListRootAnim?.Play("anim_PetDuelMain_CardListRoot_reset");
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshKeyboardHintActive();
	}

	private void RefreshKeyboardHintActive()
	{
		bool value = AppConfigManager.IsPcPlatformForUI && !InputManager.IsEnableGamePad;
		m_activeBtnPetGridLeftShortKey.Value = value;
		m_activeBtnPetGridRightShortKey.Value = value;
	}

	private void RegisterShortCut()
	{
		m_shortcutPageName = GetParentPageName();
		PetDuelOutsideCompat.RegisterShortCut(m_shortcutPageName, EInputKeyType.ENextPetBox, OnShortCutNextPetBox);
		PetDuelOutsideCompat.RegisterShortCut(m_shortcutPageName, EInputKeyType.ELastPetBox, OnShortCutLastPetBox);
		PetDuelOutsideCompat.RegisterShortCut(m_shortcutPageName, EInputKeyType.LookPetSkillTip, OnShortCutLookPetSkillTip);
		PetDuelOutsideCompat.RegisterShortCut(m_shortcutPageName, EInputKeyType.LookBattleDuelTagTip, OnShortCutLookBattleDuelTagTip);
		PetDuelOutsideCompat.RegisterShortCut(m_shortcutPageName, EInputKeyType.LookPetBattleTagTip, OnShortCutLookPetBattleTagTip);
		PetDuelOutsideCompat.RegisterShortCut(m_shortcutPageName, EInputKeyType.SwitchPetSkillDetail, OnShortCutSwitchPetSkillDetail);
		AddGamepadKeyListeners(m_shortcutPageName);
	}

	private void AddGamepadKeyListeners(string pageName)
	{
		if (!string.IsNullOrEmpty(pageName))
		{
			UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
			if (m_touchPadKeyCache != null)
			{
				instance.AddKeyListener(pageName, "petRightArea", EInputKeyType.EGamepadUI_TouchPad, m_touchPadKeyCache);
				instance.AddKeyListener(pageName, "petLeftArea", EInputKeyType.EGamepadUI_TouchPad, m_touchPadKeyCache);
			}
			if (m_detailSquareKeyCache != null)
			{
				instance.AddKeyListener(pageName, "Tip2", EInputKeyType.EGamepadUI_Square, m_detailSquareKeyCache);
			}
		}
	}

	private void RemoveGamepadKeyListeners(string pageName)
	{
		if (!string.IsNullOrEmpty(pageName))
		{
			UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
			if (m_touchPadKeyCache != null)
			{
				instance.RemoveKeyListener(pageName, "petRightArea", EInputKeyType.EGamepadUI_TouchPad, m_touchPadKeyCache);
				instance.RemoveKeyListener(pageName, "petLeftArea", EInputKeyType.EGamepadUI_TouchPad, m_touchPadKeyCache);
			}
			if (m_detailSquareKeyCache != null)
			{
				instance.RemoveKeyListener(pageName, "Tip2", EInputKeyType.EGamepadUI_Square, m_detailSquareKeyCache);
			}
		}
	}

	private void OnDetailSquareKey(bool isPressed)
	{
		if (InputManager.IsEnableGamePad && IsBind && bShow && !m_exitingEdit && m_core != null && !m_core.IsDrag && m_propertyPanel != null && m_propertyPanel.IsDetailOpen && IsCurrentPetPropertyArea("Tip2"))
		{
			m_propertyPanel.SwitchPetSkillDetail();
		}
	}

	private void OnTouchPadKey(bool isPressed)
	{
		if (!IsBind || m_core == null || m_exitingEdit || m_core.IsDrag)
		{
			return;
		}
		CellIconPetDuelEntranceNew selectedPetCell = GetSelectedPetCell();
		if (selectedPetCell == null || selectedPetCell.IsTrial || selectedPetCell.PetGuid == 0L)
		{
			return;
		}
		if (m_propertyPanel == null || !m_propertyPanel.IsContentOpen)
		{
			GameObject gameObject = selectedPetCell.bind?.Get<LButton>("onClick_select")?.gameObject;
			if (gameObject == null)
			{
				return;
			}
			m_core.ShowPetProperty(gameObject, selectedPetCell.PetGuid);
		}
		if (m_propertyPanel != null && m_propertyPanel.IsContentOpen)
		{
			UIPageAreaStateMachine.instance.PushArea(GetParentPageName(), "Tip", 0, 0);
		}
	}

	private CellIconPetDuelEntranceNew GetSelectedPetCell()
	{
		GameObject currentSelectedGameObject = GamepadUtility.GetCurrentSelectedGameObject();
		if (currentSelectedGameObject == null)
		{
			return null;
		}
		return FindSelectedPetCell(m_listPlayerPetFormation.ModuleTable, currentSelectedGameObject) ?? FindSelectedPetCell(m_leftPetGrid.ModuleTable, currentSelectedGameObject);
	}

	private static CellIconPetDuelEntranceNew FindSelectedPetCell(TableComponent<CellIconPetDuelEntranceNew> table, GameObject selected)
	{
		if (table == null)
		{
			return null;
		}
		foreach (CellIconPetDuelEntranceNew item in table)
		{
			LButton lButton = item?.bind?.Get<LButton>("onClick_select");
			if (lButton != null && selected == lButton.gameObject)
			{
				return item;
			}
		}
		return null;
	}

	private void OnShortCutNextPetBox()
	{
		if (!m_core.IsDrag && m_core.IsPetBoxMode)
		{
			m_core.OnBtnPageRight();
		}
	}

	private void OnShortCutLastPetBox()
	{
		if (!m_core.IsDrag && m_core.IsPetBoxMode)
		{
			m_core.OnBtnPageLeft();
		}
	}

	private void OnShortCutLookPetSkillTip()
	{
		if (m_propertyPanel != null && m_propertyPanel.IsContentOpen)
		{
			m_propertyPanel.ShowBattleSkillDetail();
		}
	}

	private void OnShortCutLookBattleDuelTagTip()
	{
		if (m_propertyPanel != null && m_propertyPanel.IsContentOpen)
		{
			m_propertyPanel.ShowGeneSkillDetail();
		}
	}

	private void OnShortCutLookPetBattleTagTip()
	{
		if (m_propertyPanel != null && m_propertyPanel.IsContentOpen)
		{
			m_propertyPanel.SwitchPetSkillTagInfo();
		}
	}

	private void OnShortCutSwitchPetSkillDetail()
	{
		if (m_propertyPanel != null && m_propertyPanel.IsContentOpen)
		{
			m_propertyPanel.SwitchPetSkillDetail();
		}
	}

	private void OnClickSavePetEdit()
	{
		if ((!InputManager.IsEnableGamePad || ((m_propertyPanel == null || !m_propertyPanel.IsDetailOpen) && !IsCurrentPetPropertyArea("Tip") && !IsCurrentPetPropertyArea("Tip2"))) && m_core.CheckCanEditFormation())
		{
			if (m_saveAndStay)
			{
				m_core.EndDrag();
				m_core.SaveFormationInfoNew(isChangeHero: false, applyFormation: true);
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("residual_code_pagephotopreview_01"));
			}
			else
			{
				OnEditFormation(isEdit: false, noSave: false);
			}
		}
	}

	private void OnClickChangeLeftPreview()
	{
		m_core.OnBtnChangeFormation(-1);
	}

	private void OnClickChangeRightPreview()
	{
		m_core.OnBtnChangeFormation(1);
	}

	private void OnClickBtnLeft()
	{
		m_core.OnBtnPageLeft();
	}

	private void OnClickBtnRight()
	{
		m_core.OnBtnPageRight();
	}

	private void OnClickCancelFilter()
	{
		SortFilterInstance<PetDuelEditFilterPetItem> petSortFilter = m_core.PetSortFilter;
		if (petSortFilter != null && SortFilterModule != null)
		{
			petSortFilter.ResetSortFilter(SortFilterModule);
		}
		m_core.InitPetList();
		m_core.RefreshLeftPetGrid();
	}

	public bool TryClosePetDetail()
	{
		if (!IsBind || !bShow || m_core == null)
		{
			return false;
		}
		if (m_propertyPanel != null && m_propertyPanel.IsDetailOpen)
		{
			m_propertyPanel.HideAllSkillDetails();
			PopPetPropertyArea("Tip2");
			return true;
		}
		if (PopPetPropertyArea("Tip2") || PopPetPropertyArea("Tip"))
		{
			return true;
		}
		if (m_propertyPanel == null || !m_propertyPanel.IsContentOpen)
		{
			return false;
		}
		OnClickEmptyArea();
		return true;
	}

	private bool IsCurrentPetPropertyArea(string areaName)
	{
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.areaName == areaName)
		{
			return string.Equals(pageAreaState.pageName, GetParentPageName(), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool PopPetPropertyArea(string areaName)
	{
		if (!IsCurrentPetPropertyArea(areaName))
		{
			return false;
		}
		UIPageAreaStateMachine.instance.Pop();
		return true;
	}

	private void OnPetPropertyDetailChanged()
	{
		if (m_propertyPanel == null || !m_propertyPanel.IsDetailOpen)
		{
			PopPetPropertyArea("Tip2");
		}
		else if (InputManager.IsEnableGamePad && IsBind && bShow && !m_exitingEdit)
		{
			UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
			string parentPageName = GetParentPageName();
			if (IsCurrentPetPropertyArea("petRightArea") || IsCurrentPetPropertyArea("petLeftArea"))
			{
				instance.PushArea(parentPageName, "Tip", 0, 0);
			}
			if (IsCurrentPetPropertyArea("Tip"))
			{
				instance.PushArea(parentPageName, "Tip2", 0, 0);
			}
		}
	}

	private void OnClickEmptyArea()
	{
		m_propertyPanel?.ShowModuleInfo(show: false, 0uL);
		m_core.EndDrag();
		PopPetPropertyArea("Tip2");
		PopPetPropertyArea("Tip");
	}

	private void HandlePoolCellSelectClick(CellIconPetDuelEntranceNew cell)
	{
		if (!m_core.CheckCanEditFormation())
		{
			return;
		}
		ulong petGuid = cell.PetGuid;
		bool isTrial = cell.IsTrial;
		List<PetDuelEditPetSlot> petsAt = m_core.GetPetsAt(m_core.SelectFormationSlotId);
		if (petsAt == null || m_core.SelectSlotId < 1 || m_core.SelectSlotId > petsAt.Count)
		{
			MJLog.LogError("ModulePetDuelPetEdit 编队数据异常, slot: {0}, selectSlot: {1}", m_core.SelectFormationSlotId, m_core.SelectSlotId, ELogModule.KiboDuel);
			return;
		}
		PetDuelEditPetSlot petDuelEditPetSlot = petsAt.get_Item(m_core.SelectSlotId - 1);
		if (petDuelEditPetSlot.id != 0 && petDuelEditPetSlot.id == petGuid && petDuelEditPetSlot.isTrial == isTrial)
		{
			m_core.OnBtnCancelFormation(m_core.SelectSlotId);
			m_propertyPanel?.ShowModuleInfo(show: false, 0uL);
			m_propertyPanel?.CheckTipsHeight(expand: true);
		}
		else
		{
			if (!m_core.CheckCanUsePet(petGuid, isTrial))
			{
				return;
			}
			if (m_gameMode == PetDuelGameType.Arena && StoreCheckKiboRepeat(isTrial, petGuid, m_core.SelectSlotId, petsAt))
			{
				cell.PlayShakeAnim();
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_11"));
				return;
			}
			GameObject go = (isTrial ? null : cell.GetRaycastGo());
			m_core.ChangePetFormation(petGuid, isTrial);
			m_core.RefreshLeftPetGridLit();
			if (!isTrial)
			{
				m_core.ShowPetProperty(go, petGuid);
			}
		}
	}

	private void HandlePoolCellRemoveClick(CellIconPetDuelEntranceNew cell)
	{
		m_core.OnBtnCancelFormation(cell.SlotId);
		m_propertyPanel?.ShowModuleInfo(show: false, 0uL);
		m_propertyPanel?.CheckTipsHeight(expand: true);
	}

	private void HandleEditFormationCellClick(CellIconPetDuelEntranceNew cell)
	{
		if (m_core.IsDrag)
		{
			return;
		}
		m_core.SelectSlotId = cell.SlotId;
		m_core.SelectPetGuid = cell.PetGuid;
		if (m_formationItems != null)
		{
			for (int i = 0; i < m_formationItems.Count; i++)
			{
				CellIconPetDuelEntranceNewData value = m_formationItems.get_Item(i);
				value.selectSlotId = m_core.SelectSlotId;
				m_formationItems.set_Item(i, value);
			}
			RefreshFormationEditCells();
		}
		if (InputManager.IsEnableGamePad && cell.PetGuid != 0)
		{
			HandleRemoveFromFormationCellClick(cell);
			return;
		}
		if (!cell.IsTrial && cell.PetGuid != 0)
		{
			m_core.ShowPetProperty(cell.GetRaycastGo(), cell.PetGuid);
		}
		else
		{
			m_propertyPanel?.ShowModuleInfo(show: false, 0uL);
			m_propertyPanel?.CheckTipsHeight(expand: true);
		}
		RefreshPoolSelectFrames(m_core.SelectSlotId);
	}

	private void HandleRemoveFromFormationCellClick(CellIconPetDuelEntranceNew cell)
	{
		m_core.OnBtnCancelFormation(cell.SlotId);
		m_propertyPanel?.ShowModuleInfo(show: false, 0uL);
		m_propertyPanel?.CheckTipsHeight(expand: true);
	}

	private void OnFormationEditCellAdd(GameObject go, int index, bool isReload, CellIconPetDuelEntranceNew cell)
	{
		if (cell != null && m_formationItems != null && index >= 0 && index < m_formationItems.Count)
		{
			cell.SetDataContent(m_formationItems.get_Item(index), index);
		}
	}

	private void OnPoolCellAdd(GameObject go, int index, bool isReload, CellIconPetDuelEntranceNew cell)
	{
		if (cell != null && m_poolItems != null && index >= 0 && index < m_poolItems.Count)
		{
			cell.SetDataContent(m_poolItems.get_Item(index), index);
		}
	}

	public void AddTimerOnce(float delay, Action callback)
	{
		if (callback != null)
		{
			if (m_timerComponent == null)
			{
				m_timerComponent = AddComponent<TimerComponent>();
			}
			m_timerComponent.AddTimerOnce((float _) =>
			{
				callback();
			}, delay);
		}
	}

	public int AddTimerRepeat(float interval, Action callback)
	{
		if (callback == null)
		{
			return -1;
		}
		if (m_timerComponent == null)
		{
			m_timerComponent = AddComponent<TimerComponent>();
		}
		return m_timerComponent.AddTimer((float _) =>
		{
			callback();
		}, interval);
	}

	public void RemoveTimer(int timerId)
	{
		m_timerComponent?.RemoveTimer(timerId);
	}

	public void SetFormationEditListData(List<CellIconPetDuelEntranceNewData> items, bool forceRebuild)
	{
		m_formationItems = items;
		if (items == null)
		{
			return;
		}
		bool flag = false;
		if (m_listPlayerPetFormation.ModuleTable != null)
		{
			using Dictionary<int, CellIconPetDuelEntranceNew>.ValueCollection.Enumerator enumerator = m_listPlayerPetFormation.ModuleTable.GetEnumerator();
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				flag = true;
			}
		}
		if (forceRebuild || !flag || m_listPlayerPetFormation.Count != items.Count)
		{
			m_listPlayerPetFormation.Count = 0;
			m_listPlayerPetFormation.Count = items.Count;
		}
		else
		{
			RefreshFormationEditCells();
		}
	}

	public void SetFormationPrepareListData(List<CellIconPetDuelEntranceNewData> items, bool forceRebuild)
	{
	}

	public void RefreshFormationEditCells()
	{
		if (m_formationItems == null)
		{
			return;
		}
		TableComponent<CellIconPetDuelEntranceNew> moduleTable = m_listPlayerPetFormation.ModuleTable;
		if (moduleTable == null)
		{
			return;
		}
		int count = m_formationItems.Count;
		for (int i = 0; i < count; i++)
		{
			if (moduleTable.TryGetCell(i, out var cell))
			{
				cell?.SetDataContent(m_formationItems.get_Item(i), i);
			}
		}
	}

	public void SetPetPoolListData(List<CellIconPetDuelEntranceNewData> items)
	{
		m_poolItems = items;
		if (items != null)
		{
			m_leftPetGrid.Count = 0;
			m_leftPetGrid.Count = items.Count;
		}
	}

	public void SetPetPoolFocusIndex(int focusIndex1Based)
	{
		if (focusIndex1Based > 0)
		{
			m_intPetGridFocusItemIndex.Value = focusIndex1Based;
		}
	}

	public void RefreshPetPoolCells()
	{
		if (m_poolItems == null)
		{
			return;
		}
		TableComponent<CellIconPetDuelEntranceNew> moduleTable = m_leftPetGrid.ModuleTable;
		if (moduleTable == null)
		{
			return;
		}
		int count = m_poolItems.Count;
		for (int i = 0; i < count; i++)
		{
			if (moduleTable.TryGetCell(i, out var cell))
			{
				cell?.SetDataContent(m_poolItems.get_Item(i), i);
			}
		}
	}

	public void RefreshPoolSelectFrames(int selectSlotId)
	{
		TableComponent<CellIconPetDuelEntranceNew> moduleTable = m_leftPetGrid.ModuleTable;
		if (moduleTable == null)
		{
			return;
		}
		foreach (CellIconPetDuelEntranceNew item in moduleTable)
		{
			item?.UpdateSelectSlot(selectSlotId);
		}
	}

	public CellIconPetDuelEntranceNew GetFormationEditCell(int index0Based)
	{
		TableComponent<CellIconPetDuelEntranceNew> moduleTable = m_listPlayerPetFormation.ModuleTable;
		if (moduleTable == null || !moduleTable.TryGetCell(index0Based, out var cell))
		{
			return null;
		}
		return cell;
	}

	public IEnumerable<CellIconPetDuelEntranceNew> EnumFormationEditCells()
	{
		TableComponent<CellIconPetDuelEntranceNew> moduleTable = m_listPlayerPetFormation.ModuleTable;
		if (moduleTable == null)
		{
			yield break;
		}
		foreach (CellIconPetDuelEntranceNew item in moduleTable)
		{
			yield return item;
		}
	}

	public IEnumerable<CellIconPetDuelEntranceNew> EnumPoolCells()
	{
		TableComponent<CellIconPetDuelEntranceNew> moduleTable = m_leftPetGrid.ModuleTable;
		if (moduleTable == null)
		{
			yield break;
		}
		foreach (CellIconPetDuelEntranceNew item in moduleTable)
		{
			yield return item;
		}
	}

	public void SetArenaCostModuleActive(bool active)
	{
		m_moduleKiboDuelArenaNum.Value?.SetActive(active);
	}

	public int GetArenaCostCurNum()
	{
		if (m_moduleKiboDuelArenaNum.Value == null)
		{
			return 0;
		}
		return m_moduleKiboDuelArenaNum.Value.GetCurNum();
	}

	public void SetArenaCostCurNum(int num)
	{
		m_moduleKiboDuelArenaNum.Value?.SetCurNum(num);
	}

	public void SetSaveButtonStateByCost(bool costExceeded, string tip)
	{
		m_activeSavePetEdit.Value = !costExceeded;
		m_activeSavePetEditGrey.Value = costExceeded;
		m_txtSavePetEditTip.Value = tip;
	}

	public void SetCancelEditButtonActive(bool active)
	{
		m_activeBtnCancelEdit.Value = active;
	}

	public void SetFormationSwitchButtonsActive(bool active)
	{
		m_leftBtnActive.Value = active;
		m_rightBtnActive.Value = active;
	}

	public void SetCurFormationName(string text)
	{
		m_txtCurFormationName.Value = text;
	}

	public void SetFilterToggleOn(bool on)
	{
		m_toggleIsOnFilter.Value = on;
	}

	public void SetPetGridSwitchButtonsActive(bool active)
	{
		m_activeBtnPetGridLeft.Value = active;
		m_activeBtnPetGridRight.Value = active;
	}

	public void SetPetPoolEmptyState(bool hasPets)
	{
		m_activeLeftListTips.Value = hasPets;
		m_activeLeftListGridPet.Value = hasPets;
		m_activeLeftPetEmptyTip.Value = !hasPets;
	}

	public void SetBlockClickWhenAnimation(bool active)
	{
		m_activeBlockClickWhenAnimation.Value = active;
	}

	public void InitPetBoxFilterModule(Action<int> onSelectCallback)
	{
		m_modulePetBoxFilter.Value?.InitPetBoxFilterModule(PetBoxFilterEntrance.PetDuel, onSelectCallback);
	}

	public void PetBoxFilterChangeIndexOutside(int index)
	{
		m_modulePetBoxFilter.Value?.ChangeIndexOutside(index);
	}

	public IPetDuelPetPropertyPanel EnsurePetPropertyPanel()
	{
		if (m_propertyPanel != null && m_propertyPanel.IsAlive)
		{
			return m_propertyPanel;
		}
		FormationPetPropertyLdm?.AddToggleModuleDef("moduleFormationPetProperty", "UI/pages/Formation/moduleFormationPetPropertyNew");
		ModuleFormationPetProperty module = null;
		FormationPetPropertyLdm?.SetCurrentModule(this, "moduleFormationPetProperty", "UI/pages/Formation/moduleFormationPetPropertyNew", ELPrefabLoadType.ForceSync, (ModuleFormationPetProperty m) =>
		{
			module = m;
		});
		if (module == null || module.scriptObject == null)
		{
			MJLog.LogError("ModulePetDuelPetEdit 打开 moduleFormationPetProperty 失败", ELogModule.KiboDuel);
			return null;
		}
		RectTransform rectTransform = ((module.bind != null) ? module.bind.GetComponent<RectTransform>("rect_bg") : null);
		if (rectTransform != null)
		{
			rectTransform.pivot = new Vector2(rectTransform.pivot.x, 1f);
		}
		module.scriptObject.DoAction("openDetailBtn");
		module.SetKiboFormationState();
		module.scriptObject.Set("forceDetailExpandRight", value: true);
		m_propertyPanel = new PetPropertyPanelBridge(module);
		m_propertyPanel.SetDetailCallbacks(m_petPropertyDetailChangedAction);
		return m_propertyPanel;
	}

	public void ResetPetPropertyPanel()
	{
		m_propertyPanel?.ClearDetailCallbacks();
		m_propertyPanel = null;
	}

	public void RefreshHeroShow(bool bSwitch)
	{
		Dictionary<int, ulong> curFormationHeroData = m_core.CurFormationHeroData;
		if (curFormationHeroData == null)
		{
			return;
		}
		int selectFormationSlotId = m_core.SelectFormationSlotId;
		long num = (long)(curFormationHeroData.TryGetValue(selectFormationSlotId, out var value) ? value : 0);
		if (num <= 0 || num != m_core.SelectHeroGuid)
		{
			if (num <= 0 && m_core.SelectHeroGuid <= 0)
			{
				m_core.SelectHeroGuid = (long)AzurWorld.heroMgr.GetDefaultHeroGuid();
			}
			if (m_core.SelectHeroGuid <= 0)
			{
				m_core.SelectHeroGuid = num;
			}
			curFormationHeroData.set_Item(selectFormationSlotId, (ulong)m_core.SelectHeroGuid);
		}
	}

	public void RestoreTopBarCloseFunc()
	{
		(parent as IPetDuelPetEditHostPage)?.RestoreTopBarCloseFunc();
	}

	public void SetSnapToItemIndex(int index)
	{
	}

	public void ClearFilter()
	{
	}

	private static List<KiBoDuelStore.TrialPet> BuildTrialPetList(IReadOnlyList<PetDuelEditPetSlot> slots)
	{
		List<KiBoDuelStore.TrialPet> list = new List<KiBoDuelStore.TrialPet>(slots?.Count ?? 0);
		if (slots != null)
		{
			for (int i = 0; i < slots.Count; i++)
			{
				list.Add(new KiBoDuelStore.TrialPet
				{
					isTrial = slots.get_Item(i).isTrial,
					id = slots.get_Item(i).id
				});
			}
		}
		return list;
	}

	private static bool StoreCheckCostCondition(IReadOnlyList<PetDuelEditPetSlot> pets)
	{
		return StoreManager.GetStore<KiBoDuelStore>().CheckCostCondition(BuildTrialPetList(pets));
	}

	private static bool StoreCheckKiboRepeat(bool isTrial, ulong petGuid, int targetSlot, IReadOnlyList<PetDuelEditPetSlot> pets)
	{
		return StoreManager.GetStore<KiBoDuelStore>().CheckKiboRepeat(isTrial, petGuid, targetSlot, BuildTrialPetList(pets));
	}
}
