using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeMontagePoseB : RuntimeMontagePose
{
	private static Stack<RuntimeMontagePoseB> _idle = new Stack<RuntimeMontagePoseB>();

	public RuntimeStatePlayable stateA { get; protected set; }

	public RuntimeMontagePose poseB { get; protected set; }

	public override bool ContainState(RuntimeStatePlayable state)
	{
		if (stateA != state)
		{
			return poseB.ContainState(state);
		}
		return true;
	}

	public override void SetWeight(float weight)
	{
		stateA.SetWeight(weight * base.weight);
		poseB.SetWeight(weight * (1f - base.weight));
	}

	public override void OnExit()
	{
		poseB.OnExit();
		stateA.OnExit(0f);
		Back(this);
	}

	public override Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (stateA != null)
		{
			zero += stateA.GetCurrentDeltaPosition(deltaTime, needIdentity);
		}
		if (poseB != null)
		{
			zero += poseB.GetCurrentDeltaPosition(deltaTime, needIdentity);
		}
		return zero;
	}

	public override Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (stateA != null)
		{
			zero += stateA.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity);
		}
		if (poseB != null)
		{
			zero += poseB.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity);
		}
		return zero;
	}

	public override Vector3 GetDeltaPosition(float time, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (stateA != null)
		{
			zero += stateA.GetDeltaPosition(time, deltaTime, needIdentity);
		}
		if (poseB != null)
		{
			zero += poseB.GetDeltaPosition(time, deltaTime, needIdentity);
		}
		return zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (stateA != null)
		{
			zero += stateA.GetCurrentDeltaVelocity(deltaTime, needIdentity);
		}
		if (poseB != null)
		{
			zero += poseB.GetCurrentDeltaVelocity(deltaTime, needIdentity);
		}
		return zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (stateA != null)
		{
			zero += stateA.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity);
		}
		if (poseB != null)
		{
			zero += poseB.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity);
		}
		return zero;
	}

	public override Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		Quaternion identity = Quaternion.identity;
		if (stateA != null)
		{
			identity *= stateA.GetCurrentDeltaRotation(deltaTime);
		}
		if (poseB != null)
		{
			identity *= poseB.GetCurrentDeltaRotation(deltaTime);
		}
		return identity;
	}

	public override Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		Quaternion identity = Quaternion.identity;
		if (stateA != null)
		{
			identity *= stateA.GetCurrentDeltaRotation(offsetTime, deltaTime);
		}
		if (poseB != null)
		{
			identity *= poseB.GetCurrentDeltaRotation(offsetTime, deltaTime);
		}
		return identity;
	}

	public override float GetRootMotionAverageSpeed(bool ignoreWeight, bool ignoreAniSpeed)
	{
		float num = 0f;
		if (ignoreWeight)
		{
			if (stateA != null && stateA.weight >= 0.5f)
			{
				num = stateA.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed);
			}
			if (poseB != null && poseB.weight >= 0.5f)
			{
				num = poseB.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed);
			}
		}
		else
		{
			if (stateA != null && stateA.weight >= 0.5f)
			{
				num += stateA.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed);
			}
			if (poseB != null && poseB.weight >= 0.5f)
			{
				num += poseB.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed);
			}
		}
		return num;
	}

	public override string DataStr()
	{
		return "{'PoseB':{'stateA':" + ((stateA == null) ? "'Null'" : stateA?.DataStr()) + ",'poseB':" + ((poseB == null) ? "'Null'" : poseB?.DataStr()) + "}}";
	}

	public static void Back(RuntimeMontagePoseB pose)
	{
		if (pose != null)
		{
			pose.weight = 0f;
			pose.stateA = null;
			pose.poseB = null;
			_idle.Push(pose);
		}
	}

	public static RuntimeMontagePoseB Get(RuntimeStatePlayable stateA, RuntimeMontagePose poseB)
	{
		RuntimeMontagePoseB runtimeMontagePoseB = ((_idle.Count > 0) ? _idle.Pop() : new RuntimeMontagePoseB());
		runtimeMontagePoseB.weight = stateA.weight;
		runtimeMontagePoseB.stateA = stateA;
		runtimeMontagePoseB.poseB = poseB;
		return runtimeMontagePoseB;
	}
}
