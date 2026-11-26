using System;

namespace AzurEngine.Streamix.Archetype;

public readonly struct ShaderOverrideHandle(int index, int generation) : IEquatable<ShaderOverrideHandle>
{
	public readonly int Index = index;

	public readonly int Generation = generation;

	public static readonly ShaderOverrideHandle Invalid = new ShaderOverrideHandle(-1, 0);

	public bool IsValid => Index >= 0;

	public bool Equals(ShaderOverrideHandle other)
	{
		if (Index == other.Index)
		{
			return Generation == other.Generation;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is ShaderOverrideHandle other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Index, Generation);
	}

	public static bool operator ==(ShaderOverrideHandle a, ShaderOverrideHandle b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(ShaderOverrideHandle a, ShaderOverrideHandle b)
	{
		return !a.Equals(b);
	}

	public override string ToString()
	{
		if (!IsValid)
		{
			return "Set (Invalid)";
		}
		return $"Set ({Index}, Gen={Generation})";
	}
}
