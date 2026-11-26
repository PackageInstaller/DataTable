using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI.KiboDuelArena;
using Lens.Gameplay.UI.Nest.Inside;
using Lens.Gameplay.UI.PetDuel;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.PetDuelArena;

[CSPage("pagePetDuel")]
public class PagePetDuel : Page, IEscSystem, IUISystem, IUpdateSystem
{
	[Flags]
	private enum KiboDuelProcedure
	{
		None = 0,
		KiboDuel = 1,
		Nest = 2,
		Arena = 4
	}

	private enum TipType
	{
		Normal,
		Error,
		Rapid
	}

	private enum EkiBoDuelExcelEnum
	{
		petCost = 304,
		costLimit,
		costRecoverSpeed,
		originalCost
	}

	private class PetCardData
	{
		public bool isNext;

		public ulong guid;

		public KiboDuelFormationPetInfo petInfo;

		public int index;
	}

	protected const string BTN_CAMERA_ONE = "btn_cameraOne";

	protected const string BTN_CAMERA_TWO = "btn_cameraTwo";

	protected const string BTN_AUTO = "btn_Auto";

	protected const string BTN_CANCEL_AUTO = "btn_CancelAuto";

	protected const string BTN_SUMMON = "btn_Summon";

	protected const string BTN_SUMMON_CANCLE = "btn_SummonCancle";

	protected const string BTN_SOCIAL_ROULETTE = "btn_SocialRoulette";

	protected const string BTN_E_SKILL_BTN_MOBILE = "btn_eSkillBtnMobile";

	protected const string BTN_R_SKILL_BTN_MOBILE = "btn_rSkillBtnMobile";

	protected const string BTN_R_SKILL_BTN = "btn_rSkillBtn";

	protected const string BTN_E_SKILL_BTN = "btn_eSkillBtn";

	protected const string BTN_DOGE_BTN = "btn_dogeBtn";

	protected const string BTN_CONFIRM_SUMMON = "btn_confirmSummon";

	protected const string BTN_CANCEL_SUMMON = "btn_cancelSummon";

	protected const string BTN_HELP = "btn_help";

	protected const string GO_MINI_MAP_ROOT = "go_miniMapRoot";

	protected const string GO_MODULE_MOVE_BLOCK = "go_module_moveBlock";

	protected const string GO_BOARD = "go_board";

	protected const string GO_CANCEL_AUTO = "go_CancelAuto";

	protected const string GO_AUTO = "go_Auto";

	protected const string GO_LOCK_AUTO = "go_LockAuto";

	protected const string GO_ACTIVE_AUTO = "go_ActiveAuto";

	protected const string GO_NML = "go_Nml";

	protected const string GO_SKILL_LAYOUT = "go_skillLayout";

	protected const string GO_MODULE_BATTLE_EFFECT = "go_moduleBattleEffect";

	protected const string GO_MODULE_BOSS_HP_LIST = "go_moduleBossHpList";

	protected const string GO_LIST_PET = "go_list_pet";

	protected const string GO_LEFT_CONTENT = "go_leftContent";

	protected const string TXT_BATTLE = "txt_battle";

	protected const string GO_SKILL_BTN_NODE = "go_skillBtnNode";

	protected const string GO_SKILL_BTN_NODE_MOBILE = "go_skillBtnNodeMobile";

	protected const string GO_DOGE_BTN = "go_dogeBtn";

	protected const string GO_MOBILE_SUMMON_NODE = "go_mobileSummonNode";

	protected const string GO_BUTTON_CONTENT = "go_buttonContent";

	protected const string GO_MOBILE_SKILL_NODE = "go_mobileSkillNode";

	protected const string RECT_CONTENT = "rect_content";

	protected const string GO_MODULE_PET_FIGHT_TIP = "go_modulePetFightTip";

	protected const string GO_MODULE_BATTLE_STATISTICS = "go_moduleBattleStatistics";

	protected const string GO_BTN_EXIT_COPY = "go_BtnExitCopy";

	protected const string GO_BTN_SOCIAL_ROULETTE = "go_btnSocialRoulette";

	protected const string GO_MODULE_DUEL_HEALTHY = "go_moduleDuelHealthy";

	protected const string GO_CAM_HIGH_ON = "go_camHighOn";

	protected const string GO_CAM_HIGH_OFF = "go_camHighOff";

	protected const string GO_CAM_LOW_ON = "go_camLowOn";

	protected const string GO_CAM_LOW_OFF = "go_camLowOff";

	protected const string BTN_CLOSE_COMMON = "btn_close_common";

	protected LButtonBinderWrap<UnityAction> m_btnCameraOne;

	protected LButtonBinderWrap<UnityAction> m_btnCameraTwo;

	protected LButtonBinderWrap<UnityAction> m_btnAuto;

	protected LButtonBinderWrap<UnityAction> m_btnCancelAuto;

	protected LButtonBinderWrap<UnityAction> m_btnSummon;

	protected LButtonBinderWrap<UnityAction> m_btnSummonCancle;

	protected LButtonBinderWrap<UnityAction> m_btnSocialRoulette;

	protected LDragButtonBinderWrap<UnityAction> m_btnESkillBtnMobile;

	protected LDragButtonBinderWrap<UnityAction> m_btnRSkillBtnMobile;

	protected LDragButtonBinderWrap<UnityAction> m_btnRSkillBtn;

	protected LDragButtonBinderWrap<UnityAction> m_btnESkillBtn;

	protected LButtonBinderWrap<UnityAction> m_btnDogeBtn;

	protected LButtonBinderWrap<UnityAction> m_btnConfirmSummon;

	protected LButtonBinderWrap<UnityAction> m_btnCancelSummon;

	protected LButtonBinderWrap<UnityAction> m_btnHelp;

	protected GameObjectBinderWrapBool m_goMiniMapRoot;

	protected GameObjectBinderWrapBool m_goModuleMoveBlock;

	protected GameObjectBinderWrapBool m_goBoard;

	protected GameObjectBinderWrapBool m_goCancelAuto;

	protected GameObjectBinderWrapBool m_goAuto;

	protected GameObjectBinderWrapBool m_goLockAuto;

	protected GameObjectBinderWrapBool m_goActiveAuto;

	protected GameObjectBinderWrapBool m_goNml;

	protected GameObjectBinderWrapBool m_goSkillLayout;

	protected GameObjectBinderWrapBool m_goModuleBattleEffect;

	protected GameObjectBinderWrapBool m_goModuleBossHpList;

	protected GameObjectBinderWrapBool m_goListPet;

	protected GameObjectBinderWrapBool m_goLeftContent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBattle;

	protected GameObjectBinderWrapBool m_goSkillBtnNode;

	protected GameObjectBinderWrapBool m_goSkillBtnNodeMobile;

	protected GameObjectBinderWrapBool m_goDogeBtn;

	protected GameObjectBinderWrapBool m_goMobileSummonNode;

	protected GameObjectBinderWrapBool m_goButtonContent;

	protected GameObjectBinderWrapBool m_goMobileSkillNode;

	protected RectTransformBinderWrapVector2 m_rectContent;

	protected GameObjectBinderWrapBool m_goModulePetFightTip;

	protected GameObjectBinderWrapBool m_goModuleBattleStatistics;

	protected GameObjectBinderWrapBool m_goBtnExitCopy;

	protected GameObjectBinderWrapBool m_goBtnSocialRoulette;

	protected GameObjectBinderWrapBool m_goModuleDuelHealthy;

	protected GameObjectBinderWrapBool m_goCamHighOn;

	protected GameObjectBinderWrapBool m_goCamHighOff;

	protected GameObjectBinderWrapBool m_goCamLowOn;

	protected GameObjectBinderWrapBool m_goCamLowOff;

	protected LButtonBinderWrap<UnityAction> m_btnCloseCommon;

	protected const string MODULE_DUEL_RESULT = "moduleDuelResult";

	protected const string MODULE_SUMMON_NOTIFY = "moduleSummonNotify";

	protected const string MODULE_PET_SKILL_NOTIFY = "modulePetSkillNotify";

	protected const string CANVAS_GROUP_MODULE_DUEL_CARD_LIST = "canvasGroup_moduleDuelCardList";

	protected const string CANVAS_GROUP_ANIM_ROOT = "canvasGroup_AnimRoot";

	protected const string MODULE_DUEL_MINIMAP = "moduleDuelMinimap";

	protected const string ANI_BOTTOM = "ani_Bottom";

	protected const string ANI_ANIM_ROOT = "ani_AnimRoot";

	protected const string ANI_MODULE_DUEL_CARD_LIST = "ani_moduleDuelCardList";

	protected const string ANI_MODULE_DUEL_HEALTHY = "ani_moduleDuelHealthy";

	protected const string ANI_MODULE_PET_COUNTDOWN = "ani_modulePetCountdown";

	protected const string DRAG_AREA = "DragArea";

	protected const string MODULE_NEST_BLUE_TOWER_HP = "moduleNestBlueTowerHp";

	protected const string MODULE_NEST_COUNTDOWN = "moduleNestCountdown";

	protected const string MODULE_NEST_LOADING = "moduleNestLoading";

	protected const string MODULE_NEST_PLAYER_PANEL = "moduleNestPlayerPanel";

	protected const string MODULE_NEST_SWAP_SUMMON = "moduleNestSwapSummon";

	protected const string MODULE_KIBO_LIST = "moduleKiboList";

	protected const string MODULE_ARENA_CARDS = "moduleArenaCards";

	protected const string MODULE_ARENA_SWAP_SUMMON = "moduleArenaSwapSummon";

	protected const string MODULE_KIBO_ARENA_SIMULATOR_POINT = "moduleKiboArenaSimulatorPoint";

	protected const string MODULE_KIBO_ARENA_SCORE = "moduleKiboArenaScore";

	protected const string MODULE_KIBO_ARENA_PLAYER_PANEL = "moduleKiboArenaPlayerPanel";

	protected const string MODULE_KIBO_DESCRIPTION = "moduleKiboDescription";

	protected const string R_SKILL_BTN = "rSkillBtn";

	protected const string E_SKILL_BTN_MOBILE = "eSkillBtnMobile";

	protected const string R_SKILL_BTN_MOBILE = "rSkillBtnMobile";

	protected const string E_SKILL_BTN = "eSkillBtn";

	protected const string MODULE_MOVEMENT_BLOCK_MOBILE = "moduleMovementBlockMobile";

	protected const string MODULE_BOSS_HP_LIST = "moduleBossHpList";

	protected const string MODULE_BATTLE_EFFECT = "moduleBattleEffect";

	protected const string MODULE_DUEL_ENERGY = "moduleDuelEnergy";

	protected const string MODULE_BATTLE_STATISTICS = "moduleBattleStatistics";

	protected const string MOBILE_SKILL_NODE = "mobileSkillNode";

	protected const string MODULE_KIBO_ARENA_TIPS = "moduleKiboArenaTips";

	protected RectTransform m_moduleDuelResult;

	protected RectTransform m_moduleSummonNotify;

	protected RectTransform m_modulePetSkillNotify;

	protected CanvasGroup m_canvasGroupModuleDuelCardList;

	protected CanvasGroup m_canvasGroupAnimRoot;

	protected RectTransform m_moduleDuelMinimap;

	protected Animator m_aniBottom;

	protected Animator m_aniAnimRoot;

	protected Animator m_aniModuleDuelCardList;

	protected Animator m_aniModuleDuelHealthy;

	protected Animator m_aniModulePetCountdown;

	protected RectTransform m_dragArea;

	protected RectTransform m_moduleNestBlueTowerHp;

	protected RectTransform m_moduleNestCountdown;

	protected RectTransform m_moduleNestLoading;

	protected RectTransform m_moduleNestPlayerPanel;

	protected RectTransform m_moduleNestSwapSummon;

	protected RectTransform m_moduleKiboList;

	protected RectTransform m_moduleArenaCards;

	protected RectTransform m_moduleArenaSwapSummon;

	protected RectTransform m_moduleKiboArenaSimulatorPoint;

	protected RectTransform m_moduleKiboArenaScore;

	protected RectTransform m_moduleKiboArenaPlayerPanel;

	protected RectTransform m_moduleKiboDescription;

	protected RectTransform m_rSkillBtn;

	protected RectTransform m_eSkillBtnMobile;

	protected RectTransform m_rSkillBtnMobile;

	protected RectTransform m_eSkillBtn;

	protected RectTransform m_moduleMovementBlockMobile;

	protected RectTransform m_moduleBossHpList;

	protected RectTransform m_moduleBattleEffect;

	protected RectTransform m_moduleDuelEnergy;

	protected RectTransform m_moduleBattleStatistics;

	protected RectTransform m_mobileSkillNode;

	protected RectTransform m_moduleKiboArenaTips;

	private static readonly Dictionary<string, float> AnimatorPlayDelay = new Dictionary<string, float>
	{
		{ "countdownShow", 0f },
		{ "cardListShow", 3.6497f },
		{ "cardShow1", 3.65f },
		{ "cardShow2", 3.7163f },
		{ "cardShow3", 3.7997f },
		{ "cardShow4", 4.0497f },
		{ "cardNextShow", 4.65f },
		{ "energyShow", 3.65f },
		{ "energyCellShow", 3.813f },
		{ "commonShow", 4.4167f },
		{ "hpShow", 4.55f }
	};

	private const string FeverEffectMediaPackName = "pre_petduel_fever";

	private bool m_isInNestCoop;

	private bool m_isInArena;

	private bool m_isPc;

	private bool m_isMobile;

	private bool m_duelStar;

	private bool m_openedCountDown;

	private bool m_isOver;

	private bool m_isInitCostAnim;

	private bool m_playedStart;

	private bool m_afterStartCountdown;

	private bool m_isReconnected;

	private bool m_isSusscess;

	private int m_duelId;

	private int m_duelTime;

	private int m_leftTime;

	private int m_startCountDown;

	private int m_pointerId;

	private KiboDuelProcedure m_state;

	private int m_nestState;

	private BirdViewCameraTacticsManager birdView;

	private CanvasGroup m_CanvasGroup;

	private float m_blueMaxHp = 100f;

	private float m_redMaxHp = 100f;

	private float m_blueHp = 100f;

	private float m_redHp = 100f;

	private ModuleDuelResult m_ModuleDuelResult;

	private ModuleBattleStatistics m_ModuleBattleStatistics;

	private ModuleDuelEnergy m_ModuleDuelEnergy;

	private ModuleBattleEffect m_ModuleBattleEffect;

	private ModuleMovementBlockMobile m_ModuleMovementBlockMobile;

	private ModulePetDuelControlMobile m_ModulePetDuelControlMobile;

	private ModuleKiboDuelSkill m_eModuleKiboDuelSkill;

	private ModuleKiboDuelSkill m_rModuleKiboDuelSkill;

	private ModuleKiboDuelSkill m_eMobileModuleKiboDuelSkill;

	private ModuleKiboDuelSkill m_rMobileModuleKiboDuelSkill;

	private ModuleKiBoDescription m_ModuleKiBoDescription;

	private ModuleSummonNotify m_ModuleSummonNotify;

	private ModulePetSkillNotify m_ModulePetSkillNotify;

	private GameObject m_feverEffect;

	private Animator m_pageAnimator;

	private TimerComponent m_Timer;

	private bool isMainUIShow;

	private static readonly Vector2[] DescriptionOrdinaryPos = new Vector2[4]
	{
		new Vector2(-258f, 0f),
		new Vector2(-81f, 0f),
		new Vector2(81f, 0f),
		new Vector2(258f, 0f)
	};

	private List<PetCardData> m_petListData;

	private List<bool> m_petCardAnimState;

	private Queue<KiboDuelFormationPetInfo> m_formationQueue;

	private KiboDuelFormationPetInfo m_nextPetInfo;

	private TDKiboDuel m_TDkiboDuel;

	private Dictionary<int, float> m_kiboDuelCost;

	private bool m_draggingSpawn;

	private int? m_selectedIndex;

	private int m_maxCost;

	private float m_currentCost;

	private float m_cost;

	private float m_lastCost;

	private float m_playedCost;

	private float m_playedLstCost;

	private float m_refreshCostTime;

	private TipType m_tipType;

	private string m_lastStrValue;

	private bool m_isProtect;

	private ModuleBossHpList m_ModuleBossHpList;

	private Tweener m_rotateMiniMapTween;

	private Tweener m_moduleEnergyTween;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleDuelResult = bind.GetComponent<RectTransform>("moduleDuelResult");
		m_moduleSummonNotify = bind.GetComponent<RectTransform>("moduleSummonNotify");
		m_modulePetSkillNotify = bind.GetComponent<RectTransform>("modulePetSkillNotify");
		m_canvasGroupModuleDuelCardList = bind.GetComponent<CanvasGroup>("canvasGroup_moduleDuelCardList");
		m_canvasGroupAnimRoot = bind.GetComponent<CanvasGroup>("canvasGroup_AnimRoot");
		m_moduleDuelMinimap = bind.GetComponent<RectTransform>("moduleDuelMinimap");
		m_aniBottom = bind.GetComponent<Animator>("ani_Bottom");
		m_aniAnimRoot = bind.GetComponent<Animator>("ani_AnimRoot");
		m_aniModuleDuelCardList = bind.GetComponent<Animator>("ani_moduleDuelCardList");
		m_aniModuleDuelHealthy = bind.GetComponent<Animator>("ani_moduleDuelHealthy");
		m_aniModulePetCountdown = bind.GetComponent<Animator>("ani_modulePetCountdown");
		m_dragArea = bind.GetComponent<RectTransform>("DragArea");
		m_moduleNestBlueTowerHp = bind.GetComponent<RectTransform>("moduleNestBlueTowerHp");
		m_moduleNestCountdown = bind.GetComponent<RectTransform>("moduleNestCountdown");
		m_moduleNestLoading = bind.GetComponent<RectTransform>("moduleNestLoading");
		m_moduleNestPlayerPanel = bind.GetComponent<RectTransform>("moduleNestPlayerPanel");
		m_moduleNestSwapSummon = bind.GetComponent<RectTransform>("moduleNestSwapSummon");
		m_moduleKiboList = bind.GetComponent<RectTransform>("moduleKiboList");
		m_moduleArenaCards = bind.GetComponent<RectTransform>("moduleArenaCards");
		m_moduleArenaSwapSummon = bind.GetComponent<RectTransform>("moduleArenaSwapSummon");
		m_moduleKiboArenaSimulatorPoint = bind.GetComponent<RectTransform>("moduleKiboArenaSimulatorPoint");
		m_moduleKiboArenaScore = bind.GetComponent<RectTransform>("moduleKiboArenaScore");
		m_moduleKiboArenaPlayerPanel = bind.GetComponent<RectTransform>("moduleKiboArenaPlayerPanel");
		m_moduleKiboDescription = bind.GetComponent<RectTransform>("moduleKiboDescription");
		m_rSkillBtn = bind.GetComponent<RectTransform>("rSkillBtn");
		m_eSkillBtnMobile = bind.GetComponent<RectTransform>("eSkillBtnMobile");
		m_rSkillBtnMobile = bind.GetComponent<RectTransform>("rSkillBtnMobile");
		m_eSkillBtn = bind.GetComponent<RectTransform>("eSkillBtn");
		m_moduleMovementBlockMobile = bind.GetComponent<RectTransform>("moduleMovementBlockMobile");
		m_moduleBossHpList = bind.GetComponent<RectTransform>("moduleBossHpList");
		m_moduleBattleEffect = bind.GetComponent<RectTransform>("moduleBattleEffect");
		m_moduleDuelEnergy = bind.GetComponent<RectTransform>("moduleDuelEnergy");
		m_moduleBattleStatistics = bind.GetComponent<RectTransform>("moduleBattleStatistics");
		m_mobileSkillNode = bind.GetComponent<RectTransform>("mobileSkillNode");
		m_moduleKiboArenaTips = bind.GetComponent<RectTransform>("moduleKiboArenaTips");
		m_btnCameraOne = new LButtonBinderWrap<UnityAction>("btn_cameraOne", bind);
		m_btnCameraTwo = new LButtonBinderWrap<UnityAction>("btn_cameraTwo", bind);
		m_btnAuto = new LButtonBinderWrap<UnityAction>("btn_Auto", bind);
		m_btnCancelAuto = new LButtonBinderWrap<UnityAction>("btn_CancelAuto", bind);
		m_btnSummon = new LButtonBinderWrap<UnityAction>("btn_Summon", bind);
		m_btnSummonCancle = new LButtonBinderWrap<UnityAction>("btn_SummonCancle", bind);
		m_btnSocialRoulette = new LButtonBinderWrap<UnityAction>("btn_SocialRoulette", bind);
		m_btnESkillBtnMobile = new LDragButtonBinderWrap<UnityAction>("btn_eSkillBtnMobile", bind);
		m_btnRSkillBtnMobile = new LDragButtonBinderWrap<UnityAction>("btn_rSkillBtnMobile", bind);
		m_btnRSkillBtn = new LDragButtonBinderWrap<UnityAction>("btn_rSkillBtn", bind);
		m_btnESkillBtn = new LDragButtonBinderWrap<UnityAction>("btn_eSkillBtn", bind);
		m_btnDogeBtn = new LButtonBinderWrap<UnityAction>("btn_dogeBtn", bind);
		m_btnConfirmSummon = new LButtonBinderWrap<UnityAction>("btn_confirmSummon", bind);
		m_btnCancelSummon = new LButtonBinderWrap<UnityAction>("btn_cancelSummon", bind);
		m_btnHelp = new LButtonBinderWrap<UnityAction>("btn_help", bind);
		m_goMiniMapRoot = new GameObjectBinderWrapBool("go_miniMapRoot", bind);
		m_goModuleMoveBlock = new GameObjectBinderWrapBool("go_module_moveBlock", bind);
		m_goBoard = new GameObjectBinderWrapBool("go_board", bind);
		m_goCancelAuto = new GameObjectBinderWrapBool("go_CancelAuto", bind);
		m_goAuto = new GameObjectBinderWrapBool("go_Auto", bind);
		m_goLockAuto = new GameObjectBinderWrapBool("go_LockAuto", bind);
		m_goActiveAuto = new GameObjectBinderWrapBool("go_ActiveAuto", bind);
		m_goNml = new GameObjectBinderWrapBool("go_Nml", bind);
		m_goSkillLayout = new GameObjectBinderWrapBool("go_skillLayout", bind);
		m_goModuleBattleEffect = new GameObjectBinderWrapBool("go_moduleBattleEffect", bind);
		m_goModuleBossHpList = new GameObjectBinderWrapBool("go_moduleBossHpList", bind);
		m_goListPet = new GameObjectBinderWrapBool("go_list_pet", bind);
		m_goLeftContent = new GameObjectBinderWrapBool("go_leftContent", bind);
		m_txtBattle = new LTextMeshProUGUIBinderWrap<string>("txt_battle", bind);
		m_goSkillBtnNode = new GameObjectBinderWrapBool("go_skillBtnNode", bind);
		m_goSkillBtnNodeMobile = new GameObjectBinderWrapBool("go_skillBtnNodeMobile", bind);
		m_goDogeBtn = new GameObjectBinderWrapBool("go_dogeBtn", bind);
		m_goMobileSummonNode = new GameObjectBinderWrapBool("go_mobileSummonNode", bind);
		m_goButtonContent = new GameObjectBinderWrapBool("go_buttonContent", bind);
		m_goMobileSkillNode = new GameObjectBinderWrapBool("go_mobileSkillNode", bind);
		m_rectContent = new RectTransformBinderWrapVector2("rect_content", bind);
		m_goModulePetFightTip = new GameObjectBinderWrapBool("go_modulePetFightTip", bind);
		m_goModuleBattleStatistics = new GameObjectBinderWrapBool("go_moduleBattleStatistics", bind);
		m_goBtnExitCopy = new GameObjectBinderWrapBool("go_BtnExitCopy", bind);
		m_goBtnSocialRoulette = new GameObjectBinderWrapBool("go_btnSocialRoulette", bind);
		m_goModuleDuelHealthy = new GameObjectBinderWrapBool("go_moduleDuelHealthy", bind);
		m_goCamHighOn = new GameObjectBinderWrapBool("go_camHighOn", bind);
		m_goCamHighOff = new GameObjectBinderWrapBool("go_camHighOff", bind);
		m_goCamLowOn = new GameObjectBinderWrapBool("go_camLowOn", bind);
		m_goCamLowOff = new GameObjectBinderWrapBool("go_camLowOff", bind);
		m_btnCloseCommon = new LButtonBinderWrap<UnityAction>("btn_close_common", bind);
	}

	public override void Created()
	{
		m_isPc = AppConfigManager.IsPcPlatformForUI;
		m_isMobile = AppConfigManager.IsMobilePlatformForUI;
		m_isInNestCoop = AzurWorld.KiboDuelSystemMgr.IsInNestCoop();
		m_isInArena = AzurWorld.KiboArenaSystemMgr.isInArena;
		birdView = (m_isInNestCoop ? AzurWorld.NestCoopKiboDuelMgr.m_birdViewTactic : AzurWorld.KiBoDuelSceneMgr.m_birdViewTactic);
		m_CanvasGroup = gameObject.GetComponent<CanvasGroup>();
		m_pointerId = 0;
		m_maxCost = 0;
		m_Timer = AddComponent<TimerComponent>();
		RegisterModule();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterSubModule();
		RefreshInputMap();
		m_goBoard.Value = true;
		m_goCancelAuto.Value = false;
		m_goAuto.Value = m_isInArena && AzurWorld.KiboArenaSystemMgr.isPVE;
		m_goLockAuto.Value = m_isInArena && !AzurWorld.KiboArenaSystemMgr.CheckCanAutoBattle();
		m_goActiveAuto.Value = m_isInArena && AzurWorld.KiboArenaSystemMgr.isInAutoBattle;
		m_goNml.Value = m_isInArena && !AzurWorld.KiboArenaSystemMgr.isInAutoBattle;
		m_goSkillLayout.Value = !m_isInArena;
		m_goModuleMoveBlock.Value = !m_isPc && !m_isInArena;
		PlayPageEffect(isShow: false, isPlayAni: false);
		RegisterEvents();
		RegisterButtonEvents();
		KiboDuelProcedure kiboDuelProcedure = (AzurWorld.KiboArenaSystemMgr.isInArena ? KiboDuelProcedure.Arena : ((!AzurWorld.KiboDuelSystemMgr.IsInNestCoop()) ? KiboDuelProcedure.KiboDuel : KiboDuelProcedure.Nest));
		m_duelId = StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId();
		m_TDkiboDuel = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(m_duelId);
		m_kiboDuelCost = m_TDkiboDuel.GetCost();
		m_maxCost = KiboDuelAPI.GetMaxCost();
		SwitchState(kiboDuelProcedure);
		ResetPercentValue();
		InitPage();
		if (m_isInNestCoop)
		{
			AzurWorld.KiboDuelSystemMgr.StartDuel();
			NestStateCheck(initCheck: true);
		}
		if (m_isInArena)
		{
			RegisterArenaEvents();
			AzurWorld.KiboArenaSystemMgr.InitState();
			ArenaStateCheck();
			AzurWorld.KiboArenaSystemMgr.NotifyBuffTime(0uL);
			if (!AzurWorld.KiboArenaSystemMgr.isPVE)
			{
				InputManager.AddKeyListener(EInputKeyType.EMainSocialRoulette, OnMainSocialRoulette);
			}
		}
		m_goModuleBattleEffect.Value = m_isInNestCoop;
		m_goModuleBossHpList.Value = m_isInNestCoop;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_rSkillBtn.anchoredPosition = new Vector2(-117.8f, 63f);
			m_eSkillBtn.anchoredPosition = new Vector2(-117.8f, 63f);
		}
		if (kiboDuelProcedure == KiboDuelProcedure.Arena)
		{
			m_goListPet.Value = false;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_isInitCostAnim = true;
	}

	public override void OnShow()
	{
		base.OnShow();
		ExternalManager.DispatchEvent(EExternalEventType.PetFightStart);
		RefreshInputMap();
		if (m_duelStar)
		{
			PlayPageEffect(isShow: true, isPlayAni: false, isUseTime: false, isBlockCountDown: true);
			if (!m_isInitCostAnim)
			{
				m_isInitCostAnim = true;
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		m_isInitCostAnim = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		moduleCtrl.CloseAllSubModules();
		UnregisterEvents();
		UnRegisterButtonEvents();
		if (m_isInArena)
		{
			UnregisterArenaEvents();
			InputManager.RemoveKeyListener(EInputKeyType.EMainSocialRoulette, OnMainSocialRoulette);
		}
		m_Timer.RemoveTimer("openingTimer");
		m_Timer.RemoveTimer("startDelay");
		DisposeDuelTimer();
		DisposeOpenTipTimer();
		DisposeTimer();
		AzurWorld.KiboDuelSystemMgr.SetRapidState(isRapid: false);
		PlayFeverEffect(isPlay: false);
		m_Timer.RemoveTimer("nextCardDraw");
		m_Timer.RemoveTimer("nextCardShow");
		for (int i = 1; i <= 5; i++)
		{
			m_Timer.RemoveTimer("nextCardDraw" + i);
			m_Timer.RemoveTimer("nextCardDrawInner" + i);
		}
		m_Timer.RemoveTimer("setPlayAnimFalse");
		m_Timer.RemoveTimer("nestStartDelay");
		m_Timer.RemoveTimer("arenaMainUIDelay");
		m_Timer.RemoveTimer("eff_countdown");
		m_Timer.RemoveTimer("eff_hp");
		m_Timer.RemoveTimer("eff_cards");
		m_Timer.RemoveTimer("eff_common");
		m_Timer.RemoveTimer("eff_bottom");
		m_Timer.RemoveTimer("eff_help");
		KillEnergyUIMoveTween();
		KillRotateMiniMapTween();
		m_openedCountDown = false;
		ShowShortCut(27, isAdd: false);
		ShowShortCut(28, isAdd: false);
		ShowShortCut(20, isAdd: false);
		ShowShortCut(208, isAdd: false);
		ShowShortCut(209, isAdd: false);
		ShowShortCut(213, isAdd: false);
		ShowShortCut(214, isAdd: false);
		ShowShortCut(215, isAdd: false);
		ShowShortCut(216, isAdd: false);
		ShowShortCut(217, isAdd: false);
		ShowShortCut(218, isAdd: false);
	}

	public override void Destroy()
	{
		base.Destroy();
		moduleCtrl.DestroyAllSubModules();
	}

	public void OnUpdate(float deltaTime)
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			Vector3 mousePosition = Input.mousePosition;
			Vector2 screenPoint = new Vector2(mousePosition.x, mousePosition.y);
			Camera uiCamera = CameraManager.uiCamera;
			if (birdView != null)
			{
				birdView.isOnScrollView = false;
				bool statisticsToggleIsOn = m_ModuleBattleStatistics.StatisticsToggleIsOn;
				bool flag = RectTransformUtility.RectangleContainsScreenPoint(m_moduleBattleStatistics, screenPoint, uiCamera);
				birdView.isOnScrollView = statisticsToggleIsOn & flag;
			}
			bool isInCard = RectTransformUtility.RectangleContainsScreenPoint(m_dragArea, screenPoint, uiCamera);
			AzurWorld.KiboDuelSystemMgr.isInCard = isInCard;
		}
	}

	private void OnEscInternal(bool isFromIEscSystem = false)
	{
		if (isMainUIShow && (!InputManager.IsEnableGamePad || !OnGamepadEsc()) && AzurWorld.KiboArenaSystemMgr.CurStateType != EKiboArenaSystemUIState.SwapSummon && !m_isOver && !(InputManager.IsEnableGamePad & isFromIEscSystem))
		{
			DealExit();
		}
	}

	public void OnEsc()
	{
		OnEscInternal(isFromIEscSystem: true);
	}

	private void RegisterModule()
	{
		if (AzurWorld.KiboArenaSystemMgr.isInArena)
		{
			m_goMiniMapRoot.Value = false;
			m_ModuleDuelEnergy = AddModule<ModuleDuelEnergy, GameObject>(this, m_moduleDuelEnergy.gameObject);
		}
		else
		{
			if (AzurWorld.KiboDuelSystemMgr.IsInNestCoop())
			{
				m_ModuleBattleEffect = AddModule<ModuleBattleEffect, GameObject>(this, m_moduleBattleEffect.gameObject);
				m_ModuleBossHpList = AddModule<ModuleBossHpList, GameObject>(this, m_moduleBossHpList.gameObject);
			}
			if (!AppConfigManager.IsPcPlatformForUI)
			{
				m_ModuleMovementBlockMobile = AddModule<ModuleMovementBlockMobile, GameObject>(this, m_moduleMovementBlockMobile.gameObject);
				m_ModulePetDuelControlMobile = AddModule<ModulePetDuelControlMobile, GameObject>(this, m_mobileSkillNode.gameObject);
			}
		}
		m_ModuleDuelResult = AddModule<ModuleDuelResult, GameObject>(this, m_moduleDuelResult.gameObject);
		m_ModuleBattleStatistics = AddModule<ModuleBattleStatistics, GameObject>(this, m_moduleBattleStatistics.gameObject);
		m_ModuleKiBoDescription = AddModule<ModuleKiBoDescription, GameObject>(this, m_moduleKiboDescription.gameObject);
		m_ModuleSummonNotify = AddModule<ModuleSummonNotify, GameObject>(this, m_moduleSummonNotify.gameObject);
		m_ModulePetSkillNotify = AddModule<ModulePetSkillNotify, GameObject>(this, m_modulePetSkillNotify.gameObject);
	}

	private void RegisterSubModule()
	{
		if (moduleCtrl == null)
		{
			moduleCtrl = new UIModulesCtrl(this);
			moduleCtrl.Init();
		}
		moduleCtrl.InitSubModules(0);
		moduleCtrl.AddSubModule(2, "moduleNestBlueTowerHp", m_moduleNestBlueTowerHp, typeof(ModuleNestBlueTowerHp));
		moduleCtrl.AddSubModule(2, "moduleNestLoading", m_moduleNestLoading, typeof(ModuleNestLoading));
		moduleCtrl.AddSubModule(2, "moduleNestCountdown", m_moduleNestCountdown, typeof(ModuleNestCountdown));
		moduleCtrl.AddSubModule(2, "moduleNestPlayerPanel", m_moduleNestPlayerPanel, typeof(ModuleNestPlayerPanel));
		moduleCtrl.AddSubModule(2, "moduleNestSwapSummon", m_moduleNestSwapSummon, typeof(ModuleNestSwapSummon));
		moduleCtrl.AddSubModule(1, "moduleKiboList", m_moduleKiboList, typeof(ModuleKiBoList));
		moduleCtrl.AddSubModule(4, "moduleKiboArenaCardList", m_moduleArenaCards, typeof(ModuleKiboArenaCardList));
		moduleCtrl.AddSubModule(4, "moduleKiboArenaSwapSummon", m_moduleArenaSwapSummon, typeof(ModuleKiboArenaSwapSummon));
		moduleCtrl.AddSubModule(4, "moduleKiboArenaSimulatorPoint", m_moduleKiboArenaSimulatorPoint, typeof(ModuleKiboArenaSimulatorPoint));
		moduleCtrl.AddSubModule(4, "moduleKiboArenaScore", m_moduleKiboArenaScore, typeof(ModuleKiboArenaScore));
		moduleCtrl.AddSubModule(4, "moduleKiboArenaPlayerPanel", m_moduleKiboArenaPlayerPanel, typeof(moduleKiboArenaPlayerPanel));
		moduleCtrl.AddSubModule(4, "moduleKiboArenaTips", m_moduleKiboArenaTips, typeof(moduleKiboArenaTips));
	}

	private void SwitchState(KiboDuelProcedure state)
	{
		m_state = state;
		moduleCtrl.OpenSubModulesByIndex((int)state);
		if (state != KiboDuelProcedure.KiboDuel)
		{
			m_goModuleDuelHealthy.Value = false;
		}
	}

	private void RegisterButtonEvents()
	{
		m_btnCameraOne.Add = SetCameraInitial;
		m_btnCameraTwo.Add = SetCameraBest;
		m_btnAuto.Add = OnClickAutoBattle;
		m_btnCancelAuto.Add = OnClickCancelAuto;
		m_btnSummon.Add = OnClick_SummonBtn;
		m_btnSummonCancle.Add = OnClick_SummonCancelBtn;
		m_btnSocialRoulette.Add = OnClick_SocialRoulette;
		m_btnESkillBtnMobile.Add = OnClick_ESkill;
		m_btnRSkillBtnMobile.Add = OnClick_RSkill;
		m_btnRSkillBtn.Add = OnClick_RSkill;
		m_btnESkillBtn.Add = OnClick_ESkill;
		m_btnDogeBtn.Add = OnClick_DogeBtn;
		m_btnConfirmSummon.Add = OnClick_SummonBtn;
		m_btnCancelSummon.Add = OnClick_SummonCancelBtn;
		m_btnHelp.Add = OnClick_Help;
		m_btnCloseCommon.Add = OnClick_Exit;
	}

	private void UnRegisterButtonEvents()
	{
		m_btnCameraOne.Remove = SetCameraInitial;
		m_btnCameraTwo.Remove = SetCameraBest;
		m_btnAuto.Remove = OnClickAutoBattle;
		m_btnCancelAuto.Remove = OnClickCancelAuto;
		m_btnSummon.Remove = OnClick_SummonBtn;
		m_btnSummonCancle.Remove = OnClick_SummonCancelBtn;
		m_btnSocialRoulette.Remove = OnClick_SocialRoulette;
		m_btnESkillBtnMobile.Remove = OnClick_ESkill;
		m_btnRSkillBtnMobile.Remove = OnClick_RSkill;
		m_btnRSkillBtn.Remove = OnClick_RSkill;
		m_btnESkillBtn.Remove = OnClick_ESkill;
		m_btnDogeBtn.Remove = OnClick_DogeBtn;
		m_btnConfirmSummon.Remove = OnClick_SummonBtn;
		m_btnCancelSummon.Remove = OnClick_SummonCancelBtn;
		m_btnHelp.Remove = OnClick_Help;
		m_btnCloseCommon.Remove = OnClick_Exit;
	}

	private void RegisterEvents()
	{
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.ChangeSkillStatus, OnChangeSkillStatus);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.KiBoSummonStart, OnRefreshSummonControlEvent);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.KiBoSummonConfirm, OnSummonConfirmed);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.KiBoSummonCancel, OnSummonCancelled);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.KiBoDuelEntityCreated, OnKiBoDuelEntityCreated);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RefreshKiBoDuelCost, OnRefreshKiBoDuelCostEvent);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RefreshTowerHp, OnRefreshTowerHp);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RefreshSummonField, OnRefreshSummonField);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.StartRapidState, OnStartRapidState);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.OnClickEsc, OnClickEscEvent);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.CancelDragCard, OnStopDragSummon);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestartKiBoDuel);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.StartSwapSummon, OnStartSwap);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.EndSwapSummon, OnEndSwap);
		ExternalManager.AddEvent(EExternalEventType.BattleResultCall, OnCampaignInfoSync);
		ExternalManager.AddEvent(EExternalEventType.PetFightBirdView, OnSwitchBirdView);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.SyncServerData, OnNestStateChanged);
		AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.StartTimelinePlayEnd, OnStartTimelinePlayEnd);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
		if (m_isInNestCoop)
		{
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		}
	}

	private void UnregisterEvents()
	{
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.ChangeSkillStatus, OnChangeSkillStatus);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.KiBoSummonStart, OnRefreshSummonControlEvent);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.KiBoSummonConfirm, OnSummonConfirmed);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.KiBoSummonCancel, OnSummonCancelled);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.KiBoDuelEntityCreated, OnKiBoDuelEntityCreated);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RefreshKiBoDuelCost, OnRefreshKiBoDuelCostEvent);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RefreshTowerHp, OnRefreshTowerHp);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RefreshSummonField, OnRefreshSummonField);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.StartRapidState, OnStartRapidState);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.OnClickEsc, OnClickEscEvent);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.CancelDragCard, OnStopDragSummon);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestartKiBoDuel);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.StartSwapSummon, OnStartSwap);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.EndSwapSummon, OnEndSwap);
		ExternalManager.RemoveEvent(EExternalEventType.BattleResultCall, OnCampaignInfoSync);
		ExternalManager.RemoveEvent(EExternalEventType.PetFightBirdView, OnSwitchBirdView);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AzurWorld.NestCoopMgr.UnregisterEvent(ENestCoopEvent.SyncServerData, OnNestStateChanged);
		AzurWorld.NestCoopMgr.UnregisterEvent(ENestCoopEvent.StartTimelinePlayEnd, OnStartTimelinePlayEnd);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
		if (m_isInNestCoop)
		{
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		}
	}

	private void RegisterArenaEvents()
	{
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.EnterInitPick, OnEnterInitPick);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.FinishInitPick, OnFinishInitPick);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.EnterStoryPerform, OnEnterStoryPerform);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.MainUIShow, OnArenaMainUIShow);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.EnterSettlement, OnEnterSettle);
	}

	private void UnregisterArenaEvents()
	{
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.EnterInitPick, OnEnterInitPick);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.FinishInitPick, OnFinishInitPick);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.EnterStoryPerform, OnEnterStoryPerform);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.MainUIShow, OnArenaMainUIShow);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.EnterSettlement, OnEnterSettle);
	}

	private void OnRefreshSummonControlEvent(EKiboDuelEvent e, VarList v)
	{
		int index = v.GetInt(0);
		bool isDrag = v.GetBool(1);
		RefreshSummonControl(index, isDrag);
	}

	private void OnRefreshKiBoDuelCostEvent(EKiboDuelEvent e, VarList v)
	{
		float currentCost = v.GetFloat(0);
		RefreshKiBoDuelCost(currentCost);
	}

	private void OnNestStateChanged(ENestCoopEvent e, VarList v)
	{
		NestStateCheck();
	}

	private void OnPageClosed(EUIStatus eState, VarList args)
	{
		string text = args.GetString(0);
		if (text == "loading" && m_isInNestCoop && !AzurWorld.KiboDuelSystemMgr.IsSoloNest())
		{
			OnReconnectedLoadingEnd();
		}
		if (text != null && text.Contains("dialog"))
		{
			WorldProxy.GetInstance().Resume();
			RefreshInputMap();
		}
		RefreshInputMap();
	}

	private void OnPagePreOpen(EUIStatus eState, VarList args)
	{
	}

	private void OnGameReconnected(EGameConnectStatus status, VarList args)
	{
		OnReconnected();
	}

	private void ResetPercentValue()
	{
		m_blueMaxHp = 100f;
		m_redMaxHp = 100f;
		m_blueHp = 100f;
		m_redHp = 100f;
	}

	private void InitPage()
	{
		PlayFeverEffect(isPlay: false);
		bind.SetString("playerNameText", AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName);
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(m_duelId);
		bind.SetString("timeText", data.time.ToString());
		int worldSpawnerId = data.worldSpawnerId;
		_ = Macro.IsKiboDuelSimulator;
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldSpawnerId);
		bind.SetString("enemyNameText", data2.name.value);
		bind.SetString("playerHpTxt", m_blueMaxHp.ToString("F0") + "%");
		bind.SetString("enemyHpTxt", m_redMaxHp.ToString("F0") + "%");
		bind.SetVector3("rotate_minimap", Vector3.zero);
		if (!m_isInArena)
		{
			InitPetFormation();
		}
		if (m_isInArena)
		{
			RefreshKiBoDuelCost(AzurWorld.KiboArenaSystemMgr.GetCurCost());
		}
		else if (!m_isInNestCoop)
		{
			RefreshKiBoDuelCost(m_kiboDuelCost.get_Item(306));
		}
		else
		{
			RefreshKiBoDuelCost(AzurWorld.KiboDuelSystemMgr.GetNestCost());
		}
		RefreshButtonStatus();
	}

	private float GetRapidTime()
	{
		if (m_duelId == 0)
		{
			return 1E+11f;
		}
		List<List<float>> costTime = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(m_duelId).GetCostTime();
		if (costTime == null || costTime.Count == 0 || costTime.get_Item(0).Count < 1)
		{
			return 1E+11f;
		}
		return costTime.get_Item(0).get_Item(0);
	}

	private void DisposeDuelTimer()
	{
		m_Timer.RemoveTimer("duelTimer");
	}

	private void OnKiBoDuelEntityCreated(EKiboDuelEvent e, VarList v)
	{
		AzurWorld.KiboDuelSystemMgr.GetTowerMaxHp(out var blueHp, out var redHp);
		m_blueMaxHp = blueHp;
		m_redMaxHp = redHp;
		m_blueHp = m_blueMaxHp;
		m_redHp = m_redMaxHp;
	}

	private void OnRefreshTowerHp(EKiboDuelEvent e, VarList v)
	{
		v.GetInt(0);
		v.GetBool(1);
		AzurWorld.KiboDuelSystemMgr.GetTowerMaxHp(out var blueHp, out var redHp);
		m_blueMaxHp = blueHp;
		m_redMaxHp = redHp;
	}

	private void OnChangeSkillStatus(EKiboDuelEvent e, VarList v)
	{
		RefreshButtonStatus();
		bool flag = AzurWorld.KiboDuelSystemMgr.IsInReleaseSkill();
		ControlCardShow(!flag);
		ControlSkillShow(flag);
	}

	private void OnStartRapidState(EKiboDuelEvent e, VarList v)
	{
		bool isPlay = v.GetBool(0);
		PlayFeverEffect(isPlay);
	}

	private void OnCampaignInfoSync(BaseEventArgs args)
	{
		if (m_isInNestCoop)
		{
			return;
		}
		DisposeDuelTimer();
		AzurWorld.KiboDuelSystemMgr.SetRapidState(isRapid: false);
		if (args is BattleResultCallArgs battleResultCallArgs)
		{
			bool flag = battleResultCallArgs.finishType == EBattlerServerFinishType.Win;
			bool value = flag && !m_isSusscess;
			StopDragSummon();
			AzurWorld.KiboDuelSystemMgr.HandleKiBoSummonCancel();
			LuaUIOptions luaUIOptions = ClassManager.Get<LuaUIOptions>();
			luaUIOptions.table = LuaManager.GetLuaEnv().NewTable();
			luaUIOptions.table.Set("winStatus", flag);
			luaUIOptions.table.Set("duelTime", m_leftTime);
			luaUIOptions.table.Set("duelId", m_duelId);
			luaUIOptions.table.Set("isFirstWin", value);
			luaUIOptions.table.Set("blueHp", m_blueHp);
			luaUIOptions.table.Set("blueHpPercent", (m_blueMaxHp > 0f) ? (m_blueHp / m_blueMaxHp) : 0f);
			luaUIOptions.table.Set("redHpPercent", (m_redMaxHp > 0f) ? (m_redHp / m_redMaxHp) : 0f);
			if (flag)
			{
				UIManager.Open("pagePetFinishDuel", luaUIOptions);
			}
			else
			{
				UIManager.Open("PageFailureKiboDuel", luaUIOptions);
			}
			AzurWorld.KiboDuelSystemMgr.ExitDuel();
		}
	}

	private void OnRestartKiBoDuel(EKiboDuelEvent e, VarList v)
	{
		InputManager.SetInputmap(EInputMapType.BlanketInputMap, enableUI: true);
		m_openedCountDown = false;
		m_duelStar = false;
		m_cost = 0f;
		m_lastCost = 0f;
		m_playedCost = 0f;
		m_playedLstCost = 0f;
		m_selectedIndex = null;
		m_currentCost = 0f;
		ResetPercentValue();
		PlayPageEffect(isShow: false, isPlayAni: false);
		InitPage();
		if (m_ModulePetDuelControlMobile != null)
		{
			m_ModulePetDuelControlMobile.DuelStart(isStart: false);
		}
	}

	private void OnClickEscEvent(EKiboDuelEvent e, VarList v)
	{
		if (AzurWorld.KiboDuelSystemMgr.IsInSummon())
		{
			AzurWorld.KiboDuelSystemMgr.HandleKiBoSummonCancel();
		}
		else if (AzurWorld.KiboDuelSystemMgr.IsInReleaseSkill())
		{
			AzurWorld.KiboDuelSystemMgr.HandleCancelSkillRelease();
		}
		else if ((m_duelStar || m_isInNestCoop) && (!m_isInNestCoop || AzurWorld.NestCoopMgr.GetNestCoopStatus != NestCoopStatus.NccsPreStart))
		{
			DealExit();
		}
	}

	private void OnRefreshSummonField(EKiboDuelEvent e, VarList v)
	{
		RefreshSummonField();
	}

	private void OnStopDragSummon(EKiboDuelEvent e, VarList v)
	{
		StopDragSummon();
	}

	private void SetUIActive(bool isShow)
	{
		m_goModuleBattleStatistics.Value = isShow;
		m_CanvasGroup.blocksRaycasts = isShow;
	}

	private void RefreshButtonStatus()
	{
		bool flag = AzurWorld.KiboDuelSystemMgr.IsInSummon();
		m_goDogeBtn.Value = m_isPc;
		m_goSkillBtnNode.Value = !flag && m_isPc && !m_isInArena;
		m_goSkillBtnNodeMobile.Value = !m_isPc && !flag && !m_isInArena;
		bool flag2 = AzurWorld.KiboDuelSystemMgr.IsInReleaseSkill();
		ShowShortCut(27, flag && !flag2 && m_isPc);
		ShowShortCut(28, flag && !flag2 && m_isPc);
		if (m_isInNestCoop)
		{
			ShowShortCut(20, m_afterStartCountdown && !flag && !flag2 && m_isPc);
		}
		if (m_isInArena && !AzurWorld.KiboArenaSystemMgr.isPVE)
		{
			ShowShortCut(20, !flag && !flag2 && m_isPc);
		}
		bool value = flag && !m_isPc;
		m_goMobileSummonNode.Value = value;
		m_goMobileSkillNode.Value = !m_isPc;
		m_goButtonContent.Value = !flag2;
	}

	private void RefreshInputMap()
	{
		if (m_duelStar)
		{
			if (m_isInArena)
			{
				return;
			}
			if (AzurWorld.KiboDuelSystemMgr.IsInSummon())
			{
				if (AzurWorld.KiboDuelSystemMgr.isInSwapSummon)
				{
					InputManager.SetInputmap(EInputMapType.NestSwapSummon, enableUI: true);
				}
				else
				{
					InputManager.SetInputmap(EInputMapType.KiBoDuelMap, enableUI: true);
				}
			}
			else if (AzurWorld.KiboDuelSystemMgr.IsInReleaseSkill())
			{
				InputManager.SetInputmap(EInputMapType.KiBoDuelSkill, enableUI: true);
			}
			else
			{
				InputManager.SetInputmap(EInputMapType.KiBoDuelMap, enableUI: true);
			}
		}
		else if (!m_isInNestCoop)
		{
			InputManager.SetInputmap(EInputMapType.BlanketInputMap, enableUI: true);
		}
	}

	private void RefreshHelpInfo()
	{
		bool value = StoreManager.GetStore<EntrustTaskNewStore>().isActivityEntrustLevel(m_duelId);
		m_goLeftContent.Value = value;
		int activityIdByDuelID = StoreManager.GetStore<EntrustTaskNewStore>().getActivityIdByDuelID(m_duelId);
		if (activityIdByDuelID != 0)
		{
			LangString buffDesc = TDBaseTable<TDGameEventsKiboDuelTable, TDGameEventsKiboDuel, int>.GetData(activityIdByDuelID).buffDesc;
			m_txtBattle.Value = buffDesc.value;
		}
	}

	private void DealControlInput(bool isShow)
	{
		UIManager.uiListenerMiddleware.ControlCameraLock(name, isShow);
		if (isShow)
		{
			InputManager.DeactivatePlayerInput();
		}
		else
		{
			InputManager.ActivatePlayerInput();
		}
	}

	private void ShowMobileSummonNode(bool isOn)
	{
		m_goMobileSummonNode.Value = m_isMobile && isOn;
	}

	private void PlayPageEffect(bool isShow, bool isPlayAni, bool isUseTime = false, bool isBlockCountDown = false)
	{
		if (m_aniBottom == null || m_aniAnimRoot == null || m_aniModulePetCountdown == null || m_aniModuleDuelHealthy == null || m_aniModuleDuelCardList == null)
		{
			return;
		}
		if (isUseTime)
		{
			m_Timer.AddTimerOnce("eff_countdown", (float dt) =>
			{
				m_aniModulePetCountdown.SetBool("PlayAnim", isPlayAni);
				m_aniModulePetCountdown.SetBool("Show", isShow);
			}, AnimatorPlayDelay.get_Item("countdownShow"));
			m_Timer.AddTimerOnce("eff_hp", (float dt) =>
			{
				m_aniModuleDuelHealthy.SetBool("PlayAnim", isPlayAni);
				m_aniModuleDuelHealthy.SetBool("Show", isShow);
			}, AnimatorPlayDelay.get_Item("hpShow"));
			m_Timer.AddTimerOnce("eff_cards", (float dt) =>
			{
				m_aniModuleDuelCardList.SetBool("PlayAnim", isPlayAni);
				m_aniModuleDuelCardList.SetBool("Show", isShow);
				GameAudioManager.PlaySound("Play_SFX_System_QiboChallenge_Card_Appear");
			}, AnimatorPlayDelay.get_Item("cardListShow"));
			m_Timer.AddTimerOnce("eff_common", (float dt) =>
			{
				m_aniAnimRoot.SetBool("PlayAnim", isPlayAni);
				m_aniAnimRoot.SetBool("Show", isShow);
			}, AnimatorPlayDelay.get_Item("commonShow"));
			m_Timer.AddTimerOnce("eff_bottom", (float dt) =>
			{
				m_aniBottom.SetBool("PlayAnim", isPlayAni);
				m_aniBottom.SetBool("Show", isShow);
			}, AnimatorPlayDelay.get_Item("commonShow"));
			m_Timer.AddTimerOnce("eff_help", (float dt) =>
			{
				RefreshHelpInfo();
			}, AnimatorPlayDelay.get_Item("countdownShow"));
		}
		else
		{
			m_aniModulePetCountdown.SetBool("PlayAnim", !isBlockCountDown && isPlayAni);
			m_aniModulePetCountdown.SetBool("Show", !isBlockCountDown && isShow);
			m_aniModuleDuelHealthy.SetBool("PlayAnim", isPlayAni);
			m_aniModuleDuelHealthy.SetBool("Show", isShow);
			m_aniModuleDuelCardList.SetBool("PlayAnim", isPlayAni);
			m_aniModuleDuelCardList.SetBool("Show", isShow);
			m_aniAnimRoot.SetBool("PlayAnim", isPlayAni);
			m_aniAnimRoot.SetBool("Show", isShow);
			m_aniBottom.SetBool("PlayAnim", isPlayAni);
			m_aniBottom.SetBool("Show", isShow);
			RefreshHelpInfo();
		}
	}

	private void PlayFeverEffect(bool isPlay)
	{
		KiboDuelArenaStatus serverStatus = AzurWorld.KiboDuelArenaMgr.serverStatus;
		if (isPlay && m_feverEffect == null && serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusRegular)
		{
			GameAudioManager.PlaySound("Play_SFX_System_QiboChallenge_RushTime_Begin");
			if (!TDMediaPackTable.TryGetVfxPrefab("pre_petduel_fever", out var vfxPrefab))
			{
				return;
			}
			m_feverEffect = UIManager.uiLoader.Spawn(vfxPrefab, CameraManager.mainCamera.transform);
			Transform transform = m_feverEffect.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
		}
		if (!isPlay && m_feverEffect != null)
		{
			GameAudioManager.PlaySound("Play_SFX_System_QiboChallenge_RushTime_End");
			UnityEngine.Object.Destroy(m_feverEffect);
			m_feverEffect = null;
		}
	}

	private void ControlCardShow(bool isShow)
	{
		m_aniModuleDuelCardList.SetBool("PlayAnim", value: false);
		m_aniModuleDuelCardList.SetBool("Show", isShow);
	}

	private void ControlSkillShow(bool isShow)
	{
		m_aniBottom.SetBool("Skill", isShow);
	}

	private void ShowShortCut(int id, bool isAdd)
	{
		ModuleShortcutGuideEventArgs e = new ModuleShortcutGuideEventArgs();
		e.isLuaEvent = false;
		e.tdId = id;
		e.isAdd = isAdd;
		e.isGray = false;
		ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcChange, e);
	}

	private void DealExit()
	{
		if (AzurWorld.KiboDuelSystemMgr.isQuit)
		{
			return;
		}
		if (m_isInNestCoop)
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("window_nestcoop_combat_quit");
			pageCommonTipParams.confirmCallback = () =>
			{
				AzurWorld.KiboDuelSystemMgr.QuitKiBoDuel();
			};
			pageCommonTipParams.pageClosedCallback = () =>
			{
				if (AzurWorld.KiboDuelSystemMgr.GetBirdView())
				{
					InputManager.SetCameraFollowMouse(isFollow: false);
				}
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			return;
		}
		if (Macro.IsKiboDuelSimulator)
		{
			KiboDuelSimulatorManager.instance.ExitBattle();
			AzurWorld.KiboDuelSystemMgr.QuitKiBoDuel();
			return;
		}
		PagePetDuelExitParams pagePetDuelExitParams = new PagePetDuelExitParams
		{
			txtTitle = TDWordsTable.GetValue("notice_kibo_duel_in_battle_10"),
			txtContent = TDWordsTable.GetValue("notice_kibo_duel_in_battle_11"),
			txtConfirm = TDWordsTable.GetValue("notice_kibo_duel_in_battle_10"),
			confirmCallback = () =>
			{
				AzurWorld.KiboDuelSystemMgr.QuitKiBoDuel();
			},
			duelId = m_duelId,
			leftTime = m_leftTime
		};
		if (AzurWorld.KiboArenaSystemMgr.isPVE)
		{
			pagePetDuelExitParams.isFull = true;
			UIManager.Open<pagePetDuelExitFull>(pagePetDuelExitParams);
		}
		else
		{
			UIManager.Open<pagePetDuelExit>(pagePetDuelExitParams);
		}
	}

	private void DealNestStart()
	{
		m_duelStar = true;
		AzurWorld.KiboDuelSystemMgr.SetSummonStatus(ESummonStatus.Normal);
		InputManager.SetInputmap(EInputMapType.KiBoDuelMap, enableUI: true);
		m_tipType = TipType.Normal;
		SetUIActive(isShow: true);
		if (m_ModulePetDuelControlMobile != null)
		{
			m_ModulePetDuelControlMobile.DuelStart(isStart: true);
		}
	}

	private void NestStateCheck(bool initCheck = false)
	{
		int getNestCoopStatus = (int)AzurWorld.NestCoopMgr.GetNestCoopStatus;
		if (m_nestState == getNestCoopStatus)
		{
			return;
		}
		m_nestState = getNestCoopStatus;
		overrideInputMap = EInputMapType.BlanketInputMap;
		if (initCheck)
		{
			GameAudioManager.PlayBgm("Play_Music_GamePlay_Nest_TeamUp_Ingame", 0L);
		}
		switch (getNestCoopStatus)
		{
		case 9:
			GameAudioManager.PlaySound("Set_State_GamePlay_Nest_Battle");
			m_goBoard.Value = false;
			InputManager.SetInputmap(EInputMapType.NestMovement, enableUI: true);
			overrideInputMap = EInputMapType.NestMovement;
			m_goBtnExitCopy.Value = false;
			break;
		case 2:
		case 7:
			if (AzurWorld.KiboDuelSystemMgr.IsSoloNest())
			{
				GameAudioManager.PlaySound("Set_State_GamePlay_Nest_Battle");
			}
			else
			{
				m_goBtnExitCopy.Value = true;
			}
			InputManager.SetInputmap(EInputMapType.NestMovement, enableUI: true);
			overrideInputMap = EInputMapType.NestMovement;
			m_canvasGroupAnimRoot.blocksRaycasts = false;
			break;
		case 3:
			GameAudioManager.PlaySound("Set_State_GamePlay_Nest_Battle");
			m_goBoard.Value = true;
			DealNestStart();
			RefreshInputMap();
			m_canvasGroupAnimRoot.blocksRaycasts = true;
			if (!m_playedStart && (initCheck || m_isReconnected))
			{
				PlayPageEffect(isShow: true, isPlayAni: true, isUseTime: false, isBlockCountDown: true);
				m_afterStartCountdown = true;
				ShowShortCut(20, m_isPc);
				m_goBtnSocialRoulette.Value = m_isMobile;
			}
			m_goBtnExitCopy.Value = false;
			break;
		default:
			m_goBtnExitCopy.Value = false;
			break;
		}
		m_isReconnected = false;
	}

	private void OnStartTimelinePlayEnd(ENestCoopEvent e, VarList v)
	{
		GameAudioManager.PlaySound("Play_SFX_System_MountChallenge_Begin");
		m_goBoard.Value = true;
		PlayPageEffect(isShow: true, isPlayAni: true, isUseTime: true);
		m_playedStart = true;
		m_Timer.AddTimerOnce("nestStartDelay", (float dt) =>
		{
			m_afterStartCountdown = true;
			RefreshInputMap();
			ShowShortCut(20, m_isPc);
			m_goBtnSocialRoulette.Value = m_isMobile;
		}, 4.45f);
	}

	private void OnStartSwap(EKiboDuelEvent e, VarList v)
	{
		m_aniBottom.SetBool("NestSwap", value: true);
	}

	private void OnEndSwap(EKiboDuelEvent e, VarList v)
	{
		m_aniBottom.SetBool("NestSwap", value: false);
	}

	private void OnReconnected()
	{
		m_isReconnected = true;
	}

	private void OnReconnectedLoadingEnd()
	{
		GameAudioManager.PlayBgm("Play_Music_GamePlay_Nest_TeamUp_Ingame", 0L);
		NestCoopStatus getNestCoopStatus = AzurWorld.NestCoopMgr.GetNestCoopStatus;
		if (getNestCoopStatus == NestCoopStatus.NccsPreStart || getNestCoopStatus == NestCoopStatus.NccsStart)
		{
			GameAudioManager.PlaySound("Set_State_GamePlay_Nest_Battle");
		}
	}

	private void ArenaStateCheck(EKiboArenaSystemEvent e = EKiboArenaSystemEvent.None, VarList v = null)
	{
		if (AzurWorld.KiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusRegular)
		{
			DealArenaStart();
		}
		else
		{
			m_goBoard.Value = false;
		}
	}

	private void OnEnterInitPick(EKiboArenaSystemEvent e, VarList v)
	{
		m_goBoard.Value = false;
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = false;
		}
		if (navigationBinding != null)
		{
			navigationBinding.enabled = false;
		}
	}

	private void OnFinishInitPick(EKiboArenaSystemEvent e, VarList v)
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = true;
			inputActionBinding.ResetData();
		}
		if (navigationBinding != null)
		{
			navigationBinding.enabled = true;
			navigationBinding.ResetData();
		}
		DealArenaStart();
	}

	private void OnEnterSettle(EKiboArenaSystemEvent e, VarList v)
	{
		m_goBoard.Value = false;
		ShowShortCut(27, isAdd: false);
		ShowShortCut(28, isAdd: false);
		ShowShortCut(20, isAdd: false);
		ShowShortCut(208, isAdd: false);
		ShowShortCut(209, isAdd: false);
		ShowShortCut(213, isAdd: false);
		ShowShortCut(214, isAdd: false);
		ShowShortCut(215, isAdd: false);
		ShowShortCut(216, isAdd: false);
		ShowShortCut(217, isAdd: false);
		ShowShortCut(218, isAdd: false);
		PlayFeverEffect(isPlay: false);
	}

	private void DealArenaStart()
	{
		if (!m_playedStart)
		{
			AzurWorld.KiboDuelSystemMgr.StartDuel();
			UIManager.Close("pagePetDuelRoleInfo");
			SetCameraStatus(isHigh: true);
			ShowShortCut(208, m_isInArena && m_isPc && !InputManager.IsEnableGamePad);
			ShowShortCut(209, m_isInArena && m_isPc && !InputManager.IsEnableGamePad);
			ShowShortCut(213, m_isInArena && m_isPc && InputManager.IsEnableGamePad);
			ShowShortCut(214, m_isInArena && m_isPc && InputManager.IsEnableGamePad);
			ShowShortCut(215, m_isInArena && m_isPc && InputManager.IsEnableGamePad);
			m_goBoard.Value = true;
			PlayPageEffect(isShow: true, isPlayAni: true, isUseTime: false, isBlockCountDown: true);
			m_playedStart = true;
			m_duelStar = true;
			InputManager.SetInputmap(EInputMapType.KiBoDuelMap, enableUI: true);
			m_tipType = TipType.Normal;
			SetUIActive(isShow: true);
			if (m_ModulePetDuelControlMobile != null)
			{
				m_ModulePetDuelControlMobile.DuelStart(isStart: true);
			}
			DriveManager.DispatchDrive(EExternalDrive.KiBoBattleUITimeOver, null);
		}
	}

	private void OnArenaMainUIShow(EKiboArenaSystemEvent e, VarList v)
	{
		isMainUIShow = true;
		m_Timer.AddTimerOnce("arenaMainUIDelay", (float dt) =>
		{
			if (m_pageAnimator == null)
			{
				m_pageAnimator = gameObject.GetComponent<Animator>();
			}
			if (m_pageAnimator != null)
			{
				m_pageAnimator.SetBool("Show", value: true);
			}
			m_aniModulePetCountdown.Play("Show");
			m_aniBottom.SetBool("Show", value: true);
			m_aniBottom.SetBool("PlayAnim", value: true);
		}, 0.1f);
		overrideInputMap = (AzurWorld.KiboArenaSystemMgr.isInAutoBattle ? EInputMapType.KiBoDuelAutoBattle : EInputMapType.KiBoDuelMap);
	}

	private void OnClickAutoBattle()
	{
		if (m_duelStar)
		{
			AzurWorld.KiboArenaSystemMgr.EnableAutoBattle(!AzurWorld.KiboArenaSystemMgr.isInAutoBattle);
			RefreshAutoState();
		}
	}

	private void OnClickCancelAuto()
	{
		AzurWorld.KiboArenaSystemMgr.EnableAutoBattle(b: false);
		RefreshAutoState();
	}

	private void RefreshAutoState()
	{
		bool isInAutoBattle = AzurWorld.KiboArenaSystemMgr.isInAutoBattle;
		m_goActiveAuto.Value = isInAutoBattle;
		m_goNml.Value = !isInAutoBattle;
		m_goCancelAuto.Value = isInAutoBattle;
		m_goButtonContent.Value = !isInAutoBattle;
		m_canvasGroupModuleDuelCardList.interactable = !isInAutoBattle;
		m_canvasGroupModuleDuelCardList.blocksRaycasts = !isInAutoBattle;
		if (isInAutoBattle && moduleCtrl.GetSubModule("moduleKiboArenaCardList")?.script is ModuleKiboArenaCardList moduleKiboArenaCardList)
		{
			moduleKiboArenaCardList.GamepadDeselectCurrentCard();
		}
	}

	private void OnEnterStoryPerform(EKiboArenaSystemEvent e, VarList v)
	{
		ShowRankInfo();
	}

	private void ShowRankInfo()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("duelId", m_duelId);
		luaOptions.table.Set("playerName", AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName);
		luaOptions.table.Set("enemyName", StoreManager.GetStore<KiboArenaStore>().enemyName);
		UIManager.Open("pagePetDuelRoleInfo", luaOptions);
	}

	private void SetCameraInitial()
	{
		if (m_isInArena)
		{
			SetCameraStatus(isHigh: true);
			AzurWorld.KiboDuelSystemMgr.SetCameraInitial();
		}
	}

	private void SetCameraBest()
	{
		if (m_isInArena)
		{
			SetCameraStatus(isHigh: false);
			AzurWorld.KiboDuelSystemMgr.SetCameraBest();
		}
	}

	private void SetCameraStatus(bool isHigh)
	{
		m_goCamHighOn.Value = !isHigh;
		m_goCamHighOff.Value = isHigh;
		m_goCamLowOn.Value = isHigh;
		m_goCamLowOff.Value = !isHigh;
	}

	private void OnClick_Exit()
	{
		OnEscInternal();
	}

	private void OnClick_DogeBtn()
	{
		if (m_duelStar)
		{
			LuaShitManager.GetTable("L_PlayerManager").DoAction("fireEvade");
		}
	}

	private void OnClick_SummonBtn()
	{
		AzurWorld.KiboDuelSystemMgr.HandleKiBoSummonConfirm();
	}

	private void OnClick_SummonCancelBtn()
	{
		AzurWorld.KiboDuelSystemMgr.HandleKiBoSummonCancel();
	}

	private void OnClick_ESkill()
	{
		if (!AzurWorld.KiboDuelSystemMgr.GetIsPlayAnimation() && m_duelStar)
		{
			AzurWorld.KiboDuelSystemMgr.ChangeSkillStatus(701, ESkillStatus.WaitConfirm);
		}
	}

	private void OnClick_RSkill()
	{
		if (!AzurWorld.KiboDuelSystemMgr.GetIsPlayAnimation() && m_duelStar)
		{
			AzurWorld.KiboDuelSystemMgr.ChangeSkillStatus(702, ESkillStatus.WaitConfirm);
		}
	}

	private void OnClick_Help()
	{
		bool val = !bind.GetBindBoolValue("go_helpContent");
		bind.SetBool("go_helpContent", val);
	}

	private void OnClick_MobileWin()
	{
		KiBoDuelLuaWrapper.EndKiboDuel(flag: false);
	}

	private void OnClick_MobileLose()
	{
		KiBoDuelLuaWrapper.EndKiboDuel(flag: true);
	}

	private void OnClick_MobileSummon()
	{
		AzurWorld.KiboDuelSystemMgr.HandleKiBoSummonConfirm(isMobile: true);
	}

	private void OnClick_MobileCancelSummon()
	{
		AzurWorld.KiboDuelSystemMgr.HandleKiBoSummonCancel();
	}

	private void OnClick_SocialRoulette()
	{
		if (AzurWorld.KiboDuelSystemMgr.IsInNestCoop() || (AzurWorld.KiboArenaSystemMgr.isInArena && !AzurWorld.KiboArenaSystemMgr.isPVE))
		{
			AzurWorld.KiboDuelSystemMgr.OpenSocialQuickRoulette();
		}
	}

	private void OnMainSocialRoulette(bool bPress)
	{
		if (bPress && AzurWorld.KiboArenaSystemMgr.isInArena && !AzurWorld.KiboArenaSystemMgr.isPVE)
		{
			AzurWorld.KiboDuelSystemMgr.OpenSocialQuickRoulette();
		}
	}

	private bool OnGamepadEsc()
	{
		if (AzurWorld.KiboArenaSystemMgr.CurStateType == EKiboArenaSystemUIState.InitPick)
		{
			return true;
		}
		if (moduleCtrl.GetSubModule("moduleKiboArenaCardList")?.script is ModuleKiboArenaCardList moduleKiboArenaCardList && moduleKiboArenaCardList.OnPageGamepadEsc())
		{
			return true;
		}
		return false;
	}

	public void RefreshShortcut()
	{
		if (m_playedStart)
		{
			ShowShortCut(208, m_isInArena && m_isPc && !InputManager.IsEnableGamePad);
			ShowShortCut(209, m_isInArena && m_isPc && !InputManager.IsEnableGamePad);
			ShowShortCut(213, m_isInArena && m_isPc && InputManager.IsEnableGamePad);
			ShowShortCut(214, m_isInArena && m_isPc && InputManager.IsEnableGamePad);
			EKiboArenaSystemUIState curStateType = AzurWorld.KiboArenaSystemMgr.CurStateType;
			bool flag = curStateType == EKiboArenaSystemUIState.Summon || curStateType == EKiboArenaSystemUIState.SwapSummon;
			ShowShortCut(215, m_isInArena && m_isPc && InputManager.IsEnableGamePad && !flag);
			ShowShortCut(216, (m_isInArena && m_isPc && InputManager.IsEnableGamePad) & flag);
			ShowShortCut(217, (m_isInArena && m_isPc && InputManager.IsEnableGamePad) & flag);
			ShowShortCut(218, (m_isInArena && m_isPc && InputManager.IsEnableGamePad) & flag);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		RefreshShortcut();
	}

	private void InitPetFormation()
	{
		m_petListData = new List<PetCardData>();
		m_petCardAnimState = new List<bool>();
		if (m_isInNestCoop)
		{
			List<KiboDuelFormationPetInfo> nestHandCards = AzurWorld.KiboDuelSystemMgr.GetNestHandCards();
			for (int i = 0; i < 4; i++)
			{
				KiboDuelFormationPetInfo kiboDuelFormationPetInfo = nestHandCards.get_Item(i);
				m_petListData.Add(new PetCardData
				{
					isNext = false,
					guid = kiboDuelFormationPetInfo.guid,
					petInfo = kiboDuelFormationPetInfo,
					index = i + 1
				});
				m_petCardAnimState.Add(item: false);
			}
			m_nextPetInfo = nestHandCards.get_Item(4);
			m_petListData.Add(new PetCardData
			{
				isNext = true,
				guid = m_nextPetInfo.guid,
				petInfo = m_nextPetInfo,
				index = m_petListData.Count + 1
			});
			InitPetList();
			return;
		}
		m_formationQueue = AzurWorld.KiboDuelSystemMgr.GetFormationGuid();
		for (int j = 1; j <= 4; j++)
		{
			if (m_formationQueue.Count > 0)
			{
				KiboDuelFormationPetInfo kiboDuelFormationPetInfo2 = m_formationQueue.Dequeue();
				m_petListData.Add(new PetCardData
				{
					isNext = false,
					guid = kiboDuelFormationPetInfo2.guid,
					petInfo = kiboDuelFormationPetInfo2,
					index = j
				});
				m_petCardAnimState.Add(item: false);
			}
		}
		m_nextPetInfo = m_formationQueue.Dequeue();
		m_petListData.Add(new PetCardData
		{
			isNext = true,
			guid = m_nextPetInfo.guid,
			petInfo = m_nextPetInfo,
			index = m_petListData.Count + 1
		});
		InitPetList();
	}

	private void InitPetList(int refreshIndex = -1)
	{
	}

	private void RefreshSummonControl(int index, bool isDrag = false)
	{
		if (m_selectedIndex == index || (index > 0 && index <= m_petCardAnimState.Count && m_petCardAnimState.get_Item(index - 1)))
		{
			return;
		}
		if (index > 0 && index <= m_petListData.Count)
		{
			PetCardData petCardData = m_petListData.get_Item(index - 1);
			if (petCardData != null)
			{
				AzurWorld.KiboDuelSystemMgr.SetIsPlayAnimation(isPlay: true);
				m_Timer.AddTimerOnce("setPlayAnimFalse", (float dt) =>
				{
					AzurWorld.KiboDuelSystemMgr.SetIsPlayAnimation(isPlay: false);
				}, 0.05f);
				m_lastCost = m_cost;
				m_playedLstCost = m_lastCost;
				m_cost = GetPetDuelCost(petCardData.petInfo.id, petCardData.petInfo.is_trial);
				m_playedCost = m_cost;
				if (m_cost > m_currentCost)
				{
					return;
				}
				GameAudioManager.PlaySound("Play_SFX_System_QiboChallenge_Card_Select");
				m_rectContent.Value = DescriptionOrdinaryPos[index - 1];
				m_ModuleKiBoDescription.InitModule(petCardData.petInfo);
				AzurWorld.KiboDuelSystemMgr.SetSummonStatus(ESummonStatus.InSummon, isDrag);
				ulong guid = petCardData.petInfo.guid;
				if (isDrag)
				{
					KiBoDuelLuaWrapper.KiBoDragSummonStart(guid, m_pointerId);
				}
				else
				{
					KiBoDuelLuaWrapper.KiBoSummonStart(guid);
				}
				AzurWorld.KiboDuelSystemMgr.SetSummonGuid(guid);
				AzurWorld.KiboDuelSystemMgr.UpdatePetHealingIcon();
				DisposeOpenTipTimer();
				m_goModulePetFightTip.Value = true;
				RefreshSummonField();
				ShowMobileSummonNode(isOn: true);
			}
		}
		RefreshPetListSelect(index);
		m_selectedIndex = index;
	}

	private void OnSummonConfirmed(EKiboDuelEvent e, VarList v)
	{
		if (!m_selectedIndex.HasValue)
		{
			return;
		}
		GameAudioManager.PlaySound("Play_SFX_System_QiboChallenge_Card_Use");
		int index = m_selectedIndex.Value;
		RefreshPetListCast(index);
		m_petCardAnimState.set_Item(index - 1, true);
		m_Timer.AddTimerOnce("nextCardDraw" + index, (float dt) =>
		{
			GameAudioManager.PlaySound("Play_SFX_System_QiboChallenge_Card_Reload");
			m_Timer.RemoveTimer("nextCardDraw" + index);
			RefreshPetListCast(index);
			InitPetList(index);
			m_Timer.AddTimerOnce("nextCardDrawInner" + index, (float num2) =>
			{
				m_petListData.RemoveAt(m_petListData.Count - 1);
				m_petListData.Add(new PetCardData
				{
					isNext = true,
					guid = m_nextPetInfo.guid,
					petInfo = m_nextPetInfo,
					index = m_petListData.Count + 1
				});
				InitPetList(m_petListData.Count);
				RefreshPetListCd(inRecover: true);
				if (m_selectedIndex == index)
				{
					m_selectedIndex = null;
					m_lastCost = 0f;
					m_cost = 0f;
					m_playedCost = 0f;
					m_playedLstCost = 0f;
				}
				m_petCardAnimState.set_Item(index - 1, false);
			}, 0.3f);
			RefreshPetListCd(inRecover: true);
			bind.SetBool("fightTipActive", val: false);
			m_Timer.AddTimerOnce("nextCardShow", (float num2) =>
			{
				m_Timer.RemoveTimer("nextCardShow");
			}, 0.433f);
		}, 0.6f);
		List<PetCardData> list = new List<PetCardData>();
		if (m_isInNestCoop)
		{
			List<KiboDuelFormationPetInfo> nestHandCards = AzurWorld.KiboDuelSystemMgr.GetNestHandCards();
			for (int num = 0; num < 4; num++)
			{
				KiboDuelFormationPetInfo kiboDuelFormationPetInfo = nestHandCards.get_Item(num);
				list.Add(new PetCardData
				{
					isNext = false,
					guid = kiboDuelFormationPetInfo.guid,
					petInfo = kiboDuelFormationPetInfo,
					index = num + 1
				});
			}
			m_nextPetInfo = nestHandCards.get_Item(4);
			list.Add(new PetCardData
			{
				isNext = true,
				guid = m_nextPetInfo.guid,
				petInfo = m_nextPetInfo,
				index = 5
			});
			foreach (PetCardData petListDatum in m_petListData)
			{
				if (petListDatum.index == index)
				{
					AzurWorld.KiboDuelSystemMgr.PlayerSummonKiBo(petListDatum.petInfo);
					break;
				}
			}
		}
		else
		{
			foreach (PetCardData petListDatum2 in m_petListData)
			{
				if (petListDatum2.index != index)
				{
					list.Add(petListDatum2);
					continue;
				}
				m_formationQueue.Enqueue(petListDatum2.petInfo);
				AzurWorld.KiboDuelSystemMgr.PlayerSummonKiBo(petListDatum2.petInfo);
			}
			list.Add(new PetCardData
			{
				isNext = false,
				guid = m_nextPetInfo.guid,
				petInfo = m_nextPetInfo,
				index = index
			});
		}
		if (!m_isInNestCoop)
		{
			m_nextPetInfo = m_formationQueue.Dequeue();
		}
		list.Sort((PetCardData a, PetCardData b) => a.index.CompareTo(b.index));
		m_petListData = list;
	}

	private void OnSummonCancelled(EKiboDuelEvent e, VarList v)
	{
		m_cost = 0f;
		m_playedCost = m_cost;
		m_lastCost = m_cost;
		m_playedLstCost = m_lastCost;
		m_selectedIndex = null;
		RefreshPetListSelect(-1);
		if (m_tipType != TipType.Rapid)
		{
			m_goModulePetFightTip.Value = false;
		}
		ShowMobileSummonNode(isOn: false);
	}

	private float GetPetDuelCost(ulong guid, bool isTrial)
	{
		if (!isTrial)
		{
			PetData pet = StoreManager.GetStore<PetStore>().GetPet(guid);
			if (pet != null)
			{
				int configId = pet.configId;
				return GetPetCost(configId);
			}
			return 0f;
		}
		int trialPet = TDBaseTable<TDTrialPetTable, TDTrialPet, int>.GetData((int)guid).trialPet;
		return GetPetCost(trialPet);
	}

	private float GetPetCost(int petConfigId)
	{
		return TDBaseTable<TDTemplateValueTable, TDTemplateValue, int>.GetData(petConfigId).GetBaseAttribute().get_Item(304);
	}

	private void RefreshSummonField()
	{
		if (AzurWorld.KiboDuelSystemMgr.GetSummonFieldStatus())
		{
			if (m_isMobile)
			{
				m_goModulePetFightTip.Value = false;
				return;
			}
			m_tipType = TipType.Normal;
			DealTipShowAnim(TDWordsTable.GetValue("notice_kibo_duel_in_battle_05"));
		}
		else
		{
			m_tipType = TipType.Error;
			DealTipShowAnim(TDWordsTable.GetValue("notice_kibo_duel_in_battle_06"));
		}
	}

	private void RefreshPetListSelect(int index)
	{
		RefreshButtonStatus();
	}

	private void RefreshPetListCast(int index)
	{
		RefreshButtonStatus();
	}

	private void RefreshPetListCd(bool inRecover)
	{
	}

	private void RefreshKiBoDuelCost(float currentCost)
	{
		bool flag = false;
		if (m_currentCost > 0f)
		{
			flag = currentCost > m_currentCost;
		}
		m_currentCost = currentCost;
		Mathf.FloorToInt(currentCost);
		if (flag)
		{
			GameAudioManager.PlaySound("Play_SFX_System_QiboChallenge_Energy_Get");
		}
		RefreshPetListCd(inRecover: true);
	}

	private void StopDragSummon()
	{
		if (AzurWorld.KiboDuelSystemMgr.IsInSummon() && m_draggingSpawn)
		{
			m_draggingSpawn = false;
		}
	}

	private void DealTipShowAnim(string strValue)
	{
	}

	private void DisposeOpenTipTimer()
	{
		m_Timer.RemoveTimer("openTipTimer");
	}

	private void DisposeTimer()
	{
		m_Timer.RemoveTimer("tipAnimTimer");
		m_Timer.RemoveTimer("protectTimer");
	}

	private void OnSwitchBirdView(BaseEventArgs args)
	{
		if (args is BirdViewArgs birdViewArgs)
		{
			OnBirdViewChange(birdViewArgs.isEnable);
		}
	}

	private void OnBirdViewChange(bool isEnable)
	{
		AzurWorld.KiboDuelSystemMgr.SetBirdView(isEnable);
		float cameraAnglePlane = TDBaseTable<TDKiboDuelMapTable, TDKiboDuelMap, int>.GetData(TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(m_duelId).mapId).cameraAnglePlane;
		DoRotateMiniMap(new Vector3(0f, 0f, isEnable ? (-90f + cameraAnglePlane) : 0f));
		Vector2 targetPos = (isEnable ? new Vector2(-710f, -460f) : new Vector2(162f, -68f));
		DoMoveModuleEnergy(targetPos);
	}

	private void DoRotateMiniMap(Vector3 targetRotation)
	{
		KillRotateMiniMapTween();
		m_rotateMiniMapTween = m_moduleDuelMinimap.DOLocalRotate(targetRotation, 0.667f).SetEase(Ease.OutQuint).OnComplete(() =>
		{
			KillRotateMiniMapTween();
			bind.SetVector3("rotate_minimap", targetRotation);
		});
	}

	private void KillRotateMiniMapTween()
	{
		if (m_rotateMiniMapTween != null)
		{
			m_rotateMiniMapTween.Kill();
			m_rotateMiniMapTween = null;
		}
	}

	private void DoMoveModuleEnergy(Vector2 targetPos)
	{
		KillEnergyUIMoveTween();
	}

	private void KillEnergyUIMoveTween()
	{
		if (m_moduleEnergyTween != null)
		{
			m_moduleEnergyTween.Kill();
			m_moduleEnergyTween = null;
		}
	}
}
