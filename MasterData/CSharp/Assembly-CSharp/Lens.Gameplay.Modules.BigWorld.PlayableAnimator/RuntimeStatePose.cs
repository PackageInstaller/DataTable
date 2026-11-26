using System.Collections.Generic;
using System.Diagnostics;
using Gameplay.Utility;
using Lens.Framework;
using TaggedAlloc;
using Unity.Collections;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeStatePose : RuntimeStatePlayable
{
	private PlayableStatus m_playableStatus;

	private float m_length;

	private float m_weight;

	private double m_time;

	private double m_prevTime;

	private float m_deltaTime;

	private int m_Version;

	private string m_stateName;

	private string m_Name;

	private State m_MainState;

	private NewInternalStatusType m_Status;

	public double m_FadeOutTick;

	private RuntimeStatePoseJob m_poseJob;

	private AnimationScriptPlayable m_scriptPlayable;

	private Playable m_tempPlayable;

	private PlayableDataCenter m_blackBoard;

	private new RuntimeAnimatorControllerLayer m_controllerLayer;

	private InternalCrossFadeEventArgs m_internalCrossFadeEventArgs;

	public float m_averageSpeed;

	public float m_averageSpeedIgnoreWeight;

	public float m_averageSpeedIgnoreAniSpeed;

	public float m_averageSpeedIgnoreWeightAndAniSpeed;

	public Vector3 m_deltaVelocityNeedIdentity;

	public Vector3 m_deltaVelocity;

	private static ProfilerMarker RuntimeStatePoseInitialize = new ProfilerMarker("RuntimeStatePoseInitialize");

	private static ProfilerMarker RuntimeStatePoseInitializeGetDeltaVelocity = new ProfilerMarker("RuntimeStatePoseInitializeGetDeltaVelocity");

	private static ProfilerMarker RuntimeStatePoseInitializeFreeTransition = new ProfilerMarker("RuntimeStatePoseInitializeFreeTransition");

	private string m_destName;

	private float m_dValue;

	private static int count;

	private Dictionary<Transform, PoseData> poseDict = new Dictionary<Transform, PoseData>();

	private Dictionary<string, float> blendShapeDict = new Dictionary<string, float>();

	internal NativeArray<PoseData> poseDatas;

	internal NativeArray<float> blendShapeValues;

	private static ProfilerMarker getTransformsPos = new ProfilerMarker("getTransformsPos");

	private static ProfilerMarker getBlendShapeInfos = new ProfilerMarker("getBlendShapeInfos");

	public override float speed => 1f;

	public override PlayableStatus playableStatus => m_playableStatus;

	public override RuntimeMotion runtimeMotion { get; }

	public override bool isRunning => m_Status != NewInternalStatusType.Exit;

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

	public override bool isLooping => false;

	public override float length => m_length;

	public override double normalizedTime => 1.0;

	public override float weight => m_weight;

	public override double time => m_time;

	public override double prevTime => m_prevTime;

	public override string stateName => m_stateName;

	public override int version => m_Version;

	public override State state => m_MainState;

	public static RuntimeStatePose New(RuntimeAnimatorControllerLayer controllerLayer, PlayableDataCenter blackBoard)
	{
		RuntimeStatePose runtimeStatePose = ClassManager.Get<RuntimeStatePose>();
		runtimeStatePose.Initialize(controllerLayer, blackBoard);
		return runtimeStatePose;
	}

	public void Initialize(RuntimeAnimatorControllerLayer controllerLayer, PlayableDataCenter blackBoard)
	{
		m_controllerLayer = controllerLayer;
		m_blackBoard = blackBoard;
		m_Version = 0;
		m_internalCrossFadeEventArgs = ClassManager.Get<InternalCrossFadeEventArgs>();
		m_poseJob = default;
		blackBoard.changeHandles.Add(RefreshHandles, isActive: true);
	}

	public void Initialize(RuntimeStatePlayable fromState, RuntimeStatePlayable toState, double preTime, double time)
	{
		using (new ProfilerScope(RuntimeStatePoseInitialize))
		{
			m_time = time;
			m_prevTime = preTime;
			m_deltaTime = (float)(time - m_prevTime);
			m_MainState = toState.state;
			m_length = toState.length;
			m_stateName = m_MainState.stateName;
			using (new ProfilerScope(RuntimeStatePoseInitializeGetDeltaVelocity))
			{
				if (fromState != null)
				{
					m_averageSpeedIgnoreWeight = fromState.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed: false) * fromState.weight + toState.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed: false) * toState.weight;
					m_averageSpeed = fromState.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed: false) * fromState.weight + toState.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed: false) * toState.weight;
					m_averageSpeedIgnoreAniSpeed = fromState.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed: true) * fromState.weight + toState.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed: true) * toState.weight;
					m_averageSpeedIgnoreWeightAndAniSpeed = fromState.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed: true) * fromState.weight + toState.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed: true) * toState.weight;
					m_deltaVelocityNeedIdentity = fromState.GetCurrentDeltaVelocity(m_deltaTime, needIdentity: true);
					m_deltaVelocity = fromState.GetCurrentDeltaVelocity(m_deltaTime, needIdentity: false);
				}
				else
				{
					m_averageSpeedIgnoreWeight = toState.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed: false) * toState.weight;
					m_averageSpeed = toState.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed: false) * toState.weight;
					m_averageSpeedIgnoreAniSpeed = toState.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed: true) * toState.weight;
					m_averageSpeedIgnoreWeightAndAniSpeed = toState.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed: true) * toState.weight;
					m_deltaVelocityNeedIdentity = Vector3.zero;
					m_deltaVelocity = Vector3.zero;
				}
			}
			m_Version++;
			m_Status = NewInternalStatusType.PrepEnter;
			if (m_playableStatus == PlayableStatus.NeedDestroy || m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.UpdateData)
			{
				m_playableStatus = PlayableStatus.UpdateData;
			}
			else
			{
				m_playableStatus = PlayableStatus.Create;
			}
			if (toState != this)
			{
				for (int i = 0; i < m_transitionsCount; i++)
				{
					transitions.get_Item(i).RemoveActive(objIndex);
				}
				transitions.Clear();
				m_transitionsCount = toState.transitionsCount;
				m_hasSoloTransition = false;
				for (int j = 0; j < m_transitionsCount; j++)
				{
					RuntimeTransition runtimeTransition = toState.transitions.get_Item(j);
					runtimeTransition.SetActive(objIndex, isActive: true);
					m_hasSoloTransition |= runtimeTransition.solo;
					m_transitions.Add(runtimeTransition);
				}
			}
		}
	}

	public override void OnUpdate(float deltaTime, float weight)
	{
		if (!isRunning)
		{
			return;
		}
		if (m_Status == NewInternalStatusType.PrepEnter)
		{
			m_Status = NewInternalStatusType.Enter;
		}
		if (m_Status == NewInternalStatusType.PrepExit && (m_FadeOutTick -= deltaTime) <= 0.0)
		{
			OnExitComplete();
		}
		else
		{
			SetWeight(weight);
		}
		if (isRunning && CanToDestinationState(out var runtimeTransition, ref m_dValue, ref m_destName))
		{
			m_internalCrossFadeEventArgs.layerIndex = m_controllerLayer.layerIndex;
			m_internalCrossFadeEventArgs.fromStateName = m_MainState.stateName;
			m_internalCrossFadeEventArgs.destStateName = m_destName;
			m_internalCrossFadeEventArgs.transition = runtimeTransition;
			m_internalCrossFadeEventArgs.dValue = m_dValue;
			m_internalCrossFadeEventArgs.normalizedTransitionTime = (runtimeTransition.hasFixedDuration ? (runtimeTransition.duration / length) : runtimeTransition.duration);
			if (m_blackBoard.isOpenStackDebug && m_internalCrossFadeEventArgs.layerIndex == 0)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.InternalCrossFade,
					parameterName = $"layerIndex {m_internalCrossFadeEventArgs.layerIndex}|fromStateName {m_internalCrossFadeEventArgs.fromStateName}|toStateName {m_internalCrossFadeEventArgs.destStateName} dValue {m_internalCrossFadeEventArgs.dValue}|normalizedTransitionTime {m_internalCrossFadeEventArgs.normalizedTransitionTime}"
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				m_blackBoard.animatorRecordDatas.Add(item);
			}
			m_blackBoard.Transmit(PlayableEventType.InternalCrossFade, m_internalCrossFadeEventArgs);
		}
	}

	public override void OnEnter(float enterTime)
	{
		m_Status = NewInternalStatusType.Enter;
	}

	public override void OnExit(float fadeOutDuration)
	{
		if (isRunning)
		{
			m_Version++;
			m_FadeOutTick = fadeOutDuration;
			m_Status = ((fadeOutDuration > 0f) ? NewInternalStatusType.PrepExit : NewInternalStatusType.Exit);
			if (m_Status == NewInternalStatusType.Exit)
			{
				OnExitComplete();
			}
		}
	}

	private void OnExitComplete()
	{
		m_Status = NewInternalStatusType.Exit;
		if (m_playableStatus == PlayableStatus.Create)
		{
			m_playableStatus = PlayableStatus.Destroyed;
		}
		else if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.UpdateData)
		{
			m_playableStatus = PlayableStatus.NeedDestroy;
		}
		for (int i = 0; i < m_transitionsCount; i++)
		{
			transitions.get_Item(i).RemoveActive(objIndex);
		}
		transitions.Clear();
		m_transitionsCount = 0;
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

	public override void StopReady()
	{
	}

	public override void OnReset()
	{
		m_transitions.Clear();
		if (poseDatas.IsCreated)
		{
			poseDatas.Dispose();
		}
		if (blendShapeValues.IsCreated)
		{
			blendShapeValues.Dispose();
		}
		transitions.Clear();
		m_transitionsCount = 0;
		ClassManager.Free(m_internalCrossFadeEventArgs);
		m_internalCrossFadeEventArgs = null;
		poseDict.Clear();
		blendShapeDict.Clear();
		m_blackBoard = null;
		m_controllerLayer = null;
		m_MainState = null;
		m_Version = 0;
		m_FadeOutTick = 0.0;
		m_Status = NewInternalStatusType.Exit;
		m_playableStatus = PlayableStatus.None;
	}

	public override void SetWeight(float weight)
	{
		m_weight = weight;
	}

	public override void SetSpeed(float speed)
	{
	}

	public override void SetTime(double time)
	{
	}

	public override void DestroyAllPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.UpdateData || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			m_playableStatus = PlayableStatus.Destroyed;
			m_scriptPlayable.Destroy();
		}
	}

	public override Playable RebuildPlayable(PlayableGraph graph)
	{
		m_playableStatus = PlayableStatus.Running;
		using (new ProfilerScope(getTransformsPos))
		{
			int num = m_blackBoard.transforms.Count;
			poseDict.Clear();
			if (!poseDatas.IsCreated)
			{
				poseDatas = NativeTagFactory.CreateArray<PoseData>(num, Allocator.Persistent, "RuntimeStatePose");
			}
			else if (poseDatas.Length != num)
			{
				poseDatas.Dispose();
				poseDatas = NativeTagFactory.CreateArray<PoseData>(num, Allocator.Persistent, "RuntimeStatePose");
			}
			for (int i = 0; i < num; i++)
			{
				Transform transform = m_blackBoard.transforms.get_Item(i);
				PoseData value = new PoseData
				{
					position = transform.localPosition,
					rotation = transform.localRotation,
					scale = transform.localScale
				};
				poseDict.set_Item(transform, value);
				poseDatas.set_Item(i, value);
			}
		}
		m_poseJob.transformHandles = m_blackBoard.transformHandles;
		m_poseJob.poseDatas = poseDatas;
		m_scriptPlayable = AnimationScriptPlayable.Create(graph, m_poseJob);
		return m_scriptPlayable;
	}

	public override Playable GetPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.UpdateData || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			return m_scriptPlayable;
		}
		return m_tempPlayable;
	}

	public override void UpdatePlayable()
	{
		if (m_playableStatus != PlayableStatus.UpdateData)
		{
			return;
		}
		m_playableStatus = PlayableStatus.Running;
		using (new ProfilerScope(getTransformsPos))
		{
			int num = m_blackBoard.transforms.Count;
			poseDict.Clear();
			if (!poseDatas.IsCreated)
			{
				poseDatas = NativeTagFactory.CreateArray<PoseData>(num, Allocator.Persistent, "RuntimeStatePose");
			}
			else if (poseDatas.Length != num)
			{
				poseDatas.Dispose();
				poseDatas = NativeTagFactory.CreateArray<PoseData>(num, Allocator.Persistent, "RuntimeStatePose");
			}
			for (int i = 0; i < num; i++)
			{
				Transform transform = m_blackBoard.transforms.get_Item(i);
				PoseData value = new PoseData
				{
					position = transform.localPosition,
					rotation = transform.localRotation,
					scale = transform.localScale
				};
				poseDict.set_Item(transform, value);
				poseDatas.set_Item(i, value);
			}
		}
		RuntimeStatePoseJob jobData = m_scriptPlayable.GetJobData<RuntimeStatePoseJob>();
		jobData.transformHandles = m_blackBoard.transformHandles;
		jobData.poseDatas = poseDatas;
		m_scriptPlayable.SetJobData(jobData);
	}

	public void RefreshHandles()
	{
		if (m_playableStatus != PlayableStatus.Running && m_playableStatus != PlayableStatus.UpdateData)
		{
			return;
		}
		using (new ProfilerScope(getTransformsPos))
		{
			int num = m_blackBoard.transforms.Count;
			if (!poseDatas.IsCreated)
			{
				poseDatas = NativeTagFactory.CreateArray<PoseData>(num, Allocator.Persistent, "RuntimeStatePose");
			}
			else if (poseDatas.Length != num)
			{
				poseDatas.Dispose();
				poseDatas = NativeTagFactory.CreateArray<PoseData>(num, Allocator.Persistent, "RuntimeStatePose");
			}
			for (int i = 0; i < num; i++)
			{
				Transform transform = m_blackBoard.transforms.get_Item(i);
				if (poseDict.TryGetValue(transform, out var value))
				{
					poseDatas.set_Item(i, value);
					continue;
				}
				value = new PoseData
				{
					position = transform.localPosition,
					rotation = transform.localRotation,
					scale = transform.localScale
				};
				poseDict.set_Item(transform, value);
				poseDatas.set_Item(i, value);
			}
		}
		RuntimeStatePoseJob jobData = m_scriptPlayable.GetJobData<RuntimeStatePoseJob>();
		jobData.transformHandles = m_blackBoard.transformHandles;
		jobData.poseDatas = poseDatas;
		m_scriptPlayable.SetJobData(jobData);
	}

	public override void DisconnectPlayable()
	{
	}

	public override void DisconnectAllPlayable()
	{
	}

	public override float GetRootMotionAverageSpeed(bool ignoreWeight, bool ignoreAniSpeed)
	{
		if (ignoreAniSpeed & ignoreWeight)
		{
			return m_averageSpeedIgnoreWeightAndAniSpeed * weight;
		}
		if (ignoreAniSpeed)
		{
			return m_averageSpeedIgnoreAniSpeed * weight;
		}
		if (ignoreWeight)
		{
			return m_averageSpeedIgnoreWeight * weight;
		}
		return m_averageSpeed * weight;
	}

	public override void StartReady()
	{
	}

	public override Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		if (needIdentity)
		{
			return m_deltaVelocityNeedIdentity * (deltaTime * weight);
		}
		return m_deltaVelocity * (deltaTime * weight);
	}

	public override Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		if (needIdentity)
		{
			return m_deltaVelocityNeedIdentity * (deltaTime * weight);
		}
		return m_deltaVelocity * (deltaTime * weight);
	}

	public override Vector3 GetDeltaPosition(float currentTime, float deltaTime, bool needIdentity)
	{
		if (needIdentity)
		{
			return m_deltaVelocityNeedIdentity * (deltaTime * weight);
		}
		return m_deltaVelocity * (deltaTime * weight);
	}

	public override Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		if (needIdentity)
		{
			return m_deltaVelocityNeedIdentity * weight;
		}
		return m_deltaVelocity * weight;
	}

	public override Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		if (needIdentity)
		{
			return m_deltaVelocityNeedIdentity * weight;
		}
		return m_deltaVelocity * weight;
	}

	public override Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		return Quaternion.identity;
	}

	public override Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		return Quaternion.identity;
	}

	public override string DataStr()
	{
		return "";
	}
}
