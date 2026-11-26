using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldElapse;
using Gameplay.Modules.Integrate;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.Tools.RuntimeInspectorNamespace;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysLevelPreparation")]
public class pageAbbysLevelPreparation : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	private const string BTN_ENTER = "btn_enter";

	private const string BTN_REVERT = "btn_revert";

	private const string TXT_ENTERDES = "txt_enterDes";

	private const string MODULE_EDIT_TEAM = "moduleEditTeam";

	private const string POS_HERODRAG = "pos_heroDrag";

	private const string GO_IMG_HERODRAG = "go_imgHeroDrag";

	private const string POS_PETDRAG = "pos_petDrag";

	private const string GO_IMG_PETDRAG = "go_imgPetDrag";

	private const string GO_REVERT_BTN = "go_revertBtn";

	private const string GO_PRESETEDIT_BTN = "go_presetEditBtn";

	private const string BTN_PRESETEDIT = "btn_presetEdit";

	private const string GO_ENTERGAME_BTN = "go_btnEnterGame";

	private const string GO_ENTERGAME_BTNGRAY = "go_btnEnterGameGray";

	private const string BTN_ENTERGAMEGRAY = "btn_enterGameGray";

	private const string BTN_CLEARTEAMEDIT = "btn_clearTeamEdit";

	private const string GO_CLEARTEAMEDIT = "go_clearTeamEdit";

	private LButtonBinderWrap<UnityAction> m_btnEnter;

	private LButtonBinderWrap<UnityAction> m_btnRevert;

	private LTextMeshProUGUIBinderWrap<string> m_txtEnterDes;

	private LDynamicModule m_moduleEditTeam;

	private RectTransformBinderWrapVector2 m_posHeroDrag;

	private GameObjectBinderWrapBool m_goImgHeroDrag;

	private RectTransformBinderWrapVector2 m_posPetDrag;

	private GameObjectBinderWrapBool m_goImgPetDrag;

	private GameObjectBinderWrapBool m_goRevetBtn;

	private GameObjectBinderWrapBool m_goPresetEidtBtn;

	private LButtonBinderWrap<UnityAction> m_btnPresetEidt;

	private GameObjectBinderWrapBool m_goEnterGameBtn;

	private GameObjectBinderWrapBool m_goEnterGameGrayBtn;

	private LButtonBinderWrap<UnityAction> m_btnEnterGameGray;

	private LButtonBinderWrap<UnityAction> m_btnClearTeamEdit;

	private GameObjectBinderWrapBool m_goClearTeamEditBtn;

	private const string RECT_ABBYSLEVELINFO = "rect_abbysLevelInfo";

	private const string RECT_ABBYSLEVELTEAM = "rect_abbysLevelTeam";

	private const string RECT_BOARD = "rect_board";

	private const string RECT_PETCELL = "rect_petCell";

	private const string RECT_MODULEEDITTEAM = "rect_moduleEditTeam";

	private const string IMG_DRAG = "img_drag";

	private const string LAYER_ROLE = "layer_role";

	private const string LAYER_PET = "layer_pet";

	private RectTransform m_rectAbbysLevelInfo;

	private RectTransform m_rectAbbysLevelTeam;

	private RectTransform m_rectBoard;

	private RectTransform m_rectPetCell;

	private LImage m_imgDrag;

	private const int ROLE_COUNT = 3;

	private const int PET_DARGINITPOS = 9999;

	private TDAbbysLevel m_levelCfg;

	private AbbysStore m_abbysStore;

	private moduleAbbysLevelInfo m_moduleAbbysLevelInfo;

	private moduleAbbysLevelTeam m_moduleAbbysLevelTeam;

	private int m_level;

	private const ETimePauseTypeFlag ABYSS_RECONFIGURE_PAUSE_FLAG = ETimePauseTypeFlag.SpecialUI;

	private uint m_curRotationId;

	private LImageCacheComponent m_imageCache;

	private CellPixelPetFormation m_petCell;

	private bool m_isCanEdit;

	private bool m_isAbyssReconfigure;

	private bool m_isEnteringAbyss;

	private bool m_hasReconfiguredBattleStarted;

	private long m_reconfigureBattleSnapshotVersion;

	private bool m_isQuittingForRotation;

	private int m_editLastSlotIndex = -1;

	private int m_editLastTeamIndex = -1;

	private bool m_isInitTeam;

	private bool m_isBackMain;

	public int m_editLastMode = -1;

	private ulong m_guid;

	private bool m_isCanDrag;

	private cellAbbysRoleItem cellEditDrag;

	private const string DEFAULT_AREA_NAME = "PreparationArea";

	private const string PRESET_TEAM_AREA_NAME = "PreparationPresetTeam";

	private const string BUFF_AREA_NAME = "PreparationBuff";

	private const string ModuleTeamEditPath = "UI/CommonModules/moduleCommonTeamEdit";

	private const string ModulePresetTeamPath = "UI/CommonModules/moduleCommonPresetTeam";

	private const string ModuleAbbysBuffEditPath = "UI/Pages/Abbys/Module/moduleAbbysBuffEdit";

	private UIModule m_crtModule;

	public bool IsAbyssReconfigure => m_isAbyssReconfigure;

	public bool ShouldSaveTeamData
	{
		get
		{
			if (m_isAbyssReconfigure && !m_hasReconfiguredBattleStarted)
			{
				if (m_isEnteringAbyss)
				{
					return m_abbysStore.GetDungeonFormationSnapshotVersion((AbyssModeType)m_levelCfg.mode, (uint)m_levelCfg.id) > m_reconfigureBattleSnapshotVersion;
				}
				return false;
			}
			return true;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnEnter = new LButtonBinderWrap<UnityAction>("btn_enter", bind);
		m_btnRevert = new LButtonBinderWrap<UnityAction>("btn_revert", bind);
		m_txtEnterDes = new LTextMeshProUGUIBinderWrap<string>("txt_enterDes", bind);
		m_posHeroDrag = new RectTransformBinderWrapVector2("pos_heroDrag", bind);
		m_goImgHeroDrag = new GameObjectBinderWrapBool("go_imgHeroDrag", bind);
		m_posPetDrag = new RectTransformBinderWrapVector2("pos_petDrag", bind);
		m_goImgPetDrag = new GameObjectBinderWrapBool("go_imgPetDrag", bind);
		m_goRevetBtn = new GameObjectBinderWrapBool("go_revertBtn", bind);
		m_goPresetEidtBtn = new GameObjectBinderWrapBool("go_presetEditBtn", bind);
		m_btnPresetEidt = new LButtonBinderWrap<UnityAction>("btn_presetEdit", bind);
		m_goEnterGameBtn = new GameObjectBinderWrapBool("go_btnEnterGame", bind);
		m_goEnterGameGrayBtn = new GameObjectBinderWrapBool("go_btnEnterGameGray", bind);
		m_btnEnterGameGray = new LButtonBinderWrap<UnityAction>("btn_enterGameGray", bind);
		m_btnClearTeamEdit = new LButtonBinderWrap<UnityAction>("btn_clearTeamEdit", bind);
		m_goClearTeamEditBtn = new GameObjectBinderWrapBool("go_clearTeamEdit", bind);
		m_imgDrag = bind.GetComponent<LImage>("img_drag");
		m_rectAbbysLevelInfo = bind.GetComponent<RectTransform>("rect_abbysLevelInfo");
		m_rectAbbysLevelTeam = bind.GetComponent<RectTransform>("rect_abbysLevelTeam");
		m_rectBoard = bind.GetComponent<RectTransform>("rect_board");
		m_moduleEditTeam = bind.Get<LDynamicModule>("moduleEditTeam");
		m_rectPetCell = bind.GetComponent<RectTransform>("rect_petCell");
		m_petCell = AddModule<CellPixelPetFormation, GameObject>(this, m_rectPetCell.gameObject);
	}

	private void InitPage()
	{
		TDAbbysBuff abbysBuff = default;
		switch ((AbyssModeType)m_levelCfg.mode)
		{
		case AbyssModeType.AbyssModeNewer:
		case AbyssModeType.AbyssModePersistant:
			abbysBuff = TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetData(m_levelCfg.buffId);
			break;
		case AbyssModeType.AbyssModeRotation:
			abbysBuff = TDBaseTable<TDAbbysBuffTable, TDAbbysBuff, int>.GetData(m_abbysStore.GetRotateModeTimeCfg().buff);
			break;
		}
		AbyssModeType mode = (AbyssModeType)m_levelCfg.mode;
		uint id = (uint)m_levelCfg.id;
		List<AbbysChallengeData> list = m_abbysStore.AbbysLevelData.GetSingleLevelInfo(mode, id)?.challengeData;
		if (mode == AbyssModeType.AbyssModeRotation && !HasTeamMember(list))
		{
			list = null;
		}
		List<AbbysChallengeData> lastLevelTeamIndex = GetLastLevelTeamIndex();
		bool flag = m_abbysStore.TryGetInterRoomProgress(out var mode2, out var levelId, out var roadIndex) && mode2 == mode && levelId == id;
		m_isCanEdit = m_isAbyssReconfigure || !flag;
		m_moduleAbbysLevelInfo.InitModule(m_levelCfg, abbysBuff, m_level);
		if (!m_isInitTeam)
		{
			m_moduleAbbysLevelTeam.InitModule(m_levelCfg, list, lastLevelTeamIndex, m_level, m_isCanEdit, roadIndex);
		}
		_ = TDWordsTable.GetData("ui_notice_abbys_levelsub_name").words.value;
		m_goRevetBtn.Value = !m_isAbyssReconfigure && !m_isCanEdit;
		m_goPresetEidtBtn.Value = m_isCanEdit;
		m_posPetDrag.Value = Vector2.one * 9999f;
		m_posHeroDrag.Value = Vector2.one * 9999f;
		m_goImgPetDrag.Value = true;
		m_goImgHeroDrag.Value = true;
		m_isInitTeam = true;
		RefreshSlotUI();
		if ((bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName("Group1", "Default", bDispatchEvent: true);
		}
	}

	private List<AbbysChallengeData> GetLastLevelTeamIndex()
	{
		List<AbbysChallengeData> list = null;
		AbyssModeType mode = (AbyssModeType)m_levelCfg.mode;
		int num = m_level - 1;
		if (num <= 0)
		{
			if (mode != AbyssModeType.AbyssModeRotation)
			{
				return null;
			}
			return m_abbysStore.AbbysLevelData.lastRotationHeros;
		}
		if (mode != AbyssModeType.AbyssModeRotation)
		{
			TDAbbysMode data = TDBaseTable<TDAbbysModeTable, TDAbbysMode, int>.GetData(m_levelCfg.mode);
			return m_abbysStore.AbbysLevelData.GetSingleLevelInfo(mode, (uint)data.level.get_Item(num - 1))?.challengeData;
		}
		TDAbbysTime rotateModeTimeCfg = m_abbysStore.GetRotateModeTimeCfg();
		return m_abbysStore.AbbysLevelData.GetSingleLevelInfo(mode, (uint)rotateModeTimeCfg.level.get_Item(num - 1))?.challengeData;
	}

	private static bool HasTeamMember(List<AbbysChallengeData> challengeDataList)
	{
		if (challengeDataList == null)
		{
			return false;
		}
		for (int i = 0; i < challengeDataList.Count; i++)
		{
			AbbysChallengeData abbysChallengeData = challengeDataList.get_Item(i);
			if (abbysChallengeData?.teamSlots == null)
			{
				continue;
			}
			for (int j = 0; j < abbysChallengeData.teamSlots.Count; j++)
			{
				TeamSlotData teamSlotData = abbysChallengeData.teamSlots.get_Item(j);
				if (teamSlotData != null && (teamSlotData.heroGuid != 0 || teamSlotData.petGuid != 0))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void Created()
	{
		m_moduleAbbysLevelInfo = AddModule<moduleAbbysLevelInfo, GameObject>(this, m_rectAbbysLevelInfo.gameObject);
		m_moduleAbbysLevelTeam = AddModule<moduleAbbysLevelTeam, GameObject>(this, m_rectAbbysLevelTeam.gameObject);
		m_abbysStore = StoreManager.GetStore<AbbysStore>();
		m_btnEnter.Add = OnClickEnterGame;
		m_btnRevert.Add = OnClickRevertGame;
		m_btnPresetEidt.Add = onClickPresetTeam;
		m_btnEnterGameGray.Add = OnClickEnterGameGray;
		m_btnClearTeamEdit.Add = OnClearTeamEdit;
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.AbbysEditTeam, OnOpenEditTeam);
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.LevelInfoUpdate, OnLevelInfoUpdate);
		AzurWorld.abbysManager.RegisterEvent(EAbbysEvents.AbbysSoltUIChange, OnSlotUIChange);
		EventAdapter<EPetStoreEvent>.instance.RegisterEvent(EPetStoreEvent.removePet, OnPetRemoved);
		m_abbysStore.currtenEditTeamIndex = -1;
		m_curRotationId = (m_abbysStore.AbbysLevelData?.rotationModeBaseData?.rotation_id).GetValueOrDefault();
		m_imageCache = new LImageCacheComponent(3);
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		m_isAbyssReconfigure = false;
		m_isEnteringAbyss = false;
		m_hasReconfiguredBattleStarted = false;
		m_isQuittingForRotation = false;
		if (options is ArgsCellAbbysLevelOptions argsCellAbbysLevelOptions)
		{
			m_levelCfg = argsCellAbbysLevelOptions.levelCfg;
			m_level = argsCellAbbysLevelOptions.level;
			m_isAbyssReconfigure = argsCellAbbysLevelOptions.IsAbyssReconfigure;
			if (m_isAbyssReconfigure)
			{
				m_isInitTeam = false;
			}
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		SetCurTeamInfo();
		if (m_isAbyssReconfigure)
		{
			m_reconfigureBattleSnapshotVersion = m_abbysStore.GetDungeonFormationSnapshotVersion((AbyssModeType)m_levelCfg.mode, (uint)m_levelCfg.id);
			RestoreAbyssBattleFormation();
		}
		RegisterModule();
		InitPage();
		PauseAbyssBattleForReconfigure();
		configTouch("+");
	}

	public override void OnClose()
	{
		if (m_isAbyssReconfigure && !ShouldSaveTeamData && !m_isQuittingForRotation)
		{
			RestoreAbyssBattleFormation();
		}
		base.OnClose();
		ResetCurTeamInfo();
		m_abbysStore.currtenEditTeamIndex = -1;
		HideModule();
		ResumeAbyssBattleForReconfigure();
		m_imageCache?.Destroy();
		configTouch("-");
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.AbbysEditTeam, OnOpenEditTeam);
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.LevelInfoUpdate, OnLevelInfoUpdate);
		AzurWorld.abbysManager.UnregisterEvent(EAbbysEvents.AbbysSoltUIChange, OnSlotUIChange);
		EventAdapter<EPetStoreEvent>.instance.UnregisterEvent(EPetStoreEvent.removePet, OnPetRemoved);
	}

	public void configTouch(string operatorStr)
	{
		if (operatorStr == "+")
		{
			ScreenTouch.OnUI_LongTapStart += OnUI_TouchHandle;
			ScreenTouch.OnUI_LongTapEnd += OnUI_ClickHandle;
			ScreenTouch.OnUI_Drag += OnUI_DragHandle;
			ScreenTouch.OnUI_DragEnd += OnUI_DragEndHandle;
			ScreenTouch.OnUI_TouchEnd += OnUI_ClickHandle;
			ScreenTouch.OnUI_PinchEnd += OnUI_ClickHandle;
			ScreenTouch.OnUI_Click += OnUI_ClickHandle;
		}
		else
		{
			ScreenTouch.OnUI_LongTapStart -= OnUI_TouchHandle;
			ScreenTouch.OnUI_LongTapEnd -= OnUI_ClickHandle;
			ScreenTouch.OnUI_Drag -= OnUI_DragHandle;
			ScreenTouch.OnUI_DragEnd -= OnUI_DragEndHandle;
			ScreenTouch.OnUI_TouchEnd -= OnUI_ClickHandle;
			ScreenTouch.OnUI_PinchEnd -= OnUI_ClickHandle;
			ScreenTouch.OnUI_Click -= OnUI_ClickHandle;
		}
	}

	private void OnUI_ClickHandle(Gesture gesture)
	{
		if (gesture != null && !(gesture.go == null))
		{
			FinalizeDrag();
		}
	}

	private void OnUI_DragHandle(Gesture gesture)
	{
		if ((gesture != null || m_isCanDrag) && m_guid != 0L && ScreenToLocalPoint(gesture.position, out var localPos))
		{
			ETeamEditMode dragSlot = cellEditDrag.DragSlot;
			if (dragSlot == ETeamEditMode.Hero)
			{
				m_posHeroDrag.Value = new Vector3(localPos.x, localPos.y, 0f);
			}
			if (dragSlot == ETeamEditMode.Pet)
			{
				m_posPetDrag.Value = new Vector3(localPos.x, localPos.y, 0f);
			}
		}
	}

	private void OnUI_TouchHandle(Gesture gesture)
	{
		if (gesture == null || gesture.go == null)
		{
			return;
		}
		ETeamEditMode eTeamEditMode = ETeamEditMode.None;
		ulong guid = 0uL;
		ulong guid2 = 0uL;
		cellEditDrag = getEditorHoldInfo(gesture.go);
		if (cellEditDrag != null)
		{
			eTeamEditMode = cellEditDrag.DragSlot;
			if (eTeamEditMode == ETeamEditMode.Hero)
			{
				guid = cellEditDrag.HeroGuid;
			}
			if (eTeamEditMode == ETeamEditMode.Pet)
			{
				guid2 = cellEditDrag.PetGuid;
			}
			m_isCanDrag = true;
			switch (eTeamEditMode)
			{
			case ETeamEditMode.Hero:
				OnLongPressTouchHandle(gesture, guid, eTeamEditMode);
				break;
			case ETeamEditMode.Pet:
				OnLongPressTouchHandle(gesture, guid2, eTeamEditMode);
				break;
			case ETeamEditMode.None:
				break;
			}
		}
	}

	private void OnLongPressTouchHandle(Gesture gesture, ulong guid, ETeamEditMode mode)
	{
		Vector2 touchPos = Vector2.zero;
		ScreenToLocalPoint(gesture.position, out touchPos);
		Action callback = () =>
		{
			if (!m_isCanDrag)
			{
				SetTeamListDragable(canDrag: true);
			}
			else
			{
				SetTeamListDragable(canDrag: false);
				m_guid = guid;
				showDragImg(isShow: true, touchPos, mode);
			}
		};
		AzurWorld.FlymsgManager.StartLongPress(gesture, 0.5f, callback);
	}

	private void OnUI_DragEndHandle(Gesture gesture)
	{
		if (gesture != null && !(gesture.go == null) && m_guid != 0L)
		{
			cellAbbysRoleItem editorHoldInfo = getEditorHoldInfo(gesture.GetCurrentFirstPickedUIElement(), isChange: true);
			cellAbbysRoleItem editorHoldInfo2 = getEditorHoldInfo(gesture.go);
			if (editorHoldInfo == null || editorHoldInfo2 == null)
			{
				FinalizeDrag();
				return;
			}
			HandleDragSwap(editorHoldInfo2, editorHoldInfo);
			RefreshModulesAfterDrag(editorHoldInfo2, editorHoldInfo);
			FinalizeDrag();
		}
	}

	private void HandleDragSwap(cellAbbysRoleItem source, cellAbbysRoleItem target)
	{
		switch (source.DragSlot)
		{
		case ETeamEditMode.Hero:
			SwapHero(source, target);
			break;
		case ETeamEditMode.Pet:
			SwapPet(source, target);
			break;
		}
	}

	private void SwapHero(cellAbbysRoleItem source, cellAbbysRoleItem target)
	{
		ulong heroGuid = source.HeroGuid;
		ulong heroGuid2 = target.HeroGuid;
		bool flag = source.TeamIndex != target.TeamIndex;
		OnRefreshPetUIByHeroGuid(heroGuid, target, isTeam: true);
		source.RefreshHeroUI(flag ? 0 : heroGuid2);
		target.RefreshHeroUI(heroGuid);
	}

	private void SwapPet(cellAbbysRoleItem source, cellAbbysRoleItem target)
	{
		ulong petGuid = source.PetGuid;
		ulong petGuid2 = target.PetGuid;
		bool flag = source.TeamIndex != target.TeamIndex;
		source.RefreshPetUI(flag ? 0 : petGuid2);
		target.RefreshPetUI(petGuid);
	}

	private void RefreshModulesAfterDrag(cellAbbysRoleItem source, cellAbbysRoleItem target)
	{
		if (m_crtModule == null)
		{
			return;
		}
		bool flag = source.TeamIndex != target.TeamIndex;
		bool flag2 = source.SlotIndex != target.SlotIndex;
		UIModule crtModule = m_crtModule;
		if (!(crtModule is moduleCommonTeamEdit))
		{
			if (crtModule is ModuleCommonPresetTeam && (flag | flag2))
			{
				((ModuleCommonPresetTeam)m_crtModule).RefreshCells();
			}
		}
		else if (flag)
		{
			((moduleCommonTeamEdit)m_crtModule).RefreshCellsTeamShow();
		}
	}

	private void FinalizeDrag()
	{
		showDragImg(isShow: false, Vector2.zero, ETeamEditMode.None);
	}

	public void RefreshSlotUI(GameObject target, ulong ugui)
	{
		if (target == null || ugui == 0L)
		{
			return;
		}
		cellAbbysRoleItem editorHoldInfo = getEditorHoldInfo(target, isChange: true);
		moduleCommonTeamEdit moduleCommonTeamEdit2 = m_crtModule as moduleCommonTeamEdit;
		if (editorHoldInfo == null)
		{
			return;
		}
		if (moduleCommonTeamEdit2.EditMode == ETeamEditMode.Hero)
		{
			OnRefreshPetUIByHeroGuid(ugui, editorHoldInfo);
			ulong heroGuid = 0uL;
			cellAbbysRoleItem heroSlotUIByGuid = m_moduleAbbysLevelTeam.GetHeroSlotUIByGuid(ugui);
			if (heroSlotUIByGuid != null && heroSlotUIByGuid.HeroGuid != 0 && heroSlotUIByGuid.TeamIndex == editorHoldInfo.TeamIndex)
			{
				heroGuid = editorHoldInfo.HeroGuid;
			}
			heroSlotUIByGuid?.RefreshHeroUI(heroGuid);
			editorHoldInfo.RefreshHeroUI(ugui);
		}
		if (moduleCommonTeamEdit2.EditMode == ETeamEditMode.Pet)
		{
			ulong petGuid = 0uL;
			cellAbbysRoleItem petSlotUIByGuid = m_moduleAbbysLevelTeam.GetPetSlotUIByGuid(ugui);
			if (petSlotUIByGuid != null && petSlotUIByGuid.PetGuid != 0 && petSlotUIByGuid.TeamIndex == editorHoldInfo.TeamIndex)
			{
				petGuid = editorHoldInfo.PetGuid;
			}
			petSlotUIByGuid?.RefreshPetUI(petGuid);
			editorHoldInfo.RefreshPetUI(ugui);
		}
	}

	private void OnRefreshPetUIByHeroGuid(ulong guid, cellAbbysRoleItem cellEditTarget, bool isTeam = false)
	{
		ulong heroPetGuid = AzurWorld.heroMgr.GetHeroPetGuid(guid);
		if (heroPetGuid != 0L)
		{
			cellAbbysRoleItem petSlotUIByGuid = m_moduleAbbysLevelTeam.GetPetSlotUIByGuid(heroPetGuid);
			bool flag = petSlotUIByGuid != null && petSlotUIByGuid.HeroGuid == guid;
			if (isTeam ? flag : ((petSlotUIByGuid == null) | flag))
			{
				OnExchangePetGuid(cellEditTarget, petSlotUIByGuid, heroPetGuid, isTeam);
			}
		}
	}

	private void OnExchangePetGuid(cellAbbysRoleItem cellEditTarget, cellAbbysRoleItem cellEdit, ulong petGuid, bool isTeam)
	{
		if (cellEdit != null)
		{
			ulong petGuid2 = ((cellEditTarget.TeamIndex != cellEdit.TeamIndex) ? 0 : cellEditTarget.PetGuid);
			cellEdit?.RefreshPetUI(petGuid2);
		}
		cellEditTarget.RefreshPetUI(petGuid);
	}

	private void SetTeamListDragable(bool canDrag)
	{
		if (m_crtModule is moduleCommonTeamEdit moduleCommonTeamEdit2)
		{
			moduleCommonTeamEdit2.SetListDragable(canDrag);
		}
	}

	private void showDragImg(bool isShow, Vector2 pos, ETeamEditMode mode)
	{
		if (!m_isCanDrag)
		{
			return;
		}
		if (isShow)
		{
			switch (mode)
			{
			case ETeamEditMode.Hero:
				ShowHeroIcon(m_guid);
				m_posHeroDrag.Value = new Vector3(pos.x, pos.y, 0f);
				break;
			case ETeamEditMode.Pet:
				ShowPetIcon(m_guid);
				m_posPetDrag.Value = new Vector3(pos.x, pos.y, 0f);
				break;
			}
		}
		else
		{
			m_guid = 0uL;
			m_isCanDrag = false;
			cellEditDrag = null;
			SetTeamListDragable(canDrag: true);
		}
		if (!isShow)
		{
			m_posPetDrag.Value = Vector2.one * 9999f;
			m_posHeroDrag.Value = Vector2.one * 9999f;
		}
	}

	private bool ScreenToLocalPoint(Vector2 screenPos, out Vector2 localPos)
	{
		localPos = Vector2.zero;
		if (m_rectBoard == null)
		{
			return false;
		}
		return RectTransformUtility.ScreenPointToLocalPointInRectangle(m_rectBoard, screenPos, CameraManager.uiCamera, out localPos);
	}

	private cellAbbysRoleItem getEditorHoldInfo(GameObject go, bool isChange = false)
	{
		if (go == null)
		{
			return null;
		}
		return m_moduleAbbysLevelTeam.getEditorHoldInfo(go, isChange);
	}

	private void ShowHeroIcon(ulong guid)
	{
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(guid);
		int configId;
		if (hero == null)
		{
			if (EntityManager.GetAliveEntityByUUID(guid) == null)
			{
				return;
			}
			configId = EntityManager.GetAliveEntityByUUID(guid).entity.data.configId;
		}
		else
		{
			configId = hero.configId;
		}
		if (!TDBaseTable<TDCharVoiceWordsBattleTable, TDCharVoiceWordsBattle, int>.GetData(configId).Equals(null) && configId != 0)
		{
			string img_head = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(guid, configId)).avatarTexture[1];
			InsertArray(configId, img_head);
		}
	}

	private void InsertArray(int _heroId, string img_head)
	{
		int defaultHeroId = GetDefaultHeroId();
		if (_heroId == defaultHeroId)
		{
			PhotoManager.ReleaseTexture(m_imgDrag.GetTexture() as Texture2D);
			GameObject t = m_imgDrag.gameObject;
			LuaShitManager.PhotoManager.DoAction<object, GameObject, object, int>("fillMainHead", bind, t, null, 6);
		}
		else
		{
			m_imgDrag.SetSprite(m_imageCache.GetSprite(img_head));
		}
	}

	private int GetDefaultHeroId()
	{
		ulong defaultHeroGuid = AzurWorld.heroMgr.GetDefaultHeroGuid();
		return AzurWorld.heroMgr.GetHero().get_Item(defaultHeroGuid)?.configId ?? TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_FEMALE"));
	}

	public void ShowPetIcon(ulong petGuid)
	{
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		if (petGuid != 0 && pet != null)
		{
			m_petCell.SyncBindData(5, pet.configId, petGuid);
		}
		else
		{
			m_petCell.SyncBindData(5, 0, 0uL);
		}
		m_petCell.RefreshView();
	}

	private void OnSlotUIChange(EAbbysEvents id, VarList args)
	{
		RefreshSlotUI();
	}

	private void OnPetRemoved(EPetStoreEvent id, VarList args)
	{
		if (m_levelCfg == null || m_moduleAbbysLevelTeam == null)
		{
			return;
		}
		PetStore store = StoreManager.GetStore<PetStore>();
		for (int i = 0; i < m_levelCfg.dungeonId.Count; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				cellAbbysRoleItem slotUIByIndex = m_moduleAbbysLevelTeam.GetSlotUIByIndex(i, j);
				if (slotUIByIndex != null && slotUIByIndex.PetGuid != 0L && store.GetPet(slotUIByIndex.PetGuid) == null)
				{
					slotUIByIndex.RefreshPetUI(0uL);
				}
			}
		}
	}

	private void RefreshSlotUI()
	{
		bool flag = !m_abbysStore.HasInterRoomProgress() || m_abbysStore.IsAbyssProgressLevel((AbyssModeType)m_levelCfg.mode, (uint)m_levelCfg.id);
		bool flag2 = m_moduleAbbysLevelTeam.CheckHaveHero() & flag;
		bool value = m_moduleAbbysLevelTeam.CheckHaveData() && m_isCanEdit;
		m_goEnterGameBtn.Value = flag2;
		m_goEnterGameGrayBtn.Value = !flag2;
		m_goClearTeamEditBtn.Value = value;
	}

	private void OnLevelInfoUpdate(EAbbysEvents id, VarList args)
	{
		InitPage();
	}

	public void onClickPresetTeam()
	{
		if (TryHandleRotationExpired() || (m_crtModule != null && m_crtModule is ModuleCommonPresetTeam))
		{
			return;
		}
		if (m_crtModule is moduleCommonTeamEdit moduleCommonTeamEdit2)
		{
			moduleCommonTeamEdit2.ResetSortFilterState();
		}
		RegisterModuleInternal<ModuleCommonPresetTeam>("ModuleCommonPresetTeam", "UI/CommonModules/moduleCommonPresetTeam");
		SetOpenModuleUIState(state: false);
		if (m_abbysStore.currtenEditTeamIndex == -1)
		{
			m_abbysStore.currtenEditTeamIndex = 0;
		}
		else
		{
			m_moduleAbbysLevelTeam.OnSetCellSelectState(m_abbysStore.currtenEditTeamIndex, state: false);
		}
		m_moduleAbbysLevelTeam.OnSetCellSelectState(m_abbysStore.currtenEditTeamIndex, state: true);
		if (m_crtModule is ModuleCommonPresetTeam moduleCommonPresetTeam)
		{
			ModuleCommonPresetTeamParams moduleCommonPresetTeamParams = new ModuleCommonPresetTeamParams();
			moduleCommonPresetTeamParams.closeAction = HideModule;
			moduleCommonPresetTeamParams.usePresetTeam = m_abbysStore.OnUsePresetTeam;
			moduleCommonPresetTeamParams.getPresetTeamIndex = m_abbysStore.GetGroupTeamIndex;
			moduleCommonPresetTeamParams.getTeamIndexByGuid = m_abbysStore.GetTeamIndexByGUID;
			moduleCommonPresetTeamParams.editType = ETeamEditGroupType.Multiple;
			moduleCommonPresetTeam.InitData(moduleCommonPresetTeamParams);
			m_abbysStore.editPresetTeam = true;
		}
		m_moduleAbbysLevelTeam.SetSlotLightUI(state: false);
		m_moduleAbbysLevelTeam.OnHideCellAllBuffLightState();
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState)
		{
			if (pageAreaState.areaName != "PreparationArea")
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(name, "PreparationArea", isReplace: true);
			}
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "PreparationArea" })
			{
				UIPageAreaStateMachine.instance.PushArea(name, "PreparationPresetTeam");
			}
		}
	}

	public void OnClickBuffEdit()
	{
		if (TryHandleRotationExpired())
		{
			return;
		}
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "PreparationArea" })
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "PreparationBuff", isReplace: true);
		}
		if (m_editLastTeamIndex == m_abbysStore.currtenEditTeamIndex && m_crtModule != null && m_crtModule is moduleAbbysBuffEdit)
		{
			return;
		}
		if (m_crtModule is moduleCommonTeamEdit moduleCommonTeamEdit2)
		{
			moduleCommonTeamEdit2.ResetSortFilterState();
		}
		RegisterModuleInternal<moduleAbbysBuffEdit>("ModuleAbbysBuffEdit", "UI/Pages/Abbys/Module/moduleAbbysBuffEdit");
		SetOpenModuleUIState(state: false);
		if (m_crtModule is moduleAbbysBuffEdit moduleAbbysBuffEdit2)
		{
			moduleAbbysBuffEditParams moduleAbbysBuffEditParams2 = new moduleAbbysBuffEditParams();
			moduleAbbysBuffEditParams2.m_abbysLevel = m_level;
			moduleAbbysBuffEditParams2.m_abbysTeam = m_abbysStore.currtenEditTeamIndex;
			moduleAbbysBuffEditParams2.m_closeAction = HideModule;
			moduleAbbysBuffEdit2.InitData(moduleAbbysBuffEditParams2);
			if ((bool)inputActionBinding)
			{
				inputActionBinding.SetBottomCutsGroupInitName("Group2", "Default", bDispatchEvent: true);
			}
			m_editLastTeamIndex = m_abbysStore.currtenEditTeamIndex;
		}
		m_moduleAbbysLevelTeam.OnHideCellAllBuffLightState();
		m_moduleAbbysLevelTeam.SetSlotLightUI(state: false);
		ClosePresetTeam();
	}

	private void OnClickRevertGame()
	{
		if (TryHandleRotationExpired())
		{
			return;
		}
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_abyss_notice_reset_desc");
		pageCommonTipParams.confirmCallback = () =>
		{
			if (!TryHandleRotationExpired())
			{
				StoreManager.GetStore<AbbysStore>().ReqAbyssChallengeReset((AbyssModeType)m_levelCfg.mode, (uint)m_levelCfg.id, (int errorCode, object msgData) =>
				{
					m_abbysStore.AbbysRootNode.GetModeNode((AbyssModeType)m_levelCfg.mode).DeleteLevelNode(m_level);
					m_abbysStore.ClearAbyssProgress();
				});
			}
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnClickEnterGame()
	{
		if (TryHandleRotationExpired())
		{
			return;
		}
		bool flag = m_levelCfg.mode == 3;
		bool flag2 = m_moduleAbbysLevelTeam.CheckSoltIsAllEquip();
		bool flag3 = !flag || m_moduleAbbysLevelTeam.CheckRotationModeBuff();
		bool flag4 = m_moduleAbbysLevelTeam.CheckPetCarryRole();
		if (flag2 & flag3 & flag4)
		{
			PrepareForEnterAbyss();
			EnterGame();
			return;
		}
		if (!flag3 & flag)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_notice_abbys_tip5"));
			return;
		}
		if (!flag4)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("residual_code_pagequickformation_03"));
			return;
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_notice_abbys_tip2");
		pageCommonTipParams.confirmCallback = () =>
		{
			if (!TryHandleRotationExpired())
			{
				PrepareForEnterAbyss();
				EnterGame();
			}
		};
		pageCommonTipParams.cancelCallback = OnIncompleteFormationTipClosed;
		pageCommonTipParams.closeCallback = OnIncompleteFormationTipClosed;
		pageCommonTipParams.pageClosedCallback = OnIncompleteFormationTipClosed;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnIncompleteFormationTipClosed()
	{
		TryHandleRotationExpired();
	}

	private void SetOpenModuleUIState(bool state)
	{
		AzurWorld.IntegrateMgr.TopBarModule.setTopBarVisible(state);
		m_rectAbbysLevelInfo.gameObject.SetActive(state);
	}

	private void OnClickEnterGameGray()
	{
		if (!TryHandleRotationExpired())
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_team_arrayEmpty"));
		}
	}

	private void OnClearTeamEdit()
	{
		if (TryHandleRotationExpired())
		{
			return;
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		string value = TDWordsTable.GetValue("ui_abyss_teamclear_confirm");
		pageCommonTipParams.txtContent = value;
		pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_abyss_teamclear_des");
		pageCommonTipParams.confirmCallback = () =>
		{
			if (!TryHandleRotationExpired())
			{
				m_moduleAbbysLevelTeam.ResetTeamItem();
				if (m_crtModule != null && m_crtModule is ModuleCommonPresetTeam moduleCommonPresetTeam)
				{
					moduleCommonPresetTeam.RevertTeamData();
				}
			}
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void PrepareForEnterAbyss()
	{
		m_isEnteringAbyss = true;
		ClearCurrentEditModule();
	}

	private void EnterGame()
	{
		if (!TryHandleRotationExpired())
		{
			if (m_isAbyssReconfigure)
			{
				m_abbysStore.ReqResetInterRoomProgress(OnResetReconfigureInterRoomProgress);
			}
			else
			{
				m_abbysStore.TryStartAbyssChallenge(m_levelCfg, m_level);
			}
		}
	}

	private void OnResetReconfigureInterRoomProgress(int errorCode, object msgData)
	{
		if (m_isEnteringAbyss)
		{
			if (errorCode != 0)
			{
				m_isEnteringAbyss = false;
			}
			else if (!TryHandleRotationExpired() && !m_abbysStore.TryStartAbyssChallenge(m_levelCfg, m_level, OnReconfiguredBattleStarted, preferRuntimeNode: true, needRestoreMainUI: false))
			{
				m_isEnteringAbyss = false;
			}
		}
	}

	private void OnReconfiguredBattleStarted()
	{
		if (m_isEnteringAbyss)
		{
			m_hasReconfiguredBattleStarted = true;
		}
	}

	private void OnOpenEditTeam(EAbbysEvents id, VarList args)
	{
		if (TryHandleRotationExpired())
		{
			return;
		}
		m_abbysStore.editTeamMode = args.GetInt(0);
		m_abbysStore.currtenEditTeamIndex = args.GetInt(1);
		m_abbysStore.editSlotIndex = args.GetInt(2);
		object obj = args.GetObject(3);
		SetOpenModuleUIState(state: false);
		if (m_abbysStore.editTeamMode == 3)
		{
			OnClickBuffEdit();
		}
		else
		{
			ulong initGuid = 0uL;
			if (m_abbysStore.editSlotIndex >= 0)
			{
				cellAbbysRoleItem slotUIByIndex = m_moduleAbbysLevelTeam.GetSlotUIByIndex(m_abbysStore.currtenEditTeamIndex, m_abbysStore.editSlotIndex);
				if (slotUIByIndex != null)
				{
					if (m_abbysStore.editTeamMode == 1)
					{
						initGuid = slotUIByIndex.HeroGuid;
					}
					else if (m_abbysStore.editTeamMode == 2)
					{
						initGuid = slotUIByIndex.PetGuid;
					}
				}
			}
			onEditTeam(m_abbysStore.editTeamMode, initGuid);
		}
		m_editLastMode = m_abbysStore.editTeamMode;
	}

	private void RegisterModule()
	{
		m_moduleEditTeam.AddToggleModuleDef("moduleCommonTeamEdit", "UI/CommonModules/moduleCommonTeamEdit");
		m_moduleEditTeam.AddToggleModuleDef("ModuleCommonPresetTeam", "UI/CommonModules/moduleCommonPresetTeam");
		m_moduleEditTeam.AddToggleModuleDef("ModuleAbbysBuffEdit", "UI/Pages/Abbys/Module/moduleAbbysBuffEdit");
	}

	private void RegisterModuleInternal<T>(string moduleName, string prefabPath) where T : UIModule, new()
	{
		m_moduleEditTeam.RegisterModule(this, moduleName, prefabPath, ELPrefabLoadType.ForceSync, (T module) =>
		{
			m_crtModule = module;
		});
		m_moduleEditTeam.SetModuleActive(moduleName, active: true);
		m_moduleAbbysLevelTeam.SetTeamItemClickInteractable(interactable: false);
	}

	private void HideModule()
	{
		m_moduleAbbysLevelTeam.SetSlotLightUI(state: false);
		m_moduleAbbysLevelTeam.OnHideCellAllBuffLightState();
		SetOpenModuleUIState(state: true);
		if ((bool)inputActionBinding)
		{
			inputActionBinding.SetBottomCutsGroupInitName("Group1", "Default", bDispatchEvent: true);
		}
		ClearCurrentEditModule();
		if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState { areaName: "PreparationPresetTeam" })
		{
			UIPageAreaStateMachine.instance.PopArea(name, "PreparationPresetTeam");
		}
	}

	private void ClearCurrentEditModule()
	{
		m_moduleAbbysLevelTeam.SetTeamItemClickInteractable(interactable: true);
		ClosePresetTeam();
		if (m_crtModule is ModuleCommonPresetTeam)
		{
			m_abbysStore.editPresetTeam = false;
		}
		m_moduleEditTeam.SetCurrentModule(null);
		m_crtModule = null;
		m_abbysStore.currtenEditTeamIndex = -1;
		m_abbysStore.editSlotIndex = -1;
		m_abbysStore.editLastSlotIndex = -1;
		m_abbysStore.editTeamMode = 0;
	}

	private void ClosePresetTeam()
	{
		m_moduleAbbysLevelTeam.OnRefreshTeamSelectAllState(-1);
		m_abbysStore.editPresetTeam = false;
	}

	public void onEditTeam(int mode, ulong initGuid = 0uL)
	{
		if (m_crtModule == null || !(m_crtModule is moduleCommonTeamEdit))
		{
			RegisterModuleInternal<moduleCommonTeamEdit>("moduleCommonTeamEdit", "UI/CommonModules/moduleCommonTeamEdit");
		}
		if (m_crtModule is moduleCommonTeamEdit moduleCommonTeamEdit2)
		{
			moduleCommonTeamEditParams moduleCommonTeamEditParams2 = new moduleCommonTeamEditParams();
			moduleCommonTeamEditParams2.editMode = (ETeamEditMode)mode;
			moduleCommonTeamEditParams2.initGuid = initGuid;
			moduleCommonTeamEditParams2.clickSelectHero = OnClickHeroSelect;
			moduleCommonTeamEditParams2.clickSelectPet = OnClickPetSelect;
			moduleCommonTeamEditParams2.closeAction = HideModule;
			moduleCommonTeamEditParams2.dragEndFunc = RefreshSlotUI;
			moduleCommonTeamEditParams2.checkInfoJump = CheckInfoJump;
			moduleCommonTeamEditParams2.getTeamIndexByGuid = m_abbysStore.GetTeamIndexByGUID;
			moduleCommonTeamEditParams2.HideDetailBtn = AzurWorld.abyssMgr.isInAbyss;
			moduleCommonTeamEdit2.InitData(moduleCommonTeamEditParams2);
			inputActionBinding?.SetBottomCutsGroupInitName("Group2", "Default", bDispatchEvent: true);
		}
		m_moduleAbbysLevelTeam.OnHideCellAllBuffLightState();
		ClosePresetTeam();
		OnRefreshSlot();
	}

	private bool CheckInfoJump()
	{
		if (AzurWorld.abyssMgr.isInAbyss)
		{
			AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("ui_abyys_ban"));
		}
		return !AzurWorld.abyssMgr.isInAbyss;
	}

	private void OnRefreshSlot()
	{
		if (m_abbysStore.editTeamMode != m_editLastMode || m_editLastTeamIndex != m_abbysStore.currtenEditTeamIndex || m_abbysStore.editSlotIndex != m_editLastSlotIndex)
		{
			if (m_editLastSlotIndex != -1)
			{
				m_moduleAbbysLevelTeam.GetSlotUIByIndex(m_editLastTeamIndex, m_editLastSlotIndex).RefreshSelectLightState(state: true);
			}
			if (m_abbysStore.editSlotIndex >= 0)
			{
				m_moduleAbbysLevelTeam.GetSlotUIByIndex(m_abbysStore.currtenEditTeamIndex, m_abbysStore.editSlotIndex).RefreshSelectLightState(state: true, (ETeamEditMode)m_abbysStore.editTeamMode);
				m_editLastSlotIndex = m_abbysStore.editSlotIndex;
				m_editLastTeamIndex = m_abbysStore.currtenEditTeamIndex;
			}
		}
	}

	private void OnClickHeroSelect(ulong guid)
	{
		if (TryHandleRotationExpired())
		{
			return;
		}
		cellAbbysRoleItem heroSlotUIByGuid = m_moduleAbbysLevelTeam.GetHeroSlotUIByGuid(guid);
		int editSlotIndex = m_abbysStore.editSlotIndex;
		cellAbbysRoleItem slotUIByIndex = m_moduleAbbysLevelTeam.GetSlotUIByIndex(m_abbysStore.currtenEditTeamIndex, m_abbysStore.editSlotIndex);
		if (heroSlotUIByGuid == null || heroSlotUIByGuid.SlotIndex != m_abbysStore.editSlotIndex || heroSlotUIByGuid.TeamIndex != m_abbysStore.currtenEditTeamIndex)
		{
			OnRefreshPetUIByHeroGuid(guid, slotUIByIndex);
		}
		if (heroSlotUIByGuid != null)
		{
			ulong heroGuid = 0uL;
			if (slotUIByIndex != null && slotUIByIndex.HeroGuid != 0 && heroSlotUIByGuid.TeamIndex == slotUIByIndex.TeamIndex && slotUIByIndex.HeroGuid != guid)
			{
				heroGuid = slotUIByIndex.HeroGuid;
			}
			heroSlotUIByGuid.RefreshHeroUI(heroGuid);
			if (heroSlotUIByGuid.SlotIndex == m_abbysStore.editSlotIndex && heroSlotUIByGuid.TeamIndex == m_abbysStore.currtenEditTeamIndex)
			{
				return;
			}
		}
		FindNextHeroEmptyIndex();
		if (editSlotIndex != m_abbysStore.editSlotIndex)
		{
			m_moduleAbbysLevelTeam.SetSlotLightUI(state: false);
		}
		m_moduleAbbysLevelTeam.GetSlotUIByIndex(m_abbysStore.currtenEditTeamIndex, m_abbysStore.editSlotIndex).RefreshSelectLightState(state: true, ETeamEditMode.Hero);
		m_editLastSlotIndex = m_abbysStore.editSlotIndex;
		m_editLastTeamIndex = m_abbysStore.currtenEditTeamIndex;
		slotUIByIndex.RefreshHeroUI(guid);
	}

	private void OnClickPetSelect(ulong guid)
	{
		if (TryHandleRotationExpired())
		{
			return;
		}
		cellAbbysRoleItem petSlotUIByGuid = m_moduleAbbysLevelTeam.GetPetSlotUIByGuid(guid);
		int editSlotIndex = m_abbysStore.editSlotIndex;
		cellAbbysRoleItem slotUIByIndex = m_moduleAbbysLevelTeam.GetSlotUIByIndex(m_abbysStore.currtenEditTeamIndex, m_abbysStore.editSlotIndex);
		if (petSlotUIByGuid != null)
		{
			ulong petGuid = 0uL;
			if (slotUIByIndex != null && slotUIByIndex.PetGuid != 0 && petSlotUIByGuid.TeamIndex == slotUIByIndex.TeamIndex && slotUIByIndex.PetGuid != guid)
			{
				petGuid = slotUIByIndex.PetGuid;
			}
			petSlotUIByGuid.RefreshPetUI(petGuid);
			if (petSlotUIByGuid.SlotIndex == m_abbysStore.editSlotIndex && petSlotUIByGuid.TeamIndex == m_abbysStore.currtenEditTeamIndex)
			{
				return;
			}
		}
		slotUIByIndex.RefreshPetUI(guid);
		FindNextPetEmptyIndex();
		if (editSlotIndex != m_abbysStore.editSlotIndex)
		{
			m_moduleAbbysLevelTeam.SetSlotLightUI(state: false);
		}
		m_moduleAbbysLevelTeam.GetSlotUIByIndex(m_abbysStore.currtenEditTeamIndex, m_abbysStore.editSlotIndex).RefreshSelectLightState(state: true, ETeamEditMode.Pet);
		m_editLastSlotIndex = m_abbysStore.editSlotIndex;
		m_editLastTeamIndex = m_abbysStore.currtenEditTeamIndex;
	}

	private void FindNextPetEmptyIndex()
	{
		int num = 3;
		for (int i = 1; i <= num; i++)
		{
			int num2 = (m_abbysStore.editSlotIndex + i) % num;
			cellAbbysRoleItem slotUIByIndex = m_moduleAbbysLevelTeam.GetSlotUIByIndex(m_abbysStore.currtenEditTeamIndex, num2);
			if (slotUIByIndex == null || slotUIByIndex.PetGuid == 0L)
			{
				m_abbysStore.editSlotIndex = num2;
				m_abbysStore.editLastSlotIndex = num2;
				break;
			}
		}
	}

	private void FindNextHeroEmptyIndex()
	{
		int num = 3;
		for (int i = 1; i <= num; i++)
		{
			int num2 = (m_abbysStore.editSlotIndex + i) % num;
			cellAbbysRoleItem slotUIByIndex = m_moduleAbbysLevelTeam.GetSlotUIByIndex(m_abbysStore.currtenEditTeamIndex, num2);
			if (slotUIByIndex == null || slotUIByIndex.HeroGuid == 0L)
			{
				m_abbysStore.editSlotIndex = num2;
				m_abbysStore.editLastSlotIndex = num2;
				break;
			}
		}
	}

	private void SetCurTeamInfo()
	{
		m_abbysStore.SetCurrentLevelInfo((AbyssModeType)m_levelCfg.mode, m_level);
	}

	private void ResetCurTeamInfo()
	{
		m_abbysStore.ResetCurrentLevelInfo();
		m_abbysStore.editPresetTeam = false;
	}

	public void OnEsc()
	{
		if (!TryHandleRotationExpired())
		{
			if (m_crtModule != null)
			{
				HideModule();
			}
			else
			{
				OnClosePage();
			}
		}
	}

	private void OnClosePage()
	{
		if (TryHandleRotationExpired())
		{
			return;
		}
		if (m_isAbyssReconfigure)
		{
			CloseAbyssReconfigurePage();
		}
		else if (AzurWorld.abyssMgr.isInAbyss)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("residual_code_dungeonmanager_02");
			pageCommonTipParams.confirmCallback = () =>
			{
				if (!TryHandleRotationExpired())
				{
					if (m_isBackMain)
					{
						UIRestoreData uIRestoreData = AzurWorld.UIRestoreMgr.GetUIRestoreData("pageAbbysMain");
						AzurWorld.UIRestoreMgr.ClearOriginByWordId(uIRestoreData.OriginWorldId);
					}
					UIManager.Close(name);
					AbbysStore store = StoreManager.GetStore<AbbysStore>();
					store.PrepareAbyssQuitUIRestoreData();
					store.ReqAbyssChallengeQuit();
				}
			};
			pageCommonTipParams.closeCallback = () =>
			{
				m_isBackMain = false;
			};
			pageCommonTipParams.cancelCallback = () =>
			{
				m_isBackMain = false;
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			UIManager.Close(name);
		}
	}

	private void RestoreAbyssBattleFormation()
	{
		if (m_levelCfg.dungeonId == null)
		{
			return;
		}
		AbyssModeType mode = (AbyssModeType)m_levelCfg.mode;
		if (mode == AbyssModeType.AbyssModeRotation && m_curRotationId != (m_abbysStore.AbbysLevelData?.rotationModeBaseData?.rotation_id).GetValueOrDefault())
		{
			return;
		}
		IReadOnlyList<AbbysChallengeData> dungeonFormationSnapshot = m_abbysStore.GetDungeonFormationSnapshot(mode, (uint)m_levelCfg.id);
		AbbysLevelItemData singleLevelInfo = m_abbysStore.AbbysLevelData.GetSingleLevelInfo(mode, (uint)m_levelCfg.id);
		for (int i = 0; i < m_levelCfg.dungeonId.Count; i++)
		{
			AbbysChallengeData abbysChallengeData = ((dungeonFormationSnapshot != null && i < dungeonFormationSnapshot.Count) ? dungeonFormationSnapshot.get_Item(i) : singleLevelInfo?.GetChallengeDataByIndex(i));
			if (abbysChallengeData?.teamSlots != null && abbysChallengeData.teamSlots.Count != 0)
			{
				for (int j = 0; j < 3; j++)
				{
					TeamSlotData teamSlotData = abbysChallengeData.GetTeamSlotData(j);
					m_abbysStore.AbbysRootNode.AddOrUpdateSlotNode(mode, m_level, i, j, teamSlotData?.heroGuid ?? 0, teamSlotData?.petGuid ?? 0);
				}
				m_abbysStore.AbbysRootNode.GetTeamNode(mode, m_level, i).BuffId = (int)abbysChallengeData.buffId;
			}
		}
	}

	private void CloseAbyssReconfigurePage()
	{
		m_isEnteringAbyss = false;
		ResumeAbyssBattleForReconfigure();
		UIManager.Close(name);
	}

	private void QuitAbyssReconfigureToWorld()
	{
		if (TryHandleRotationExpired())
		{
			return;
		}
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("residual_code_dungeonmanager_02");
		pageCommonTipParams.confirmCallback = () =>
		{
			if (!TryHandleRotationExpired())
			{
				if (m_isBackMain)
				{
					UIRestoreData uIRestoreData = AzurWorld.UIRestoreMgr.GetUIRestoreData("pageAbbysMain");
					AzurWorld.UIRestoreMgr.ClearOriginByWordId(uIRestoreData.OriginWorldId);
				}
				UIManager.Close(name);
				AbbysStore store = StoreManager.GetStore<AbbysStore>();
				store.PrepareAbyssQuitUIRestoreData();
				store.ReqAbyssChallengeQuit();
			}
		};
		pageCommonTipParams.closeCallback = () =>
		{
			m_isBackMain = false;
		};
		pageCommonTipParams.cancelCallback = () =>
		{
			m_isBackMain = false;
		};
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	public bool TryHandleRotationExpired()
	{
		if (m_isQuittingForRotation)
		{
			return true;
		}
		if (!AzurWorld.abyssMgr.isInAbyss || !m_abbysStore.IsCurFightRotationExpired())
		{
			return false;
		}
		m_isQuittingForRotation = true;
		m_abbysStore.PrepareAbyssQuitUIRestoreData(forceMain: true, showRotationResetNotice: true);
		m_abbysStore.ReqAbyssChallengeQuit(OnRotationExpiredQuit);
		return true;
	}

	private void OnRotationExpiredQuit(int errorCode, object msgData)
	{
		if (errorCode > 0)
		{
			m_isQuittingForRotation = false;
		}
		else
		{
			UIManager.Close(name);
		}
	}

	private void PauseAbyssBattleForReconfigure()
	{
		if (m_isAbyssReconfigure && AzurWorld.abyssMgr.isInAbyss && AzurWorld.WorldElapseMgr != null)
		{
			AzurWorld.WorldElapseMgr.PauseWorld(ETimePauseTypeFlag.SpecialUI);
		}
	}

	private void ResumeAbyssBattleForReconfigure()
	{
		if (m_isAbyssReconfigure && AzurWorld.WorldElapseMgr != null)
		{
			AzurWorld.WorldElapseMgr.ResumeWorld(ETimePauseTypeFlag.SpecialUI);
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarCloseFunc(OnClosePage);
		if (AzurWorld.abyssMgr.isInAbyss)
		{
			if (m_isAbyssReconfigure)
			{
				AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarMainBtnFunc(() =>
				{
					m_isBackMain = true;
					QuitAbyssReconfigureToWorld();
				});
			}
			else
			{
				AzurWorld.IntegrateMgr.TopBarModule?.SetTopBarMainBtnFunc(() =>
				{
					m_isBackMain = true;
					OnClosePage();
				});
			}
		}
		if (m_crtModule != null && (m_crtModule is moduleCommonTeamEdit || m_crtModule is ModuleCommonPresetTeam || m_crtModule is moduleAbbysBuffEdit) && m_crtModule.gameObject.activeSelf)
		{
			SetOpenModuleUIState(state: false);
		}
	}
}
