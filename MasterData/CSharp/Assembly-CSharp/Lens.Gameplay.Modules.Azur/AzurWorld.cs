using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Azur.Gameplay.Abyss;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Settlement;
using Azur.Gameplay.CulTrial;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.EEP;
using Azur.Gameplay.EMP;
using Azur.Gameplay.FeatureControl;
using Azur.Gameplay.Flows;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.GamePermission;
using Azur.Gameplay.InsertionDialogue;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Jump;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Log;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Modules.AzurSystem;
using Azur.Gameplay.MusicGame;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.PausableClock;
using Azur.Gameplay.PlayTimer;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.STP;
using Azur.Gameplay.Standby;
using Azur.Gameplay.StatisticPoint;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World;
using Azur.Gameplay.World.AreaTrigger;
using Azur.Gameplay.World.AreaTriggerBuff;
using Azur.Gameplay.World.DropItems;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.ScreenUI;
using Azur.Gameplay.World.Service;
using Azur.Gameplay.World.WorldInteract;
using Azur.Gameplay.WorldAbility;
using Azur.Gameplay.WorldAbility.Ecology;
using Azur.Gameplay.WorldElapse;
using Azur.Gameplay.WorldGraph;
using Azur.Gameplay.WorldScreenHud;
using AzurEngine.QualityOverride;
using Gameplay.Modules.Activity;
using Gameplay.Modules.Chat;
using Gameplay.Modules.DialogueInteract;
using Gameplay.Modules.HomeDorm;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Gameplay.DormProcess;
using Lens.Gameplay.Home;
using Lens.Gameplay.KiboArea;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur.BossFirstChest;
using Lens.Gameplay.Modules.Azur.HUD2;
using Lens.Gameplay.Modules.Azur.Montage;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.ScreenGuide;
using Lens.Gameplay.Modules.Story.NpcDialog;
using Lens.Gameplay.Modules.WorldSceneLayer;
using Lens.Gameplay.PriorityQueue;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.Setting;
using Lens.Gameplay.Story;
using Lens.Gameplay.Story.OnLookTimeline;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Manager.Reward;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.Azur;

public class AzurWorld
{
	private enum EAzurWorldUpdateStep
	{
		GameTime = 1,
		AzurPlayUpdate,
		Proxy,
		AzurPlayWorldUpdate,
		Other
	}

	private static AzurWorld m_Instance;

	private Transform _worldRoot;

	private Dictionary<string, AzurNode> _worldNodes;

	private Dictionary<string, int> _worldNodeHides;

	private Dictionary<string, int> _worldNodeViewHides;

	private EAzurWorldUpdateStep _updateStep;

	public bool m_bFirstEnterGame = true;

	public AzurPlay Play;

	public static AzurWorld Instance
	{
		get
		{
			if (m_Instance == null)
			{
				MJLog.LogError("蓝色星原还没启动");
			}
			return m_Instance;
		}
	}

	public static bool WorldCreated { get; private set; }

	public static bool IsExiting { get; private set; }

	public Transform RootNode => _worldRoot;

	public bool inGame { get; private set; }

	public Timer worldTimer { get; private set; }

	public int CurWorldId
	{
		get
		{
			if (proxyCenter == null)
			{
				return 0;
			}
			return proxyCenter.curWorldId;
		}
	}

	public int PreWorldId
	{
		get
		{
			if (proxyCenter == null)
			{
				return 0;
			}
			return proxyCenter.preWorldId;
		}
	}

	public bool WorldStarted => proxyCenter.worldStarted;

	public SceneMode OnlineMode => proxyCenter?.curProxy?.onlineMode ?? SceneMode.SceneModeSingleWorld;

	public bool IsMulitPlayerOnlineMode
	{
		get
		{
			TDSceneMode data = TDBaseTable<TDSceneModeTable, TDSceneMode, int>.GetData((int)OnlineMode);
			if (data == null)
			{
				MJLog.LogError("sceneMode不存在id为{0}的配置, 场景id={1}, proxyType={2}", (int)OnlineMode, CurWorldId, (proxyCenter?.curProxy?.proxyType).GetValueOrDefault(), ELogModule.Config);
				return false;
			}
			return data.isMultiPlay == 1;
		}
	}

	public bool IsMultiPlayerCity => OnlineMode == SceneMode.SceneModeMultiWorld;

	public bool IsWorldmapObjectNeedSync
	{
		get
		{
			if (OnlineMode != SceneMode.SceneModeMaterialSolo && OnlineMode != SceneMode.SceneModeMaterialMulti && OnlineMode != SceneMode.SceneModeMultiCampaignSolo && OnlineMode != SceneMode.SceneModeMultiCampaignMulti && OnlineMode != SceneMode.SceneModeWeeklySolo && OnlineMode != SceneMode.SceneModeWeeklyMulti && OnlineMode != SceneMode.SceneModeAbyssNormal && OnlineMode != SceneMode.SceneModeAbyssEndless && OnlineMode != SceneMode.SceneModeNestCoop && OnlineMode != SceneMode.SceneModeKiboArenaPvp)
			{
				return OnlineMode == SceneMode.SceneModeKiboArenaPve;
			}
			return true;
		}
	}

	public static ProxyManager proxyCenter { get; private set; }

	public static SceneService service { get; private set; }

	public bool IsMutilDungeon
	{
		get
		{
			if (TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(Instance.CurWorldId).type == 12)
			{
				return Instance.IsMulitPlayerOnlineMode;
			}
			return false;
		}
	}

	[Play("大世界单位中心管理矩阵", 110, EPlayPriority.Common)]
	public static AzurUnitMatrix unitMatrix { get; private set; }

	[Play("世界暂停状态控制模块", 113, EPlayPriority.Common)]
	public static WorldElapseManager WorldElapseMgr { get; private set; }

	[Play("服务器可暂停时钟镜像模块", 116, EPlayPriority.Common)]
	public static PausableClockManager PausableClockMgr { get; private set; }

	[Play("GraphOwner管理模块", 119, EPlayPriority.Common)]
	public static GraphOwnerManager GraphOwnerMgr { get; private set; }

	[Play("引擎功能管理", 122, EPlayPriority.Common)]
	public static EngineFunctionWrapManager EngineFunctionWrapMgr { get; private set; }

	[Play("abs", 125, EPlayPriority.Common)]
	public static TagAbilityManager AbsMgr { get; private set; }

	[Play("Permission游戏内权限申请模块", 128, EPlayPriority.Common)]
	public static GamePermissionManager GamePermission { get; private set; }

	[Play("大世界hud模块", 131, EPlayPriority.Common)]
	public static WorldHudManager HUDMgr { get; private set; }

	[Play("大世界HUD2.0", 134, EPlayPriority.Common)]
	public static HUDDispatcher HUDDispatcher { get; private set; }

	[Play("大世界屏幕hud模块", 137, EPlayPriority.Common)]
	public static WorldScreenHudManager screenHudMgr { get; private set; }

	[Play("关卡通用相机", 140, EPlayPriority.Common)]
	public static WorldCameraManager WorldCameraMgr { get; private set; }

	[Play("蒙太奇", 143, EPlayPriority.Common)]
	public static MontageManager MontageMgr { get; private set; }

	[Play("WorldInstanceManager", 146, EPlayPriority.Common)]
	public static WorldInstanceManager WorldInstanceMgr { get; private set; }

	[Play("大世界AOI", 149, EPlayPriority.High)]
	public static WorldAOIMgr AOI { get; private set; }

	[Play("关卡对象管理", 152, EPlayPriority.High)]
	public static WorldUnitMgr worldUnitMgr { get; private set; }

	[Play("可破坏物对象管理", 155, EPlayPriority.Common)]
	public static BreakableItemMgr breakableItemMgr { get; private set; }

	[Play("worldmap对象管理", 158, EPlayPriority.Common)]
	public static WorldMapMgr WorldMapMgr { get; private set; }

	[Play("NPC对象管理", 161, EPlayPriority.Common)]
	public static WorldNpcMgr worldNpcMgr { get; private set; }

	[Play("空气墙遣返管理", 164, EPlayPriority.Common)]
	public static AirWallRepatriateManager AirWallRepatriateMgr { get; private set; }

	[Play("表现等待队列模组", 167, EPlayPriority.Common)]
	public static ActWaitManager actWaitMgr { get; private set; }

	[Play("逻辑流程管理", 170, EPlayPriority.Common)]
	public static ProcessManager processMgr { get; private set; }

	[Play("玩家模块", 173, EPlayPriority.Common)]
	public static PlayerManager playerMgr { get; private set; }

	[Play("大世界显隐管理器", 176, EPlayPriority.Common)]
	public static VisibleManager visbleMgr { get; private set; }

	[Play("玩家模型功能模块", 179, EPlayPriority.Common)]
	public static AvatarManager avatarMgr { get; private set; }

	[Play("玩家编队相关功能模块", 182, EPlayPriority.Common)]
	public static FormationManager formationMgr { get; private set; }

	[Play("玩家坐骑功能模块", 185, EPlayPriority.Common)]
	public static MountManager mountMgr { get; private set; }

	[Play("玩家位置管理模块", 188, EPlayPriority.Common)]
	public static PositionManager positionMgr { get; private set; }

	[Play("英雄相关模块", 191, EPlayPriority.Common)]
	public static HeroManager heroMgr { get; private set; }

	[Play("宠物相关模块", 194, EPlayPriority.Common)]
	public static PetManager petMgr { get; private set; }

	[Play("角色buff模块", 197, EPlayPriority.Common)]
	public static BuffManager buffMgr { get; private set; }

	[Play("解谜模块", 200, EPlayPriority.Common)]
	public static PuzzleManager PuzzleMgr { get; private set; }

	[Play("任务模块", 203, EPlayPriority.Common)]
	public static TaskManager TaskMgr { get; private set; }

	[Play("旅途模块", 206, EPlayPriority.Common)]
	public static JourneyManager JourneyMgr { get; private set; }

	[Play("家园模块", 209, EPlayPriority.Common)]
	public static HomeManager HomeMgr { get; private set; }

	[Play("家园宿舍模块", 212, EPlayPriority.Common)]
	public static HomeDormManager HomeDormMgr { get; private set; }

	[Play("家园宿舍各类玩法模块", 215, EPlayPriority.Common)]
	public static HomeDormPlayManager HomeDormPlayMgr { get; private set; }

	[Play("活动模块", 218, EPlayPriority.Common)]
	public static ActivityManager ActivityManager { get; private set; }

	[Play("生态", 221, EPlayPriority.Common)]
	public static EcologyManager EcologyMgr { get; private set; }

	[Play("体力宝箱", 224, EPlayPriority.Common)]
	public static StaminaChestManager StaminaChestMgr { get; private set; }

	[Play("Boss首通宝箱", 227, EPlayPriority.Common)]
	public static BossFirstChestManager BossFirstChestMgr { get; private set; }

	[Play("副本", 230, EPlayPriority.Common)]
	public static DungeonManager DungeonMgr { get; private set; }

	[Play("挑战", 233, EPlayPriority.Common)]
	public static ChallengeManager ChallengeMgr { get; private set; }

	[Play("ROV", 236, EPlayPriority.Common)]
	public static RVOManager RVOMgr { get; private set; }

	[Play("创建action工厂类", 239, EPlayPriority.Common)]
	public static CommonActionFactory CommonActionFactory { get; private set; }

	[Play("STP", 242, EPlayPriority.Common)]
	public static STPManager STPMgr { get; private set; }

	[Play("EMP", 245, EPlayPriority.Common)]
	public static EMPManager EMPMgr { get; private set; }

	[Play("EEP", 248, EPlayPriority.Common)]
	public static EEPManager EEPMgr { get; private set; }

	[Play("EnemyGroup", 251, EPlayPriority.Common)]
	public static EnemyGroupManager EnemyGroupMgr { get; private set; }

	[Play("场景物品掉落", 254, EPlayPriority.Common)]
	public static DropItemManager DropItemMgr { get; private set; }

	[Play("物品CD", 257, EPlayPriority.Common)]
	public static ItemCdManager ItemCdMgr { get; private set; }

	[Play("场景特效管理", 260, EPlayPriority.Common)]
	public static SceneEffectHelper SceneEffectHelper { get; private set; }

	[Play("条件判断", 263, EPlayPriority.Common)]
	public static ConditionManager ConditionMgr { get; private set; }

	[Play("玩法打点通知", 266, EPlayPriority.Common)]
	public static StatisticPointManager StatisticPointMgr { get; private set; }

	[Play("功能控制模块", 269, EPlayPriority.Common)]
	public static FeatureControlManager FeatureControlMgr { get; private set; }

	[Play("PC快捷键提示", 272, EPlayPriority.Common)]
	public static ShortcutGuidePcManager ShortcutGuidePcMgr { get; private set; }

	[Play("左插奖励", 275, EPlayPriority.Common)]
	public static RewardMsgManager RewardMsgMgr { get; private set; }

	[Play("玩法模块", 278, EPlayPriority.Common)]
	public static PlayableUnitManager PlayableUnitMgr { get; private set; }

	[Play("扫描模块", 281, EPlayPriority.Common)]
	public static ScanManager ScanMgr { get; private set; }

	[Play("红点", 284, EPlayPriority.Common)]
	public static RedDotManager RedDotMgr { get; private set; }

	[Play("生态事件", 287, EPlayPriority.Common)]
	public static RandomEventManager RandomEvtMgr { get; private set; }

	[Play("拍照玩法", 290, EPlayPriority.Common)]
	public static PhotoPlayManager photoMgr { get; private set; }

	[Play("钓鱼玩法", 293, EPlayPriority.Common)]
	public static FishingManager fishingMgr { get; private set; }

	[Play("帕米邮件", 296, EPlayPriority.Common)]
	public static PamiMailManager PamiMgr { get; private set; }

	[Play("屏幕追踪", 299, EPlayPriority.Common)]
	public static ScreenGuideManager ScreenGuideMgr { get; private set; }

	[Play("剧情", 302, EPlayPriority.Common)]
	public static StoryManager StoryMgr { get; private set; }

	[Play("OnLookTimeline", 305, EPlayPriority.Common)]
	public static OnLookTimelineManager OnLookTimelineMgr { get; private set; }

	[Play("Npc对话", 308, EPlayPriority.Common)]
	public static NpcDialogManager NpcDialogMgr { get; private set; }

	[Play("宿舍流程", 311, EPlayPriority.Common)]
	public static DormProcessManager DormProcessMgr { get; private set; }

	[Play("战斗数据缓存", 313, EPlayPriority.Common)]
	public static UIBattleDataManager UIBattleDataMgr { get; private set; }

	[Play("自由对话", 316, EPlayPriority.Common)]
	public static FreedomDialogManager FreedomDialogMgr { get; private set; }

	[Play("插入对话协调器", 319, EPlayPriority.Common)]
	public static InsertionDialogueCoordinator InsertionDialogueCoordinator { get; private set; }

	[Play("局部天气渐变管理", 322, EPlayPriority.Common)]
	public static LocalWeatherManager WeatherMgr { get; private set; }

	[Play("性能参数Volume管理", 325, EPlayPriority.Common)]
	public static QualityOverrideManager QualityOverrideMgr { get; private set; }

	[Play("大世界交互管理", 328, EPlayPriority.Common)]
	public static WorldInteractManager InteractMgr { get; private set; }

	[Play("大世界交互关联 HUD 管理", 331, EPlayPriority.Common)]
	public static WorldInteractHUDManager InteractHudMgr { get; private set; }

	[Play("屏幕UI管理", 334, EPlayPriority.Common)]
	public static ScreenUIManager ScreenUIMgr { get; private set; }

	[Play("奇波对战", 337, EPlayPriority.Common)]
	public static KiBoDuelSceneManager KiBoDuelSceneMgr { get; private set; }

	[Play("奇波擂台PVP", 340, EPlayPriority.Common)]
	public static KiboDuelArenaManager KiboDuelArenaMgr { get; private set; }

	[Play("巢穴内奇波对战", 343, EPlayPriority.Common)]
	public static NestCoopKiboDuelMgr NestCoopKiboDuelMgr { get; private set; }

	[Play("模拟器擂台", 346, EPlayPriority.Common)]
	public static KiboRingSimulatorSceneManager kiboRingSimulatorSceneMgr { get; private set; }

	[Play("功能模块禁用", 349, EPlayPriority.Common)]
	public static FunctionModuleForbidManager FunctionModuleForbidMgr { get; private set; }

	[Play("功能跳转互斥", 352, EPlayPriority.Common)]
	public static FunctionJumpManager FunctionJumpMgr { get; private set; }

	[Play("地图模块", 355, EPlayPriority.Common)]
	public static global::Azur.Gameplay.MapManager.MapManager MapMgr { get; private set; }

	[Play("奇波捕获", 358, EPlayPriority.Common)]
	public static PetCatchManager PetCatchManagerMgr { get; private set; }

	[Play("RogueLike", 361, EPlayPriority.Common)]
	public static RogueManager rogueMgr { get; private set; }

	[Play("任务追踪", 364, EPlayPriority.Common)]
	public static TraceEffectManager traceMgr { get; private set; }

	[Play("区域触发Buff", 367, EPlayPriority.Common)]
	public static AreaTriggerBuffManager AreaTriggerBuffMgr { get; private set; }

	[Play("区域触发", 370, EPlayPriority.Common)]
	public static AreaTriggerActionManager AreaTriggerActionMgr { get; private set; }

	[Play("大世界单位组管理器", 373, EPlayPriority.Common)]
	public static WorldUnitGroupManager WorldUnitGroupManager { get; private set; }

	[Play("多人副本", 376, EPlayPriority.Common)]
	public static MultipleDungeonManager MultipleDungeonMgr { get; private set; }

	[Play("音乐游戏玩法", 379, EPlayPriority.Common)]
	public static MusicGameManager MusicGameMgr { get; private set; }

	[Play("UI恢复", 382, EPlayPriority.Common)]
	public static UIRestoreManager UIRestoreMgr { get; private set; }

	[Play("UI通用数据", 385, EPlayPriority.Common)]
	public static UICommonDataManager uiCommonDataMgr { get; private set; }

	[Play("通用距离检查", 388, EPlayPriority.Common)]
	public static AreaCheckMgr AreaCheckMgr { get; private set; }

	[Play("对话交互模块", 391, EPlayPriority.Common)]
	public static DialogueInteractManager DialogueInteractMgr { get; private set; }

	[Play("奇波对战系统1", 403, EPlayPriority.Common)]
	public static KiboDuelSystemManager KiboDuelSystemMgr { get; private set; }

	[Play("奇波对战系统2", 406, EPlayPriority.Common)]
	public static KiboDuelSystemSceneManager KiboDuelSystemSceneMgr { get; private set; }

	[Play("巢穴", 408, EPlayPriority.Common)]
	public static NestCoopManager NestCoopMgr { get; private set; }

	[Play("通用组队模块", 411, EPlayPriority.Common)]
	public static MultiComTeamManager MultiTeamMgr { get; private set; }

	[Play("集合模块", 414, EPlayPriority.Common)]
	public static IntegrateManager IntegrateMgr { get; private set; }

	[Play("背包模块", 417, EPlayPriority.Common)]
	public static BagManager BagMgr { get; private set; }

	[Play("灵子模块", 420, EPlayPriority.Common)]
	public static SoulEssenceManager SoulEssenceMgr { get; private set; }

	[Play("装备模块", 423, EPlayPriority.Common)]
	public static AccessoryManager AccessoryMgr { get; private set; }

	[Play("道具模块", 426, EPlayPriority.Common)]
	public static ItemManager ItemMgr { get; private set; }

	[Play("优先级队列", 429, EPlayPriority.Common)]
	public static PriorityQueueManager PriorityQueueManager { get; private set; }

	[Play("Flymsg", 432, EPlayPriority.Common)]
	public static FlymsgManager FlymsgManager { get; private set; }

	[Play("神兽发现左插提示", 435, EPlayPriority.Common)]
	public static MythicalPetFlymsgManager MythicalPetFlymsgMgr { get; private set; }

	[Play("聊天模块", 438, EPlayPriority.Common)]
	public static ChatManager ChatMgr { get; private set; }

	[Play("worldArea", 441, EPlayPriority.Common)]
	public static AreaManager areaManager { get; private set; }

	[Play("炸弹水花", 444, EPlayPriority.Common)]
	public static PopperPartyMgr popperPartyMgr { get; private set; }

	[Play("特殊怪物相遇hud管理", 447, EPlayPriority.Common)]
	public static SpecialMonsterHudManager SpecialMonsterHudManager { get; private set; }

	[Play("深渊管理器", 450, EPlayPriority.Common)]
	public static AbbysManager abbysManager { get; private set; }

	[Play("抽卡模块", 453, EPlayPriority.Common)]
	public static GachaManager GachaMgr { get; private set; }

	[Play("奇波擂台系统", 456, EPlayPriority.Common)]
	public static KiboArenaSystemManager KiboArenaSystemMgr { get; private set; }

	[Play("养成剧本", 459, EPlayPriority.Common)]
	public static ScenarioManager scenarioManager { get; private set; }

	[Play("通用时间", 462, EPlayPriority.Common)]
	public static CommonTimeManager CommonTimeManager { get; private set; }

	[Play("奖励弹窗", 465, EPlayPriority.Common)]
	public static RewardManager RewardManager { get; private set; }

	[Play("副本时间记录", 468, EPlayPriority.Common)]
	public static PlayTimerManager PlayTimerManager { get; private set; }

	[Play("委托", 471, EPlayPriority.Common)]
	public static DungeonEntrustManager DungeonEntrustManager { get; private set; }

	[Play("深渊管理器", 473, EPlayPriority.Common)]
	public static AbyssManager abyssMgr { get; private set; }

	[Play("养成试炼管理器", 476, EPlayPriority.Common)]
	public static CulTrialManager culTrialMgr { get; private set; }

	[Play("快捷道具模块", 479, EPlayPriority.Common)]
	public static QuickItemManager QuickItemMgr { get; private set; }

	[Play("送礼相关模块", 482, EPlayPriority.Common)]
	public static GiftManager giftMgr { get; private set; }

	[Play("引导模块", 485, EPlayPriority.Common)]
	public static GuideManager guideMgr { get; private set; }

	[Play("多人同屏主城", 488, EPlayPriority.Common)]
	public static MultiPlayerCityMgr MultiPlayerCityMgr { get; private set; }

	[Play("商城", 491, EPlayPriority.Common)]
	public static MallManager MallMgr { get; private set; }

	[Play("托管战斗", 494, EPlayPriority.Common)]
	public static ManagedBattleManger ManagedBattleMgr { get; private set; }

	[Play("设置", 497, EPlayPriority.Common)]
	public static SettingManager SettingManager { get; private set; }

	[Play("跳转", 500, EPlayPriority.Common)]
	public static JumpManager JumpMgr { get; private set; }

	[Play("好友", 503, EPlayPriority.Common)]
	public static FriendManager FriendManager { get; private set; }

	[Play("MainCity左侧任务栏走焦", 507, EPlayPriority.Common)]
	public static MainCityLeftHudFocusManager LeftHudFocusMgr { get; private set; }

	[Play("周年庆回顾", 510, EPlayPriority.Common)]
	public static AnniversaryManager AnniversaryManager { get; private set; }

	[Play("奇波跟随管理器", 513, EPlayPriority.Common)]
	public static KiboFollowManager kiboFollowManager { get; private set; }

	[Play("奇波大量生成管理器", 516, EPlayPriority.Common)]
	public static KiboAreaManager KiboAreaManager { get; private set; }

	[Play("结算门控", 519, EPlayPriority.Common)]
	public static SettlementManager SettlementMgr { get; private set; }

	[Play("待机系统", 522, EPlayPriority.Common)]
	public static StandbyPlay StandbyMgr { get; private set; }

	[Play("场景层显隐", 525, EPlayPriority.Common)]
	public static WorldSceneLayerManager SceneLayerMgr { get; private set; }

	public static AzurWorld Create()
	{
		if (m_Instance != null)
		{
			MJLog.LogError("蓝色星原已经启动了");
			return Instance;
		}
		m_Instance = new AzurWorld();
		return m_Instance;
	}

	public void CreateWorld()
	{
		if (!WorldCreated)
		{
			_worldNodes = new Dictionary<string, AzurNode>();
			Play = new AzurPlay();
			Play.Init();
			InitWorldNode();
			WorldCreated = true;
		}
	}

	private void InitWorldNode()
	{
		GameObject gameObject = new GameObject("AzurWorld");
		_worldRoot = gameObject.transform;
		CreateNode("[Node-Undefined]");
		CreateNode("[Node-NPC]");
		CreateNode("[Node-Enemy]");
		CreateNode("[Node-Item]");
		CreateNode("[Node-BreakableItem]");
		CreateNode("[Node-Enviroment]");
		CreateNode("[Node-BattleMonster]");
		CreateNode("[Node-PlayerBeta]");
		CreateNode("[Node-Playable]");
		CreateNode("[Node-RandomEvt]");
		CreateNode("[Node-EnemyGroup]");
		CreateNode("[Node-STPNode]");
		CreateNode("[Node-EMPNode]");
		CreateNode("[Node-EEPNode]");
		CreateNode("[Node-AirWall]");
		CreateNode("[Node-TaskTarget]");
		CreateNode("[Node-BattleField]");
		CreateNode("[Node-Story]");
		CreateNode("[Node-Player]");
		CreateNode("[Node-OtherPlayer]");
		CreateNode("[World-PlayerPetNode]");
		CreateNode("[World-OtherPlayerPetNode]");
		CreateNode("[Node-Preparing]");
		CreateNode("[Node-Cache]");
		CreateNode("[Node-HomeDorm]");
		CreateNode("[Node-Photo]");
		CreateNode("[Node-WorldArea]");
	}

	private void CreateNode(string name)
	{
		if (!_worldNodes.ContainsKey(name))
		{
			AzurNode azurNode = null;
			azurNode = name switch
			{
				"[Node-TaskTarget]" => new AzurTaskNode(), 
				"[Node-BreakableItem]" => new AzurBreakItemNode(), 
				"[Node-Playable]" => new AzurPlayableNode(), 
				"[Node-Preparing]" => new AzurPrepareNode(), 
				"[Node-Item]" => new AzurItemNode(), 
				_ => new AzurNode(), 
			};
			azurNode.Init(name);
			azurNode.transform.SetParent(_worldRoot);
			_worldNodes.Add(name, azurNode);
		}
	}

	public void Destroy()
	{
		WorldCreated = false;
		IsExiting = true;
		Play.Dispose();
		Play = null;
		foreach (AzurNode value in _worldNodes.Values)
		{
			value.Destroy();
		}
		_worldNodes.Clear();
		_worldNodes = null;
		_worldNodeHides?.Clear();
		_worldNodeHides = null;
		_worldNodeViewHides?.Clear();
		_worldNodeViewHides = null;
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(_worldRoot.gameObject);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(_worldRoot.gameObject);
		}
		_worldRoot = null;
		IsExiting = false;
		if (m_Instance == this)
		{
			m_Instance = null;
		}
	}

	[BlackList]
	public void EnterWorld()
	{
		if (!inGame)
		{
			worldTimer = new Timer();
			service = new SceneService();
			service.Create();
			CreatePlays();
			ModuleBattleEventDispatcher.instance?.OnPlayerMgrReady();
			proxyCenter = new ProxyManager();
			proxyCenter.Create();
			LogicUpdateCtrl.Instance.AddLogicUpdate(OnUpdate);
			LogicUpdateCtrl.Instance.AddRenderUpdate(OnRenderUpdate);
			GameTime.Start();
			LuaManager.DoString("G_Launcher:requireGamePlay()");
			Lens.Gameplay.Modules.BigWorld.WorldProxy.GetInstance().EnterGame();
			inGame = true;
			_updateStep = EAzurWorldUpdateStep.GameTime;
		}
	}

	public void Exit()
	{
		if (inGame)
		{
			proxyCenter.DisposeCurProxy();
			LuaManager.DoString("G_Launcher:dispose()");
			inGame = false;
			BaseFlowArgs baseFlowArgs = GameFlow.pool.FetchFlowArgs<BaseFlowArgs>();
			baseFlowArgs.onFlowStart = OnExit;
			GameFlow.StartFlow(EFlowType.LogoutGame, baseFlowArgs);
		}
	}

	private void OnExit()
	{
		LogicUpdateCtrl.Instance.RemoveLogicUpdate(OnUpdate);
		LogicUpdateCtrl.Instance.RemoveRenderUpdate(OnRenderUpdate);
		IsExiting = true;
		proxyCenter.DisposeCurProxy();
		Play.DisposeAllPlays();
		GameTime.Reset();
		WorldHelper.ClearForbidBattleSourceType();
		WorldAdapter.ExitGame();
		Lens.Gameplay.Modules.BigWorld.WorldProxy.GetInstance().ExitGame();
		proxyCenter.Dispose();
		proxyCenter = null;
		service.Dispose();
		service = null;
		IsExiting = false;
		worldTimer.Clear();
		worldTimer = null;
		if (_worldNodeHides != null)
		{
			_worldNodeHides.Clear();
			_worldNodeHides = null;
		}
		_worldNodeViewHides?.Clear();
		_worldNodeViewHides = null;
		if (_worldNodes == null)
		{
			return;
		}
		foreach (KeyValuePair<string, AzurNode> worldNode in _worldNodes)
		{
			worldNode.Value.SetViewActive(viewActive: true);
			worldNode.Value.SetActive(active: true);
		}
	}

	private void OnUpdate(UpdateMonitor monitor)
	{
		if (!inGame)
		{
			return;
		}
		long num = monitor.ExecutableTicks;
		if (_updateStep == EAzurWorldUpdateStep.GameTime)
		{
			GameTime.Update();
			_updateStep = EAzurWorldUpdateStep.AzurPlayUpdate;
			num = monitor.ExecutableTicks - monitor.RunningTicks;
			if (num <= 0)
			{
				monitor.complete = false;
				return;
			}
		}
		if (_updateStep == EAzurWorldUpdateStep.AzurPlayUpdate)
		{
			if (!Play.Update(num))
			{
				monitor.complete = false;
				return;
			}
			_updateStep = EAzurWorldUpdateStep.Proxy;
			num = monitor.ExecutableTicks - monitor.RunningTicks;
			if (num <= 0)
			{
				monitor.complete = false;
				return;
			}
		}
		if (_updateStep == EAzurWorldUpdateStep.Proxy)
		{
			proxyCenter.Update();
			_updateStep = EAzurWorldUpdateStep.AzurPlayWorldUpdate;
			num = monitor.ExecutableTicks - monitor.RunningTicks;
			if (num <= 0)
			{
				monitor.complete = false;
				return;
			}
		}
		if (WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			_updateStep = EAzurWorldUpdateStep.GameTime;
			return;
		}
		if (_updateStep == EAzurWorldUpdateStep.AzurPlayWorldUpdate)
		{
			Play.WorldUpdate(num);
			_updateStep = EAzurWorldUpdateStep.Other;
			num = monitor.ExecutableTicks - monitor.RunningTicks;
			if (num <= 0)
			{
				monitor.complete = false;
				return;
			}
		}
		if (_updateStep == EAzurWorldUpdateStep.Other)
		{
			VarList.AutoRelease();
		}
		_updateStep = EAzurWorldUpdateStep.GameTime;
	}

	private void OnRenderUpdate()
	{
		GameTime.RenderUpdate();
		if (!WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			worldTimer.Update(TimeManager.globalTime);
		}
	}

	public Transform GetWorldNode(string nodeName)
	{
		if (_worldNodes.TryGetValue(nodeName, out var value))
		{
			return value.transform;
		}
		return null;
	}

	public AzurNode GetAzurNode(string nodeName)
	{
		if (_worldNodes != null && _worldNodes.TryGetValue(nodeName, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetEntityAttachToNode(EntityHandle handle, string nodeName, bool setParent = true)
	{
		if (_worldNodes.TryGetValue(nodeName, out var value))
		{
			value.AttachToNode(handle, setParent);
		}
	}

	public void SetWorldInstanceAttachToNode(WorldInstance worldInstance, string nodeName, bool setParent = true)
	{
		if (_worldNodes.TryGetValue(nodeName, out var value))
		{
			value.AttachToNode(worldInstance, setParent);
		}
	}

	public void SetGameObjectAttachToNode(GameObject go, string nodeName, bool setParent = true)
	{
		if (_worldNodes.TryGetValue(nodeName, out var value))
		{
			value.AttachToNode(go, setParent);
		}
	}

	public void SetEntityDeattach(int entityId, string nodeName, bool refresh = true)
	{
		if (_worldNodes.TryGetValue(nodeName, out var value))
		{
			value.Deattach(entityId, refresh);
		}
	}

	public void SetWorldInstanceDetachFrom(WorldInstance worldInstance, string nodeName, bool refresh = true)
	{
	}

	public void SetGameobjectDeattach(GameObject go, string nodeName)
	{
		if (_worldNodes.TryGetValue(nodeName, out var value))
		{
			value.Deattach(go);
		}
	}

	public void SetNodeVisible(string nodeName, bool visible, int nodeType)
	{
		SetNodeVisible(nodeName, visible, (WorldConst.EAzurWorldNodeHideType)nodeType);
	}

	public void SetNodeVisible(string nodeName, bool visible, WorldConst.EAzurWorldNodeHideType nodeType = WorldConst.EAzurWorldNodeHideType.LuaHideScene)
	{
		if (_worldNodeHides == null)
		{
			_worldNodeHides = new Dictionary<string, int>();
		}
		int valueOrDefault = _worldNodeHides.GetValueOrDefault(nodeName, 0);
		valueOrDefault = ((!visible) ? (valueOrDefault | (1 << (int)nodeType)) : (valueOrDefault & ~(1 << (int)nodeType)));
		_worldNodeHides.set_Item(nodeName, valueOrDefault);
		visible = valueOrDefault == 0;
		_worldNodes.get_Item(nodeName).SetActive(visible);
	}

	public void SetNodeVisibleForView(string nodeName, bool visible, WorldConst.EAzurWorldNodeHideType nodeType = WorldConst.EAzurWorldNodeHideType.LuaHideScene)
	{
		if (_worldNodeViewHides == null)
		{
			_worldNodeViewHides = new Dictionary<string, int>();
		}
		int valueOrDefault = _worldNodeViewHides.GetValueOrDefault(nodeName, 0);
		valueOrDefault = ((!visible) ? (valueOrDefault | (1 << (int)nodeType)) : (valueOrDefault & ~(1 << (int)nodeType)));
		_worldNodeViewHides.set_Item(nodeName, valueOrDefault);
		_worldNodes.get_Item(nodeName).SetViewActive(valueOrDefault == 0);
	}

	public void SetAllNodeVisible(bool visible, WorldConst.EAzurWorldNodeHideType nodeType = WorldConst.EAzurWorldNodeHideType.LuaHideScene)
	{
		bool flag = !visible && IsMulitPlayerOnlineMode;
		foreach (string key in _worldNodes.Keys)
		{
			if (visible)
			{
				SetNodeVisibleForView(key, visible: true, nodeType);
				SetNodeVisible(key, visible: true, nodeType);
			}
			else if (flag)
			{
				SetNodeVisibleForView(key, visible, nodeType);
			}
			else
			{
				SetNodeVisible(key, visible, nodeType);
			}
		}
	}

	public void PauseWorld()
	{
		if (WorldElapseMgr != null)
		{
			WorldElapseMgr.PauseWorld(ETimePauseTypeFlag.All);
		}
	}

	public void ResumeWorld()
	{
		if (WorldElapseMgr != null)
		{
			WorldElapseMgr.ResumeWorld(ETimePauseTypeFlag.All);
		}
	}

	private void CreatePlays()
	{
		foreach (PropertyInfo item in from p in typeof(AzurWorld).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			where Attribute.IsDefined(p, typeof(PlayAttribute))
			orderby p.GetCustomAttribute<PlayAttribute>().order
			select p)
		{
			PlayAttribute customAttribute = item.GetCustomAttribute<PlayAttribute>();
			BasePlay basePlay = Play.CreatePlayByType(item.PropertyType, customAttribute.describe, customAttribute.priority);
			item.SetValue(null, basePlay);
			basePlay.Create();
		}
		Play.InitAllPlays();
	}
}
