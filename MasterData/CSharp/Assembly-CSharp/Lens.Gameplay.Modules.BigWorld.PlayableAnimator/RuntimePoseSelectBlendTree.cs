using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Framework;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimePoseSelectBlendTree : RuntimeBlendTree
{
	private static ProfilerMarker pmSetAllWeightPose = new ProfilerMarker("RuntimePoseSelectBlendTree.SetAllWeight");

	private int m_poseIndex;

	public int poseIndex => m_poseIndex;

	public new static RuntimePoseSelectBlendTree New(Motion motion, RuntimeAnimatorController controller)
	{
		RuntimePoseSelectBlendTree runtimePoseSelectBlendTree = ClassManager.Get<RuntimePoseSelectBlendTree>();
		runtimePoseSelectBlendTree.Initialize(motion, controller);
		return runtimePoseSelectBlendTree;
	}

	public void SetPoseIndex(int index)
	{
		int childMotionCount = ChildMotionCount;
		if (childMotionCount > 0)
		{
			int num = Mathf.Clamp(index, 0, childMotionCount - 1);
			if (num != m_poseIndex)
			{
				m_poseIndex = num;
				m_isWeightChange = true;
				SetAllWeight();
			}
		}
	}

	public void SetPose(string clipName)
	{
		for (int i = 0; i < ChildMotionCount; i++)
		{
			RuntimeMotion child = GetChild(i);
			if (child != null && child.GetMatchClipNames().Contains(clipName))
			{
				SetPoseIndex(i);
				break;
			}
		}
	}

	protected override void RegisterParameterListeners()
	{
	}

	protected override void SetAllWeight()
	{
		using (new ProfilerScope(pmSetAllWeightPose))
		{
			for (int i = 0; i < ChildMotionCount; i++)
			{
				GetChild(i)?.SetWeight((i == m_poseIndex) ? 1f : 0f);
			}
			UpdateLength();
		}
	}

	public override Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		RuntimeMotion child = GetChild(m_poseIndex);
		if (child == null)
		{
			return Vector3.zero;
		}
		return child.GetCurrentDeltaPosition(deltaTime, needIdentity) * weight;
	}

	public override Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		RuntimeMotion child = GetChild(m_poseIndex);
		if (child == null)
		{
			return Vector3.zero;
		}
		return child.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity) * weight;
	}

	public override Vector3 GetDeltaPosition(float currentTime, float deltaTime, bool needIdentity)
	{
		RuntimeMotion child = GetChild(m_poseIndex);
		if (child == null)
		{
			return Vector3.zero;
		}
		return child.GetDeltaPosition(currentTime, deltaTime, needIdentity) * weight;
	}

	public override Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		RuntimeMotion child = GetChild(m_poseIndex);
		if (child == null)
		{
			return Vector3.zero;
		}
		return child.GetCurrentDeltaVelocity(deltaTime, needIdentity) * weight;
	}

	public override Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		RuntimeMotion child = GetChild(m_poseIndex);
		if (child == null)
		{
			return Vector3.zero;
		}
		return child.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity) * weight;
	}

	public override Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		return GetChild(m_poseIndex)?.GetCurrentDeltaRotation(deltaTime) ?? Quaternion.identity;
	}

	public override Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		return GetChild(m_poseIndex)?.GetCurrentDeltaRotation(offsetTime, deltaTime) ?? Quaternion.identity;
	}

	public override float GetRootMotionAverageSpeed(bool ignoreWeight)
	{
		RuntimeMotion child = GetChild(m_poseIndex);
		if (child == null)
		{
			return 0f;
		}
		return child.GetRootMotionAverageSpeed(ignoreWeight) * (ignoreWeight ? 1f : weight);
	}

	public override void SetTime(double time)
	{
		GetChild(m_poseIndex)?.SetTime(time);
		m_time = time;
		if (isLooping)
		{
			m_normalizedTime = ((length > 0f) ? (time % (double)length / (double)length) : 0.0);
		}
		else
		{
			m_normalizedTime = ((length > 0f) ? ((float)AnimatorControllerUtility.Clamp(time / (double)length, 0.0, 1.0)) : 0f);
		}
	}

	public override void SetNormalizeTime(double normalizedTime)
	{
		m_normalizedTime = (float)AnimatorControllerUtility.Clamp(normalizedTime, 0.0, 1.0);
		m_time = (double)length * m_normalizedTime;
		GetChild(m_poseIndex)?.SetNormalizeTime(m_normalizedTime);
	}

	public override List<string> GetMatchClipNames()
	{
		RuntimeMotion.s_matchClipNamesList.Clear();
		for (int i = 0; i < ChildMotionCount; i++)
		{
			RuntimeMotion child = GetChild(i);
			if (child != null)
			{
				RuntimeMotion.s_matchClipNamesList.AddRange(child.GetMatchClipNames());
			}
		}
		return RuntimeMotion.s_matchClipNamesList;
	}
}
