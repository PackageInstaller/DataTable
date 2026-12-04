using System;

namespace CustomGamePlay;

public struct FOctreeWaypointData : IEquatable<FOctreeWaypointData>
{
	public int Index { get; private set; }

	public FOctreeWaypointData(int inIndex)
	{
		Index = inIndex;
	}

	public bool Equals(FOctreeWaypointData other)
	{
		return Index == other.Index;
	}

	public override bool Equals(object obj)
	{
		if (obj is FOctreeWaypointData other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Index;
	}
}
