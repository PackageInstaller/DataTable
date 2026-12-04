using System;

namespace IQIGame.Onigao.GamePlay;

public readonly struct HomeLandWallSpanId(int entityId, byte surfaceIndex) : IEquatable<HomeLandWallSpanId>, IComparable<HomeLandWallSpanId>
{
	public readonly int EntityId = entityId;

	public readonly byte SurfaceIndex = surfaceIndex;

	public int CompareTo(HomeLandWallSpanId other)
	{
		int entityId = EntityId;
		int num = entityId.CompareTo(other.EntityId);
		if (num == 0)
		{
			byte surfaceIndex = SurfaceIndex;
			return surfaceIndex.CompareTo(other.SurfaceIndex);
		}
		return num;
	}

	public bool Equals(HomeLandWallSpanId other)
	{
		if (EntityId == other.EntityId)
		{
			return SurfaceIndex == other.SurfaceIndex;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is HomeLandWallSpanId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (EntityId * 397) ^ SurfaceIndex;
	}

	public override string ToString()
	{
		return $"{EntityId}@{SurfaceIndex}";
	}
}
