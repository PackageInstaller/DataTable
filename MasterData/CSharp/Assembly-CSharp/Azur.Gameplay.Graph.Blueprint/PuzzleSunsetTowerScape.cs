using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Settlement;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BlackMask;
using Protocal.Cs;
using ProximaWebSocketSharp;
using Runtime.Collision;
using Runtime.Geometry;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("9400D3")]
[Name("【日渡塔】逃亡玩法核心节点", 0)]
[Category("世界/解谜")]
[Description("【日渡塔】逃亡玩法核心节点，控制限时逃亡玩法的全流程：石块掉落、震动、大门关闭、Buff挂载等")]
public class PuzzleSunsetTowerScape : WorldUpdatableFlowNode
{
	private enum EScapeState
	{
		Idle,
		Playing,
		Completed
	}

	private FlowInput m_PlayableInitData;

	private FlowInput m_PlayableResetSetData;

	private FlowInput m_OnBluePlayStarted;

	private FlowInput m_TriggerResetPage;

	private FlowOutput m_OnPlayStarted;

	private FlowOutput m_OnEscapeComplete;

	private FlowOutput m_OnTriggerEntered;

	private FlowOutput m_OnTriggerLogicReset;

	private FlowOutput m_OnTriggerOpenFailPage;

	private FlowOutput m_OnFormationAllDead;

	[Name("大门物件WorldMapId", 0)]
	[Tooltip("需要关闭的大门物件的WorldMapId")]
	public BBParameter<int> m_GateWorldMapId;

	[Name("大门物件Entity", 0)]
	[Tooltip("大门物件Entity")]
	public BBParameter<EntityHandle> m_GateEntityHandle;

	[Name("掉落建筑伤害元素ID", 0)]
	[Tooltip("掉落建筑碰撞角色时注入的伤害元素ID(AliveElementSystem.InjectElement)，0表示不触发伤害")]
	public BBParameter<int> m_DebrisElementId;

	[Name("镜头震动幅度", 0)]
	[Tooltip("建筑掉落时镜头震动幅度，参考值:2")]
	public BBParameter<float> m_ShakeAmplitude = new BBParameter<float>(2f);

	[Name("镜头震动频率", 0)]
	[Tooltip("建筑掉落时镜头震动频率，参考值:2.5")]
	public BBParameter<float> m_ShakeFrequency = new BBParameter<float>(2.5f);

	[Name("镜头震动Position幅度", 0)]
	[Tooltip("Position震动幅度(x,y,z)，参考值:0.5,0.6,0.5")]
	public BBParameter<Vector3> m_ShakePositionAmplitude = new BBParameter<Vector3>(new Vector3(0.5f, 0.6f, 0.5f));

	[Name("镜头震动Position频率", 0)]
	[Tooltip("Position震动频率(x,y,z)，参考值:0.3,0.2,0.3")]
	public BBParameter<Vector3> m_ShakePositionFrequency = new BBParameter<Vector3>(new Vector3(0.3f, 0.2f, 0.3f));

	[Name("镜头震动Rotation幅度", 0)]
	[Tooltip("Rotation震动幅度(x,y,z)，参考值:0.2,0.1,0.2")]
	public BBParameter<Vector3> m_ShakeRotationAmplitude = new BBParameter<Vector3>(new Vector3(0.2f, 0.1f, 0.2f));

	[Name("镜头震动Rotation频率", 0)]
	[Tooltip("Rotation震动频率(x,y,z)，参考值:0.2,0.2,0.2")]
	public BBParameter<Vector3> m_ShakeRotationFrequency = new BBParameter<Vector3>(new Vector3(0.2f, 0.2f, 0.2f));

	[Name("镜头震动偏移", 0)]
	[Tooltip("镜头震动偏移量")]
	public BBParameter<Vector3> m_ShakeOffset = new BBParameter<Vector3>(Vector3.zero);

	[Name("镜头震动淡出时间", 0)]
	[Tooltip("镜头震动淡出时间(秒)")]
	public BBParameter<float> m_ShakeFadeOut = new BBParameter<float>(0f);

	[Name("镜头震动随机", 0)]
	[Tooltip("是否启用随机震动")]
	public BBParameter<bool> m_ShakeRandom = new BBParameter<bool>(value: true);

	[Name("镜头震动衰减时间", 0)]
	[Tooltip("镜头震动衰减时间(秒)")]
	public BBParameter<float> m_ShakeDampingTime = new BBParameter<float>(0f);

	[Name("镜头震动类型", 0)]
	[Tooltip("震动类型: 0=Random, 1=Custom, 2=NoiseProfiler")]
	public BBParameter<int> m_ShakeType = new BBParameter<int>(0);

	[Name("Trigger触发时下标", 0)]
	[Tooltip("当前Trigger触发时的下标")]
	public BBParameter<int> m_CurTriggerIndex = new BBParameter<int>(0);

	[Name("Trigger触发时剧情Id", 0)]
	[Tooltip("当前Trigger触发时剧情Id")]
	public BBParameter<int> m_CurTriggerStoryId = new BBParameter<int>(0);

	[Name("需要解析的剧情Id字符串", 0)]
	[Tooltip("需要解析的剧情Id字符串")]
	public BBParameter<string> m_StoryIdsStr = new BBParameter<string>("");

	[Name("强震屏延迟时间", 0)]
	[Tooltip("石块掉落后延迟多少秒触发强震屏效果")]
	public BBParameter<float> m_StrongShakeDelay = new BBParameter<float>(0.5f);

	[Name("强震屏持续时间", 0)]
	[Tooltip("石块掉落触发的强震屏持续时间(秒)")]
	public BBParameter<float> m_StrongShakeDuration = new BBParameter<float>(1f);

	[Name("强震屏幅度", 0)]
	[Tooltip("强震屏的震动幅度，参考值:5")]
	public BBParameter<float> m_StrongShakeAmplitude = new BBParameter<float>(5f);

	[Name("强震屏频率", 0)]
	[Tooltip("强震屏的震动频率，参考值:5")]
	public BBParameter<float> m_StrongShakeFrequency = new BBParameter<float>(5f);

	[Name("玩法失败&重置时传送的位置", 0)]
	[Tooltip("玩法失败&重置时传送的位置")]
	public BBParameter<Vector3> m_TriggerResetMovePos = new BBParameter<Vector3>(Vector3.zero);

	private Flow m_CurrentFlow;

	private EScapeState m_State;

	private NewCameraTacticsBase m_CameraShakeTactics;

	private PlayableObject m_StartPlayableTriggerCollider;

	private Action<ICollisionProbe> m_StartTriggerHandler;

	private bool m_StartTriggerHandled;

	private int m_StartTriggerListenedEntityId;

	private PlayableObject m_SuccTriggerCollider;

	private Action<ICollisionProbe> m_SuccTriggerHandler;

	private int m_SuccTriggerListenedEntityId;

	private float m_SuccTriggerRegisterTime = float.MinValue;

	private const float C_SuccTriggerEnterGuardSeconds = 1f;

	private bool m_HasStartListening;

	private List<PlayableObject> m_FallBuildObjects = new List<PlayableObject>();

	private List<PlayableObject> m_TriggerColliders = new List<PlayableObject>();

	private Dictionary<int, Action<ICollisionProbe>> m_TriggerHandlers = new Dictionary<int, Action<ICollisionProbe>>();

	private Dictionary<int, int> m_TriggerListenedEntityIds = new Dictionary<int, int>();

	private HashSet<int> m_TriggeredIndices = new HashSet<int>();

	private HashSet<int> m_TriggeredFallBuildIndices = new HashSet<int>();

	private int m_PendingFailHeroEntityId;

	private bool m_FormationAllDeadHandled;

	private bool m_WaitingResetConfirm;

	private bool m_PendingResetInit;

	private Vector3? m_PendingTeleportPos;

	private int[] m_StoryIds = Array.Empty<int>();

	private int m_StrongShakeDelayTimerId;

	private const float C_InitialShakeDuration = 2f;

	private const float C_StartTriggerFallbackDelay = 2f;

	private const float C_StartTriggerFallbackTeleportDelay = 0.5f;

	private const float C_StartTriggerFallbackBlackDuration = 1f;

	private int m_StartTriggerFallbackTimerId;

	private int m_StartTriggerFallbackGeneration;

	private bool m_StartTriggerFallbackPending;

	private const float C_ResetMaskFailsafeSeconds = 60f;

	private static bool s_ResetMaskActive;

	private static int s_ResetMaskFailsafeTimerId;

	private Dictionary<int, WorldItemVirtualStatesController> m_FallBuildControllers = new Dictionary<int, WorldItemVirtualStatesController>();

	private Dictionary<int, Action<ICollisionProbe>> m_FallBuildEnterHandlers = new Dictionary<int, Action<ICollisionProbe>>();

	private HashSet<int> m_FallBuildDamageApplied = new HashSet<int>();

	private Dictionary<int, WorldItemCollisionWindowReceiver> m_FallBuildCollisionWindowReceivers = new Dictionary<int, WorldItemCollisionWindowReceiver>();

	private int m_ControlledObjWorldMapId;

	private int m_GateResolveTimerId;

	private int m_GateResolveCheckCount;

	private const float C_GateResolveCheckInterval = 0.2f;

	private const int C_MaxGateResolveCheckCount = 50;

	protected override void RegisterPorts()
	{
		m_PlayableInitData = AddFlowInput("玩法初始化", PlayableInitData);
		m_PlayableResetSetData = AddFlowInput("玩法重置后初始化", PlayableResetSetData);
		m_OnBluePlayStarted = AddFlowInput("蓝图中玩法流程开始", OnBluePlayStarted);
		m_TriggerResetPage = AddFlowInput("触发打开重置玩法界面", OnTriggerResetPage);
		m_OnPlayStarted = AddFlowOutput("玩法实际开始");
		m_OnEscapeComplete = AddFlowOutput("逃亡完成");
		m_OnTriggerEntered = AddFlowOutput("触发碰撞节点触发");
		m_OnTriggerLogicReset = AddFlowOutput("触发逻辑重置");
		m_OnTriggerOpenFailPage = AddFlowOutput("触发打开失败界面");
		m_OnFormationAllDead = AddFlowOutput("编队全部死亡");
	}

	protected override void OnStart()
	{
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EWorldItemFallStepTransport, OnWorldItemFallStepTransport);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EFormationAllDying, OnFormationAllDying);
		if (m_GateWorldMapId.value > 0)
		{
			m_ControlledObjWorldMapId = m_GateWorldMapId.value;
		}
		else
		{
			string expandParam = TDWorldmapTable.GetData(PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _).worldmapId, AzurWorld.Instance.CurWorldId).GetExpandParam("controlledObjWorldMapId");
			if (expandParam.IsNullOrEmpty())
			{
				return;
			}
			m_ControlledObjWorldMapId = int.Parse(expandParam);
		}
		StartResolveGateEntity();
	}

	protected override void OnStop()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EWorldItemFallStepTransport, OnWorldItemFallStepTransport);
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.EFormationAllDying, OnFormationAllDying);
		UnregisterHeroDeadHandler();
		UnregisterSwitchHeroFinishHandler();
		m_WaitingResetConfirm = false;
		ResetInternal();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_FallBuildControllers.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, WorldItemVirtualStatesController> fallBuildController in m_FallBuildControllers)
		{
			WorldItemVirtualStatesController value = fallBuildController.Value;
			if (!(value == null))
			{
				value.PreTick(deltaTime);
				value.Tick(deltaTime);
			}
		}
	}

	private void InitData(bool recreateFallBuildEntities)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		UnsubscribePlayableObjectEvents();
		UnregisterStartTriggerListener();
		UnregisterSuccTriggerListener();
		UnregisterAllTriggerListeners();
		UnbindAllFallBuildCollisionWindowReceivers();
		UnregisterAllFallBuildCollisionListeners();
		DisposeAllFallBuildControllers();
		m_StartPlayableTriggerCollider = null;
		m_SuccTriggerCollider = null;
		m_TriggerColliders.Clear();
		m_FallBuildObjects.Clear();
		m_TriggeredIndices.Clear();
		m_TriggeredFallBuildIndices.Clear();
		ParseStoryIds();
		List<PlayableObject> list = playableUnit.FindAllPlayableObject();
		CollectPlayableObjectsByTag(list);
		foreach (PlayableObject item in list)
		{
			if (item != null)
			{
				item.OnEntityCreated -= OnPlayableObjectEntityCreated;
				item.OnEntityCreated += OnPlayableObjectEntityCreated;
				item.OnEntityDestroy -= OnPlayableObjectEntityDestroy;
				item.OnEntityDestroy += OnPlayableObjectEntityDestroy;
				if (IsPlayableObjectEntityReady(item))
				{
					OnPlayableObjectEntityCreated(item);
				}
				else if (recreateFallBuildEntities && IsFallBuildPlayable(item))
				{
					item.CreateEntity();
				}
			}
		}
	}

	private void CollectPlayableObjectsByTag(List<PlayableObject> allPlayableObject)
	{
		foreach (PlayableObject item in allPlayableObject)
		{
			if (item != null)
			{
				string text = item.tag ?? "";
				if (text.StartsWith("FallBuild"))
				{
					m_FallBuildObjects.Add(item);
				}
				else if (text == "StartTrigger")
				{
					m_StartPlayableTriggerCollider = item;
				}
				else if (text == "SuccTrigger")
				{
					m_SuccTriggerCollider = item;
				}
				else if (text.StartsWith("Trigger"))
				{
					m_TriggerColliders.Add(item);
				}
			}
		}
		m_FallBuildObjects.Sort((PlayableObject x, PlayableObject y) => ParseTagIndex(x.tag).CompareTo(ParseTagIndex(y.tag)));
		m_TriggerColliders.Sort((PlayableObject x, PlayableObject y) => ParseTagIndex(x.tag).CompareTo(ParseTagIndex(y.tag)));
	}

	private void OnPlayableObjectEntityCreated(PlayableObject playableObj)
	{
		if (IsPlayableObjectEntityReady(playableObj))
		{
			string text = playableObj.tag ?? "";
			if (text.StartsWith("FallBuild"))
			{
				InitFallBuildController(playableObj);
			}
			else if (text == "StartTrigger")
			{
				RegisterStartTriggerListener();
			}
			else if (text == "SuccTrigger")
			{
				RegisterSuccTriggerListener();
			}
			else if (text.StartsWith("Trigger"))
			{
				TryRegisterTriggerListener(m_TriggerColliders.IndexOf(playableObj));
			}
		}
	}

	private void OnPlayableObjectEntityDestroy(PlayableObject playableObj, int entityId)
	{
		if (playableObj == null)
		{
			return;
		}
		string text = playableObj.tag ?? "";
		if (text.StartsWith("FallBuild"))
		{
			DisposeFallBuildController(entityId);
		}
		else if (text == "StartTrigger")
		{
			UnregisterStartTriggerListener();
		}
		else if (text == "SuccTrigger")
		{
			UnregisterSuccTriggerListener();
		}
		else if (text.StartsWith("Trigger"))
		{
			int num = m_TriggerColliders.IndexOf(playableObj);
			if (num >= 0)
			{
				UnregisterTriggerListener(num);
			}
		}
	}

	private void UnsubscribePlayableObjectEvents()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		foreach (PlayableObject item in playableUnit.FindAllPlayableObject())
		{
			if (item != null)
			{
				item.OnEntityCreated -= OnPlayableObjectEntityCreated;
				item.OnEntityDestroy -= OnPlayableObjectEntityDestroy;
			}
		}
	}

	private void PlayableInitData(Flow flow)
	{
		if (TryBeginPlayableInitialization(flow))
		{
			StartStartTriggerFallbackTimer();
			InitData(recreateFallBuildEntities: false);
		}
	}

	private void PlayableResetSetData(Flow flow)
	{
		if (TryBeginPlayableInitialization(flow))
		{
			StartStartTriggerFallbackTimer();
			InitData(recreateFallBuildEntities: true);
		}
	}

	private bool TryBeginPlayableInitialization(Flow flow)
	{
		if (m_WaitingResetConfirm)
		{
			m_PendingResetInit = true;
			m_CurrentFlow = flow;
			return false;
		}
		if (m_HasStartListening || m_State != EScapeState.Idle)
		{
			return false;
		}
		m_HasStartListening = true;
		m_CurrentFlow = flow;
		m_StartTriggerHandled = false;
		return true;
	}

	private void OnBluePlayStarted(Flow flow)
	{
		m_CurrentFlow = flow;
	}

	private void OnPlayStartTriggered()
	{
		if (m_State != EScapeState.Playing && m_State != EScapeState.Completed)
		{
			StopStartTriggerFallbackTimer();
			ReleaseResetMask("SunsetTowerScape.PlayStarted");
			_ = m_TriggerListenedEntityIds.Count;
			_ = m_TriggerColliders.Count;
			m_FormationAllDeadHandled = false;
			m_State = EScapeState.Playing;
			StartUpdateRunning();
			StartShake();
			m_OnPlayStarted.Call(m_CurrentFlow);
		}
	}

	private void OnTriggerResetPage(Flow flow)
	{
		m_CurrentFlow = flow;
		RequestResetMask();
		ResetInternal();
		m_WaitingResetConfirm = true;
		PageFailurePlayableParams options = new PageFailurePlayableParams
		{
			OnResetButtonClicked = OnResetButtonClicked
		};
		AzurWorld.SettlementMgr.OpenFailSettle(ESettleType.PlayableFail, ESettleCondition.SkillEnd, options, OnFailSettleShown, isRoot: false);
		m_OnTriggerLogicReset.Call(m_CurrentFlow);
	}

	private void OnFailSettleShown(bool success)
	{
		if (success && s_ResetMaskActive)
		{
			ReleaseResetMask("SunsetTowerScape.FailSettleShown");
		}
	}

	private void OnResetButtonClicked()
	{
		if (m_WaitingResetConfirm)
		{
			m_WaitingResetConfirm = false;
			UIManager.Close("PageFailurePlayable");
			RequestResetMask();
			TeleportControllingHero(m_TriggerResetMovePos.value);
			if (m_PendingResetInit)
			{
				m_PendingResetInit = false;
				PlayableResetSetData(m_CurrentFlow);
			}
		}
	}

	private void OnEscapeComplete()
	{
		if (m_State == EScapeState.Playing)
		{
			m_State = EScapeState.Completed;
			StopAllTimers();
			StopShake();
			StopUpdateRunning();
			m_OnEscapeComplete.Call(m_CurrentFlow);
		}
	}

	private void StartShake()
	{
		CameraShakeData shakeData = new CameraShakeData
		{
			amplitudeGain = m_ShakeAmplitude.GetValue(),
			frequencyGain = m_ShakeFrequency.GetValue(),
			posAmpParam = m_ShakePositionAmplitude.GetValue(),
			posFreParam = m_ShakePositionFrequency.GetValue(),
			rotAmpParam = m_ShakeRotationAmplitude.GetValue(),
			rotFreParam = m_ShakeRotationFrequency.GetValue(),
			offset = m_ShakeOffset.GetValue(),
			fadeOut = m_ShakeFadeOut.GetValue(),
			isRandom = m_ShakeRandom.GetValue(),
			m_dampingTime = m_ShakeDampingTime.GetValue(),
			type = m_ShakeType.GetValue()
		};
		m_CameraShakeTactics?.StopShakeCamera();
		m_CameraShakeTactics = CameraManager.GetTactics();
		if (m_CameraShakeTactics != null)
		{
			m_CameraShakeTactics.ShakeCamera(shakeData, 2f);
		}
	}

	private void StopShake()
	{
		if (m_CameraShakeTactics != null)
		{
			m_CameraShakeTactics.StopShakeCamera();
			m_CameraShakeTactics = null;
		}
	}

	private void TriggerStrongShakeAfterDelay()
	{
		CancelStrongShakeTimers();
		float value = m_StrongShakeDelay.GetValue();
		if (value <= 0f)
		{
			ApplyStrongShake();
			return;
		}
		m_StrongShakeDelayTimerId = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			m_StrongShakeDelayTimerId = 0;
			ApplyStrongShake();
		}, value);
	}

	private void ApplyStrongShake()
	{
		if (m_State != EScapeState.Playing)
		{
			return;
		}
		float value = m_StrongShakeDuration.GetValue();
		if (!(value <= 0f))
		{
			CameraShakeData shakeData = new CameraShakeData
			{
				amplitudeGain = m_StrongShakeAmplitude.GetValue(),
				frequencyGain = m_StrongShakeFrequency.GetValue(),
				posAmpParam = m_ShakePositionAmplitude.GetValue(),
				posFreParam = m_ShakePositionFrequency.GetValue(),
				rotAmpParam = m_ShakeRotationAmplitude.GetValue(),
				rotFreParam = m_ShakeRotationFrequency.GetValue(),
				offset = m_ShakeOffset.GetValue(),
				fadeOut = m_ShakeFadeOut.GetValue(),
				isRandom = m_ShakeRandom.GetValue(),
				m_dampingTime = m_ShakeDampingTime.GetValue(),
				type = m_ShakeType.GetValue()
			};
			m_CameraShakeTactics?.StopShakeCamera();
			m_CameraShakeTactics = CameraManager.GetTactics();
			if (m_CameraShakeTactics != null)
			{
				m_CameraShakeTactics.ShakeCamera(shakeData, value);
			}
		}
	}

	private void CancelStrongShakeTimers()
	{
		if (m_StrongShakeDelayTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_StrongShakeDelayTimerId);
			m_StrongShakeDelayTimerId = 0;
		}
	}

	private void RegisterStartTriggerListener()
	{
		if (!IsPlayableObjectEntityReady(m_StartPlayableTriggerCollider))
		{
			return;
		}
		int playableObjectEntityId = GetPlayableObjectEntityId(m_StartPlayableTriggerCollider);
		if (m_StartTriggerListenedEntityId == playableObjectEntityId)
		{
			return;
		}
		UnregisterStartTriggerListener();
		if (m_StartPlayableTriggerCollider.entityHandle.GetEntity<AliveEntity>()?.model is ICollider collider)
		{
			if (m_StartTriggerHandler == null)
			{
				m_StartTriggerHandler = OnStartTriggerEnter;
			}
			collider.AddCollisionProbeEnterHandler(null, isTrigger: true, ECollisionMask.Hero, m_StartTriggerHandler);
			m_StartTriggerListenedEntityId = playableObjectEntityId;
			TryExecuteStartTriggerFallback();
		}
	}

	private void UnregisterStartTriggerListener()
	{
		if (m_StartTriggerListenedEntityId == 0 || m_StartTriggerHandler == null)
		{
			m_StartTriggerListenedEntityId = 0;
			return;
		}
		(EntityManager.GetEntity(m_StartTriggerListenedEntityId)?.GetEntity<AliveEntity>()?.model as ICollider)?.RemoveCollisionProbeEnterHandler(null, ECollisionMask.Hero, m_StartTriggerHandler);
		m_StartTriggerListenedEntityId = 0;
	}

	private void OnStartTriggerEnter(ICollisionProbe probe)
	{
		if (!m_StartTriggerHandled && m_State != EScapeState.Playing && m_State != EScapeState.Completed && IsControllingHeroProbe(probe))
		{
			m_StartTriggerHandled = true;
			StopStartTriggerFallbackTimer();
			UnregisterStartTriggerListener();
			OnPlayStartTriggered();
		}
	}

	private void StartStartTriggerFallbackTimer()
	{
		if (UIManager.IsPageOpeningOrOpened("PageFailureEntrust"))
		{
			return;
		}
		StopStartTriggerFallbackTimer();
		m_StartTriggerFallbackTimerId = AzurWorld.Instance.worldTimer.Once((float d) =>
		{
			m_StartTriggerFallbackTimerId = 0;
			if (!m_StartTriggerHandled && m_State == EScapeState.Idle)
			{
				m_StartTriggerFallbackPending = true;
				TryExecuteStartTriggerFallback();
			}
		}, 2f);
	}

	private void TryExecuteStartTriggerFallback()
	{
		if (!m_StartTriggerFallbackPending || m_StartTriggerHandled || m_State != EScapeState.Idle || !IsPlayableObjectEntityReady(m_StartPlayableTriggerCollider))
		{
			return;
		}
		m_StartTriggerFallbackPending = false;
		Vector3 targetPos = m_StartPlayableTriggerCollider.GetWorldPosition();
		int generation = ++m_StartTriggerFallbackGeneration;
		if (!UIManager.IsPageOpeningOrOpened("loading"))
		{
			WorldAdapter.ShowUILoading();
			TimerMgr.instance.Once((float d) =>
			{
				UIManager.Close("loading");
			}, 1f);
		}
		TimerMgr.instance.Once((float d) =>
		{
			if (generation == m_StartTriggerFallbackGeneration && !m_StartTriggerHandled && m_State == EScapeState.Idle && m_HasStartListening)
			{
				HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
				if (heroEntity != null && heroEntity.isAlive && heroEntity.SafeSetPosition(targetPos, forceMovement: true))
				{
					m_StartTriggerHandled = true;
					UnregisterStartTriggerListener();
					OnPlayStartTriggered();
				}
			}
		}, 0.5f);
	}

	private void StopStartTriggerFallbackTimer()
	{
		m_StartTriggerFallbackGeneration++;
		if (m_StartTriggerFallbackTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_StartTriggerFallbackTimerId);
			m_StartTriggerFallbackTimerId = 0;
		}
		m_StartTriggerFallbackPending = false;
	}

	private void RegisterSuccTriggerListener()
	{
		if (!IsPlayableObjectEntityReady(m_SuccTriggerCollider))
		{
			return;
		}
		int playableObjectEntityId = GetPlayableObjectEntityId(m_SuccTriggerCollider);
		if (m_SuccTriggerListenedEntityId == playableObjectEntityId)
		{
			return;
		}
		UnregisterSuccTriggerListener();
		if (m_SuccTriggerCollider.entityHandle.GetEntity<AliveEntity>()?.model is ICollider collider)
		{
			if (m_SuccTriggerHandler == null)
			{
				m_SuccTriggerHandler = OnSuccTriggerEnter;
			}
			collider.AddCollisionProbeEnterHandler(null, isTrigger: true, ECollisionMask.Hero, m_SuccTriggerHandler);
			m_SuccTriggerListenedEntityId = playableObjectEntityId;
			m_SuccTriggerRegisterTime = Time.time;
		}
	}

	private void UnregisterSuccTriggerListener()
	{
		if (m_SuccTriggerListenedEntityId == 0 || m_SuccTriggerHandler == null)
		{
			m_SuccTriggerListenedEntityId = 0;
			return;
		}
		(EntityManager.GetEntity(m_SuccTriggerListenedEntityId)?.GetEntity<AliveEntity>()?.model as ICollider)?.RemoveCollisionProbeEnterHandler(null, ECollisionMask.Hero, m_SuccTriggerHandler);
		m_SuccTriggerListenedEntityId = 0;
	}

	private void OnSuccTriggerEnter(ICollisionProbe probe)
	{
		if (m_State == EScapeState.Playing && IsControllingHeroProbe(probe) && !(Time.time - m_SuccTriggerRegisterTime < 1f))
		{
			UnregisterSuccTriggerListener();
			OnEscapeComplete();
		}
	}

	private void TryRegisterTriggerListener(int index)
	{
		if (index < 0 || index >= m_TriggerColliders.Count)
		{
			return;
		}
		PlayableObject playableObject = m_TriggerColliders.get_Item(index);
		if (!IsPlayableObjectEntityReady(playableObject))
		{
			return;
		}
		int playableObjectEntityId = GetPlayableObjectEntityId(playableObject);
		if (m_TriggerListenedEntityIds.TryGetValue(index, out var value))
		{
			if (value == playableObjectEntityId)
			{
				return;
			}
			UnregisterTriggerListener(index);
		}
		if (!(playableObject.entityHandle.GetEntity<AliveEntity>()?.model is ICollider collider))
		{
			return;
		}
		if (!m_TriggerHandlers.TryGetValue(index, out var value2))
		{
			int capturedIndex = index;
			value2 = (ICollisionProbe probe) =>
			{
				OnTriggerColliderEnter(probe, capturedIndex);
			};
			m_TriggerHandlers.set_Item(index, value2);
		}
		collider.AddCollisionProbeEnterHandler(null, isTrigger: true, ECollisionMask.Hero, value2);
		m_TriggerListenedEntityIds.set_Item(index, playableObjectEntityId);
	}

	private void UnregisterTriggerListener(int index)
	{
		if (m_TriggerListenedEntityIds.TryGetValue(index, out var value))
		{
			m_TriggerListenedEntityIds.Remove(index);
			if (m_TriggerHandlers.TryGetValue(index, out var value2))
			{
				(EntityManager.GetEntity(value)?.GetEntity<AliveEntity>()?.model as ICollider)?.RemoveCollisionProbeEnterHandler(null, ECollisionMask.Hero, value2);
			}
		}
	}

	private void UnregisterAllTriggerListeners()
	{
		if (m_TriggerListenedEntityIds.Count > 0)
		{
			foreach (int item in new List<int>(m_TriggerListenedEntityIds.Keys))
			{
				UnregisterTriggerListener(item);
			}
		}
		m_TriggerListenedEntityIds.Clear();
		m_TriggerHandlers.Clear();
		m_TriggeredIndices.Clear();
	}

	private void OnTriggerColliderEnter(ICollisionProbe probe, int triggerIndex)
	{
		if (m_State != EScapeState.Playing)
		{
			return;
		}
		if (!IsControllingHeroProbe(probe))
		{
			int? num = (probe as IEntityCollisionProbe)?.entityHandle?.entity?.data?.entityId;
			if (num.HasValue)
			{
				num.GetValueOrDefault();
			}
		}
		else if (!m_TriggeredIndices.Contains(triggerIndex))
		{
			m_TriggeredIndices.Add(triggerIndex);
			m_CurTriggerIndex.SetValue(triggerIndex);
			int num2 = ((triggerIndex < m_StoryIds.Length) ? m_StoryIds[triggerIndex] : 0);
			m_CurTriggerStoryId.SetValue(num2);
			if (num2 != 0)
			{
				m_OnTriggerEntered.Call(m_CurrentFlow);
			}
			TriggerFallBuildByIndex(triggerIndex);
		}
	}

	private bool IsControllingHeroProbe(ICollisionProbe probe)
	{
		if (!(probe is IEntityCollisionProbe { entityHandle: var entityHandle }))
		{
			return false;
		}
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid() && entityHandle.entity?.data?.entityId == controllingHeroEntity.entity?.data?.entityId)
		{
			return true;
		}
		return false;
	}

	private void InitFallBuildController(PlayableObject fallBuildPlayable)
	{
		if (fallBuildPlayable?.entity == null)
		{
			return;
		}
		int entityId = fallBuildPlayable.entity.data.entityId;
		if (m_FallBuildControllers.ContainsKey(entityId))
		{
			return;
		}
		GameObject gameObject = fallBuildPlayable.entity.transform.gameObject;
		if (gameObject == null)
		{
			return;
		}
		WorldItemVirtualStatesController componentInChildren = gameObject.GetComponentInChildren<WorldItemVirtualStatesController>(includeInactive: true);
		if (componentInChildren == null)
		{
			MJLog.LogError("[【日渡塔】逃亡玩法] FallBuild未找到WorldItemVirtualStatesController, entityId={0}", entityId, ELogModule.Playable);
			return;
		}
		WorldItemCollisionWindowReceiver worldItemCollisionWindowReceiver = gameObject.GetComponent<WorldItemCollisionWindowReceiver>();
		if (worldItemCollisionWindowReceiver == null)
		{
			worldItemCollisionWindowReceiver = gameObject.AddComponent<WorldItemCollisionWindowReceiver>();
		}
		componentInChildren.Init((string stateName) =>
		{
			if (stateName == "On")
			{
				DeactivateFallBuildCollisionWindow(entityId);
			}
		});
		componentInChildren.SetVirtualState("Off", forcePlay: true);
		BindFallBuildCollisionWindowReceiver(entityId, worldItemCollisionWindowReceiver);
		m_FallBuildControllers.set_Item(entityId, componentInChildren);
	}

	private void TriggerFallBuildByIndex(int fallBuildIndex)
	{
		if (fallBuildIndex < 0 || fallBuildIndex >= m_FallBuildObjects.Count || m_TriggeredFallBuildIndices.Contains(fallBuildIndex))
		{
			return;
		}
		m_TriggeredFallBuildIndices.Add(fallBuildIndex);
		PlayableObject playableObject = m_FallBuildObjects.get_Item(fallBuildIndex);
		if (playableObject != null && playableObject.entityHandle != null && playableObject.entityHandle.IsValid())
		{
			int entityId = playableObject.entityHandle.entity.data.entityId;
			DeactivateFallBuildCollisionWindow(entityId);
			if (m_FallBuildControllers.TryGetValue(entityId, out var value) && value != null)
			{
				value.SetVirtualState("On", forcePlay: true);
			}
			else
			{
				MJLog.LogError("[【日渡塔】逃亡玩法] 掉落建筑未缓存虚拟状态控制器, entityId={0}", entityId, ELogModule.Playable);
			}
			TriggerStrongShakeAfterDelay();
		}
	}

	private void BindFallBuildCollisionWindowReceiver(int entityId, WorldItemCollisionWindowReceiver receiver)
	{
		if (!(receiver == null))
		{
			if (m_FallBuildCollisionWindowReceivers.TryGetValue(entityId, out var value) && value != null)
			{
				value.SetCollisionActive(active: false);
				value.ActiveStateChanged -= OnFallBuildCollisionWindowChanged;
			}
			receiver.SetCollisionActive(active: false);
			m_FallBuildCollisionWindowReceivers.set_Item(entityId, receiver);
			receiver.ActiveStateChanged -= OnFallBuildCollisionWindowChanged;
			receiver.ActiveStateChanged += OnFallBuildCollisionWindowChanged;
		}
	}

	private void OnFallBuildCollisionWindowChanged(WorldItemCollisionWindowReceiver receiver, bool active)
	{
		int entityId = 0;
		bool flag = false;
		foreach (KeyValuePair<int, WorldItemCollisionWindowReceiver> fallBuildCollisionWindowReceiver in m_FallBuildCollisionWindowReceivers)
		{
			if (!(fallBuildCollisionWindowReceiver.Value != receiver))
			{
				entityId = fallBuildCollisionWindowReceiver.Key;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			if (!active)
			{
				UnregisterFallBuildCollisionListener(entityId);
			}
			else if (m_State == EScapeState.Playing)
			{
				RegisterFallBuildCollisionListener(EntityManager.GetEntity(entityId));
			}
		}
	}

	private void DeactivateFallBuildCollisionWindow(int entityId)
	{
		if (m_FallBuildCollisionWindowReceivers.TryGetValue(entityId, out var value) && value != null)
		{
			value.SetCollisionActive(active: false);
		}
		UnregisterFallBuildCollisionListener(entityId);
	}

	private void RegisterFallBuildCollisionListener(EntityHandle fallBuildEntityHandle)
	{
		if (fallBuildEntityHandle?.entity == null || !fallBuildEntityHandle.entity.IsValid())
		{
			return;
		}
		int selfEntityId = fallBuildEntityHandle.entity.data.entityId;
		if (fallBuildEntityHandle.GetEntity<AliveEntity>()?.model is ICollider collider)
		{
			UnregisterFallBuildCollisionListener(selfEntityId);
			m_FallBuildDamageApplied.Remove(selfEntityId);
			int elementId = m_DebrisElementId.GetValue();
			Action<ICollisionProbe> action = (ICollisionProbe probe) =>
			{
				OnFallBuildCollisionEnter(probe, selfEntityId, elementId);
			};
			m_FallBuildEnterHandlers.set_Item(selfEntityId, action);
			collider.AddCollisionProbeEnterHandler(null, isTrigger: true, ECollisionMask.Hero, action);
			collider.AddCollisionProbeStayHandler(null, isTrigger: true, ECollisionMask.Hero, action);
		}
	}

	private void UnregisterFallBuildCollisionListener(int entityId)
	{
		if (m_FallBuildEnterHandlers.TryGetValue(entityId, out var value))
		{
			m_FallBuildEnterHandlers.Remove(entityId);
			if (EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>()?.model is ICollider collider)
			{
				collider.RemoveCollisionProbeEnterHandler(null, ECollisionMask.Hero, value);
				collider.RemoveCollisionProbeStayHandler(null, ECollisionMask.Hero, value);
			}
		}
	}

	private void OnFallBuildCollisionEnter(ICollisionProbe probe, int selfEntityId, int elementId)
	{
		if (m_State != EScapeState.Playing || m_FallBuildDamageApplied.Contains(selfEntityId) || !m_FallBuildEnterHandlers.ContainsKey(selfEntityId) || !m_FallBuildCollisionWindowReceivers.TryGetValue(selfEntityId, out var value) || value == null || !value.IsActive || !IsControllingHeroProbe(probe))
		{
			return;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid() && IsCurrentFallBuildOverlap((EntityManager.GetEntity(selfEntityId)?.GetEntity<AliveEntity>()?.model as ICollider)?.GetCollider(null), probe))
		{
			m_FallBuildDamageApplied.Add(selfEntityId);
			if (elementId != 0)
			{
				int entityId = controllingHeroEntity.entity.data.entityId;
				AliveElementSystem.InjectElement(elementId, 0, entityId, entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
				{
					relatedIndex = 0uL,
					skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
					source_id = 12L,
					opTime = (ulong)TimeUtility.NowMillisecond
				}, null, 0, null, 0, 0uL);
				m_PendingFailHeroEntityId = entityId;
				RegisterHeroDeadHandler();
			}
		}
	}

	private static bool IsCurrentFallBuildOverlap(Collider collider, ICollisionProbe probe)
	{
		if (probe == null || !probe.Enabled || collider == null || !(collider is BoxCollider { enabled: not false, isTrigger: not false } boxCollider) || !boxCollider.gameObject.activeInHierarchy)
		{
			return false;
		}
		Transform transform = boxCollider.transform;
		float3 extent = math.abs(transform.lossyScale) * boxCollider.size * 0.5f;
		GBoxOriented gBoxOriented = new GBoxOriented(transform.TransformPoint(boxCollider.center), extent, transform.right, transform.up);
		float4 probe2 = probe.GetProbe();
		return gBoxOriented.SDF(probe2.xyz) <= probe2.w;
	}

	private void OnFormationAllDying(EPlayerEvent id, VarList args)
	{
		if (m_State == EScapeState.Playing && !m_FormationAllDeadHandled)
		{
			m_State = EScapeState.Idle;
			m_FormationAllDeadHandled = true;
			m_PendingFailHeroEntityId = 0;
			UnregisterHeroDeadHandler();
			m_OnFormationAllDead.Call(m_CurrentFlow);
		}
	}

	private void OnPendingFailHeroDead(EntityHandle entityHandle)
	{
		if (m_PendingFailHeroEntityId == 0)
		{
			return;
		}
		AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data.entityId == m_PendingFailHeroEntityId)
		{
			if (AzurWorld.playerMgr.myPlayerData.IsFormationAce(m_PendingFailHeroEntityId))
			{
				m_PendingFailHeroEntityId = 0;
				UnregisterHeroDeadHandler();
			}
			else
			{
				m_PendingFailHeroEntityId = 0;
				UnregisterHeroDeadHandler();
				m_OnTriggerOpenFailPage.Call(m_CurrentFlow);
			}
		}
	}

	private void RegisterHeroDeadHandler()
	{
		EntityManager.RemoveOnEntityDeadHandler(OnPendingFailHeroDead);
		EntityManager.AddOnEntityDeadHandler(OnPendingFailHeroDead);
	}

	private void UnregisterHeroDeadHandler()
	{
		EntityManager.RemoveOnEntityDeadHandler(OnPendingFailHeroDead);
	}

	private void TeleportControllingHero(Vector3 pos)
	{
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity != null && heroEntity.isAlive)
		{
			heroEntity.SafeSetPosition(pos);
			return;
		}
		m_PendingTeleportPos = pos;
		RegisterSwitchHeroFinishHandler();
	}

	private void OnSwitchHeroFinish(EPlayerEvent id, VarList args)
	{
		if (m_PendingTeleportPos.HasValue)
		{
			Vector3 value = m_PendingTeleportPos.Value;
			m_PendingTeleportPos = null;
			UnregisterSwitchHeroFinishHandler();
			(EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>())?.SafeSetPosition(value);
		}
	}

	private void RegisterSwitchHeroFinishHandler()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerSwitchHeroFinish, OnSwitchHeroFinish);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerSwitchHeroFinish, OnSwitchHeroFinish);
	}

	private void UnregisterSwitchHeroFinishHandler()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerSwitchHeroFinish, OnSwitchHeroFinish);
	}

	private void DestroyAllFallBuilds()
	{
		UnbindAllFallBuildCollisionWindowReceivers();
		UnregisterAllFallBuildCollisionListeners();
		DisposeAllFallBuildControllers();
		for (int num = m_FallBuildObjects.Count - 1; num >= 0; num--)
		{
			m_FallBuildObjects.get_Item(num)?.DestroyEntity();
		}
		m_FallBuildObjects.Clear();
		m_TriggeredFallBuildIndices.Clear();
	}

	private void DisposeFallBuildController(int entityId)
	{
		DeactivateFallBuildCollisionWindow(entityId);
		if (m_FallBuildCollisionWindowReceivers.TryGetValue(entityId, out var value))
		{
			if (value != null)
			{
				value.ActiveStateChanged -= OnFallBuildCollisionWindowChanged;
			}
			m_FallBuildCollisionWindowReceivers.Remove(entityId);
		}
		if (m_FallBuildControllers.TryGetValue(entityId, out var value2))
		{
			value2?.Dispose();
			m_FallBuildControllers.Remove(entityId);
		}
		m_FallBuildDamageApplied.Remove(entityId);
	}

	private void DisposeAllFallBuildControllers()
	{
		foreach (KeyValuePair<int, WorldItemVirtualStatesController> fallBuildController in m_FallBuildControllers)
		{
			fallBuildController.Value?.Dispose();
		}
		m_FallBuildControllers.Clear();
	}

	private void UnregisterAllFallBuildCollisionListeners()
	{
		if (m_FallBuildEnterHandlers.Count == 0)
		{
			return;
		}
		foreach (int item in new List<int>(m_FallBuildEnterHandlers.Keys))
		{
			UnregisterFallBuildCollisionListener(item);
		}
		m_FallBuildEnterHandlers.Clear();
		m_FallBuildDamageApplied.Clear();
	}

	private void UnbindAllFallBuildCollisionWindowReceivers()
	{
		foreach (KeyValuePair<int, WorldItemCollisionWindowReceiver> fallBuildCollisionWindowReceiver in m_FallBuildCollisionWindowReceivers)
		{
			WorldItemCollisionWindowReceiver value = fallBuildCollisionWindowReceiver.Value;
			if (!(value == null))
			{
				value.SetCollisionActive(active: false);
				value.ActiveStateChanged -= OnFallBuildCollisionWindowChanged;
			}
		}
		m_FallBuildCollisionWindowReceivers.Clear();
	}

	private void StartResolveGateEntity()
	{
		StopResolveGateTimer();
		m_GateResolveCheckCount = 0;
		m_GateResolveTimerId = AzurWorld.Instance.worldTimer.Repeat(OnResolveGateEntityTick, 0.2f);
	}

	private void OnResolveGateEntityTick(float dt)
	{
		m_GateResolveCheckCount++;
		if (TryResolveGateEntity())
		{
			StopResolveGateTimer();
		}
		else if (m_GateResolveCheckCount >= 50)
		{
			MJLog.LogError("[【日渡塔】逃亡玩法] 大门物件EntityHandle解析超时，已检查{0}次", 50, ELogModule.Playable);
			StopResolveGateTimer();
		}
	}

	private bool TryResolveGateEntity()
	{
		EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity(m_ControlledObjWorldMapId);
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		m_GateEntityHandle.SetValue(entityHandle);
		return true;
	}

	private void StopResolveGateTimer()
	{
		if (m_GateResolveTimerId != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_GateResolveTimerId);
			m_GateResolveTimerId = 0;
		}
	}

	private static int ParseTagIndex(string tag)
	{
		if (string.IsNullOrEmpty(tag))
		{
			return int.MaxValue;
		}
		int num = tag.LastIndexOf('_');
		if (num < 0 || num >= tag.Length - 1)
		{
			return int.MaxValue;
		}
		if (!int.TryParse(tag.Substring(num + 1), out var result))
		{
			return int.MaxValue;
		}
		return result;
	}

	private static bool IsFallBuildPlayable(PlayableObject playableObj)
	{
		if (playableObj == null)
		{
			return false;
		}
		return playableObj.tag?.StartsWith("FallBuild") == true;
	}

	private static bool IsPlayableObjectEntityReady(PlayableObject playableObj)
	{
		if (playableObj?.entityHandle != null)
		{
			return playableObj.entityHandle.IsValid();
		}
		return false;
	}

	private static int GetPlayableObjectEntityId(PlayableObject playableObj)
	{
		return (playableObj?.entityHandle?.entity?.data?.entityId).GetValueOrDefault();
	}

	private void ParseStoryIds()
	{
		string value = m_StoryIdsStr.GetValue();
		if (string.IsNullOrEmpty(value))
		{
			m_StoryIds = Array.Empty<int>();
			return;
		}
		string[] array = value.Split('|');
		m_StoryIds = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (!int.TryParse(array[i], out m_StoryIds[i]))
			{
				m_StoryIds[i] = 0;
			}
		}
	}

	private void StopAllTimers()
	{
		StopResolveGateTimer();
		CancelStrongShakeTimers();
		StopStartTriggerFallbackTimer();
	}

	private void OnWorldItemFallStepTransport(EWorldEvent id, VarList args)
	{
		if (m_State == EScapeState.Playing)
		{
			RequestResetMask();
			ResetInternal();
			m_OnTriggerLogicReset.Call(m_CurrentFlow);
		}
	}

	private void ResetInternal()
	{
		if (m_State == EScapeState.Playing)
		{
			TeleportControllingHero(m_TriggerResetMovePos.value);
		}
		StopUpdateRunning();
		StopAllTimers();
		StopShake();
		UnsubscribePlayableObjectEvents();
		UnregisterStartTriggerListener();
		UnregisterSuccTriggerListener();
		UnregisterAllTriggerListeners();
		DestroyAllFallBuilds();
		m_TriggerColliders.Clear();
		m_TriggeredFallBuildIndices.Clear();
		m_StartPlayableTriggerCollider = null;
		m_SuccTriggerCollider = null;
		m_StartTriggerHandled = false;
		m_HasStartListening = false;
		m_PendingResetInit = false;
		m_StoryIds = Array.Empty<int>();
		m_CurTriggerIndex.SetValue(0);
		m_CurTriggerStoryId.SetValue(0);
		m_PendingFailHeroEntityId = 0;
		UnregisterHeroDeadHandler();
		m_PendingTeleportPos = null;
		UnregisterSwitchHeroFinishHandler();
		m_State = EScapeState.Idle;
	}

	private void RequestResetMask()
	{
		if (!s_ResetMaskActive)
		{
			s_ResetMaskActive = true;
			BlackMaskManager.Instance.Play(new BlackMaskRequest
			{
				SlotType = EBlackMaskSlotType.Unified,
				Source = EBlackMaskSource.Playable,
				Timing = BlackMaskTiming.FromSegments(0f, 0f, 0.25f),
				Priority = 1100,
				BlockInput = true,
				OnClosed = OnResetMaskClosed
			});
			StopResetMaskFailsafe();
			s_ResetMaskFailsafeTimerId = TimerMgr.instance.Once(OnResetMaskFailsafeTimeout, 60f);
		}
	}

	private static void ReleaseResetMask(string reason)
	{
		if (s_ResetMaskActive)
		{
			s_ResetMaskActive = false;
			StopResetMaskFailsafe();
			BlackMaskManager.Instance.Close(EBlackMaskSource.Playable, reason);
		}
	}

	private static void OnResetMaskFailsafeTimeout(float deltaTime)
	{
		s_ResetMaskFailsafeTimerId = 0;
		ReleaseResetMask("SunsetTowerScape.ResetMaskFailsafe");
	}

	private static void OnResetMaskClosed(bool success)
	{
		if (!BlackMaskManager.Instance.IsShowing(EBlackMaskSource.Playable) && !BlackMaskManager.Instance.IsPending(EBlackMaskSource.Playable))
		{
			s_ResetMaskActive = false;
		}
	}

	private static void StopResetMaskFailsafe()
	{
		if (s_ResetMaskFailsafeTimerId != 0)
		{
			TimerMgr.instance.Stop(s_ResetMaskFailsafeTimerId);
			s_ResetMaskFailsafeTimerId = 0;
		}
	}
}
