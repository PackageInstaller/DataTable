using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct VirtualTriggerParam : IEquatable<VirtualTriggerParam>
{
	public EColliderType colliderType;

	public float radius;

	public float height;

	public Vector3 center;

	public Vector3 size;

	public bool Equals(VirtualTriggerParam other)
	{
		if (colliderType == other.colliderType && radius.Equals(other.radius) && height.Equals(other.height) && center.Equals(other.center))
		{
			return size.Equals(other.size);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is VirtualTriggerParam other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine((int)colliderType, radius, height, center, size);
	}
}
