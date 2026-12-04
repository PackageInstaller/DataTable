using System;
using UnityEngine;

namespace CSnap.Core;

public struct FNavMeshEdge : IComparable<FNavMeshEdge>, IEquatable<FNavMeshEdge>
{
	public Vector3 Item1;

	public Vector3 Item2;

	public bool IsShared;

	public static bool operator ==(FNavMeshEdge self, FNavMeshEdge other)
	{
		if (!(self.Item1 == other.Item1) || !(self.Item2 == other.Item2))
		{
			if (self.Item2 == other.Item1)
			{
				return self.Item1 == other.Item2;
			}
			return false;
		}
		return true;
	}

	public static bool operator !=(FNavMeshEdge self, FNavMeshEdge other)
	{
		return !(self == other);
	}

	public int CompareTo(FNavMeshEdge obj)
	{
		if (obj == this)
		{
			return 1;
		}
		return -1;
	}

	public bool Equals(FNavMeshEdge other)
	{
		if (Item1.Equals(other.Item1))
		{
			return Item2.Equals(other.Item2);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is FNavMeshEdge other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Item1, Item2);
	}
}
