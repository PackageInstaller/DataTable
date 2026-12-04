using System;
using UnityEngine;

[Serializable]
public class NavLinkEdge : IEquatable<NavLinkEdge>
{
	public Vector3 start;

	public Vector3 end;

	public Vector3 startUp;

	public Vector3 endUp;

	public float length;

	public Quaternion facingNormal;

	public bool facingNormalCalculated;

	public NavLinkEdge(Vector3 startPoint, Vector3 endPoint)
	{
		start = startPoint;
		end = endPoint;
	}

	public bool Equals(NavLinkEdge other)
	{
		if (start.Equals(other.start))
		{
			return end.Equals(other.end);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is NavLinkEdge other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(start, end);
	}
}
