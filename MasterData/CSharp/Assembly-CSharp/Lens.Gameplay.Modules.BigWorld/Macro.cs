using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World.UnitMove;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using Lens.Gameplay.Setting;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class Macro
{
	public enum EForceSyncLayer
	{
		NULL = 0,
		Loading = 1,
		LoadFormation = 2,
		LoadPlayable = 4,
		Debug = int.MinValue
	}

	public enum EKiboDuelOptimizationFlag
	{
		ALL = -1,
		NONE,
		FloatingBar,
		AnimatorsUpdate
	}

	public enum EffectIgnoreFlag
	{
		None = 0,
		IgnorePriority = 1,
		IgnoreEffectBlockBullet = 4,
		IgnoreEffectBlockIndecator = 8,
		IgnoreEffectBlockWorldItem = 0x10
	}

	public enum ECacheManager
	{
		INVALID = -1,
		ModelManager
	}

	public class CancleMarkData
	{
		public ECacheManager eManager;

		public long hash;

		public int mark;

		public int minFrame;

		public int maxFrame;
	}

	public enum EBattleUISlot
	{
		FloatingBar,
		DamageText,
		BattleSubModule
	}

	public enum EBlockBattleUIFlag
	{
		ALL = -1,
		NONE = 0,
		FloatingBar = 1,
		DamageText = 2,
		BattleSubModule = 4
	}

	public enum EWorldDegradeSlot
	{
		SmartGC = 0,
		LoadThrottle = 1,
		MiniMapRefresh = 2,
		WorldStreaming = 3,
		AreaManagerAction = 1000,
		AreaManagerDetect = 1001,
		TaskManagerWaypoint = 1002,
		TaskManagerLogic = 1003,
		WorldInteractManager = 1004,
		PlayableUnitManager = 1005,
		EnemyGroupManager = 1006,
		STPManager = 1007,
		KiBoDuelSceneManager = 1008,
		WorldUnitGroupManager = 1009,
		PlayerManager = 1010,
		EMPManager = 1011,
		KiboRingSimulatorSceneManager = 1012,
		ConditionManager = 1013,
		PopperPartyMgr = 1014,
		EEPManager = 1015,
		RandomEventManager = 1016,
		KiboArenaSystemManager = 1017,
		WorldHudManager = 1018,
		LocalWeatherManager = 1019,
		WorldNpcMgr = 1020,
		PuzzleManager = 1021,
		NestCoopKiboDuelMgr = 1022,
		EcologyManager = 1023,
		KiboDuelArenaManager = 1024,
		DormProcessManager = 1025,
		MultiPlayerCityMgr = 1026,
		CommonAirWall = 2000,
		WorldItem = 2001,
		BreakableItem = 2002,
		RepairItem = 2003,
		StochasticTaskArea = 2004,
		WorldUnitBucketCommon = 2010,
		ComponentBucketCommon = 2301,
		WorldItemEntity = 3000,
		MonsterEntity = 3001,
		NpcEntity = 3002,
		WorldAISystem = 4000,
		WorldFSMSystem = 4001,
		Count = 5000
	}

	public enum EFramesOptType
	{
		AsyncCapsulecastManager,
		ModelManager,
		TimelineManager,
		GraphManager,
		EffectStreamLoadManager,
		EffectManager,
		BulletShootManager,
		FindPointManager,
		Mono,
		EntityManager,
		SkillConfigManager,
		AnimatorManager,
		TimelineConfigPreload,
		FsmManager,
		AnimatorTimelineManager,
		MountControlManager,
		CharacterControlManager,
		BakeAnimationManager,
		GhostEffectManager,
		GlobalEffectManager,
		CameraManager,
		Entity,
		BattleManager,
		SnapshotPropertyManager
	}

	public enum EStackElementType
	{
		[Header("火-150")]
		Fire = 150,
		[Header("雷-250")]
		Thunder = 250,
		[Header("冰-350")]
		Ice = 350,
		[Header("暗-450")]
		Dark = 450,
		[Header("木-550")]
		Wood = 550,
		[Header("土-650")]
		Earth = 650,
		[Header("风-750")]
		Wind = 750,
		[Header("水-850")]
		Aqua = 850,
		[Header("光-950")]
		Lumiere = 950
	}

	public class AzurQualityConfig<TValue>
	{
		private bool _active;

		private TValue _value;

		private Action<TValue> _callback;

		public TValue Value
		{
			get
			{
				return _value;
			}
			set
			{
				_value = value;
				if (_active)
				{
					_callback(_value);
				}
			}
		}

		public bool Active
		{
			get
			{
				return _active;
			}
			set
			{
				bool active = _active;
				_active = value;
				if (!active && _active)
				{
					_callback(_value);
				}
			}
		}

		public event Action<TValue> OnChange
		{
			add
			{
				if (_active)
				{
					value(_value);
				}
				_callback = (Action<TValue>)Delegate.Combine(_callback, value);
			}
			remove
			{
				_callback = (Action<TValue>)Delegate.Remove(_callback, value);
			}
		}

		public AzurQualityConfig(TValue _default, Action<TValue> callback)
		{
			_value = _default;
			_callback = (Action<TValue>)Delegate.Combine(_callback, callback);
		}
	}

	public static bool NEW_SKILL_UPDATE = false;

	public static bool BATTLE_FSM_MULTITHREAD_ENABLED = true;

	public static bool BATTLE_ANIMATOR_MULTITHREAD_ENABLED = false;

	public const bool DEVELOPMENT_BUILD = true;

	public const int commonElementId = 10000;

	public static bool BATTLE_GLOBAL_AI_ENABLED = true;

	public static bool BATTLE_GLOBAL_PARTICLE_ENABLED = true;

	public static bool OPEN_OLD_HEIGHT_MAP_MODE = false;

	public static bool OPEN_ENTITY_FRAMES_LOAD = true;

	public static bool MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING = false;

	public static bool MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING_MOBILE = true;

	public static bool OPEN_WAIT_EFFECT_LOAD_CREATEENTITY = ResStrategyMgr.preloadSkill.IsWaitEffectLoaded;

	public static bool OPEN_CREATE_EFFECT_PRE_INSTANCE = ResStrategyMgr.preloadSkill.PreloadEffect;

	public static bool EFFECT_ASYNC_INSTANTIATE = false;

	public static bool USE_NAV_MOVE_FOR_NPC = true;

	public static bool FAST_GROUND_FOR_NPC = false;

	public static bool SUB_OBJ_TEST = false;

	public static bool FORBID_PLAYER_INPUT = false;

	public static bool CLEAR_UN_MAKEUSE_EFFECT_POOL_HANDLE = true;

	public static bool OPEN_ASYNC_LOAD_CLIP = false;

	public static bool USE_WORLD_STUCK_CHANGE_DIR = false;

	public static bool OPEN_LOADINGSCENE_SYNC_LOAD = true;

	public static bool isLoadingSceneBlockFrames = false;

	public static bool isLoadingSceneBlockFrames_59 = true;

	public static bool isCutWorldTaskCostSummary = false;

	public static bool isLoadingSceneClearPool = false;

	public static bool isJumpAllLoadingGC = true;

	public static bool isUpdateSourceManualUpdate = true;

	public static bool isUpdateSourceToLogicUpdateCtrl = true;

	public static bool ASYNC_LOAD_TIMELINE = false;

	public static bool ASYNC_INST_TIMELINE = false;

	public static bool KIBO_VERSUS_AI_RUN_SERVICE = true;

	public static bool KIBO_RING_ASSET_ALL_LOAD = true;

	public static bool AdjustMonsterToGround = true;

	public static bool WaitTillGroundReady = false;

	public static bool FindSuggestGround = true;

	public static bool AutoCloseAOI = false;

	public static bool BATTLE_ATTR_STORE_OPT = false;

	public static bool CLASS_MANAGER_OPTIMIZATION_ENABLED = true;

	public static bool USE_SKILL_MODE = true;

	public static bool USE_DYNAMIC_ITEM_RENDERER = true;

	public static bool DUNGEON_PRELOAD = false;

	public static bool DUNGEON_WAVE_PRELOAD = true;

	public static bool EntityUpdateCalculateMaximumDeltaTime = true;

	private static int _forceSyncLoadAssetMask = 0;

	public static bool isInitEntityAsync = true;

	public static bool OPEN_LOAD_KIBO_CONTROL_SYNC = true;

	public static bool OPEN_INSTANTIATEASYNC = true;

	public static bool OPEN_LOADALLCLIP = false;

	public static bool OPEN_MODUPDATE = true;

	public static bool OPEN_WORLDITEMSILENCE = true;

	public static bool OPEN_DYNAMICFRAMESUPDATEBATCH = true;

	public static bool OPEN_EFFECTPRIORITYBLOCK = false;

	public static int DEBUG_AllSkillCDMultiValue = 0;

	public static bool OPEN_ManualCrash = false;

	public static bool OPEN_DETAIL_PROFILER = false;

	private static bool _OPEN_ENTITY_PROFILER_MARKER = false;

	private static bool _OPEN_ENTITY_MANUAL_UPDATE = true;

	private static int _OPEN_ModEntity = 1;

	public static bool USE_MOD_ENTITY_NO_CLOSURE = true;

	public static bool OPEN_KIBO_SIMPLE_TERRAIN = true;

	public static int DEBUG_KiboDuelOptimizationMask = 0;

	public static bool OPEN_BLOCKEFFECTGET = false;

	public static bool OPEN_BLOCKBUFFEFFECT = false;

	public static bool OPEN_BLOCKHITEFFECT = false;

	public static bool OPEN_BLOCKWORLDITEM = false;

	public static bool OPEN_BLOCK_SET_STORY_FRAMERATE = false;

	public static bool OPEN_LogicUpdateBreakByEntity = false;

	public static bool OPEN_MAINCONTROL_BLOCKEFFECT = false;

	public static bool OPEN_PET_BLOCKEFFECT = false;

	public static float EFFECT_OPTPERCENT = 1f;

	public static bool EFFECT_LOW_STATE = false;

	public static bool MONSTER_EFFECT_LOW_QUALITY = true;

	public static bool EFFECT_MID_STATE = false;

	public static bool EFFECT_HIGH_STATE = false;

	public static bool EFFECT_PREF_STATE = false;

	public static bool USE_NEW_EFFECTMANAGER = false;

	public static List<Vector3Int> debugCancleEntityList = new List<Vector3Int>();

	public static List<CancleMarkData> debugCancleMarkList = new List<CancleMarkData>();

	public static int OPEN_BloackBattleUIMask = 0;

	public static bool OPEN_WORLD_BATTLE_DEGRADE = true;

	public static bool BLOCK_MONSTER_BATTLE_AI = false;

	public static string languageAbbrev = "SC";

	public static bool log = false;

	public static int timeScale = 1;

	public static bool drawPath = false;

	public const string UNIT_GROUP_CONFIG_PATH = "Config/Battle/Formations/";

	public static bool IsRePlay = false;

	public static bool IsRecordFrameData = false;

	public static bool IsBattleSimulator = false;

	public static bool IsLevelSimulator = false;

	public static bool IsKiboDuelSimulator = false;

	public static bool IsKiboRingSimulator = false;

	public static bool IsSkipCreatePlayer = false;

	public static bool DontCreateMainUI = false;

	public static bool IsAirTravel = false;

	public static bool IsTemporarilyUnlockFly = false;

	public const EFormationBattleStateType DEFAULT_BATTLE_STATE = EFormationBattleStateType.Engage;

	public static bool IsProfilerMode = false;

	public static bool OpenMemoryCheck = false;

	public static bool isDebugFindPoint = false;

	public static bool DEBUG_TRANSLATE_BEHAVIOR_V2_RANDOM_POS = false;

	public static bool isDebugMode = false;

	public static bool useDebugCMD = true;

	public static bool useNewEnterBattle = true;

	public static bool isTeamBattle = false;

	public static bool showPlayerDamageText = true;

	public static bool showSoliderDamageText = true;

	public static bool isFormationObjectActive = true;

	public static int AICastSkillType = 4;

	public static EGameControlType GameControlType = EGameControlType.FirstPerspective;

	public static bool isAutoTestBattle = false;

	public static bool isCollectCount = false;

	public static int numWorkers = 1;

	public static long funcIndex = 1L;

	public static int funcIndex1 = 1;

	public static bool isMonoCecil = true;

	public static bool useAvatarHero = true;

	public static bool behaviorTreeDebug = false;

	public static bool displayCollisionCheckBox = false;

	public static bool displayBulletMovePath = false;

	public static bool open_bullet_debug_info = false;

	public static bool displayPlayerTargetSelectionDebugLog = false;

	public static bool displayServerSkillTarget = false;

	public static bool gmOpenForbidFlyArea = false;

	public static bool timelineBehaivorSoft = true;

	public static bool timelineBehaivorToArray = true;

	public static int fxLayer = LayerMask.NameToLayer("Fx");

	public static int timeLineLayer = LayerMask.NameToLayer("Timeline");

	public static int hiddenLayer = LayerMask.NameToLayer("Hidden");

	public static string mountFlyWaterEffect = "pre_forward_f_ride_jll_water";

	public static string mountFlyWaterCamEffect = "pre_camera_water";

	public static int PET_COMBOBREAK_THRESHOLD_FORMULA = 223;

	public static bool SkillEditorLoadAsset = true;

	public static bool SkillEditorSaveAsset = true;

	public static bool openRVO = true;

	public const int PET_TEMPLATE_DIFFICULTY_ID = 5001001;

	public static bool openAIControlMove = false;

	public static bool IgnoreMountSatiety = false;

	public static bool NotAllowMountRoulette = false;

	public static bool NotAllowMount = false;

	private static bool m_isPause = false;

	public static bool OPEN_NPC_OPTIMIZATION = true;

	public static bool OPEN_KIBOLEITAI_PRELOAD_TEST = false;

	public static bool OPEN_SKILL_MOVE_OPTIMIZATION = true;

	public static bool OPEN_INJECT_TO_TARGET_KEYFRAME_SORT_OPTIMIZATION = true;

	public static bool OPEN_INJECT_TO_TARGET_KEYFRAME_ELEMENT_OPTIMIZATION = true;

	public static bool OPEN_BAKE_EFFECT_BONE_OFFEST = true;

	public static bool LastPostRemoveEntityWithEntityId = true;

	public static bool PERLOAD_BREAK_RECORD = false;

	public static bool OPEN_OBSTACLECROSSING = true;

	public static bool OPEN_FREEZE_FRAME_EFFECT_TIMESCALE_OPTIMIZATION = true;

	public static bool EFFECT_AUTO_PLAY_OPTIMIZATION = false;

	public static bool BULLET_EFFECT_UPDATE_STAGGER = true;

	public static bool EFFECT_FORCE_SIMULATE_OPTIMIZATION = false;

	public static bool EFFECT_FORCE_SIMULATE_SKIP_FRAMES = true;

	public static bool TIMELINE_AUTO_PLAY = false;

	private static bool m_ENABLE_PLAYABLE_ANIMATOR = true;

	public static bool OPEN_OBSTACLECROSSING_SYNC = true;

	private static bool _openManualUpdate = true;

	private static bool _openEffectLodOptimization = false;

	private static readonly List<IManualUpdateModeListener> s_ManualUpdateModeListeners = new List<IManualUpdateModeListener>(1024);

	private static readonly List<IManualUpdateModeListener> s_ManualUpdateModeNotifyBuffer = new List<IManualUpdateModeListener>(1024);

	private static bool s_NotifyingManualUpdateMode;

	public static bool _OPEN_MANUALUPDATE_FullScan = false;

	public static bool _OPEN_MANUALUPDATE_Lod = true;

	private static float _LOGIC_MAX_FRAMERATE = 15f;

	public static bool MONSTER_SKILL_BATTLE_PRELOAD = false;

	public static bool MONSTER_SKILL_DISTANCE_PRELOAD = false;

	public static bool ENTITY_WAIT_ANIMATION_LOADED = ResStrategyMgr.preloadSkill.IsWaitAnimLoaded;

	public static bool DRAW_COLLIDER_TRIGGER = false;

	public static bool FADE_LOG = false;

	public static bool OPEN_ENTITY_REMOVE_LOGERROR = false;

	public static bool AOI_MATOPT_STATUS = false;

	public static bool SKILL_OPT_VALUE = false;

	public static bool BATTLEMEMORY_OPT_VALUE = false;

	public static bool OPEN_RECORD_LOG = false;

	public static bool IsDpsLogListening = false;

	public static bool MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT
	{
		get
		{
			if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity() && GameSettingManager.GetSettingValue(SettingType.OpenMultiPlayerEffect, defaultValue: false))
			{
				return true;
			}
			if (Application.isMobilePlatform)
			{
				return MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING_MOBILE;
			}
			return MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING;
		}
	}

	public static bool MULTI_DISABLE_OTHER_PLAYER_PET_MODEL => GameSettingManager.GetSettingValue(SettingType.OpenMultiPlayerPetModel, defaultValue: false);

	public static int forceSyncLoadAssetMask
	{
		get
		{
			return _forceSyncLoadAssetMask;
		}
		set
		{
			_forceSyncLoadAssetMask = value;
			if (RuntimeConfigurationManager.IsCloudGame)
			{
				_forceSyncLoadAssetMask = ACF.ClearFlag(_forceSyncLoadAssetMask, 1);
			}
			if (ACF.HasFlag(_forceSyncLoadAssetMask, 1))
			{
				AzurAssets.ForceSyncLoadAsset = true;
			}
			else
			{
				AzurAssets.ForceSyncLoadAsset = false;
			}
		}
	}

	public static bool isForceSyncLoadAsset => forceSyncLoadAssetMask != 0;

	public static bool OPEN_ENTITY_PROFILER_MARKER
	{
		get
		{
			return _OPEN_ENTITY_PROFILER_MARKER;
		}
		set
		{
			_OPEN_ENTITY_PROFILER_MARKER = value;
		}
	}

	public static bool OPEN_ENTITY_MANUAL_UPDATE
	{
		get
		{
			return _OPEN_ENTITY_MANUAL_UPDATE;
		}
		set
		{
			_OPEN_ENTITY_MANUAL_UPDATE = value;
			if (value)
			{
				foreach (EntityHandle item in EntityManager.GetAllAliveEntity())
				{
					item.entity?.InitManualUpdateSystem();
				}
				return;
			}
			foreach (EntityHandle item2 in EntityManager.GetAllAliveEntity())
			{
				item2.entity?.ClearManualUpdateSystem();
			}
		}
	}

	public static int OPEN_ModEntity
	{
		get
		{
			return _OPEN_ModEntity;
		}
		set
		{
			_OPEN_ModEntity = value;
			EntityManager.RefreshModEntityStateAll();
		}
	}

	public static bool isPause
	{
		get
		{
			return m_isPause;
		}
		set
		{
			m_isPause = value;
			if (m_isPause)
			{
				Time.timeScale = 0f;
			}
			else
			{
				Time.timeScale = 1f;
			}
		}
	}

	public static bool EFFECT_SIMULATE_OPTIMIZATION => EFFECT_AUTO_PLAY_OPTIMIZATION | KiboDuelAPI.IsInKiBoDuel() | EFFECT_FORCE_SIMULATE_OPTIMIZATION;

	public static bool ENABLE_PLAYABLE_ANIMATOR
	{
		get
		{
			return m_ENABLE_PLAYABLE_ANIMATOR;
		}
		set
		{
			m_ENABLE_PLAYABLE_ANIMATOR = value;
			foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
			{
				AliveEntity entity = allEntity.GetEntity<AliveEntity>();
				if (entity != null && entity.data != null && !(entity.data.animator == null))
				{
					Animator component = entity.data.animator.GetComponent<Animator>();
					if (component != null)
					{
						component.enabled = m_ENABLE_PLAYABLE_ANIMATOR;
					}
				}
			}
		}
	}

	public static bool OPEN_EFFECT_LOD_OPTIMIZATION
	{
		get
		{
			return _openEffectLodOptimization;
		}
		set
		{
			if (_openEffectLodOptimization != value)
			{
				_openEffectLodOptimization = value;
				EffectLODTool.RefreshOptimizationRegistration(value);
			}
		}
	}

	public static bool _OPEN_MANUALUPDATE
	{
		get
		{
			return _openManualUpdate;
		}
		set
		{
			if (_openManualUpdate != value)
			{
				_openManualUpdate = value;
				NotifyManualUpdateModeChanged(value);
			}
		}
	}

	public static bool HEAD_MONO_OPT
	{
		get
		{
			return _OPEN_MANUALUPDATE;
		}
		set
		{
			_OPEN_MANUALUPDATE = value;
		}
	}

	public static bool HEAD_MONO_OPT_UseManualUpdateLod
	{
		get
		{
			return _OPEN_MANUALUPDATE_Lod;
		}
		set
		{
			_OPEN_MANUALUPDATE_Lod = value;
		}
	}

	public static float LOGIC_MAX_FRAMERATE
	{
		get
		{
			return _LOGIC_MAX_FRAMERATE;
		}
		set
		{
			float lOGIC_MAX_FRAMERATE = _LOGIC_MAX_FRAMERATE;
			_LOGIC_MAX_FRAMERATE = value;
			if (lOGIC_MAX_FRAMERATE == 0f && value > 0f)
			{
				if (AzurWorld.worldUnitMgr == null)
				{
					return;
				}
				{
					foreach (AzurUnit allUnit in AzurWorld.worldUnitMgr.GetAllUnits())
					{
						allUnit.GetComponent<UnitMoveComponent>()?.SetLogicFrameEnable(enable: true);
					}
					return;
				}
			}
			if (!(lOGIC_MAX_FRAMERATE > 0f) || value != 0f || AzurWorld.worldUnitMgr == null)
			{
				return;
			}
			foreach (AzurUnit allUnit2 in AzurWorld.worldUnitMgr.GetAllUnits())
			{
				allUnit2.GetComponent<UnitMoveComponent>()?.SetLogicFrameEnable(enable: false);
			}
		}
	}

	public static bool MOUNT_PRELOAD => ResStrategyMgr.preloadSkill.PreloadMount;

	public static bool MOUNT_FLY_PRELOAD => ResStrategyMgr.preloadSkill.PreloadFlyMount;

	public static bool BULLET_PRELOAD => ResStrategyMgr.preloadSkill.PreloadBullet;

	public static bool SUMMONED_PRELOAD => ResStrategyMgr.preloadSkill.PreloadSummoned;

	public static void DebugCancleEntity(int id, int minFrame = 0, int maxFrame = 0)
	{
		debugCancleEntityList.Add(new Vector3Int(id, minFrame, maxFrame));
	}

	public static void DebugCancleMark(ECacheManager _eManager, long _hash, int _mark, int _minFrame = 0, int _maxFrame = 0)
	{
		if (_minFrame == 0 && _maxFrame == 0)
		{
			if (_eManager == ECacheManager.ModelManager)
			{
				ModelManager.UnmarkReference(_hash, _mark);
			}
			return;
		}
		debugCancleMarkList.Add(new CancleMarkData
		{
			eManager = _eManager,
			hash = _hash,
			mark = _mark,
			minFrame = _minFrame,
			maxFrame = _maxFrame
		});
	}

	public static void AddManualUpdateModeListener(IManualUpdateModeListener listener)
	{
		try
		{
			if (listener != null && listener.ManualUpdateModeListenerIndex < 0)
			{
				listener.ManualUpdateModeListenerIndex = s_ManualUpdateModeListeners.Count;
				s_ManualUpdateModeListeners.Add(listener);
			}
		}
		finally
		{
		}
	}

	public static void RemoveManualUpdateModeListener(IManualUpdateModeListener listener)
	{
		try
		{
			if (listener == null)
			{
				return;
			}
			int manualUpdateModeListenerIndex = listener.ManualUpdateModeListenerIndex;
			if (manualUpdateModeListenerIndex < 0 || manualUpdateModeListenerIndex >= s_ManualUpdateModeListeners.Count || s_ManualUpdateModeListeners.get_Item(manualUpdateModeListenerIndex) != listener)
			{
				return;
			}
			int num = s_ManualUpdateModeListeners.Count - 1;
			if (manualUpdateModeListenerIndex != num)
			{
				IManualUpdateModeListener manualUpdateModeListener = s_ManualUpdateModeListeners.get_Item(num);
				s_ManualUpdateModeListeners.set_Item(manualUpdateModeListenerIndex, manualUpdateModeListener);
				if (manualUpdateModeListener != null)
				{
					manualUpdateModeListener.ManualUpdateModeListenerIndex = manualUpdateModeListenerIndex;
				}
			}
			s_ManualUpdateModeListeners.RemoveAt(num);
			listener.ManualUpdateModeListenerIndex = -1;
		}
		finally
		{
		}
	}

	private static void NotifyManualUpdateModeChanged(bool isOpen)
	{
		if (s_NotifyingManualUpdateMode)
		{
			return;
		}
		s_NotifyingManualUpdateMode = true;
		try
		{
			s_ManualUpdateModeNotifyBuffer.Clear();
			s_ManualUpdateModeNotifyBuffer.AddRange(s_ManualUpdateModeListeners);
			for (int i = 0; i < s_ManualUpdateModeNotifyBuffer.Count; i++)
			{
				IManualUpdateModeListener manualUpdateModeListener = s_ManualUpdateModeNotifyBuffer.get_Item(i);
				if (manualUpdateModeListener != null && manualUpdateModeListener.ManualUpdateModeListenerIndex >= 0 && (!(manualUpdateModeListener is UnityEngine.Object obj) || !(obj == null)))
				{
					try
					{
						manualUpdateModeListener.OnManualUpdateModeChanged(isOpen);
					}
					catch (Exception ex)
					{
						MJLog.LogError("[Macro] OnManualUpdateModeChanged 失败: {0}\n{1}", ex.Message, ex.StackTrace);
					}
				}
			}
		}
		finally
		{
			s_ManualUpdateModeNotifyBuffer.Clear();
			s_NotifyingManualUpdateMode = false;
		}
	}
}
