using System;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
public struct InstanceAnimationState : IEquatable<InstanceAnimationState>
{
	public int StateId;

	public float NormalizedTime;

	public float Speed;

	public uint Flags;

	public int AnimationIndex
	{
		get
		{
			return StateId;
		}
		set
		{
			StateId = value;
		}
	}

	public InstanceAnimationState(int stateId, float normalizedTime, float speed = 1f, uint flags = 0u)
	{
		StateId = stateId;
		NormalizedTime = normalizedTime;
		Speed = speed;
		Flags = flags;
	}

	public bool Equals(InstanceAnimationState other)
	{
		if (StateId == other.StateId && NormalizedTime.Equals(other.NormalizedTime) && Speed.Equals(other.Speed))
		{
			return Flags == other.Flags;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is InstanceAnimationState other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((((StateId * 397) ^ NormalizedTime.GetHashCode()) * 397) ^ Speed.GetHashCode()) * 397) ^ (int)Flags;
	}

	public static bool operator ==(InstanceAnimationState left, InstanceAnimationState right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(InstanceAnimationState left, InstanceAnimationState right)
	{
		return !left.Equals(right);
	}
}
