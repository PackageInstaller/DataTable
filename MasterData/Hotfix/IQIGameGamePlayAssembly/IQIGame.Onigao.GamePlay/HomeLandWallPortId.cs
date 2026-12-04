using System;

namespace IQIGame.Onigao.GamePlay;

public readonly struct HomeLandWallPortId(int entityId, byte portIndex) : IEquatable<HomeLandWallPortId>, IComparable<HomeLandWallPortId>
{
	public readonly int EntityId = entityId;

	public readonly byte PortIndex = portIndex;

	public int CompareTo(HomeLandWallPortId other)
	{
		int entityId = EntityId;
		int num = entityId.CompareTo(other.EntityId);
		if (num == 0)
		{
			byte portIndex = PortIndex;
			return portIndex.CompareTo(other.PortIndex);
		}
		return num;
	}

	public bool Equals(HomeLandWallPortId other)
	{
		if (EntityId == other.EntityId)
		{
			return PortIndex == other.PortIndex;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is HomeLandWallPortId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (EntityId * 397) ^ PortIndex;
	}

	public override string ToString()
	{
		return $"{EntityId}:{PortIndex}";
	}
}
