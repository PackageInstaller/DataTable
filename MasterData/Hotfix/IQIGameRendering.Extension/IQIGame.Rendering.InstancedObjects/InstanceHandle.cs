using System;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
public readonly struct InstanceHandle : IEquatable<InstanceHandle>
{
	public static readonly InstanceHandle Invalid = new InstanceHandle(-1, 0);

	public readonly int Index;

	public readonly int Generation;

	public bool IsValid
	{
		get
		{
			if (Index >= 0)
			{
				return Generation > 0;
			}
			return false;
		}
	}

	public InstanceHandle(int index, int generation)
	{
		Index = index;
		Generation = generation;
	}

	public bool Equals(InstanceHandle other)
	{
		if (Index == other.Index)
		{
			return Generation == other.Generation;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is InstanceHandle other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (Index * 397) ^ Generation;
	}

	public override string ToString()
	{
		if (!IsValid)
		{
			return "Invalid";
		}
		return $"{Index}:{Generation}";
	}

	public static bool operator ==(InstanceHandle left, InstanceHandle right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(InstanceHandle left, InstanceHandle right)
	{
		return !left.Equals(right);
	}
}
