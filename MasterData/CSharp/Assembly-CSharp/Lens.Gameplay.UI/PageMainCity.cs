using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.WorldPlayable;
using Azur.Perf;
using Azur.VersionCheck;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Manager.GamepadLight;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageMainCity")]
public class PageMainCity : Page, IUpdateSystem, IModuleEventSystem<EMainCity>, IUISystem, IEscSystem
{
	[Flags]
	private enum HideReason
	{
		None = 0,
		Gamepad = 1,
		Roulette = 2,
		TaskFocus = 4
	}

	private EMainCityTaskHudGroup m_taskHudLastHiddenGroups = (EMainCityTaskHudGroup)(-1);

	private static readonly (EMainCityTaskHudGroup group, string[] targets)[] s_taskHudTargets = new (EMainCityTaskHudGroup, string[])[4]
	{
		(EMainCityTaskHudGroup.MiniMap, new string[1] { "transMiniMap" }),
		(EMainCityTaskHudGroup.SkillAndOperation, new string[14]
		{
			"transSkillControl", "trans_moduleTransformationSystemSkill", "trans_moduleMovementBlock", "transMovementBlock", "transMobileMaskBtnHorizontalLB", "transMobileBtnFixedLB", "transMobileBtnHorizontalLB", "transMobileBtnVerticalLB", "transQuickUse", "transMountRide",
			"transSwitchToWalk", "transQiBiWheel", "transScanning", "transScanningMobile"
		}),
		(EMainCityTaskHudGroup.TaskTracking, new string[7] { "transTaskHud", "transTask", "transNewTask", "transJourney", "transAchieve", "transWish", "transChallenge" }),
		(EMainCityTaskHudGroup.OtherMainUI, new string[50]
		{
			"transIndicator", "transScreenGuide", "transPlayerHp", "transBossHpList", "transBattleChainHud", "transBattleEffect", "transBattleDialog", "transBattleCombo", "transLeaveWall", "transBattleLimitTime",
			"transBattleEnergy", "transTutorial", "transStarHealing", "transDungeonCountDown", "transScreenBorderTransfer", "transMount", "transHero", "transHome", "transGeneral", "transChat",
			"transPetHideShow", "LeftBottomLayout", "transLayoutToggle", "transLeftPlayerHp", "transCollection", "transProductQuick", "transPetCatch", "transSocialRoulette", "transModuleQuickItemBarEntrance", "moduleRealTimePetCatch",
			"tranMythicalPet", "transRogue", "transAbbys", "module_multiEnter", "module_multihero", "module_multiDamage", "module_multiInEnter", "module_multiBack", "transMultiMainHero", "moduleMainPlayableTimer",
			"moduleMainPlayableCounter", "moduleMainPlayableChallengeStart", "moduleMainPlayableChallengeResult", "modulePlayablePopupText", "moduleBattleTextInfo", "moduleBossBuffBar", "module_cultTrial", "moduleMainPlayableSkipTip", "moduleMainPlayableCommonSettle", "moduleMainPlayableScoreboard"
		})
	};

	protected const string TRANS_PET_HIDE_SHOW_GAMEPAD = "transPetHideShowGamepad";

	protected const string MODULE_STAND_BY = "moduleStandby";

	protected const string TRANS_SCANNING_MOBILE = "transScanningMobile";

	protected const string MODULE_REAL_TIME_PET_CATCH = "moduleRealTimePetCatch";

	protected const string TRAN_MYTHICAL_PET = "tranMythicalPet";

	protected const string RECT_TASK_VIEWPORT = "rectTaskViewport";

	protected const string LAYOUT_ELEMENT_TASK_MODULE = "layoutElementTaskModule";

	protected const string VERTICAL_LAYOUT_GROUP_TASK_MODULE = "verticalLayoutGroupTaskModule";

	protected const string LAYOUT_CONTENT_VERTICAL = "layoutContentVertical";

	protected const string LAYOUT_MODULE_PRODUCT_QUICK = "layoutModuleProductQuick";

	protected const string TRANS_MOBILE_MASK_BTN_HORIZONTAL_LB = "transMobileMaskBtnHorizontalLB";

	protected const string TRANS_INDICATOR = "transIndicator";

	protected const string TRANS_CHALLENGE = "transChallenge";

	protected const string TRANS_SCREEN_GUIDE = "transScreenGuide";

	protected const string TRANS_SKILL_CONTROL = "transSkillControl";

	protected const string TRANS_PLAYER_HP = "transPlayerHp";

	protected const string TRANS_BOSS_HP_LIST = "transBossHpList";

	protected const string TRANS_BATTLE_CHAIN_HUD = "transBattleChainHud";

	protected const string TRANS_BATTLE_EFFECT = "transBattleEffect";

	protected const string TRANS_BATTLE_DIALOG = "transBattleDialog";

	protected const string TRANS_BATTLE_COMBO = "transBattleCombo";

	protected const string TRANS_LEAVE_WALL = "transLeaveWall";

	protected const string TRANS_BATTLE_LIMIT_TIME = "transBattleLimitTime";

	protected const string TRANS_BATTLE_ENERGY = "transBattleEnergy";

	protected const string TRANS_TUTORIAL = "transTutorial";

	protected const string TRANS_QUICK_USE = "transQuickUse";

	protected const string TRANS_STAR_HEALING = "transStarHealing";

	protected const string TRANS_DUNGEON_COUNT_DOWN = "transDungeonCountDown";

	protected const string TRANS_SCREEN_BORDER_TRANSFER = "transScreenBorderTransfer";

	protected const string TRANS_TASK = "transTask";

	protected const string TRANS_MOUNT = "transMount";

	protected const string TRANS_MOUNT_RIDE = "transMountRide";

	protected const string TRANS_HERO = "transHero";

	protected const string TRANS_HOME = "transHome";

	protected const string TRANS_MINI_MAP = "transMiniMap";

	protected const string TRANS_GENERAL = "transGeneral";

	protected const string TRANS_CHAT = "transChat";

	protected const string TRANS_PET_HIDE_SHOW = "transPetHideShow";

	protected const string LEFT_BOTTOM_LAYOUT_PC = "LeftBottomLayoutPc";

	protected const string LEFT_BOTTOM_LAYOUT_MOBILE = "LeftBottomLayoutMobile";

	protected const string LEFT_BOTTOM_LAYOUT = "LeftBottomLayout";

	protected const string LEFT_BOTTOM_LAYOUT_FOLDER = "LeftBottomLayoutFolder";

	protected const string TRANS_LAYOUT_TOGGLE = "transLayoutToggle";

	protected const string TRANS_LAYOUT_CONTROL = "transLayoutControl";

	protected const string MODULE_MOUNT = "module_mount";

	protected const string MODULE_PET_HIDE_SHOW = "modulePetHideShow";

	protected const string TRANS_MODULE_TRANSFORMATION_SYSTEM_SKILL = "trans_moduleTransformationSystemSkill";

	protected const string TRANS_MODULE_MOVEMENT_BLOCK = "trans_moduleMovementBlock";

	protected const string TRANS_SCANNING = "transScanning";

	protected const string TRANS_MOVEMENT_BLOCK = "transMovementBlock";

	protected const string TRANS_ACHIEVE = "transAchieve";

	protected const string TRANS_ROGUE = "transRogue";

	protected const string TRANS_ABBYS = "transAbbys";

	protected const string MODULE_MULTI_ENTER = "module_multiEnter";

	protected const string MODULE_MULTIHERO = "module_multihero";

	protected const string MODULE_MULTI_DAMAGE = "module_multiDamage";

	protected const string TRANS_SOCIAL_ROULETTE = "transSocialRoulette";

	protected const string MODULE_MULTI_IN_ENTER = "module_multiInEnter";

	protected const string MODULE_MULTI_BACK = "module_multiBack";

	protected const string TRANS_LEFT_PLAYER_HP = "transLeftPlayerHp";

	protected const string TRANS_COLLECTION = "transCollection";

	protected const string TRANS_PRODUCT_QUICK = "transProductQuick";

	protected const string TRANS_MOBILE_BTN_FIXED_LB = "transMobileBtnFixedLB";

	protected const string TRANS_MOBILE_BTN_HORIZONTAL_LB = "transMobileBtnHorizontalLB";

	protected const string TRANS_MOBILE_BTN_VERTICAL_LB = "transMobileBtnVerticalLB";

	protected const string TRANS_PET_CATCH = "transPetCatch";

	protected const string TRANS_QI_BI_WHEEL = "transQiBiWheel";

	protected const string TRANS_WISH = "transWish";

	protected const string TRANS_TASK_HUD = "transTaskHud";

	protected const string TRANS_NEW_TASK = "transNewTask";

	protected const string TRANS_SWITCH_TO_WALK = "transSwitchToWalk";

	protected const string MODULE_MOUNT_SATIETY = "module_mountSatiety";

	protected const string TRANS_MULTI_MAIN_HERO = "transMultiMainHero";

	protected const string TRANS_MODULE_QUICK_ITEM_BAR_ENTRANCE = "transModuleQuickItemBarEntrance";

	protected const string MODULE_BATTLE_TEXT_INFO = "moduleBattleTextInfo";

	protected const string MODULE_BOSS_BUFF_BAR = "moduleBossBuffBar";

	protected const string MODULE_CULT_TRIAL = "module_cultTrial";

	protected const string TRANS_JOURNEY = "transJourney";

	protected const string TRANS_MOUNT_EDIT_MOBILE = "transMountEditMobile";

	protected const string ANIM_TOGGLE = "animToggle";

	protected const string MAIN_CANVAS_GROUP = "mainCanvasGroup";

	protected RectTransform m_transPetHideShowGamepad;

	protected RectTransform m_moduleStandby;

	protected RectTransform m_transScanningMobile;

	protected RectTransform m_moduleRealTimePetCatch;

	protected RectTransform m_tranMythicalPet;

	protected RectTransform m_rectTaskViewport;

	protected LayoutElement m_layoutElementTaskModule;

	protected VerticalLayoutGroup m_verticalLayoutGroupTaskModule;

	private ScrollRect m_taskHudScrollRect;

	private VerticalLayoutGroup m_taskHudViewportLayout;

	private RectMask2D m_taskHudViewportMask;

	private bool m_taskHudLayoutDirty;

	protected VerticalLayoutGroup m_layoutContentVertical;

	protected HorizontalLayoutGroup m_layoutModuleProductQuick;

	protected RectTransform m_transMobileMaskBtnHorizontalLB;

	protected RectTransform m_transIndicator;

	protected RectTransform m_transChallenge;

	protected RectTransform m_transScreenGuide;

	protected RectTransform m_transSkillControl;

	protected RectTransform m_transPlayerHp;

	protected RectTransform m_transBossHpList;

	protected RectTransform m_transBattleEffect;

	protected RectTransform m_transBattleDialog;

	protected RectTransform m_transBattleCombo;

	protected RectTransform m_transLeaveWall;

	protected RectTransform m_transBattleLimitTime;

	protected RectTransform m_transBattleEnergy;

	protected RectTransform m_transTutorial;

	protected RectTransform m_transQuickUse;

	protected RectTransform m_transStarHealing;

	protected RectTransform m_transDungeonCountDown;

	protected RectTransform m_transScreenBorderTransfer;

	protected RectTransform m_transTask;

	protected RectTransform m_transMount;

	protected RectTransform m_transMountRide;

	protected RectTransform m_transHero;

	protected RectTransform m_transHome;

	protected RectTransform m_transMiniMap;

	protected RectTransform m_transGeneral;

	protected RectTransform m_transChat;

	protected RectTransform m_transPetHideShow;

	protected RectTransform m_leftBottomLayoutPc;

	protected RectTransform m_leftBottomLayoutMobile;

	protected RectTransform m_leftBottomLayout;

	protected RectTransform m_leftBottomLayoutFolder;

	protected RectTransform m_transLayoutToggle;

	protected RectTransform m_transLayoutControl;

	protected RectTransform m_moduleMount;

	protected RectTransform m_modulePetHideShow;

	protected RectTransform m_transModuleTransformationSystemSkill;

	protected RectTransform m_transModuleMovementBlock;

	protected RectTransform m_transScanning;

	protected RectTransform m_transMovementBlock;

	protected RectTransform m_transAchieve;

	protected RectTransform m_transRogue;

	protected RectTransform m_transAbbys;

	protected RectTransform m_moduleMultiEnter;

	protected RectTransform m_moduleMultihero;

	protected RectTransform m_moduleMultiDamage;

	protected RectTransform m_transSocialRoulette;

	protected RectTransform m_moduleMultiInEnter;

	protected RectTransform m_moduleMultiBack;

	protected RectTransform m_transLeftPlayerHp;

	protected RectTransform m_transCollection;

	protected RectTransform m_transProductQuick;

	protected RectTransform m_transMobileBtnFixedLB;

	protected RectTransform m_transMobileBtnHorizontalLB;

	protected RectTransform m_transMobileBtnVerticalLB;

	protected RectTransform m_transPetCatch;

	protected RectTransform m_transQiBiWheel;

	protected RectTransform m_transWish;

	protected RectTransform m_transTaskHud;

	protected RectTransform m_transNewTask;

	protected RectTransform m_transSwitchToWalk;

	protected RectTransform m_moduleMountSatiety;

	protected RectTransform m_transMultiMainHero;

	protected RectTransform m_transModuleQuickItemBarEntrance;

	protected RectTransform m_moduleBattleTextInfo;

	protected RectTransform m_moduleBossBuffBar;

	protected RectTransform m_moduleCultTrial;

	protected RectTransform m_transJourney;

	protected RectTransform m_transMountEditMobile;

	protected Animation m_animToggle;

	protected CanvasGroup m_mainCanvasGroup;

	private readonly Queue<VarList> m_pendingModuleTaskUIEvents = new Queue<VarList>();

	private readonly Queue<VarList> m_pendingDungeonTaskUIEvents = new Queue<VarList>();

	private readonly HashSet<string> m_MultiStatePageSet = new HashSet<string> { "pageMainCity", "pageEntrustChallenge", "pageEntrustTaskEntrance" };

	public static string[] s_hideList = new string[7] { "transPetSkill", "transStarHealing", "transHero", "transSkillControl", "transQuickUse", "transMountRide", "transCollection" };

	private static List<string> s_hideListAfterTaskFocus = new List<string>
	{
		"transLayoutControl", "transSkillControl", "transPlayerHp", "transGeneral", "transHero", "transLeftPlayerHp", "transModuleQuickItemBarEntrance", "transPetSkill", "transStarHealing", "transQuickUse",
		"transMountRide", "transCollection", "transPetHideShowGamepad", "transPetHideShow"
	};

	private MainCityTaskUIControl m_TaskUIControl = new MainCityTaskUIControl();

	private ModuleLeftBottomFolder m_Folder;

	private bool m_leftBottomLayoutDirty = true;

	private bool isInStory;

	private bool m_isInPetCatch;

	private HideReason m_productQuickHideReasons;

	private int m_savedState = 4095;

	private static readonly string[] s_extremelyHighBossHpPrefabPaths = new string[4] { "UI/Pages/BattlePage/moduleBossHpList.prefab", "UI/Pages/BattlePage/moduleOne.prefab", "UI/Pages/BattlePage/moduleTwo.prefab", "UI/Pages/BattlePage/moduleThree.prefab" };

	private readonly List<AssetOperation> m_extremelyHighPreloadOps = new List<AssetOperation>(4);

	private const int CHAT_SYSTEM_ID = 18;

	private List<string> blackListQuickRoulettePages = new List<string> { "PageCountCloud" };

	private bool haveCanTriggerPuzzle;

	private bool m_isPuzzleShortcutPageShowed;

	internal void ApplyTaskHudVisibility(EMainCityTaskHudGroup hiddenGroups)
	{
		if (m_taskHudLastHiddenGroups != hiddenGroups)
		{
			m_taskHudLastHiddenGroups = hiddenGroups;
			(EMainCityTaskHudGroup, string[])[] array = s_taskHudTargets;
			for (int i = 0; i < array.Length; i++)
			{
				var (eMainCityTaskHudGroup, targetNames) = array[i];
				ApplyTaskHudVisibility(targetNames, (hiddenGroups & eMainCityTaskHudGroup) != 0);
			}
		}
	}

	private void ApplyTaskHudVisibility(IEnumerable<string> targetNames, bool hidden)
	{
		foreach (string targetName in targetNames)
		{
			RectTransform component = bind.GetComponent<RectTransform>(targetName);
			if (component == null)
			{
				continue;
			}
			MainCityTaskHudVisibilityGate mainCityTaskHudVisibilityGate = component.GetComponent<MainCityTaskHudVisibilityGate>();
			if (mainCityTaskHudVisibilityGate == null)
			{
				if (!hidden)
				{
					continue;
				}
				mainCityTaskHudVisibilityGate = component.gameObject.AddComponent<MainCityTaskHudVisibilityGate>();
			}
			mainCityTaskHudVisibilityGate.SetHidden(hidden);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_transPetHideShowGamepad = bind.GetComponent<RectTransform>("transPetHideShowGamepad");
		m_moduleStandby = bind.GetComponent<RectTransform>("moduleStandby");
		m_transScanningMobile = bind.GetComponent<RectTransform>("transScanningMobile");
		m_moduleRealTimePetCatch = bind.GetComponent<RectTransform>("moduleRealTimePetCatch");
		m_tranMythicalPet = bind.GetComponent<RectTransform>("tranMythicalPet");
		m_rectTaskViewport = bind.GetComponent<RectTransform>("rectTaskViewport");
		m_layoutElementTaskModule = bind.GetComponent<LayoutElement>("layoutElementTaskModule");
		m_verticalLayoutGroupTaskModule = bind.GetComponent<VerticalLayoutGroup>("verticalLayoutGroupTaskModule");
		if (m_verticalLayoutGroupTaskModule != null)
		{
			m_taskHudScrollRect = m_verticalLayoutGroupTaskModule.GetComponent<ScrollRect>();
		}
		if (m_rectTaskViewport != null)
		{
			m_taskHudViewportLayout = m_rectTaskViewport.GetComponent<VerticalLayoutGroup>();
			m_taskHudViewportMask = m_rectTaskViewport.GetComponent<RectMask2D>();
		}
		m_taskHudLayoutDirty = true;
		m_layoutContentVertical = bind.GetComponent<VerticalLayoutGroup>("layoutContentVertical");
		m_layoutModuleProductQuick = bind.GetComponent<HorizontalLayoutGroup>("layoutModuleProductQuick");
		m_transMobileMaskBtnHorizontalLB = bind.GetComponent<RectTransform>("transMobileMaskBtnHorizontalLB");
		m_transIndicator = bind.GetComponent<RectTransform>("transIndicator");
		m_transChallenge = bind.GetComponent<RectTransform>("transChallenge");
		m_transScreenGuide = bind.GetComponent<RectTransform>("transScreenGuide");
		m_transSkillControl = bind.GetComponent<RectTransform>("transSkillControl");
		m_transPlayerHp = bind.GetComponent<RectTransform>("transPlayerHp");
		m_transBossHpList = bind.GetComponent<RectTransform>("transBossHpList");
		m_transBattleEffect = bind.GetComponent<RectTransform>("transBattleEffect");
		m_transBattleDialog = bind.GetComponent<RectTransform>("transBattleDialog");
		m_transBattleCombo = bind.GetComponent<RectTransform>("transBattleCombo");
		m_transLeaveWall = bind.GetComponent<RectTransform>("transLeaveWall");
		m_transBattleLimitTime = bind.GetComponent<RectTransform>("transBattleLimitTime");
		m_transBattleEnergy = bind.GetComponent<RectTransform>("transBattleEnergy");
		m_transTutorial = bind.GetComponent<RectTransform>("transTutorial");
		m_transQuickUse = bind.GetComponent<RectTransform>("transQuickUse");
		m_transStarHealing = bind.GetComponent<RectTransform>("transStarHealing");
		m_transDungeonCountDown = bind.GetComponent<RectTransform>("transDungeonCountDown");
		m_transScreenBorderTransfer = bind.GetComponent<RectTransform>("transScreenBorderTransfer");
		m_transTask = bind.GetComponent<RectTransform>("transTask");
		m_transMount = bind.GetComponent<RectTransform>("transMount");
		m_transMountRide = bind.GetComponent<RectTransform>("transMountRide");
		m_transHero = bind.GetComponent<RectTransform>("transHero");
		m_transHome = bind.GetComponent<RectTransform>("transHome");
		m_transMiniMap = bind.GetComponent<RectTransform>("transMiniMap");
		m_transGeneral = bind.GetComponent<RectTransform>("transGeneral");
		m_transChat = bind.GetComponent<RectTransform>("transChat");
		m_transPetHideShow = bind.GetComponent<RectTransform>("transPetHideShow");
		m_leftBottomLayoutPc = bind.GetComponent<RectTransform>("LeftBottomLayoutPc");
		m_leftBottomLayoutMobile = bind.GetComponent<RectTransform>("LeftBottomLayoutMobile");
		m_leftBottomLayout = bind.GetComponent<RectTransform>("LeftBottomLayout");
		m_leftBottomLayoutFolder = bind.GetComponent<RectTransform>("LeftBottomLayoutFolder");
		m_transLayoutToggle = bind.GetComponent<RectTransform>("transLayoutToggle");
		m_transLayoutControl = bind.GetComponent<RectTransform>("transLayoutControl");
		m_moduleMount = bind.GetComponent<RectTransform>("module_mount");
		m_modulePetHideShow = bind.GetComponent<RectTransform>("modulePetHideShow");
		m_transModuleTransformationSystemSkill = bind.GetComponent<RectTransform>("trans_moduleTransformationSystemSkill");
		m_transModuleMovementBlock = bind.GetComponent<RectTransform>("trans_moduleMovementBlock");
		m_transScanning = bind.GetComponent<RectTransform>("transScanning");
		m_transMovementBlock = bind.GetComponent<RectTransform>("transMovementBlock");
		m_transAchieve = bind.GetComponent<RectTransform>("transAchieve");
		m_transRogue = bind.GetComponent<RectTransform>("transRogue");
		m_transAbbys = bind.GetComponent<RectTransform>("transAbbys");
		m_moduleMultiEnter = bind.GetComponent<RectTransform>("module_multiEnter");
		m_moduleMultihero = bind.GetComponent<RectTransform>("module_multihero");
		m_moduleMultiDamage = bind.GetComponent<RectTransform>("module_multiDamage");
		m_transSocialRoulette = bind.GetComponent<RectTransform>("transSocialRoulette");
		m_moduleMultiInEnter = bind.GetComponent<RectTransform>("module_multiInEnter");
		m_moduleMultiBack = bind.GetComponent<RectTransform>("module_multiBack");
		m_transLeftPlayerHp = bind.GetComponent<RectTransform>("transLeftPlayerHp");
		m_transCollection = bind.GetComponent<RectTransform>("transCollection");
		m_transProductQuick = bind.GetComponent<RectTransform>("transProductQuick");
		m_transMobileBtnFixedLB = bind.GetComponent<RectTransform>("transMobileBtnFixedLB");
		m_transMobileBtnHorizontalLB = bind.GetComponent<RectTransform>("transMobileBtnHorizontalLB");
		m_transMobileBtnVerticalLB = bind.GetComponent<RectTransform>("transMobileBtnVerticalLB");
		m_transPetCatch = bind.GetComponent<RectTransform>("transPetCatch");
		m_transQiBiWheel = bind.GetComponent<RectTransform>("transQiBiWheel");
		m_transWish = bind.GetComponent<RectTransform>("transWish");
		m_transTaskHud = bind.GetComponent<RectTransform>("transTaskHud");
		m_transNewTask = bind.GetComponent<RectTransform>("transNewTask");
		m_transSwitchToWalk = bind.GetComponent<RectTransform>("transSwitchToWalk");
		m_moduleMountSatiety = bind.GetComponent<RectTransform>("module_mountSatiety");
		m_transMultiMainHero = bind.GetComponent<RectTransform>("transMultiMainHero");
		m_transModuleQuickItemBarEntrance = bind.GetComponent<RectTransform>("transModuleQuickItemBarEntrance");
		m_moduleBattleTextInfo = bind.GetComponent<RectTransform>("moduleBattleTextInfo");
		m_moduleBossBuffBar = bind.GetComponent<RectTransform>("moduleBossBuffBar");
		m_moduleCultTrial = bind.GetComponent<RectTransform>("module_cultTrial");
		m_transJourney = bind.GetComponent<RectTransform>("transJourney");
		m_transMountEditMobile = bind.GetComponent<RectTransform>("transMountEditMobile");
		m_animToggle = bind.GetComponent<Animation>("animToggle");
		m_mainCanvasGroup = bind.GetComponent<CanvasGroup>("mainCanvasGroup");
	}

	public override void Created()
	{
		InitExtremelyHighFeatures();
		m_TaskUIControl.Regist();
		AzurWorld.RedDotMgr.RegistRedDot("Mail", null, StoreManager.GetStore<MailStore>().CheckShowMail, isRefresh: true, 15);
		m_Folder = AddModule<ModuleLeftBottomFolder, GameObject>(this, bind.GetComponent<RectTransform>("transLayoutControl").gameObject);
	}

	public override void Destroy()
	{
		ReleaseExtremelyHighFeatures();
		base.Destroy();
		m_TaskUIControl.UnRegist();
	}

	public void OnEsc()
	{
	}

	public void OnUpdate(float deltaTime)
	{
		if (moduleCtrl != null)
		{
			if (moduleCtrl.Update())
			{
				RequestTaskHudLayout();
				if (isShowed)
				{
					OnRefreshPageMainLeftBottomLayout();
				}
				else
				{
					m_leftBottomLayoutDirty = true;
				}
			}
			if (m_pendingModuleTaskUIEvents.Count > 0)
			{
				DispatchPendingPlayableChallengeTaskUIEvents(m_pendingModuleTaskUIEvents, isDungeon: false);
			}
			if (m_pendingDungeonTaskUIEvents.Count > 0)
			{
				DispatchPendingPlayableChallengeTaskUIEvents(m_pendingDungeonTaskUIEvents, isDungeon: true);
			}
		}
		if (isShowed && m_taskHudLayoutDirty)
		{
			RebuildPageLeftTaskHudLayout();
		}
		if (isShowed)
		{
			m_Folder?.UpdateFolderSize();
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterModule();
		RegisterListeners();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_TaskUIControl.Init(RefreshTaskUI);
		InitHUD();
		InitContenVerticalView();
		RefreshGamepadShortcuts();
		SetProductQuickHidden(HideReason.Gamepad, InputManager.IsEnableGamePad);
		UpdateModulePetHideShowParent();
		if (options is PageMainCityOptions { delayOpen: not false })
		{
			SwitchState(EPlayerFightState.None, isForceSync: false, keepPlayableUIState: true);
		}
	}

	private void RegisterModule()
	{
		InitSubModules();
		moduleCtrl.Init();
		moduleCtrl.isDestroyImm = true;
		moduleCtrl.InitSubModules(0);
		if (!Macro.DontCreateMainUI)
		{
			moduleCtrl.AddSubModule(36863, "moduleSocialRoulette", bind.GetComponent<RectTransform>("transSocialRoulette"), typeof(ModuleSocialRoulette));
			moduleCtrl.AddSubModule(1083, "moduleMiniMap", bind.GetComponent<RectTransform>("transMiniMap"), typeof(ModuleMainMiniMap), null, new ModuleMiniMapUnlock());
			moduleCtrl.AddSubModule(575, "moduleMainCityBtnFunc", bind.GetComponent<RectTransform>("transGeneral"), typeof(ModuleMainCityBtnFunc));
			moduleCtrl.AddSubModule(2, "moduleMainCityHome", bind.GetComponent<RectTransform>("transHome"), typeof(ModuleMainCityHome));
			moduleCtrl.AddSubModule(32, "moduleHomeDorm", bind.GetComponent<RectTransform>("transHome"), typeof(ModuleHomeDorm));
			moduleCtrl.AddSubModule(2909, "moduleHero", bind.GetComponent<RectTransform>("transHero"), typeof(ModuleHero));
			moduleCtrl.AddSubModule(539, "moduleTask", bind.GetComponent<RectTransform>("transTask"), typeof(ModuleTask), null, new ModuleNormalTaskHudUnlock());
			moduleCtrl.AddSubModule(539, "dungeonTask", bind.GetComponent<RectTransform>("transTask"), typeof(DungeonTask), null, new ModuleDungeonTaskHudUnlock());
			moduleCtrl.AddSubModule(539, "moduleNewTask", bind.GetComponent<RectTransform>("transNewTask"), typeof(ModuleNewTask));
			moduleCtrl.AddSubModule(539, "moduleJourney", bind.GetComponent<RectTransform>("transJourney"), typeof(ModuleJourney));
			moduleCtrl.AddSubModule(3965, "moduleMount", bind.GetComponent<RectTransform>("transMount"), typeof(ModuleMount), null, new ModuleMountUnlock());
			moduleCtrl.AddSubModule(36863, "moduleSocialMobile", bind.GetComponent<RectTransform>("LeftBottomLayoutFolder"), typeof(ModuleSocialMobile), null, new ModuleSocialMobileUnlock());
			if (VersionCheckHelper.IsInLineReviewState())
			{
				moduleCtrl.AddSubModule(165725, "moduleMountRideMobile", bind.GetComponent<RectTransform>("transMountRide"), typeof(ModuleMountRideBtnMobile), null, new MobileBossBattleUnlock("moduleMountRideMobile"));
			}
			else
			{
				moduleCtrl.AddSubModule(1885, "moduleMountRideMobile", bind.GetComponent<RectTransform>("transMountRide"), typeof(ModuleMountRideBtnMobile), null, new MobileBossBattleUnlock("moduleMountRideMobile"));
			}
			moduleCtrl.AddSubModule(4095, "moduleQiboWheel", bind.GetComponent<RectTransform>("transQiBiWheel"), typeof(ModuleQiBiWheel));
			moduleCtrl.AddSubModule(131611, "moduleManyKiboAppear", bind.GetComponent<RectTransform>("moduleManyKiboAppear"), typeof(ModuleManyKiboAppear));
			moduleCtrl.AddSubModule(134111, "moduleScreenGuide", bind.GetComponent<RectTransform>("transScreenGuide"), typeof(ModuleScreenGuide));
			moduleCtrl.AddSubModule(4095, "moduleDungeonCountdown", bind.GetComponent<RectTransform>("transDungeonCountDown"), typeof(ModuleDungeonCountdown), null, new ModuleDungeonCountdownUnlock());
			moduleCtrl.AddSubModule(3967, "moduleTutorial", bind.GetComponent<RectTransform>("transTutorial"), typeof(ModuleTutorial), null, new ModuleTutorialUnlock());
			moduleCtrl.AddSubModule(32768, "moduleBattleLimitTime", bind.GetComponent<RectTransform>("transBattleLimitTime"), typeof(ModuleBattleLimitTime));
			moduleCtrl.AddSubModule(32768, "moduleLeaveWall", bind.GetComponent<RectTransform>("transLeaveWall"), typeof(ModuleLeaveWall));
			if (AppConfigManager.IsPcPlatformForUI)
			{
				moduleCtrl.AddSubModule(32768, "moduleBattleCombo", bind.GetComponent<RectTransform>("transBattleCombo"), typeof(ModuleBattleCombo));
			}
			else
			{
				moduleCtrl.AddSubModule(32768, "moduleBattleComboMobile", bind.GetComponent<RectTransform>("transBattleCombo"), typeof(ModuleBattleComboMobile));
			}
			moduleCtrl.AddSubModule(4095, "moduleBattleTextInfo", bind.GetComponent<RectTransform>("moduleBattleTextInfo"), typeof(ModuleBattleTextInfo));
			moduleCtrl.AddSubModule(4095, "moduleBattleDialog", bind.GetComponent<RectTransform>("transBattleDialog"), typeof(ModuleBattleDialog));
			moduleCtrl.AddSubModule(4095, "moduleStandby", m_moduleStandby, typeof(ModuleStandBy));
			moduleCtrl.AddSubModule(36863, "moduleBattleEffect", bind.GetComponent<RectTransform>("transBattleEffect"), typeof(ModuleBattleEffect));
			moduleCtrl.AddSubModule(32768, "moduleBossHpList", bind.GetComponent<RectTransform>("transBossHpList"), typeof(ModuleBossHpList));
			moduleCtrl.AddSubModule(32768, "moduleBossBuffBar", bind.GetComponent<RectTransform>("moduleBossBuffBar"), typeof(ModuleBossBuffBar));
			moduleCtrl.AddSubModule(128, "moduleBattleChainHud", bind.GetComponent<RectTransform>("transBattleChainHud"), typeof(ModuleBattleChainHud));
			moduleCtrl.AddSubModule(128, "moduleBattleChain2PHud", bind.GetComponent<RectTransform>("transformChain2PHud"), typeof(ModuleBattleChain2PHud));
			moduleCtrl.AddSubModule(128, "moduleBattleChainLeft", bind.GetComponent<RectTransform>("transBattleChainLeft"), typeof(ModuleBattleChainLeft));
			moduleCtrl.AddSubModule(134109, "modulePlayerHp", bind.GetComponent<RectTransform>("transPlayerHp"), typeof(ModulePlayerHp));
			moduleCtrl.AddSubModule(36863, "moduleBattleControl", bind.GetComponent<RectTransform>("transSkillControl"), typeof(ModuleBattleControl));
			moduleCtrl.AddSubModule(4095, "modulePetHideShow", bind.GetComponent<RectTransform>("transPetHideShow"), typeof(ModulePetHideShow));
			moduleCtrl.AddSubModule(4095, "moduleTransformationSystemSkill", bind.GetComponent<RectTransform>("trans_moduleTransformationSystemSkill"), typeof(ModuleTransformationSystemSkill), null, new ModuleTransformationSystemSkillUnlock());
			moduleCtrl.AddSubModule(601, "moduleScanning", AppConfigManager.IsMobilePlatformForUI ? m_transScanningMobile : m_transScanning, typeof(ModuleScanning), null, new ModuleScanningUnlock());
			moduleCtrl.AddSubModule(3967, "moduleCollection", bind.GetComponent<RectTransform>("transCollection"), typeof(ModuleCollection), null, new MobileBossBattleUnlock("moduleCollection"));
			moduleCtrl.AddSubModule(3, "moduleProductQuick", bind.GetComponent<RectTransform>("transProductQuick"), typeof(ModuleProductQuick), null, new ModuleProductQuickUnlock());
			moduleCtrl.AddSubModule(1791, "moduleMainCityChat", bind.GetComponent<RectTransform>("transChat"), typeof(ModuleMainCityChat), null, new ModuleMainCityChatUnlock());
			moduleCtrl.AddSubModule(135167, "moduleMovementBlockNew", bind.GetComponent<RectTransform>("transMovementBlock"), typeof(ModuleMovementBlockNew), null, new ModuleMovementBlockNewUnlock());
			moduleCtrl.AddSubModule(131072, "moduleRealTimePetCatch", bind.GetComponent<RectTransform>("moduleRealTimePetCatch"), typeof(ModuleRealTimePetCatch));
			moduleCtrl.AddSubModule(32768, "moduleIndicator", bind.GetComponent<RectTransform>("transIndicator"), typeof(ModuleIndicator));
			moduleCtrl.AddSubModule(135167, "moduleBossAreaEnter", bind.GetComponent<RectTransform>("transBattleLimitTime"), typeof(ModuleBossAreaEnter), null, new ModuleBossAreaEnterUnlock());
			moduleCtrl.AddSubModule(3, "moduleAchieve", bind.GetComponent<RectTransform>("transAchieve"), typeof(ModuleAchieve), null, new ModuleAchieveUnlock());
			moduleCtrl.AddSubModule(64, "moduleMainRogue", bind.GetComponent<RectTransform>("transRogue"), typeof(ModuleMainRogue));
			moduleCtrl.AddSubModule(256, "moduleMainAbbys", bind.GetComponent<RectTransform>("transAbbys"), typeof(ModuleMainAbbys));
			moduleCtrl.AddSubModule(128, "ModuleMainCityTeam", bind.GetComponent<RectTransform>("module_multihero"), typeof(ModuleMainCityTeam));
			moduleCtrl.AddSubModule(128, "moduleHero", bind.GetComponent<RectTransform>("transMultiMainHero"), typeof(ModuleHero));
			moduleCtrl.AddSubModule(128, "ModuleMultiMainEnter", bind.GetComponent<RectTransform>("module_multiEnter"), typeof(ModuleMultiMainEnter), null, new ModuleMultiMainEnterUnlock());
			moduleCtrl.AddSubModule(128, "ModuleMultiMainEnter", bind.GetComponent<RectTransform>("module_multiInEnter"), typeof(ModuleMultiMainEnter));
			moduleCtrl.AddSubModule(132, "ModuleMultiBack", bind.GetComponent<RectTransform>("module_multiBack"), typeof(ModuleMultiBack));
			moduleCtrl.AddSubModule(128, "ModuleMultiDamageStatistics", bind.GetComponent<RectTransform>("module_multiDamage"), typeof(ModuleMultiDamageStatistics));
			moduleCtrl.AddSubModule(3, "moduleWishTrace", bind.GetComponent<RectTransform>("transWish"), typeof(ModuleWishTrace));
			moduleCtrl.AddSubModule(1, "moduleQuickItemBarEntrance", bind.GetComponent<RectTransform>("transModuleQuickItemBarEntrance"), typeof(ModuleQuickItemBarEntrance));
			moduleCtrl.AddSubModule(1, "moduleQuickItemBar", bind.GetComponent<RectTransform>("transModuleQuickItemBarEntrance"), typeof(ModuleQuickItemBar));
			moduleCtrl.AddSubModule(135167, "ModuleMountStamina", bind.GetComponent<RectTransform>("module_mountSatiety"), typeof(ModuleMountStamina));
			moduleCtrl.AddSubModule(1, "moduleMainMultiPlayerCity", bind.GetComponent<RectTransform>("transGeneral"), typeof(ModuleMainMultiPlayerCity), null, new ModuleMainMultiPlayerCityUnlock());
			RefreshMountModule();
		}
	}

	public RectTransform GetBindComponent(string name)
	{
		return bind.GetComponent<RectTransform>(name);
	}

	private void SwitchState(EPlayerFightState fightState = EPlayerFightState.None, bool isForceSync = false, bool keepPlayableUIState = false)
	{
		EWorldType worldType = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(AzurWorld.Instance.CurWorldId).WorldType;
		PlayModuleEnum playModuleEnum = PlayModuleEnum.None;
		switch (worldType)
		{
		case EWorldType.Home:
			playModuleEnum = PlayModuleEnum.HomeScene;
			break;
		case EWorldType.HomeBase:
			playModuleEnum = PlayModuleEnum.HomeScene;
			break;
		case EWorldType.HomeDorm:
			playModuleEnum = PlayModuleEnum.DormScene;
			break;
		case EWorldType.HomeStory:
			playModuleEnum = PlayModuleEnum.HomeStoryScene;
			break;
		case EWorldType.World:
			playModuleEnum = PlayModuleEnum.BigWorld | PlayModuleEnum.Meeting;
			break;
		case EWorldType.WhiteBox:
			playModuleEnum = PlayModuleEnum.BigWorld | PlayModuleEnum.Meeting;
			break;
		case EWorldType.Prologue:
			playModuleEnum = PlayModuleEnum.BigWorld | PlayModuleEnum.Meeting;
			break;
		case EWorldType.MultipleWorld:
			playModuleEnum = PlayModuleEnum.BigWorld | PlayModuleEnum.Meeting;
			break;
		case EWorldType.Photo:
			playModuleEnum = PlayModuleEnum.BigWorld | PlayModuleEnum.Meeting;
			break;
		case EWorldType.Dungeon:
			playModuleEnum = PlayModuleEnum.Dungeon;
			break;
		case EWorldType.MultiDungeon:
			playModuleEnum = PlayModuleEnum.MultiDungeon;
			break;
		case EWorldType.Interim:
			playModuleEnum = PlayModuleEnum.Interim;
			break;
		case EWorldType.Rogue:
			playModuleEnum = PlayModuleEnum.Rogue;
			break;
		case EWorldType.Abyss:
			playModuleEnum = PlayModuleEnum.Abbys;
			break;
		case EWorldType.TaskDungeon:
			playModuleEnum = PlayModuleEnum.Dungeon;
			break;
		case EWorldType.CulTrial:
			playModuleEnum = PlayModuleEnum.CultTrial;
			break;
		default:
			playModuleEnum = PlayModuleEnum.BigWorld | PlayModuleEnum.Meeting;
			MJLog.LogError("(请联系liubin添加玩法枚举) 主界面在不知道什么module下打开了 module = {0}", worldType);
			EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiTeamCityShow);
			break;
		}
		if ((fightState != EPlayerFightState.None) ? (fightState == EPlayerFightState.Fighting || (fightState == EPlayerFightState.Idle && !BattleManager.IsInKiBoBattle() && BattleManager.IsInBattle(EntityManager.MainPlayer))) : (BattleManager.IsInBattle(EntityManager.MainPlayer) || LuaShitManager.BattleDataManager.DoFunc<bool>("checkPlayerBattle")))
		{
			playModuleEnum |= PlayModuleEnum.Battle;
		}
		if ((worldType == EWorldType.Dungeon || worldType == EWorldType.TaskDungeon) && AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene())
		{
			playModuleEnum |= PlayModuleEnum.DungeonTask;
		}
		if (keepPlayableUIState && (moduleCtrl.curState & 0x10000) != 0)
		{
			playModuleEnum |= PlayModuleEnum.Playable;
		}
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null && realTimePetCatchInstance.IsActive)
		{
			bool flag = (m_savedState & 0x8000) != 0;
			bool flag2 = (playModuleEnum & PlayModuleEnum.Battle) != 0;
			if (flag2 && !flag)
			{
				moduleCtrl.OpenSubModulesByIndex(163840);
				moduleCtrl.CloseSubModule("moduleBattleControl");
			}
			else if (!flag2 & flag)
			{
				moduleCtrl.OpenSubModulesByIndex(131072);
			}
			m_savedState = (int)playModuleEnum;
		}
		else
		{
			moduleCtrl.OpenSubModulesByIndex((int)playModuleEnum, null, isForceSync);
			OnControlSchemeChange(null);
		}
	}

	private void SwitchPlayableUIState(bool isOpen)
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		if (realTimePetCatchInstance != null && realTimePetCatchInstance.IsActive)
		{
			if (isOpen)
			{
				m_savedState |= 65536;
			}
			else
			{
				m_savedState &= -65537;
			}
			return;
		}
		int curState = moduleCtrl.curState;
		if ((curState & 0x10000) != 0 != isOpen)
		{
			curState = ((!isOpen) ? (curState & -65537) : (curState | 0x10000));
			moduleCtrl.OpenSubModulesByIndex(curState);
			UISubModule subModule = moduleCtrl.GetSubModule("moduleMainCityBtnFunc");
			subModule?.obj.TrySetActive(!isOpen);
			if (!isOpen)
			{
				subModule?.script?.StopAnimation("anim_modulemaincitybtnfunc_in");
				subModule?.script?.PlayAnimation("anim_modulemaincitybtnfunc_in");
			}
		}
	}

	public void EnterPetCatchAimState()
	{
		m_savedState = moduleCtrl.curState;
		m_isInPetCatch = true;
		UpdatePuzzleState();
		moduleCtrl.isDestroyImm = false;
		int num = 131072;
		if ((m_savedState & 0x8000) != 0)
		{
			num |= 0x8000;
		}
		overrideInputMap = EInputMapType.RealTimePetCatch;
		InputManager.SetInputmap(EInputMapType.RealTimePetCatch, enableUI: true);
		moduleCtrl.OpenSubModulesByIndex(num);
		moduleCtrl.CloseSubModule("moduleBattleControl");
		if (AppConfigManager.IsPcPlatformForUI)
		{
			ShortcutGuidePcManager.ShowSingleShortcut(31, isAdd: true, isGray: false);
			RefreshLeaveShortcut(isActive: true);
			if (!InputManager.IsEnableGamePad)
			{
				ShortcutGuidePcManager.ShowSingleShortcut(50, isAdd: true, isGray: false);
			}
		}
		ShortcutGuidePcManager.ShowSingleShortcut(205, isAdd: false, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(210, isAdd: false, isGray: false);
		UpdatePuzzleState();
	}

	public void ExitPetCatchAimState()
	{
		m_isInPetCatch = false;
		ShortcutGuidePcManager.ShowSingleShortcut(205, IsQuickRouletteNeeded(), isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(210, IsSocialRouletteNeeded(), isGray: false);
		UpdatePuzzleState();
		if (AppConfigManager.IsPcPlatformForUI)
		{
			ShortcutGuidePcManager.ShowSingleShortcut(31, isAdd: false, isGray: false);
			RefreshLeaveShortcut(isActive: false);
			ShortcutGuidePcManager.ShowSingleShortcut(50, isAdd: false, isGray: false);
		}
		overrideInputMap = EInputMapType.MainInputMap;
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		moduleCtrl.OpenSubModulesByIndex(m_savedState);
		UISubModule subModule = moduleCtrl.GetSubModule("moduleBattleControl");
		if (subModule?.obj != null)
		{
			moduleCtrl.OpenSubModule("moduleBattleControl", typeof(ModuleBattleControl), subModule.obj.transform.parent);
		}
		moduleCtrl.isDestroyImm = true;
	}

	public override void OnShow()
	{
		if (m_mainCanvasGroup != null)
		{
			m_mainCanvasGroup.interactable = true;
		}
		m_isPuzzleShortcutPageShowed = true;
		base.OnShow();
		GameTime.RefreshHourAndDay();
		AzurWorld.TaskMgr.RefreshTaskTraceInfo();
		setAllShortcutActive(isActive: true);
		haveCanTriggerPuzzle = PuzzleManager.HaveCanTriggerPuzzle();
		UpdatePuzzleState();
		LuaShitManager.ShortCutManager.DoAction("registerPageMainShortCut");
		if (m_leftBottomLayoutDirty)
		{
			OnRefreshPageMainLeftBottomLayout();
		}
		m_leftBottomLayoutDirty = false;
		AzurWorld.visbleMgr.SetMainControlEntityVisible(visible: true);
		RefreshHeroGamepadLight();
		RequestTaskHudLayout();
	}

	private void RefreshHeroGamepadLight(EPlayerFightState fightState = EPlayerFightState.None)
	{
		if (isShowed && isOnTop)
		{
			HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
			if (heroEntity != null)
			{
				bool isInBattle = ((fightState != EPlayerFightState.None) ? (fightState == EPlayerFightState.Fighting) : (BattleManager.IsInBattle(EntityManager.MainPlayer) || LuaShitManager.BattleDataManager.DoFunc<bool>("checkPlayerBattle")));
				GamepadLightController.Play(heroEntity.data.UUID, heroEntity.data.heroConfig.id, isInBattle);
			}
		}
	}

	private void OnPlayerWardrobeGamepadLightChanged(EPlayerEvent id, VarList args = null)
	{
		RefreshHeroGamepadLight();
	}

	private void OnCutWorld(EGameFlowEvent id, VarList args = null)
	{
		SwitchState(EPlayerFightState.None, isForceSync: false, keepPlayableUIState: true);
		RefreshHeroGamepadLight();
	}

	private void OnDungeonStoreSyncCurDungeon(EWorldEvent id, VarList args = null)
	{
		SwitchState(EPlayerFightState.None, isForceSync: false, keepPlayableUIState: true);
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args = null)
	{
		EPlayerFightState fightState = (EPlayerFightState)args.GetInt(0);
		SwitchState(fightState, isForceSync: false, keepPlayableUIState: true);
		RefreshHeroGamepadLight(fightState);
	}

	private void OnPlayableMainCityModuleStateChanged(EPlayableEvent id, VarList args = null)
	{
		if (id == EPlayableEvent.OnMainCityModuleStateChanged && args != null)
		{
			SwitchPlayableUIState(args.GetBool(0));
		}
	}

	private void InitHUD()
	{
		bind.GetComponent<RectTransform>("transQiBiWheel").gameObject.SetActive(value: false);
	}

	private void OnSystemUnlockChat(ESystemUnlockEvent id, VarList args)
	{
		if (args.GetInt(0) == 18 && !(moduleCtrl.GetSubModule("moduleMainCityChat")?.obj != null))
		{
			moduleCtrl.OpenSubModule("moduleMainCityChat", typeof(ModuleMainCityChat), bind.GetComponent<RectTransform>("transChat"), null, null, isForceSync: true);
		}
	}

	private void _OnMainFolderHideShow(EWorldEvent eType, VarList args)
	{
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			UIEntityRegistry.RunBevSystem(moduleCtrl.GetSubModule("modulePetHideShow")?.script, (eType == EWorldEvent.OnMainFolderShow) ? EUIStatus.Showed : EUIStatus.Hide);
		}
	}

	[Obsolete]
	private void OnRefreshPageMainRightBottomLayout()
	{
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		Transform transform = null;
		if (!isPcPlatformForUI)
		{
			transform = bind.GetComponent<RectTransform>("RightBottomLayoutMobile").transform;
			bind.GetComponent<RectTransform>("transCollection").gameObject.SetActive(value: true);
			PerferredSizeBtn("modulePetHideShow", isPcPlatformForUI, transform);
			PerferredSizeBtn("module_mount", isPcPlatformForUI, transform);
			PerferredSizeBtn("transCollection", isPcPlatformForUI, bind.GetComponent<RectTransform>("transLeftPlayerHp").transform);
			PerferredSizeBtn("transScanning", isPcPlatformForUI, bind.GetComponent<RectTransform>("transLeftPlayerHp").transform);
			PerferredSizeBtn("transSocialRoulette", isPcPlatformForUI, transform);
			PerferredSizeBtn("transChat", isPcPlatformForUI, transform);
			PerferredSizeBtn("transProductQuick", isPcPlatformForUI, transform);
		}
		else
		{
			transform = bind.GetComponent<RectTransform>("RightBottomLayoutPc").transform;
			PerferredSizeBtn("transSocialRoulette", isPcPlatformForUI, transform);
			PerferredSizeBtn("transScanning", isPcPlatformForUI, transform);
			PerferredSizeBtn("modulePetHideShow", isPcPlatformForUI, transform);
			PerferredSizeBtn("module_mount", isPcPlatformForUI, transform);
			PerferredSizeBtn("transChat", isPcPlatformForUI, transform);
			PerferredSizeBtn("transProductQuick", isPcPlatformForUI, transform);
			bind.GetComponent<RectTransform>("transCollection").gameObject.SetActive(value: false);
			bind.GetComponent<RectTransform>("transBossHpList").anchoredPosition = new Vector2(0f, -50f);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("module_mount"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("modulePetHideShow"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transScanning"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transSocialRoulette"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("LeftBottomLayoutPc"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("LeftBottomLayoutMobile"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transLeftPlayerHp"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transProductQuick"));
	}

	private void OnRefreshPageMainLeftBottomLayout()
	{
		if (!isShowed)
		{
			m_leftBottomLayoutDirty = true;
			return;
		}
		bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
		Transform transform = bind.GetComponent<RectTransform>("LeftBottomLayout").transform;
		Transform transform2 = bind.GetComponent<RectTransform>("LeftBottomLayoutFolder")?.transform;
		if (transform2 != null)
		{
			if (!isPcPlatformForUI)
			{
				bind.GetComponent<RectTransform>("transSwitchToWalk").gameObject.SetActive(value: true);
				PerferredSizeBtn("transProductQuick", isPcPlatformForUI, transform2, 0);
				int num = 1;
				UISubModule subModule = moduleCtrl.GetSubModule("moduleSocialMobile");
				if (subModule != null && subModule.isActive)
				{
					subModule.obj?.transform.SetSiblingIndex(num++);
				}
				PerferredSizeBtn("transSwitchToWalk", isPcPlatformForUI, transform2);
			}
			else
			{
				bind.GetComponent<RectTransform>("transSwitchToWalk").gameObject.SetActive(value: false);
				PerferredSizeBtn("transProductQuick", isPcPlatformForUI, transform, 1);
				if (bind.GetComponent<RectTransform>("transProductQuick").gameObject.TryGetComponent<LayoutElement>(out var component))
				{
					component.ignoreLayout = false;
				}
				PerferredSizeBtn("transScanning", isPcPlatformForUI, transform, 1);
			}
			PerferredSizeBtn("transCollection", isPcPlatformForUI, transform);
		}
		else
		{
			Transform transform3 = bind.GetComponent<RectTransform>("LeftBottomLayoutPc").transform;
			Transform transform4 = bind.GetComponent<RectTransform>("transMobileBtnFixedLB").transform;
			Transform transform5 = bind.GetComponent<RectTransform>("transMobileMaskBtnHorizontalLB").transform;
			Transform transform6 = bind.GetComponent<RectTransform>("transMobileBtnVerticalLB").transform;
			if (!isPcPlatformForUI)
			{
				transform3.gameObject.SetActive(value: false);
				bind.GetComponent<RectTransform>("LeftBottomLayoutMobile").gameObject.SetActive(value: true);
				bind.GetComponent<RectTransform>("transCollection").gameObject.SetActive(value: true);
				PerferredSizeBtn("transChat", isPcPlatformForUI, transform4);
				PerferredSizeBtn("transSwitchToWalk", isPcPlatformForUI, transform5);
				PerferredSizeBtn("transProductQuick", isPcPlatformForUI, transform6, 0);
				PerferredSizeBtn("transCollection", isPcPlatformForUI, transform6, 0);
				bind.GetComponent<HorizontalLayoutGroup>("layoutModuleProductQuick").padding.bottom = -13;
				bind.GetComponent<RectTransform>("transSwitchToWalk").gameObject.SetActive(value: true);
				PerferredSizeBtn("transChat", isPcPlatformForUI, transform3);
				bind.GetComponent<RectTransform>("transBossHpList").anchoredPosition = new Vector2(0f, -4f);
			}
			else
			{
				transform3.gameObject.SetActive(value: true);
				bind.GetComponent<RectTransform>("transQiBiWheel").gameObject.SetActive(value: false);
				bind.GetComponent<RectTransform>("LeftBottomLayoutMobile").gameObject.SetActive(value: false);
				PerferredSizeBtn("transChat", isPcPlatformForUI, transform3);
				PerferredSizeBtn("module_mount", isPcPlatformForUI, transform3);
				PerferredSizeBtn("modulePetHideShow", isPcPlatformForUI, transform3);
				PerferredSizeBtn("transScanning", isPcPlatformForUI, transform3);
				PerferredSizeBtn("transSocialRoulette", isPcPlatformForUI, transform3);
				PerferredSizeBtn("transProductQuick", isPcPlatformForUI, transform3);
				bind.GetComponent<RectTransform>("modulePetHideShow").gameObject.SetActive(value: false);
				bind.GetComponent<RectTransform>("transCollection").gameObject.SetActive(value: false);
				bind.GetComponent<RectTransform>("transSwitchToWalk").gameObject.SetActive(value: false);
				bind.GetComponent<RectTransform>("transBossHpList").anchoredPosition = new Vector2(0f, -50f);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("module_mount"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transSwitchToWalk"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("modulePetHideShow"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transScanning"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transSocialRoulette"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("LeftBottomLayout"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("LeftBottomLayoutFolder"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transLeftPlayerHp"));
		LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transProductQuick"));
		m_Folder.UpdateFolderSize();
		m_leftBottomLayoutDirty = false;
	}

	private void OnRefreshPageLeftTaskHud(ETaskEvent id, VarList args)
	{
		RequestTaskHudLayout();
	}

	public void RequestTaskHudLayout()
	{
		if (!AzurWorld.TaskMgr.TryDeferPageLeftTaskHudLayout())
		{
			m_taskHudLayoutDirty = true;
		}
	}

	private void RebuildPageLeftTaskHudLayout()
	{
		m_taskHudLayoutDirty = false;
		if (bind.GetComponent<RectTransform>("transTask") != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transTask"));
		}
		if (bind.GetComponent<RectTransform>("transAchieve") != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transAchieve"));
		}
		if (bind.GetComponent<RectTransform>("transWish") != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transWish"));
		}
		if (bind.GetComponent<RectTransform>("transNewTask") != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transNewTask"));
		}
		UpdateTaskHudViewportSize();
		if (bind.GetComponent<RectTransform>("transTaskHud") != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(bind.GetComponent<RectTransform>("transTaskHud"));
		}
	}

	private void OnPlayableChallengeTaskUIRefresh(EWorldEvent id, VarList args)
	{
		if (args != null && args.count >= 3)
		{
			bool flag = args.GetBool(2);
			Queue<VarList> val = (flag ? m_pendingDungeonTaskUIEvents : m_pendingModuleTaskUIEvents);
			EnsurePlayableChallengeTaskUIModuleActive(flag);
			UIModule playableChallengeTaskUIModule = GetPlayableChallengeTaskUIModule(flag);
			if (playableChallengeTaskUIModule != null && val.Count == 0)
			{
				DispatchPlayableChallengeTaskUI(playableChallengeTaskUIModule, args, flag);
			}
			else
			{
				val.Enqueue((VarList)args.Clone());
			}
		}
	}

	private void EnsurePlayableChallengeTaskUIModuleActive(bool isDungeon)
	{
		string uiName = (isDungeon ? "dungeonTask" : "moduleTask");
		UISubModule subModule = moduleCtrl.GetSubModule(uiName);
		if (subModule == null || !subModule.isActive)
		{
			moduleCtrl.OpenSubModule(uiName, isDungeon ? typeof(DungeonTask) : typeof(ModuleTask), bind.GetComponent<RectTransform>("transTask"));
		}
	}

	private void DispatchPendingPlayableChallengeTaskUIEvents(Queue<VarList> pendingEvents, bool isDungeon)
	{
		UIModule playableChallengeTaskUIModule = GetPlayableChallengeTaskUIModule(isDungeon);
		if (playableChallengeTaskUIModule != null)
		{
			while (pendingEvents.Count > 0)
			{
				VarList args = pendingEvents.Dequeue();
				DispatchPlayableChallengeTaskUI(playableChallengeTaskUIModule, args, isDungeon);
			}
		}
	}

	private UIModule GetPlayableChallengeTaskUIModule(bool isDungeon)
	{
		UISubModule subModule = moduleCtrl.GetSubModule(isDungeon ? "dungeonTask" : "moduleTask");
		if (subModule == null || !subModule.isActive)
		{
			return null;
		}
		return subModule.script;
	}

	private static void DispatchPlayableChallengeTaskUI(UIModule module, VarList args, bool isDungeon)
	{
		if (isDungeon)
		{
			(module as DungeonTask)?.HandlePlayableChallengeTaskUI(args);
		}
		else
		{
			(module as ModuleTask)?.HandlePlayableChallengeTaskUI(args);
		}
	}

	private void OnSetMainControl(EPlayerEvent id, VarList args)
	{
		RefreshHeroGamepadLight();
		RefreshMountModule();
		bool flag = EntityManager.ControllingEntity.entity is HeroEntity;
		if (!flag)
		{
			UISubModule subModule = moduleCtrl.GetSubModule("moduleTransformationSystemSkill");
			if (subModule == null || !subModule.isActive)
			{
				return;
			}
		}
		string[] array = s_hideList;
		foreach (string key in array)
		{
			bind.GetComponent<RectTransform>(key)?.gameObject?.ActiveTrans(flag);
		}
	}

	private void PerferredSizeBtn(string name, bool isPC, Transform parent, int siblingIndex = -1)
	{
		RectTransform component = bind.GetComponent<RectTransform>(name);
		component.GetComponent<ContentSizeFitter>().verticalFit = ((!isPC) ? ContentSizeFitter.FitMode.PreferredSize : ContentSizeFitter.FitMode.Unconstrained);
		component.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
		component.SetParent(parent);
		component.SetSiblingIndex((siblingIndex >= 0) ? siblingIndex : (parent.childCount + siblingIndex));
		component.localScale = Vector3.one;
	}

	private void OnShowedYieldAreaToChallenge(EUIStatus status, VarList args)
	{
		if (string.Equals(args.GetString(0), name, StringComparison.OrdinalIgnoreCase) && UIManager.GetPage("pageChallengeMain") is PageChallengeMain pageChallengeMain)
		{
			pageChallengeMain.RestoreGamepadAreaAboveMainCity();
		}
	}

	private void RegisterListeners()
	{
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorld);
		UIManager.RegisterEvent(EUIStatus.Closed, OnShortcutRelatedPageClosed);
		UIManager.RegisterEvent(EUIStatus.Showed, OnShowedYieldAreaToChallenge);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnPlayerWardrobeGamepadLightChanged);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc("refreshPageMainLeftBottomLayout", OnRefreshPageMainLeftBottomLayout);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EHaveCanTriggerPuzzleStateChange, OnEHaveCanTriggerPuzzleStateChange);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonStoreSyncCurDungeon, OnDungeonStoreSyncCurDungeon);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.PlayableChallengeTaskUIRefresh, OnPlayableChallengeTaskUIRefresh);
		AzurWorld.mountMgr.RegisterEvent(EMountEvent.EMountChangeMount, RefreshMountModule);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryStart, OnStoryEvent);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryEnd, OnStoryEvent);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.QTEShowBattleUI, OnQTEEvent);
		EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.QTERemoveBattleUI, OnQTEEvent);
		AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Start, OnFreedomDialogEvent);
		AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogEvent);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.UpdateModuleTaskServerData, OnRefreshPageLeftTaskHud);
		AzurWorld.TaskMgr.RegisterDeferredPageLeftTaskHudLayout(RebuildPageLeftTaskHudLayout);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.RefreshTaskLayoutMax, OnRefreshTaskLayout);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnMainCityModuleStateChanged, OnPlayableMainCityModuleStateChanged);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.OnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.RegisterEvent(EMainCityLeftHudFocusEvent.OnUnFocus, OnUpdateFocusState);
		EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChat);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnMainFolderShow, _OnMainFolderHideShow);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnMainFolderHide, _OnMainFolderHideShow);
		AzurWorld.QuickItemMgr?.RegisterEvent(EQuickItemEvent.QuickItemBarShowOrHide, OnQuickItemBarUpdate);
	}

	private void RemoveListeners()
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorld);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnShortcutRelatedPageClosed);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnShowedYieldAreaToChallenge);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnPlayerWardrobeGamepadLightChanged);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc("refreshPageMainLeftBottomLayout", OnRefreshPageMainLeftBottomLayout);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnSetMainControl);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EHaveCanTriggerPuzzleStateChange, OnEHaveCanTriggerPuzzleStateChange);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonStoreSyncCurDungeon, OnDungeonStoreSyncCurDungeon);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.PlayableChallengeTaskUIRefresh, OnPlayableChallengeTaskUIRefresh);
		AzurWorld.mountMgr.UnregisterEvent(EMountEvent.EMountChangeMount, RefreshMountModule);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryStart, OnStoryEvent);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryEnd, OnStoryEvent);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.QTEShowBattleUI, OnQTEEvent);
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.QTERemoveBattleUI, OnQTEEvent);
		AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Start, OnFreedomDialogEvent);
		AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogEvent);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnMainCityModuleStateChanged, OnPlayableMainCityModuleStateChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.UpdateModuleTaskServerData, OnRefreshPageLeftTaskHud);
		AzurWorld.TaskMgr.UnregisterDeferredPageLeftTaskHudLayout(RebuildPageLeftTaskHudLayout);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.RefreshTaskLayoutMax, OnRefreshTaskLayout);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.OnFocus, OnUpdateFocusState);
		AzurWorld.LeftHudFocusMgr?.UnregisterEvent(EMainCityLeftHudFocusEvent.OnUnFocus, OnUpdateFocusState);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChat);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnMainFolderShow, _OnMainFolderHideShow);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnMainFolderHide, _OnMainFolderHideShow);
		AzurWorld.QuickItemMgr?.UnregisterEvent(EQuickItemEvent.QuickItemBarShowOrHide, OnQuickItemBarUpdate);
	}

	public void OnModuleEvent(UIEntity sender, EMainCity eventId, BaseModuleEventArgs args)
	{
		if (eventId == EMainCity.RefreshPageMainLeftBottomLayout)
		{
			OnRefreshPageMainLeftBottomLayout();
		}
	}

	public override void OnHide()
	{
		if (m_mainCanvasGroup != null)
		{
			m_mainCanvasGroup.interactable = false;
		}
		m_isPuzzleShortcutPageShowed = false;
		m_leftBottomLayoutDirty = true;
		base.OnHide();
		setAllShortcutActive(isActive: false);
		UpdatePuzzleState();
		AzurWorld.visbleMgr.SetMainControlEntityVisible(visible: false);
		AzurWorld.ScanMgr.StopScan();
	}

	public override void OnClose()
	{
		m_isPuzzleShortcutPageShowed = false;
		base.OnClose();
		CloseAllShortcut();
		RemoveListeners();
		m_pendingModuleTaskUIEvents.Clear();
		m_pendingDungeonTaskUIEvents.Clear();
		moduleCtrl.CloseAllSubModules();
		OnCloseCallback();
		m_TaskUIControl.Destroy();
		if (options != null)
		{
			ClassManager.Free(options);
		}
	}

	private void RefreshTaskUI(MainCityTaskUIType type, bool isShow)
	{
		if (ShouldForceHideInDungeonTaskHudScene(type, isShow))
		{
			isShow = false;
		}
		switch (type)
		{
		case MainCityTaskUIType.Task:
			if (isShow)
			{
				EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.SubTaskSetShow);
			}
			else
			{
				EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.SubTaskSetHide);
			}
			break;
		case MainCityTaskUIType.Journey:
			bind.GetComponent<RectTransform>("transJourney")?.gameObject.SetActive(isShow);
			if (isShow)
			{
				(moduleCtrl.GetSubModule("moduleJourney")?.script as ModuleJourney)?.TryReplayEntryAnimation();
			}
			break;
		case MainCityTaskUIType.Achievement:
		{
			UISubModule subModule = moduleCtrl.GetSubModule("moduleAchieve");
			bind.GetComponent<RectTransform>("moduleAchieve")?.gameObject.SetActive(isShow);
			bind.GetComponent<RectTransform>("transAchieve")?.gameObject.SetActive(isShow);
			subModule?.script?.SetActive(isShow);
			break;
		}
		case MainCityTaskUIType.Wish:
			bind.GetComponent<RectTransform>("transWish")?.gameObject.SetActive(isShow);
			break;
		case MainCityTaskUIType.ChallengingPage:
		{
			bool flag = isShow && ShouldKeepTaskHudWhenChallengeShowing();
			bind.GetComponent<RectTransform>("transTaskHud")?.gameObject.SetActive(!isShow | flag);
			if (!isShow)
			{
				GetActiveTaskModule()?.RefreshTaskSize();
			}
			break;
		}
		}
	}

	private ITaskHudModule GetActiveTaskModule()
	{
		UISubModule subModule = moduleCtrl.GetSubModule("dungeonTask");
		if (subModule != null && subModule.isActive && subModule.script is DungeonTask result)
		{
			return result;
		}
		UISubModule subModule2 = moduleCtrl.GetSubModule("moduleTask");
		if (subModule2 == null || !subModule2.isActive)
		{
			return null;
		}
		return subModule2.script as ModuleTask;
	}

	private static bool ShouldForceHideInDungeonTaskHudScene(MainCityTaskUIType type, bool isShow)
	{
		if (((AzurWorld.DungeonMgr != null && AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene()) & isShow) && type != MainCityTaskUIType.Task)
		{
			return type != MainCityTaskUIType.ChallengingPage;
		}
		return false;
	}

	private static bool ShouldKeepTaskHudWhenChallengeShowing()
	{
		if (AzurWorld.DungeonMgr == null || !AzurWorld.DungeonMgr.IsInDungeonTask())
		{
			return false;
		}
		if (AzurWorld.ChallengeMgr != null)
		{
			return !AzurWorld.ChallengeMgr.HasActiveChallengeContent();
		}
		return true;
	}

	private void OnRefreshTaskLayout(ETaskEvent id, VarList args)
	{
		RequestTaskHudLayout();
	}

	private void UpdateTaskHudViewportSize()
	{
		if (!(m_taskHudScrollRect == null) && !(m_taskHudScrollRect.content == null) && !(m_layoutElementTaskModule == null) && !(m_rectTaskViewport == null) && !(m_transTaskHud == null))
		{
			RectTransform content = m_taskHudScrollRect.content;
			m_verticalLayoutGroupTaskModule.enabled = true;
			if (m_taskHudViewportLayout != null)
			{
				m_taskHudViewportLayout.enabled = true;
			}
			m_layoutElementTaskModule.preferredWidth = -1f;
			m_taskHudScrollRect.vertical = true;
			if (m_taskHudViewportMask != null)
			{
				m_taskHudViewportMask.enabled = false;
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			float preferredHeight = LayoutUtility.GetPreferredHeight(content);
			float num = (AppConfigManager.IsPcPlatformForUI ? 290f : 240f);
			bool flag = preferredHeight > num;
			if (flag)
			{
				m_layoutElementTaskModule.preferredHeight = preferredHeight;
			}
			m_layoutElementTaskModule.enabled = flag;
		}
	}

	private void InitContenVerticalView()
	{
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		if (curProxy != null && curProxy.proxyType == EWorldType.Home)
		{
			bind.GetComponent<VerticalLayoutGroup>("layoutContentVertical").padding.bottom = -19;
			bind.GetComponent<VerticalLayoutGroup>("layoutContentVertical").spacing = 17.98f;
		}
	}

	private bool IsQuickRouletteNeeded()
	{
		bool flag = false;
		List<Page> allPages = UIManager.GetAllPages(EUIGroup.Stack);
		for (int i = 0; i < allPages.Count; i++)
		{
			if (blackListQuickRoulettePages.Contains(allPages.get_Item(i).config.name))
			{
				flag = true;
				break;
			}
		}
		EWorldType? eWorldType = AzurWorld.proxyCenter?.curProxy?.proxyType;
		List<EWorldType> list = new List<EWorldType>
		{
			EWorldType.World,
			EWorldType.Home,
			EWorldType.HomeBase,
			EWorldType.Interim
		};
		bool flag2 = !eWorldType.HasValue || eWorldType != EWorldType.Interim || (eWorldType.Value == EWorldType.Interim && AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(5));
		if (((InputManager.IsEnableGamePad && !m_isInPetCatch && !AzurWorld.WorldElapseMgr.IsPauseState() && eWorldType.HasValue && list.Contains(eWorldType.Value)) & flag2) && !AzurWorld.ShortcutGuidePcMgr.isStorying)
		{
			return !flag;
		}
		return false;
	}

	private bool IsSocialRouletteNeeded()
	{
		EWorldType? eWorldType = AzurWorld.proxyCenter?.curProxy?.proxyType;
		List<EWorldType> list = new List<EWorldType>
		{
			EWorldType.Dungeon,
			EWorldType.MultiDungeon
		};
		if (InputManager.IsEnableGamePad && !m_isInPetCatch && !AzurWorld.WorldElapseMgr.IsPauseState() && eWorldType.HasValue && list.Contains(eWorldType.Value))
		{
			return !AzurWorld.ShortcutGuidePcMgr.isStorying;
		}
		return false;
	}

	private void RefreshGamepadShortcuts()
	{
		if (isOnTop)
		{
			bool isAdd = IsQuickRouletteNeeded();
			ShortcutGuidePcManager.ShowSingleShortcut(205, isAdd, isGray: false);
			bool isAdd2 = IsSocialRouletteNeeded();
			ShortcutGuidePcManager.ShowSingleShortcut(210, isAdd2, isGray: false);
			RefreshLeaveShortcut(m_isInPetCatch);
			if (m_isInPetCatch)
			{
				ShortcutGuidePcManager.ShowSingleShortcut(50, !InputManager.IsEnableGamePad, isGray: false);
			}
		}
	}

	private void RefreshLeaveShortcut(bool isActive)
	{
		ShortcutGuidePcManager.ShowSingleShortcut(33, isAdd: false, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(203, isAdd: false, isGray: false);
		if (isActive)
		{
			if (!InputManager.IsEnableGamePad)
			{
				ShortcutGuidePcManager.ShowSingleShortcut(33, isAdd: true, isGray: false);
			}
			else
			{
				ShortcutGuidePcManager.ShowSingleShortcut(203, isAdd: true, isGray: false);
			}
		}
	}

	private void CloseAllShortcut()
	{
		foreach (int item in new List<int> { 20, 21, 22, 48, 205, 210, 49 })
		{
			ShortcutGuidePcManager.ShowSingleShortcut(item, isAdd: false, isGray: false);
		}
		bind.GetComponent<RectTransform>("transQiBiWheel").gameObject.SetActive(value: false);
	}

	private void setAllShortcutActive(bool isActive)
	{
		List<int> list = new List<int> { 20, 21, 49 };
		if (!isActive || IsQuickRouletteNeeded())
		{
			list.Add(205);
		}
		if (!isActive || IsSocialRouletteNeeded())
		{
			list.Add(210);
		}
		ShortcutGuidePcManager.SetShortcutActive(48, isActive && InputManager.IsEnableGamePad);
		ShortcutGuidePcManager.SetShortcutActive(22, isActive && !InputManager.IsEnableGamePad);
		foreach (int item in list)
		{
			ShortcutGuidePcManager.SetShortcutActive(item, isActive);
		}
	}

	private void OnEHaveCanTriggerPuzzleStateChange(EWorldEvent id, VarList args)
	{
		haveCanTriggerPuzzle = args.GetBool(0);
		UpdatePuzzleState();
	}

	private void UpdatePuzzleState()
	{
		if (!m_isPuzzleShortcutPageShowed)
		{
			ShortcutGuidePcManager.ShowSingleShortcut(21, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(22, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(49, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(48, isAdd: false, isGray: false);
			bind.GetComponent<RectTransform>("transQiBiWheel").gameObject.SetActive(value: false);
		}
		else if (StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(150))
		{
			bool isStorying = AzurWorld.ShortcutGuidePcMgr.isStorying;
			bool flag = AzurWorld.FreedomDialogMgr.IsPlayFreedom();
			bool flag2 = AzurWorld.ShortcutGuidePcMgr.IsUiPanelActive(ShortcutGuidePcUIPanel.DialogWindow);
			bool flag3 = UIManager.IsPageShowed("pagePetDecryptRoulette");
			bool flag4 = haveCanTriggerPuzzle && !isStorying && !flag && !flag2 && !flag3 && !m_isInPetCatch;
			if (!flag4 || !AzurWorld.PetCatchManagerMgr.IsInPetCatchState())
			{
				ShortcutGuidePcManager.ShowSingleShortcut(49, flag4 && InputManager.IsEnableGamePad, isGray: false);
				ShortcutGuidePcManager.ShowSingleShortcut(21, flag4 && !InputManager.IsEnableGamePad, isGray: false);
				ShortcutGuidePcManager.ShowSingleShortcut(48, flag4 && InputManager.IsEnableGamePad, isGray: false);
				ShortcutGuidePcManager.ShowSingleShortcut(22, flag4 && !InputManager.IsEnableGamePad, isGray: false);
			}
			bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
			bool flag5 = AzurWorld.mountMgr.IsRidingAnyMount();
			if ((!isPcPlatformForUI & flag4) && !flag5)
			{
				bind.GetComponent<RectTransform>("transQiBiWheel").gameObject.SetActive(value: true);
			}
			else
			{
				bind.GetComponent<RectTransform>("transQiBiWheel").gameObject.SetActive(value: false);
			}
		}
	}

	private void OnShortcutRelatedPageClosed(EUIStatus status, VarList args)
	{
		if (args.GetString(0) == "pagePetDecryptRoulette")
		{
			UpdatePuzzleState();
		}
	}

	private void OnStoryEvent(EStoryEvent id, VarList args)
	{
		switch (id)
		{
		case EStoryEvent.StoryStart:
			isInStory = true;
			break;
		case EStoryEvent.StoryEnd:
			isInStory = false;
			break;
		}
		UpdatePuzzleState();
	}

	private void OnQTEEvent(EStoryEvent id, VarList args)
	{
		switch (id)
		{
		case EStoryEvent.QTEShowBattleUI:
		{
			bool active = args.GetBool(0);
			args.GetBool(1);
			bool active2 = args.GetBool(2);
			bool active3 = args.GetBool(3);
			args.GetBool(4);
			args.GetBool(5);
			args.GetFloat(6);
			args.GetBool(7);
			bind.GetComponent<RectTransform>("transBossHpList").gameObject.SetActive(active);
			bind.GetComponent<RectTransform>("transHero").gameObject.SetActive(active2);
			bind.GetComponent<RectTransform>("transSkillControl").gameObject.SetActive(active3);
			CameraManager.SetUIVisibleByCameraCulling(b: true);
			break;
		}
		case EStoryEvent.QTERemoveBattleUI:
			if (isInStory)
			{
				CameraManager.SetUIVisibleByCameraCulling(b: false);
			}
			break;
		}
	}

	private void OnFreedomDialogEvent(EFreedomDialogEvent id, VarList args)
	{
		UpdatePuzzleState();
	}

	private void ShowMountUI()
	{
		if (!AzurWorld.HomeMgr.isInHome)
		{
			(moduleCtrl?.GetSubModule("ModuleMountStamina")?.script as ModuleMountStamina)?.OnModuleShow();
		}
	}

	private void HideMountUI()
	{
		(moduleCtrl?.GetSubModule("ModuleMountStamina")?.script as ModuleMountStamina)?.OnModuleHide();
	}

	private void RefreshMountModule(EMountEvent id = EMountEvent.EMountChangeMount, VarList args = null)
	{
		if (AzurWorld.mountMgr.GetRideMountId() == 0L && !MountUtil.IsRidingLocalMount())
		{
			HideMountUI();
		}
		else
		{
			ShowMountUI();
		}
		UpdatePuzzleState();
	}

	public void RefreshToggleAnim(bool open)
	{
		m_animToggle.Play(open ? "anim_maincity_layoutcontrol_toggle_show" : "anim_maincity_layoutcontrol_toggle_hide");
	}

	private void SetProductQuickHidden(HideReason reason, bool hide)
	{
		if (hide)
		{
			m_productQuickHideReasons |= reason;
		}
		else
		{
			m_productQuickHideReasons &= ~reason;
		}
		m_transProductQuick.gameObject.ActiveTrans(m_productQuickHideReasons == HideReason.None);
	}

	private void UpdateModulePetHideShowParent()
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			GameObject gameObject = moduleCtrl?.GetSubModule("modulePetHideShow")?.obj;
			if (!(gameObject == null))
			{
				bool flag = GamepadUtility.CheckShowGamepadHud() && InputManager.IsEnableGamePad;
				gameObject.transform.SetParent(flag ? m_transPetHideShowGamepad : m_transPetHideShow, worldPositionStays: false);
				m_transPetHideShowGamepad.gameObject.SetActive(!AzurWorld.QuickItemMgr.isShowQuickItemBar);
			}
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		ShortcutGuidePcManager.SetShortcutActive(22, m_isPuzzleShortcutPageShowed && !isEnableGamePad);
		ShortcutGuidePcManager.SetShortcutActive(48, m_isPuzzleShortcutPageShowed & isEnableGamePad);
		UpdatePuzzleState();
		RefreshGamepadShortcuts();
		SetProductQuickHidden(HideReason.Gamepad, InputManager.IsEnableGamePad);
		UpdateModulePetHideShowParent();
	}

	public void SetActiveForRoulette(bool active)
	{
		m_Folder.gameObject.SetActive(active);
		moduleCtrl.GetSubModule("modulePlayerHp")?.obj.TrySetActive(active);
		moduleCtrl.GetSubModule("moduleBattleControl")?.obj.TrySetActive(active);
		moduleCtrl.GetSubModule("moduleHero")?.obj.TrySetActive(active);
		moduleCtrl.GetSubModule("moduleMainCityBtnFunc")?.obj.TrySetActive(active);
		bind.GetComponent<RectTransform>("transModuleQuickItemBarEntrance")?.gameObject.ActiveTrans(active);
		if (moduleCtrl.GetSubModule("moduleQuickItemBar")?.script is ModuleQuickItemBar moduleQuickItemBar)
		{
			moduleQuickItemBar.RefreshNavigation();
		}
		bind.GetComponent<RectTransform>("transHome")?.gameObject.ActiveTrans(active);
	}

	public void SetStandByActive(bool active)
	{
		(moduleCtrl?.GetSubModule("moduleStandby")?.script)?.gameObject.SetActive(active);
	}

	private void OnUpdateFocusState(EMainCityLeftHudFocusEvent focusEvent, VarList _)
	{
		switch (focusEvent)
		{
		case EMainCityLeftHudFocusEvent.OnFocus:
			HideModulesAfterTaskFocus();
			break;
		case EMainCityLeftHudFocusEvent.OnUnFocus:
			ShowModulesAfterTaskFocus();
			break;
		}
		m_Folder?.SetLeftHudFocus(focusEvent == EMainCityLeftHudFocusEvent.OnFocus);
	}

	private void HideModulesAfterTaskFocus()
	{
		foreach (string item in s_hideListAfterTaskFocus)
		{
			bind.GetComponent<RectTransform>(item)?.gameObject.ActiveTrans(isActive: false);
		}
	}

	private void ShowModulesAfterTaskFocus()
	{
		foreach (string item in s_hideListAfterTaskFocus)
		{
			bind.GetComponent<RectTransform>(item)?.gameObject.ActiveTrans(isActive: true);
		}
	}

	public override void OnTopChange()
	{
		base.OnTopChange();
		RefreshHeroGamepadLight();
		if (moduleCtrl.GetSubModule("moduleTask")?.script is ModuleTask moduleTask)
		{
			moduleTask.HandleTopChange();
		}
		if (moduleCtrl.GetSubModule("moduleQuickItemBar")?.script is ModuleQuickItemBar moduleQuickItemBar)
		{
			bool isTop = UIManager.GetTopPage(EUIGroup.Stack) == this;
			moduleQuickItemBar.OnPageTopChange(isTop);
		}
	}

	private void OnQuickItemBarUpdate(EQuickItemEvent quickItemEvent, VarList varList)
	{
		if (varList != null && varList.count != 0)
		{
			bool active = varList.GetBool(0);
			m_transPetHideShowGamepad?.gameObject?.SetActive(active);
		}
	}

	private void InitExtremelyHighFeatures()
	{
		if (RuntimePerf.memoryLevel != MemoryLevel.ExtremelyHigh || m_extremelyHighPreloadOps.Count > 0)
		{
			return;
		}
		string[] array = s_extremelyHighBossHpPrefabPaths;
		foreach (string address in array)
		{
			AssetOperation item = AssetManager.Instance.LoadAssetAsync<GameObject>(address, EAssetOperationModule.UI, OnExtremelyHighPreloadComplete);
			if (item.IsValid)
			{
				m_extremelyHighPreloadOps.Add(item);
			}
		}
	}

	private void OnExtremelyHighPreloadComplete(AssetOperation operation)
	{
		if (operation.IsValid && (!operation.Success || !(operation.GetAsset<GameObject>() != null)))
		{
			int num = m_extremelyHighPreloadOps.IndexOf(operation);
			if (num >= 0)
			{
				m_extremelyHighPreloadOps.RemoveAt(num);
			}
			operation.Dispose(0f);
		}
	}

	private void ReleaseExtremelyHighFeatures()
	{
		foreach (AssetOperation extremelyHighPreloadOp in m_extremelyHighPreloadOps)
		{
			extremelyHighPreloadOp.Dispose(0f);
		}
		m_extremelyHighPreloadOps.Clear();
	}
}
