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

public class RuntimeAnimatorControllerLayer : IClass, IPlayableTransmit
{
	internal bool m_isValid;

	private float m_speed;

	private int m_layerIndex;

	private AnimatorControllerLayer m_animatorControllerLayer;

	private string m_defaultStateName;

	private bool m_isFittedPose;

	internal AnimationScriptPlayable m_inertializationPlayable;

	internal AnimationInertializationJob m_animationInertializationJob;

	internal InertializationData m_inertializationData;

	internal RuntimeStatePlayable m_oldestState;

	internal RuntimeStatePlayable m_prevState;

	internal RuntimeStatePlayable m_currState;

	internal RuntimeStatePose m_statePose;

	internal RuntimeToState m_stateNext;

	internal RuntimeToState m_defaultState;

	internal TransitionInterruptionSource m_InterruptionSource;

	private StateSwitchEventArgs m_stateSwitchEventArgs;

	private List<RuntimeStateMotion> m_states = new List<RuntimeStateMotion>(30);

	private List<RuntimeStateMachine> m_stateMachines = new List<RuntimeStateMachine>(10);

	internal RuntimeStateMachine m_baseStateMachine;

	private float m_blendTime;

	private float m_blendTick;

	private int m_inputCount;

	private int m_listanerIndex = -1;

	private int m_changeHandlesIndex = -1;

	private Action m_updateLayerWeightCallback;

	internal bool isUpdateLayerWeight;

	private static ProfilerMarker psLayerOnUpdate = new ProfilerMarker("layer.OnUpdate");

	private static ProfilerMarker psInternalCrossFade = new ProfilerMarker("layer.InternalCrossFade");

	private static ProfilerMarker psInternalCrossFadeSetValue = new ProfilerMarker("layer.InternalCrossFade.SetValue");

	private static ProfilerMarker psInternalCrossFadeSwitch = new ProfilerMarker("layer.InternalCrossFade.Switch");

	private static ProfilerMarker pslayerSwitchState = new ProfilerMarker("layer.SwitchState.player");

	private float m_rootMotionSpeedDiff;

	private static ProfilerMarker psRuntimeAnimatorControllerLayerBlendState = new ProfilerMarker("RuntimeAnimatorControllerLayer.BlendState");

	private static ProfilerMarker psRuntimeAnimatorControllerLayerBlendStateBlendTick = new ProfilerMarker("RuntimeAnimatorControllerLayer.BlendState.BlendTick");

	private static ProfilerMarker psRuntimeAnimatorControllerLayerBlendStateSetWeight = new ProfilerMarker("RuntimeAnimatorControllerLayer.BlendState.SetWeight");

	private static ProfilerMarker pslayerBlendStatePreOnUpdate = new ProfilerMarker("layer.BlendState.PreOnUpdate");

	private static ProfilerMarker pslayerBlendStateCurrOnUpdate = new ProfilerMarker("layer.BlendState.CurrOnUpdate");

	internal AnimationMixerPlayable m_mixerPlayable;

	private bool m_isReconnect;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isValid => m_isValid;

	public int layerIndex => m_layerIndex;

	public RuntimeAnimatorController runtimeAnimatorController { get; set; }

	public PlayableDataCenter blackBoard { get; set; }

	public int syncedLayerIndex => m_animatorControllerLayer.syncedLayerIndex;

	public string layerName => m_animatorControllerLayer.layerName;

	public string defaultStateName => m_defaultStateName;

	public AvatarMask avatarMask => m_animatorControllerLayer.avatarMask;

	public AnimatorControllerLayerBlendingType blendingType => m_animatorControllerLayer.blendingMode;

	public bool enableInertialBlend
	{
		get
		{
			if (PoseMatching.enableInertialBlend && m_isFittedPose)
			{
				return m_inertializationPlayable.IsValid();
			}
			return false;
		}
	}

	internal List<RuntimeStateMotion> states => m_states;

	internal List<RuntimeStateMachine> stateMachines => m_stateMachines;

	public double CurrentNormalizedTime => m_currState?.normalizedTime ?? 0.0;

	public double PreNormalizedTime => m_prevState?.normalizedTime ?? 0.0;

	public string CurrentName
	{
		get
		{
			if (m_currState == null)
			{
				return string.Empty;
			}
			return m_currState.stateName;
		}
	}

	public string PreName
	{
		get
		{
			if (m_prevState == null)
			{
				return string.Empty;
			}
			return m_prevState.stateName;
		}
	}

	public float CurrentWeight => m_currState?.weight ?? 0f;

	public float PreWeight => m_prevState?.weight ?? 0f;

	public static RuntimeAnimatorControllerLayer New(AnimatorControllerLayer animatorControllerLayer, int layerIndex, RuntimeAnimatorController runtimeAnimatorController)
	{
		RuntimeAnimatorControllerLayer runtimeAnimatorControllerLayer = ClassManager.Get<RuntimeAnimatorControllerLayer>();
		runtimeAnimatorControllerLayer.Initialize(animatorControllerLayer, layerIndex, runtimeAnimatorController);
		return runtimeAnimatorControllerLayer;
	}

	public void Initialize(AnimatorControllerLayer animatorControllerLayer, int layerIndex, RuntimeAnimatorController runtimeAnimatorController)
	{
		if (animatorControllerLayer != null)
		{
			this.runtimeAnimatorController = runtimeAnimatorController;
			m_animatorControllerLayer = animatorControllerLayer;
			m_layerIndex = layerIndex;
			blackBoard = runtimeAnimatorController.blackBoard;
			m_speed = m_animatorControllerLayer.defaultSpeed;
			m_baseStateMachine = RuntimeStateMachine.New(m_animatorControllerLayer.stateMachine, this, blackBoard);
			if (m_animatorControllerLayer.stateMachine.defaultState != null)
			{
				m_defaultStateName = m_animatorControllerLayer.stateMachine.defaultState.stateName;
				m_defaultState = RuntimeToState.New(isNormalizedTime: true, TransitionInterruptionSource.None, null, defaultStateName, 0f, 0f, 0f, null);
			}
			else
			{
				m_defaultStateName = "Null";
			}
			m_statePose = RuntimeStatePose.New(this, blackBoard);
			m_stateNext = RuntimeToState.New(SwitchState);
			blackBoard.AddListener(PlayableEventType.InternalCrossFade, this);
			m_stateSwitchEventArgs = ClassManager.Get<StateSwitchEventArgs>();
			m_updateLayerWeightCallback = ChangeLayerWeight;
			m_listanerIndex = blackBoard.AddLayerWeightChangeListener(layerIndex, m_updateLayerWeightCallback);
			m_changeHandlesIndex = blackBoard.changeHandles.Add(RefreshHandles, isActive: true);
		}
	}

	private void RefreshHandles()
	{
		if (blackBoard.transformHandles.IsCreated)
		{
			if (m_inertializationData != null)
			{
				m_inertializationData.Dispose();
			}
			m_inertializationData = new InertializationData(blackBoard.transformHandles);
			m_animationInertializationJob = AnimationInertializationJob.Create(blackBoard.transformHandles, m_inertializationData);
			m_inertializationPlayable.SetJobData(m_animationInertializationJob);
		}
	}

	private void ChangeLayerWeight()
	{
		isUpdateLayerWeight = true;
	}

	public void SetSyncMotion(AnimatorControllerLayer animatorControllerLayer, int layerIndex)
	{
		for (int i = 0; i < m_states.Count; i++)
		{
			Motion overrideMotion = animatorControllerLayer.GetOverrideMotion(m_states.get_Item(i).state);
			if (overrideMotion != null)
			{
				m_states.get_Item(i).SetLayerMotion(layerIndex, overrideMotion);
			}
		}
	}

	public void OnStart()
	{
		if (m_currState == null && m_defaultState != null)
		{
			m_defaultState.SetValue(isNormalizedTime: true, TransitionInterruptionSource.None, null, defaultStateName, 0f, 0f, 0f);
			SwitchState(m_defaultState);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		using (new ProfilerScope(psLayerOnUpdate))
		{
			deltaTime *= m_speed;
			if (m_stateNext.Switch())
			{
				BlendState(deltaTime, 0f, deltaTime);
			}
			else
			{
				BlendState(deltaTime, deltaTime, deltaTime);
			}
		}
	}

	private void InternalCrossFade(string fromStateName, string destStateName, RuntimeTransition transition, float dValue, float normalizedTransitionTime)
	{
		using (new ProfilerScope(psInternalCrossFade))
		{
			if ((m_blendTick > 0f && (m_InterruptionSource == TransitionInterruptionSource.None || (m_InterruptionSource == TransitionInterruptionSource.Source && m_prevState.stateName != fromStateName) || (m_InterruptionSource == TransitionInterruptionSource.Destination && m_currState.stateName != fromStateName))) || (m_currState != null && destStateName == m_currState.stateName))
			{
				return;
			}
			if (layerIndex == 0 && blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.InternalTransition,
					sourceState = fromStateName,
					targetState = destStateName + "|" + m_blendTick + "|" + m_InterruptionSource
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			m_stateSwitchEventArgs.layerIndex = layerIndex;
			m_stateSwitchEventArgs.isNormalizedTime = true;
			m_stateSwitchEventArgs.transition = transition;
			m_stateSwitchEventArgs.fromState = fromStateName;
			m_stateSwitchEventArgs.dValue = dValue;
			m_stateSwitchEventArgs.transitionTime = normalizedTransitionTime;
			using (new ProfilerScope(psInternalCrossFadeSetValue))
			{
				m_stateNext.SetValue(isNormalizedTime: true, transition, fromStateName, destStateName, dValue, normalizedTransitionTime);
			}
			using (new ProfilerScope(psInternalCrossFadeSwitch))
			{
				m_stateNext.Switch();
			}
		}
	}

	void IPlayableTransmit.OnTransmit(PlayableEventType eventType, PlayableEventArgs args)
	{
		if (args.layerIndex == layerIndex && eventType == PlayableEventType.InternalCrossFade)
		{
			InternalCrossFadeEventArgs e = args as InternalCrossFadeEventArgs;
			InternalCrossFade(e.fromStateName, e.destStateName, e.transition, e.dValue, e.normalizedTransitionTime);
		}
	}

	public void OnReset()
	{
		if (blackBoard != null)
		{
			blackBoard.RemoveLayerWeightChangeListener(layerIndex, m_listanerIndex);
			if (m_changeHandlesIndex >= 0)
			{
				blackBoard.changeHandles.Remove(m_changeHandlesIndex);
				m_changeHandlesIndex = -1;
			}
			blackBoard.RemoveListener(PlayableEventType.InternalCrossFade, this);
		}
		m_listanerIndex = -1;
		isUpdateLayerWeight = false;
		int num = m_oldestState?.version ?? (-1);
		foreach (RuntimeStateMotion state in m_states)
		{
			ClassManager.Free(state);
		}
		m_states.Clear();
		foreach (RuntimeStateMachine stateMachine in m_stateMachines)
		{
			ClassManager.Free(stateMachine);
		}
		m_stateMachines.Clear();
		ClassManager.Free(m_stateSwitchEventArgs);
		ClassManager.Free(m_statePose);
		ClassManager.Free(m_stateNext);
		ClassManager.Free(m_baseStateMachine);
		ClassManager.Free(m_defaultState);
		if (m_oldestState != null && m_oldestState.version == num && m_oldestState.objIndex != 0)
		{
			ClassManager.Free(m_oldestState);
		}
		m_animationInertializationJob.Dispose();
		m_inertializationData?.Dispose();
		m_inertializationData = null;
		m_stateSwitchEventArgs = null;
		m_statePose = null;
		m_stateNext = null;
		m_baseStateMachine = null;
		m_defaultState = null;
		m_animatorControllerLayer = null;
		m_updateLayerWeightCallback = null;
		m_currState = null;
		m_prevState = null;
		m_oldestState = null;
		m_isFittedPose = false;
		blackBoard = null;
	}

	private void SwitchState(RuntimeToState toState)
	{
		using (new ProfilerScope(pslayerSwitchState))
		{
			if (m_blendTick > 0f)
			{
				if (!string.IsNullOrEmpty(toState.fromName))
				{
					if (toState.fromName == m_currState.stateName)
					{
						m_statePose.Initialize(m_prevState, m_currState, m_currState.prevTime, m_currState.time);
					}
					else if (toState.fromName == m_prevState.stateName)
					{
						m_statePose.Initialize(m_prevState, m_currState, m_prevState.prevTime, m_prevState.time);
					}
					if (m_prevState != null && m_prevState != m_statePose)
					{
						m_prevState.OnExit(0f);
					}
					m_currState.OnExit(0f);
					m_prevState = null;
					m_currState = m_statePose;
				}
			}
			else if (!string.IsNullOrEmpty(toState.fromName) && !string.IsNullOrEmpty(toState.destName) && toState.fromName == toState.destName)
			{
				m_statePose.Initialize(m_currState, m_currState, m_currState.prevTime, m_currState.time);
				m_currState.OnExit(0f);
				m_prevState = null;
				m_currState = m_statePose;
			}
			if (toState.isNormalizedTime)
			{
				SwitchStateInNormalizedTime(GetState(toState.destName, m_states), toState.interruptionSource, toState.dValue, toState.offsetTime, toState.transitionTime, toState.transition);
			}
			else
			{
				SwitchStateInFixedTime(GetState(toState.destName, m_states), toState.interruptionSource, toState.dValue, toState.offsetTime, toState.transitionTime, toState.transition);
			}
		}
	}

	private void SwitchStateInNormalizedTime(RuntimeStateMotion state, TransitionInterruptionSource interruptionSource, float dValue, float normalizedOffsetTime, float normalizedTransitionTime, RuntimeTransition transition)
	{
		if (state != null)
		{
			SwitchStateInFixedTime(state, interruptionSource, dValue, normalizedOffsetTime * state.length, (normalizedTransitionTime * m_currState?.length).GetValueOrDefault(), transition);
		}
	}

	private void SwitchStateInFixedTime(RuntimeStateMotion state, TransitionInterruptionSource interruptionSource, float dValue, float fixedOffsetTime, float fixedTransitionTime, RuntimeTransition transition)
	{
		if (state != null)
		{
			if (float.IsNaN(fixedOffsetTime) || fixedOffsetTime == float.NegativeInfinity)
			{
				fixedOffsetTime = 0f;
			}
			float blendTime = fixedTransitionTime;
			bool flag = (m_isFittedPose = state.GetBestFit(out var poseFitData));
			if (PoseMatching.useAdaptiveTransitionTime & flag)
			{
				blendTime = PoseMatching.GetTransitionTime(poseFitData.cost);
			}
			if (enableInertialBlend)
			{
				InertialBlend(blendTime);
			}
			m_blendTime = (m_blendTick = fixedTransitionTime);
			m_InterruptionSource = interruptionSource;
			if (layerIndex == 0 && blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.SwitchStateInFixedTime,
					parameterName = "PrevState " + ((m_prevState == null) ? "Null" : m_prevState.stateName) + "|CurrState " + ((m_currState == null) ? "Null" : m_currState.stateName) + "|ChangeState " + ((state == null) ? "Null" : state.stateName) + $"|fixedTransitionTime {fixedTransitionTime}" + $"|interruptionSource {interruptionSource}" + $"|dValue {dValue}" + $"|fixedOffsetTime {fixedOffsetTime}",
					dataJson = "{'PrevState':" + ((m_prevState == null) ? "'Null'" : m_prevState.DataStr()) + ",'CurrState': " + ((m_currState == null) ? "'Null'" : m_currState.DataStr()) + ",'ChangeState': " + ((state == null) ? "'Null'" : state.DataStr()) + "}"
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			m_oldestState = m_prevState;
			m_prevState?.OnExit(0f);
			m_prevState = m_currState;
			m_prevState?.OnExit(fixedTransitionTime - dValue);
			m_currState = state;
			m_currState?.OnEnter(fixedOffsetTime);
			m_prevState = ((m_prevState == m_currState) ? m_oldestState : m_prevState);
			m_isReconnect = true;
			BlendState(dValue, dValue, 0f);
		}
	}

	private void BlendState(float deltaTime, float currDelta, float prevDelta)
	{
		using (new ProfilerScope(psRuntimeAnimatorControllerLayerBlendState))
		{
			float num = 0f;
			float weight = 1f;
			using (new ProfilerScope(psRuntimeAnimatorControllerLayerBlendStateBlendTick))
			{
				if (m_blendTick > 0f)
				{
					m_blendTick = Mathf.Max(m_blendTick - deltaTime, 0f);
					num = Mathf.Clamp01(m_blendTick / m_blendTime);
					weight = 1f - num;
				}
			}
			using (new ProfilerScope(psRuntimeAnimatorControllerLayerBlendStateSetWeight))
			{
				m_prevState?.SetWeight(num);
				m_currState?.SetWeight(weight);
			}
			if (m_InterruptionSource == TransitionInterruptionSource.None || m_InterruptionSource == TransitionInterruptionSource.DestinationThenSource)
			{
				RuntimeStatePlayable currState = m_currState;
				int num2 = currState?.version ?? 0;
				using (new ProfilerScope(pslayerBlendStatePreOnUpdate))
				{
					m_prevState?.OnUpdate(prevDelta, num);
				}
				int num3 = currState?.version ?? 0;
				if (currState == m_currState && num2 == num3)
				{
					using (new ProfilerScope(pslayerBlendStateCurrOnUpdate))
					{
						m_currState?.OnUpdate(currDelta, weight);
						return;
					}
				}
				return;
			}
			RuntimeStatePlayable prevState = m_prevState;
			int num4 = prevState?.version ?? 0;
			using (new ProfilerScope(pslayerBlendStateCurrOnUpdate))
			{
				m_currState?.OnUpdate(currDelta, weight);
			}
			int num5 = prevState?.version ?? 0;
			if (prevState != m_prevState || num4 != num5)
			{
				return;
			}
			using (new ProfilerScope(pslayerBlendStatePreOnUpdate))
			{
				m_prevState?.OnUpdate(prevDelta, num);
			}
		}
	}

	public void SetStateSpeed(string stateName, float speed)
	{
		GetState(stateName, m_states)?.SetSpeed(speed);
	}

	public Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (m_currState != null && m_currState.isRunning)
		{
			zero += m_currState.GetCurrentDeltaPosition(deltaTime, needIdentity);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			zero += m_prevState.GetCurrentDeltaPosition(deltaTime, needIdentity);
		}
		return zero;
	}

	public Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (m_currState != null && m_currState.isRunning)
		{
			zero += m_currState.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			zero += m_prevState.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity);
		}
		return zero;
	}

	public Vector3 GetDeltaPosition(float time, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (m_currState != null && m_currState.isRunning)
		{
			zero += m_currState.GetDeltaPosition(time, deltaTime, needIdentity);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			zero += m_prevState.GetDeltaPosition(time, deltaTime, needIdentity);
		}
		return zero;
	}

	public Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (m_currState != null && m_currState.isRunning)
		{
			zero += m_currState.GetCurrentDeltaVelocity(deltaTime, needIdentity);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			zero += m_prevState.GetCurrentDeltaVelocity(deltaTime, needIdentity);
		}
		return zero;
	}

	public Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (m_currState != null && m_currState.isRunning)
		{
			zero += m_currState.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			zero += m_prevState.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity);
		}
		return zero;
	}

	public Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		Quaternion identity = Quaternion.identity;
		if (m_currState != null && m_currState.isRunning)
		{
			identity *= m_currState.GetCurrentDeltaRotation(deltaTime);
		}
		if (m_prevState != null && m_currState.isRunning)
		{
			identity *= m_prevState.GetCurrentDeltaRotation(deltaTime);
		}
		return identity;
	}

	public Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		Quaternion identity = Quaternion.identity;
		if (m_currState != null && m_currState.isRunning)
		{
			identity *= m_currState.GetCurrentDeltaRotation(offsetTime, deltaTime);
		}
		if (m_prevState != null && m_currState.isRunning)
		{
			identity *= m_prevState.GetCurrentDeltaRotation(offsetTime, deltaTime);
		}
		return identity;
	}

	public Quaternion GetAccumulatedRootRotation()
	{
		Quaternion identity = Quaternion.identity;
		if (m_currState != null && m_currState.isRunning)
		{
			identity *= m_currState.GetAccumulatedRootRotation();
		}
		return identity;
	}

	public float GetRootMotionAverageSpeed(bool ignoreWeight, bool ignoreAniSpeed)
	{
		float num = 0f;
		if (ignoreWeight)
		{
			if (m_currState != null && m_currState.isRunning && m_currState.weight >= 0.5f)
			{
				num = m_currState.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed);
			}
			if (m_prevState != null && m_prevState.isRunning && m_prevState.weight > 0.5f)
			{
				num = m_prevState.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed);
			}
		}
		else
		{
			if (m_currState != null && m_currState.isRunning)
			{
				num += m_currState.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed);
			}
			if (m_prevState != null && m_prevState.isRunning)
			{
				num += m_prevState.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed);
			}
		}
		return num;
	}

	public RuntimeStateMotion GetState(State state)
	{
		int count = states.Count;
		for (int i = 0; i < count; i++)
		{
			if (states.get_Item(i).state == state)
			{
				return states.get_Item(i);
			}
		}
		return null;
	}

	public RuntimeStateMachine GetStateMachine(StateMachine stateMachine)
	{
		int count = stateMachines.Count;
		for (int i = 0; i < count; i++)
		{
			if (stateMachines.get_Item(i).stateMachine == stateMachine)
			{
				return stateMachines.get_Item(i);
			}
		}
		return null;
	}

	public RuntimeStateMotion GetState(string name, List<RuntimeStateMotion> states)
	{
		if (string.IsNullOrEmpty(name) || states == null)
		{
			return null;
		}
		int count = states.Count;
		for (int i = 0; i < count; i++)
		{
			RuntimeStateMotion runtimeStateMotion = states.get_Item(i);
			if (runtimeStateMotion.stateName.Equals(name))
			{
				return runtimeStateMotion;
			}
		}
		return null;
	}

	public void SetSpeed(float speed)
	{
		m_speed = speed;
	}

	public bool HasMotionState(string stateName)
	{
		return GetState(stateName, m_states) != null;
	}

	public void Play(string stateName, float normalizedTime, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (CanToState(stateName, normalizedTime, checkSameState))
		{
			m_stateNext.SetValue(isNormalizedTime: true, TransitionInterruptionSource.None, m_currState?.stateName, stateName, 0f, normalizedTime, 0f, enablePoseMatching);
			SwitchState(m_stateNext);
			m_stateNext.ClearValue();
		}
	}

	public void PlayInFixedTime(string stateName, float fixedTime, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (CanToState(stateName, fixedTime, checkSameState))
		{
			m_stateNext.SetValue(isNormalizedTime: false, TransitionInterruptionSource.None, m_currState?.stateName, stateName, 0f, fixedTime, 0f, enablePoseMatching);
			SwitchState(m_stateNext);
			m_stateNext.ClearValue();
		}
	}

	public void CrossFade(string stateName, float normalizedOffsetTime, float dValue, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (CanToState(stateName, normalizedOffsetTime, checkSameState))
		{
			m_stateNext.SetValue(isNormalizedTime: true, TransitionInterruptionSource.None, m_currState?.stateName, stateName, dValue, normalizedOffsetTime, GetFadeInNormalizedTime(stateName), enablePoseMatching);
			SwitchState(m_stateNext);
			m_stateNext.ClearValue();
		}
	}

	public void CrossFade(string stateName, float normalizedOffsetTime, float normalizedTransitionTime, float dValue, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (CanToState(stateName, normalizedOffsetTime, checkSameState))
		{
			m_stateNext.SetValue(isNormalizedTime: true, TransitionInterruptionSource.None, m_currState?.stateName, stateName, dValue, normalizedOffsetTime, normalizedTransitionTime, enablePoseMatching);
			SwitchState(m_stateNext);
			m_stateNext.ClearValue();
		}
	}

	public void CrossFadeInFixedTime(string stateName, float fixedOffsetTime, float dValue, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (CanToState(stateName, fixedOffsetTime, checkSameState))
		{
			float fadeInFixedTime = GetFadeInFixedTime(stateName, out var interruptionSource);
			m_stateNext.SetValue(isNormalizedTime: false, interruptionSource, m_currState?.stateName, stateName, dValue, fixedOffsetTime, fadeInFixedTime, enablePoseMatching);
			SwitchState(m_stateNext);
			m_stateNext.ClearValue();
		}
	}

	public void CrossFadeInFixedTime(string stateName, float fixedOffsetTime, float fixedTransitionTime, float dValue, TransitionInterruptionSource interruptionSource = TransitionInterruptionSource.None, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (CanToState(stateName, fixedOffsetTime, checkSameState))
		{
			m_stateNext.SetValue(isNormalizedTime: false, interruptionSource, m_currState?.stateName, stateName, dValue, fixedOffsetTime, fixedTransitionTime, enablePoseMatching);
			SwitchState(m_stateNext);
			m_stateNext.ClearValue();
		}
	}

	public float GetFadeInFixedTime(string destStateName, out TransitionInterruptionSource interruptionSource)
	{
		float fadeTime = 0f;
		interruptionSource = TransitionInterruptionSource.None;
		if (m_currState == null)
		{
			return fadeTime;
		}
		RuntimeStateMotion state = GetState(destStateName, m_states);
		if (state == null)
		{
			return fadeTime;
		}
		m_currState.HasFadeTransition(destStateName, out fadeTime, out interruptionSource);
		return fadeTime;
	}

	public float GetFadeInNormalizedTime(string destStateName)
	{
		float fadeInFixedTime = GetFadeInFixedTime(destStateName, out var _);
		if (fadeInFixedTime <= 0f)
		{
			return fadeInFixedTime;
		}
		RuntimeStateMotion state = GetState(destStateName, m_states);
		if (state == null || state.length <= 0f)
		{
			return 0f;
		}
		return fadeInFixedTime / state.length;
	}

	public RuntimeStateMotion GetState(int index, List<RuntimeStateMotion> states)
	{
		if (index < 0 || states == null || index >= states.Count)
		{
			return null;
		}
		return states.get_Item(index);
	}

	public RuntimeStateMotion GetState(string name)
	{
		return GetState(name, m_states);
	}

	public RuntimeStateMotion GetState(int index)
	{
		return GetState(index, m_states);
	}

	public bool AddState(RuntimeStateMotion stateMotion)
	{
		return AddState(stateMotion, m_states);
	}

	public void AddState(List<RuntimeStateMotion> states)
	{
		if (states != null)
		{
			for (int i = 0; i < states.Count; i++)
			{
				AddState(states.get_Item(i));
			}
		}
	}

	public bool AddState(RuntimeStateMotion stateMotion, List<RuntimeStateMotion> states)
	{
		if (stateMotion == null || states == null || GetState(stateMotion.stateName, states) != null)
		{
			return false;
		}
		states.Add(stateMotion);
		return true;
	}

	public bool HasState(string stateName)
	{
		return GetState(stateName, m_states) != null;
	}

	public bool RemoveState(string stateName)
	{
		return RemoveState(stateName, m_states);
	}

	public bool RemoveState(string name, List<RuntimeStateMotion> states)
	{
		RuntimeStateMotion state = GetState(name, states);
		if (state == null)
		{
			return false;
		}
		states.Remove(state);
		return true;
	}

	public bool AddState(string stateName, Motion motion)
	{
		State state = new State(new Vector2(50f, 50f), stateName);
		state.transitions = new List<Transition>();
		state.AddMotion(motion);
		return AddState(RuntimeStateMotion.New(state, this, blackBoard));
	}

	public bool AddState(string stateName, Motion motion, Vector2 position)
	{
		State state = new State(position, stateName);
		state.transitions = new List<Transition>();
		state.AddMotion(motion);
		return AddState(RuntimeStateMotion.New(state, this, blackBoard));
	}

	public AnimatorStateInfo GetPreviousStateInfoRef(AnimatorStateInfo _info)
	{
		if (m_prevState != null)
		{
			_info.name = m_prevState.stateName;
			_info.isLooping = m_prevState.isLooping;
			_info.length = m_prevState.length;
			_info.normalizedTime = m_prevState.normalizedTime;
			_info.speed = m_prevState.speed;
		}
		return _info;
	}

	public AnimatorStateInfo GetCurrentStateInfoRef(AnimatorStateInfo _info)
	{
		if (m_currState != null)
		{
			_info.name = m_currState.stateName;
			_info.isLooping = m_currState.isLooping;
			_info.length = m_currState.length;
			_info.normalizedTime = m_currState.normalizedTime;
			_info.speed = m_currState.speed;
		}
		return _info;
	}

	public AnimatorBlendStateInfo GetBlendStateInfo(string blendStateName)
	{
		RuntimeStateMotion state = GetState(blendStateName);
		if (state != null && state.state.motion is BlendTree)
		{
			return new AnimatorBlendStateInfo(state.state);
		}
		return default;
	}

	public AnimatorStateInfo GetPreviousStateInfo()
	{
		if (m_prevState == null)
		{
			return default;
		}
		return new AnimatorStateInfo(m_prevState.stateName, m_prevState.isLooping, m_prevState.length, m_prevState.normalizedTime, m_prevState.speed);
	}

	public AnimatorStateInfo GetCurrentStateInfo()
	{
		if (m_currState == null)
		{
			return default;
		}
		return new AnimatorStateInfo(m_currState.stateName, m_currState.isLooping, m_currState.length, m_currState.normalizedTime, m_currState.speed);
	}

	private bool CanToState(string stateName, float offsetTime, bool checkSameState)
	{
		if (((offsetTime == float.NegativeInfinity && m_currState != null) & checkSameState) && m_currState.stateName == stateName)
		{
			return false;
		}
		return GetState(stateName) != null;
	}

	public Playable RebuildPlayable(PlayableGraph graph)
	{
		m_mixerPlayable = AnimationMixerPlayable.Create(graph, 2);
		if (m_currState != null && m_currState.isRunning)
		{
			Playable sourcePlayable = m_currState.RebuildPlayable(graph);
			m_mixerPlayable.ConnectInput(1, sourcePlayable, 0, m_currState.weight);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			Playable sourcePlayable2 = m_prevState.RebuildPlayable(graph);
			m_mixerPlayable.ConnectInput(0, sourcePlayable2, 0, m_prevState.weight);
		}
		if (m_inertializationData != null)
		{
			m_inertializationData.Dispose();
		}
		m_inertializationData = new InertializationData(blackBoard.transformHandles);
		m_animationInertializationJob = AnimationInertializationJob.Create(blackBoard.transformHandles, m_inertializationData);
		m_inertializationPlayable = AnimationScriptPlayable.Create(graph, m_animationInertializationJob, 1);
		m_inertializationPlayable.ConnectInput(0, m_mixerPlayable, 0, 1f);
		return m_inertializationPlayable;
	}

	public void InertialBlend(float blendTime, bool isLinear = false, bool needCopy = true)
	{
		if (m_inertializationPlayable.IsValid())
		{
			if (m_blendTick > 0f)
			{
				blendTime *= 0.5f;
			}
			m_inertializationPlayable.GetJobData<AnimationInertializationJob>().StartBlend(blendTime, isLinear, needCopy);
		}
	}

	public void InitInertial()
	{
	}

	public void UpdatePlayable(PlayableGraph graph)
	{
		if (m_isReconnect)
		{
			m_mixerPlayable.DisconnectInput(0);
			m_mixerPlayable.DisconnectInput(1);
			if (m_statePose.playableStatus == PlayableStatus.NeedDestroy)
			{
				m_statePose.DisconnectAllPlayable();
				m_statePose.DestroyAllPlayable();
			}
			for (int i = 0; i < m_states.Count; i++)
			{
				if (m_states.get_Item(i).playableStatus == PlayableStatus.NeedDestroy)
				{
					m_states.get_Item(i).DisconnectAllPlayable();
					m_states.get_Item(i).DestroyAllPlayable();
				}
			}
			if (m_prevState != null && m_prevState.isRunning)
			{
				float weight = (enableInertialBlend ? 0f : m_prevState.weight);
				if (m_prevState.playableStatus == PlayableStatus.Create)
				{
					Playable sourcePlayable = m_prevState.RebuildPlayable(graph);
					m_mixerPlayable.ConnectInput(0, sourcePlayable, 0, weight);
					m_prevState.UpdatePlayable();
				}
				else if (m_prevState.playableStatus == PlayableStatus.Running || m_prevState.playableStatus == PlayableStatus.UpdateData)
				{
					Playable playable = m_prevState.GetPlayable();
					m_mixerPlayable.ConnectInput(0, playable, 0, weight);
					m_prevState.UpdatePlayable();
				}
			}
			if (m_currState != null && m_currState.isRunning)
			{
				float weight2 = (enableInertialBlend ? 1f : m_currState.weight);
				if (m_currState.playableStatus == PlayableStatus.Create)
				{
					Playable sourcePlayable2 = m_currState.RebuildPlayable(graph);
					m_mixerPlayable.ConnectInput(1, sourcePlayable2, 0, weight2);
					m_currState.UpdatePlayable();
				}
				else if (m_currState.playableStatus == PlayableStatus.Running)
				{
					Playable playable2 = m_currState.GetPlayable();
					m_mixerPlayable.ConnectInput(1, playable2, 0, weight2);
					m_currState.UpdatePlayable();
				}
			}
			m_isReconnect = false;
			return;
		}
		if (m_prevState != null)
		{
			if (m_prevState.playableStatus == PlayableStatus.Running)
			{
				float weight3 = (enableInertialBlend ? 0f : m_prevState.weight);
				m_mixerPlayable.SetInputWeight(0, weight3);
				m_prevState.UpdatePlayable();
			}
			else if (m_prevState.playableStatus == PlayableStatus.NeedDestroy)
			{
				m_mixerPlayable.DisconnectInput(0);
				m_prevState.DisconnectAllPlayable();
				m_prevState.DestroyAllPlayable();
			}
			else if (m_prevState.playableStatus == PlayableStatus.UpdateData)
			{
				m_mixerPlayable.DisconnectInput(0);
				m_prevState.DisconnectAllPlayable();
				m_prevState.DestroyAllPlayable();
				Playable sourcePlayable3 = m_prevState.RebuildPlayable(graph);
				m_mixerPlayable.ConnectInput(0, sourcePlayable3, 0, m_prevState.weight);
				m_prevState.UpdatePlayable();
			}
		}
		if (m_currState != null)
		{
			if (m_currState.playableStatus == PlayableStatus.Running)
			{
				float weight4 = (enableInertialBlend ? 1f : m_currState.weight);
				m_mixerPlayable.SetInputWeight(1, weight4);
				m_currState.UpdatePlayable();
			}
			else if (m_currState.playableStatus == PlayableStatus.NeedDestroy)
			{
				m_mixerPlayable.DisconnectInput(1);
				m_currState.DisconnectAllPlayable();
				m_currState.DestroyAllPlayable();
			}
			else if (m_currState.playableStatus == PlayableStatus.UpdateData)
			{
				m_mixerPlayable.DisconnectInput(1);
				m_currState.DisconnectAllPlayable();
				m_currState.DestroyAllPlayable();
				Playable sourcePlayable4 = m_currState.RebuildPlayable(graph);
				m_mixerPlayable.ConnectInput(1, sourcePlayable4, 0, m_currState.weight);
				m_currState.UpdatePlayable();
			}
		}
	}

	public void DisconnectAllPlayable()
	{
		m_inertializationPlayable.DisconnectInput(0);
		m_mixerPlayable.DisconnectInput(0);
		m_mixerPlayable.DisconnectInput(1);
		for (int i = 0; i < m_states.Count; i++)
		{
			if (m_states.get_Item(i).playableStatus == PlayableStatus.Running || m_states.get_Item(i).playableStatus == PlayableStatus.NeedDestroy)
			{
				m_states.get_Item(i).DisconnectAllPlayable();
			}
		}
	}

	public void DestroyAllPlayable()
	{
		for (int i = 0; i < m_states.Count; i++)
		{
			if (m_states.get_Item(i).playableStatus == PlayableStatus.Running || m_states.get_Item(i).playableStatus == PlayableStatus.NeedDestroy)
			{
				m_states.get_Item(i).DestroyAllPlayable();
			}
		}
		m_mixerPlayable.Destroy();
		m_inertializationPlayable.Destroy();
	}
}
