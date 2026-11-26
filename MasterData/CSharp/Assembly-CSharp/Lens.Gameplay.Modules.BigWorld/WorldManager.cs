using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.AssetLoadTest;
using Azur.Gameplay.Log;
using Azur.Gameplay.PhysicsSimulation;
using Cinemachine;
using Gameplay.Utility;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Manager.GamepadLight;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldManager : Singleton<WorldManager>
{
	public class ModUpdate
	{
		public int updateInterval;

		public Macro.EFramesOptType optType;

		public readonly Action updateAction;

		public readonly int originInterval;

		public readonly int rndValue;

		public List<Macro.EFramesOptType> ignoreList = new List<Macro.EFramesOptType>();

		public ModUpdate(Action update, int interval, Macro.EFramesOptType type)
		{
			optType = type;
			updateAction = update;
			originInterval = interval;
			updateInterval = GetUpdateInterval(interval);
			if (updateInterval > 1)
			{
				rndValue = UnityEngine.Random.Range(0, updateInterval);
			}
		}

		public void ChangeInterval()
		{
			if (ignoreList.Contains(optType))
			{
				updateInterval = originInterval;
			}
			else
			{
				updateInterval = GetUpdateInterval(originInterval);
			}
		}
	}

	private class CameraLerpSystem
	{
		public void LateUpdate()
		{
			CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
			if (!(mainCameraBrain == null) && mainCameraBrain.gameObject.activeSelf && mainCameraBrain.enabled)
			{
				mainCameraBrain.ManualUpdate();
			}
		}
	}

	public class WorldManagerLogicUpdateContex
	{
		public enum EProgress
		{
			BEGIN = 0,
			em_m_entityManager_LogicUpdate = BEGIN,
			em_m_modelManager_2_m_findPointManager = 1,
			em_m_visualizeDebugManager = 2,
			em_m_attackTokenManager_2_m_battleManager = 3,
			em_m_strippedManager_2_m_freezeManager = 4,
			em_m_floatingBarManager_2_m_battleGuideManager = 5,
			em_m_runFSMManager_2_m_groupMoveManager = 6,
			em_m_physicsSimulationManager = 7,
			em_m_azurBehaviours = 8,
			FINISH = 9
		}

		public readonly LiteStopwatch stopwatch = new LiteStopwatch();

		public int lastBeginFrame;

		public int curBeginFrame;

		public EProgress progress;

		public int subProgress;

		private static bool _IsRingUpdateAble(EProgress _progress)
		{
			bool result = false;
			if (_progress == EProgress.BEGIN)
			{
				result = true;
			}
			return result;
		}

		public bool CheckCurProgressRingUpdate()
		{
			int num;
			if (lastBeginFrame != 0 && lastBeginFrame == curBeginFrame)
			{
				num = (_IsRingUpdateAble(progress) ? 1 : 0);
				if (num == 0)
				{
					stopwatch.Stop();
				}
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}
	}

	public struct LogicUpdateRequest
	{
		public long availableTicks;

		public bool logicFramerateEnabled;

		public uint logicFramerateActiveRound;

		public bool logicFramerateWaitingCompletionCredit;
	}

	public struct LogicUpdateResult
	{
		public LogicUpdateSliceState sliceState;

		public bool roundFinished;

		public long roundCostTicks;
	}

	public enum LogicUpdateSliceState
	{
		Completed,
		BudgetExhausted,
		WaitingRoundCredit
	}

	private readonly List<ModUpdate> modUpdates = new List<ModUpdate>();

	private readonly List<ModUpdate> modLateUpdates = new List<ModUpdate>();

	private Action m_effectManagerAfterLateUpdate;

	private int _logicFramerateAmortizedUpdateIndex;

	private uint _logicFramerateObservedRound;

	private SmartTriggerManager m_smartTriggerManager;

	private ExternalManager m_externalManager;

	private EventManager m_eventManager;

	private DriveManager m_driveManager;

	private ResStrategyMgr m_ResStrategyMgr;

	private BattleConfigManager m_battleConfigManager;

	private TimeManager m_timeManager;

	private SoundManager m_soundManager;

	private TimeScaleManager m_timeScaleManager;

	private EntityManager m_entityManager;

	private RecordInputManager m_recordInputManager;

	private ModelManager m_modelManager;

	private TimelineManager m_timelineManager;

	private FSMManager m_fsmManager;

	private MountControlConfigManager _mMountControlConfigManager;

	private CharacterControlConfigManager m_characterControlConfigManager;

	private BakeAnimationConfigManager m_bakeAnimationConfigManager;

	private WorldClassPreload m_wordlClassPreload;

	private ShellManager m_shellManager;

	private GraphManager m_graphManager;

	private CollisionManager m_collisionManager;

	private SkillConfigManager m_skillConfigManager;

	private BulletShootManager m_bulletShootManager;

	private FindPointManager m_findPointManager;

	private SupStoryActionManager _mSupStoryActionManager;

	private EffectStreamLoadManager m_effectStreamLoadManager;

	private EffectManager m_effectManager;

	private GhostEffectManager m_ghostEffectManager;

	private VisualizeDebugManager m_visualizeDebugManager;

	private LoadTestCore m_LoadTestCore;

	private AttackTokenManager m_attackTokenManager;

	private LogManager m_logManager;

	private PhysicsSimulationManager m_physicsSimulationManager;

	private BattleManager m_battleManager;

	private WorldBattleDegradeManager m_worldBattleDegradeManager;

	private StrippedManager m_strippedManager;

	private FreezeManager m_freezeManager;

	private FloatingBarManager m_floatingBarManager;

	private AnimatorControllerManager m_animatorControllerManager;

	private CommonManager<AnimatorStateTimeLineConfigPreloadData> m_commonManager_timeLineConfigPreload;

	private MapManager m_mapManager;

	private DamageTextManager m_damageTextManager;

	private DebugCmdManager m_debugCmdManager;

	private AliveVoiceManager m_aliveVoiceManager;

	private WorldBuffManager m_worldBuffManager;

	private SkillCDManager m_skillCDManager;

	private BattleGuideManager m_battleGuideManager;

	private DPSRecordManager m_dpsRecordManager;

	private RecordManager m_recordManager;

	private ProcessFSMManager m_runFSMManager;

	private GlobalEffectManager m_globalEffectManager;

	private GroupMoveManager m_groupMoveManager;

	private ORCAMoveManager m_orcaMoveManager;

	private AnimatorTimelineManager m_animatorTimelineManager;

	private AsyncCapsulecastManager m_asyncCapsulecastManager;

	private MonoUpdateHostManager m_monoUpdateHostManager;

	private SnapshotPropertyManager m_snapshotPropertyManager;

	private ElementMonitorManager m_elementMonitorManager;

	private ManualUpdateHost m_ManualUpdateHost;

	private ManualUpdateHost m_ManualUpdateEveryFrameHost;

	private List<IAzurBehaviour> m_azurBehaviours = new List<IAzurBehaviour>();

	private List<IAzurBehaviour> m_managerAzurBehaviours = new List<IAzurBehaviour>();

	private readonly CameraLerpSystem cameraLerpSystem = new CameraLerpSystem();

	public readonly WorldManagerLogicUpdateContex logicUpdateContex = new WorldManagerLogicUpdateContex();

	public override void Ctor()
	{
		m_ResStrategyMgr = Singleton<ResStrategyMgr>.GetInstance();
		m_battleConfigManager = Singleton<BattleConfigManager>.GetInstance();
		m_timeManager = Singleton<TimeManager>.GetInstance();
		m_soundManager = Singleton<SoundManager>.GetInstance();
		m_timeScaleManager = Singleton<TimeScaleManager>.GetInstance();
		m_eventManager = Singleton<EventManager>.GetInstance();
		m_externalManager = Singleton<ExternalManager>.GetInstance();
		m_smartTriggerManager = Singleton<SmartTriggerManager>.GetInstance();
		m_driveManager = Singleton<DriveManager>.GetInstance();
		m_entityManager = Singleton<EntityManager>.GetInstance();
		m_recordInputManager = Singleton<RecordInputManager>.GetInstance();
		m_modelManager = Singleton<ModelManager>.GetInstance();
		m_timelineManager = Singleton<TimelineManager>.GetInstance();
		m_animatorControllerManager = Singleton<AnimatorControllerManager>.GetInstance();
		m_commonManager_timeLineConfigPreload = Singleton<CommonManager<AnimatorStateTimeLineConfigPreloadData>>.GetInstance();
		m_animatorTimelineManager = Singleton<AnimatorTimelineManager>.GetInstance();
		m_fsmManager = Singleton<FSMManager>.GetInstance();
		_mMountControlConfigManager = Singleton<MountControlConfigManager>.GetInstance();
		m_characterControlConfigManager = Singleton<CharacterControlConfigManager>.GetInstance();
		m_bakeAnimationConfigManager = Singleton<BakeAnimationConfigManager>.GetInstance();
		m_shellManager = Singleton<ShellManager>.GetInstance();
		m_graphManager = Singleton<GraphManager>.GetInstance();
		m_collisionManager = Singleton<CollisionManager>.GetInstance();
		m_skillConfigManager = Singleton<SkillConfigManager>.GetInstance();
		m_effectStreamLoadManager = Singleton<EffectStreamLoadManager>.GetInstance();
		m_effectManager = Singleton<EffectManager>.GetInstance();
		m_ghostEffectManager = Singleton<GhostEffectManager>.GetInstance();
		m_dpsRecordManager = Singleton<DPSRecordManager>.GetInstance();
		m_attackTokenManager = Singleton<AttackTokenManager>.GetInstance();
		m_logManager = Singleton<LogManager>.GetInstance();
		m_physicsSimulationManager = Singleton<PhysicsSimulationManager>.GetInstance();
		m_damageTextManager = Singleton<DamageTextManager>.GetInstance();
		m_debugCmdManager = Singleton<DebugCmdManager>.GetInstance();
		m_mapManager = Singleton<MapManager>.GetInstance();
		m_battleManager = Singleton<BattleManager>.GetInstance();
		m_worldBattleDegradeManager = Singleton<WorldBattleDegradeManager>.GetInstance();
		m_strippedManager = Singleton<StrippedManager>.GetInstance();
		m_freezeManager = Singleton<FreezeManager>.GetInstance();
		m_floatingBarManager = Singleton<FloatingBarManager>.GetInstance();
		m_aliveVoiceManager = Singleton<AliveVoiceManager>.GetInstance();
		m_worldBuffManager = Singleton<WorldBuffManager>.GetInstance();
		m_skillCDManager = Singleton<SkillCDManager>.GetInstance();
		m_battleGuideManager = Singleton<BattleGuideManager>.GetInstance();
		m_wordlClassPreload = Singleton<WorldClassPreload>.GetInstance();
		m_runFSMManager = Singleton<ProcessFSMManager>.GetInstance();
		m_globalEffectManager = Singleton<GlobalEffectManager>.GetInstance();
		m_bulletShootManager = Singleton<BulletShootManager>.GetInstance();
		m_findPointManager = Singleton<FindPointManager>.GetInstance();
		m_groupMoveManager = Singleton<GroupMoveManager>.GetInstance();
		m_orcaMoveManager = Singleton<ORCAMoveManager>.GetInstance();
		m_recordManager = Singleton<RecordManager>.GetInstance();
		m_elementMonitorManager = Singleton<ElementMonitorManager>.GetInstance();
		m_asyncCapsulecastManager = Singleton<AsyncCapsulecastManager>.GetInstance();
		m_monoUpdateHostManager = Singleton<MonoUpdateHostManager>.GetInstance();
		m_snapshotPropertyManager = Singleton<SnapshotPropertyManager>.GetInstance();
		m_ManualUpdateHost = ClassManager.Get<ManualUpdateHost>();
		m_ManualUpdateHost.Name = "WorldManager_ManualUpdateHost";
		m_ManualUpdateHost?.Initialize(1024, new WorldManagerManualUpdateGlobalCheckHost());
		m_ManualUpdateEveryFrameHost = ClassManager.Get<ManualUpdateHost>();
		m_ManualUpdateEveryFrameHost.Name = "WorldManager_ManualUpdateEveryFrameHost";
		m_ManualUpdateEveryFrameHost?.Initialize();
		_mSupStoryActionManager = Singleton<SupStoryActionManager>.GetInstance();
		m_managerAzurBehaviours.Add(m_ResStrategyMgr);
		m_managerAzurBehaviours.Add(m_battleConfigManager);
		m_managerAzurBehaviours.Add(m_eventManager);
		m_managerAzurBehaviours.Add(m_externalManager);
		m_managerAzurBehaviours.Add(m_smartTriggerManager);
		m_managerAzurBehaviours.Add(m_timeManager);
		m_managerAzurBehaviours.Add(m_timeScaleManager);
		m_managerAzurBehaviours.Add(m_driveManager);
		m_managerAzurBehaviours.Add(m_entityManager);
		m_managerAzurBehaviours.Add(m_recordInputManager);
		m_managerAzurBehaviours.Add(m_modelManager);
		m_managerAzurBehaviours.Add(m_timelineManager);
		m_managerAzurBehaviours.Add(m_fsmManager);
		m_managerAzurBehaviours.Add(_mMountControlConfigManager);
		m_managerAzurBehaviours.Add(m_characterControlConfigManager);
		m_managerAzurBehaviours.Add(m_bakeAnimationConfigManager);
		m_managerAzurBehaviours.Add(m_shellManager);
		m_managerAzurBehaviours.Add(m_graphManager);
		m_managerAzurBehaviours.Add(m_collisionManager);
		m_managerAzurBehaviours.Add(m_skillConfigManager);
		m_managerAzurBehaviours.Add(m_bulletShootManager);
		m_managerAzurBehaviours.Add(m_effectStreamLoadManager);
		m_managerAzurBehaviours.Add(m_effectManager);
		m_managerAzurBehaviours.Add(m_ghostEffectManager);
		m_managerAzurBehaviours.Add(m_attackTokenManager);
		m_managerAzurBehaviours.Add(m_logManager);
		m_managerAzurBehaviours.Add(m_physicsSimulationManager);
		m_managerAzurBehaviours.Add(m_damageTextManager);
		m_managerAzurBehaviours.Add(m_debugCmdManager);
		m_managerAzurBehaviours.Add(m_mapManager);
		m_managerAzurBehaviours.Add(m_battleManager);
		m_managerAzurBehaviours.Add(m_worldBattleDegradeManager);
		m_managerAzurBehaviours.Add(m_strippedManager);
		m_managerAzurBehaviours.Add(m_freezeManager);
		m_managerAzurBehaviours.Add(m_floatingBarManager);
		m_managerAzurBehaviours.Add(m_aliveVoiceManager);
		m_managerAzurBehaviours.Add(m_worldBuffManager);
		m_managerAzurBehaviours.Add(m_skillCDManager);
		m_managerAzurBehaviours.Add(m_battleGuideManager);
		m_managerAzurBehaviours.Add(m_dpsRecordManager);
		if (m_visualizeDebugManager != null)
		{
			m_managerAzurBehaviours.Add(m_visualizeDebugManager);
		}
		m_managerAzurBehaviours.Add(m_runFSMManager);
		m_managerAzurBehaviours.Add(m_globalEffectManager);
		m_managerAzurBehaviours.Add(m_groupMoveManager);
		m_managerAzurBehaviours.Add(m_asyncCapsulecastManager);
		m_managerAzurBehaviours.Add(m_monoUpdateHostManager);
		m_managerAzurBehaviours.Add(m_snapshotPropertyManager);
		m_managerAzurBehaviours.Add(m_orcaMoveManager);
		m_managerAzurBehaviours.Add(m_recordManager);
		m_managerAzurBehaviours.Add(m_elementMonitorManager);
		m_managerAzurBehaviours.Add(_mSupStoryActionManager);
		m_managerAzurBehaviours.Add(m_wordlClassPreload);
		m_managerAzurBehaviours.Add(m_animatorControllerManager);
		m_managerAzurBehaviours.Add(m_commonManager_timeLineConfigPreload);
		m_managerAzurBehaviours.Add(m_animatorTimelineManager);
		m_managerAzurBehaviours.Add(m_findPointManager);
		for (int i = 0; i < m_managerAzurBehaviours.Count; i++)
		{
			m_managerAzurBehaviours.get_Item(i)?.Ctor();
		}
		m_azurBehaviours.Add(Singleton<ModelEffectMgr>.GetInstance());
		for (int j = 0; j < m_azurBehaviours.Count; j++)
		{
			m_azurBehaviours.get_Item(j)?.Ctor();
		}
		modUpdates.Add(new ModUpdate(m_modelManager.Update, 1, Macro.EFramesOptType.ModelManager));
		modUpdates.Add(new ModUpdate(m_timelineManager.Update, 5, Macro.EFramesOptType.TimelineManager));
		modUpdates.Add(new ModUpdate(m_graphManager.Update, 1, Macro.EFramesOptType.GraphManager));
		modUpdates.Add(new ModUpdate(m_effectStreamLoadManager.Update, 1, Macro.EFramesOptType.EffectStreamLoadManager));
		modUpdates.Add(new ModUpdate(m_effectManager.Update, 5, Macro.EFramesOptType.EffectManager));
		modUpdates.Add(new ModUpdate(m_bulletShootManager.Update, 1, Macro.EFramesOptType.BulletShootManager));
		modUpdates.Add(new ModUpdate(m_findPointManager.Update, 1, Macro.EFramesOptType.FindPointManager));
		modUpdates.Add(new ModUpdate(m_monoUpdateHostManager.Update, 1, Macro.EFramesOptType.Mono));
		modUpdates.Add(new ModUpdate(m_snapshotPropertyManager.Update, 1, Macro.EFramesOptType.SnapshotPropertyManager));
		modUpdates.Add(new ModUpdate(m_ManualUpdateHost.Update, 1, Macro.EFramesOptType.Mono));
		modLateUpdates.Add(new ModUpdate(m_battleManager.Update, 1, Macro.EFramesOptType.BattleManager));
		modLateUpdates.Add(new ModUpdate(m_entityManager.LateUpdate, 1, Macro.EFramesOptType.EntityManager));
		modLateUpdates.Add(new ModUpdate(m_recordInputManager.LateUpdate, 1, Macro.EFramesOptType.EntityManager));
		modLateUpdates.Add(new ModUpdate(m_skillConfigManager.LateUpdate, 5, Macro.EFramesOptType.SkillConfigManager));
		modLateUpdates.Add(new ModUpdate(m_animatorControllerManager.LateUpdate, 5, Macro.EFramesOptType.AnimatorManager));
		modLateUpdates.Add(new ModUpdate(m_commonManager_timeLineConfigPreload.LateUpdate, 5, Macro.EFramesOptType.TimelineConfigPreload));
		modLateUpdates.Add(new ModUpdate(m_animatorTimelineManager.LateUpdate, 5, Macro.EFramesOptType.AnimatorTimelineManager));
		modLateUpdates.Add(new ModUpdate(m_timelineManager.LateUpdate, 5, Macro.EFramesOptType.TimelineManager));
		modLateUpdates.Add(new ModUpdate(m_fsmManager.LateUpdate, 5, Macro.EFramesOptType.FsmManager));
		modLateUpdates.Add(new ModUpdate(_mMountControlConfigManager.LateUpdate, 5, Macro.EFramesOptType.MountControlManager));
		modLateUpdates.Add(new ModUpdate(m_characterControlConfigManager.LateUpdate, 5, Macro.EFramesOptType.CharacterControlManager));
		modLateUpdates.Add(new ModUpdate(m_bakeAnimationConfigManager.LateUpdate, 5, Macro.EFramesOptType.BakeAnimationManager));
		modLateUpdates.Add(new ModUpdate(m_graphManager.LateUpdate, 1, Macro.EFramesOptType.GraphManager));
		modLateUpdates.Add(new ModUpdate(m_effectStreamLoadManager.LateUpdate, 1, Macro.EFramesOptType.EffectStreamLoadManager));
		modLateUpdates.Add(new ModUpdate(m_effectManager.LateUpdate, 5, Macro.EFramesOptType.EffectManager));
		modLateUpdates.Add(new ModUpdate(m_ghostEffectManager.LateUpdate, 5, Macro.EFramesOptType.GhostEffectManager));
		modLateUpdates.Add(new ModUpdate(m_globalEffectManager.LateUpdate, 1, Macro.EFramesOptType.GlobalEffectManager));
		modLateUpdates.Add(new ModUpdate(m_monoUpdateHostManager.LateUpdate, 1, Macro.EFramesOptType.Mono));
		modLateUpdates.Add(new ModUpdate(m_battleManager.LateUpdate, 1, Macro.EFramesOptType.BattleManager));
		modLateUpdates.Add(new ModUpdate(m_elementMonitorManager.LateUpdate, 1, Macro.EFramesOptType.BattleManager));
		m_effectManagerAfterLateUpdate = m_effectManager.LateUpdateEveryFrame;
		UpdateSource.AddAfterLateUpdateEventHandler(m_effectManagerAfterLateUpdate, "EffectManager.LateUpdateEveryFrame");
	}

	public override void Initialize(Options options = null)
	{
		m_ResStrategyMgr?.Initialize();
		m_battleConfigManager?.Initialize();
		m_eventManager?.Initialize();
		m_externalManager?.Initialize();
		m_smartTriggerManager?.Initialize();
		m_timeManager?.Initialize();
		m_timeScaleManager?.Initialize();
		m_driveManager?.Initialize();
		m_entityManager?.Initialize();
		m_recordInputManager?.Initialize();
		m_modelManager.loadHandler = ExternalManager.GLoadAssetNew;
		m_modelManager?.Initialize();
		m_animatorControllerManager.loadHandler = ExternalManager.GLoadAssetNew;
		m_animatorControllerManager?.Initialize();
		m_commonManager_timeLineConfigPreload?.Initialize();
		m_animatorTimelineManager.loadHandler = ExternalManager.GLoadAssetNew;
		m_animatorTimelineManager?.Initialize();
		m_timelineManager?.Initialize();
		m_timelineManager.loadHandler = ExternalManager.GLoadAssetNew;
		m_fsmManager?.Initialize();
		m_fsmManager.loadHandler = ExternalManager.GLoadAssetNew;
		_mMountControlConfigManager?.Initialize();
		_mMountControlConfigManager.loadHandler = ExternalManager.GLoadAssetNew;
		m_characterControlConfigManager?.Initialize();
		m_characterControlConfigManager.loadHandler = ExternalManager.GLoadAssetNew;
		m_bakeAnimationConfigManager?.Initialize();
		m_bakeAnimationConfigManager.loadHandler = ExternalManager.GLoadAssetNew;
		m_shellManager?.Initialize();
		m_graphManager?.Initialize();
		m_orcaMoveManager?.Initialize();
		m_asyncCapsulecastManager?.Initialize();
		m_monoUpdateHostManager?.Initialize();
		m_graphManager.loadHandler = ExternalManager.GLoadAssetNew;
		m_collisionManager?.Initialize();
		m_skillConfigManager?.Initialize();
		m_bulletShootManager?.Initialize();
		m_findPointManager?.Initialize();
		m_effectStreamLoadManager?.Initialize();
		m_effectManager?.Initialize();
		m_ghostEffectManager?.Initialize();
		m_visualizeDebugManager?.Initialize();
		m_attackTokenManager?.Initialize();
		m_logManager?.Initialize();
		m_physicsSimulationManager?.Initialize();
		m_damageTextManager?.Initialize();
		m_battleManager?.Initialize();
		m_debugCmdManager?.Initialize();
		m_mapManager?.Initialize();
		m_strippedManager?.Initialize();
		m_freezeManager?.Initialize();
		m_floatingBarManager?.Initialize();
		m_aliveVoiceManager?.Initialize();
		m_worldBuffManager?.Initialize();
		m_skillCDManager?.Initialize();
		m_battleGuideManager?.Initialize();
		m_wordlClassPreload?.Initialize();
		m_dpsRecordManager?.Initialize();
		m_recordManager?.Initialize();
		m_elementMonitorManager?.Initialize();
		m_runFSMManager?.Initialize();
		m_globalEffectManager?.Initialize();
		m_groupMoveManager?.Initialize();
		_mSupStoryActionManager?.Initialize();
		m_snapshotPropertyManager?.Initialize();
		for (int i = 0; i < m_azurBehaviours.Count; i++)
		{
			m_azurBehaviours.get_Item(i)?.Init();
		}
		LogManager.Register(OnLog);
	}

	public override void Start()
	{
		for (int i = 0; i < m_managerAzurBehaviours.Count; i++)
		{
			m_managerAzurBehaviours.get_Item(i)?.Start();
		}
		for (int j = 0; j < m_azurBehaviours.Count; j++)
		{
			m_azurBehaviours.get_Item(j)?.Start();
		}
	}

	private static int GetUpdateInterval(int updateInterval)
	{
		return updateInterval;
	}

	public void ChangeUpdateInterval()
	{
		foreach (ModUpdate modUpdate in modUpdates)
		{
			modUpdate.ChangeInterval();
		}
		foreach (ModUpdate modLateUpdate in modLateUpdates)
		{
			if (modLateUpdate.optType != Macro.EFramesOptType.EntityManager)
			{
				modLateUpdate.ChangeInterval();
			}
		}
	}

	public void ChangeUpdateInterval(Macro.EFramesOptType type, int updateInterval)
	{
		foreach (ModUpdate modUpdate in modUpdates)
		{
			if (modUpdate.optType == type)
			{
				modUpdate.ChangeInterval();
			}
		}
		foreach (ModUpdate modLateUpdate in modLateUpdates)
		{
			if (modLateUpdate.optType == type)
			{
				modLateUpdate.ChangeInterval();
			}
		}
	}

	public override void EnterGame()
	{
		base.EnterGame();
		for (int i = 0; i < m_managerAzurBehaviours.Count; i++)
		{
			m_managerAzurBehaviours.get_Item(i)?.EnterGame();
		}
		for (int j = 0; j < m_azurBehaviours.Count; j++)
		{
			m_azurBehaviours.get_Item(j)?.EnterGame();
		}
		GamepadLightEventHandler.RegisterListeners();
	}

	public override void ExitGame()
	{
		GamepadLightEventHandler.RemoveListeners();
		base.ExitGame();
		for (int num = m_managerAzurBehaviours.Count - 1; num >= 0; num--)
		{
			m_managerAzurBehaviours.get_Item(num)?.ExitGame();
		}
		for (int num2 = m_azurBehaviours.Count - 1; num2 >= 0; num2--)
		{
			m_azurBehaviours.get_Item(num2)?.ExitGame();
		}
		m_battleConfigManager?.ExitGameClearConfig();
		m_ManualUpdateHost?.Clear();
		m_ManualUpdateEveryFrameHost?.Clear();
		GameAudioManager.ResetWeakState();
	}

	public void RenderLateUpdate()
	{
		cameraLerpSystem.LateUpdate();
	}

	public override void Update()
	{
		using (new ProfilerScopeName("WorldManager::Update"))
		{
			m_battleConfigManager?.Update();
			m_eventManager?.Update();
			m_externalManager?.Update();
			m_smartTriggerManager?.Update();
			m_timeManager?.Update();
			m_soundManager?.Update();
			m_timeScaleManager?.Update();
			m_driveManager?.Update();
			m_orcaMoveManager?.Update();
			m_asyncCapsulecastManager?.Update();
			m_ManualUpdateEveryFrameHost?.Update();
			m_freezeManager?.Update();
			m_entityManager?.Update();
			m_recordInputManager?.Update();
			if (Macro.OPEN_FREEZE_FRAME_EFFECT_TIMESCALE_OPTIMIZATION)
			{
				m_freezeManager?.FlushEffectTimeScale();
			}
			m_effectManager.UpdateEveryFrame();
		}
	}

	public LogicUpdateResult LogicUpdate(LogicUpdateRequest request)
	{
		LogicUpdateResult result = new LogicUpdateResult
		{
			sliceState = LogicUpdateSliceState.Completed
		};
		long availableTicks = request.availableTicks;
		logicUpdateContex.lastBeginFrame = logicUpdateContex.curBeginFrame;
		logicUpdateContex.curBeginFrame = Time.frameCount;
		if (request.logicFramerateEnabled)
		{
			UpdateLogicFramerateObservedRound(request.logicFramerateActiveRound);
		}
		logicUpdateContex.stopwatch.limitTimeTicks = availableTicks;
		logicUpdateContex.stopwatch.Start();
		using (new ProfilerScopeName("WorldManager::LogicUpdate"))
		{
			if (logicUpdateContex.progress == WorldManagerLogicUpdateContex.EProgress.BEGIN)
			{
				if (!logicUpdateContex.CheckCurProgressRingUpdate())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
				logicUpdateContex.progress++;
				logicUpdateContex.subProgress = 0;
			}
			if (logicUpdateContex.progress == WorldManagerLogicUpdateContex.EProgress.em_m_modelManager_2_m_findPointManager)
			{
				if (!logicUpdateContex.CheckCurProgressRingUpdate())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
				if (request.logicFramerateEnabled)
				{
					LogicUpdateSliceState logicUpdateSliceState = RunLogicFramerateAmortizedUpdates(availableTicks - logicUpdateContex.stopwatch.elapsedTicks, request.logicFramerateActiveRound, request.logicFramerateWaitingCompletionCredit);
					if (logicUpdateSliceState != LogicUpdateSliceState.Completed)
					{
						if (logicUpdateSliceState == LogicUpdateSliceState.BudgetExhausted)
						{
							logicUpdateContex.stopwatch.Stop();
						}
						result.sliceState = logicUpdateSliceState;
						return result;
					}
				}
				else if (Macro.OPEN_MODUPDATE)
				{
					int frameCount = Time.frameCount;
					for (int i = 0; i < modUpdates.Count; i++)
					{
						ModUpdate modUpdate = modUpdates.get_Item(i);
						if (modUpdate.updateInterval > 0 && (frameCount + modUpdate.rndValue) % modUpdate.updateInterval == 0)
						{
							modUpdate.updateAction();
						}
					}
				}
				else
				{
					m_modelManager?.Update();
					m_animatorControllerManager?.Update();
					m_commonManager_timeLineConfigPreload?.Update();
					m_animatorTimelineManager?.Update();
					m_timelineManager?.Update();
					m_fsmManager?.Update();
					_mMountControlConfigManager?.Update();
					m_characterControlConfigManager?.Update();
					m_bakeAnimationConfigManager?.Update();
					m_shellManager?.Update();
					m_graphManager?.Update();
					m_collisionManager?.Update();
					m_effectStreamLoadManager?.Update();
					m_effectManager?.Update();
					m_ghostEffectManager?.Update();
					m_bulletShootManager?.Update();
					_mSupStoryActionManager?.Update();
					m_findPointManager?.Update();
					m_monoUpdateHostManager?.Update();
					m_ManualUpdateHost?.Update();
					m_ManualUpdateEveryFrameHost?.Update();
					m_snapshotPropertyManager?.Update();
					m_battleManager?.Update();
				}
				logicUpdateContex.progress++;
				if (logicUpdateContex.stopwatch.Check())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
			}
			if (logicUpdateContex.progress == WorldManagerLogicUpdateContex.EProgress.em_m_visualizeDebugManager)
			{
				if (!logicUpdateContex.CheckCurProgressRingUpdate())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
				m_visualizeDebugManager?.Update();
				logicUpdateContex.progress++;
				if (logicUpdateContex.stopwatch.Check())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
			}
			if (logicUpdateContex.progress == WorldManagerLogicUpdateContex.EProgress.em_m_attackTokenManager_2_m_battleManager)
			{
				if (!logicUpdateContex.CheckCurProgressRingUpdate())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
				m_attackTokenManager?.Update();
				logicUpdateContex.progress++;
				if (logicUpdateContex.stopwatch.Check())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
			}
			if (logicUpdateContex.progress == WorldManagerLogicUpdateContex.EProgress.em_m_strippedManager_2_m_freezeManager)
			{
				if (!logicUpdateContex.CheckCurProgressRingUpdate())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
				m_strippedManager?.Update();
				m_worldBattleDegradeManager?.LogicUpdate();
				logicUpdateContex.progress++;
				if (logicUpdateContex.stopwatch.Check())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
			}
			if (logicUpdateContex.progress == WorldManagerLogicUpdateContex.EProgress.em_m_floatingBarManager_2_m_battleGuideManager)
			{
				if (!logicUpdateContex.CheckCurProgressRingUpdate())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
				m_floatingBarManager?.Update();
				m_aliveVoiceManager?.Update();
				m_skillCDManager?.Update();
				m_battleGuideManager?.Update();
				logicUpdateContex.progress++;
				if (logicUpdateContex.stopwatch.Check())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
			}
			if (logicUpdateContex.progress == WorldManagerLogicUpdateContex.EProgress.em_m_runFSMManager_2_m_groupMoveManager)
			{
				if (!logicUpdateContex.CheckCurProgressRingUpdate())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
				m_runFSMManager?.Update();
				m_globalEffectManager?.Update();
				m_groupMoveManager?.Update();
				logicUpdateContex.progress++;
				if (logicUpdateContex.stopwatch.Check())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
			}
			if (logicUpdateContex.progress == WorldManagerLogicUpdateContex.EProgress.em_m_physicsSimulationManager)
			{
				if (!logicUpdateContex.CheckCurProgressRingUpdate())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
				m_physicsSimulationManager?.Update();
				logicUpdateContex.progress++;
				if (logicUpdateContex.stopwatch.Check())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
			}
			if (logicUpdateContex.progress == WorldManagerLogicUpdateContex.EProgress.em_m_azurBehaviours)
			{
				if (!logicUpdateContex.CheckCurProgressRingUpdate())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
				for (int j = 0; j < m_azurBehaviours.Count; j++)
				{
					m_azurBehaviours.get_Item(j)?.Update();
				}
				logicUpdateContex.progress++;
				if (logicUpdateContex.stopwatch.Check())
				{
					result.sliceState = LogicUpdateSliceState.BudgetExhausted;
					return result;
				}
			}
			logicUpdateContex.progress = WorldManagerLogicUpdateContex.EProgress.BEGIN;
			result.roundFinished = true;
			result.roundCostTicks = logicUpdateContex.stopwatch.elapsedTicks;
			return result;
		}
	}

	public override void FixedUpdate()
	{
		m_graphManager?.FixedUpdate();
		m_entityManager?.FixedUpdate();
		m_recordInputManager?.FixedUpdate();
		m_physicsSimulationManager?.FixedUpdate();
		for (int i = 0; i < m_azurBehaviours.Count; i++)
		{
			m_azurBehaviours.get_Item(i)?.FixedUpdate();
		}
	}

	private void UpdateLogicFramerateObservedRound(uint activeRound)
	{
		if (_logicFramerateObservedRound != activeRound)
		{
			_logicFramerateObservedRound = activeRound;
			_logicFramerateAmortizedUpdateIndex = 0;
		}
	}

	private LogicUpdateSliceState RunLogicFramerateAmortizedUpdates(long remainingLogicTicks, uint activeRound, bool waitingCompletionCredit)
	{
		if (remainingLogicTicks <= 0)
		{
			return LogicUpdateSliceState.BudgetExhausted;
		}
		while (_logicFramerateAmortizedUpdateIndex < modUpdates.Count)
		{
			ModUpdate modUpdate = modUpdates.get_Item(_logicFramerateAmortizedUpdateIndex++);
			if (ShouldRunLogicFramerateModUpdateThisRound(modUpdate, activeRound))
			{
				modUpdate.updateAction?.Invoke();
				if (logicUpdateContex.stopwatch.Check())
				{
					return LogicUpdateSliceState.BudgetExhausted;
				}
			}
		}
		if (waitingCompletionCredit)
		{
			return LogicUpdateSliceState.WaitingRoundCredit;
		}
		_logicFramerateAmortizedUpdateIndex = 0;
		return LogicUpdateSliceState.Completed;
	}

	private bool ShouldRunLogicFramerateModUpdateThisRound(ModUpdate mod, uint activeRound)
	{
		if (mod.updateInterval > 0)
		{
			return (uint)((int)activeRound + mod.rndValue) % (uint)mod.updateInterval == 0;
		}
		return false;
	}

	public override void LateFixedUpdate()
	{
		m_entityManager?.LateFixedUpdate();
		m_recordInputManager?.LateFixedUpdate();
		for (int i = 0; i < m_azurBehaviours.Count; i++)
		{
			m_azurBehaviours.get_Item(i)?.LateFixedUpdate();
		}
	}

	public override void LateUpdate()
	{
		using (new ProfilerScopeName("WorldManager::LateUpdate"))
		{
			if (Macro.OPEN_MODUPDATE)
			{
				int frameCount = Time.frameCount;
				for (int i = 0; i < modLateUpdates.Count; i++)
				{
					ModUpdate modUpdate = modLateUpdates.get_Item(i);
					if (modUpdate.updateInterval > 0 && (frameCount + modUpdate.rndValue) % modUpdate.updateInterval == 0)
					{
						modUpdate.updateAction();
					}
				}
			}
			else
			{
				m_battleConfigManager?.LateUpdate();
				m_eventManager?.LateUpdate();
				m_externalManager?.LateUpdate();
				m_smartTriggerManager?.LateUpdate();
				m_timeManager?.LateUpdate();
				m_timeScaleManager?.LateUpdate();
				m_driveManager?.LateUpdate();
				m_orcaMoveManager?.LateUpdate();
				m_entityManager?.LateUpdate();
				m_recordInputManager?.LateUpdate();
				m_asyncCapsulecastManager?.LateUpdate();
				m_skillConfigManager?.LateUpdate();
				m_modelManager?.LateUpdate();
				m_animatorControllerManager?.LateUpdate();
				m_commonManager_timeLineConfigPreload?.LateUpdate();
				m_animatorTimelineManager?.LateUpdate();
				m_timelineManager?.LateUpdate();
				m_fsmManager?.LateUpdate();
				_mMountControlConfigManager?.LateUpdate();
				m_characterControlConfigManager?.LateUpdate();
				m_bakeAnimationConfigManager?.LateUpdate();
				m_shellManager?.LateUpdate();
				m_graphManager?.LateUpdate();
				m_collisionManager?.LateUpdate();
				m_bulletShootManager?.LateUpdate();
				_mSupStoryActionManager?.LateUpdate();
				m_findPointManager?.LateUpdate();
				m_effectStreamLoadManager?.LateUpdate();
				m_effectManager?.LateUpdate();
				m_ghostEffectManager?.LateUpdate();
				m_visualizeDebugManager?.LateUpdate();
				m_attackTokenManager?.LateUpdate();
				m_strippedManager?.LateUpdate();
				m_freezeManager?.LateUpdate();
				m_floatingBarManager?.LateUpdate();
				m_elementMonitorManager?.LateUpdate();
				m_runFSMManager?.LateUpdate();
				m_globalEffectManager?.LateUpdate();
				m_groupMoveManager?.LateUpdate();
				m_monoUpdateHostManager.LateUpdate();
				m_ManualUpdateHost?.LateUpdate();
				m_battleManager?.LateUpdate();
			}
			for (int j = 0; j < m_azurBehaviours.Count; j++)
			{
				m_azurBehaviours.get_Item(j)?.LateUpdate();
			}
			m_monoUpdateHostManager?.LateUpdateEveryFrame();
		}
	}

	public void RegisterMonoLateUpdate<T>(Action<float> updateAction) where T : MonoBehaviour
	{
		m_monoUpdateHostManager.RegisterMonoLateUpdate<T>(updateAction);
	}

	public void DeregisterMonoLateUpdate<T>(Action<float> updateAction) where T : MonoBehaviour
	{
		m_monoUpdateHostManager.DeregisterMonoLateUpdate<T>(updateAction);
	}

	public void RegisterMonoLateUpdateEveryFrame<T>(Action<float> updateAction) where T : MonoBehaviour
	{
		m_monoUpdateHostManager.RegisterMonoLateUpdateEveryFrame<T>(updateAction);
	}

	public void DeregisterMonoLateUpdateEveryFrame<T>(Action<float> updateAction) where T : MonoBehaviour
	{
		m_monoUpdateHostManager.DeregisterMonoLateUpdateEveryFrame<T>(updateAction);
	}

	public override void Reset()
	{
		for (int i = 0; i < m_azurBehaviours.Count; i++)
		{
			m_azurBehaviours.get_Item(i)?.Reset();
		}
	}

	public override void Dispose()
	{
		GamepadLightEventHandler.RemoveListeners();
		if (m_effectManagerAfterLateUpdate != null)
		{
			UpdateSource.RemoveAfterLateUpdateEventHandler(m_effectManagerAfterLateUpdate);
			m_effectManagerAfterLateUpdate = null;
		}
		for (int num = m_managerAzurBehaviours.Count - 1; num >= 0; num--)
		{
			m_managerAzurBehaviours.get_Item(num)?.Dispose();
		}
		for (int num2 = m_azurBehaviours.Count - 1; num2 >= 0; num2--)
		{
			m_azurBehaviours.get_Item(num2)?.Dispose();
		}
	}

	public void Pause()
	{
		EventManager.Dispatch(EEventType.Pause, null);
	}

	public void Resume()
	{
		EventManager.Dispatch(EEventType.Resume, null);
	}

	private void OnLog(LogManager.ELogType logType, string value, LogManager.ELogInfo info)
	{
		if (logType != LogManager.ELogType.Info && logType != LogManager.ELogType.Warning)
		{
			MJLog.LogError(value, info.ToString());
		}
	}

	public static ManualUpdateHost GetManualUpdateHost()
	{
		if (Singleton<WorldManager>.isInstanced)
		{
			return Singleton<WorldManager>.Instance?.m_ManualUpdateHost;
		}
		return null;
	}

	public static ManualUpdateHost GetManualUpdateEveryFrameHost()
	{
		if (Singleton<WorldManager>.isInstanced)
		{
			return Singleton<WorldManager>.Instance?.m_ManualUpdateEveryFrameHost;
		}
		return null;
	}
}
