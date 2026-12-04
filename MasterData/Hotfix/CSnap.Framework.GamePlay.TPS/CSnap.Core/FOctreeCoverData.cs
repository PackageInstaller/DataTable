using System;
using UnityEngine;

namespace CSnap.Core;

public struct FOctreeCoverData : IEquatable<FOctreeCoverData>, IComparable<FOctreeCoverData>
{
	public bool IsTaken { get; private set; }

	public Vector3 Location { get; private set; }

	public int Index { get; private set; }

	public FOctreeCoverData(int index = -1)
	{
		IsTaken = false;
		Location = Vector3.positiveInfinity;
		Index = index;
	}

	public FOctreeCoverData(int index, Vector3 location, bool isTaken = false)
	{
		IsTaken = isTaken;
		Location = location;
		Index = index;
	}

	public bool Take()
	{
		if (IsTaken)
		{
			return false;
		}
		IsTaken = true;
		return true;
	}

	public void Release()
	{
		IsTaken = false;
	}

	public bool IsValid()
	{
		return Index >= 0;
	}

	public void MarkInvalid()
	{
		Index = -1;
	}

	public int CompareTo(FOctreeCoverData other)
	{
		return Index.CompareTo(other.Index) * -1;
	}

	public bool Equals(FOctreeCoverData other)
	{
		if (Location.Equals(other.Location))
		{
			return Index == other.Index;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is FOctreeCoverData other)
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
