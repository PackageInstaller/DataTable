using System;

namespace AzurEngine.Streamix.Core;

public readonly struct InstanceHandle(int index, int proxyIndex, int generation) : IEquatable<InstanceHandle>
{
	public readonly int Index = index;

	public readonly int ProxyIndex = proxyIndex;

	public readonly int Generation = generation;

	public static readonly InstanceHandle Invalid = new InstanceHandle(-1, -1, 0);

	public bool IsValid => Index >= 0;

	public bool Equals(InstanceHandle other)
	{
		if (Index == other.Index && ProxyIndex == other.ProxyIndex)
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

	public static bool operator ==(InstanceHandle a, InstanceHandle b)
	{
		return a.Equals(b);
	}

	public static bool operator !=(InstanceHandle a, InstanceHandle b)
	{
		return !a.Equals(b);
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Index, ProxyIndex, Generation);
	}
}
