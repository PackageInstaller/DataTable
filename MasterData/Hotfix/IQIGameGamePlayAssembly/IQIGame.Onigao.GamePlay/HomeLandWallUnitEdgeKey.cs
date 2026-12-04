using System;

namespace IQIGame.Onigao.GamePlay;

public readonly struct HomeLandWallUnitEdgeKey(int floor, int x2, int y2, HomeLandWallEdgeAxis axis) : IEquatable<HomeLandWallUnitEdgeKey>
{
	public readonly int Floor = floor;

	public readonly int X2 = x2;

	public readonly int Y2 = y2;

	public readonly HomeLandWallEdgeAxis Axis = axis;

	public bool Equals(HomeLandWallUnitEdgeKey other)
	{
		if (Floor == other.Floor && X2 == other.X2 && Y2 == other.Y2)
		{
			return Axis == other.Axis;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is HomeLandWallUnitEdgeKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((((Floor * 397) ^ X2) * 397) ^ Y2) * 397) ^ (int)Axis;
	}
}
