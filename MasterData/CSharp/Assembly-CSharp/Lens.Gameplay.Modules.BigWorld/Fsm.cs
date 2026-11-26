using System;
using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Entity.Common.State;
using Gameplay.Modules.Service.BigWorld;
using Gameplay.Modules.Service.BigWorld.FsmService;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using RVOFix;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class Fsm : IClass, IPause
{
	[Serializable]
	public struct ParameterData
	{
		public string parameterName;

		public EAnimatorControllerParameterType parameterType;

		public float floatValue;

		public bool boolValue;

		public int intValue;
	}

	public EventListHandler<int> onStateEnterHandler;

	public EventListHandler<int> onStateLeaveHandler;

	private int m_lockStateCount;

	private IFsmState m_currentState;

	private Dictionary<long, IFsmState> m_stateIdClassDict = new Dictionary<long, IFsmState>(20);

	private Dictionary<long, FsmTransitionData> m_transitionDict = new Dictionary<long, FsmTransitionData>(20);

	private Dictionary<int, long> m_stateTypeToIdDict = new Dictionary<int, long>(20);

	private EFsmStateType m_currentFsmState;

	private EFsmStateType m_previousFsmState;

	private int _mCurrentFormationChildStateType;

	private EntityHandle m_EntityHandle;

	private NewFsmConfig m_fsmConfig;

	private FsmGlobalData m_globalData;

	private int m_pauseFlag;

	private HashSet<int> m_animationConditionList = new HashSet<int>(20);

	public EFsmUpdateMode updateMode;

	public List<IFsmState> anyStates = new List<IFsmState>(10);

	private bool m_canTransition;

	private IFsmState m_waitLeaveState;

	private EFsmStateType m_waitLeaveStateType;

	private IFsmArgs m_fsmargs;

	private List<FsmTransitionData> m_tempCheckStateTransitionList = new List<FsmTransitionData>();

	public bool lockState
	{
		get
		{
			return m_lockStateCount > 0;
		}
		set
		{
			if (value)
			{
				m_lockStateCount++;
			}
			else
			{
				m_lockStateCount--;
			}
		}
	}

	public NewFsmConfig fsmConfig => m_fsmConfig;

	public EFsmStateType currentFsmStateType => m_currentFsmState;

	public IFsmState currentState => m_currentState;

	public Dictionary<long, IFsmState> states => m_stateIdClassDict;

	public Dictionary<long, FsmTransitionData> transitions => m_transitionDict;

	public FsmGlobalData globalData => m_globalData;

	public bool Paused => m_pauseFlag > 0;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void AddEnterRecordData(long stateIndex)
	{
	}

	public void AddExitRecordData(long stateIndex)
	{
	}

	public void AddTransitionRecordData(long transitionIndex)
	{
	}

	public void BoolParameterChangeRecordData(int parameterIndex, bool value)
	{
	}

	public void IntParameterChangeRecordData(int parameterIndex, int value)
	{
	}

	public void FloatParameterChangeRecordData(int parameterIndex, float value)
	{
	}

	public void TriggerParameterChangeRecordData(int parameterIndex)
	{
	}

	public void AnimationParameterChangeRecordData(string stateName, StateNotifyType stateType)
	{
	}

	public void GetParameterDataList(List<ParameterData> list)
	{
	}

	public bool IsFlying()
	{
		if ((EFsmStateTagType.Flying & m_currentState.fsmStateTag) <= EFsmStateTagType.None)
		{
			return m_currentFsmState == EFsmStateType.RailTestMove;
		}
		return true;
	}

	public bool IsKiboCatchAim()
	{
		return (EFsmStateTagType.KiboCatchAim & m_currentState.fsmStateTag) > EFsmStateTagType.None;
	}

	public bool IsMonsterFlying()
	{
		return (EFsmStateTagType.Flying & m_currentState.fsmStateTag) > EFsmStateTagType.None;
	}

	public bool IsSwimming()
	{
		return (EFsmStateTagType.Swimming & m_currentState.fsmStateTag) > EFsmStateTagType.None;
	}

	public bool IsMountSwimming()
	{
		if ((EFsmStateTagType.Swimming & m_currentState.fsmStateTag) > EFsmStateTagType.None)
		{
			return (EFsmStateTagType.Mount & m_currentState.fsmStateTag) > EFsmStateTagType.None;
		}
		return false;
	}

	public bool Jump()
	{
		return (EFsmStateTagType.Jump & m_currentState.fsmStateTag) > EFsmStateTagType.None;
	}

	public bool IsObstacleCrossing()
	{
		return m_currentFsmState == EFsmStateType.ObstacleCrossing;
	}

	public bool CanKiboAim()
	{
		return (EFsmStateTagType.CanKiboCatchAim & m_currentState.fsmStateTag) > EFsmStateTagType.None;
	}

	public bool ForceKiboAim()
	{
		return (EFsmStateTagType.ForceKiboCatchAim & m_currentState.fsmStateTag) > EFsmStateTagType.None;
	}

	public bool CanChangeMountInAir()
	{
		return (EFsmStateTagType.CanChangeMountInAir & m_currentState.fsmStateTag) > EFsmStateTagType.None;
	}

	public bool JumpForWorldInteract()
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (!Jump())
		{
			return entity.state.currentFsmStateType == EFsmStateType.JumpLoop;
		}
		return true;
	}

	public bool IsMountMoving()
	{
		if ((EFsmStateTagType.Moving & m_currentState.fsmStateTag) > EFsmStateTagType.None)
		{
			return (EFsmStateTagType.Mount & m_currentState.fsmStateTag) > EFsmStateTagType.None;
		}
		return false;
	}

	public bool IsIdleOrMoving()
	{
		if ((EFsmStateTagType.Moving & m_currentState.fsmStateTag) <= EFsmStateTagType.None)
		{
			return (EFsmStateTagType.Idle & m_currentState.fsmStateTag) > EFsmStateTagType.None;
		}
		return true;
	}

	public bool EnableCameraDirectionAssist()
	{
		if (m_currentFsmState != EFsmStateType.Run && m_currentFsmState != EFsmStateType.FastRun && m_currentFsmState != EFsmStateType.FastRunTurnBack)
		{
			return m_currentFsmState == EFsmStateType.Evade;
		}
		return true;
	}

	public bool Collection()
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity.state.currentFsmStateType != EFsmStateType.CutStone)
		{
			return entity.state.currentFsmStateType == EFsmStateType.HoldEgg;
		}
		return true;
	}

	public bool IsRideOn()
	{
		return m_EntityHandle.GetEntity<AliveEntity>().state.currentFsmStateType == EFsmStateType.RideOn;
	}

	public bool IsRideOff()
	{
		return m_EntityHandle.GetEntity<AliveEntity>().state.currentFsmStateType == EFsmStateType.RideOff;
	}

	public bool IsSprint()
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity.state.currentFsmStateType != EFsmStateType.Evade)
		{
			return entity.state.currentFsmStateType == EFsmStateType.EvadeBackTurnFastRun;
		}
		return true;
	}

	public bool IsSkill()
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity.state.currentFsmStateType != EFsmStateType.Skill)
		{
			return entity.state.currentFsmStateType == EFsmStateType.JointStrikeSkill;
		}
		return true;
	}

	public bool IsAllowIK()
	{
		return (EFsmStateTagType.AllowIK & m_currentState.fsmStateTag) > EFsmStateTagType.None;
	}

	private string _GetFsmConfigPath(EFsmConfigType fsmConfigType)
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity.data.unitConfig.fsmconfig.Length > (int)fsmConfigType)
		{
			return entity.data.unitConfig.fsmconfig[(int)fsmConfigType];
		}
		return string.Empty;
	}

	public void Ctor(EntityHandle handle)
	{
		m_globalData = ClassManager.Get<FsmGlobalData>();
		onStateEnterHandler = new EventListHandler<int>();
		onStateLeaveHandler = new EventListHandler<int>();
		m_EntityHandle = handle;
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		entity.handler.animatorStateChangeHandler.Add(OnStateChange);
		EWorldObjectType objType = ((entity is WorldEntity worldEntity) ? worldEntity.worldData.worldType : EWorldObjectType.None);
		if (entity.data.entityType == EEntityType.Mount)
		{
			m_fsmConfig = FSMManager.Get(_GetFsmConfigPath(EFsmConfigType.MountFsmConfig), entity.data.entityId);
		}
		else if (entity.data.entityType == EEntityType.NPC)
		{
			if (entity is NpcEntity && WorldHelper.UseNPCFsm(objType))
			{
				m_fsmConfig = FSMManager.Get(_GetFsmConfigPath(EFsmConfigType.NpcFsmConfig), entity.data.entityId);
			}
			else
			{
				m_fsmConfig = FSMManager.Get(_GetFsmConfigPath(EFsmConfigType.FsmConfig), entity.data.entityId);
			}
		}
		else if (entity.data.entityType == EEntityType.KiBoNpcEntity || entity.data.entityType == EEntityType.KiBoRingNpcEntity)
		{
			m_fsmConfig = FSMManager.Get(_GetFsmConfigPath(EFsmConfigType.NpcFsmConfig), entity.data.entityId);
		}
		else if (entity.data.entityType == EEntityType.HomePet)
		{
			m_fsmConfig = FSMManager.Get(_GetFsmConfigPath(EFsmConfigType.HomePetFsmConfig), entity.data.entityId);
		}
		else
		{
			m_fsmConfig = FSMManager.Get(_GetFsmConfigPath(EFsmConfigType.FsmConfig), entity.data.entityId);
		}
		m_currentFsmState = EFsmStateType.None;
		updateMode = EFsmUpdateMode.EntityUpdate;
		m_lockStateCount = 0;
		m_globalData.fsmControlMode = EFsmControlMode.BattleMode;
		globalData.InitAllArray(fsmConfig.globalParameters.Count);
		this.InitGlobalParameters();
	}

	public void Initialize(EntityHandle handle)
	{
		for (int i = 0; i < m_fsmConfig.transitions.Count; i++)
		{
			FsmTransitionData fsmTransitionData = m_fsmConfig.transitions.get_Item(i);
			for (int j = 0; j < fsmTransitionData.condition.Count; j++)
			{
				FsmConditionData fsmConditionData = fsmTransitionData.condition.get_Item(j);
				fsmConditionData.nameHash = fsmConditionData.name.GetHashCode();
				if (!globalData.parameterIndexDic.ContainsKey(fsmConditionData.name))
				{
					fsmConditionData.index = -1;
				}
				else
				{
					fsmConditionData.index = globalData.parameterIndexDic.get_Item(fsmConditionData.name);
				}
			}
			m_transitionDict.Add(m_fsmConfig.transitions.get_Item(i).id, m_fsmConfig.transitions.get_Item(i));
			for (int k = 0; k < fsmTransitionData.animCondition.Count; k++)
			{
				FsmAnimConditionData fsmAnimConditionData = fsmTransitionData.animCondition.get_Item(k);
				m_animationConditionList.Add(fsmAnimConditionData.name.GetHashCode());
			}
		}
		for (int l = 0; l < m_fsmConfig.states.Count; l++)
		{
			if (FsmUtility.GetState(m_fsmConfig.states.get_Item(l).stateType, handle) is BaseState baseState)
			{
				baseState.config = m_fsmConfig.states.get_Item(l);
				baseState.fsmStateTag = baseState.stateData.fsmStateTag;
				baseState.blackBoard = globalData;
				baseState.forceStates = baseState.stateData.forceStates;
				baseState.poseLogicType = m_fsmConfig.states.get_Item(l).poseLogicType;
				baseState.Initialize(m_EntityHandle);
				m_stateTypeToIdDict.Add((int)m_fsmConfig.states.get_Item(l).stateType, m_fsmConfig.states.get_Item(l).id);
				m_stateIdClassDict.Add(m_fsmConfig.states.get_Item(l).id, baseState);
			}
		}
		for (int m = 0; m < m_fsmConfig.stateMachines.Count; m++)
		{
			BaseStateMachine baseStateMachine = FsmUtility.GetStateMachine() as BaseStateMachine;
			baseStateMachine.config = m_fsmConfig.stateMachines.get_Item(m);
			baseStateMachine.blackBoard = globalData;
			baseStateMachine.Initialize(m_EntityHandle);
			m_stateIdClassDict.Add(m_fsmConfig.stateMachines.get_Item(m).id, baseStateMachine);
		}
		for (int n = 0; n < m_fsmConfig.entryStates.Count; n++)
		{
			IFsmState state = FsmUtility.GetState(m_fsmConfig.entryStates.get_Item(n).stateType, handle);
			state.config = m_fsmConfig.entryStates.get_Item(n);
			state.blackBoard = globalData;
			state.Initialize(m_EntityHandle);
			m_stateIdClassDict.Add(m_fsmConfig.entryStates.get_Item(n).id, state);
		}
		for (int num = 0; num < m_fsmConfig.exitStates.Count; num++)
		{
			IFsmState state2 = FsmUtility.GetState(m_fsmConfig.exitStates.get_Item(num).stateType, handle);
			state2.config = m_fsmConfig.exitStates.get_Item(num);
			state2.blackBoard = globalData;
			state2.Initialize(m_EntityHandle);
			m_stateIdClassDict.Add(m_fsmConfig.exitStates.get_Item(num).id, state2);
		}
		for (int num2 = 0; num2 < m_fsmConfig.anyStates.Count; num2++)
		{
			IFsmState state3 = FsmUtility.GetState(m_fsmConfig.anyStates.get_Item(num2).stateType, handle);
			state3.config = m_fsmConfig.anyStates.get_Item(num2);
			state3.blackBoard = globalData;
			state3.Initialize(m_EntityHandle);
			anyStates.Add(state3);
			m_stateIdClassDict.Add(m_fsmConfig.anyStates.get_Item(num2).id, state3);
		}
		ChangeState(m_fsmConfig.defaultStateId);
	}

	public void ResetDefaultParameter()
	{
		foreach (GlobalParameter globalParameter in m_fsmConfig.globalParameters)
		{
			switch (globalParameter.type)
			{
			case EAnimatorControllerParameterType.Float:
				globalData.SetFloat(globalParameter.name, globalParameter.defaultFloat);
				break;
			case EAnimatorControllerParameterType.Int:
				globalData.SetInteger(globalParameter.name, globalParameter.defaultInt);
				break;
			case EAnimatorControllerParameterType.Bool:
				globalData.SetBool(globalParameter.name, globalParameter.defaultBool);
				break;
			case EAnimatorControllerParameterType.Trigger:
				if (globalParameter.defaultBool)
				{
					globalData.SetTrigger(globalParameter.name);
				}
				else
				{
					globalData.UnsetTrigger(globalParameter.name);
				}
				break;
			case EAnimatorControllerParameterType.Custom:
				globalData.SetString(globalParameter.name, globalParameter.defaultString);
				break;
			}
		}
	}

	public void RefreshFsmConfig()
	{
		foreach (KeyValuePair<long, IFsmState> item in m_stateIdClassDict)
		{
			ClassManager.Free(item.Value);
		}
		anyStates.Clear();
		m_stateIdClassDict.Clear();
		m_stateTypeToIdDict.Clear();
		m_transitionDict.Clear();
		m_currentFsmState = EFsmStateType.None;
		for (int i = 0; i < m_fsmConfig.states.Count; i++)
		{
			EFsmStateType stateType = m_fsmConfig.states.get_Item(i).stateType;
			IFsmState state = FsmUtility.GetState(m_fsmConfig.states.get_Item(i).stateType, m_EntityHandle);
			state.config = m_fsmConfig.states.get_Item(i);
			state.blackBoard = globalData;
			state.Initialize(m_EntityHandle);
			m_stateTypeToIdDict.Add((int)stateType, m_fsmConfig.states.get_Item(i).id);
			m_stateIdClassDict.Add(m_fsmConfig.states.get_Item(i).id, state);
		}
		for (int j = 0; j < m_fsmConfig.transitions.Count; j++)
		{
			m_transitionDict.Add(m_fsmConfig.transitions.get_Item(j).id, m_fsmConfig.transitions.get_Item(j));
		}
		m_globalData.OnReset();
		this.InitGlobalParameters();
		ChangeState(m_fsmConfig.defaultStateId);
	}

	public void Update(float deltaTime)
	{
		m_globalData.deltaTime = deltaTime;
		if (Paused)
		{
			return;
		}
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (!entity.data.controlProperty.background && entity.data.unitConfig.disableMove != 1)
		{
			if (m_currentState != null)
			{
				m_currentState.OnUpdateStateTime();
				m_currentState?.OnUpdate();
				m_currentState?.LateFixedUpdate();
			}
			if (entity.data.entityType == EEntityType.KiBo || entity.data.entityType == EEntityType.KiBoMonster)
			{
				Simulator.Instance.setAgentPosition(entity.data.rvoId, new RVOFix.Vector2(entity.data.transform.position.x, entity.data.transform.position.z));
			}
		}
	}

	public void UpdateStateConditionsParallel()
	{
		m_canTransition = false;
		if (m_currentFsmState != EFsmStateType.Leave && m_currentState != null)
		{
			m_canTransition = this.StateRunningCheckConditionsParallelOp(checkAnimCondition: false);
			this.ResetAllTrigger();
		}
	}

	public void LateUpdate()
	{
		if (!m_EntityHandle.GetEntity<AliveEntity>().data.controlProperty.background && m_currentState != null)
		{
			m_currentState.OnLateUpdate();
		}
	}

	public void FixedUpdate()
	{
	}

	public void LateFixedUpdate()
	{
	}

	void IClass.OnReset()
	{
		m_EntityHandle.entity.handler.animatorStateChangeHandler.Remove(OnStateChange);
		m_pauseFlag = 0;
		m_lockStateCount = 0;
		m_currentFsmState = EFsmStateType.Idle;
		m_waitLeaveStateType = EFsmStateType.Idle;
		updateMode = EFsmUpdateMode.EntityUpdate;
		_mCurrentFormationChildStateType = -1;
		m_fsmConfig = null;
		foreach (KeyValuePair<long, IFsmState> item in m_stateIdClassDict)
		{
			ClassManager.Free(item.Value);
		}
		anyStates.Clear();
		m_stateIdClassDict.Clear();
		m_stateTypeToIdDict.Clear();
		m_transitionDict.Clear();
		m_animationConditionList.Clear();
		m_tempCheckStateTransitionList.Clear();
		m_currentState = null;
		m_waitLeaveState = null;
		ClassManager.Free(m_globalData);
		m_globalData = null;
		onStateEnterHandler = null;
		onStateLeaveHandler = null;
	}

	public void ResetData()
	{
		globalData.speedRate = 0f;
		globalData.fastRunSpeedRate = 0f;
		globalData.recordCameraValue = Vector3.zero;
		globalData.movementInput = UnityEngine.Vector2.zero;
		globalData.movementDirection = Vector3.zero;
		globalData.skillVelocity = Vector3.zero;
		globalData.skillDeltaTime = 0f;
		globalData.accumulatedVelocity = false;
		globalData.inputDirEaseX = 0f;
		globalData.inputDirEaseY = 0f;
		globalData.inputDirEase = UnityEngine.Vector2.zero;
		globalData.targetRotationAngle = 0f;
		globalData.rotationAngle = 0f;
		globalData.slopAngle = 0f;
		globalData.slopAngleEase = 0f;
		globalData.horizontalAxis = 0f;
		globalData.verticalAxis = 0f;
		globalData.targetHorizontalAxis = 0f;
		globalData.targetVerticalAxis = 0f;
		globalData.straightAngle = 0f;
		globalData.flyVerticalDir = 0;
		globalData.flyVerticalMin = -1;
		globalData.canEnterWater = false;
		globalData.lastVelocitySpeed = 0f;
		globalData.skillOffsetTime = 0f;
		globalData.rootRot = Quaternion.identity;
		int num = 0;
		for (int i = 0; i < fsmConfig.globalParameters.Count; i++)
		{
			GlobalParameter globalParameter = fsmConfig.globalParameters.get_Item(i);
			switch (globalParameter.type)
			{
			case EAnimatorControllerParameterType.Bool:
				globalData.boolParas[num] = globalParameter.defaultBool;
				break;
			case EAnimatorControllerParameterType.Float:
				globalData.floatParas[num] = globalParameter.defaultFloat.ToFloat();
				break;
			case EAnimatorControllerParameterType.Int:
				globalData.intParas[num] = globalParameter.defaultInt;
				break;
			}
			num++;
		}
	}

	public void OnReborn()
	{
	}

	public bool ChangeState(long stateId, IFsmArgs args = null)
	{
		if (m_stateIdClassDict.TryGetValue(stateId, out var value))
		{
			return ChangeState(((FsmStateData)value.config).stateType, args);
		}
		return false;
	}

	public bool ChangeStateParallel(long stateId, IFsmArgs args = null)
	{
		if (m_stateIdClassDict.TryGetValue(stateId, out var value))
		{
			return ChangeStateParallel(((FsmStateData)value.config).stateType, args);
		}
		return false;
	}

	public bool UnequalJudgment(EFsmStateType stateType)
	{
		if (stateType == EFsmStateType.KnockUp || stateType == EFsmStateType.KnockBack || stateType == EFsmStateType.Hit || stateType == EFsmStateType.HeavyHit || stateType == EFsmStateType.Evade || stateType == EFsmStateType.WeakBreak)
		{
			return true;
		}
		return false;
	}

	public bool ForceChangeState(EFsmStateType stateType, bool checkEnterAndLeave = false, IFsmArgs args = null)
	{
		if (!UnequalJudgment(stateType) && stateType == m_currentFsmState)
		{
			return false;
		}
		if (m_stateTypeToIdDict.ContainsKey((int)stateType))
		{
			long key = m_stateTypeToIdDict.get_Item((int)stateType);
			IFsmState fsmState = m_stateIdClassDict.get_Item(key);
			long stateId = ((m_currentState != null) ? m_currentState.config.id : 0);
			if (checkEnterAndLeave && !fsmState.CanEnter(stateId))
			{
				return false;
			}
			AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
			if (m_currentState != null)
			{
				if (checkEnterAndLeave && !m_currentState.InternalCanLeave(fsmState.config.id))
				{
					return false;
				}
				this.ResetAllTrigger();
				lockState = true;
				AddExitRecordData(m_currentState.config.id);
				m_currentState.Leave(fsmState.config.id);
				m_currentState.enableTransition = false;
				m_currentState.velocityWeightCurve = null;
				lockState = false;
				List<long> transitionIds = m_currentState.config.transitionIds;
				for (int i = 0; i < transitionIds.Count; i++)
				{
					FsmTransitionData fsmTransitionData = transitions.get_Item(transitionIds.get_Item(i));
					if (GetState<IFsmState>(fsmTransitionData.toStateId) == fsmState)
					{
						fsmState.transitionDuration = fsmTransitionData.transitionDuration;
						fsmState.enableTransition = fsmTransitionData.enableTransition;
						fsmState.velocityWeightCurve = fsmTransitionData.velocityWeightCurve;
						m_globalData.lastStateVelocity = entity.characterMovement.velocity;
						break;
					}
				}
				onStateLeaveHandler?.Invoke((int)((FsmStateData)m_currentState.config).stateType);
				m_currentState = null;
			}
			m_currentState = fsmState;
			lockState = true;
			m_previousFsmState = m_currentFsmState;
			m_currentFsmState = stateType;
			AddEnterRecordData(m_currentState.config.id);
			m_currentState.Enter(args);
			lockState = false;
			onStateEnterHandler?.Invoke((int)stateType);
			InvokeStateChange(entity, m_previousFsmState, stateType);
			SendStateChangeToService(m_previousFsmState, stateType);
			if (!entity.data.isMainControl)
			{
				NetSyncDebugRecord.DebugNetSync("ForceChangeState", entity.data.UUID, m_previousFsmState, m_currentFsmState);
			}
		}
		return true;
	}

	public bool ForceChangeStateParallel(EFsmStateType stateType, IFsmArgs args = null)
	{
		m_fsmargs = args;
		if (!UnequalJudgment(stateType) && stateType == m_currentFsmState)
		{
			return false;
		}
		if (m_stateTypeToIdDict.ContainsKey((int)stateType))
		{
			long key = m_stateTypeToIdDict.get_Item((int)stateType);
			IFsmState fsmState = (m_waitLeaveState = m_stateIdClassDict.get_Item(key));
			long stateId = ((m_currentState != null) ? m_currentState.config.id : 0);
			if (!fsmState.CanEnter(stateId))
			{
				return false;
			}
			if (m_currentState != null)
			{
				if (!m_currentState.InternalCanLeave(fsmState.config.id))
				{
					return false;
				}
				this.ResetAllTrigger();
			}
			m_waitLeaveStateType = stateType;
		}
		return true;
	}

	public bool ChangeState(EFsmStateType stateType, IFsmArgs args = null)
	{
		if (lockState)
		{
			return false;
		}
		return ForceChangeState(stateType, checkEnterAndLeave: true, args);
	}

	public bool ChangeStateParallel(EFsmStateType stateType, IFsmArgs args = null)
	{
		if (lockState)
		{
			return false;
		}
		return ForceChangeStateParallel(stateType, args);
	}

	public void UpdateMovementDirectionType()
	{
		m_currentState?.UpdateMovementDirectionType();
	}

	public void ForceChangeStateParallelWithCanTransition()
	{
		if (!m_canTransition)
		{
			return;
		}
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		lockState = true;
		AddExitRecordData(m_currentState.config.id);
		m_currentState.Leave(m_waitLeaveState.config.id);
		m_currentState.enableTransition = false;
		m_currentState.velocityWeightCurve = null;
		lockState = false;
		List<long> transitionIds = m_currentState.config.transitionIds;
		for (int i = 0; i < transitionIds.Count; i++)
		{
			FsmTransitionData fsmTransitionData = transitions.get_Item(transitionIds.get_Item(i));
			if (GetState<IFsmState>(fsmTransitionData.toStateId) == m_waitLeaveState)
			{
				m_waitLeaveState.transitionDuration = fsmTransitionData.transitionDuration;
				m_waitLeaveState.enableTransition = fsmTransitionData.enableTransition;
				m_waitLeaveState.velocityWeightCurve = fsmTransitionData.velocityWeightCurve;
				m_globalData.lastStateVelocity = entity.characterMovement.velocity;
				break;
			}
		}
		onStateLeaveHandler?.Invoke((int)((FsmStateData)m_currentState.config).stateType);
		m_currentState = null;
		m_currentState = m_waitLeaveState;
		lockState = true;
		m_previousFsmState = m_currentFsmState;
		m_currentFsmState = m_waitLeaveStateType;
		AddEnterRecordData(m_currentState.config.id);
		m_currentState.Enter(m_fsmargs);
		lockState = false;
		onStateEnterHandler?.Invoke((int)m_waitLeaveStateType);
		InvokeStateChange(entity, m_previousFsmState, m_waitLeaveStateType);
		if (!entity.data.isMainControl)
		{
			NetSyncDebugRecord.DebugNetSync("ForceChangeStateParallelWithCanTransition", entity.data.UUID, m_previousFsmState, m_currentFsmState);
		}
		SendStateChangeToService(m_previousFsmState, m_waitLeaveStateType);
		if (m_fsmargs != null)
		{
			ClassManager.Free(m_fsmargs);
		}
	}

	public void ForceSendStateToService()
	{
		SendStateChangeToService(m_previousFsmState, m_currentFsmState);
	}

	private void SendStateChangeToService(EFsmStateType sourceStateType, EFsmStateType targetStateType)
	{
		ServiceProxy.Instance.Get<FsmService>().AddStateChange(m_EntityHandle, sourceStateType, targetStateType);
		foreach (string key in globalData.parameterIndexDic.Keys)
		{
			int num = globalData.parameterIndexDic.get_Item(key);
			switch (globalData.paramterTypeIndexDic.get_Item(num))
			{
			case EAnimatorControllerParameterType.Bool:
				ServiceProxy.Instance.Get<FsmService>().AddParamChange(m_EntityHandle, num, globalData.boolParas[num], EAnimatorControllerParameterType.Bool, checkRepeated: true);
				break;
			case EAnimatorControllerParameterType.Float:
				ServiceProxy.Instance.Get<FsmService>().AddParamChange(m_EntityHandle, num, globalData.floatParas[num].ToFloat(), EAnimatorControllerParameterType.Float, checkRepeated: true);
				break;
			case EAnimatorControllerParameterType.Int:
				ServiceProxy.Instance.Get<FsmService>().AddParamChange(m_EntityHandle, num, globalData.intParas[num], EAnimatorControllerParameterType.Int, checkRepeated: true);
				break;
			}
		}
	}

	public void ChangeStateFromService(EFsmStateType sourceStateType, EFsmStateType targetStateType, IFsmArgs args = null)
	{
		if (m_stateTypeToIdDict.ContainsKey((int)targetStateType))
		{
			long key = m_stateTypeToIdDict.get_Item((int)targetStateType);
			IFsmState waitLeaveState = m_stateIdClassDict.get_Item(key);
			m_waitLeaveState = waitLeaveState;
			m_waitLeaveStateType = targetStateType;
		}
		if (m_currentState != null && m_waitLeaveState != null && m_currentState.config != null && m_waitLeaveState.config != null)
		{
			if (m_currentState != null)
			{
				lockState = true;
				AddExitRecordData(m_currentState.config.id);
				m_currentState.Leave(m_waitLeaveState.config.id);
				m_currentState.enableTransition = false;
				m_currentState.velocityWeightCurve = null;
				lockState = false;
				onStateLeaveHandler?.Invoke((int)((FsmStateData)m_currentState.config).stateType);
				m_currentState = null;
			}
			m_currentState = m_waitLeaveState;
			lockState = true;
			m_previousFsmState = m_currentFsmState;
			m_currentFsmState = m_waitLeaveStateType;
			AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
			AddEnterRecordData(m_currentState.config.id);
			m_currentState.Enter(m_fsmargs);
			lockState = false;
			onStateEnterHandler?.Invoke((int)m_waitLeaveStateType);
			InvokeStateChange(entity, m_previousFsmState, m_waitLeaveStateType);
			NetSyncDebugRecord.DebugNetSync("ChangeStateFromService", entity.data.UUID, m_previousFsmState, m_currentFsmState);
		}
	}

	private void InvokeStateChange(AliveEntity entity, EFsmStateType previousState, EFsmStateType currentState)
	{
		using ((entity.data.controlMode == BaseData.ControlMode.NormalControl) ? default(RecordInputManager.ReplayExecutionPointScope) : Singleton<RecordInputManager>.Instance.EnterWalkStateChanged(entity, previousState, currentState))
		{
			entity.handler.onFsmStateChange.Invoke(previousState, currentState);
		}
	}

	public void AddOnStateEnterHandler(Action<int> handle)
	{
		onStateEnterHandler.Add(handle);
	}

	public void RemoveOnStateEnterHandler(Action<int> handle)
	{
		onStateEnterHandler.Remove(handle);
	}

	public EFsmStateType GetCurrentStateType()
	{
		return m_currentFsmState;
	}

	public EFsmStateType GetPreviousState()
	{
		return m_previousFsmState;
	}

	public int GetCurrentStateIndex()
	{
		return (int)m_currentFsmState;
	}

	public IFsmState GetCurrentState()
	{
		long key = m_stateTypeToIdDict.get_Item((int)m_currentFsmState);
		return m_stateIdClassDict.get_Item(key);
	}

	public T GetState<T>(long stateId) where T : IFsmState
	{
		return (T)m_stateIdClassDict.get_Item(stateId);
	}

	public bool CanEnter(EAliveUnitStateMachineType nextType)
	{
		return true;
	}

	public bool CanMoveRotateModeSetting(ESettingType settingType)
	{
		switch (settingType)
		{
		case ESettingType.None:
			return false;
		case ESettingType.JumpStrike:
		case ESettingType.Animation:
		case ESettingType.MoveWithRootMotion:
		case ESettingType.DoMoveSystem:
		case ESettingType.Caress:
		case ESettingType.MoveRotateModeBehavior:
		case ESettingType.MoveControl:
			return true;
		default:
			return false;
		}
	}

	public int SetStateMoveRotateMode(ESettingType settingType, EFsmStateType stateType, MoveRotateModeBehaviorData.ECombineType combineType, EFsmCharacterVelocityType velocityType, EFsmRotationModeType rotationType)
	{
		if (!CanMoveRotateModeSetting(settingType))
		{
			return -1;
		}
		if (m_stateTypeToIdDict.TryGetValue((int)stateType, out var value))
		{
			int result = globalData.SetStateMoveRotateMode(value, new StateMoveRotateMode(settingType, combineType, velocityType, rotationType));
			BaseState state = GetState<BaseState>(value);
			state.UpdateCalculationVelocityType();
			state.UpdateRotationModeType();
			return result;
		}
		return -1;
	}

	public int SetStateMoveRotateMode(ESettingType settingType, EFsmStateType stateType, MoveRotateModeBehaviorData.ECombineType combineType, EFsmCharacterVelocityType velocityType)
	{
		if (!CanMoveRotateModeSetting(settingType))
		{
			return -1;
		}
		if (m_stateTypeToIdDict.TryGetValue((int)stateType, out var value))
		{
			int result = globalData.SetStateMoveRotateMode(value, new StateMoveRotateMode(settingType, combineType, velocityType));
			GetState<BaseState>(value).UpdateCalculationVelocityType();
			return result;
		}
		return -1;
	}

	public int SetStateMoveRotateMode(ESettingType settingType, EFsmStateType stateType, MoveRotateModeBehaviorData.ECombineType combineType, EFsmRotationModeType rotationType)
	{
		if (!CanMoveRotateModeSetting(settingType))
		{
			return -1;
		}
		if (m_stateTypeToIdDict.TryGetValue((int)stateType, out var value))
		{
			int result = globalData.SetStateMoveRotateMode(value, new StateMoveRotateMode(settingType, combineType, rotationType));
			GetState<BaseState>(value).UpdateRotationModeType();
			return result;
		}
		return -1;
	}

	public void UnSetStateMoveRotateMode(EFsmStateType stateType, int modeId)
	{
		if (modeId != -1 && m_stateTypeToIdDict.TryGetValue((int)stateType, out var value))
		{
			globalData.UnSetStateMoveRotateMode(value, modeId);
			BaseState state = GetState<BaseState>(value);
			state.UpdateCalculationVelocityType();
			state.UpdateRotationModeType();
		}
	}

	private bool HasStateTransitionValidity(List<long> transitionIds, EFsmStateType stateType)
	{
		foreach (long transitionId in transitionIds)
		{
			FsmTransitionData transitionData = fsmConfig.GetTransitionData(transitionId);
			IFsmState state = GetState<IFsmState>(transitionData.toStateId);
			if (state.stateDataType == StateDataType.State && (((BaseState)state).config as FsmStateData).stateType == stateType)
			{
				m_tempCheckStateTransitionList.Add(transitionData);
				return true;
			}
			if (state.stateDataType == StateDataType.StateMachine)
			{
				FsmStateMachineData fsmStateMachineData = ((BaseStateMachine)state).config as FsmStateMachineData;
				IFsmState state2 = GetState<IFsmState>(fsmStateMachineData.entryStateId);
				if (HasStateTransitionValidity(state2.config.transitionIds, stateType))
				{
					m_tempCheckStateTransitionList.Add(transitionData);
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckStateTransitionValidity()
	{
		foreach (FsmTransitionData tempCheckStateTransition in m_tempCheckStateTransitionList)
		{
			if (tempCheckStateTransition.animCondition.Count > 0)
			{
				return false;
			}
			if (tempCheckStateTransition.condition.Count > 0 && !FsmCheckConditionUtility.CheckStateLagTime(this, tempCheckStateTransition))
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckStateTransitionValidity(EFsmStateType stateType)
	{
		m_tempCheckStateTransitionList.Clear();
		if (HasStateTransitionValidity(m_currentState.config.transitionIds, stateType))
		{
			return CheckStateTransitionValidity();
		}
		return true;
	}

	public bool HasState(int type)
	{
		return m_stateTypeToIdDict.ContainsKey(type);
	}

	public bool GetBool(int name)
	{
		return m_globalData.GetBool(name);
	}

	public bool GetTrigger(int name)
	{
		return m_globalData.GetTrigger(name);
	}

	public MyFloat GetFloat(int name)
	{
		return m_globalData.GetFloat(name);
	}

	public int GetInteger(int name)
	{
		return m_globalData.GetInteger(name);
	}

	public void SetInteger(int name, int v, bool isSyncService = true)
	{
		if (name != -1)
		{
			if (isSyncService && GetInteger(name) != v)
			{
				ServiceProxy.Instance.Get<FsmService>().AddParamChange(m_EntityHandle, name, v, EAnimatorControllerParameterType.Int);
			}
			IntParameterChangeRecordData(name, v);
			m_globalData.SetInteger(name, v);
		}
	}

	public void SetBool(int name, bool v)
	{
		if (name != -1)
		{
			if (GetBool(name) != v)
			{
				ServiceProxy.Instance.Get<FsmService>().AddParamChange(m_EntityHandle, name, v, EAnimatorControllerParameterType.Bool);
			}
			BoolParameterChangeRecordData(name, v);
			m_globalData.SetBool(name, v);
		}
	}

	public int GetIndex(string name)
	{
		return m_globalData.GetIndex(name);
	}

	public void SetTrigger(int name)
	{
		if (name != -1)
		{
			ServiceProxy.Instance.Get<FsmService>().AddParamChange(m_EntityHandle, name, 0, EAnimatorControllerParameterType.Trigger);
			TriggerParameterChangeRecordData(name);
			m_globalData.SetTrigger(name);
			this.StateRunningCheckConditionsParallelOp(checkAnimCondition: false, immediate: true);
		}
	}

	public void SetFloat(int name, float v)
	{
		if (name != -1)
		{
			if ((float)Mathf.Abs(GetFloat(name) - v) >= 0.001f)
			{
				ServiceProxy.Instance.Get<FsmService>().AddParamChange(m_EntityHandle, name, v, EAnimatorControllerParameterType.Float);
			}
			FloatParameterChangeRecordData(name, v);
			m_globalData.SetFloat(name, v);
		}
	}

	public EAnimatorControllerParameterType GetParameterType(int name)
	{
		EAnimatorControllerParameterType result = EAnimatorControllerParameterType.None;
		if (name != -1)
		{
			result = m_globalData.animatorGlobalTypeParas[name];
		}
		return result;
	}

	public void Translate(Vector3 velocity, bool accumulatedVelocity, float deltaTime)
	{
		m_currentState?.Translate(velocity, accumulatedVelocity, deltaTime);
	}

	public Vector3 TranslateTransform(Vector3 velocity, bool accumulatedVelocity, float _deltatTime, bool applyToTransform = true)
	{
		return m_currentState?.TranslateTransform(velocity, accumulatedVelocity, _deltatTime, applyToTransform) ?? m_EntityHandle.entity.data.transform.position;
	}

	public void UpdateRotation()
	{
		m_currentState?.Rotation();
	}

	public void SetPose(EFsmPoseType poseType)
	{
		globalData.pose = poseType;
	}

	public EFsmPoseType GetPose()
	{
		return globalData.pose;
	}

	public void HandlePlayerInput()
	{
		m_currentState?.HandlePlayerInput();
		m_currentState?.UpdateStateParameter();
	}

	private void OnStateChange(int layer, StateNotifyType type, string name)
	{
		if (layer == 0 && type != StateNotifyType.Complete)
		{
			int hashCode = name.GetHashCode();
			m_EntityHandle.GetEntity<AliveEntity>().state.globalData.SetAnimStateType(name, type, hashCode);
			AnimationParameterChangeRecordData(name, type);
			if (m_animationConditionList.Contains(hashCode))
			{
				this.StateRunningCheckConditionsParallelOp(checkAnimCondition: true, immediate: true);
			}
		}
	}

	public void SetPause(bool pause)
	{
		SetPause(pause, EFsmPauseSourceType.Default);
	}

	public void SetPause(bool pause, EFsmPauseSourceType sourceType)
	{
		if (pause)
		{
			m_pauseFlag |= 1 << (int)sourceType;
		}
		else
		{
			m_pauseFlag &= ~(1 << (int)sourceType);
		}
	}
}
