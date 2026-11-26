using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.ScreenUI;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.TaskEscort;

public class TaskEscortModule : IUpdatablePlayableModule, IPlayableModule, IClass
{
	public enum EState
	{
		[Tooltip("未初始化时的默认状态")]
		None,
		[Tooltip("已经初始化, 入口实例化完成, 等待交互触发开始")]
		Idle,
		[Tooltip("玩法开始")]
		Start,
		[Tooltip("生成怪物后将进入战斗状态")]
		Battle,
		[Tooltip("战斗完成后将进入移动状态")]
		Move,
		[Tooltip("护送目标到达检查点后, 播放相应表演")]
		Performance,
		[Tooltip("玩法完成状态")]
		Finish,
		[Tooltip("玩法已开始，等待护送前表演完成后进入首个检查点")]
		BeforeEscortPerformance
	}

	private PlayableUnit m_PlayableUnit;

	private TaskEscortInitData m_InitData;

	private PlayableObjectBase m_TargetObj;

	private EntityHandle m_TargetEntityHandle;

	private AliveEntity m_TargetEntity;

	private PlayableObjectBase m_EnemyObj;

	private Vector3? m_CheckPointPos;

	private float? m_CheckDisThreshold;

	private int m_InteractId;

	private float m_PlayableUpdateTimer;

	private readonly string k_StateParamName = "State";

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isUnique => true;

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public EState curState { get; private set; }

	private int m_CheckPointIndex { get; set; }

	public void OnReset()
	{
		UnregisterTargetCallbacks();
		curState = EState.None;
		InternalReset();
		m_InitData = null;
		m_TargetObj = null;
		m_InteractId = -1;
		m_PlayableUpdateTimer = 0f;
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		if (curState != EState.Idle)
		{
			MJLog.LogError("护送玩法{0}当前状态不是静止状态, 不能开始", m_PlayableUnit?.id, ELogModule.Playable);
		}
		else
		{
			SetCurrentState(EState.Start);
		}
	}

	public void OnPlayableStop()
	{
		curState = EState.None;
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
		OnUpdatePlayable(deltaTime);
	}

	public void Initialize(TaskEscortInitData initData)
	{
		if (curState != EState.None)
		{
			MJLog.LogError("护送玩法{0}已初始化,不能重复初始化", m_PlayableUnit?.id, ELogModule.Playable);
			return;
		}
		m_InitData = initData;
		SetCurrentState(EState.Idle);
	}

	public void BeforeEscortPerformanceComplete()
	{
		if (curState == EState.BeforeEscortPerformance)
		{
			PlayableUnit playableUnit = m_PlayableUnit;
			if (playableUnit != null && playableUnit.isRunning)
			{
				SetCheckPoint(m_PlayableUnit.stateStep);
				return;
			}
		}
		MJLog.LogError("护送玩法{0}当前不处于进行中的护送前表演阶段", m_PlayableUnit?.id, ELogModule.Playable);
	}

	public void CheckpointPerformanceComplete()
	{
		if (curState != EState.Performance)
		{
			MJLog.LogError("护送玩法{0}当前状态不是表演状态", m_PlayableUnit?.id, ELogModule.Playable);
		}
		else if (m_CheckPointIndex >= m_InitData.checkpointDatas.Count - 1)
		{
			SetCurrentState(EState.Finish);
		}
		else
		{
			SetCheckPoint(m_CheckPointIndex + 1);
		}
	}

	private void SetCurrentState(EState state)
	{
		if (curState != state)
		{
			curState = state;
			switch (state)
			{
			case EState.Idle:
				OnIdleState();
				break;
			case EState.Start:
				OnStartState();
				break;
			case EState.BeforeEscortPerformance:
				m_InitData.OnBeforeEscortPerformanceBegin?.Invoke();
				break;
			case EState.Performance:
				OnPerformanceState();
				break;
			case EState.Finish:
				OnFinishState();
				break;
			case EState.Battle:
			case EState.Move:
				break;
			}
		}
	}

	private void InternalReset(Action<AzurUnitInstanceComponentBase> onTargetDestroy = null)
	{
		RestTarget(onTargetDestroy);
		ResetEnemyGroup();
		m_CheckPointIndex = -1;
		m_CheckPointPos = null;
		m_CheckDisThreshold = null;
	}

	private void RestTarget(Action<AzurUnitInstanceComponentBase> onTargetDestroy = null)
	{
		m_TargetEntityHandle = null;
		m_TargetEntity = null;
		if (m_TargetObj == null || !m_TargetObj.TryGetWorldEntity(out m_TargetEntityHandle))
		{
			onTargetDestroy?.Invoke(null);
			return;
		}
		RemoveInteract();
		HideTrackTip();
		if (onTargetDestroy != null)
		{
			m_TargetObj.RegisterInstanceDestroyCallback(onTargetDestroy);
		}
		m_TargetObj.DestroyInstance();
	}

	private void OnIdleState()
	{
		if (!m_PlayableUnit.TryGetFirstPlayableObject(m_InitData.targetTag, out m_TargetObj))
		{
			MJLog.LogError("护送玩法{0}获取护送目标Obj失败{1}", m_PlayableUnit?.id, m_InitData.targetTag, ELogModule.Playable);
		}
		else
		{
			InternalReset(OnTargetDestroy);
		}
	}

	private void OnTargetDestroy(AzurUnitInstanceComponentBase instanceComp)
	{
		if (m_TargetObj != null)
		{
			RemoveInteract();
			HideTrackTip();
			m_TargetObj.UnregisterInstanceDestroyCallback(OnTargetDestroy);
			m_TargetEntityHandle = null;
			m_TargetEntity = null;
			AzurWorld.Instance.worldTimer.Once(OnTargetDestroyDelayOver, 0f);
		}
	}

	private void OnTargetDestroyDelayOver(float deltaTime)
	{
		if (m_TargetObj != null)
		{
			m_TargetObj.RegisterInstanceCreateCallback(OnTargetCreated, invokeCallbackIfCreated: true);
			m_TargetObj.CreateInstance();
		}
	}

	private void OnTargetCreated(AzurUnitInstanceComponentBase instanceComponentBase)
	{
		m_TargetObj.UnregisterInstanceCreateCallback(OnTargetCreated);
		if (!m_TargetObj.TryGetWorldEntity(out m_TargetEntityHandle))
		{
			MJLog.LogError("护送玩法{0}, 创建护送目标Entity失败:{1}", m_PlayableUnit?.id, m_InitData.targetTag, ELogModule.Playable);
		}
		if (m_TargetEntityHandle != null && m_TargetEntityHandle.IsValid())
		{
			m_TargetEntity = m_TargetEntityHandle?.GetEntity<AliveEntity>();
			m_TargetObj.RegisterInstanceDestroyCallback(OnTargetDestroy);
			AddInteract();
			ShowTrackTip();
		}
	}

	private void UnregisterTargetCallbacks()
	{
		if (m_TargetObj != null)
		{
			m_TargetObj.UnregisterInstanceCreateCallback(OnTargetCreated);
			m_TargetObj.UnregisterInstanceDestroyCallback(OnTargetDestroy);
		}
	}

	private void OnStartState()
	{
		if (m_InitData.needBeforeEscortPerformance)
		{
			SetCurrentState(EState.BeforeEscortPerformance);
		}
		else
		{
			SetCheckPoint(m_PlayableUnit.stateStep);
		}
	}

	private void OnUpdatePlayable(float deltaTime)
	{
		if (curState == EState.Move)
		{
			m_PlayableUpdateTimer -= deltaTime;
			if (m_PlayableUpdateTimer <= 0f)
			{
				m_PlayableUpdateTimer = m_InitData.playableUpdateInterval;
				OnUpdateMoving(deltaTime);
			}
		}
	}

	private void OnUpdateMoving(float deltaTime)
	{
		if (CheckArriveDestination())
		{
			OnArriveDestination();
		}
	}

	private bool CheckArriveDestination()
	{
		if (m_TargetEntity == null || !m_TargetEntity.IsValid())
		{
			return false;
		}
		if (!m_CheckPointPos.HasValue || !m_CheckDisThreshold.HasValue)
		{
			return false;
		}
		return m_TargetEntity.AbsDistanceWith(m_CheckPointPos.Value) <= m_CheckDisThreshold.Value;
	}

	private void OnArriveDestination()
	{
		m_CheckPointPos = null;
		m_CheckDisThreshold = null;
		SetCurrentState(EState.Performance);
	}

	private void SetCheckPoint(int index)
	{
		if (curState == EState.None)
		{
			MJLog.LogError("护送玩法{0}, 无法设置检查点, 玩法状态错误", m_PlayableUnit?.id, ELogModule.Playable);
			return;
		}
		if (index < 0 || index >= m_InitData.checkpointDatas.Count)
		{
			MJLog.LogError("护送玩法{0}, 检查点索引超出范围:{1}, 检查点数量:{2}", m_PlayableUnit?.id, index, m_InitData.checkpointDatas.Count, ELogModule.Playable);
			return;
		}
		m_CheckPointIndex = index;
		CheckpointData checkpointData = m_InitData.checkpointDatas.get_Item(index);
		OverrideParamsData overrideParamsData = ClassManager.Get<OverrideParamsData>();
		overrideParamsData.intOverrideParamDict.set_Item(k_StateParamName, checkpointData.targetBevTreeState);
		m_TargetEntityHandle.entity.Transmit(ETransmitType.OverrideBevTreeParams, overrideParamsData);
		ClassManager.Free(overrideParamsData);
		if (!m_PlayableUnit.TryGetFirstPlayableObject(checkpointData.checkpointTag, out var target))
		{
			MJLog.LogError("护送玩法{0}, 检查点{1}不存在", m_PlayableUnit?.id, checkpointData.checkpointTag, ELogModule.Playable);
			return;
		}
		m_CheckPointPos = target.Pos;
		m_CheckDisThreshold = checkpointData.checkpointDisThreshold;
		if (!string.IsNullOrEmpty(checkpointData.enemyTag))
		{
			SetCurrentState(EState.Battle);
			if (m_PlayableUnit.TryGetFirstPlayableObject(checkpointData.enemyTag, out m_EnemyObj))
			{
				CreateEnemyGroup();
			}
		}
		else
		{
			SetCurrentState(EState.Move);
		}
	}

	private void OnPerformanceState()
	{
		m_InitData.OnCheckpointPerformanceBegin(m_CheckPointIndex);
	}

	private void OnFinishState()
	{
		m_InitData.OnOutOnFinishTask?.Invoke();
	}

	private void AddInteract()
	{
		RemoveInteract();
		AzurWorld.InteractMgr.TrySetWorldInteractComponentVisible(m_TargetEntityHandle, visible: true);
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddMonoInteractByConfigId(m_TargetEntityHandle.entity.transform.gameObject, m_InitData.interactId, m_TargetEntityHandle);
		if (worldInteractObject == null)
		{
			return;
		}
		WorldInteractData data = worldInteractObject.GetData();
		m_InteractId = data.sId;
		if (!string.IsNullOrEmpty(m_InitData.interactButtonText))
		{
			TDWords data2 = TDWordsTable.GetData(m_InitData.interactButtonText);
			if (data2 != null)
			{
				data.SetLangString(data2.words);
			}
			else
			{
				data.SetCustomBtnName(m_InitData.interactButtonText);
			}
		}
		worldInteractObject.SetInteractionAction(OnClickInteractBtn);
	}

	private void RemoveInteract()
	{
		if (m_InteractId > 0)
		{
			if (m_TargetEntityHandle == null || !m_TargetEntityHandle.IsValid())
			{
				m_InteractId = -1;
				return;
			}
			AzurWorld.InteractMgr.RemoveMonoInteractBySId(m_TargetEntityHandle.entity.transform.gameObject, m_InteractId);
			m_InteractId = -1;
		}
	}

	private void OnClickInteractBtn()
	{
		RemoveInteract();
		m_InitData.OnInteractStartTask?.Invoke();
	}

	private void SetTrackTipVisible(bool show)
	{
		if (m_TargetEntityHandle != null && m_TargetEntityHandle.IsValid())
		{
			if (show)
			{
				AzurWorld.ScreenUIMgr.CreateScreenUI(m_TargetEntityHandle, ScreenUIDefine.EHideType.Time, 9999999f, m_InitData.trackIconId);
			}
			else
			{
				AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(m_TargetEntityHandle.entity.data.entityId);
			}
		}
	}

	private void HideTrackTip()
	{
		SetTrackTipVisible(show: false);
	}

	private void ShowTrackTip()
	{
		SetTrackTipVisible(show: true);
	}

	private void CreateEnemyGroup()
	{
		m_EnemyObj.RegisterInstanceCreateCallback(OnEnemyInstanceCreate);
		m_EnemyObj.CreateInstance();
	}

	private void ResetEnemyGroup()
	{
		m_EnemyObj?.DestroyInstance();
		m_EnemyObj = null;
	}

	private void OnEnemyInstanceCreate(AzurUnitInstanceComponentBase comp)
	{
		m_EnemyObj.UnregisterInstanceCreateCallback(OnEnemyInstanceCreate);
		(comp as EnemyGroupInstanceComponent).OnEnemyGroupStatusChange += OnEnemyGroupStatusChange;
	}

	private void OnEnemyGroupStatusChange(EnemyGroupInstanceComponent component, EPlayableEnemyGroupState state)
	{
		if (state == EPlayableEnemyGroupState.AllEnemyDying)
		{
			SetCurrentState(EState.Move);
		}
		component.OnEnemyGroupStatusChange -= OnEnemyGroupStatusChange;
	}
}
