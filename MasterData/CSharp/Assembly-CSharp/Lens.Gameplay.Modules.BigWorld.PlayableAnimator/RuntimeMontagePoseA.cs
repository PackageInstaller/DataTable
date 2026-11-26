using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeMontagePoseA : RuntimeMontagePose
{
	private static Stack<RuntimeMontagePoseA> _idle = new Stack<RuntimeMontagePoseA>();

	public RuntimeStatePlayable stateA { get; protected set; }

	public RuntimeStatePlayable stateB { get; protected set; }

	public override bool ContainState(RuntimeStatePlayable state)
	{
		if (stateA != state)
		{
			return stateB == state;
		}
		return true;
	}

	public override void SetWeight(float weight)
	{
		stateA.SetWeight(weight * base.weight);
		stateB.SetWeight(weight * (1f - base.weight));
	}

	public override void OnExit()
	{
		stateB?.OnExit(0f);
		stateA?.OnExit(0f);
		Back(this);
	}

	public override Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (stateA != null)
		{
			zero += stateA.GetCurrentDeltaPosition(deltaTime, needIdentity);
		}
		if (stateB != null)
		{
			zero += stateB.GetCurrentDeltaPosition(deltaTime, needIdentity);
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
		if (stateB != null)
		{
			zero += stateB.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity);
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
		if (stateB != null)
		{
			zero += stateB.GetDeltaPosition(time, deltaTime, needIdentity);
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
		if (stateB != null)
		{
			zero += stateB.GetCurrentDeltaVelocity(deltaTime, needIdentity);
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
		if (stateB != null)
		{
			zero += stateB.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity);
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
		if (stateB != null)
		{
			identity *= stateB.GetCurrentDeltaRotation(deltaTime);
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
		if (stateB != null)
		{
			identity *= stateB.GetCurrentDeltaRotation(offsetTime, deltaTime);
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
			if (stateB != null && stateB.weight > 0.5f)
			{
				num = stateB.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed);
			}
		}
		else
		{
			if (stateA != null && stateA.weight >= 0.5f)
			{
				num += stateA.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed);
			}
			if (stateB != null && stateB.weight > 0.5f)
			{
				num += stateB.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed);
			}
		}
		return num;
	}

	public override string DataStr()
	{
		return "{'PoseA':{'stateA':" + ((stateA == null) ? "'Null'" : stateA.DataStr()) + ",'stateB':" + ((stateB == null) ? "'Null'" : stateB.DataStr()) + "}}";
	}

	public static void Back(RuntimeMontagePoseA pose)
	{
		if (pose != null)
		{
			pose.weight = 0f;
			pose.stateA = null;
			pose.stateB = null;
			_idle.Push(pose);
		}
	}

	public static RuntimeMontagePoseA Get(RuntimeStatePlayable stateA, RuntimeStatePlayable stateB)
	{
		RuntimeMontagePoseA runtimeMontagePoseA = ((_idle.Count > 0) ? _idle.Pop() : new RuntimeMontagePoseA());
		runtimeMontagePoseA.weight = stateA.weight;
		runtimeMontagePoseA.stateA = stateA;
		runtimeMontagePoseA.stateB = stateB;
		return runtimeMontagePoseA;
	}
}
