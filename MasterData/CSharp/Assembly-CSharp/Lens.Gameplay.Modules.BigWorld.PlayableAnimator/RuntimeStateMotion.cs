using System;
using System.Collections.Generic;
using System.Diagnostics;
using Gameplay.Utility;
using Lens.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeStateMotion : RuntimeStatePlayable
{
	private string m_stateName;

	private int m_version;

	private float m_speed;

	private bool m_isUpdateSpeed;

	private PlayableStatus m_playableStatus;

	private bool m_hasRuntimeMotion;

	private float m_weight;

	private double m_time;

	private double m_prevTime;

	private bool m_isUpdateTime;

	private double m_normalizedTime;

	private NewInternalStatusType m_Status;

	private RuntimeMotion m_runtimeMotion;

	public Dictionary<int, RuntimeMotion> m_layerRuntimeMotion = new Dictionary<int, RuntimeMotion>();

	public Dictionary<int, int> m_layerIndexToListIndex = new Dictionary<int, int>();

	private Dictionary<int, int> m_listanerIndexs = new Dictionary<int, int>();

	private Action m_updateLayerWeightCallback;

	private bool m_isUpdateLayerWeight;

	private State m_state;

	private int m_speedHandlerIndex = -1;

	private int m_speedParameterNameHash = -1;

	private int m_motionTimeParameterNameHash = -1;

	private double m_entryTime;

	private float m_entryTimeOffset;

	private int m_overrideTypeChangeHandlerId = -1;

	private float m_fadeOutTick;

	private float m_cacheLength;

	private double m_motionTime;

	private Action<int> m_updateOverrideTypeClip;

	private StateNotifyEventArgs m_stateNotifyEventArgs;

	private InternalCrossFadeEventArgs m_internalCrossFadeEventArgs;

	private PlayableDataCenter m_blackBoard;

	private bool m_foundBestFitInThisFrame;

	private PoseMatching.PoseFitData m_bestPoseFitData;

	private static ProfilerMarker RuntimeStateMotion_OnUpdate = new ProfilerMarker("RuntimeStateMotion_OnUpdate");

	private static ProfilerMarker RuntimeStateMotion_CanToDestinationState = new ProfilerMarker("RuntimeStateMotion_CanToDestinationState");

	private string m_destName;

	private float m_dValue;

	private AnimationLayerMixerPlayable m_layerMixerPlayable;

	private Playable m_tempPlayable;

	public override string stateName => m_stateName;

	public override int version => m_version;

	public override float speed => m_speed;

	public override PlayableStatus playableStatus => m_playableStatus;

	public override float length
	{
		get
		{
			if (!m_hasRuntimeMotion)
			{
				return 1f;
			}
			return m_runtimeMotion.length;
		}
	}

	public override bool isPlayableRunning
	{
		get
		{
			if (m_playableStatus != PlayableStatus.Destroyed)
			{
				return m_playableStatus != PlayableStatus.None;
			}
			return false;
		}
	}

	public override bool isLooping
	{
		get
		{
			if (!m_hasRuntimeMotion)
			{
				return false;
			}
			return m_runtimeMotion.isLooping;
		}
	}

	public override float weight => m_weight;

	public override double time => m_time;

	public override double prevTime => m_prevTime;

	public override double normalizedTime => m_normalizedTime;

	public override bool isRunning => m_Status != NewInternalStatusType.Exit;

	public override RuntimeMotion runtimeMotion => m_runtimeMotion;

	public override State state => m_state;

	public static RuntimeStateMotion New(State state, RuntimeAnimatorControllerLayer controllerLayer, PlayableDataCenter blackBoard)
	{
		RuntimeStateMotion runtimeStateMotion = ClassManager.Get<RuntimeStateMotion>();
		runtimeStateMotion.Initialize(state, controllerLayer, blackBoard);
		return runtimeStateMotion;
	}

	public void Initialize(State state, RuntimeAnimatorControllerLayer layer, PlayableDataCenter blackBoard)
	{
		if (state != null)
		{
			m_version = 0;
			m_state = state;
			m_stateName = state.stateName;
			m_controllerLayer = layer;
			m_blackBoard = blackBoard;
			m_hasRuntimeMotion = false;
			if (m_state.motion is ClipMotion)
			{
				m_runtimeMotion = RuntimeClipMotion.New(m_state.motion, m_controllerLayer.runtimeAnimatorController);
				m_hasRuntimeMotion = true;
			}
			else if (m_state.motion is BlendTree)
			{
				m_runtimeMotion = RuntimeBlendTree.NewFromMotion(m_state.motion, m_controllerLayer.runtimeAnimatorController);
				m_hasRuntimeMotion = true;
			}
			if (m_state.speedParameterActive && !string.IsNullOrEmpty(m_state.speedParameterName))
			{
				m_speedParameterNameHash = AnimParamHash.ToHash(m_state.speedParameterName);
				m_speedHandlerIndex = m_blackBoard.AddFloatChangeListener(m_speedParameterNameHash, ChangeSpeedParameter);
				ChangeSpeedParameter(m_blackBoard.GetFloat(m_speedParameterNameHash));
			}
			else
			{
				m_speed = m_state.defaultSpeed;
			}
			if (m_state.motionTimeParameterActive && !string.IsNullOrEmpty(m_state.motionTimeParameterName))
			{
				m_motionTimeParameterNameHash = m_blackBoard.GetFloatNameHash(m_state.motionTimeParameterName);
			}
			m_stateNotifyEventArgs = ClassManager.Get<StateNotifyEventArgs>();
			m_internalCrossFadeEventArgs = ClassManager.Get<InternalCrossFadeEventArgs>();
			Initialize(state.transitions, m_blackBoard, layer);
			if (m_updateOverrideTypeClip == null)
			{
				m_updateOverrideTypeClip = UpdateOverrideTypeClip;
			}
		}
	}

	public void SetLayerMotion(int layerIndex, Motion motion)
	{
		RuntimeMotion value = null;
		if (motion is ClipMotion)
		{
			value = RuntimeClipMotion.New(motion, m_controllerLayer.runtimeAnimatorController);
		}
		else if (motion is BlendTree)
		{
			value = RuntimeBlendTree.NewFromMotion(motion, m_controllerLayer.runtimeAnimatorController);
		}
		if (m_updateLayerWeightCallback == null)
		{
			m_updateLayerWeightCallback = ChangeLayerWeight;
		}
		m_layerRuntimeMotion.Add(layerIndex, value);
		m_listanerIndexs.Add(layerIndex, m_blackBoard.AddLayerWeightChangeListener(layerIndex, m_updateLayerWeightCallback));
	}

	private void ChangeLayerWeight()
	{
		m_isUpdateLayerWeight = true;
	}

	private void ChangeSpeedParameter(float value)
	{
		m_speed = m_state.defaultSpeed * value;
	}

	public bool GetBestFit(out PoseMatching.PoseFitData poseFitData, bool force = false)
	{
		if (m_controllerLayer.m_stateNext != null && m_controllerLayer.m_stateNext.skipPoseMatching)
		{
			poseFitData = default;
			return false;
		}
		if (m_foundBestFitInThisFrame && !force)
		{
			poseFitData = m_bestPoseFitData;
			return m_bestPoseFitData.isBestFit;
		}
		m_foundBestFitInThisFrame = true;
		m_bestPoseFitData.isBestFit = false;
		if (m_controllerLayer.runtimeAnimatorController.FindBestMatch(m_runtimeMotion, out poseFitData) && poseFitData.cost.totalCost < PoseMatching.costThreshold)
		{
			poseFitData.isBestFit = true;
			m_bestPoseFitData = poseFitData;
			return true;
		}
		return false;
	}

	public override void OnEnter(float enterTime)
	{
		if (m_state.motionTimeParameterActive)
		{
			m_entryTimeOffset += length * m_blackBoard.GetFloat(m_motionTimeParameterNameHash);
			m_entryTime = (m_time = (m_prevTime = m_entryTimeOffset));
		}
		else
		{
			m_entryTimeOffset = 0f;
			m_entryTime = (m_time = (m_prevTime = enterTime));
		}
		int poseIndex = -1;
		if (GetBestFit(out var poseFitData))
		{
			m_entryTime = poseFitData.offsetTime;
			if (m_runtimeMotion is RuntimePoseSelectBlendTree runtimePoseSelectBlendTree)
			{
				runtimePoseSelectBlendTree.SetPose(poseFitData.clipName);
				poseIndex = runtimePoseSelectBlendTree.poseIndex;
			}
		}
		m_version++;
		m_Status = NewInternalStatusType.PrepEnter;
		if (m_playableStatus == PlayableStatus.NeedDestroy || m_playableStatus == PlayableStatus.Running)
		{
			m_playableStatus = PlayableStatus.Running;
		}
		else
		{
			m_playableStatus = PlayableStatus.Create;
		}
		if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.OnPrepEnter(1f, m_entryTime);
			m_normalizedTime = m_runtimeMotion.normalizedTime;
		}
		else
		{
			m_normalizedTime = 0.0;
		}
		if (m_layerRuntimeMotion.Count > 0)
		{
			foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
			{
				if (value is RuntimePoseSelectBlendTree runtimePoseSelectBlendTree2)
				{
					runtimePoseSelectBlendTree2.SetPoseIndex(poseIndex);
				}
				value.OnPrepEnter(1f, m_entryTime);
			}
		}
		m_cacheLength = length;
		for (int i = 0; i < transitionsCount; i++)
		{
			transitions.get_Item(i).SetActive(objIndex, isActive: true);
		}
		if (m_speedHandlerIndex != -1)
		{
			m_blackBoard.SetFloatActiveListener(m_speedParameterNameHash, m_speedHandlerIndex, isActive: true);
			ChangeSpeedParameter(m_blackBoard.GetFloat(m_speedParameterNameHash));
		}
		if (m_controllerLayer.syncedLayerIndex == -1)
		{
			m_stateNotifyEventArgs.layerIndex = m_controllerLayer.layerIndex;
			m_stateNotifyEventArgs.stateName = m_state.stateName;
			if (m_blackBoard.isOpenStackDebug && m_stateNotifyEventArgs.layerIndex == 0)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.StatePreEnter,
					parameterName = $"layerIndex {m_stateNotifyEventArgs.layerIndex}|stateName {m_stateNotifyEventArgs.stateName}"
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				m_blackBoard.animatorRecordDatas.Add(item);
			}
			m_blackBoard.Transmit(PlayableEventType.StatePreEnter, m_stateNotifyEventArgs);
		}
		for (int j = 0; j < transitionsCount; j++)
		{
			transitions.get_Item(j).StartReady();
		}
		if (m_overrideTypeChangeHandlerId == -1)
		{
			m_overrideTypeChangeHandlerId = m_blackBoard.overrideTypeChangeHandles.Add(m_updateOverrideTypeClip, isActive: true);
		}
	}

	private void UpdateOverrideTypeClip(int overrideTypeId)
	{
		m_playableStatus = PlayableStatus.UpdateData;
		if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.ChangeOverrideTypeId(overrideTypeId);
		}
		if (m_layerRuntimeMotion.Count <= 0)
		{
			return;
		}
		foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
		{
			value.ChangeOverrideTypeId(overrideTypeId);
		}
	}

	private void OnEnterComplete()
	{
		m_Status = NewInternalStatusType.Enter;
		if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.OnEnter();
		}
		if (m_layerRuntimeMotion.Count > 0)
		{
			foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
			{
				value.OnEnter();
			}
		}
		if (m_controllerLayer.syncedLayerIndex == -1)
		{
			m_stateNotifyEventArgs.layerIndex = m_controllerLayer.layerIndex;
			m_stateNotifyEventArgs.stateName = m_state.stateName;
			if (m_blackBoard.isOpenStackDebug && m_stateNotifyEventArgs.layerIndex == 0)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.StateEnter,
					parameterName = $"layerIndex {m_stateNotifyEventArgs.layerIndex}|stateName {m_stateNotifyEventArgs.stateName}"
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				m_blackBoard.animatorRecordDatas.Add(item);
			}
			m_blackBoard.Transmit(PlayableEventType.StateEnter, m_stateNotifyEventArgs);
		}
	}

	public override void OnExit(float fadeOutDuration)
	{
		if (!isRunning)
		{
			return;
		}
		m_version++;
		m_fadeOutTick = fadeOutDuration;
		if (m_Status != NewInternalStatusType.PrepExit)
		{
			m_Status = ((fadeOutDuration > 0f) ? NewInternalStatusType.PrepExit : NewInternalStatusType.Exit);
			if (m_hasRuntimeMotion)
			{
				m_runtimeMotion.OnPrepExit();
			}
			if (m_layerRuntimeMotion.Count > 0)
			{
				foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
				{
					value.OnPrepExit();
				}
			}
			if (m_controllerLayer.syncedLayerIndex == -1)
			{
				StateNotifyEventArgs e = ClassManager.Get<StateNotifyEventArgs>();
				e.layerIndex = m_controllerLayer.layerIndex;
				e.stateName = m_state.stateName;
				m_blackBoard.Transmit(PlayableEventType.StatePreExit, e);
				ClassManager.Free(e);
			}
		}
		else
		{
			m_Status = ((fadeOutDuration > 0f) ? NewInternalStatusType.PrepExit : NewInternalStatusType.Exit);
		}
		if (m_Status == NewInternalStatusType.Exit)
		{
			OnExitComplete();
		}
	}

	private void OnExitComplete()
	{
		m_Status = NewInternalStatusType.Exit;
		if (m_playableStatus == PlayableStatus.Create)
		{
			m_playableStatus = PlayableStatus.Destroyed;
		}
		else if (m_playableStatus == PlayableStatus.Running)
		{
			m_playableStatus = PlayableStatus.NeedDestroy;
		}
		if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.OnExit();
		}
		if (m_layerRuntimeMotion.Count > 0)
		{
			foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
			{
				value.OnExit();
			}
		}
		if (m_controllerLayer.syncedLayerIndex == -1)
		{
			m_stateNotifyEventArgs.layerIndex = m_controllerLayer.layerIndex;
			m_stateNotifyEventArgs.stateName = m_state.stateName;
			if (m_blackBoard.isOpenStackDebug && m_stateNotifyEventArgs.layerIndex == 0)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.StateExit,
					parameterName = $"layerIndex {m_stateNotifyEventArgs.layerIndex}|stateName {m_stateNotifyEventArgs.stateName}"
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				m_blackBoard.animatorRecordDatas.Add(item);
			}
			m_blackBoard.Transmit(PlayableEventType.StateExit, m_stateNotifyEventArgs);
		}
		for (int i = 0; i < transitionsCount; i++)
		{
			transitions.get_Item(i).SetActive(objIndex, isActive: false);
		}
		if (m_speedHandlerIndex != -1)
		{
			m_blackBoard.SetFloatActiveListener(m_speedParameterNameHash, m_speedHandlerIndex, isActive: false);
		}
		for (int j = 0; j < transitionsCount; j++)
		{
			transitions.get_Item(j).StopReady();
		}
		if (m_overrideTypeChangeHandlerId != -1)
		{
			m_blackBoard.overrideTypeChangeHandles.Remove(m_overrideTypeChangeHandlerId);
			m_overrideTypeChangeHandlerId = -1;
		}
	}

	public override Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		if (m_hasRuntimeMotion)
		{
			return m_runtimeMotion.GetCurrentDeltaPosition(deltaTime * m_speed, needIdentity);
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		if (m_hasRuntimeMotion)
		{
			return m_runtimeMotion.GetCurrentDeltaPosition(offsetTime * m_speed, deltaTime * m_speed, needIdentity);
		}
		return Vector3.zero;
	}

	public override Vector3 GetDeltaPosition(float time, float deltaTime, bool needIdentity)
	{
		if (m_hasRuntimeMotion)
		{
			return m_runtimeMotion.GetDeltaPosition(time, deltaTime * m_speed, needIdentity);
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		if (m_hasRuntimeMotion)
		{
			return m_runtimeMotion.GetCurrentDeltaVelocity(deltaTime * m_speed, needIdentity);
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		if (m_hasRuntimeMotion)
		{
			return m_runtimeMotion.GetCurrentDeltaVelocity(offsetTime * m_speed, deltaTime * m_speed, needIdentity);
		}
		return Vector3.zero;
	}

	public override Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		if (m_hasRuntimeMotion)
		{
			return m_runtimeMotion.GetCurrentDeltaRotation(deltaTime * m_speed);
		}
		return Quaternion.identity;
	}

	public override Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		return Quaternion.identity;
	}

	public override Quaternion GetAccumulatedRootRotation()
	{
		if (m_hasRuntimeMotion)
		{
			return m_runtimeMotion.GetAccumulatedRootRotation();
		}
		return Quaternion.identity;
	}

	public override float GetRootMotionAverageSpeed(bool ignoreWeight, bool ignoreAniSpeed = false)
	{
		if (m_hasRuntimeMotion)
		{
			if (ignoreAniSpeed)
			{
				return m_runtimeMotion.GetRootMotionAverageSpeed(ignoreWeight);
			}
			return m_runtimeMotion.GetRootMotionAverageSpeed(ignoreWeight) * m_speed;
		}
		return 0f;
	}

	public override void StartReady()
	{
		if (state.modeType != StateModeType.KiboWorldInteraction || m_blackBoard.isBattle)
		{
			return;
		}
		if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.StartReady();
		}
		if (m_layerRuntimeMotion.Count <= 0)
		{
			return;
		}
		foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
		{
			value.StartReady();
		}
	}

	public override void StopReady()
	{
		if (state.modeType != StateModeType.KiboWorldInteraction)
		{
			return;
		}
		if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.StopReady();
		}
		if (m_layerRuntimeMotion.Count <= 0)
		{
			return;
		}
		foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
		{
			value.StopReady();
		}
	}

	public override void OnUpdate(float deltaTime, float weight)
	{
		m_foundBestFitInThisFrame = false;
		if (!isRunning)
		{
			return;
		}
		using (new ProfilerScope(RuntimeStateMotion_OnUpdate))
		{
			if (m_Status == NewInternalStatusType.PrepEnter)
			{
				OnEnterComplete();
			}
			float num = deltaTime * m_speed;
			float num2 = length;
			if (m_cacheLength != num2)
			{
				m_entryTimeOffset = ((float)m_entryTime + m_entryTimeOffset) / m_cacheLength * num2 - (float)m_entryTime;
				m_cacheLength = num2;
			}
			m_entryTime += num;
			m_prevTime = m_time;
			m_time = m_entryTime + (double)m_entryTimeOffset;
			if (num != 0f)
			{
				SetTime(m_time);
			}
			if (m_Status == NewInternalStatusType.PrepExit && (m_fadeOutTick -= deltaTime) <= 0f)
			{
				OnExitComplete();
			}
			else
			{
				SetWeight(weight);
			}
			float dValue = 0f;
			if (m_controllerLayer.syncedLayerIndex == -1 && AnimatorControllerUtility.IsReachingThreshold(isLooping, (float)m_time, (float)m_prevTime, num2, num2, ref dValue))
			{
				m_stateNotifyEventArgs.layerIndex = m_controllerLayer.layerIndex;
				m_stateNotifyEventArgs.stateName = m_state.stateName;
				if (m_blackBoard.isOpenStackDebug && m_stateNotifyEventArgs.layerIndex == 0)
				{
					NewAnimatorRecordData item = new NewAnimatorRecordData
					{
						timeStr = NewAnimatorRecordData.GetTimeStr(),
						frame = TimeManager.frameCount,
						recordType = EAnimatorRecordType.StateComplete,
						parameterName = $"layerIndex {m_stateNotifyEventArgs.layerIndex}|stateName {m_stateNotifyEventArgs.stateName}"
					};
					StackTrace stackTrace = new StackTrace();
					item.stackTrace = stackTrace.ToString();
					m_blackBoard.animatorRecordDatas.Add(item);
				}
				m_blackBoard.Transmit(PlayableEventType.StateComplete, m_stateNotifyEventArgs);
			}
			using (new ProfilerScope(RuntimeStateMotion_CanToDestinationState))
			{
				m_dValue = 0f;
				if (isRunning && CanToDestinationState(out var runtimeTransition, ref m_dValue, ref m_destName))
				{
					m_internalCrossFadeEventArgs.layerIndex = m_controllerLayer.layerIndex;
					m_internalCrossFadeEventArgs.fromStateName = m_state.stateName;
					m_internalCrossFadeEventArgs.destStateName = m_destName;
					m_internalCrossFadeEventArgs.transition = runtimeTransition;
					m_internalCrossFadeEventArgs.dValue = m_dValue;
					m_internalCrossFadeEventArgs.normalizedTransitionTime = (runtimeTransition.hasFixedDuration ? (runtimeTransition.duration / num2) : runtimeTransition.duration);
					if (m_blackBoard.isOpenStackDebug && m_internalCrossFadeEventArgs.layerIndex == 0)
					{
						NewAnimatorRecordData item2 = new NewAnimatorRecordData
						{
							timeStr = NewAnimatorRecordData.GetTimeStr(),
							frame = TimeManager.frameCount,
							recordType = EAnimatorRecordType.InternalCrossFade,
							parameterName = $"layerIndex {m_internalCrossFadeEventArgs.layerIndex}|fromStateName {m_internalCrossFadeEventArgs.fromStateName}|toStateName {m_internalCrossFadeEventArgs.destStateName} dValue {m_internalCrossFadeEventArgs.dValue}|normalizedTransitionTime {m_internalCrossFadeEventArgs.normalizedTransitionTime}"
						};
						StackTrace stackTrace2 = new StackTrace();
						item2.stackTrace = stackTrace2.ToString();
						m_blackBoard.animatorRecordDatas.Add(item2);
					}
					m_blackBoard.Transmit(PlayableEventType.InternalCrossFade, m_internalCrossFadeEventArgs);
				}
			}
		}
	}

	public bool CanToDestinationState(out RuntimeTransition runtimeTransition, ref float dValue, ref string destName)
	{
		runtimeTransition = null;
		if (m_blackBoard.lockState)
		{
			return false;
		}
		if (Mathf.Approximately((float)time, (float)prevTime))
		{
			return false;
		}
		for (int i = 0; i < m_transitionsCount; i++)
		{
			runtimeTransition = m_transitions.get_Item(i);
			if (!runtimeTransition.CanToDestinationState(m_hasSoloTransition) || (runtimeTransition.hasExitTime && !AnimatorControllerUtility.IsReachingThreshold(isLooping, (float)time, (float)prevTime, length, runtimeTransition.exitTime * length, ref dValue)))
			{
				continue;
			}
			if (runtimeTransition.isStateMachine)
			{
				RuntimeStateMachine stateMachine = m_controllerLayer.GetStateMachine(runtimeTransition.destinationStateMachine);
				if (runtimeTransition.type == TransitionType.Exit)
				{
					if (stateMachine.CanToDestinationState(ref destName))
					{
						return true;
					}
				}
				else if (stateMachine.CanToEntryDestinationState(ref destName))
				{
					return true;
				}
				continue;
			}
			destName = runtimeTransition.destinationState.stateName;
			return true;
		}
		return false;
	}

	public override void SetWeight(float weight)
	{
		m_weight = weight;
		if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.SetWeight(m_weight);
		}
		if (m_layerRuntimeMotion.Count <= 0)
		{
			return;
		}
		foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
		{
			value.SetWeight(m_weight);
		}
	}

	public override void SetSpeed(float speed)
	{
		m_speed = speed;
		if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.SetSpeed(speed);
		}
		if (m_layerRuntimeMotion.Count <= 0)
		{
			return;
		}
		foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
		{
			value.SetSpeed(speed);
		}
	}

	public override void SetTime(double time)
	{
		if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.SetTime(time);
			m_normalizedTime = m_runtimeMotion.normalizedTime;
		}
		if (m_layerRuntimeMotion.Count <= 0)
		{
			return;
		}
		foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
		{
			value.SetTime(time);
		}
	}

	public override void DestroyAllPlayable()
	{
		if (m_playableStatus != PlayableStatus.Running && m_playableStatus != PlayableStatus.NeedDestroy)
		{
			return;
		}
		m_playableStatus = PlayableStatus.Destroyed;
		if (m_layerRuntimeMotion.Count > 0)
		{
			if (m_hasRuntimeMotion)
			{
				m_runtimeMotion.DestroyAllPlayable();
			}
			int num = 1;
			foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
			{
				value.DestroyAllPlayable();
				num++;
			}
			m_layerMixerPlayable.Destroy();
		}
		else
		{
			if (m_hasRuntimeMotion)
			{
				m_runtimeMotion.DestroyAllPlayable();
			}
			if (m_tempPlayable.IsValid())
			{
				m_tempPlayable.Destroy();
			}
		}
	}

	public override Playable RebuildPlayable(PlayableGraph graph)
	{
		m_playableStatus = PlayableStatus.Running;
		if (m_layerRuntimeMotion.Count > 0)
		{
			m_layerIndexToListIndex.Clear();
			m_layerMixerPlayable = AnimationLayerMixerPlayable.Create(graph, m_layerRuntimeMotion.Count + 1);
			if (m_hasRuntimeMotion)
			{
				m_layerMixerPlayable.ConnectInput(0, m_runtimeMotion.RebuildPlayable(graph), 0, 1f);
				m_layerIndexToListIndex.Add(0, 0);
			}
			int num = 1;
			foreach (KeyValuePair<int, RuntimeMotion> item in m_layerRuntimeMotion)
			{
				m_layerMixerPlayable.ConnectInput(num, item.Value.RebuildPlayable(graph), 0, m_blackBoard.GetLayerWeight(item.Key));
				m_layerIndexToListIndex.Add(item.Key, num);
				num++;
			}
			return m_layerMixerPlayable;
		}
		if (m_hasRuntimeMotion)
		{
			return m_runtimeMotion.RebuildPlayable(graph);
		}
		m_tempPlayable = default;
		return m_tempPlayable;
	}

	public override void DisconnectPlayable()
	{
		if ((m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.NeedDestroy) && m_layerRuntimeMotion.Count > 0)
		{
			if (m_hasRuntimeMotion)
			{
				m_layerMixerPlayable.DisconnectInput(0);
			}
			for (int i = 0; i < m_layerRuntimeMotion.Values.Count; i++)
			{
				m_layerMixerPlayable.DisconnectInput(i + 1);
			}
		}
	}

	public override void DisconnectAllPlayable()
	{
		if (m_playableStatus != PlayableStatus.Running && m_playableStatus != PlayableStatus.NeedDestroy)
		{
			return;
		}
		if (m_layerRuntimeMotion.Count > 0)
		{
			if (m_hasRuntimeMotion)
			{
				m_layerMixerPlayable.DisconnectInput(0);
				m_runtimeMotion.DisconnectAllPlayable();
			}
			int num = 1;
			{
				foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
				{
					m_layerMixerPlayable.DisconnectInput(num);
					value.DisconnectAllPlayable();
					num++;
				}
				return;
			}
		}
		if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.DisconnectAllPlayable();
		}
	}

	public override Playable GetPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			if (m_layerRuntimeMotion.Count > 0)
			{
				return m_layerMixerPlayable;
			}
			if (m_hasRuntimeMotion)
			{
				return m_runtimeMotion.GetPlayable();
			}
		}
		return m_tempPlayable;
	}

	public override void UpdatePlayable()
	{
		if (m_layerRuntimeMotion.Count > 0)
		{
			if (m_hasRuntimeMotion)
			{
				m_runtimeMotion.UpdatePlayable();
			}
			foreach (KeyValuePair<int, RuntimeMotion> item in m_layerRuntimeMotion)
			{
				if (m_isUpdateLayerWeight)
				{
					m_layerMixerPlayable.SetInputWeight(m_layerIndexToListIndex.get_Item(item.Key), m_blackBoard.GetLayerWeight(item.Key));
				}
				item.Value.UpdatePlayable();
			}
			if (m_isUpdateLayerWeight)
			{
				m_isUpdateLayerWeight = false;
			}
		}
		else if (m_hasRuntimeMotion)
		{
			m_runtimeMotion.UpdatePlayable();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		foreach (KeyValuePair<int, int> listanerIndex in m_listanerIndexs)
		{
			m_blackBoard.RemoveLayerWeightChangeListener(listanerIndex.Key, listanerIndex.Value);
		}
		if (m_overrideTypeChangeHandlerId != -1)
		{
			m_blackBoard.overrideTypeChangeHandles.Remove(m_overrideTypeChangeHandlerId);
			m_overrideTypeChangeHandlerId = -1;
		}
		if (m_speedHandlerIndex != -1)
		{
			m_blackBoard.RemoveFloatChangeListener(m_speedParameterNameHash, m_speedHandlerIndex);
			m_speedHandlerIndex = -1;
			m_speedParameterNameHash = -1;
		}
		m_updateOverrideTypeClip = null;
		m_updateLayerWeightCallback = null;
		m_blackBoard = null;
		m_controllerLayer = null;
		foreach (RuntimeMotion value in m_layerRuntimeMotion.Values)
		{
			ClassManager.Free(value);
		}
		m_layerRuntimeMotion.Clear();
		m_listanerIndexs.Clear();
		m_layerIndexToListIndex.Clear();
		ClassManager.Free(m_runtimeMotion);
		ClassManager.Free(m_stateNotifyEventArgs);
		ClassManager.Free(m_internalCrossFadeEventArgs);
		m_runtimeMotion = null;
		m_stateNotifyEventArgs = null;
		m_internalCrossFadeEventArgs = null;
		m_state = null;
		m_controllerLayer = null;
		m_Status = NewInternalStatusType.Exit;
		m_playableStatus = PlayableStatus.None;
		m_weight = 0f;
		m_version = 0;
		m_entryTime = 0.0;
		m_entryTimeOffset = 0f;
		m_time = 0.0;
		m_prevTime = 0.0;
		m_fadeOutTick = 0f;
		m_cacheLength = 0f;
		m_speed = 0f;
	}

	public override string DataStr()
	{
		return $"{{'RuntimeStateMotion':{{'StateMotion':'{m_state.stateName}','Status':'{m_Status}','FadeOutTick':{m_fadeOutTick}}}}}";
	}
}
