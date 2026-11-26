using System;

namespace AzurEngine.Streamix;

public struct StreamixInstanceFilter(int index, int generation = -1) : IEquatable<StreamixInstanceFilter>
{
	public int Index = index;

	public int Generation = generation;

	public bool Matches(int instanceIndex, int instanceGeneration)
	{
		if (Index != instanceIndex)
		{
			return false;
		}
		if (Generation >= 0)
		{
			return Generation == instanceGeneration;
		}
		return true;
	}

	public bool Equals(StreamixInstanceFilter other)
	{
		if (Index == other.Index)
		{
			return Generation == other.Generation;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is StreamixInstanceFilter other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Index, Generation);
	}

	public override string ToString()
	{
		if (Generation >= 0)
		{
			return $"{Index}:{Generation}";
		}
		return Index.ToString();
	}
}
