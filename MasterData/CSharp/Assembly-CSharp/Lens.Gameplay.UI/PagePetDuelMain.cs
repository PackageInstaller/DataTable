using System;
using System.Collections.Generic;
using System.Threading;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.SortFilter;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.Integrate;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Azur;
using XLua;
using XLua.LuaDLL;

namespace Lens.Gameplay.UI;

[CSPage("pagePetDuelMain")]
public class PagePetDuelMain : Page, ICheckable, IEscSystem, IUISystem, ITopBarRefreshable, IPetDuelEditCoreHost, IPetDuelPetEditHostPage, IPetDuelPetEditSceneHost
{
	private readonly struct EnemyEyebrowMaterial
	{
		public Material Material { get; }

		public float OriginalOffset { get; }

		public EnemyEyebrowMaterial(Material material, float originalOffset)
		{
			Material = material;
			OriginalOffset = originalOffset;
		}
	}

	protected const string LIST_PLAYER_PET_MAIN = "list_playerPetMain";

	protected const string LIST_ENEMY_PET = "list_enemyPet";

	protected const string MODULE_PET_DUEL_REC_ELEMENT_PREPARE = "modulePetDuelRecElement_prepare";

	protected const string ACTIVE_REC_E_LEMENT_PREPARE = "active_recELement_prepare";

	protected const string ACTIVE_PREPARE_BOARD = "active_prepareBoard";

	protected const string MODULE_PET_DUEL_PET_EDIT = "module_petDuelPetEdit";

	protected const string MODULE_PET_DUEL_PET_EDIT_NAME = "module_petDuelPetEditName";

	protected const string ACTIVE_BLOCK_CLICK_WHEN_ANIMATION = "active_blockClickWhenAnimation";

	protected const string MODULE_KIBO_DUEL_PLAYER_INFO = "module_kiboDuelPlayerInfo";

	protected const string MODULE_KIBO_DUEL_ENEMY_INFO = "module_kiboDuelEnemyInfo";

	protected const string TXT_ENEMY_TALK = "txt_enemyTalk";

	protected const string TXT_BTN = "txt_btn";

	protected const string ACTIVE_BTN_BLACK = "active_btnBlack";

	protected const string TXT_DUEL_TIP = "txt_duelTip";

	protected const string ACTIVE_BTN_INVALID = "active_btnInvalid";

	protected const string MODULE_PLAYER_READY = "module_playerReady";

	protected const string MODULE_ENEMY_READY = "module_enemyReady";

	protected const string MODULE_CHANGE_MAP = "module_changeMap";

	protected const string ON_CLICK_SET_FORMATION = "onClick_setFormation";

	protected const string ON_CLICK_START_DUEL = "onClick_startDuel";

	protected const string ON_CLICK_BTN_CHANGE_HERO = "onClick_btnChangeHero";

	protected const string ON_CLICK_EMPTY_AREA = "onClick_emptyArea";

	protected LListBinderModuleWrap<CellIconPetDuelEntranceNew> m_listPlayerPetMain;

	protected LListBinderModuleWrap<CellIconPetDuelEntranceNew> m_listEnemyPet;

	protected UIBindingBinderWrap<ModulePetDuelRecElement> m_modulePetDuelRecElementPrepare;

	protected GameObjectBinderWrapBool m_activeRecElementPrepare;

	protected GameObjectBinderWrapBool m_activePrepareBoard;

	protected LDynamicModuleBinderWrap<string> m_modulePetDuelPetEditName;

	protected GameObjectBinderWrapBool m_activeBlockClickWhenAnimation;

	protected UIBindingBinderWrap<ModuleKiboDuelPlayerInfo> m_moduleKiboDuelPlayerInfo;

	protected UIBindingBinderWrap<ModuleKiboDuelPlayerInfo> m_moduleKiboDuelEnemyInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEnemyTalk;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtn;

	protected GameObjectBinderWrapBool m_activeBtnBlack;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDuelTip;

	protected GameObjectBinderWrapBool m_activeBtnInvalid;

	protected UIBindingBinderWrap<ModulePlayerReady> m_modulePlayerReady;

	protected UIBindingBinderWrap<ModulePlayerReady> m_moduleEnemyReady;

	protected UIBindingBinderWrap<ModuleKiboDuelMapChange> m_moduleChangeMap;

	protected LButtonBinderWrap<UnityAction> m_onClickSetFormation;

	protected LButtonBinderWrap<UnityAction> m_onClickStartDuel;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnChangeHero;

	protected LButtonBinderWrap<UnityAction> m_onClickEmptyArea;

	protected const string PLAYER_MODEL_HEAD_ROOT = "playerModelHeadRoot";

	protected const string NPC_MODEL_HEAD_ROOT = "npcModelHeadRoot";

	protected const string MODEL_HEAD_ROOT_EDIT = "modelHeadRoot_edit";

	protected const string RECT_CONTENT = "rect_content";

	protected const string ENEMY_TALK = "EnemyTalk";

	protected const string PLAYER_CARDS_ANIM = "playerCardsAnim";

	protected const string ENEMY_CARDS_ANIM = "enemyCardsAnim";

	protected const string SCENE_ROOT_ANIM = "SceneRootAnim";

	protected const string PREPARE_ROOT_ANIM = "PrepareRootAnim";

	protected const string ENEMY_TALK_ANIM = "EnemyTalkAnim";

	protected RectTransform m_playerModelHeadRoot;

	protected RectTransform m_npcModelHeadRoot;

	protected RectTransform m_modelHeadRootEdit;

	protected RectTransform m_rectContent;

	protected RectTransform m_enemyTalk;

	protected Animation m_playerCardsAnim;

	protected Animation m_enemyCardsAnim;

	protected Animation m_sceneRootAnim;

	protected Animation m_prepareRootAnim;

	protected Animation m_enemyTalkAnim;

	private const string ScenePrefabPath = "Program/UIScene/PetDuel/pre_petDuelScene_ui_01.prefab";

	private const int HeroSwitchGlowExcludedStencilMask = 129;

	private const int DefaultPvpLevelId = 20001;

	private const int FormationTypeWorld = 1;

	private const int FormationTypeNormal = 1;

	private const int FormationTypePvpMatch = 5;

	private const int FormationTypePvpInvite = 6;

	private const int LayerCharacter = 7;

	private const int EntrustTypePetDuel = 5;

	private const int SexMale = 1;

	private const int SexFemale = 2;

	private const int AvatarModelIndexUnitModel = 0;

	private const int AvatarAnimatorConfigIndexUiPreview = 2;

	private const int PetDuelChallengeModeChapterLevel = 2;

	private const string SLOT_PET_EDIT_MODULE = "root_petEditModule";

	private const string KEY_PET_EDIT_MODULE = "modulePetDuelPetEdit";

	private const string PET_EDIT_MODULE_ASSET = "UI/Pages/PetDuelOutside/modulePetDuelPetEdit";

	private const string KEY_PVP_MATCH_MODULE = "modulePetDuelPvpMatch";

	private const string PVP_MATCH_MODULE_ASSET = "UI/Pages/PetDuelOutside/modulePetDuelPvpMatch";

	private const string KEY_HERO_EDIT_MODULE = "modulePetDuelHeroEdit";

	private const string HERO_EDIT_MODULE_ASSET = "UI/Pages/PetDuelOutside/modulePetDuelHeroEdit";

	private const string INPUT_AREA_HERO = "heroArea";

	private const string INPUT_AREA_PET_RIGHT = "petRightArea";

	private const string INPUT_AREA_PET_LEFT = "petLeftArea";

	private const int ChangeMapResultSucc = 1;

	private const int ChangeMapResultFail = 2;

	private const int ChangeMapResultCheckFail = 3;

	private const int ChangeMapResultCancel = 4;

	private const float AnimPrepareOutTime = 0.3f;

	private const float AnimBlockResetTime = 0.6f;

	private const float AnimBlockResetTimeAfterPetEdit = 0.87f;

	private const float ReadyCDTime = 0.5f;

	private const float NpcPositionDelay = 0.05f;

	private const float SubFormationCloseCutinDelay = 0.1f;

	private const float LoadModelAnimDelay = 0.1f;

	private const float EnemyFormationRefreshDelay = 0.3f;

	private const string EnemyFormationRefreshTimer = "enemyFormationRefresh";

	private const string EnemyCardsRefreshAnimation = "anim_PetDuelMain_enemyContent_refresh";

	private int m_levelId;

	private bool m_hasLevelId;

	private int m_mode;

	private PetDuelGameType m_gameMode;

	private bool m_isRank;

	private bool m_dontBack2RootWhenClose;

	private bool m_saveAndStay;

	private bool m_isFromMapKiboArenaSearch;

	private bool m_optIsSubFormation;

	private bool m_isSubFormation;

	private Action m_closeCallback;

	private Action<bool> m_hideCallback;

	private Action<int> m_setSelectTabIdCallback;

	private bool m_changeHeroPending;

	private bool m_jumpToChangeHero;

	private bool m_failureJump;

	private bool m_isPvpFailureJump;

	private bool m_isFailureJumpFormationLocked;

	private bool m_isRestore;

	private int m_levelMode;

	private string m_restorePage;

	private Action m_startBtnClickCall;

	private int m_optionPlayerId;

	private PetDuelEditCore m_editCore;

	private KiBoDuelStore.KiboDuelLevelType m_levelType;

	private TDKiboDuel m_kiBoDuelCfg;

	private int m_dungeonId;

	private bool m_match;

	private int m_matchTimer;

	private string m_matchTimePrefix;

	private bool m_ready;

	private bool m_readyCD;

	private bool m_onStartGameCD;

	private int? m_enemyPlayerId;

	private int m_enemyUIStatus;

	private bool m_isReqSender;

	private int m_changeMapTarget;

	private int m_pendingReplyDungeonId;

	private bool m_isCallClose;

	private bool m_noSave;

	private Action m_onArenaFormationAppliedForDuel;

	private Action m_onInitialPvpFormationApplied;

	private readonly Dictionary<int, int> m_selectMapIds = new Dictionary<int, int>();

	private bool m_condNotAllPetUseable;

	private bool m_condCostNotAvailable;

	private bool m_condMiniKiboNum;

	private bool m_condSkillUsable = true;

	private bool m_startConditionInvalid = true;

	private int m_minimumKibo;

	private GameObject m_petDuelFormationSceneGo;

	private GameObject m_root;

	private bool m_petEditSceneVisible = true;

	private Transform m_heroParent;

	private Transform m_npcParent;

	private GameObject m_bg;

	private GameObject m_bgPrepareFront;

	private GameObject m_bgPrepareBack;

	private GameObject m_bgStateFront;

	private GameObject m_bgStateFront1;

	private GameObject m_bgStateEmptyRole;

	private GameObject m_bgVX;

	private Animation m_sceneMainAnim;

	private bool m_sceneMainPlayAutomatically;

	private CharacterAnchorFit m_characterAnchorFit;

	private GameObject m_heroModel;

	private GameObject m_npcModel;

	private Vector3? m_heroPosition;

	private bool m_bHeroModLoaded;

	private bool m_bNpcModLoaded;

	private bool m_binit;

	private bool m_prepareViewNeedsRestore;

	private int m_selectHeroConfigId;

	private int m_lastElementId;

	private int m_lastNpcElementId;

	private GameObject m_heroSwitchEft;

	private ParticleSystemRenderer m_heroSwitchGlowRenderer;

	private Material m_heroSwitchGlowOriginalMaterial;

	private Material m_heroSwitchGlowMaskMaterial;

	private GameObject m_heroNpcSwitchEft;

	private GameObject m_fakeLightGo;

	private static readonly int EyebrowDepthOffsetId = Shader.PropertyToID("_Offset");

	private static Shader s_eyebrowShader;

	private readonly List<EnemyEyebrowMaterial> m_enemyEyebrowMaterials = new List<EnemyEyebrowMaterial>(2);

	private BiologyAvatar m_enemyEyebrowAvatar;

	private int m_enemyEyebrowHeroId;

	private Action m_onEnemyEyebrowPartsUpdated;

	private PlayableAnimator m_animatorEnemyPlayer;

	private LuaUtility.AsyncOperationHandlePlayableController m_controllerAssetHandle;

	private LuaTable m_entity;

	private LuaTable m_enemyPlayerEntity;

	private int? m_enemyEntityId;

	private int m_enemyHeroId;

	private bool m_isEnemyDefaultHeroId;

	private bool m_isLoadingHero;

	private List<CellIconPetDuelEntranceNewData> m_preparePetItems;

	private List<CellIconPetDuelEntranceNewData> m_enemyPetItems;

	private AudioSourceWrap m_curAudio;

	private AudioSourceWrap m_curAudioBg;

	private TimerComponent m_timerComponent;

	private Action m_onClosePetBoxAction;

	private Action<CellIconPetDuelEntranceNew> m_onClickPrepareFormation;

	private int m_petEditSelectSlotId;

	private bool m_isPlayingAnimation;

	private static PagePetDuelMain s_current;

	private Vector3 m_npcEntityInitPos;

	private Vector3 m_npcEntityInitRotate;

	private Vector3 m_npcEntityInitScale;

	private TDUnit m_npcEntityUnit;

	private bool m_npcEntityBSwitch;

	private CancellationTokenSource m_avatarSyncCts;

	private LDynamicModule PetEditLdm
	{
		get
		{
			if (bind == null)
			{
				return null;
			}
			return bind.Get<LDynamicModule>("module_petDuelPetEdit");
		}
	}

	private LDynamicModule HeroEditLdm
	{
		get
		{
			if (bind == null)
			{
				return null;
			}
			return bind.Get<LDynamicModule>("modulePetDuelHeroEdit");
		}
	}

	private LDynamicModule PvpMatchLdm
	{
		get
		{
			if (bind == null)
			{
				return null;
			}
			return bind.Get<LDynamicModule>("modulePetDuelPvpMatch");
		}
	}

	private TimerComponent TimerComp => m_timerComponent ?? (m_timerComponent = AddComponent<TimerComponent>());

	public int LevelId => m_levelId;

	public PetDuelGameType GameMode => m_gameMode;

	public int Mode => m_mode;

	public KiBoDuelStore.KiboDuelLevelType LevelType => m_levelType;

	public bool IsFailureJumpFormationLocked => m_isFailureJumpFormationLocked;

	public bool IsPlayingAnimation => m_isPlayingAnimation;

	public bool IsFormationPage => false;

	public bool IsSubFormation => m_isSubFormation;

	public bool IsBind => bind != null;

	public bool IsPetEditActive => false;

	public Action<CellIconPetDuelEntranceNew> OnClickPrepareFormation => m_onClickPrepareFormation;

	public Action<CellIconPetDuelEntranceNew> OnClickEditFormation => null;

	public Action<CellIconPetDuelEntranceNew> OnClickRemoveFromFormation => null;

	public Action<CellIconPetDuelEntranceNew> OnClickPoolSelect => null;

	public Action<CellIconPetDuelEntranceNew> OnClickPoolRemove => null;

	public bool HasArenaCostModule => false;

	public Animation CardListRootAnim => null;

	public RectTransform RectDrag => null;

	public RectTransform RectContent => m_rectContent;

	public LGridView ScrollPetGrid => null;

	public CellIconPetDuelEntranceNew DragCardModule => null;

	public IModuleSortFilter SortFilterModule => null;

	public IPetDuelPetPropertyPanel PetPropertyPanel => null;

	public int RealIndex => 0;

	public PetDuelEditCore EditCore => m_editCore;

	public TDKiboDuel KiBoDuelCfg => m_kiBoDuelCfg;

	public bool IsRank => m_isRank;

	public bool DontBack2RootWhenClose => m_dontBack2RootWhenClose;

	public Action<bool> HideCallback => m_hideCallback;

	public Action<int> SetSelectTabIdCallBack => m_setSelectTabIdCallback;

	public PetDuelPetEditContext PetEditContext => new PetDuelPetEditContext
	{
		IsPetEdit = true,
		SelectSlotId = m_petEditSelectSlotId,
		SaveAndStay = m_saveAndStay,
		IsFromMapKiboArenaSearch = m_isFromMapKiboArenaSearch
	};

	public long SelectHeroGuid
	{
		get
		{
			return m_editCore.SelectHeroGuid;
		}
		set
		{
			m_editCore.SelectHeroGuid = value;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_playerModelHeadRoot = bind.GetComponent<RectTransform>("playerModelHeadRoot");
		m_npcModelHeadRoot = bind.GetComponent<RectTransform>("npcModelHeadRoot");
		m_modelHeadRootEdit = bind.GetComponent<RectTransform>("modelHeadRoot_edit");
		m_rectContent = bind.GetComponent<RectTransform>("rect_content");
		m_enemyTalk = bind.GetComponent<RectTransform>("EnemyTalk");
		m_playerCardsAnim = bind.GetComponent<Animation>("playerCardsAnim");
		m_enemyCardsAnim = bind.GetComponent<Animation>("enemyCardsAnim");
		m_sceneRootAnim = bind.GetComponent<Animation>("SceneRootAnim");
		m_prepareRootAnim = bind.GetComponent<Animation>("PrepareRootAnim");
		m_enemyTalkAnim = bind.GetComponent<Animation>("EnemyTalkAnim");
		m_listPlayerPetMain = new LListBinderModuleWrap<CellIconPetDuelEntranceNew>("list_playerPetMain", bind, this);
		m_listEnemyPet = new LListBinderModuleWrap<CellIconPetDuelEntranceNew>("list_enemyPet", bind, this);
		m_modulePetDuelRecElementPrepare = new UIBindingBinderWrap<ModulePetDuelRecElement>("modulePetDuelRecElement_prepare", bind, this);
		m_activeRecElementPrepare = new GameObjectBinderWrapBool("active_recELement_prepare", bind);
		m_activePrepareBoard = new GameObjectBinderWrapBool("active_prepareBoard", bind);
		m_modulePetDuelPetEditName = new LDynamicModuleBinderWrap<string>("module_petDuelPetEditName", bind);
		m_activeBlockClickWhenAnimation = new GameObjectBinderWrapBool("active_blockClickWhenAnimation", bind);
		m_moduleKiboDuelPlayerInfo = new UIBindingBinderWrap<ModuleKiboDuelPlayerInfo>("module_kiboDuelPlayerInfo", bind, this);
		m_moduleKiboDuelEnemyInfo = new UIBindingBinderWrap<ModuleKiboDuelPlayerInfo>("module_kiboDuelEnemyInfo", bind, this);
		m_txtEnemyTalk = new LTextMeshProUGUIBinderWrap<string>("txt_enemyTalk", bind);
		m_txtBtn = new LTextMeshProUGUIBinderWrap<string>("txt_btn", bind);
		m_activeBtnBlack = new GameObjectBinderWrapBool("active_btnBlack", bind);
		m_txtDuelTip = new LTextMeshProUGUIBinderWrap<string>("txt_duelTip", bind);
		m_activeBtnInvalid = new GameObjectBinderWrapBool("active_btnInvalid", bind);
		m_modulePlayerReady = new UIBindingBinderWrap<ModulePlayerReady>("module_playerReady", bind, this);
		m_moduleEnemyReady = new UIBindingBinderWrap<ModulePlayerReady>("module_enemyReady", bind, this);
		m_moduleChangeMap = new UIBindingBinderWrap<ModuleKiboDuelMapChange>("module_changeMap", bind, this);
		m_onClickSetFormation = new LButtonBinderWrap<UnityAction>("onClick_setFormation", bind);
		m_onClickStartDuel = new LButtonBinderWrap<UnityAction>("onClick_startDuel", bind);
		m_onClickBtnChangeHero = new LButtonBinderWrap<UnityAction>("onClick_btnChangeHero", bind);
		m_onClickEmptyArea = new LButtonBinderWrap<UnityAction>("onClick_emptyArea", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPlayerPetMain.Dispose();
		m_listEnemyPet.Dispose();
		m_modulePetDuelRecElementPrepare.Dispose();
		m_moduleKiboDuelPlayerInfo.Dispose();
		m_moduleKiboDuelEnemyInfo.Dispose();
		m_modulePlayerReady.Dispose();
		m_moduleEnemyReady.Dispose();
		m_moduleChangeMap.Dispose();
	}

	private void ApplyBindDefaults()
	{
		m_activeRecElementPrepare.Value = true;
		m_activePrepareBoard.Value = true;
		m_activeBlockClickWhenAnimation.Value = false;
		m_activeBtnBlack.Value = false;
		m_activeBtnInvalid.Value = false;
		m_txtEnemyTalk.Value = string.Empty;
		m_txtBtn.Value = string.Empty;
		m_txtDuelTip.Value = string.Empty;
	}

	public override void Created()
	{
		ApplyBindDefaults();
		m_editCore = new PetDuelEditCore(this);
		m_onClickPrepareFormation = OnClickPrepareFormationCell;
		m_onArenaFormationAppliedForDuel = OnArenaFormationAppliedForDuel;
		m_onInitialPvpFormationApplied = OnInitialPvpFormationApplied;
		m_onClickSetFormation.Add = OnClickSetFormation;
		m_onClickStartDuel.Add = OnClickStartDuel;
		m_onClickBtnChangeHero.Add = OnClickBtnChangeHero;
		m_onClickEmptyArea.Add = OnClickEmptyArea;
		if (inputActionBinding != null)
		{
			inputActionBinding.OnInitFinished += OnInputBindingInitialized;
		}
		m_listPlayerPetMain.SetOnAddAction(OnAddPreparePetCell);
		m_listEnemyPet.SetOnAddAction(OnAddEnemyPetCell);
		PetEditLdm?.AddToggleModuleDef("modulePetDuelPetEdit", "UI/Pages/PetDuelOutside/modulePetDuelPetEdit");
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.KiboDuel, isRefuseReq: true))
		{
			return false;
		}
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckBanSystemAndTip(1732))
		{
			return false;
		}
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckBanSystemAndTip(1010))
		{
			return false;
		}
		return true;
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (options is LuaUIOptions { table: not null, table: var table } luaUIOptions)
		{
			m_startBtnClickCall = luaUIOptions.Get<Action>("startBtnClickCall");
			m_mode = luaUIOptions.Get<int>("mode");
			m_dontBack2RootWhenClose = luaUIOptions.Get<bool>("dontBack2RootWhenClose");
			m_saveAndStay = luaUIOptions.Get<bool>("saveAndStay");
			m_isFromMapKiboArenaSearch = luaUIOptions.Get<bool>("isFromMapKiboArenaSearch");
			m_isRank = luaUIOptions.Get<bool>("isRank");
			m_failureJump = luaUIOptions.Get<bool>("failure_jump");
			if (table.ContainsKey("levelId"))
			{
				m_hasLevelId = true;
				m_levelId = luaUIOptions.Get<int>("levelId");
			}
			if (table.ContainsKey("gameMode"))
			{
				m_gameMode = (PetDuelGameType)luaUIOptions.Get<int>("gameMode");
			}
			m_optIsSubFormation = luaUIOptions.Get<bool>("isSubFormation");
			m_jumpToChangeHero = false;
			m_changeHeroPending = luaUIOptions.Get<bool>("changeHero");
			m_isRestore = luaUIOptions.Get<bool>("isRestore");
			m_levelMode = luaUIOptions.Get<int>("levelMode");
			m_restorePage = luaUIOptions.Get<string>("pageName");
			m_optionPlayerId = luaUIOptions.Get<int>("playerId");
			if (m_optIsSubFormation)
			{
				m_closeCallback = luaUIOptions.Get<Action>("callback");
				m_hideCallback = luaUIOptions.Get<Action<bool>>("setShowCallBack");
				m_setSelectTabIdCallback = luaUIOptions.Get<Action<int>>("setSelectTabIdCallBack");
			}
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		SetPetEditSceneVisible(visible: true);
		s_current = this;
		RegisterEventListeners();
		if (UIManager.GetPage("pageKiboDuelPVPEntrance") == null && UIManager.GetPage("pageFormationMain") == null)
		{
			m_curAudioBg = GameAudioManager.PlaySound("Play_Music_GamePlay_Qibo_Ring_PVP_Interface");
		}
		KiboDuelArenaLuaWrapper.SetCurIsRankMode(m_isRank);
		int num = StoreGetCurChallengeLevelId();
		EKiboArenaMode curKiboArenaMode = AzurWorld.KiboArenaSystemMgr.GetCurKiboArenaMode();
		m_isPvpFailureJump = m_failureJump && (curKiboArenaMode == EKiboArenaMode.pvpInvite || curKiboArenaMode == EKiboArenaMode.pvpMatch);
		m_isFailureJumpFormationLocked = m_failureJump && !m_isPvpFailureJump && (AzurWorld.KiboDuelSystemMgr.IsTrialDuel(num) || TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().IsKiboLock(num) || StoreGetIsTrailPetLevel());
		if (!m_hasLevelId)
		{
			if (m_gameMode == PetDuelGameType.None)
			{
				m_gameMode = PetDuelGameType.Arena;
			}
			if (m_mode == 5 || m_mode == 6)
			{
				HandlePvpEntry();
				if (m_mode == 5)
				{
					HandlePvpMatchEntry();
				}
				else
				{
					HandlePvpInviteEntry();
				}
				OpenPetDuelScene();
			}
			else
			{
				HandleFormationEntry();
			}
		}
		else
		{
			HandleDuelListEntry();
		}
		m_hideCallback?.Invoke(obj: true);
		UISceneManager.SetUISceneEntryType(EUISceneType.PetDuel);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!m_isSubFormation)
		{
			UISceneManager.SetSceneVisible();
			UISceneManager.SetUISceneEntryType(EUISceneType.PetDuel);
		}
		if (m_petDuelFormationSceneGo != null)
		{
			m_petDuelFormationSceneGo.SetActive(value: true);
			if (m_root != null)
			{
				m_root.SetActive(m_petEditSceneVisible);
			}
			UIManager.CloseCutin();
		}
		InitCommonTopModule();
		if (m_heroPosition.HasValue && m_heroParent != null)
		{
			m_heroParent.position = m_heroPosition.Value;
		}
		m_hideCallback?.Invoke(obj: true);
		RestoreEnemyFormationView();
		RestorePrepareViewIfNeeded();
	}

	public override void OnHide()
	{
		m_prepareViewNeedsRestore = true;
		base.OnHide();
		if (m_petDuelFormationSceneGo != null)
		{
			m_petDuelFormationSceneGo.SetActive(value: false);
			RecycleEffectModel();
			RecycleNpcEffectModel();
		}
		if (m_heroParent != null)
		{
			m_heroPosition = m_heroParent.position;
		}
		m_hideCallback?.Invoke(obj: false);
	}

	public override void OnClose()
	{
		ReleaseHeroSwitchGlowMaterial();
		if (inputActionBinding != null)
		{
			inputActionBinding.OnInitFinished -= OnInputBindingInitialized;
		}
		if (m_match)
		{
			HandleCancelMatch();
		}
		else if (m_mode == 5)
		{
			KiboDuelArenaLuaWrapper.ReqStartMatchKiboArenaGamePvp(isStart: false, m_dungeonId, null);
		}
		DestroyHeroEntity();
		StopAudioSafe(ref m_curAudio);
		StopAudioSafe(ref m_curAudioBg);
		if (m_isSubFormation)
		{
			m_closeCallback?.Invoke();
		}
		if (UIManager.IsPageShowed("pageKiboDuelInviteWaiting"))
		{
			UIManager.Close("pageKiboDuelInviteWaiting");
		}
		ReleaseEnemyEyebrowDepthScale();
		ReleaseControllerAsset();
		PetDuelOutsideCompat.RemoveShortCut(name);
		if (!m_isCallClose && m_enemyPlayerId.HasValue && !IsPvpMatchMultiBgActive() && (m_mode == 5 || m_mode == 6))
		{
			KiboDuelArenaLuaWrapper.ReqLeaveRoom();
		}
		if (!m_isSubFormation)
		{
			RecycleEffectModel();
			RecycleNpcEffectModel();
			RecycleFakeLight();
			if (m_sceneMainAnim != null)
			{
				m_sceneMainAnim.playAutomatically = m_sceneMainPlayAutomatically;
			}
			UIModelMgrDoAction("RecycleHeroEnvironment");
			UIModelMgrDoAction("RecycleHeroModel");
			UIModelMgrDoAction("RecycleViceHeroModel");
			RecycleEnemyPlayerModel();
			UISceneManager.SetSceneVisible();
		}
		if (!m_noSave && !IsPetEditModuleActive())
		{
			m_editCore.SaveFormationInfoNew(isChangeHero: false, applyFormation: true);
		}
		m_timerComponent?.ClearTimer();
		m_avatarSyncCts?.Cancel();
		m_avatarSyncCts?.Dispose();
		m_avatarSyncCts = null;
		UnRegisterEventListeners();
		m_onClickPrepareFormation = null;
		m_editCore.ClearFormationData();
		VarList varList = VarList.Get();
		varList.AddString("pagePetDuelMain");
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnInteractPageClose, varList);
		if (s_current == this)
		{
			s_current = null;
		}
		base.OnClose();
	}

	public override void Destroy()
	{
		ReleaseHeroSwitchGlowMaterial();
		base.Destroy();
		ReleaseEnemyEyebrowDepthScale();
		ReleaseControllerAsset();
		m_editCore?.Dispose();
	}

	public void OnEsc()
	{
		EscHandle();
	}

	public void OnRefreshTopBar()
	{
		InitCommonTopModule();
		RefreshTopBarVisibility();
	}

	private void HandleFormationEntry()
	{
		m_isSubFormation = true;
		if (m_changeHeroPending)
		{
			m_jumpToChangeHero = true;
		}
		if (m_isPvpFailureJump)
		{
			m_levelId = 0;
			m_gameMode = PetDuelGameType.Arena;
		}
		else if (m_failureJump)
		{
			m_levelId = StoreGetCurChallengeLevelId();
			m_kiBoDuelCfg = GetKiboDuelCfg(m_levelId);
			m_gameMode = (PetDuelGameType)m_kiBoDuelCfg.duelMode;
		}
		if (!m_isPvpFailureJump)
		{
			StoreSetCurChallengeLevelId(m_levelId);
		}
		m_levelType = (m_isFailureJumpFormationLocked ? KiBoDuelStore.KiboDuelLevelType.mix : KiBoDuelStore.KiboDuelLevelType.player);
		InitPrepareFormation();
		if (m_jumpToChangeHero)
		{
			m_jumpToChangeHero = false;
			OnBtnChangeHero(isChangeHero: true);
		}
		else
		{
			OpenPetEditModule();
		}
		UIManager.CloseCutin();
	}

	private void HandlePvpEntry()
	{
		UIManager.Close("pageShortcutGuidePc");
		m_levelId = 20001;
		m_dungeonId = GetKiboDuelCfg(m_levelId).dungeonId;
		StoreSetCurChallengeLevelId(m_levelId);
		m_levelType = KiBoDuelStore.KiboDuelLevelType.player;
		if (m_enemyTalk != null)
		{
			m_enemyTalk.gameObject.SetActive(value: false);
		}
		m_moduleKiboDuelPlayerInfo.Value.InitModulePlayerSelf(isPvp: true);
		m_bHeroModLoaded = false;
		m_activePrepareBoard.Value = true;
		m_activeRecElementPrepare.Value = false;
	}

	private void HandlePvpMatchEntry()
	{
		m_mode = 5;
		KiboDuelArenaLuaWrapper.SetCurKiboArenaMode(EKiboArenaMode.pvpMatch);
		m_bNpcModLoaded = true;
		EnsurePvpMatchModule();
		GetPvpMatchModule()?.SetCancelText(TDWordsTable.GetValue("residual_code_moduleviewteamready_02"));
		RefreshActionButtons();
	}

	private void HandlePvpInviteEntry()
	{
		m_dungeonId = 0;
		m_bNpcModLoaded = false;
		m_mode = 6;
		KiboDuelArenaLuaWrapper.SetCurKiboArenaMode(EKiboArenaMode.pvpInvite);
		m_enemyPlayerId = KiboDuelArenaLuaWrapper.GetPetDuelArenaPvpEnemyPlayerId();
		m_selectMapIds.set_Item(2, 0);
		m_selectMapIds.set_Item(1, 0);
		StoreChangePetDuelMap(GetSelectMapId());
		m_moduleEnemyReady.Value.InitModule(PetDuelPlayerState.UnReady, m_enemyPlayerId.Value);
		m_modulePlayerReady.Value.InitModule(PetDuelPlayerState.UnReady, (int)AzurWorld.playerMgr.myPlayerId, m_gameMode == PetDuelGameType.Arena);
		m_moduleChangeMap.Value.InitModule(GetSelectMapId(), OnClickChangeMap);
		m_moduleChangeMap.Value.SetActive(active: true);
		EnsurePvpMatchModule();
		GetPvpMatchModule()?.SetCancelText(TDWordsTable.GetValue("residual_code_moduleviewteamready_04"));
		RefreshActionButtons();
		if (m_enemyPlayerId.HasValue)
		{
			m_moduleKiboDuelEnemyInfo.Value.InitModulePvpEnemy(m_enemyPlayerId.Value);
		}
	}

	private int GetSelectMapId()
	{
		if (!m_selectMapIds.TryGetValue((int)m_gameMode, out var value))
		{
			return 0;
		}
		return value;
	}

	private void HandleDuelListEntry()
	{
		m_mode = 1;
		KiboDuelArenaLuaWrapper.SetCurKiboArenaMode(EKiboArenaMode.pve);
		m_dungeonId = GetKiboDuelCfg(m_levelId).dungeonId;
		StoreSetCurChallengeLevelId(m_levelId);
		m_kiBoDuelCfg = GetKiboDuelCfg(m_levelId);
		if (m_kiBoDuelCfg.rowOffset == 0)
		{
			MJLog.LogError("kiBoDuelCfg is nil, levelId: {0}", m_levelId, ELogModule.KiboDuel);
		}
		m_levelType = (KiBoDuelStore.KiboDuelLevelType)m_kiBoDuelCfg.levelType;
		m_gameMode = (PetDuelGameType)m_kiBoDuelCfg.duelMode;
		RefreshActionButtons();
		m_bHeroModLoaded = false;
		m_bNpcModLoaded = false;
		m_modulePetDuelRecElementPrepare.Value.InitModule(m_levelId);
		m_modulePetDuelRecElementPrepare.Value.SetRecLevel(m_levelId);
		m_activePrepareBoard.Value = true;
		string value = m_kiBoDuelCfg.levelTalk.value ?? string.Empty;
		if (m_enemyTalk != null)
		{
			m_enemyTalk.gameObject.SetActive(!string.IsNullOrEmpty(value));
		}
		m_txtEnemyTalk.Value = value;
		InitDuelDetail();
		OpenPetDuelScene();
	}

	private void RegisterEventListeners()
	{
		m_onClosePetBoxAction = m_editCore.OnClosePetBox;
		LuaShitManager.L_PetStore.DoStoreListenCallFunc("closePetBox", m_onClosePetBoxAction);
		KiboArenaSystemManager kiboArenaSystemMgr = AzurWorld.KiboArenaSystemMgr;
		kiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SyncPvpMatchSucess, OnSyncPvpMatchSucess);
		kiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SyncPvpMatchCancel, OnSyncPvpMatchCancel);
		kiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SyncPvpLeaveRoom, OnSyncPvpLeaveRoom);
		kiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SyncPvpChangeMapReq, OnSyncPvpChangeMapReq);
		kiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SyncPvpChangeMapReply, OnSyncPvpChangeMapReply);
		kiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SyncPvpChangeUIStatus, OnSyncPvpChangeUIStatus);
		kiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SyncPvpChangeFormation, OnSyncPvpChangeFormation);
		kiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SyncPvpChangeHero, OnSyncPvpChangeHero);
		kiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.KiboArenaRankActivityEnd, OnKiboArenaRankActivityEnd);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		AzurWorld.HUDMgr.SetAllVisible(visible: false, "pagePetDuelMain");
	}

	private void UnRegisterEventListeners()
	{
		LuaShitManager.L_PetStore?.DoStoreUnListenCallFunc("closePetBox", m_onClosePetBoxAction);
		m_onClosePetBoxAction = null;
		KiboArenaSystemManager kiboArenaSystemMgr = AzurWorld.KiboArenaSystemMgr;
		kiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SyncPvpMatchSucess, OnSyncPvpMatchSucess);
		kiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SyncPvpMatchCancel, OnSyncPvpMatchCancel);
		kiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SyncPvpLeaveRoom, OnSyncPvpLeaveRoom);
		kiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SyncPvpChangeMapReq, OnSyncPvpChangeMapReq);
		kiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SyncPvpChangeMapReply, OnSyncPvpChangeMapReply);
		kiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SyncPvpChangeUIStatus, OnSyncPvpChangeUIStatus);
		kiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SyncPvpChangeFormation, OnSyncPvpChangeFormation);
		kiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SyncPvpChangeHero, OnSyncPvpChangeHero);
		kiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.KiboArenaRankActivityEnd, OnKiboArenaRankActivityEnd);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		AzurWorld.HUDMgr.SetAllVisible(visible: true, "pagePetDuelMain");
	}

	private void OnSyncPvpMatchSucess(EKiboArenaSystemEvent id, VarList data)
	{
		if (m_mode == 5 || m_mode == 6)
		{
			m_enemyPlayerId = KiboDuelArenaLuaWrapper.GetPetDuelArenaPvpEnemyPlayerId();
			if (m_mode != 5 || !m_match)
			{
				GetPvpMatchModule()?.HideMatchSuccess();
				RefreshActionButtons();
				return;
			}
			m_match = false;
			StopAudioSafe(ref m_curAudio);
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_22_Matched");
			GetPvpMatchModule()?.ShowMatchSuc(RefreshActionPresentation);
			RefreshActionButtons();
			RemoveNamedTimer("petDuelPvpMatch");
		}
	}

	private void OnSyncPvpMatchCancel(EKiboArenaSystemEvent id, VarList data)
	{
		if (m_mode == 5 && m_match)
		{
			HandleCancelMatch();
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_44"));
		}
	}

	private void OnSyncPvpLeaveRoom(EKiboArenaSystemEvent id, VarList data)
	{
		if (m_mode == 5 || m_mode == 6)
		{
			m_isCallClose = true;
			UIManager.Close(name);
		}
	}

	private void OnSyncPvpChangeMapReq(EKiboArenaSystemEvent id, VarList data)
	{
		int num = data.GetInt(0);
		int num2 = data.GetInt(1);
		int selectMapId = GetSelectMapId();
		int num3 = (TDDungeonTable.TryGetKiboArenaPvpMapId(num, out var mapId) ? mapId : 0);
		string arg = ((selectMapId == 0) ? TDWordsTable.GetValue("ui_kiboDuel_60") : GetKiboDuelMapName(selectMapId));
		string arg2 = ((num3 == 0) ? TDWordsTable.GetValue("ui_kiboDuel_60") : GetKiboDuelMapName(num3));
		if (m_enemyPlayerId.HasValue && num2 == m_enemyPlayerId.Value)
		{
			m_isReqSender = false;
			m_pendingReplyDungeonId = num;
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("playerId", num2);
			luaOptions.table.Set("title", TDWordsTable.GetValue("ui_kiboDuel_40"));
			luaOptions.table.Set("content", TDWordsTable.Get("ui_kiboDuel_83", arg, arg2));
			luaOptions.table.Set("showMode", 4);
			luaOptions.table.Set<string, lua_CSFunction>("acceptAction", OnLuaAcceptMapChange);
			luaOptions.table.Set<string, lua_CSFunction>("cancelAction", OnLuaRejectMapChange);
			UIManager.Open("pageKiboDuelInviteWaiting", luaOptions);
		}
		else if (num2 == (int)AzurWorld.playerMgr.myPlayerId)
		{
			m_isReqSender = true;
			LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions2.table.Set("playerId", num2);
			luaOptions2.table.Set("title", TDWordsTable.GetValue("ui_kiboDuel_25"));
			luaOptions2.table.Set("content", TDWordsTable.Get("ui_kiboDuel_83", arg, arg2));
			luaOptions2.table.Set("showMode", 3);
			luaOptions2.table.Set<string, lua_CSFunction>("cancelAction", OnLuaCancelMapChangeReq);
			UIManager.Open("pageKiboDuelInviteWaiting", luaOptions2);
		}
	}

	private void OnSyncPvpChangeMapReply(EKiboArenaSystemEvent id, VarList data)
	{
		int num = data.GetInt(0);
		UIManager.Close("pageKiboDuelInviteWaiting");
		switch (num)
		{
		case 1:
		{
			int dungeonId = data.GetInt(1);
			int num2 = (TDDungeonTable.TryGetKiboArenaPvpMapId(dungeonId, out var mapId) ? mapId : 0);
			m_dungeonId = dungeonId;
			m_moduleChangeMap.Value.RefreshView(num2);
			m_selectMapIds.set_Item((int)m_gameMode, num2);
			if (m_isReqSender)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_27"));
			}
			break;
		}
		case 2:
			if (m_isReqSender)
			{
				m_changeMapTarget = 0;
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_28"));
			}
			break;
		case 4:
			if (!m_isReqSender)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_26"));
			}
			break;
		}
	}

	private void OnSyncPvpChangeUIStatus(EKiboArenaSystemEvent id, VarList data)
	{
		if (m_mode != 6)
		{
			return;
		}
		int num = (m_enemyUIStatus = data.GetInt(0));
		m_moduleEnemyReady.Value.SetPlayerState((PetDuelPlayerState)num);
		if (num != 1)
		{
			if (m_onStartGameCD)
			{
				HandleCancelStartGameCountdown();
				HandleReady(isReady: false);
			}
		}
		else if (num == 1 && m_ready)
		{
			OnStartGameCountdown();
		}
	}

	private void OnSyncPvpChangeHero(EKiboArenaSystemEvent id, VarList data)
	{
		if (!(m_npcParent == null))
		{
			InitModNPC(bSwitch: true);
		}
	}

	private void OnSyncPvpChangeFormation(EKiboArenaSystemEvent id, VarList data)
	{
		if (m_mode != 6 && m_mode != 5)
		{
			return;
		}
		if (!m_binit)
		{
			RefreshEnemyEmptyFormationInfo();
			return;
		}
		RemoveNamedTimer("enemyFormationRefresh");
		if (!m_enemyCardsAnim.gameObject.activeInHierarchy)
		{
			RefreshEnemyEmptyFormationInfo();
			return;
		}
		m_enemyCardsAnim.Stop();
		AnimationState animationState = m_enemyCardsAnim.get_Item("anim_PetDuelMain_enemyContent_refresh");
		animationState.time = 0f;
		animationState.speed = 1f;
		animationState.weight = 1f;
		m_enemyCardsAnim.Play("anim_PetDuelMain_enemyContent_refresh");
		NewOrResetTimer("enemyFormationRefresh", RefreshEnemyEmptyFormationInfo, 0.3f);
	}

	private void RestoreEnemyFormationView()
	{
		if (m_binit && m_enemyCardsAnim.gameObject.activeInHierarchy)
		{
			RemoveNamedTimer("enemyFormationRefresh");
			if (m_mode == 5 || m_mode == 6)
			{
				RefreshEnemyEmptyFormationInfo();
			}
			m_enemyCardsAnim.Stop();
			AnimationState animationState = m_enemyCardsAnim.get_Item("anim_PetDuelMain_enemyContent_refresh");
			animationState.enabled = true;
			animationState.weight = 1f;
			animationState.time = animationState.length;
			m_enemyCardsAnim.Sample();
			m_enemyCardsAnim.Stop();
		}
	}

	private void OnKiboArenaRankActivityEnd(EKiboArenaSystemEvent id, VarList data)
	{
		UIManager.Close(name);
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_74"));
	}

	private static int OnLuaAcceptMapChange(IntPtr L)
	{
		if (s_current != null)
		{
			KiboDuelArenaLuaWrapper.ReqReplyMapChange(s_current.m_pendingReplyDungeonId, accept: true);
		}
		return 0;
	}

	private static int OnLuaRejectMapChange(IntPtr L)
	{
		if (s_current != null)
		{
			KiboDuelArenaLuaWrapper.ReqReplyMapChange(s_current.m_pendingReplyDungeonId, accept: false);
		}
		return 0;
	}

	private static int OnLuaCancelMapChangeReq(IntPtr L)
	{
		if (s_current != null)
		{
			KiboDuelArenaLuaWrapper.ReqChangeMap(s_current.m_changeMapTarget, isCancel: true);
			UIManager.Close("pageKiboDuelInviteWaiting");
		}
		return 0;
	}

	private static int OnLuaChangeMapPicked(IntPtr L)
	{
		int mapId = LuaRef.xlua_tointeger(L, 1);
		int dungeonId = LuaRef.xlua_tointeger(L, 2);
		if (s_current != null)
		{
			s_current.OnChangeMapPicked(mapId, dungeonId);
		}
		return 0;
	}

	private static int OnLuaChangeMapClosed(IntPtr L)
	{
		if (s_current != null)
		{
			s_current.OnChangeMapClosed();
		}
		return 0;
	}

	private void OnChangeMapPicked(int mapId, int dungeonId)
	{
		if (mapId != GetSelectMapId())
		{
			KiboDuelArenaLuaWrapper.ReqChangeMap(dungeonId, isCancel: false);
			m_changeMapTarget = dungeonId;
		}
	}

	private void OnChangeMapClosed()
	{
		if (m_modulePlayerReady.Value != null)
		{
			m_modulePlayerReady.Value.SetPlayerState(PetDuelPlayerState.UnReady);
		}
	}

	private void OnClickChangeMap()
	{
		if (m_enemyUIStatus == 3)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_24"));
			return;
		}
		if (m_ready)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_22"));
			return;
		}
		m_modulePlayerReady.Value.SetPlayerState(PetDuelPlayerState.MapEdit);
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("mapId", GetSelectMapId());
		luaOptions.table.Set("gameMode", (int)m_gameMode);
		luaOptions.table.Set<string, lua_CSFunction>("callback", OnLuaChangeMapPicked);
		luaOptions.table.Set<string, lua_CSFunction>("close_callback", OnLuaChangeMapClosed);
		UIManager.Open("pagePetDuelChangeMap", luaOptions);
	}

	private void InitDuelDetail()
	{
		m_moduleKiboDuelPlayerInfo.Value.InitModulePlayerSelf(isPvp: false);
		m_moduleKiboDuelEnemyInfo.Value.InitModuleNpcEnmey(m_levelId);
	}

	private void SwitchPage(bool isFormation)
	{
		m_activePrepareBoard.Value = true;
		SetNpcHeroModelShow(isShow: true);
		CheckStartDuelCondition();
		m_editCore.RefreshPlayerFormationInfo();
		RestoreEnemyFormationView();
		RestorePrepareViewIfNeeded();
	}

	private void RestorePrepareViewIfNeeded()
	{
		if (m_prepareViewNeedsRestore && m_binit && m_activePrepareBoard.Value && !(m_sceneMainAnim == null) && m_sceneMainAnim.gameObject.activeInHierarchy)
		{
			m_prepareViewNeedsRestore = false;
			ChangeModeBg(isPrepare: true);
			m_sceneMainAnim.Stop();
			AnimationState animationState = m_sceneMainAnim.get_Item("anim_petDuelScene_AnimRoot_Main_in");
			animationState.enabled = true;
			animationState.weight = 1f;
			animationState.time = animationState.length;
			m_sceneMainAnim.Sample();
			m_sceneMainAnim.Stop();
			m_prepareRootAnim.Stop();
			AnimationState animationState2 = m_prepareRootAnim.get_Item("anim_PetDuelMain_PrepareRoot_in");
			animationState2.enabled = true;
			animationState2.weight = 1f;
			animationState2.time = animationState2.length;
			m_prepareRootAnim.Sample();
			m_prepareRootAnim.Stop();
			m_prepareRootAnim.Play("anim_PetDuelMain_PrepareRoot_hold");
			GetPvpMatchModule()?.RestorePresentation();
			RefreshActionButtons();
		}
	}

	private void OnGameReconnected(EGameConnectStatus status, VarList args)
	{
		if (!m_isSubFormation && (m_mode == 6 || m_mode == 5))
		{
			m_prepareViewNeedsRestore = true;
			RestorePrepareViewIfNeeded();
		}
	}

	private void SetNpcHeroModelShow(bool isShow)
	{
		if (m_npcParent != null)
		{
			if (m_npcParent.gameObject.activeSelf != isShow && m_heroNpcSwitchEft != null)
			{
				m_heroNpcSwitchEft.SetActive(value: false);
			}
			m_npcParent.gameObject.SetActive(isShow);
		}
	}

	private void InitPagePrepare()
	{
		InitModNPC();
		RefreshEnemyFormationInfo();
		InitPrepareFormation();
		SwitchPage(isFormation: false);
		RefreshHeroShow(bSwitch: false);
	}

	private void InitPagePreparePvp()
	{
		if (m_mode == 6)
		{
			InitModNPC();
		}
		RefreshEnemyEmptyFormationInfo();
		InitPrepareFormation();
		SwitchPage(isFormation: false);
		RefreshHeroShow(bSwitch: false);
	}

	private void InitPrepareFormation()
	{
		bool flag = m_gameMode == PetDuelGameType.Arena;
		m_editCore.InitFormationData(flag);
		m_editCore.SelectFormationSlotId = (flag ? StoreGetCurPetDuelArenaFormationSlot() : StoreGetCurPetDuelFormationSlot());
		if (m_editCore.SelectFormationSlotId == 0 || m_editCore.SelectFormationSlotId < 1 || m_editCore.SelectFormationSlotId > 5)
		{
			m_editCore.SelectFormationSlotId = 1;
		}
		if (m_levelId > 0)
		{
			if (AzurWorld.KiboDuelSystemMgr.IsTrialDuel(m_levelId))
			{
				m_editCore.SelectFormationSlotId = 0;
				m_editCore.InitTrialFormation(0);
			}
			else if (TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().IsKiboLock(m_levelId))
			{
				m_editCore.SelectFormationSlotId = 0;
				if (flag)
				{
					m_editCore.RefreshLockArenaFormationInfo(0);
				}
				else
				{
					m_editCore.RefreshLockFormationInfo(0);
				}
			}
			else if (StoreGetIsTrailPetLevel())
			{
				m_editCore.SelectFormationSlotId = 0;
				m_editCore.RefreshEmptyFormationInfo(0);
			}
		}
		m_editCore.ApplyFormationSlot((flag && m_mode == 6 && !m_isSubFormation) ? m_onInitialPvpFormationApplied : null);
		m_editCore.RepeatCheck();
		m_editCore.SelectSlotId = 1;
		m_editCore.SelectHeroGuid = -1L;
	}

	private void OnInitialPvpFormationApplied()
	{
		if (s_current == this && isShowed && m_mode == 6)
		{
			m_modulePlayerReady.Value.SyncPlayerState();
		}
	}

	private void CheckStartDuelCondition()
	{
		m_startConditionInvalid = false;
		List<PetDuelEditPetSlot> petsAt = m_editCore.GetPetsAt(m_editCore.SelectFormationSlotId);
		m_condNotAllPetUseable = false;
		if (petsAt != null)
		{
			for (int i = 0; i < petsAt.Count; i++)
			{
				bool flag = !StoreCheckPetValid(petsAt.get_Item(i), m_levelId);
				m_condNotAllPetUseable |= flag;
			}
		}
		m_minimumKibo = GetKiboDuelCfg(m_levelId).minimumKibo;
		int validPetNum = m_editCore.GetValidPetNum(petsAt);
		m_condCostNotAvailable = StoreCheckCostCondition(petsAt);
		m_condMiniKiboNum = m_minimumKibo <= validPetNum;
		if (m_gameMode == PetDuelGameType.Battle)
		{
			m_editCore.CheckSkillUsable();
		}
		m_condSkillUsable = true;
		if (m_gameMode == PetDuelGameType.Battle)
		{
			if (!m_condSkillUsable)
			{
				m_txtDuelTip.Value = TDWordsTable.GetValue("notice_pagePetPrepareDuel_03");
			}
			m_startConditionInvalid = m_condNotAllPetUseable || !m_condMiniKiboNum || !m_condSkillUsable;
		}
		else if (m_gameMode == PetDuelGameType.Arena)
		{
			if (m_condCostNotAvailable)
			{
				m_txtDuelTip.Value = TDWordsTable.GetValue("ui_kiboDuel_07");
			}
			m_startConditionInvalid = m_condNotAllPetUseable || !m_condMiniKiboNum || m_condCostNotAvailable;
		}
		if (m_condNotAllPetUseable)
		{
			m_txtDuelTip.Value = TDWordsTable.GetValue("notice_pagePetPrepareDuel_01");
		}
		else if (!m_condMiniKiboNum)
		{
			m_txtDuelTip.Value = TDWordsTable.Get("notice_pagePetPrepareDuel_02", m_minimumKibo);
		}
		if (m_gameMode == PetDuelGameType.Arena)
		{
			CheckStartMatchCondition();
		}
		RefreshActionButtons();
	}

	private void CheckStartMatchCondition()
	{
		bool flag = StoreCheckRepeatKibo(m_editCore.GetPetsAt(m_editCore.SelectFormationSlotId));
		m_startConditionInvalid |= flag;
		if (flag)
		{
			m_txtDuelTip.Value = TDWordsTable.GetValue("ui_kiboDuel_11");
		}
	}

	private void RefreshActionButtons()
	{
		bool flag = m_activePrepareBoard.Value && ((m_mode == 6 && m_ready) || (m_mode == 5 && m_match));
		bool flag2 = m_activePrepareBoard.Value && !flag && !m_onStartGameCD && !IsPvpMatchMultiBgActive();
		m_activeBtnBlack.Value = flag2 && !m_startConditionInvalid;
		m_activeBtnInvalid.Value = flag2 && m_startConditionInvalid;
		GetPvpMatchModule()?.SetBtnCancelMatchActive(flag);
		string key;
		if (m_mode == 6)
		{
			key = "residual_code_moduleviewteamready_03";
		}
		else
		{
			key = ((m_mode == 5 && !m_enemyPlayerId.HasValue) ? "residual_code_moduleviewteamready_01" : "ui_kiboDuel_41");
		}
		m_txtBtn.Value = TDWordsTable.GetValue(key);
	}

	private void RefreshActionPresentation()
	{
		RefreshActionButtons();
		if (m_mode == 6)
		{
			m_moduleChangeMap.Value.SetActive(!m_onStartGameCD && !IsPvpMatchMultiBgActive());
		}
		RefreshTopBarVisibility();
	}

	private void RefreshTopBarVisibility()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(!m_ready && !m_match && !m_onStartGameCD && !IsPvpMatchMultiBgActive() && !IsPvpMatchSucRootActive());
	}

	private void RefreshEnemyFormationInfo()
	{
		List<CellIconPetDuelEntranceNewData> list = new List<CellIconPetDuelEntranceNewData>();
		TDKiboDuel kiboDuelCfg = GetKiboDuelCfg(m_levelId);
		if (kiboDuelCfg.enemy != null)
		{
			foreach (int item in kiboDuelCfg.enemy)
			{
				list.Add(new CellIconPetDuelEntranceNewData
				{
					petCfgId = item,
					petLv = kiboDuelCfg.recommendLevel,
					cellMode = PetDuelEntranceCellMode.PrepareEnemy
				});
			}
		}
		list.Reverse();
		SetFixedCellList(m_listEnemyPet, ref m_enemyPetItems, list, forceRebuild: false);
	}

	private void RefreshEnemyEmptyFormationInfo()
	{
		List<CellIconPetDuelEntranceNewData> list = new List<CellIconPetDuelEntranceNewData>();
		if (m_mode == 5)
		{
			for (int i = 0; i < 8; i++)
			{
				list.Add(new CellIconPetDuelEntranceNewData
				{
					petCfgId = 0,
					cellMode = PetDuelEntranceCellMode.PreparePvp,
					catchItem = 0
				});
			}
		}
		else if (m_mode == 6)
		{
			LuaTable petDuelArenaPvpEnemyFormationInfo = KiboDuelArenaLuaWrapper.GetPetDuelArenaPvpEnemyFormationInfo();
			List<PetDuelPetInfo> list2 = null;
			if (petDuelArenaPvpEnemyFormationInfo != null && petDuelArenaPvpEnemyFormationInfo.ContainsKey("pet_guids"))
			{
				list2 = petDuelArenaPvpEnemyFormationInfo.Get<List<PetDuelPetInfo>>("pet_guids");
			}
			for (int j = 0; j < 8; j++)
			{
				int catchItem = 0;
				PetDuelEntranceCellMode cellMode = PetDuelEntranceCellMode.PrepareEnemy;
				if (list2 != null && j < list2.Count)
				{
					PetDuelPetInfo petDuelPetInfo = list2.get_Item(j);
					if (petDuelPetInfo.id != 0)
					{
						catchItem = (int)petDuelPetInfo.catchItem;
						cellMode = PetDuelEntranceCellMode.PreparePvp;
					}
				}
				list.Add(new CellIconPetDuelEntranceNewData
				{
					petCfgId = 0,
					cellMode = cellMode,
					catchItem = catchItem
				});
			}
			petDuelArenaPvpEnemyFormationInfo?.Dispose();
			list.Reverse();
		}
		SetFixedCellList(m_listEnemyPet, ref m_enemyPetItems, list, forceRebuild: false);
	}

	private static void SetFixedCellList(LListBinderModuleWrap<CellIconPetDuelEntranceNew> list, ref List<CellIconPetDuelEntranceNewData> dataRef, List<CellIconPetDuelEntranceNewData> items, bool forceRebuild)
	{
		dataRef = items;
		bool flag = false;
		if (list.ModuleTable != null)
		{
			using Dictionary<int, CellIconPetDuelEntranceNew>.ValueCollection.Enumerator enumerator = list.ModuleTable.GetEnumerator();
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				flag = true;
			}
		}
		if ((!forceRebuild & flag) && list.Count == items.Count)
		{
			for (int i = 0; i < items.Count; i++)
			{
				if (list.ModuleTable != null && list.ModuleTable.TryGetCell(i, out var cell))
				{
					cell?.SetDataContent(items.get_Item(i), i);
				}
			}
		}
		else
		{
			list.Count = 0;
			list.Count = items.Count;
		}
	}

	private void OnAddPreparePetCell(GameObject go, int index, bool isReload, CellIconPetDuelEntranceNew cell)
	{
		if (cell != null && m_preparePetItems != null && index >= 0 && index < m_preparePetItems.Count)
		{
			cell.SetDataContent(m_preparePetItems.get_Item(index), index);
		}
	}

	private void OnAddEnemyPetCell(GameObject go, int index, bool isReload, CellIconPetDuelEntranceNew cell)
	{
		if (cell != null && m_enemyPetItems != null && index >= 0 && index < m_enemyPetItems.Count)
		{
			cell.SetDataContent(m_enemyPetItems.get_Item(index), index);
		}
	}

	private void OpenPetEditModule(int selectSlotId = 0)
	{
		m_petEditSelectSlotId = selectSlotId;
		m_activePrepareBoard.Value = false;
		RefreshActionButtons();
		SetPetEditSceneVisible(visible: true);
		SetNpcHeroModelShow(isShow: false);
		if (m_modulePlayerReady.Value != null)
		{
			m_modulePlayerReady.Value.SetPlayerState(PetDuelPlayerState.Formation);
		}
		PetEditLdm?.SetCurrentModule<ModulePetDuelPetEdit>(this, "modulePetDuelPetEdit", "UI/Pages/PetDuelOutside/modulePetDuelPetEdit");
		RefreshTopBarButtons();
	}

	private void ClosePetEditModule()
	{
		SetPetEditSceneVisible(visible: true);
		PetEditLdm?.SetCurrentModule("");
	}

	public void SetPetEditSceneVisible(bool visible)
	{
		m_petEditSceneVisible = visible;
		if (!(m_root != null))
		{
			return;
		}
		if (m_root.activeSelf != visible)
		{
			if (m_heroSwitchEft != null)
			{
				m_heroSwitchEft.SetActive(value: false);
			}
			if (m_heroNpcSwitchEft != null)
			{
				m_heroNpcSwitchEft.SetActive(value: false);
			}
		}
		if (!visible && m_sceneMainAnim != null)
		{
			m_sceneMainAnim.playAutomatically = false;
		}
		m_root.SetActive(visible);
	}

	private bool IsPetEditModuleActive()
	{
		if (PetEditLdm != null)
		{
			return PetEditLdm.currentModuleName == "modulePetDuelPetEdit";
		}
		return false;
	}

	private ModulePetDuelPvpMatch GetPvpMatchModule()
	{
		return PvpMatchLdm?.GetCurrentUIModule() as ModulePetDuelPvpMatch;
	}

	private void EnsurePvpMatchModule()
	{
		PvpMatchLdm?.SetCurrentModule(this, "modulePetDuelPvpMatch", "UI/Pages/PetDuelOutside/modulePetDuelPvpMatch", ELPrefabLoadType.ForceSync, (ModulePetDuelPvpMatch module) =>
		{
			module?.SetOnCancelListener(OnClickCancel);
		});
	}

	private bool IsPvpMatchMultiBgActive()
	{
		return GetPvpMatchModule()?.IsMultiBgActive ?? false;
	}

	private bool IsPvpMatchSucRootActive()
	{
		return GetPvpMatchModule()?.IsMatchSucRootActive ?? false;
	}

	private bool IsHeroEditModuleActive()
	{
		if (HeroEditLdm != null)
		{
			return HeroEditLdm.currentModuleName == "modulePetDuelHeroEdit";
		}
		return false;
	}

	public void OnModuleEditExit(bool saved, int slotId)
	{
		if (slotId > 0)
		{
			m_editCore.SelectFormationSlotId = slotId;
		}
		if (m_isSubFormation)
		{
			UIManager.Close(name);
			return;
		}
		ClosePetEditModule();
		RefreshTopBarButtons();
		if (m_modulePlayerReady.Value != null)
		{
			m_modulePlayerReady.Value.SetPlayerState(PetDuelPlayerState.UnReady);
		}
		m_isPlayingAnimation = true;
		SwitchPage(isFormation: false);
		m_playerCardsAnim.Play("anim_PetDuelMain_playerContent_in1");
		GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_VS");
		AddTimerOnce(0.6f, () =>
		{
			m_isPlayingAnimation = false;
			if (m_playerCardsAnim != null)
			{
				m_playerCardsAnim.Play("anim_PetDuelMain_playerContent_reset");
			}
		});
	}

	private void OnClickEmpty()
	{
	}

	private void OnBtnChangeHero(bool isChangeHero)
	{
		if (isChangeHero && IsPetEditModuleActive())
		{
			return;
		}
		m_activePrepareBoard.Value = !isChangeHero;
		RefreshActionButtons();
		SetNpcHeroModelShow(!isChangeHero);
		if (m_root != null)
		{
			ChangeModeBg(!isChangeHero);
		}
		if (m_isSubFormation)
		{
			m_hideCallback?.Invoke(!isChangeHero);
		}
		if (isChangeHero)
		{
			HeroEditLdm?.SetCurrentModule(this, "modulePetDuelHeroEdit", "UI/Pages/PetDuelOutside/modulePetDuelHeroEdit", ELPrefabLoadType.ForceSync, (ModulePetDuelHeroEdit module) =>
			{
				module?.RefreshHeroList();
				module?.PlayEnterAnim();
			});
			EnterHeroEditGamepadArea();
		}
		else
		{
			ExitHeroEditGamepadArea();
			HeroEditLdm?.SetCurrentModule("");
		}
		if (!isChangeHero)
		{
			if (m_characterAnchorFit != null)
			{
				m_characterAnchorFit.followTrans = m_playerModelHeadRoot;
			}
			m_editCore.SaveFormationInfoNew(isChangeHero: true, applyFormation: true);
			m_modulePlayerReady.Value.SetPlayerState(PetDuelPlayerState.UnReady);
			m_isPlayingAnimation = true;
			SwitchPage(isFormation: false);
			m_playerCardsAnim.Play("anim_PetDuelMain_playerContent_in1");
			AddTimerOnce(0.6f, () =>
			{
				m_isPlayingAnimation = false;
				if (m_playerCardsAnim != null)
				{
					m_playerCardsAnim.Play("anim_PetDuelMain_playerContent_reset");
				}
			});
		}
		else
		{
			if (m_characterAnchorFit != null)
			{
				m_characterAnchorFit.followTrans = m_modelHeadRootEdit;
			}
			if (m_root != null)
			{
				m_sceneRootAnim.Play("anim_petDuelScene_SceneRoot_in1");
			}
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_06_SetupCharacter_In");
			if (m_modulePlayerReady.Value != null)
			{
				m_modulePlayerReady.Value.SetPlayerState(PetDuelPlayerState.Formation);
			}
		}
		RefreshTopBarButtons();
		FindHeroModel();
		SetCharacterPosition();
		RefreshHeroSwitchGlowMaterial();
	}

	private void OnInputBindingInitialized()
	{
		if (IsHeroEditModuleActive())
		{
			EnterHeroEditGamepadArea();
		}
		else if (IsPetEditModuleActive())
		{
			UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
			if (!(instance.CurrentState is PageAreaState pageAreaState) || !string.Equals(pageAreaState.pageName, name, StringComparison.OrdinalIgnoreCase) || (!(pageAreaState.areaName == "petRightArea") && !(pageAreaState.areaName == "petLeftArea")))
			{
				instance.PushArea(name, "petRightArea", 0, 0);
			}
		}
	}

	private void EnterHeroEditGamepadArea()
	{
		if (IsHeroEditModuleActive())
		{
			UIPageAreaStateMachine instance = UIPageAreaStateMachine.instance;
			if (instance.GetPageAreaState(name, "Default") != null && (!(instance.CurrentState is PageAreaState pageAreaState) || !string.Equals(pageAreaState.pageName, name, StringComparison.OrdinalIgnoreCase) || !(pageAreaState.areaName == "heroArea")))
			{
				ModulePetDuelHeroEdit obj = HeroEditLdm?.GetCurrentUIModule() as ModulePetDuelHeroEdit;
				obj?.navigationBinding?.SetSkipAutoSubmitOnRestoreSelected(skip: true);
				obj?.PrepareGamepadFocus();
				instance.GetPageAreaState(name, "heroArea")?.ClearPrevSelectable();
				instance.PushArea(name, "heroArea");
			}
		}
	}

	private void ExitHeroEditGamepadArea()
	{
		UIPageAreaStateMachine.instance.PopArea(name, "heroArea");
	}

	private void FindHeroModel()
	{
		if (m_heroParent == null)
		{
			return;
		}
		int childCount = m_heroParent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = m_heroParent.GetChild(i);
			if (child.gameObject.layer == 7 && child.gameObject.activeSelf)
			{
				m_heroModel = child.gameObject;
			}
		}
	}

	private void FindNpcModel()
	{
		if (m_npcParent == null)
		{
			return;
		}
		int childCount = m_npcParent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = m_npcParent.GetChild(i);
			if (child.gameObject.layer == 7 && child.gameObject.activeSelf)
			{
				m_npcModel = child.gameObject;
			}
		}
	}

	public void RefreshHeroShow(bool bSwitch)
	{
		ulong heroAt = m_editCore.GetHeroAt(m_editCore.SelectFormationSlotId);
		if (heroAt == 0 || heroAt != (ulong)m_editCore.SelectHeroGuid)
		{
			if (heroAt == 0 && m_editCore.SelectHeroGuid <= 0)
			{
				m_editCore.SelectHeroGuid = (long)AzurWorld.heroMgr.GetDefaultHeroGuid();
			}
			if (m_editCore.SelectHeroGuid <= 0)
			{
				m_editCore.SelectHeroGuid = (long)heroAt;
			}
			m_editCore.CurFormationHeroData.set_Item(m_editCore.SelectFormationSlotId, (ulong)m_editCore.SelectHeroGuid);
			RefreshHeroModel(bSwitch);
		}
	}

	private void RefreshHeroModel(bool bSwitch)
	{
		if (m_isSubFormation)
		{
			return;
		}
		int heroConfigId;
		TDHero heroCfg;
		if (m_editCore.SelectFormationSlotId == 0 && !bSwitch && AzurWorld.KiboDuelSystemMgr.IsTrialDuel(m_levelId))
		{
			heroConfigId = (int)m_editCore.SelectHeroGuid;
			heroCfg = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroConfigId);
		}
		else
		{
			Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero((ulong)m_editCore.SelectHeroGuid);
			if (hero == null)
			{
				MJLog.LogError("英雄数据不存在 heroGuid = {0}", m_editCore.SelectHeroGuid, ELogModule.KiboDuel);
				return;
			}
			heroConfigId = hero.configId;
			heroCfg = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroConfigId);
		}
		m_selectHeroConfigId = heroConfigId;
		int clothingId = AzurWorld.heroMgr.GetUsingClothingId((ulong)m_editCore.SelectHeroGuid, heroCfg.id);
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
		int num = ((data.rowOffset > 0) ? data.unitId : 0);
		if (num > 0)
		{
			string path = GameUtil.GetAvatarModelPathByUnitId(num, 0);
			if (heroCfg.id == GameUtil.GetDefaultHeroId(1) || heroCfg.id == GameUtil.GetDefaultHeroId(2))
			{
				AvatarData playerModData = GameUtil.GetPlayerModData((heroCfg.id == GameUtil.GetDefaultHeroId(1)) ? 1 : 2);
				path = GameUtil.GetMainHeroPath(heroCfg.id, playerModData, playerModData?.GetClothId() ?? 0);
			}
			m_isLoadingHero = true;
			UIModelLoadHeroModelAsync(path, GetKiBoDuelFormationHeroTransOffset(heroCfg), GetKiBoDuelFormationHeroTransEuler(heroCfg), GetKiBoDuelHeroPrepareTransScale(heroCfg), (GameObject go) =>
			{
				OnHeroModelLoaded(go, heroConfigId, clothingId, heroCfg, bSwitch);
			}, m_heroParent);
		}
	}

	private void OnHeroModelLoaded(GameObject go, int heroConfigId, int clothingId, TDHero heroCfg, bool bSwitch)
	{
		if (go == null || m_heroParent == null)
		{
			return;
		}
		BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), go) as BiologyAvatar;
		if (biologyAvatar != null)
		{
			biologyAvatar.isSync = true;
		}
		bool flag = m_editCore.SelectHeroGuid == (long)AzurWorld.heroMgr.GetDefaultHeroGuid();
		DestroyHeroEntity();
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set(1, "KiboDuelUi");
		int t = (flag ? heroConfigId : clothingId);
		m_entity = LuaShitManager.GetTable("L_EntityManager").DoFunc<int, GameObject, bool, object, LuaTable, EUIEntityEntranceType, LuaTable>("generateSimpleHero", t, go, flag, null, luaTable, EUIEntityEntranceType.PetDuel);
		luaTable.Dispose();
		PlayableAnimator playableAnimator = ((m_entity != null) ? m_entity.Get<PlayableAnimator>("playableAnimator") : null);
		if (playableAnimator != null)
		{
			playableAnimator.Play("KiboDuelUi");
		}
		else
		{
			MJLog.LogError("PagePetDuelMain.OnHeroModelLoaded entity.playableAnimator 为 null", ELogModule.KiboDuel);
		}
		m_characterAnchorFit = m_heroParent.GetComponent<CharacterAnchorFit>();
		if (m_characterAnchorFit != null)
		{
			m_characterAnchorFit.followTrans = (bSwitch ? m_modelHeadRootEdit : m_playerModelHeadRoot);
		}
		if (m_jumpToChangeHero)
		{
			m_jumpToChangeHero = false;
			OnBtnChangeHero(isChangeHero: true);
		}
		FindHeroModel();
		SetCharacterPosition();
		m_isLoadingHero = false;
		m_bHeroModLoaded = true;
		if (m_bHeroModLoaded && m_bNpcModLoaded && !m_binit)
		{
			m_binit = true;
			LoadModelCallBack();
		}
		else if (m_bHeroModLoaded && !m_binit && m_isSubFormation)
		{
			m_binit = true;
			AddTimerOnce(0.1f, () =>
			{
				UIManager.CloseCutin();
			});
		}
		if (bSwitch)
		{
			LoadEffectModel(heroConfigId, m_heroParent, GetKiBoDuelFormationHeroTransOffset(heroCfg));
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_07_SetupCharacter_Select");
		}
	}

	private void SetCharacterPosition()
	{
		if (m_heroModel == null || !(m_characterAnchorFit != null))
		{
			return;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_selectHeroConfigId);
		if (data.rowOffset != 0)
		{
			float num;
			Vector3 localPosition;
			Vector3 euler;
			Vector3 localScale;
			if (!IsHeroEditModuleActive())
			{
				num = GetKiBoDuelHeroPrepareTransYOffset(data);
				localPosition = GetKiBoDuelHeroPrepareTransXZOffset(data);
				euler = GetKiBoDuelHeroPrepareTransEuler(data);
				localScale = GetKiBoDuelHeroPrepareTransScale(data);
			}
			else
			{
				num = GetKiBoDuelFormationHeroTransYOffset(data);
				localPosition = GetKiBoDuelFormationHeroTransXZOffset(data);
				euler = GetKiBoDuelFormationHeroTransEuler(data);
				localScale = GetKiBoDuelFormationHeroTransScale(data);
			}
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				num += 0.1f;
			}
			m_characterAnchorFit.SetModelHeight(num);
			m_heroModel.transform.localPosition = localPosition;
			m_heroModel.transform.localRotation = Quaternion.Euler(euler);
			m_heroModel.transform.localScale = localScale;
		}
	}

	private void LoadEffectModel(int heroCfgId, Transform heroParent, Vector3 heroPos)
	{
		int element = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroCfgId).element;
		if (element != m_lastElementId)
		{
			RecycleEffectModel();
			m_lastElementId = element;
		}
		if (m_heroSwitchEft == null)
		{
			string elementAdmissionEffect = GetElementAdmissionEffect(element);
			m_heroSwitchEft = UIManager.uiLoader.Spawn(elementAdmissionEffect);
			m_heroSwitchEft.transform.SetParent(heroParent);
			Transform transform = m_heroSwitchEft.transform.Find("Middle/glow");
			m_heroSwitchGlowRenderer = ((transform != null) ? transform.GetComponent<ParticleSystemRenderer>() : null);
		}
		else
		{
			m_heroSwitchEft.SetActive(value: false);
		}
		m_heroSwitchEft.transform.localPosition = heroPos;
		RefreshHeroSwitchGlowMaterial();
		m_heroSwitchEft.SetActive(value: true);
	}

	private void RefreshHeroSwitchGlowMaterial()
	{
		if (m_heroSwitchGlowRenderer == null)
		{
			return;
		}
		Material sharedMaterial = m_heroSwitchGlowRenderer.sharedMaterial;
		if (sharedMaterial != m_heroSwitchGlowMaskMaterial && sharedMaterial != m_heroSwitchGlowOriginalMaterial)
		{
			if (m_heroSwitchGlowMaskMaterial != null)
			{
				UnityEngine.Object.Destroy(m_heroSwitchGlowMaskMaterial);
			}
			m_heroSwitchGlowMaskMaterial = null;
			m_heroSwitchGlowOriginalMaterial = sharedMaterial;
		}
		UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
		AzurRendererData azurRendererData = ((asset != null) ? (asset.sceneRendererData as AzurRendererData) : null);
		if (azurRendererData == null || !azurRendererData.ismobilepipeline || !IsHeroEditModuleActive())
		{
			if (sharedMaterial == m_heroSwitchGlowMaskMaterial && m_heroSwitchGlowMaskMaterial != null)
			{
				m_heroSwitchGlowRenderer.sharedMaterial = m_heroSwitchGlowOriginalMaterial;
			}
			return;
		}
		if (m_heroSwitchGlowMaskMaterial == null)
		{
			if (m_heroSwitchGlowOriginalMaterial == null || !m_heroSwitchGlowOriginalMaterial.HasProperty(MaterialPropId.StencilRef) || !m_heroSwitchGlowOriginalMaterial.HasProperty(MaterialPropId.StencilReadMask) || !m_heroSwitchGlowOriginalMaterial.HasProperty(MaterialPropId.StencilComp))
			{
				return;
			}
			m_heroSwitchGlowMaskMaterial = new Material(m_heroSwitchGlowOriginalMaterial)
			{
				hideFlags = HideFlags.DontSave
			};
			m_heroSwitchGlowMaskMaterial.SetFloat(MaterialPropId.StencilRef, 0f);
			m_heroSwitchGlowMaskMaterial.SetFloat(MaterialPropId.StencilReadMask, 129f);
			m_heroSwitchGlowMaskMaterial.SetFloat(MaterialPropId.StencilComp, 3f);
		}
		m_heroSwitchGlowRenderer.sharedMaterial = m_heroSwitchGlowMaskMaterial;
	}

	private void ReleaseHeroSwitchGlowMaterial()
	{
		if (m_heroSwitchGlowRenderer != null && m_heroSwitchGlowMaskMaterial != null && m_heroSwitchGlowRenderer.sharedMaterial == m_heroSwitchGlowMaskMaterial)
		{
			m_heroSwitchGlowRenderer.sharedMaterial = m_heroSwitchGlowOriginalMaterial;
		}
		if (m_heroSwitchGlowMaskMaterial != null)
		{
			UnityEngine.Object.Destroy(m_heroSwitchGlowMaskMaterial);
		}
		m_heroSwitchGlowOriginalMaterial = null;
		m_heroSwitchGlowMaskMaterial = null;
	}

	private void RecycleEffectModel()
	{
		ReleaseHeroSwitchGlowMaterial();
		if (m_heroSwitchEft != null)
		{
			UnityEngine.Object.Destroy(m_heroSwitchEft);
		}
		m_heroSwitchEft = null;
		m_heroSwitchGlowRenderer = null;
	}

	private void LoadNpcEffectModel(int heroCfgId, Transform heroParent, Vector3 heroPos)
	{
		int element = TDBaseTable<TDHeroTable, TDHero, int>.GetData(heroCfgId).element;
		if (element != m_lastNpcElementId)
		{
			RecycleNpcEffectModel();
			m_lastNpcElementId = element;
		}
		if (m_heroNpcSwitchEft == null)
		{
			string elementAdmissionEffect = GetElementAdmissionEffect(element);
			m_heroNpcSwitchEft = UIManager.uiLoader.Spawn(elementAdmissionEffect);
			m_heroNpcSwitchEft.transform.SetParent(heroParent);
			m_heroNpcSwitchEft.transform.localPosition = heroPos;
		}
		else
		{
			m_heroNpcSwitchEft.SetActive(value: false);
		}
		m_heroNpcSwitchEft.SetActive(value: true);
	}

	private void RecycleNpcEffectModel()
	{
		if (m_heroNpcSwitchEft != null)
		{
			UnityEngine.Object.Destroy(m_heroNpcSwitchEft);
		}
		m_heroNpcSwitchEft = null;
	}

	private static string GetElementAdmissionEffect(int elementId)
	{
		string[] admissioneffects = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(elementId).admissioneffects;
		if (admissioneffects == null || admissioneffects.Length == 0)
		{
			return null;
		}
		return admissioneffects[0];
	}

	private void LoadModelCallBack()
	{
		UIManager.CloseCutin();
		AddTimerOnce(0.1f, () =>
		{
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_02_Setup_VS");
			m_playerCardsAnim.Play("anim_PetDuelMain_playerContent_in");
			m_enemyCardsAnim.Play("anim_PetDuelMain_enemyContent_in");
			m_prepareRootAnim.Play("anim_PetDuelMain_PrepareRoot_in");
			m_sceneRootAnim.Play("anim_petDuelScene_SceneRoot_in");
			AddTimerOnce(0.7f, () =>
			{
				if (m_playerCardsAnim != null)
				{
					m_playerCardsAnim.Play("anim_PetDuelMain_playerContent_reset");
				}
			});
			AddTimerOnce(1.233f, () =>
			{
				if (m_prepareRootAnim != null)
				{
					m_prepareRootAnim.Play("anim_PetDuelMain_PrepareRoot_hold");
				}
			});
		});
	}

	private void ChangeModeBg(bool isPrepare)
	{
		m_bg.SetActive(!isPrepare);
		m_bgPrepareFront.SetActive(isPrepare);
		m_bgPrepareBack.SetActive(isPrepare);
		m_bgStateFront.SetActive(isPrepare);
		if (m_bgStateFront1 != null)
		{
			m_bgStateFront1.SetActive(isPrepare);
		}
		m_bgVX.SetActive(isPrepare);
		m_bgStateEmptyRole.SetActive(isPrepare && m_mode == 5);
	}

	private void InitModNPC(bool bSwitch = false)
	{
		if (m_isSubFormation)
		{
			return;
		}
		TDKiboDuel kiboDuelCfg = GetKiboDuelCfg(m_levelId);
		string path = null;
		TDUnit unit = default;
		int enemyHeroId = 0;
		TDHero tDHero = default;
		Vector3 initPos = Vector3.zero;
		Vector3 vector = Vector3.zero;
		Vector3 initScale = Vector3.zero;
		if (m_mode == 1)
		{
			int resourceId = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(kiboDuelCfg.worldSpawnerId).resourceId;
			if (resourceId <= 0)
			{
				return;
			}
			initPos = GetNpcTransInfo(kiboDuelCfg, 0);
			vector = GetNpcTransInfo(kiboDuelCfg, 1);
			initScale = GetNpcTransInfo(kiboDuelCfg, 2);
			unit = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(resourceId);
			path = unit.getModel(0);
		}
		else if (m_mode == 6)
		{
			LuaTable petDuelArenaPvpEnemyFormationInfo = KiboDuelArenaLuaWrapper.GetPetDuelArenaPvpEnemyFormationInfo();
			int num = ((petDuelArenaPvpEnemyFormationInfo != null && petDuelArenaPvpEnemyFormationInfo.ContainsKey("hero")) ? petDuelArenaPvpEnemyFormationInfo.Get<int>("hero") : 0);
			int num2 = ((petDuelArenaPvpEnemyFormationInfo != null && petDuelArenaPvpEnemyFormationInfo.ContainsKey("hero_skin_id")) ? petDuelArenaPvpEnemyFormationInfo.Get<int>("hero_skin_id") : 0);
			TDHeroClothing tDHeroClothing = ((num2 > 0) ? TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(num2) : default(TDHeroClothing));
			if (tDHeroClothing.rowOffset <= 0)
			{
				tDHeroClothing = default;
			}
			if (tDHeroClothing.rowOffset > 0 && tDHeroClothing.hero > 0)
			{
				enemyHeroId = tDHeroClothing.hero;
			}
			else if (num > 0)
			{
				enemyHeroId = num;
			}
			if (enemyHeroId > 0 && enemyHeroId == m_enemyHeroId)
			{
				petDuelArenaPvpEnemyFormationInfo?.Dispose();
				return;
			}
			tDHero = ((enemyHeroId > 0) ? TDBaseTable<TDHeroTable, TDHero, int>.GetData(enemyHeroId) : default(TDHero));
			if (tDHero.rowOffset <= 0)
			{
				petDuelArenaPvpEnemyFormationInfo?.Dispose();
				MJLog.LogError("PagePetDuelMain 敌方英雄配置无效 playerId:{0} hero:{1} skin:{2}", m_enemyPlayerId.GetValueOrDefault(), num, num2, ELogModule.KiboDuel);
				CompleteEnemyModelLoad();
				return;
			}
			m_avatarSyncCts?.Cancel();
			m_avatarSyncCts?.Dispose();
			m_avatarSyncCts = null;
			if (m_enemyPlayerEntity == null && m_enemyEntityId.HasValue)
			{
				EntityManager.ClearUIHeroEntityByConfigId(m_enemyHeroId, m_enemyEntityId.Value);
				m_enemyEntityId = null;
			}
			m_enemyHeroId = enemyHeroId;
			if (enemyHeroId != GameUtil.GetDefaultHeroId(1) && enemyHeroId != GameUtil.GetDefaultHeroId(2) && tDHeroClothing.rowOffset > 0 && tDHeroClothing.unitId > 0)
			{
				unit = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(tDHeroClothing.unitId);
			}
			else
			{
				unit = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(tDHero.unitId);
			}
			if (enemyHeroId != GameUtil.GetDefaultHeroId(1) && enemyHeroId != GameUtil.GetDefaultHeroId(2))
			{
				path = unit.getModel(0);
			}
			petDuelArenaPvpEnemyFormationInfo?.Dispose();
			initPos = GetKiBoDuelEnemyHeroTransXZOffset(tDHero);
			vector = GetKiBoDuelEnemyHeroTransEuler(tDHero);
			initScale = GetKiBoDuelEnemyHeroTransScale(tDHero);
		}
		ReleaseEnemyEyebrowDepthScale();
		if (enemyHeroId == GameUtil.GetDefaultHeroId(1) || enemyHeroId == GameUtil.GetDefaultHeroId(2))
		{
			m_npcEntityInitPos = initPos;
			m_npcEntityInitRotate = vector;
			m_npcEntityInitScale = initScale;
			m_npcEntityUnit = unit;
			m_npcEntityBSwitch = bSwitch;
			m_avatarSyncCts = new CancellationTokenSource();
			LoadEnemyAvatarDataAsync(m_avatarSyncCts.Token).Forget();
		}
		else
		{
			int modeSnapshot = m_mode;
			int levelIdSnapshot = m_levelId;
			UIModelLoadViceHeroModelAsync(path, initPos, vector, initScale, (GameObject go) =>
			{
				RecycleEnemyPlayerModel();
				m_isEnemyDefaultHeroId = false;
				OnNpcModelLoaded(go, enemyHeroId, initPos, initScale, unit, bSwitch, modeSnapshot, levelIdSnapshot);
			}, m_npcParent);
		}
	}

	private async UniTask LoadEnemyAvatarDataAsync(CancellationToken cancellationToken)
	{
		int valueOrDefault = m_enemyPlayerId.GetValueOrDefault();
		int sexByHeroId = (int)GameUtil.GetSexByHeroId(m_enemyHeroId);
		AvatarData avatarData = StoreManager.GetStore<KiboArenaStore>().GetPvpEnemyAvatarData((ulong)valueOrDefault);
		if (avatarData == null || avatarData.Sex != sexByHeroId)
		{
			avatarData = await AzurWorld.avatarMgr.ReqOtherData(valueOrDefault, cancellationToken);
		}
		if (!cancellationToken.IsCancellationRequested)
		{
			OnEnemyAvatarDataReady(avatarData);
		}
	}

	private void OnEnemyAvatarDataReady(AvatarData avatarData)
	{
		if (s_current == this && !(m_npcParent == null) && m_avatarSyncCts != null && !m_avatarSyncCts.IsCancellationRequested)
		{
			int sexByHeroId = (int)GameUtil.GetSexByHeroId(m_enemyHeroId);
			if (avatarData == null || avatarData.Sex != sexByHeroId)
			{
				avatarData = AzurWorld.avatarMgr.GetDefaultData(sexByHeroId);
			}
			m_isEnemyDefaultHeroId = true;
			int num = LuaShitManager.GetTable("L_EntityManager").DoFunc<int, Action<LuaTable>, int, object, EUIEntityEntranceType, AvatarData, int>("generateUIHeroEntityWithAvatarData", m_enemyHeroId, OnEnemyHeroEntityReady, m_enemyPlayerId.GetValueOrDefault(), null, EUIEntityEntranceType.PetDuel, avatarData);
			if (num > 0)
			{
				m_enemyEntityId = num;
			}
		}
	}

	private void CompleteEnemyModelLoad()
	{
		m_bNpcModLoaded = true;
		if (m_bHeroModLoaded && !m_binit)
		{
			m_binit = true;
			LoadModelCallBack();
		}
	}

	private void OnEnemyHeroEntityReady(LuaTable entity)
	{
		if (entity == null)
		{
			MJLog.LogError("pagePetDuelMain 敌方主角模型创建失败，跳过模型展示", ELogModule.KiboDuel);
			m_enemyHeroId = 0;
			CompleteEnemyModelLoad();
			return;
		}
		UIModelMgrDoAction("RecycleViceHeroModel");
		m_enemyPlayerEntity = entity;
		GameObject gameObject = entity.Get<GameObject>("gameObject");
		if (gameObject != null && m_npcParent != null)
		{
			gameObject.transform.SetParent(m_npcParent);
			gameObject.transform.localPosition = m_npcEntityInitPos;
			gameObject.transform.localRotation = Quaternion.Euler(m_npcEntityInitRotate);
		}
		OnNpcModelLoaded(gameObject, m_enemyHeroId, m_npcEntityInitPos, m_npcEntityInitScale, m_npcEntityUnit, m_npcEntityBSwitch, m_mode, m_levelId);
	}

	private void OnNpcModelLoaded(GameObject go, int enemyHeroId, Vector3 initPos, Vector3 initScale, TDUnit unit, bool bSwitch, int mode, int levelId)
	{
		if (m_npcParent == null)
		{
			return;
		}
		if (go == null)
		{
			MJLog.LogError("PagePetDuelMain 敌方模型加载失败 hero:{0}", enemyHeroId, ELogModule.KiboDuel);
			m_enemyHeroId = 0;
			CompleteEnemyModelLoad();
			return;
		}
		BiologyAvatar biologyAvatar = GameUtil.GetModComponent(typeof(BiologyAvatar), go) as BiologyAvatar;
		if (biologyAvatar != null)
		{
			biologyAvatar.isSync = true;
			int uIEntityLodLevelInt = EntityManager.GetUIEntityLodLevelInt(EUIEntityEntranceType.PetDuel);
			biologyAvatar.SetTheoryShadowLodLv(0);
			biologyAvatar.UsePreviewLodLevelByInt(uIEntityLodLevelInt);
		}
		CharacterAnchorFit characterAnchorFit = m_npcParent.GetComponent<CharacterAnchorFit>();
		characterAnchorFit.followTrans = m_npcModelHeadRoot;
		FindNpcModel();
		string text = "KiboDuelUi";
		if (m_npcModel != null)
		{
			m_npcModel.transform.localScale = initScale;
		}
		switch (mode)
		{
		case 6:
		{
			text = "KiboDuelUiR";
			float num = GetKiBoDuelEnemyHeroTransYOffset(TDBaseTable<TDHeroTable, TDHero, int>.GetData(enemyHeroId));
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				num += 0.1f;
			}
			characterAnchorFit.SetModelHeight(num);
			m_bNpcModLoaded = true;
			if (m_bHeroModLoaded && m_bNpcModLoaded && !m_binit)
			{
				m_binit = true;
				LoadModelCallBack();
			}
			break;
		}
		case 1:
			text = GetKiboDuelCfg(levelId).aniName;
			AddTimerOnce(0.05f, () =>
			{
				SetNPCPosition(characterAnchorFit);
				m_bNpcModLoaded = true;
				if (m_bHeroModLoaded && m_bNpcModLoaded && !m_binit)
				{
					m_binit = true;
					LoadModelCallBack();
				}
			});
			break;
		}
		characterAnchorFit.deltaFollowY = 0f;
		m_animatorEnemyPlayer = GameUtil.GetModComponent(typeof(PlayableAnimator), go) as PlayableAnimator;
		m_animatorEnemyPlayer.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		m_animatorEnemyPlayer.updateMode = PlayableAnimator.UpdateMode.LateUpdate;
		string[] loadStateNames = new string[1] { text };
		string key = ((unit.animatorConfig != null && 2 < unit.animatorConfig.Length) ? unit.animatorConfig[2] : null);
		ReleaseControllerAsset();
		m_controllerAssetHandle = LuaUtility.LoadPlayableController(key, loadStateNames);
		m_animatorEnemyPlayer.defaultAnimatorController = m_controllerAssetHandle.config;
		m_animatorEnemyPlayer.Play(text);
		BindEnemyEyebrowDepthScale(biologyAvatar, enemyHeroId);
		LoadFakeLightForCharacter();
		if (bSwitch)
		{
			LoadNpcEffectModel(enemyHeroId, m_npcParent, initPos);
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_07_SetupCharacter_Select");
		}
	}

	private void BindEnemyEyebrowDepthScale(BiologyAvatar avatar, int heroId)
	{
		ReleaseEnemyEyebrowDepthScale();
		if (m_mode == 6 && !(avatar == null))
		{
			m_enemyEyebrowAvatar = avatar;
			m_enemyEyebrowHeroId = heroId;
			if (m_onEnemyEyebrowPartsUpdated == null)
			{
				m_onEnemyEyebrowPartsUpdated = ApplyEnemyEyebrowDepthScale;
			}
			avatar.AddAllPartUpdateListener(m_onEnemyEyebrowPartsUpdated);
		}
	}

	private void ApplyEnemyEyebrowDepthScale()
	{
		RestoreEnemyEyebrowMaterials();
		if (m_enemyEyebrowAvatar == null || m_npcModel == null || m_heroParent == null)
		{
			return;
		}
		TDHero data = TDBaseTable<TDHeroTable, TDHero, int>.GetData(m_enemyEyebrowHeroId);
		float largestAbsoluteScale = GetLargestAbsoluteScale(Vector3.Scale(m_heroParent.lossyScale, GetKiBoDuelHeroPrepareTransScale(data)));
		if (largestAbsoluteScale <= Mathf.Epsilon)
		{
			return;
		}
		float num = GetLargestAbsoluteScale(m_npcModel.transform.lossyScale) / largestAbsoluteScale;
		if (Mathf.Approximately(num, 1f))
		{
			return;
		}
		if (s_eyebrowShader == null)
		{
			s_eyebrowShader = Shader.Find("Lens Render Pipeline/Character/Eyebrow");
		}
		if (s_eyebrowShader == null)
		{
			return;
		}
		foreach (AvatarPart value in m_enemyEyebrowAvatar.data.part.avatarPartMap.Values)
		{
			if (value == null)
			{
				continue;
			}
			for (int i = 0; i < value.renderers.Count; i++)
			{
				List<Material> materials = value.renderers.get_Item(i).materials;
				if (materials == null)
				{
					continue;
				}
				for (int j = 0; j < materials.Count; j++)
				{
					Material material = materials.get_Item(j);
					if (material == null || material.shader != s_eyebrowShader || !material.HasProperty(EyebrowDepthOffsetId))
					{
						continue;
					}
					bool flag = false;
					for (int k = 0; k < m_enemyEyebrowMaterials.Count; k++)
					{
						if (m_enemyEyebrowMaterials.get_Item(k).Material == material)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						float num2 = material.GetFloat(EyebrowDepthOffsetId);
						m_enemyEyebrowMaterials.Add(new EnemyEyebrowMaterial(material, num2));
						material.SetFloat(EyebrowDepthOffsetId, num2 * num);
					}
				}
			}
		}
	}

	private static float GetLargestAbsoluteScale(Vector3 scale)
	{
		return Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
	}

	private void RestoreEnemyEyebrowMaterials()
	{
		for (int i = 0; i < m_enemyEyebrowMaterials.Count; i++)
		{
			EnemyEyebrowMaterial enemyEyebrowMaterial = m_enemyEyebrowMaterials.get_Item(i);
			if (enemyEyebrowMaterial.Material != null)
			{
				enemyEyebrowMaterial.Material.SetFloat(EyebrowDepthOffsetId, enemyEyebrowMaterial.OriginalOffset);
			}
		}
		m_enemyEyebrowMaterials.Clear();
	}

	private void ReleaseEnemyEyebrowDepthScale()
	{
		if (m_enemyEyebrowAvatar != null)
		{
			m_enemyEyebrowAvatar.RemoveAllPartUpdateListener(m_onEnemyEyebrowPartsUpdated);
		}
		m_enemyEyebrowAvatar = null;
		m_enemyEyebrowHeroId = 0;
		RestoreEnemyEyebrowMaterials();
	}

	private void SetNPCPosition(CharacterAnchorFit characterAnchorFit)
	{
		if (!(m_npcModel == null))
		{
			ModelControl component = m_npcModel.GetComponent<ModelControl>();
			Transform transform = ((component != null) ? component.GetTransByName("Head") : null);
			if (transform != null)
			{
				float modelHeight = transform.position.y - m_npcParent.position.y + 0.9f;
				characterAnchorFit.SetModelHeight(modelHeight);
			}
		}
	}

	private void RecycleEnemyPlayerModel()
	{
		int valueOrDefault = m_enemyEntityId.GetValueOrDefault();
		if (m_enemyPlayerEntity == null && m_enemyEntityId.HasValue)
		{
			EntityManager.ClearUIHeroEntityByConfigId(m_enemyHeroId, valueOrDefault);
		}
		if (m_enemyPlayerEntity != null)
		{
			EntityManager.ClearUIHeroEntityByConfigId(m_enemyHeroId, valueOrDefault);
			m_enemyPlayerEntity.DoAction("onDestroy");
			m_enemyPlayerEntity.Dispose();
			EntityManager.RemoveEntityWithEntityId(valueOrDefault);
			EntityManager.ClearUIHeroEntity();
		}
		m_enemyPlayerEntity = null;
		m_animatorEnemyPlayer = null;
		m_enemyEntityId = null;
	}

	private void LoadFakeLightForCharacter()
	{
		RecycleFakeLight();
		GameObject gameObject = new GameObject("fakeLightRoot");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		m_fakeLightGo = gameObject;
		if (!(m_npcModel == null))
		{
			ModelControl component = m_npcModel.GetComponent<ModelControl>();
			if (!(component == null))
			{
				Transform transByName = component.GetTransByName("Spine");
				gameObject.transform.SetParent(transByName);
				CharacterFakeLightDir characterFakeLightDir = gameObject.AddComponent<CharacterFakeLightDir>();
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
				gameObject.transform.localScale = Vector3.zero;
				characterFakeLightDir.isGlobal = false;
				characterFakeLightDir.SetCharacterList(m_npcModel.gameObject);
			}
		}
	}

	private void RecycleFakeLight()
	{
		if (m_fakeLightGo != null)
		{
			UnityEngine.Object.Destroy(m_fakeLightGo);
		}
		m_fakeLightGo = null;
	}

	private static float MapValue(float x, float inMin, float inMax, float outMin, float outMax)
	{
		if (x > inMax)
		{
			return outMax;
		}
		if (x < inMin)
		{
			return outMin;
		}
		return outMin + (x - inMin) * (outMax - outMin) / (inMax - inMin);
	}

	private void OpenPetDuelScene()
	{
		UISceneManager.SetSceneVisible();
		UIModelLoadHeroScenePrefabAsync("Program/UIScene/PetDuel/pre_petDuelScene_ui_01.prefab", OnScenePrefabLoaded);
	}

	private void OnScenePrefabLoaded(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		m_petDuelFormationSceneGo = go;
		Transform transform = go.transform.Find("pre_petDuelScene_ui_01");
		if (transform == null)
		{
			MJLog.LogError("PagePetDuelMain.OnScenePrefabLoaded 未找到 pre_petDuelScene_ui_01 节点", ELogModule.KiboDuel);
			return;
		}
		m_root = transform.gameObject;
		m_heroParent = transform.Find("PlayerAnimRoot/PlayerModelRoot");
		m_npcParent = transform.Find("NpcAnimRoot/NpcModelRoot");
		m_bg = transform.Find("BgRoot/AnimRoot_Pre/BgFullScreen_bg").gameObject;
		Transform transform2 = transform.Find("BgRoot/AnimRoot_Main");
		m_sceneMainAnim = transform2.GetComponent<Animation>();
		m_sceneMainPlayAutomatically = m_sceneMainAnim != null && m_sceneMainAnim.playAutomatically;
		SetPetEditSceneVisible(m_petEditSceneVisible);
		m_bgPrepareFront = transform2.Find("BgFullScreen_bg_prepare_front").gameObject;
		m_bgPrepareBack = transform2.Find("BgFullScreen_bg_prepare_back").gameObject;
		m_bgStateFront = transform2.Find("BgFullScreen_bg_state_front").gameObject;
		Transform transform3 = transform2.Find("BgFullScreen_bg_state_front1");
		if (transform3 != null)
		{
			m_bgStateFront1 = transform3.gameObject;
		}
		else
		{
			MJLog.LogError("PagePetDuelMain.OnScenePrefabLoaded 场景缺少 BgFullScreen_bg_state_front1 节点（pre_petDuelScene_ui_01.prefab 未同步更新）", ELogModule.KiboDuel);
		}
		m_bgStateEmptyRole = transform2.Find("BgFullScreen_bg_emptyRole_back").gameObject;
		float x = MapValue((float)Screen.width / (float)Screen.height, 1f, 2f, -0.3f, 0f);
		m_bgStateEmptyRole.transform.GetComponent<FullscreenFacingPlane>().offset = new Vector3(x, 0f, 0f);
		m_bgVX = transform2.Find("VX_bg").gameObject;
		ChangeModeBg(isPrepare: true);
		if (m_mode == 5 || m_mode == 6)
		{
			InitPagePreparePvp();
		}
		else if (TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetInstance().IsKiboLock(m_levelId))
		{
			StoreReqKiboDuelGetGroup(m_levelId, InitPagePrepare);
		}
		else
		{
			InitPagePrepare();
		}
	}

	private void OnClickSetFormation()
	{
		if (m_isPlayingAnimation || !m_editCore.CheckCanEditFormation())
		{
			return;
		}
		if (m_ready)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_22"));
			return;
		}
		m_playerCardsAnim.Play("anim_PetDuelMain_playerContent_out");
		m_enemyTalkAnim.Play("anim_PetDuelMain_EnemyTalk_out");
		GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_03_SetupCard_In");
		m_isPlayingAnimation = true;
		AddTimerOnce(0.3f, () =>
		{
			OpenPetEditModule();
		});
		AddTimerOnce(0.87f, () =>
		{
			m_isPlayingAnimation = false;
		});
	}

	private void OnClickPrepareFormationCell(CellIconPetDuelEntranceNew cell)
	{
		if (m_isPlayingAnimation)
		{
			return;
		}
		if (AzurWorld.KiboDuelSystemMgr.IsTrialDuel(m_levelId))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_duel_block_formation"));
			return;
		}
		if (m_ready)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_22"));
			return;
		}
		m_playerCardsAnim.Play("anim_PetDuelMain_playerContent_out");
		m_enemyTalkAnim.Play("anim_PetDuelMain_EnemyTalk_out");
		GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_03_SetupCard_In");
		m_isPlayingAnimation = true;
		int slotId = cell?.SlotId ?? 0;
		AddTimerOnce(0.3f, () =>
		{
			OpenPetEditModule(slotId);
		});
		AddTimerOnce(0.87f, () =>
		{
			m_isPlayingAnimation = false;
		});
	}

	private void OnClickStartDuel()
	{
		if (MultiTeamManager.IsInMultiTeam())
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_84"));
		}
		else
		{
			if (m_isPlayingAnimation)
			{
				return;
			}
			CheckStartDuelCondition();
			if (m_activeBtnBlack.Value)
			{
				if (m_mode == 5)
				{
					OnStartMatch();
					return;
				}
				if (m_mode == 6)
				{
					OnReady();
					return;
				}
				if (m_mode == 7)
				{
					m_startBtnClickCall?.Invoke();
					return;
				}
				m_startBtnClickCall?.Invoke();
				OnBtnStartDuel();
			}
		}
	}

	private void OnClickCancel()
	{
		if (m_mode == 5)
		{
			OnCancelMatch();
		}
		else if (m_mode == 6)
		{
			OnCancelReady();
		}
	}

	private void OnClickBtnChangeHero()
	{
		if (!m_isPlayingAnimation && m_editCore.CheckCanEditFormation())
		{
			if (m_ready)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("ui_kiboDuel_22"));
			}
			else
			{
				OnBtnChangeHero(isChangeHero: true);
			}
		}
	}

	private void OnClickEmptyArea()
	{
		OnClickEmpty();
	}

	private void OnClickSaveHeroEdit()
	{
		OnBtnChangeHero(isChangeHero: false);
	}

	private void OnArenaFormationAppliedForDuel()
	{
		if (isShowed)
		{
			m_noSave = true;
			KiboDuelArenaLuaWrapper.ReqEnterKiboArenaGame(m_dungeonId, null);
		}
	}

	private void OnBtnStartDuel()
	{
		if (m_gameMode == PetDuelGameType.Arena)
		{
			if (m_dungeonId == 0 || m_mode == 5)
			{
				m_dungeonId = TDDungeonTable.GetRandomKiboArenaPvpDungeonId();
			}
			m_editCore.SaveFormationInfoNew(isChangeHero: false, applyFormation: true, m_onArenaFormationAppliedForDuel);
		}
		else if (m_condNotAllPetUseable)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_pagePetPrepareDuel_05");
		}
		else if (!m_condMiniKiboNum)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("notice_pagePetPrepareDuel_02", m_minimumKibo));
		}
		else if (!m_condSkillUsable)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_pagePetPrepareDuel_03");
		}
		else
		{
			if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1010))
			{
				return;
			}
			if (TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().HasKey(m_levelId))
			{
				int systemUnLockId = TDBaseTable<TDDungeonEntrustTypeTable, TDDungeonEntrustType, int>.GetData(5).systemUnLockId;
				if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(systemUnLockId))
				{
					return;
				}
			}
			if (m_isRestore && !string.IsNullOrEmpty(m_restorePage))
			{
				UIRestoreLuaWrapper.TagUIRestoreData(m_restorePage);
			}
			KiBoDuelLuaWrapper.SetCurrentLevel(m_levelId);
			if (EntrustTaskNewStore.GetStore().isActivityEntrustLevel(m_levelId))
			{
				if (m_levelId != 0)
				{
					List<int> entrustBuffByLevelId = EntrustTaskNewStore.GetStore().getEntrustBuffByLevelId(m_levelId);
					if (entrustBuffByLevelId != null)
					{
						KiBoDuelLuaWrapper.SetCurrentLevelBuff(entrustBuffByLevelId);
					}
					StoreReqKiboDuelGetGroup(m_levelId, SaveLastLevelIdIfChapterLevel);
				}
				else
				{
					MJLog.LogError("活动not found activityId for levelId{0}", m_levelId, ELogModule.KiboDuel);
				}
			}
			else
			{
				StoreManager.GetStore<KiBoDuelStore>().Req_CSProtoKiboDuelStart(m_levelId, SaveLastLevelIdIfChapterLevel);
			}
		}
	}

	private void SaveLastLevelIdIfChapterLevel()
	{
		if (m_levelMode != 2)
		{
			return;
		}
		PlayerPrefsUtility.SetInt(StoreManager.GetStore<KiBoDuelStore>().GetLastLevelIdSaveKey(), m_levelId);
		if (TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetInstance().HasKey(m_levelId))
		{
			int chapterID = TDBaseTable<TDKiboDuelGroupTable, TDKiboDuelGroup, int>.GetData(m_levelId).chapterID;
			if (TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetInstance().HasKey(chapterID))
			{
				TDKiboDuelChapter data = TDBaseTable<TDKiboDuelChapterTable, TDKiboDuelChapter, int>.GetData(chapterID);
				PlayerPrefsUtility.SetInt(StoreManager.GetStore<KiBoDuelStore>().GetLastLevelIdSaveKey(data.mode), m_levelId);
			}
		}
	}

	private void OnStartMatch()
	{
		if (!m_enemyPlayerId.HasValue)
		{
			if (m_match)
			{
				return;
			}
			if (m_isRank)
			{
				if (KiboDuelArenaLuaWrapper.CheckAndTipIsInMatchTime())
				{
					HandleStartMatch();
				}
			}
			else
			{
				HandleStartMatch();
			}
		}
		else if (m_gameMode == PetDuelGameType.Arena)
		{
			KiboDuelArenaLuaWrapper.ReqEnterKiboArenaGame(m_dungeonId, null);
		}
	}

	private void OnCancelMatch()
	{
		if (!m_enemyPlayerId.HasValue && m_match)
		{
			HandleCancelMatch();
		}
	}

	private void OnReady()
	{
		if (!m_readyCD && !m_ready && m_enemyPlayerId.HasValue)
		{
			StartReadyCD();
			HandleReady(isReady: true);
			if (m_enemyUIStatus == 1)
			{
				OnStartGameCountdown();
			}
		}
	}

	private void OnCancelReady()
	{
		if (!m_readyCD && m_ready && m_enemyPlayerId.HasValue)
		{
			StartReadyCD();
			HandleReady(isReady: false);
			if (m_onStartGameCD)
			{
				HandleCancelStartGameCountdown();
			}
		}
	}

	private void StartReadyCD()
	{
		m_readyCD = true;
		NewOrResetTimer("readyCD", () =>
		{
			m_readyCD = false;
		}, 0.5f);
	}

	private void OnStartGameCountdown()
	{
		if (!m_onStartGameCD)
		{
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_20_Countdown");
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(isShow: false);
			m_onStartGameCD = true;
			GetPvpMatchModule()?.StartCountdown();
			RefreshActionPresentation();
		}
	}

	private void HandleCancelStartGameCountdown()
	{
		m_onStartGameCD = false;
		GetPvpMatchModule()?.PlayOutCountdown(RefreshActionPresentation);
		RefreshActionButtons();
	}

	private void HandleStartMatch()
	{
		m_match = true;
		ModulePetDuelPvpMatch pvpMatch = GetPvpMatchModule();
		pvpMatch?.ShowMatch();
		RefreshActionPresentation();
		m_curAudio = GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_21_Matching");
		m_matchTimer = 0;
		m_matchTimePrefix = TDWordsTable.GetValue("notice_pageMultiDungeonMatching_06");
		pvpMatch?.SetMatchTimeText(StringTool.Format("{0} ({1}s)", m_matchTimePrefix, m_matchTimer));
		NewOrResetRepeatTimer("petDuelPvpMatch", () =>
		{
			m_matchTimer++;
			if (m_isRank && !KiboDuelArenaLuaWrapper.CheckAndTipIsInMatchTime())
			{
				HandleCancelMatch();
			}
			pvpMatch?.SetMatchTimeText(StringTool.Format("{0} ({1}s)", m_matchTimePrefix, m_matchTimer));
		}, 1f);
		KiboDuelArenaLuaWrapper.ReqStartMatchKiboArenaGamePvp(isStart: true, m_dungeonId, null);
	}

	private void HandleCancelMatch()
	{
		if (m_match)
		{
			m_match = false;
			KiboDuelArenaLuaWrapper.ReqStartMatchKiboArenaGamePvp(isStart: false, m_dungeonId, null);
			StopAudioSafe(ref m_curAudio);
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_22_Cancel");
			GameAudioManager.PlaySound("Play_SFX_System_QiboBattle_21_Matching_Stop");
			GetPvpMatchModule()?.PlayOutMatch(RefreshActionPresentation);
			RefreshActionButtons();
			RemoveNamedTimer("petDuelPvpMatch");
		}
	}

	private void HandleReady(bool isReady)
	{
		m_ready = isReady;
		RefreshActionPresentation();
		m_modulePlayerReady.Value.SetPlayerState(isReady ? PetDuelPlayerState.Ready : PetDuelPlayerState.UnReady);
	}

	public bool CloseCheck()
	{
		if (m_gameMode == PetDuelGameType.Arena && StoreCheckCostCondition(m_editCore.GetPetsAt(m_editCore.SelectFormationSlotId)))
		{
			m_editCore.ShowCostConfirmTips(() =>
			{
				m_editCore.RevertArenaFormationSlotData(m_editCore.SelectFormationSlotId);
				m_setSelectTabIdCallback?.Invoke(1);
			});
			return false;
		}
		return true;
	}

	private void BackToMainHandle()
	{
		if (!m_ready && !IsPvpMatchMultiBgActive() && !m_match && !IsPvpMatchSucRootActive())
		{
			UIManager.BackToRoot();
		}
	}

	private void EscHandle()
	{
		if (m_isPlayingAnimation || m_ready || IsPvpMatchMultiBgActive() || m_match || IsPvpMatchSucRootActive())
		{
			return;
		}
		if (IsHeroEditModuleActive())
		{
			if (!m_isLoadingHero)
			{
				OnBtnChangeHero(isChangeHero: false);
			}
		}
		else
		{
			if (IsPetEditModuleActive() && PetEditLdm?.GetCurrentUIModule() is ModulePetDuelPetEdit modulePetDuelPetEdit && modulePetDuelPetEdit.TryClosePetDetail())
			{
				return;
			}
			if (m_isSubFormation)
			{
				if (m_gameMode == PetDuelGameType.Arena && StoreCheckCostCondition(m_editCore.GetPetsAt(m_editCore.SelectFormationSlotId)))
				{
					m_editCore.ShowCostConfirmTips(() =>
					{
						m_noSave = true;
						if (m_dontBack2RootWhenClose)
						{
							UIManager.Close(name);
						}
						else
						{
							UIManager.BackToRoot();
						}
					});
				}
				else if (m_dontBack2RootWhenClose)
				{
					UIManager.Close(name);
				}
				else
				{
					UIManager.BackToRoot();
				}
			}
			else if (IsPetEditModuleActive())
			{
				(PetEditLdm?.GetCurrentUIModule() as ModulePetDuelPetEdit)?.CancelEdit();
			}
			else
			{
				UIManager.Close(name);
			}
		}
	}

	private void InitCommonTopModule()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(EscHandle);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnFunc(BackToMainHandle);
		if (m_isSubFormation)
		{
			AzurWorld.IntegrateMgr.TopBarModule.SetTopBarBackName(TDWordsTable.GetValue("ui_systemMessage_17"));
		}
		RefreshTopBarButtons();
	}

	private void RefreshTopBarButtons()
	{
		bool flag = IsPetEditModuleActive() || IsHeroEditModuleActive();
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseBtnVisible(!flag);
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarMainBtnVisible(flag);
	}

	private void NewOrResetTimer(string timerName, Action callback, float interval)
	{
		TimerComponent timerComp = TimerComp;
		timerComp.RemoveTimer(timerName);
		timerComp.AddTimerOnce(timerName, (float _) =>
		{
			callback();
		}, interval);
	}

	private void NewOrResetRepeatTimer(string timerName, Action callback, float interval)
	{
		TimerComponent timerComp = TimerComp;
		timerComp.RemoveTimer(timerName);
		timerComp.AddTimer(timerName, (float _) =>
		{
			callback();
		}, interval);
	}

	private void RemoveNamedTimer(string timerName)
	{
		m_timerComponent?.RemoveTimer(timerName);
	}

	private static void StopAudioSafe(ref AudioSourceWrap audio)
	{
		if (audio.IsValid())
		{
			GameAudioManager.StopSound(audio);
			audio = default;
		}
	}

	private void ReleaseControllerAsset()
	{
		if (m_controllerAssetHandle != null)
		{
			LuaUtility.ReleasePlayableController(m_controllerAssetHandle);
			m_controllerAssetHandle = null;
		}
	}

	private void DestroyHeroEntity()
	{
		if (m_entity != null)
		{
			m_entity.DoAction("onDestroy");
			m_entity.Dispose();
			m_entity = null;
		}
	}

	private static TDKiboDuel GetKiboDuelCfg(int levelId)
	{
		return TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(levelId);
	}

	private static string GetKiboDuelMapName(int mapId)
	{
		TDKiboDuelMap data = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(mapId);
		if (!(data != null))
		{
			return string.Empty;
		}
		return data.name.value;
	}

	private static Vector3 GetNpcTransInfo(TDKiboDuel cfg, int segIndex)
	{
		return GetVec3Seg(Singleton<TableMgr>.Instance.GetListListFloat(cfg.npcInfoVStr), segIndex);
	}

	private static Vector3 GetVec3Seg(List<List<float>> list, int segIndex)
	{
		if (list == null || segIndex >= list.Count || list.get_Item(segIndex) == null)
		{
			return Vector3.zero;
		}
		List<float> list2 = list.get_Item(segIndex);
		return new Vector3((list2.Count > 0) ? list2.get_Item(0) : 0f, (list2.Count > 1) ? list2.get_Item(1) : 0f, (list2.Count > 2) ? list2.get_Item(2) : 0f);
	}

	private static float GetVec3SegY(List<List<float>> list)
	{
		if (list == null || list.Count == 0 || list.get_Item(0) == null || list.get_Item(0).Count < 2)
		{
			return 0f;
		}
		return list.get_Item(0).get_Item(1);
	}

	private static Vector3 GetVec3SegXZ(List<List<float>> list)
	{
		if (list == null || list.Count == 0 || list.get_Item(0) == null)
		{
			return Vector3.zero;
		}
		List<float> list2 = list.get_Item(0);
		return new Vector3((list2.Count > 0) ? list2.get_Item(0) : 0f, 0f, (list2.Count > 2) ? list2.get_Item(2) : 0f);
	}

	private static Vector3 GetKiBoDuelHeroPrepareTransXZOffset(TDHero cfg)
	{
		return GetVec3SegXZ(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelInfoVStr));
	}

	private static float GetKiBoDuelHeroPrepareTransYOffset(TDHero cfg)
	{
		return GetVec3SegY(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelInfoVStr));
	}

	private static Vector3 GetKiBoDuelHeroPrepareTransEuler(TDHero cfg)
	{
		return GetVec3Seg(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelInfoVStr), 1);
	}

	private static Vector3 GetKiBoDuelHeroPrepareTransScale(TDHero cfg)
	{
		return GetVec3Seg(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelInfoVStr), 2);
	}

	private static Vector3 GetKiBoDuelFormationHeroTransOffset(TDHero cfg)
	{
		return GetVec3Seg(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelFormationVStr), 0);
	}

	private static Vector3 GetKiBoDuelFormationHeroTransXZOffset(TDHero cfg)
	{
		return GetVec3SegXZ(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelFormationVStr));
	}

	private static float GetKiBoDuelFormationHeroTransYOffset(TDHero cfg)
	{
		return GetVec3SegY(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelFormationVStr));
	}

	private static Vector3 GetKiBoDuelFormationHeroTransEuler(TDHero cfg)
	{
		return GetVec3Seg(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelFormationVStr), 1);
	}

	private static Vector3 GetKiBoDuelFormationHeroTransScale(TDHero cfg)
	{
		return GetVec3Seg(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelFormationVStr), 2);
	}

	private static Vector3 GetKiBoDuelEnemyHeroTransXZOffset(TDHero cfg)
	{
		return GetVec3SegXZ(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelEnemyInfoVStr));
	}

	private static float GetKiBoDuelEnemyHeroTransYOffset(TDHero cfg)
	{
		return GetVec3SegY(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelEnemyInfoVStr));
	}

	private static Vector3 GetKiBoDuelEnemyHeroTransEuler(TDHero cfg)
	{
		return GetVec3Seg(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelEnemyInfoVStr), 1);
	}

	private static Vector3 GetKiBoDuelEnemyHeroTransScale(TDHero cfg)
	{
		return GetVec3Seg(Singleton<TableMgr>.Instance.GetListListFloat(cfg.kiboDuelEnemyInfoVStr), 2);
	}

	public void AddTimerOnce(float delay, Action callback)
	{
		TimerComp.AddTimerOnce((float _) =>
		{
			callback();
		}, delay);
	}

	public int AddTimerRepeat(float interval, Action callback)
	{
		return TimerComp.AddTimer((float _) =>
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
	}

	public void SetFormationPrepareListData(List<CellIconPetDuelEntranceNewData> items, bool forceRebuild)
	{
		SetFixedCellList(m_listPlayerPetMain, ref m_preparePetItems, items, forceRebuild);
	}

	public void RefreshFormationEditCells()
	{
	}

	public void SetPetPoolListData(List<CellIconPetDuelEntranceNewData> items)
	{
	}

	public void SetPetPoolFocusIndex(int focusIndex1Based)
	{
	}

	public void RefreshPetPoolCells()
	{
	}

	public void RefreshPoolSelectFrames(int selectSlotId)
	{
	}

	public CellIconPetDuelEntranceNew GetFormationEditCell(int index0Based)
	{
		return null;
	}

	public IEnumerable<CellIconPetDuelEntranceNew> EnumFormationEditCells()
	{
		yield break;
	}

	public IEnumerable<CellIconPetDuelEntranceNew> EnumPoolCells()
	{
		yield break;
	}

	public void SetArenaCostModuleActive(bool active)
	{
	}

	public int GetArenaCostCurNum()
	{
		return 0;
	}

	public void SetArenaCostCurNum(int num)
	{
	}

	public void SetSaveButtonStateByCost(bool costExceeded, string tip)
	{
	}

	public void SetCancelEditButtonActive(bool active)
	{
	}

	public void SetFormationSwitchButtonsActive(bool active)
	{
	}

	public void SetCurFormationName(string text)
	{
	}

	public void SetFilterToggleOn(bool on)
	{
	}

	public void SetPetGridSwitchButtonsActive(bool active)
	{
	}

	public void SetPetPoolEmptyState(bool hasPets)
	{
	}

	public void SetBlockClickWhenAnimation(bool active)
	{
		m_activeBlockClickWhenAnimation.Value = active;
	}

	public void InitPetBoxFilterModule(Action<int> onSelectCallback)
	{
	}

	public void PetBoxFilterChangeIndexOutside(int index)
	{
	}

	public IPetDuelPetPropertyPanel EnsurePetPropertyPanel()
	{
		return null;
	}

	public void ResetPetPropertyPanel()
	{
	}

	public void OnEditFormation(bool isEdit, bool noSave)
	{
	}

	public void RestoreTopBarCloseFunc()
	{
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(EscHandle);
	}

	public void SetSnapToItemIndex(int index)
	{
	}

	public void ClearFilter()
	{
	}

	public void OnHeroCellClick(ulong guid)
	{
		RefreshHeroShow(bSwitch: true);
	}

	public void OnSaveHeroEdit()
	{
		OnClickSaveHeroEdit();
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

	private static int StoreGetCurChallengeLevelId()
	{
		return StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId();
	}

	private static void StoreSetCurChallengeLevelId(int levelId)
	{
		StoreManager.GetStore<KiBoDuelStore>().SetCurChallengeLevelId(levelId);
	}

	private static bool StoreGetIsTrailPetLevel()
	{
		return StoreManager.GetStore<KiBoDuelStore>().GetIsTrailPetLevel();
	}

	private static int StoreGetCurPetDuelFormationSlot()
	{
		return StoreManager.GetStore<KiBoDuelStore>().GetCurPetDuelFormationSlot();
	}

	private static int StoreGetCurPetDuelArenaFormationSlot()
	{
		return StoreManager.GetStore<KiBoDuelStore>().GetCurPetDuelArenaFormationSlot();
	}

	private static bool StoreCheckPetValid(PetDuelEditPetSlot pet, int levelId)
	{
		return StoreManager.GetStore<KiBoDuelStore>().CheckPetValid(new KiBoDuelStore.TrialPet
		{
			isTrial = pet.isTrial,
			id = pet.id
		}, levelId);
	}

	private static bool StoreCheckCostCondition(IReadOnlyList<PetDuelEditPetSlot> pets)
	{
		return StoreManager.GetStore<KiBoDuelStore>().CheckCostCondition(BuildTrialPetList(pets));
	}

	private static bool StoreCheckRepeatKibo(IReadOnlyList<PetDuelEditPetSlot> pets)
	{
		return StoreManager.GetStore<KiBoDuelStore>().CheckRepeatKibo(BuildTrialPetList(pets));
	}

	private static void StoreReqKiboDuelGetGroup(int levelId, Action callback)
	{
		StoreManager.GetStore<KiBoDuelStore>().Req_CSProtoKiboDuelGetGroup(levelId, callback);
	}

	private static void StoreChangePetDuelMap(int mapId)
	{
		StoreManager.GetStore<KiBoDuelStore>().ChangePetDuelMap(mapId);
	}

	private static void UIModelMgrDoAction(string funcName)
	{
		LuaShitManager.GetTable("L_UIModelMgr").DoAction(funcName);
	}

	private static void UIModelLoadHeroScenePrefabAsync(string path, Action<GameObject> callback)
	{
		LuaShitManager.GetTable("L_UIModelMgr").DoAction("LoadHeroScenePrefabAsync", path, callback);
	}

	private static void UIModelLoadHeroModelAsync(string path, Vector3 initPos, Vector3 initRotate, Vector3 initScale, Action<GameObject> callback, Transform parent)
	{
		LuaShitManager.GetTable("L_UIModelMgr").DoAction("LoadHeroModelAsync", path, initPos, initRotate, initScale, callback, parent);
	}

	private static void UIModelLoadViceHeroModelAsync(string path, Vector3 initPos, Vector3 initRotate, Vector3 initScale, Action<GameObject> callback, Transform parent)
	{
		LuaShitManager.GetTable("L_UIModelMgr").DoAction("LoadViceHeroModelAsync", path, initPos, initRotate, initScale, callback, parent);
	}
}
