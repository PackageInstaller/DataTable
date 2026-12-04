using System;

namespace IQIGame.Onigao.GamePlay;

public readonly struct HomeLandWallRouteNodeId(int entityId, byte routeGroup) : IEquatable<HomeLandWallRouteNodeId>, IComparable<HomeLandWallRouteNodeId>
{
	public readonly int EntityId = entityId;

	public readonly byte RouteGroup = routeGroup;

	public int CompareTo(HomeLandWallRouteNodeId other)
	{
		int entityId = EntityId;
		int num = entityId.CompareTo(other.EntityId);
		if (num == 0)
		{
			byte routeGroup = RouteGroup;
			return routeGroup.CompareTo(other.RouteGroup);
		}
		return num;
	}

	public bool Equals(HomeLandWallRouteNodeId other)
	{
		if (EntityId == other.EntityId)
		{
			return RouteGroup == other.RouteGroup;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is HomeLandWallRouteNodeId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (EntityId * 397) ^ RouteGroup;
	}

	public override string ToString()
	{
		return $"{EntityId}#{RouteGroup}";
	}
}
