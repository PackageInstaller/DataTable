using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

internal readonly struct HomeLandWallPortLocationKey(int floor, Vector2Int position2) : IEquatable<HomeLandWallPortLocationKey>
{
	public readonly int Floor = floor;

	public readonly int X2 = position2.x;

	public readonly int Y2 = position2.y;

	public bool Equals(HomeLandWallPortLocationKey other)
	{
		if (Floor == other.Floor && X2 == other.X2)
		{
			return Y2 == other.Y2;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is HomeLandWallPortLocationKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (((Floor * 397) ^ X2) * 397) ^ Y2;
	}
}
