using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeClipMotion : RuntimeMotion
{
	private ClipMotion m_clipMotion;

	private int m_currentOverrideTypeId;

	private Dictionary<int, ClipMotion> m_overrideTypeClipMotionDict = new Dictionary<int, ClipMotion>();

	private AnimationClipPlayable m_clipPlayable;

	private Playable m_tempPlayable;

	private bool m_isRunning;

	private float m_speed;

	private PlayableStatus m_playableStatus;

	private bool m_isUpdateSpeed;

	private float m_length;

	private bool m_isLooping;

	private float m_weight;

	private double m_time;

	private bool m_isUpdateTime;

	private bool m_isUpdateClip;

	private double m_normalizedTime;

	private ReferenceClipLoadTaskHandle m_referenceClipTaskHandle;

	private ReferenceClipLoadTaskHandle m_referenceClipReadyTaskHandle;

	public override float speed => m_speed;

	public override PlayableStatus playableStatus => m_playableStatus;

	public override float length => m_length;

	public override bool isLooping => m_isLooping;

	public override float weight => m_weight;

	public override double time => m_time;

	public override double normalizedTime => m_normalizedTime;

	public ClipMotion clipMotion
	{
		get
		{
			if (m_currentOverrideTypeId != 0 && m_overrideTypeClipMotionDict.TryGetValue(m_currentOverrideTypeId, out var value))
			{
				return value;
			}
			return m_clipMotion;
		}
	}

	public override Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		if (clipMotion.hasRootMotion)
		{
			return clipMotion.rootMotion.DeltaPosition((float)m_time, deltaTime, needIdentity) * weight;
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		if (clipMotion.hasRootMotion)
		{
			return clipMotion.rootMotion.DeltaPosition((float)m_time + offsetTime, deltaTime, needIdentity) * weight;
		}
		return Vector3.zero;
	}

	public override Vector3 GetDeltaPosition(float currentTime, float deltaTime, bool needIdentity)
	{
		if (clipMotion.hasRootMotion)
		{
			return clipMotion.rootMotion.DeltaPosition(currentTime, deltaTime, needIdentity) * weight;
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		if (clipMotion.hasRootMotion)
		{
			return clipMotion.rootMotion.DeltaVelocity((float)m_time, deltaTime, needIdentity) * weight;
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		if (clipMotion.hasRootMotion)
		{
			return clipMotion.rootMotion.DeltaVelocity((float)m_time + offsetTime, deltaTime, needIdentity) * weight;
		}
		return Vector3.zero;
	}

	public override Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		if (clipMotion.hasRootMotion)
		{
			return Quaternion.Slerp(Quaternion.identity, clipMotion.rootMotion.DeltaRotation((float)m_time, deltaTime), weight);
		}
		return Quaternion.identity;
	}

	public override Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		if (clipMotion.hasRootMotion)
		{
			return Quaternion.Slerp(Quaternion.identity, clipMotion.rootMotion.DeltaRotation((float)m_time + offsetTime, deltaTime), weight);
		}
		return Quaternion.identity;
	}

	public override Quaternion GetAccumulatedRootRotation()
	{
		if (clipMotion.hasRootMotion)
		{
			return Quaternion.Slerp(Quaternion.identity, clipMotion.rootMotion.DeltaRotation(0f, (float)m_time), weight);
		}
		return Quaternion.identity;
	}

	public override float GetRootMotionAverageSpeed(bool ignoreWeight)
	{
		if (clipMotion.hasRootMotion)
		{
			return clipMotion.rootMotion.averageSpeed * (ignoreWeight ? 1f : weight);
		}
		return 0f;
	}

	public override List<string> GetMatchClipNames()
	{
		RuntimeMotion.s_matchClipNamesList.Clear();
		if (clipMotion != null)
		{
			string text = clipMotion.GetClip()?.name ?? clipMotion.motionName ?? string.Empty;
			if (!string.IsNullOrEmpty(text))
			{
				RuntimeMotion.s_matchClipNamesList.Add(text);
			}
		}
		return RuntimeMotion.s_matchClipNamesList;
	}

	public static RuntimeClipMotion New(Motion motion, RuntimeAnimatorController controller)
	{
		RuntimeClipMotion runtimeClipMotion = ClassManager.Get<RuntimeClipMotion>();
		runtimeClipMotion.Initialize(motion, controller);
		return runtimeClipMotion;
	}

	public override void Initialize(Motion motion, RuntimeAnimatorController controller)
	{
		if (motion == null)
		{
			return;
		}
		m_clipMotion = motion as ClipMotion;
		runtimeAnimatorController = controller;
		blackBoard = controller?.blackBoard;
		if (motion.overrideClipMotions != null)
		{
			OverrideClipMotion[] overrideClipMotions = motion.overrideClipMotions;
			foreach (OverrideClipMotion overrideClipMotion in overrideClipMotions)
			{
				if (overrideClipMotion.clipMotion != null)
				{
					m_overrideTypeClipMotionDict.Add(overrideClipMotion.overrideTypeId, overrideClipMotion.clipMotion);
				}
			}
		}
		if (m_overrideTypeClipMotionDict.TryGetValue(m_currentOverrideTypeId, out var value))
		{
			m_length = value.length;
			m_isLooping = value.isLooping;
		}
		else
		{
			m_length = clipMotion.length;
			m_isLooping = clipMotion.isLooping;
		}
		m_playableStatus = PlayableStatus.None;
	}

	public override void OnPrepEnter(float weight, double enterTime)
	{
		m_isRunning = true;
		m_weight = weight;
		m_time = enterTime;
		SetTime(m_time);
		m_speed = 1f;
		m_currentOverrideTypeId = blackBoard.overrideTypeId;
		if (m_playableStatus == PlayableStatus.NeedDestroy || m_playableStatus == PlayableStatus.Running)
		{
			m_playableStatus = PlayableStatus.Running;
		}
		else
		{
			m_playableStatus = PlayableStatus.Create;
		}
		if (m_overrideTypeClipMotionDict.TryGetValue(m_currentOverrideTypeId, out var value))
		{
			if (value.hasReferenceClipGroup)
			{
				if (value.referenceClip == null)
				{
					int entityId = blackBoard.biologyData.entityId;
					AnimatorControllerManager.LoadImmediatelyClip(blackBoard.controllerHash, value.referenceClipGroup.referenceId, entityId, Macro.OPEN_ASYNC_LOAD_CLIP);
				}
				m_referenceClipTaskHandle = AnimatorControllerManager.GetLoadTaskHandle(blackBoard.controllerHash, value.referenceClipGroup.referenceId);
			}
			m_length = value.length;
			m_isLooping = value.isLooping;
			return;
		}
		if (clipMotion.hasReferenceClipGroup)
		{
			if (clipMotion.referenceClip == null)
			{
				int entityId2 = blackBoard.biologyData.entityId;
				AnimatorControllerManager.LoadImmediatelyClip(blackBoard.controllerHash, clipMotion.referenceClipGroup.referenceId, entityId2, Macro.OPEN_ASYNC_LOAD_CLIP);
			}
			m_referenceClipTaskHandle = AnimatorControllerManager.GetLoadTaskHandle(blackBoard.controllerHash, clipMotion.referenceClipGroup.referenceId);
		}
		m_length = clipMotion.length;
		m_isLooping = clipMotion.isLooping;
	}

	public override void OnEnter()
	{
	}

	public override void OnPrepExit()
	{
	}

	public override void OnExit()
	{
		m_isRunning = false;
		m_weight = 0f;
		m_time = 0.0;
		m_speed = 1f;
		m_currentOverrideTypeId = 0;
		if (m_playableStatus == PlayableStatus.Create)
		{
			m_playableStatus = PlayableStatus.Destroyed;
		}
		else if (m_playableStatus == PlayableStatus.Running)
		{
			m_playableStatus = PlayableStatus.NeedDestroy;
		}
		if (m_referenceClipTaskHandle.isValid)
		{
			m_referenceClipTaskHandle.Release();
		}
	}

	public override void SetTime(double time)
	{
		m_time = time;
		if (isLooping)
		{
			m_normalizedTime = m_time % (double)m_length / (double)m_length;
		}
		else
		{
			m_normalizedTime = AnimatorControllerUtility.Clamp(m_time / (double)m_length, 0.0, 1.0);
		}
		m_isUpdateTime = true;
	}

	public override void SetNormalizeTime(double normalizeTime)
	{
		m_normalizedTime = AnimatorControllerUtility.Clamp(normalizeTime, 0.0, 1.0);
		m_time = (double)m_length * m_normalizedTime;
		m_isUpdateTime = true;
	}

	public override void SetWeight(float weight)
	{
		m_weight = weight;
	}

	public override void SetSpeed(float speed)
	{
		m_speed = speed;
		m_isUpdateSpeed = true;
	}

	public override void StartReady()
	{
		if (m_overrideTypeClipMotionDict.TryGetValue(m_currentOverrideTypeId, out var value))
		{
			if (value.hasReferenceClipGroup)
			{
				if (m_referenceClipReadyTaskHandle.isValid)
				{
					m_referenceClipReadyTaskHandle.Release();
				}
				m_referenceClipReadyTaskHandle = AnimatorControllerManager.LoadClip(blackBoard.controllerHash, value.referenceClipGroup.referenceId);
			}
		}
		else if (clipMotion.hasReferenceClipGroup)
		{
			if (m_referenceClipReadyTaskHandle.isValid)
			{
				m_referenceClipReadyTaskHandle.Release();
			}
			m_referenceClipReadyTaskHandle = AnimatorControllerManager.LoadClip(blackBoard.controllerHash, clipMotion.referenceClipGroup.referenceId);
		}
	}

	public override void StopReady()
	{
		if (m_referenceClipReadyTaskHandle.isValid)
		{
			m_referenceClipReadyTaskHandle.Release();
			m_referenceClipReadyTaskHandle = default;
		}
	}

	public override void ChangeOverrideTypeId(int overrideTypeId)
	{
		m_currentOverrideTypeId = overrideTypeId;
		if (!m_overrideTypeClipMotionDict.TryGetValue(m_currentOverrideTypeId, out var value))
		{
			return;
		}
		if (value.hasReferenceClipGroup)
		{
			if (value.referenceClip == null)
			{
				int entityId = blackBoard.biologyData.entityId;
				AnimatorControllerManager.LoadImmediatelyClip(blackBoard.controllerHash, value.referenceClipGroup.referenceId, entityId, Macro.OPEN_ASYNC_LOAD_CLIP);
			}
			m_referenceClipTaskHandle = AnimatorControllerManager.GetLoadTaskHandle(blackBoard.controllerHash, value.referenceClipGroup.referenceId);
		}
		m_length = value.length;
		m_isLooping = value.isLooping;
	}

	public void UpdatePlayableData()
	{
		if (m_isUpdateTime)
		{
			m_clipPlayable.SetTime(m_time);
		}
		if (m_isUpdateSpeed)
		{
			m_clipPlayable.SetSpeed(m_speed);
		}
	}

	public override Playable GetPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			return m_clipPlayable;
		}
		return m_tempPlayable;
	}

	public override Playable RebuildPlayable(PlayableGraph graph)
	{
		if (m_overrideTypeClipMotionDict.TryGetValue(m_currentOverrideTypeId, out var value))
		{
			AnimationClip clip = value.GetClip();
			if (clip == null || clip.legacy)
			{
				m_clipPlayable = AnimationClipPlayable.Create(graph, null);
			}
			else
			{
				m_clipPlayable = AnimationClipPlayable.Create(graph, clip);
			}
			m_clipPlayable.SetTime(m_time);
			m_playableStatus = PlayableStatus.Running;
			return m_clipPlayable;
		}
		AnimationClip clip2 = clipMotion.GetClip();
		if (clip2 == null || clip2.legacy)
		{
			m_clipPlayable = AnimationClipPlayable.Create(graph, null);
		}
		else
		{
			m_clipPlayable = AnimationClipPlayable.Create(graph, clip2);
		}
		m_clipPlayable.SetTime(m_time);
		m_playableStatus = PlayableStatus.Running;
		return m_clipPlayable;
	}

	public override void UpdatePlayable()
	{
		if (m_isUpdateTime)
		{
			m_clipPlayable.SetTime(m_time);
		}
	}

	public override void DisconnectPlayable()
	{
	}

	public override void DisconnectAllPlayable()
	{
	}

	public override void DestroyAllPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			m_clipPlayable.Destroy();
			m_playableStatus = PlayableStatus.Destroyed;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		if (m_referenceClipTaskHandle.isValid)
		{
			m_referenceClipTaskHandle.Release();
			m_referenceClipTaskHandle = default;
		}
		if (m_referenceClipReadyTaskHandle.isValid)
		{
			m_referenceClipReadyTaskHandle.Release();
			m_referenceClipReadyTaskHandle = default;
		}
		m_playableStatus = PlayableStatus.None;
		m_clipMotion = null;
		blackBoard = null;
		m_overrideTypeClipMotionDict.Clear();
		m_weight = 0f;
		m_speed = 1f;
		m_time = 0.0;
		m_isLooping = false;
		m_isRunning = false;
	}
}
