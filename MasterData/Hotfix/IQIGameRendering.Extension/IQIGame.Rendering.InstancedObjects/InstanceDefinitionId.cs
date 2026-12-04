using System;

namespace IQIGame.Rendering.InstancedObjects;

[Serializable]
public readonly struct InstanceDefinitionId(int value) : IEquatable<InstanceDefinitionId>
{
	public readonly int Value = value;

	public bool Equals(InstanceDefinitionId other)
	{
		return Value == other.Value;
	}

	public override bool Equals(object obj)
	{
		if (obj is InstanceDefinitionId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value;
	}

	public override string ToString()
	{
		int value = Value;
		return value.ToString();
	}

	public static bool operator ==(InstanceDefinitionId left, InstanceDefinitionId right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(InstanceDefinitionId left, InstanceDefinitionId right)
	{
		return !left.Equals(right);
	}

	public static implicit operator int(InstanceDefinitionId value)
	{
		return value.Value;
	}

	public static explicit operator InstanceDefinitionId(int value)
	{
		return new InstanceDefinitionId(value);
	}
}
