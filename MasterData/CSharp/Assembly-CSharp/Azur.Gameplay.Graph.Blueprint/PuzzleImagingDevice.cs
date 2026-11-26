using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Tools;
using Runtime.Collision;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Lens.Gameplay.Modules.BigWorld.CanvasCore.Design.Color("9400D3")]
[Name("【日渡塔】造影仪", 0)]
[Category("世界/解谜")]
[Description("【日渡塔】造影仪")]
public class PuzzleImagingDevice : WorldFlowNode
{
	private enum EImagingState
	{
		Recording,
		PostRecording,
		Playback
	}

	private ChallengeOperateHandle m_ChallengeHandle;

	private const float C_RecordCountdownDeadLine = 3f;

	private const float C_RecordFallbackMargin = 5f;

	private int m_RecordFallbackTimerId = -1;

	private FlowOutput m_StartRecordPerformanceFinish;

	private FlowOutput m_StartRecordFlowFinish;

	private FlowOutput m_DownTimeFinishRecordFlow;

	private FlowOutput m_TriggerStopRecordFlow;

	private FlowOutput m_PhantomAppear;

	private FlowOutput m_PhantomDisappear;

	private Flow m_CurFlow;

	[Name("关卡相机挂接位置", 0)]
	public BBParameter<Transform> m_CurImagingDeviceTransform;

	[Name("溶解时间", 0)]
	public BBParameter<float> m_DissolveTime = new BBParameter<float>(0.5f);

	[Name("渐隐时间", 0)]
	public BBParameter<float> m_FadeTime = new BBParameter<float>(0.5f);

	[Name("幻影距离", 0)]
	public BBParameter<float> m_PhantomDistance = new BBParameter<float>(3.5f);

	[Name("录制时长(秒)", 0)]
	public BBParameter<float> m_RecordDuration = new BBParameter<float>(5f);

	[Name("特效延迟fade时间", 0)]
	public BBParameter<float> m_EffectFadeDelay = new BBParameter<float>(1.5f);

	[Name("是否为第一个造影仪", 0)]
	public BBParameter<bool> m_isFirstImaging = new BBParameter<bool>(value: false);

	[Name("主任务ID", 0)]
	public BBParameter<int> m_TriggerInteractionTaskId = new BBParameter<int>(104002);

	[Name("主任务ID对应节点", 0)]
	public BBParameter<int> m_TriggerInteractionTaskNode = new BBParameter<int>(8);

	[Name("是否处于回放状态", 0)]
	public BBParameter<bool> m_IsPlaybackState = new BBParameter<bool>(value: false);

	[Name("幻影出现位置", 0)]
	public BBParameter<Vector3> m_PhantomAppearPos = new BBParameter<Vector3>(Vector3.zero);

	[Name("幻影消失位置", 0)]
	public BBParameter<Vector3> m_PhantomDisappearPos = new BBParameter<Vector3>(Vector3.zero);

	[Name("造影仪提示文本", 0)]
	public BBParameter<string> m_ImagingDeviceTipsText = new BBParameter<string>(string.Empty);

	private static int s_ActiveEntityId = -1;

	private static PuzzleImagingDevice s_ActiveDevice;

	private int m_SelfEntityId = -1;

	private EImagingState? m_State;

	private EntityHandle m_OriginalControllingEntity;

	private bool m_OriginalControllingEntityHidden;

	private int m_RecordUniqueId;

	private bool m_RerecordFadingOut;

	private bool m_RerecordRecordArmed;

	private static EntityHandle s_SharedPhantomPlayerEntity;

	private static EntityHandle s_SharedPhantomEntity;

	private static bool s_SharedPhantomCreating;

	private static int s_SharedPhantomCreateVersion;

	private static int s_SharedPhantomCreatingVersion;

	private static bool s_StandInPlaced;

	private static bool s_PhantomInteractAnimPlayed;

	private static PuzzleImagingDevice s_StandInPendingDevice;

	private static EntityHandle s_SharedRecordingHeroEntity;

	private static PuzzleImagingDevice s_RecordingHeroOwner;

	private static int s_SharedRecordingHeroCreateEntityId;

	private static int s_SharedRecordingHeroCreateVersion;

	private static bool s_SharedRecordingHeroCreating;

	private static PuzzleImagingDevice s_RecordingHeroWaitingDevice;

	private EffectPool.EffectHandleRef m_ShowEffectHandleRef;

	private EffectPool.EffectHandleRef m_HideEffectHandleRef;

	private EffectPool.EffectHandleRef m_GhostEffectHandleRef;

	private EffectMaterialHelper m_CachedGhostEffectMaterialHelper;

	private CharacterFadeGroup m_CachedGhostCharacterFadeGroup;

	private readonly List<int> m_TimerIds = new List<int>(8);

	private bool m_IsStopped;

	private const string GHOST_EFFECT_PATH = "Effect/World/Puzzle/pre_riduta_ghostfade.prefab";

	private const string SHOW_EFFECT_PATH = "Effect/World/Puzzle/pre_riduta_phantom_01.prefab";

	private const string HIDE_EFFECT_PATH = "Effect/World/Puzzle/pre_riduta_phantom_02.prefab";

	private const string SWAP_CHANGE_MEDIA_PACK = "pre_common_changeplayer_02";

	private const int PHANTOM_INVINCIBLE_ELEMENT_ID = 600028;

	private const float ACTIVE_DEVICE_CHECK_INTERVAL = 0.3f;

	private int m_ActiveDeviceCheckTimerId = -1;

	private bool m_InteractUiHiddenByOther;

	private bool m_RecordingUIInputLocked;

	private Vector3 m_InteractPosition;

	private Quaternion m_InteractRotation;

	private static readonly int[] s_LimitInputIds = new int[6] { 10101, 10102, 10103, 10105, 10106, 10107 };

	private static bool s_PhantomHeroProbeRegistered = false;

	private int m_OriginalCollisionType = -1;

	private EntityHandle m_CollisionTypeEntity;

	protected override void RegisterPorts()
	{
		AddFlowInput("触发倒计时UI打开", OnStartDownTime);
		AddFlowInput("开始记录", OnStartRecord);
		AddFlowInput("结束记录", OnEndRecord);
		AddFlowInput("开始回放", OnStartPlayback);
		AddFlowInput("恢复角色后修正位置", OnFixPositionAfterRestore);
		AddFlowInput("重置造影仪", OnResetImagingDevice);
		m_StartRecordPerformanceFinish = AddFlowOutput("开始录制表现结束");
		m_StartRecordFlowFinish = AddFlowOutput("开始录制流程结束");
		m_DownTimeFinishRecordFlow = AddFlowOutput("录制倒计时UI结束");
		m_TriggerStopRecordFlow = AddFlowOutput("录制期间被意外中止");
		m_PhantomAppear = AddFlowOutput("录制幻影对象创建");
		m_PhantomDisappear = AddFlowOutput("录制幻影对象消失");
	}

	protected override void OnStart()
	{
		m_ChallengeHandle = default;
		m_IsStopped = false;
		m_InteractUiHiddenByOther = false;
		m_RecordingUIInputLocked = false;
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EWorldItemFallStepTransport, OnWorldItemFallStepTransport);
		if (m_CurImagingDeviceTransform.value == null)
		{
			m_CurImagingDeviceTransform.value = entity.entity.data.transform.GetRawTransform();
		}
		WorldItemEntity worldItemEntity = entity.GetEntity<WorldItemEntity>();
		if (worldItemEntity == null || !worldItemEntity.IsValid())
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(worldItemEntity.data.worldMapId, AzurWorld.Instance.CurWorldId);
		if (!(data == null))
		{
			string expandParam = data.GetExpandParam("isFirstImaging");
			m_isFirstImaging.value = !string.IsNullOrEmpty(expandParam);
			string expandParam2 = data.GetExpandParam("triggerInteractionTaskId");
			if (!string.IsNullOrEmpty(expandParam2))
			{
				m_TriggerInteractionTaskId.value = int.Parse(expandParam2);
			}
			string expandParam3 = data.GetExpandParam("triggerInteractionTaskNode");
			if (!string.IsNullOrEmpty(expandParam3))
			{
				m_TriggerInteractionTaskNode.value = int.Parse(expandParam3);
			}
			string expandParam4 = data.GetExpandParam("imagingDeviceRecordTime");
			if (!string.IsNullOrEmpty(expandParam4))
			{
				m_RecordDuration.value = float.Parse(expandParam4);
			}
			string expandParam5 = data.GetExpandParam("imagingDeviceTipsText");
			if (!string.IsNullOrEmpty(expandParam5))
			{
				m_ImagingDeviceTipsText.value = expandParam5;
			}
			EnsureSharedEntitiesCreated();
		}
	}

	protected override void OnStop()
	{
		ResetNode();
	}

	protected override void OnNodeReset()
	{
		ResetNode();
	}

	private void ResetNode()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EWorldItemFallStepTransport, OnWorldItemFallStepTransport);
		StopActiveDeviceCheckTimer();
		ResetInternal();
		DestroySharedEntities();
	}

	private void OnActiveDeviceCheckTick(float deltaTime)
	{
		if (m_SelfEntityId != -1 && s_ActiveEntityId != m_SelfEntityId)
		{
			StopActiveDeviceCheckTimer();
			ResetInternalForDeviceSwitch();
		}
	}

	private void SetAllWorldInteractActive(bool active)
	{
		if (active == m_InteractUiHiddenByOther)
		{
			m_InteractUiHiddenByOther = !active;
			UIManager.ShowOrHide("interactive", active);
			AzurWorld.InteractMgr?.SetAllWorldInteractUIVisible(active, "PuzzleImagingDevice_" + entity.entity.data.entityId);
		}
	}

	private bool IsCurrentActiveDevice()
	{
		if (m_SelfEntityId != -1)
		{
			if (s_ActiveEntityId != -1)
			{
				return s_ActiveEntityId == m_SelfEntityId;
			}
			return true;
		}
		return false;
	}

	private void StartActiveDeviceCheckTimer()
	{
		StopActiveDeviceCheckTimer();
		m_ActiveDeviceCheckTimerId = AzurWorld.Instance.worldTimer.Repeat(OnActiveDeviceCheckTick, 0.3f);
	}

	private void StopActiveDeviceCheckTimer()
	{
		if (m_ActiveDeviceCheckTimerId != -1)
		{
			AzurWorld.Instance.worldTimer.Stop(m_ActiveDeviceCheckTimerId);
			m_ActiveDeviceCheckTimerId = -1;
		}
	}

	private void StartTimer(OnTimer callback, float delay)
	{
		m_TimerIds.Add(AzurWorld.Instance.worldTimer.Once(callback, delay));
	}

	private void StopAllTimers()
	{
		foreach (int timerId in m_TimerIds)
		{
			AzurWorld.Instance.worldTimer.Stop(timerId);
		}
		m_TimerIds.Clear();
	}

	private Vector3 GetPhantomPosition()
	{
		Transform value = m_CurImagingDeviceTransform.value;
		if (!(value != null))
		{
			return Vector3.zero;
		}
		return value.position + value.forward * m_PhantomDistance.value;
	}

	private Quaternion GetPhantomRotation()
	{
		Transform value = m_CurImagingDeviceTransform.value;
		if (!(value != null))
		{
			return Quaternion.identity;
		}
		return value.rotation;
	}

	private void CaptureInteractTransform()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (IsValidEntity(controllingEntity))
		{
			m_InteractPosition = controllingEntity.entity.transform.position;
			m_InteractRotation = controllingEntity.entity.transform.rotation;
		}
	}

	private void OnInitData()
	{
		if (s_ActiveDevice != null && s_ActiveDevice != this)
		{
			s_ActiveDevice.ResetInternalForDeviceSwitch();
		}
		s_ActiveDevice = this;
		m_SelfEntityId = entity.entity.data.entityId;
		s_ActiveEntityId = m_SelfEntityId;
		StartActiveDeviceCheckTimer();
	}

	private void OnStartDownTime(Flow flow)
	{
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Playable);
		ChallengeMutexKey sourceKey = ChallengeHelper.GetSourceKey(graph.graphTarget?.GetTarget<PlayableUnit>(), graph.GetInstanceID());
		m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(sourceKey);
		m_CurFlow = flow;
		CaptureInteractTransform();
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (IsValidEntity(controllingEntity))
		{
			m_OriginalControllingEntity = controllingEntity;
		}
		EnsureSharedEntitiesCreated();
		if (m_State == EImagingState.Playback)
		{
			StartRerecordFadeOut();
			return;
		}
		OnInitData();
		SetRecordingUIInputEnabled(enable: false);
		PlaceStandInPhantomAtInteract(playInteractAnim: true);
	}

	private void OnStartRecord(Flow flow)
	{
		m_CurFlow = flow;
		CaptureInteractTransform();
		OnInitData();
		if (m_RecordUniqueId != 0)
		{
			Singleton<RecordInputManager>.Instance.ClearRecordInfo(m_RecordUniqueId);
			m_RecordUniqueId = 0;
		}
		if (m_RerecordFadingOut)
		{
			m_RerecordRecordArmed = true;
		}
		else if (!m_State.HasValue)
		{
			StartRecordingFlow();
		}
	}

	private void StartRecordingFlow()
	{
		SetRecordingUIInputEnabled(enable: false);
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Playable);
		SetAllWorldInteractActive(active: false);
		PlaceStandInPhantomAtInteract(playInteractAnim: false);
		if (EnsureRecordingHeroEntityReady())
		{
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (SetEntityVisible(controllingEntity, visible: false))
			{
				AliveEntity aliveEntity = GetAliveEntity(controllingEntity);
				aliveEntity?.SafeSetPosition(GetPhantomPosition());
				aliveEntity?.SetRotation(GetPhantomRotation());
			}
			if (IsValidEntity(controllingEntity))
			{
				Vector3 value = controllingEntity.entity.transform.position;
				m_PhantomAppearPos.value = value;
				m_PhantomAppear.Call(m_CurFlow);
				ActivateShowEffect(value);
				AttachGhostEffect(controllingEntity.entity as HeroEntity);
			}
			StartTimer(OnDissolveShowController, 0.01f);
			StartTimer(BeginRecording, m_DissolveTime.value + 0.15f);
		}
	}

	private void OnDissolveShowController(float deltaTime)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (IsValidEntity(controllingEntity))
		{
			SetEntityVisible(controllingEntity, visible: true);
			WorldHelper.DissolveEntityNew(controllingEntity, destroy: false, m_DissolveTime.value, isShow: true);
		}
	}

	private void OnEndRecord(Flow flow)
	{
		if (m_State == EImagingState.Recording)
		{
			m_CurFlow = flow;
			OnRecordComplete();
		}
	}

	private void OnStartPlayback(Flow flow)
	{
		int entityId = entity.entity.data.entityId;
		if ((s_ActiveEntityId == -1 || s_ActiveEntityId == entityId) && !m_State.HasValue && IsValidEntity(s_SharedPhantomEntity))
		{
			m_CurFlow = flow;
			OnInitData();
			AliveEntity aliveEntity = GetAliveEntity(s_SharedPhantomEntity);
			ResetPhantomEntityState(aliveEntity);
			aliveEntity?.SafeSetPosition(GetPhantomPosition());
			aliveEntity?.SetRotation(GetPhantomRotation());
			SetPhantomVisible(visible: true);
			ActivateShowEffect(s_SharedPhantomEntity.entity.transform.position);
			WorldHelper.DissolveEntityNew(s_SharedPhantomEntity, destroy: false, m_DissolveTime.value, isShow: true);
			ChangeOperaReplayState(isStart: true);
			SetState(EImagingState.Playback);
			InjectPhantomInvincible();
			HeroEntity heroEntity = s_SharedPhantomEntity.GetEntity<HeroEntity>();
			if (heroEntity != null)
			{
				heroEntity.handler.onOperaReplayEndHandler.Add(OnOperaReplayEnd);
				AttachGhostEffect(heroEntity);
			}
			StartTimer(OnPlaybackDissolveComplete, m_DissolveTime.value + 0.1f);
		}
	}

	private void OnFixPositionAfterRestore(Flow flow)
	{
		if (m_State == EImagingState.PostRecording)
		{
			m_CurFlow = flow;
			RestoreControllingEntityToInteractPosition();
			SetState(null);
			SetRecordingUIInputEnabled(enable: true);
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
		}
	}

	private void OnResetImagingDevice(Flow flow)
	{
		m_CurFlow = flow;
		ResetImagingDevice("外部输入触发重置造影仪");
	}

	private void OnWorldItemFallStepTransport(EWorldEvent id, VarList args)
	{
		if (m_State.HasValue || m_RecordUniqueId != 0 || m_SelfEntityId != -1 || m_OriginalControllingEntityHidden || s_RecordingHeroWaitingDevice == this || s_StandInPendingDevice == this)
		{
			ResetImagingDevice("掉落回传触发重置造影仪");
		}
	}

	private void ResetImagingDevice(string reason)
	{
		StopActiveDeviceCheckTimer();
		ResetInternal(stopNode: false);
		m_TriggerStopRecordFlow.Call(m_CurFlow);
	}

	private void OnPlaybackDissolveComplete(float deltaTime)
	{
		DeactivateShowEffect();
		if (!IsCurrentActiveDevice())
		{
			return;
		}
		if (m_GhostEffectHandleRef.IsValid() && m_GhostEffectHandleRef.effect != null)
		{
			HeroEntity heroEntity = s_SharedPhantomEntity.GetEntity<HeroEntity>();
			if (heroEntity != null)
			{
				SetupGhostEffectComponents(m_GhostEffectHandleRef.effect, heroEntity.model);
			}
		}
		SetEntityVisible(EntityManager.ControllingEntity, visible: true);
	}

	private void OnOperaReplayEnd()
	{
		if (IsValidEntity(s_SharedPhantomEntity))
		{
			DetachGhostEffect();
			if (IsValidEntity(s_SharedPhantomEntity))
			{
				ActivateHideEffect(s_SharedPhantomEntity.entity.transform.position);
				WorldHelper.DissolveEntityNew(s_SharedPhantomEntity, destroy: false, m_DissolveTime.value);
			}
			if (IsCurrentActiveDevice())
			{
				AliveEntity phantomEntity = GetAliveEntity(s_SharedPhantomEntity);
				ResetPhantomEntityState(phantomEntity);
				StartTimer(OnLoopHideComplete, m_DissolveTime.value + 0.1f);
			}
		}
	}

	private void OnLoopHideComplete(float deltaTime)
	{
		DeactivateHideEffect();
		if (m_State == EImagingState.Playback && IsCurrentActiveDevice())
		{
			if (IsValidEntity(s_SharedPhantomEntity))
			{
				AliveEntity aliveEntity = GetAliveEntity(s_SharedPhantomEntity);
				ResetPhantomEntityState(aliveEntity);
				aliveEntity?.SafeSetPosition(GetPhantomPosition());
				aliveEntity?.SetRotation(GetPhantomRotation());
				ActivateShowEffect(s_SharedPhantomEntity.entity.transform.position);
				WorldHelper.DissolveEntityNew(s_SharedPhantomEntity, destroy: false, m_DissolveTime.value, isShow: true);
			}
			StartTimer(OnLoopShowComplete, m_DissolveTime.value + 0.1f);
		}
	}

	private void OnLoopShowComplete(float deltaTime)
	{
		DeactivateShowEffect();
		if (IsValidEntity(s_SharedPhantomEntity) && IsCurrentActiveDevice() && m_State == EImagingState.Playback)
		{
			HeroEntity heroEntity = s_SharedPhantomEntity.GetEntity<HeroEntity>();
			if (heroEntity != null)
			{
				AttachGhostEffect(heroEntity);
			}
			ChangeOperaReplayState(isStart: true);
		}
	}

	private void UnregisterReplayEndHandler()
	{
		if (IsValidEntity(s_SharedPhantomEntity))
		{
			s_SharedPhantomEntity.GetEntity<HeroEntity>()?.handler.onOperaReplayEndHandler.Remove(OnOperaReplayEnd);
		}
	}

	private void StartRerecordFadeOut()
	{
		if (m_RerecordFadingOut)
		{
			return;
		}
		m_RerecordFadingOut = true;
		SetRecordingUIInputEnabled(enable: false);
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Playable);
		StopAllTimers();
		DeactivateShowEffect();
		DeactivateHideEffect();
		ChangeOperaReplayState(isStart: false);
		UnregisterReplayEndHandler();
		RemovePhantomInvincible();
		DetachGhostEffect();
		if (IsValidEntity(s_SharedPhantomEntity))
		{
			HeroEntity heroEntity = s_SharedPhantomEntity.GetEntity<HeroEntity>();
			if (heroEntity != null)
			{
				ResetPhantomEntityState(heroEntity);
				heroEntity.SetRotation(GetPhantomRotation());
				heroEntity.avatarBehaviour.renderBev.ApplyFade(0f, ERenderLayer.Battle);
			}
		}
		StartTimer(OnRerecordFadeOutComplete, m_FadeTime.value);
	}

	private void OnRerecordFadeOutComplete(float deltaTime)
	{
		m_RerecordFadingOut = false;
		SetPhantomVisible(visible: false);
		if (IsValidEntity(s_SharedPhantomEntity))
		{
			s_SharedPhantomEntity.GetEntity<HeroEntity>()?.avatarBehaviour.renderBev.CancelFade(ERenderLayer.Battle);
		}
		SetState(null);
		Singleton<RecordInputManager>.Instance.ClearRecordInfo(m_RecordUniqueId);
		m_RecordUniqueId = 0;
		if (m_RerecordRecordArmed)
		{
			m_RerecordRecordArmed = false;
			StartRecordingFlow();
		}
		else
		{
			PlaceStandInPhantomAtInteract(playInteractAnim: true);
		}
	}

	private static void EnsureSharedRecordingHeroCreated()
	{
		if (!IsValidEntity(s_SharedRecordingHeroEntity) && !s_SharedRecordingHeroCreating)
		{
			StartSharedRecordingHeroCreate();
		}
	}

	private static void StartSharedRecordingHeroCreate()
	{
		s_SharedRecordingHeroCreateEntityId = 0;
		s_SharedRecordingHeroCreating = true;
		int createVersion = ++s_SharedRecordingHeroCreateVersion;
		int num = CreateRecordingHeroEntity(AzurWorld.playerMgr.myPlayerData.playerBirthPos, AzurWorld.playerMgr.myPlayerData.playerBirthRot, (EntityHandle heroEntity) =>
		{
			OnSharedRecordingHeroCreated(heroEntity, createVersion);
		}, () =>
		{
			OnSharedRecordingHeroCreateCancelled(createVersion);
		});
		if (createVersion != s_SharedRecordingHeroCreateVersion)
		{
			if (num != 0)
			{
				EntityManager.RemoveEntityWithEntityId(num);
			}
		}
		else if (s_SharedRecordingHeroCreating)
		{
			s_SharedRecordingHeroCreateEntityId = num;
			if (num == 0)
			{
				OnSharedRecordingHeroCreateCancelled(createVersion);
			}
		}
	}

	private static void OnSharedRecordingHeroCreated(EntityHandle heroEntity, int createVersion)
	{
		if (createVersion != s_SharedRecordingHeroCreateVersion || !s_SharedRecordingHeroCreating)
		{
			if (IsValidEntity(heroEntity))
			{
				EntityManager.RemoveEntityWithEntityId(heroEntity.entity.data.entityId);
			}
			return;
		}
		s_SharedRecordingHeroCreating = false;
		if (!IsValidEntity(heroEntity))
		{
			NotifyRecordingHeroCreateFailed("实例角色创建失败");
			return;
		}
		PlayerEntity mainPlayerEntity = GetMainPlayerEntity();
		if (mainPlayerEntity == null)
		{
			EntityManager.RemoveEntityWithEntityId(heroEntity.entity.data.entityId);
			NotifyRecordingHeroCreateFailed("主玩家无效");
			return;
		}
		s_SharedRecordingHeroEntity = heroEntity;
		s_SharedRecordingHeroCreateEntityId = heroEntity.entity.data.entityId;
		SetEntityVisible(heroEntity, visible: false);
		AzurWorld.Instance.SetEntityAttachToNode(heroEntity, "[Node-Player]");
		mainPlayerEntity.AddChild(heroEntity);
		CloseRecordingHeroObstacleCrossing();
		if (s_RecordingHeroWaitingDevice != null && !s_RecordingHeroWaitingDevice.m_IsStopped)
		{
			s_RecordingHeroWaitingDevice.ContinueStartRecordingFlow();
		}
		s_RecordingHeroWaitingDevice = null;
	}

	private static void OnSharedRecordingHeroCreateCancelled(int createVersion)
	{
		if (createVersion == s_SharedRecordingHeroCreateVersion && s_SharedRecordingHeroCreating)
		{
			s_SharedRecordingHeroCreating = false;
			NotifyRecordingHeroCreateFailed("实例角色创建被取消");
		}
	}

	private static void NotifyRecordingHeroCreateFailed(string reason)
	{
		if (s_RecordingHeroWaitingDevice != null && !s_RecordingHeroWaitingDevice.m_IsStopped)
		{
			s_RecordingHeroWaitingDevice.AbortRecordingHeroPreparation(reason);
		}
		s_RecordingHeroWaitingDevice = null;
	}

	private void ContinueStartRecordingFlow()
	{
		if (!m_State.HasValue)
		{
			if (!SetRecordingHeroAsControlling())
			{
				AbortRecordingHeroPreparation("实例角色切换主控失败");
			}
			else
			{
				StartRecordingFlow();
			}
		}
	}

	private static int CreateRecordingHeroEntity(Vector3 position, Quaternion rotation, Action<EntityHandle> onCreated, Action onCancelled = null)
	{
		if (onCreated == null)
		{
			return 0;
		}
		Dictionary<int, HeroCreateData> data = new Dictionary<int, HeroCreateData>(5);
		try
		{
			int mainControlIndex = -1;
			FormationUtil.TryGetCurFormationWithHero(ref data, ref mainControlIndex, AzurWorld.heroMgr.GetDefaultHeroGuid(), 199001, ECreateModule.Story);
			if (data.TryGetValue(mainControlIndex, out var value))
			{
				Azur.Gameplay.PlayerModule.HeroData heroData = AzurWorld.playerMgr.myPlayerData.heroData?.GetHero(value.heroConfigId);
				if (heroData != null)
				{
					AzurWorld.service.entity.TryGetEntitySyncBlock(heroData.guid, out var syncBlock);
					if (syncBlock.hp <= 0)
					{
						mainControlIndex = -1;
						if (!data.TryGetValue(mainControlIndex, out var value2))
						{
							value2 = ClassManager.Get<HeroCreateData>();
						}
						FormationUtil.GetClientFormationHeroCreateDataByConfigId(value.heroConfigId, ref value2);
						data.set_Item(mainControlIndex, value2);
					}
				}
			}
			if (!data.TryGetValue(mainControlIndex, out var value3))
			{
				onCreated(null);
				return 0;
			}
			value3.position = position;
			value3.rotation = rotation;
			value3.createModule = ECreateModule.Playable;
			value3.stateModeTypeMask = StateModeTypeMask.HeroStory;
			return HeroHelper.CreateHeroEntity(value3, onCreated, onCancelled);
		}
		finally
		{
			foreach (HeroCreateData value4 in data.Values)
			{
				ClassManager.Free(value4);
			}
		}
	}

	private bool EnsureRecordingHeroEntityReady()
	{
		if (IsValidEntity(s_SharedRecordingHeroEntity))
		{
			if (SetRecordingHeroAsControlling())
			{
				return true;
			}
			AbortRecordingHeroPreparation("实例角色恢复主控失败");
			return false;
		}
		if (s_SharedRecordingHeroCreating)
		{
			s_RecordingHeroWaitingDevice = this;
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (!IsValidEntity(controllingEntity))
		{
			AbortRecordingHeroPreparation("当前主控无效");
			return false;
		}
		if (!IsValidEntity(m_OriginalControllingEntity))
		{
			m_OriginalControllingEntity = controllingEntity;
		}
		s_RecordingHeroWaitingDevice = this;
		StartSharedRecordingHeroCreate();
		return false;
	}

	private bool SetRecordingHeroAsControlling()
	{
		if (!IsValidEntity(s_SharedRecordingHeroEntity))
		{
			return false;
		}
		PlayerEntity mainPlayerEntity = GetMainPlayerEntity();
		if (mainPlayerEntity == null)
		{
			return false;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (!IsValidEntity(m_OriginalControllingEntity) && IsValidEntity(controllingEntity) && !IsSameEntity(controllingEntity, s_SharedRecordingHeroEntity))
		{
			m_OriginalControllingEntity = controllingEntity;
		}
		if (!IsSameEntity(controllingEntity, s_SharedRecordingHeroEntity))
		{
			AliveEntity aliveEntity = GetAliveEntity(s_SharedRecordingHeroEntity);
			aliveEntity?.SafeSetPosition(GetPhantomPosition());
			aliveEntity?.SetRotation(GetPhantomRotation());
			ResetRecordingHeroEntityState();
		}
		SetEntityVisible(s_SharedRecordingHeroEntity, visible: true);
		if (!IsSameEntity(controllingEntity, s_SharedRecordingHeroEntity))
		{
			mainPlayerEntity.SetControllingEntity(s_SharedRecordingHeroEntity);
		}
		if (!IsSameEntity(EntityManager.ControllingEntity, s_SharedRecordingHeroEntity))
		{
			return false;
		}
		s_RecordingHeroOwner = this;
		return true;
	}

	private static void ResetRecordingHeroEntityState()
	{
		AliveEntity aliveEntity = GetAliveEntity(s_SharedRecordingHeroEntity);
		if (aliveEntity != null)
		{
			aliveEntity.state.ResetDefaultParameter();
			aliveEntity.state.ForceChangeState(EFsmStateType.Idle);
			aliveEntity.Play("Idle");
			aliveEntity.data.aliveProperty.SetHp(aliveEntity.data.aliveProperty.GetBattlePropertyCurrentValue(5), fromServer: true);
		}
	}

	private EntityHandle RestoreOriginalControllingEntity()
	{
		EntityHandle originalControllingEntity = GetOriginalControllingEntity();
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (IsValidEntity(originalControllingEntity) && (!IsValidEntity(controllingEntity) || IsSameEntity(controllingEntity, s_SharedRecordingHeroEntity)))
		{
			SetEntityVisible(originalControllingEntity, visible: true);
			GetMainPlayerEntity()?.SetControllingEntity(originalControllingEntity);
			controllingEntity = EntityManager.ControllingEntity;
		}
		if (m_OriginalControllingEntityHidden)
		{
			SetEntityVisible(originalControllingEntity, visible: true);
			m_OriginalControllingEntityHidden = false;
		}
		return controllingEntity;
	}

	private EntityHandle GetOriginalControllingEntity()
	{
		if (IsValidEntity(m_OriginalControllingEntity))
		{
			return m_OriginalControllingEntity;
		}
		EntityHandle entityHandle = AzurWorld.playerMgr?.myPlayerData?.GetHeroEntity();
		if (IsValidEntity(entityHandle) && !IsSameEntity(entityHandle, s_SharedRecordingHeroEntity))
		{
			m_OriginalControllingEntity = entityHandle;
		}
		return m_OriginalControllingEntity;
	}

	private void ParkRecordingHeroEntity(bool restoreController)
	{
		EntityHandle entityHandle = s_SharedRecordingHeroEntity;
		if (restoreController)
		{
			RestoreOriginalControllingEntity();
		}
		if (!IsValidEntity(entityHandle) || !IsSameEntity(EntityManager.ControllingEntity, entityHandle))
		{
			if (IsValidEntity(entityHandle))
			{
				RemoveRecordingHeroInvincible();
				SetEntityVisible(entityHandle, visible: false);
			}
			if (s_RecordingHeroOwner == this)
			{
				s_RecordingHeroOwner = null;
			}
			m_OriginalControllingEntity = null;
			m_OriginalControllingEntityHidden = false;
		}
	}

	private void AbortRecordingHeroPreparation(string reason)
	{
		StopRecordCountdown();
		ParkRecordingHeroEntity(restoreController: true);
		SetCertainInputEnable(enable: true);
		SetState(null);
		m_TriggerStopRecordFlow.Call(m_CurFlow);
		SetRecordingUIInputEnabled(enable: true);
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
	}

	private void EnsureSharedEntitiesCreated()
	{
		EnsureSharedPhantomCreated();
		EnsureSharedRecordingHeroCreated();
	}

	private static void EnsureSharedPhantomCreated()
	{
		if (!IsValidEntity(s_SharedPhantomPlayerEntity) && !s_SharedPhantomCreating)
		{
			s_SharedPhantomCreating = true;
			s_SharedPhantomCreatingVersion = ++s_SharedPhantomCreateVersion;
			PlayerData playerData = new PlayerData();
			playerData.UUID = 114514uL;
			playerData.SetEntityType(EEntityType.Player);
			playerData.SetEntityId(EntityManager.GenerateRandomEntityId());
			playerData.SetPlayerNetworkState(EPlayerNetworkState.LocalAIControlled);
			EntityManager.CreatePlayer(playerData, OnSharedPhantomPlayerCreated);
		}
	}

	private static void OnSharedPhantomPlayerCreated(EntityHandle playerEntityHandle)
	{
		if (s_SharedPhantomCreatingVersion != s_SharedPhantomCreateVersion)
		{
			if (IsValidEntity(playerEntityHandle))
			{
				EntityManager.RemoveEntityWithEntityId(playerEntityHandle.entity.data.entityId);
			}
			return;
		}
		if (!IsValidEntity(playerEntityHandle))
		{
			s_SharedPhantomCreating = false;
			return;
		}
		s_SharedPhantomPlayerEntity = playerEntityHandle;
		HeroCreateData data = ClassManager.Get<HeroCreateData>();
		data.createModule = ECreateModule.None;
		data.isPhantomHero = true;
		MyPlayerHelper.GetHeroCreateDataByConfigId((AzurWorld.playerMgr.myPlayerData.baseInfoData.sex == EPlayerSexType.Male) ? 199002 : 199001, ref data);
		data.position = AzurWorld.playerMgr.myPlayerData.playerBirthPos;
		data.rotation = AzurWorld.playerMgr.myPlayerData.playerBirthRot;
		HeroHelper.CreateHeroEntity(data, OnSharedPhantomHeroCreated);
		ClassManager.Free(data);
	}

	private static void OnSharedPhantomHeroCreated(EntityHandle heroEntityHandle)
	{
		s_SharedPhantomCreating = false;
		if (s_SharedPhantomCreatingVersion != s_SharedPhantomCreateVersion)
		{
			if (IsValidEntity(heroEntityHandle))
			{
				EntityManager.RemoveEntityWithEntityId(heroEntityHandle.entity.data.entityId);
			}
			return;
		}
		s_SharedPhantomEntity = heroEntityHandle;
		if (!IsValidEntity(s_SharedPhantomEntity))
		{
			s_SharedPhantomEntity = null;
			return;
		}
		PlayerEntity playerEntity = s_SharedPhantomPlayerEntity.GetEntity<PlayerEntity>();
		if (playerEntity != null)
		{
			s_SharedPhantomEntity.entity.data.SetPlayerId(playerEntity.data.entityId);
			playerEntity.data.AddChildEntity(s_SharedPhantomEntity);
			playerEntity.SetControllingEntity(s_SharedPhantomEntity);
		}
		AzurWorld.Instance.SetEntityAttachToNode(s_SharedPhantomEntity, "[Node-PlayerBeta]");
		HeroEntity heroEntity = s_SharedPhantomEntity.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			heroEntity.data.isPhantomHero = true;
		}
		SetEntityVisible(s_SharedPhantomEntity, visible: false);
		SetEntityCollisionType2PhantomPlayer(s_SharedPhantomEntity);
		ClosePhantomObstacleCrossing();
		if (s_StandInPendingDevice != null && !s_StandInPendingDevice.m_IsStopped)
		{
			s_StandInPendingDevice.PlaceStandInPhantomAtInteract(playInteractAnim: false);
		}
		s_StandInPendingDevice = null;
	}

	private void BeginRecording(float deltaTime)
	{
		m_StartRecordPerformanceFinish.Call(m_CurFlow);
		if (!SetRecordingHeroAsControlling())
		{
			if (IsCurrentActiveDevice())
			{
				AbortRecordingHeroPreparation("录制开始前实例角色失去主控");
			}
			return;
		}
		CloseRecordingHeroObstacleCrossing();
		SetControllingEntityCollisionType2PhantomPlayer();
		DeactivateShowEffect();
		if (!EnsureRecordingHeroInvincible())
		{
			if (IsCurrentActiveDevice())
			{
				AbortRecordingHeroPreparation("录制幻影无敌注入失败");
			}
			return;
		}
		SetCertainInputEnable(enable: false);
		EntityHandle controllingEntity = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity;
		if (IsValidEntity(controllingEntity))
		{
			AliveEntity aliveEntity = controllingEntity.GetEntity<AliveEntity>();
			aliveEntity?.SafeSetPosition(GetPhantomPosition());
			aliveEntity?.SetRotation(GetPhantomRotation());
		}
		Singleton<RecordInputManager>.Instance.StartRecord(EntityManager.MainPlayer.GetEntity<PlayerEntity>(), out m_RecordUniqueId);
		SetRecordingUIInputEnabled(enable: true);
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
		float value = m_RecordDuration.value;
		SetState(EImagingState.Recording);
		StartRecordFallbackTimer(value + 5f);
		StartRecordCountdown(value);
	}

	private void StartRecordCountdown(float duration)
	{
		if (m_ChallengeHandle.IsValid)
		{
			m_ChallengeHandle.StartTimer(new TimeLimitInitData
			{
				TimeLimit = duration,
				DeadLineTime = 3f,
				manuelUpdate = false,
				updateAfterStartAnim = true,
				startTipKey = string.Empty
			}, autoRun: true, OnRecordCountdownEnd);
		}
	}

	private void OnRecordCountdownEnd()
	{
		if (m_State == EImagingState.Recording)
		{
			m_DownTimeFinishRecordFlow.Call(m_CurFlow);
		}
	}

	private void StopRecordCountdown()
	{
		StopRecordFallbackTimer();
		m_ChallengeHandle.StopTimer(immediate: true);
		m_ChallengeHandle.CloseChallengeTarget();
	}

	private void StartRecordFallbackTimer(float delay)
	{
		StopRecordFallbackTimer();
		m_RecordFallbackTimerId = AzurWorld.Instance.worldTimer.Once(OnAutoRecordTimeout, delay);
	}

	private void StopRecordFallbackTimer()
	{
		if (m_RecordFallbackTimerId != -1)
		{
			AzurWorld.Instance.worldTimer.Stop(m_RecordFallbackTimerId);
			m_RecordFallbackTimerId = -1;
		}
	}

	private void OnAutoRecordTimeout(float deltaTime)
	{
		if (m_State == EImagingState.Recording)
		{
			m_DownTimeFinishRecordFlow.Call(m_CurFlow);
		}
	}

	private void OnRecordComplete()
	{
		StopRecordCountdown();
		SetState(EImagingState.PostRecording);
		SetRecordingUIInputEnabled(enable: false);
		InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Playable);
		SetCertainInputEnable(enable: true);
		RestoreControllingEntityCollisionType();
		Singleton<RecordInputManager>.Instance.StopRecord(isSave: true);
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (IsValidEntity(controllingEntity))
		{
			Vector3 value = controllingEntity.entity.transform.position;
			m_PhantomDisappearPos.value = value;
			m_PhantomDisappear.Call(m_CurFlow);
			ActivateHideEffect(value);
		}
		if (IsValidEntity(controllingEntity))
		{
			WorldHelper.DissolveEntityNew(controllingEntity, destroy: false, m_DissolveTime.value);
		}
		StartTimer(OnDissolveHideControllerComplete, m_DissolveTime.value + 0.1f);
	}

	private void OnDissolveHideControllerComplete(float deltaTime)
	{
		EntityHandle handle = CompleteRecordingHideTransition();
		if (IsValidEntity(handle))
		{
			WorldHelper.DissolveEntityNew(handle, destroy: false, 0.01f, isShow: true);
		}
		StartTimer(OnDirectShowController, 0.01f);
	}

	private EntityHandle CompleteRecordingHideTransition()
	{
		EntityHandle entityHandle = EntityManager.ControllingEntity;
		bool flag = IsSameEntity(entityHandle, s_SharedRecordingHeroEntity);
		DeactivateHideEffect();
		if (!flag)
		{
			RestoreControllingEntityToInteractPosition();
		}
		if (IsValidEntity(entityHandle))
		{
			ChangeOperaReplayState(isStart: false);
		}
		SetPhantomVisible(visible: false);
		DetachGhostEffect();
		if (flag)
		{
			entityHandle = RestoreOriginalControllingEntity();
			RestoreControllingEntityToInteractPosition();
		}
		return entityHandle;
	}

	private void OnDirectShowController(float deltaTime)
	{
		m_StartRecordFlowFinish.Call(m_CurFlow);
		SetAllWorldInteractActive(active: true);
		SetEntityVisible(RestoreOriginalControllingEntity(), visible: true);
		ParkRecordingHeroEntity(restoreController: false);
		SetRecordingUIInputEnabled(enable: true);
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
		SetState(null);
	}

	private void SetCertainInputEnable(bool enable)
	{
		InputManager.ForbidInputActionsById(!enable, "puzzle_zaoyingyi_tip_01", s_LimitInputIds);
	}

	private void SetRecordingUIInputEnabled(bool enable)
	{
		if (!enable)
		{
			if (!m_RecordingUIInputLocked)
			{
				m_RecordingUIInputLocked = true;
			}
			InputManager.SetUIActionEnabled(v: false);
		}
		else if (m_RecordingUIInputLocked)
		{
			m_RecordingUIInputLocked = false;
			InputManager.SetUIActionEnabled(v: true);
		}
	}

	private static void SetPhantomVisible(bool visible)
	{
		if (!visible)
		{
			s_PhantomInteractAnimPlayed = false;
			s_StandInPlaced = false;
		}
		if (IsValidEntity(s_SharedPhantomEntity))
		{
			SetEntityVisible(s_SharedPhantomEntity, visible);
			if (visible)
			{
				RegisterPhantomHeroRangeDetector();
			}
			else
			{
				DeregisterPhantomHeroRangeDetector();
			}
		}
	}

	private void PlaceStandInPhantomAtInteract(bool playInteractAnim)
	{
		if (!IsValidEntity(s_SharedPhantomEntity))
		{
			s_StandInPendingDevice = this;
			return;
		}
		if (!s_StandInPlaced)
		{
			AliveEntity aliveEntity = GetAliveEntity(s_SharedPhantomEntity);
			ResetPhantomEntityState(aliveEntity);
			aliveEntity?.SafeSetPosition(m_InteractPosition);
			aliveEntity?.SetRotation(m_InteractRotation);
			s_StandInPlaced = true;
			MediaPackUtility.MediaPackPlayOnPosition("pre_common_changeplayer_02", 2f, m_InteractPosition, m_InteractRotation);
		}
		SetPhantomVisible(visible: true);
		WorldHelper.DissolveEntityNew(s_SharedPhantomEntity, destroy: false, 0f, isShow: true);
		InjectPhantomInvincible();
		if (playInteractAnim)
		{
			TryPlayPhantomInteractAnimation();
		}
		HideOriginalControllingEntity();
		s_StandInPendingDevice = null;
	}

	private void TryPlayPhantomInteractAnimation()
	{
		if (s_PhantomInteractAnimPlayed || !IsValidEntity(s_SharedPhantomEntity))
		{
			return;
		}
		HeroEntity heroEntity = s_SharedPhantomEntity.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			ResetPhantomEntityState(heroEntity);
			heroEntity.data.interactProperty.SetInteractStateInfo(null);
			if (heroEntity.state.ChangeState(EFsmStateType.CommonInteract))
			{
				s_PhantomInteractAnimPlayed = true;
			}
			else
			{
				heroEntity.data.interactProperty.Clear();
			}
		}
	}

	private void HideOriginalControllingEntity()
	{
		if (!m_OriginalControllingEntityHidden && IsValidEntity(m_OriginalControllingEntity) && SetEntityVisible(m_OriginalControllingEntity, visible: false))
		{
			m_OriginalControllingEntityHidden = true;
		}
	}

	private void ChangeOperaReplayState(bool isStart)
	{
		PlayerEntity playerEntity = s_SharedPhantomPlayerEntity?.GetEntity<PlayerEntity>();
		if (playerEntity == null)
		{
			return;
		}
		if (isStart)
		{
			EntityHandle controllingEntity = playerEntity.data.controllingEntity;
			if (IsValidEntity(controllingEntity))
			{
				AliveEntity aliveEntity = controllingEntity.GetEntity<AliveEntity>();
				aliveEntity?.SafeSetPosition(GetPhantomPosition());
				aliveEntity?.SetRotation(GetPhantomRotation());
			}
			Singleton<RecordInputManager>.Instance.StartReplay(m_RecordUniqueId, playerEntity);
		}
		else
		{
			Singleton<RecordInputManager>.Instance.StopReplay(playerEntity);
		}
	}

	private void SetupGhostEffectComponents(IEffect effect, IModel characterModel)
	{
		if (effect != null && characterModel != null)
		{
			BiologyAvatar biologyAvatar = characterModel.Get<BiologyAvatar>();
			GameObject gameObject = ((biologyAvatar != null) ? biologyAvatar.gameObject : characterModel.gameObject);
			if (m_CachedGhostEffectMaterialHelper != null)
			{
				m_CachedGhostEffectMaterialHelper.SetModel(characterModel);
			}
			if (m_CachedGhostCharacterFadeGroup != null)
			{
				m_CachedGhostCharacterFadeGroup.characterRoot = gameObject;
				m_CachedGhostCharacterFadeGroup.ReTarget(gameObject);
			}
		}
	}

	private void AttachGhostEffect(HeroEntity hero)
	{
		if (hero == null)
		{
			return;
		}
		if (m_GhostEffectHandleRef.IsValid() && m_GhostEffectHandleRef.effect != null)
		{
			IEffect effect = m_GhostEffectHandleRef.effect;
			SetupGhostEffectComponents(effect, hero.model);
			effect.transform.SetParent(hero.model.transform, worldPositionStays: false);
			effect.gameObject.SetActive(value: true);
			effect.Play();
			return;
		}
		if (m_GhostEffectHandleRef.IsValid())
		{
			EffectManager.FreeEffectHandleRefImmediately(m_GhostEffectHandleRef);
		}
		m_GhostEffectHandleRef = EffectManager.GetEffectHandleRef("Effect/World/Puzzle/pre_riduta_ghostfade.prefab", Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect2, EffectPool.EffectHandleRef handleRef) =>
		{
			if (m_IsStopped)
			{
				EffectManager.FreeEffectHandleRefImmediately(handleRef);
			}
			else if (hero == null || !hero.IsValid())
			{
				EffectManager.FreeEffectHandleRefImmediately(handleRef);
			}
			else
			{
				m_CachedGhostEffectMaterialHelper = effect2.gameObject.GetComponent<EffectMaterialHelper>();
				m_CachedGhostCharacterFadeGroup = effect2.gameObject.GetComponent<CharacterFadeGroup>();
				SetupGhostEffectComponents(effect2, hero.model);
				effect2.ReBindParent(null);
				effect2.transform.SetParent(hero.model.transform, worldPositionStays: false);
				effect2.Play();
			}
		});
	}

	private void DetachGhostEffect()
	{
		if (m_GhostEffectHandleRef.IsValid())
		{
			m_CachedGhostEffectMaterialHelper?.OnFree();
			m_CachedGhostCharacterFadeGroup?.ResetFade();
			IEffect effect = m_GhostEffectHandleRef.effect;
			if (effect != null)
			{
				effect.transform.SetParent(null);
				effect.gameObject.SetActive(value: false);
			}
		}
	}

	private void DestroyGhostEffect()
	{
		m_CachedGhostEffectMaterialHelper?.OnFree();
		m_CachedGhostCharacterFadeGroup?.ResetFade();
		m_CachedGhostEffectMaterialHelper = null;
		m_CachedGhostCharacterFadeGroup = null;
		if (m_GhostEffectHandleRef.IsValid())
		{
			EffectManager.FreeEffectHandleRefImmediately(m_GhostEffectHandleRef);
			m_GhostEffectHandleRef = EffectPool.EffectHandleRef.s_null;
		}
	}

	private void ActivateShowEffect(Vector3 position)
	{
		ActivateEffect(ref m_ShowEffectHandleRef, "Effect/World/Puzzle/pre_riduta_phantom_01.prefab", position);
	}

	private void DeactivateShowEffect()
	{
		DeactivateEffect(ref m_ShowEffectHandleRef);
	}

	private void ActivateHideEffect(Vector3 position)
	{
		ActivateEffect(ref m_HideEffectHandleRef, "Effect/World/Puzzle/pre_riduta_phantom_02.prefab", position);
	}

	private void DeactivateHideEffect()
	{
		DeactivateEffect(ref m_HideEffectHandleRef);
	}

	private void ActivateEffect(ref EffectPool.EffectHandleRef handleRef, string effectPath, Vector3 position)
	{
		DestroyEffect(ref handleRef);
		handleRef = EffectManager.GetEffectHandleRef(effectPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef newHandleRef) =>
		{
			if (m_IsStopped)
			{
				EffectManager.FreeEffectHandleRefImmediately(newHandleRef);
			}
			else
			{
				effect.ReBindParent(null);
				effect.transform.position = position;
				effect.Play();
			}
		});
	}

	private void DeactivateEffect(ref EffectPool.EffectHandleRef handleRef)
	{
		if (handleRef.IsValid())
		{
			EffectManager.FreeEffectHandleRef(handleRef, (int)(m_EffectFadeDelay.value * 1000f));
			handleRef = EffectPool.EffectHandleRef.s_null;
		}
	}

	private static void DestroyEffect(ref EffectPool.EffectHandleRef handleRef)
	{
		if (handleRef.IsValid())
		{
			EffectManager.FreeEffectHandleRefImmediately(handleRef);
			handleRef = EffectPool.EffectHandleRef.s_null;
		}
	}

	private void DestroyAllEffects()
	{
		DestroyEffect(ref m_ShowEffectHandleRef);
		DestroyEffect(ref m_HideEffectHandleRef);
		DestroyGhostEffect();
	}

	private void SetState(EImagingState? state)
	{
		m_State = state;
		m_IsPlaybackState.value = state == EImagingState.Playback;
	}

	private static bool IsValidEntity(EntityHandle handle)
	{
		return handle?.IsValid() ?? false;
	}

	private static bool IsSameEntity(EntityHandle left, EntityHandle right)
	{
		if (IsValidEntity(left) && IsValidEntity(right))
		{
			return left.entity.data.entityId == right.entity.data.entityId;
		}
		return false;
	}

	private static PlayerEntity GetMainPlayerEntity()
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (!IsValidEntity(mainPlayer))
		{
			return null;
		}
		PlayerEntity playerEntity = mainPlayer.GetEntity<PlayerEntity>();
		if (playerEntity == null || !playerEntity.IsValid())
		{
			return null;
		}
		return playerEntity;
	}

	private static AliveEntity GetAliveEntity(EntityHandle handle)
	{
		if (!IsValidEntity(handle))
		{
			return null;
		}
		return handle.GetEntity<AliveEntity>();
	}

	private static bool SetEntityVisible(EntityHandle handle, bool visible)
	{
		if (!IsValidEntity(handle))
		{
			return false;
		}
		AzurWorld.visbleMgr.SetEntityVisible(visible, handle.entity.data.entityId, EEntityHideSource.BluePrintCommon);
		return true;
	}

	private bool RestoreControllingEntityToInteractPosition()
	{
		AliveEntity aliveEntity = GetAliveEntity(EntityManager.ControllingEntity);
		if (aliveEntity == null)
		{
			return false;
		}
		bool flag = aliveEntity.SafeSetPosition(m_InteractPosition);
		aliveEntity.SetRotation(m_InteractRotation);
		if (flag)
		{
			PlayerManager playerMgr = AzurWorld.playerMgr;
			if (playerMgr == null)
			{
				return flag;
			}
			MyPlayerData myPlayerData = playerMgr.myPlayerData;
			if (myPlayerData == null)
			{
				return flag;
			}
			myPlayerData.RecordPosAndRot(aliveEntity.data.GetPosition(), aliveEntity.data.GetRotation());
		}
		return flag;
	}

	private void InjectPhantomInvincible()
	{
		if (IsValidEntity(s_SharedPhantomEntity) && !AliveElementSystem.HasElement(s_SharedPhantomEntity, 600028, out var _))
		{
			int entityId = s_SharedPhantomEntity.entity.data.entityId;
			AliveElementSystem.InjectElement(600028, 0, entityId, entityId, default, CustomBattleVerifyInfo.s_null, null, 0, null, 0, 0uL);
		}
	}

	private void RemovePhantomInvincible()
	{
		if (IsValidEntity(s_SharedPhantomEntity))
		{
			int entityId = s_SharedPhantomEntity.entity.data.entityId;
			AliveElementSystem.FreeElementByConfigID(600028, entityId);
		}
	}

	private bool EnsureRecordingHeroInvincible()
	{
		if (!IsValidEntity(s_SharedRecordingHeroEntity))
		{
			return false;
		}
		if (AliveElementSystem.HasElement(s_SharedRecordingHeroEntity, 600028, out var uniqueId))
		{
			return true;
		}
		int entityId = s_SharedRecordingHeroEntity.entity.data.entityId;
		AliveElementSystem.InjectElement(600028, 0, entityId, entityId, default, CustomBattleVerifyInfo.s_null, null, 0, null, 0, 0uL);
		return AliveElementSystem.HasElement(s_SharedRecordingHeroEntity, 600028, out uniqueId);
	}

	private void RemoveRecordingHeroInvincible()
	{
		if (IsValidEntity(s_SharedRecordingHeroEntity) && AliveElementSystem.HasElement(s_SharedRecordingHeroEntity, 600028, out var _))
		{
			int entityId = s_SharedRecordingHeroEntity.entity.data.entityId;
			AliveElementSystem.FreeElementByConfigID(600028, entityId);
		}
	}

	private void ResetInternal(bool stopNode = true)
	{
		m_IsStopped = stopNode;
		bool flag = s_ActiveDevice == this;
		SetAllWorldInteractActive(active: true);
		StopRuntimeActivity(flag);
		RestoreControllingEntityCollisionType();
		DestroyAllEffects();
		ReleaseSharedEntitiesIfOwned(flag);
		SetState(null);
		Singleton<RecordInputManager>.Instance.ClearRecordInfo(m_RecordUniqueId);
		m_RecordUniqueId = 0;
		m_RerecordFadingOut = false;
		m_RerecordRecordArmed = false;
		if (s_ActiveEntityId == m_SelfEntityId)
		{
			s_ActiveEntityId = -1;
		}
		if (s_ActiveDevice == this)
		{
			s_ActiveDevice = null;
		}
		m_SelfEntityId = -1;
		if (flag)
		{
			SetRecordingUIInputEnabled(enable: true);
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
		}
	}

	private void ReleaseSharedEntitiesIfOwned(bool ownsSharedEntities)
	{
		if (s_StandInPendingDevice == this)
		{
			s_StandInPendingDevice = null;
		}
		if (s_RecordingHeroWaitingDevice == this)
		{
			s_RecordingHeroWaitingDevice = null;
		}
		if (!ownsSharedEntities)
		{
			if (s_ActiveDevice == null && s_RecordingHeroOwner == this && IsSameEntity(EntityManager.ControllingEntity, s_SharedRecordingHeroEntity))
			{
				ParkRecordingHeroEntity(restoreController: true);
			}
			return;
		}
		if (IsValidEntity(s_SharedPhantomPlayerEntity))
		{
			Singleton<RecordInputManager>.Instance.StopReplay(s_SharedPhantomPlayerEntity?.GetEntity<PlayerEntity>());
		}
		SetPhantomVisible(visible: false);
		ParkRecordingHeroEntity(restoreController: true);
	}

	private static void DestroySharedEntities()
	{
		if (s_ActiveDevice != null && !s_ActiveDevice.m_IsStopped)
		{
			return;
		}
		s_SharedPhantomCreating = false;
		s_SharedPhantomCreateVersion++;
		s_SharedRecordingHeroCreating = false;
		s_SharedRecordingHeroCreateVersion++;
		s_StandInPendingDevice = null;
		s_RecordingHeroWaitingDevice = null;
		s_StandInPlaced = false;
		s_PhantomInteractAnimPlayed = false;
		DeregisterPhantomHeroRangeDetector();
		bool num = IsValidEntity(s_SharedRecordingHeroEntity) && IsSameEntity(EntityManager.ControllingEntity, s_SharedRecordingHeroEntity);
		if (IsValidEntity(s_SharedPhantomPlayerEntity))
		{
			Singleton<RecordInputManager>.Instance.StopReplay(s_SharedPhantomPlayerEntity.GetEntity<PlayerEntity>());
		}
		if (IsValidEntity(s_SharedPhantomEntity))
		{
			EntityManager.RemoveEntityWithEntityId(s_SharedPhantomEntity.entity.data.entityId);
		}
		s_SharedPhantomEntity = null;
		if (IsValidEntity(s_SharedPhantomPlayerEntity))
		{
			EntityManager.RemoveEntityWithEntityId(s_SharedPhantomPlayerEntity.entity.data.entityId);
		}
		s_SharedPhantomPlayerEntity = null;
		if (!num)
		{
			if (IsValidEntity(s_SharedRecordingHeroEntity))
			{
				EntityManager.RemoveEntityWithEntityId(s_SharedRecordingHeroEntity.entity.data.entityId);
			}
			s_SharedRecordingHeroEntity = null;
			s_SharedRecordingHeroCreateEntityId = 0;
			s_RecordingHeroOwner = null;
		}
	}

	private void StopRuntimeActivity(bool ownsSharedEntities)
	{
		StopAllTimers();
		StopRecordCountdown();
		UnregisterReplayEndHandler();
		if (ownsSharedEntities)
		{
			StopCurrentMode();
			SetCertainInputEnable(enable: true);
			RemovePhantomInvincible();
		}
	}

	private void StopCurrentMode()
	{
		if (m_State == EImagingState.Recording)
		{
			Singleton<RecordInputManager>.Instance.StopRecord(isSave: true);
		}
		else if (m_State == EImagingState.Playback)
		{
			ChangeOperaReplayState(isStart: false);
		}
	}

	private void ResetInternalForDeviceSwitch()
	{
		bool flag = s_ActiveDevice == this;
		StopActiveDeviceCheckTimer();
		StopRuntimeActivity(flag);
		RestoreControllingEntityCollisionType();
		DestroyAllEffects();
		ReleaseSharedEntitiesIfOwned(flag);
		Singleton<RecordInputManager>.Instance.ClearRecordInfo(m_RecordUniqueId);
		m_RecordUniqueId = 0;
		m_RerecordFadingOut = false;
		m_RerecordRecordArmed = false;
		SetState(null);
		if (s_ActiveEntityId == m_SelfEntityId)
		{
			s_ActiveEntityId = -1;
		}
		if (s_ActiveDevice == this)
		{
			s_ActiveDevice = null;
		}
		m_SelfEntityId = -1;
		if (flag)
		{
			SetRecordingUIInputEnabled(enable: true);
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
		}
		SetAllWorldInteractActive(active: true);
	}

	private void ResetPhantomEntityState(AliveEntity phantomEntity)
	{
		if (phantomEntity != null)
		{
			phantomEntity.state.ResetDefaultParameter();
			phantomEntity.state.ForceChangeState(EFsmStateType.Idle);
			phantomEntity.Play("Idle");
		}
	}

	private static void RegisterPhantomHeroRangeDetector()
	{
		if (s_PhantomHeroProbeRegistered || !IsValidEntity(s_SharedPhantomEntity))
		{
			return;
		}
		float checkRadiusFromUnitCollider = GetCheckRadiusFromUnitCollider(s_SharedPhantomEntity);
		using RegisterCollisionProbeArgs registerCollisionProbeArgs = ClassManager.Get<RegisterCollisionProbeArgs>();
		registerCollisionProbeArgs.mask = ECollisionMask.NPC;
		registerCollisionProbeArgs.radius = checkRadiusFromUnitCollider;
		s_SharedPhantomEntity.entity.Transmit(ETransmitType.RegisterCollisionProbe, registerCollisionProbeArgs);
		s_PhantomHeroProbeRegistered = true;
	}

	private static void DeregisterPhantomHeroRangeDetector()
	{
		if (s_PhantomHeroProbeRegistered)
		{
			if (IsValidEntity(s_SharedPhantomEntity))
			{
				s_SharedPhantomEntity.entity.Transmit(ETransmitType.UnRegisterCollisionProbe, null);
			}
			s_PhantomHeroProbeRegistered = false;
		}
	}

	private static float GetCheckRadiusFromUnitCollider(EntityHandle entityHandle)
	{
		AliveEntity aliveEntity = GetAliveEntity(entityHandle);
		if (aliveEntity == null || aliveEntity.data.unitConfig == null)
		{
			return 0.3f;
		}
		List<float> colliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(aliveEntity.data.unitConfig.id).colliderList;
		if (colliderList != null && colliderList.Count == 4)
		{
			return Mathf.Min(colliderList.get_Item(2), colliderList.get_Item(3));
		}
		return 0.3f;
	}

	private void SetControllingEntityCollisionType2PhantomPlayer()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		AliveEntity aliveEntity = GetAliveEntity(controllingEntity);
		if (aliveEntity != null)
		{
			m_CollisionTypeEntity = controllingEntity;
			m_OriginalCollisionType = aliveEntity.data.collisionType;
			aliveEntity.data.SetCollisionType(33554432);
		}
	}

	private void RestoreControllingEntityCollisionType()
	{
		if (m_OriginalCollisionType != -1)
		{
			GetAliveEntity(m_CollisionTypeEntity)?.data.SetCollisionType(m_OriginalCollisionType);
			m_OriginalCollisionType = -1;
			m_CollisionTypeEntity = null;
		}
	}

	private static void SetEntityCollisionType2PhantomPlayer(EntityHandle entityHandle)
	{
		GetAliveEntity(entityHandle)?.data.SetCollisionType(33554432);
	}

	private static void ClosePhantomObstacleCrossing()
	{
		if (IsValidEntity(s_SharedPhantomEntity))
		{
			AliveEntity aliveEntity = s_SharedPhantomEntity.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.data.characterControlProperty.openObstacleCrossing)
			{
				aliveEntity.data.characterControlProperty.openObstacleCrossing = false;
			}
		}
	}

	private static void CloseRecordingHeroObstacleCrossing()
	{
		if (IsValidEntity(s_SharedRecordingHeroEntity))
		{
			AliveEntity aliveEntity = s_SharedRecordingHeroEntity.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.data.characterControlProperty.openObstacleCrossing)
			{
				aliveEntity.data.characterControlProperty.openObstacleCrossing = false;
			}
		}
	}
}
