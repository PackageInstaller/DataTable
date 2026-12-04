using System;
using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
public struct InstancePose : IEquatable<InstancePose>
{
	public float3 Position;

	public quaternion Rotation;

	public float UniformScale;

	public float Scale
	{
		get
		{
			return UniformScale;
		}
		set
		{
			UniformScale = value;
		}
	}

	public InstancePose(float3 position, quaternion rotation, float uniformScale)
	{
		Position = position;
		Rotation = rotation;
		UniformScale = uniformScale;
	}

	public bool Equals(InstancePose other)
	{
		if (math.all(Position == other.Position) && math.all(Rotation.value == other.Rotation.value))
		{
			return UniformScale.Equals(other.UniformScale);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is InstancePose other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Position.GetHashCode() ^ Rotation.GetHashCode() ^ UniformScale.GetHashCode();
	}

	public static bool operator ==(InstancePose left, InstancePose right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(InstancePose left, InstancePose right)
	{
		return !left.Equals(right);
	}
}
