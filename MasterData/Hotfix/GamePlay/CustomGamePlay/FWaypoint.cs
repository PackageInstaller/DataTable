using System;
using CSnap.Math;

namespace CustomGamePlay;

public struct FWaypoint : IEquatable<FWaypoint>
{
	public EWaypointType WaypointType;

	public float3 Location;

	public string TakeOwnerName;

	public bool Taken { get; private set; }

	public int Index { get; private set; }

	public FWaypoint(EWaypointType type, float3 location, int inIndex)
	{
		WaypointType = type;
		Location = location;
		Index = inIndex;
		TakeOwnerName = string.Empty;
		Taken = false;
	}

	public void Update()
	{
	}

	public bool Take()
	{
		if (Taken)
		{
			return false;
		}
		Taken = true;
		return true;
	}

	public void Release()
	{
		Taken = false;
		TakeOwnerName = string.Empty;
	}

	public bool Equals(FWaypoint other)
	{
		if (Location.Equals(other.Location))
		{
			return Index == other.Index;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is FWaypoint other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Location, Index);
	}
}
