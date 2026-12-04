using System;

namespace IQIGame.Extension;

public struct VegetationGridKey(int row, int col) : IEquatable<VegetationGridKey>
{
	public int Row = row;

	public int Col = col;

	public bool Equals(VegetationGridKey other)
	{
		if (Row == other.Row)
		{
			return Col == other.Col;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is VegetationGridKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (Row * 397) ^ Col;
	}

	public override string ToString()
	{
		return $"({Row}, {Col})";
	}
}
