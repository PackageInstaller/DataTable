using System.Runtime.CompilerServices;
using Unity.Mathematics;
using UnityEngine;

namespace NativeTrees;

public struct AABB
{
	public float3 min;

	public float3 max;

	public float3 Center => 0.5f * (min + max);

	public float3 Size => max - min;

	public bool IsValid => math.all(max >= min);

	public AABB(float3 min, float3 max)
	{
		this.min = min;
		this.max = max;
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool Overlaps(in AABB other)
	{
		if (math.all(max >= other.min))
		{
			return math.all(other.max >= min);
		}
		return false;
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool Contains(float3 point)
	{
		if (math.all(point >= min))
		{
			return math.all(point <= max);
		}
		return false;
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool Contains(in AABB other)
	{
		if (math.all(min <= other.min))
		{
			return math.all(max >= other.max);
		}
		return false;
	}

	[MethodImpl((MethodImplOptions)256)]
	public float3 ClosestPoint(float3 point)
	{
		return math.clamp(point, min, max);
	}

	[MethodImpl((MethodImplOptions)256)]
	public float DistanceSquared(float3 point)
	{
		return math.distancesq(point, ClosestPoint(point));
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool IntersectsRay(in Ray ray)
	{
		return IntersectsRay((PrecomputedRay)ray);
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool IntersectsRay(in PrecomputedRay ray)
	{
		float tMin;
		return IntersectsRay(in ray.origin, in ray.invDir, out tMin);
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool IntersectsRay(in PrecomputedRay ray, out float3 point)
	{
		if (IntersectsRay(in ray.origin, in ray.invDir, out var tMin))
		{
			point = ray.origin + ray.dir * tMin;
			return true;
		}
		point = default;
		return false;
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool IntersectsRay(in PrecomputedRay ray, out float tMin)
	{
		return IntersectsRay(in ray.origin, in ray.invDir, out tMin);
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool IntersectsRay(in float3 rayPos, in float3 rayInvDir, out float tMin)
	{
		float3 x = (min - rayPos) * rayInvDir;
		float3 y = (max - rayPos) * rayInvDir;
		float3 x2 = math.min(x, y);
		float3 x3 = math.max(x, y);
		tMin = math.max(0f, math.cmax(x2));
		return math.cmin(x3) >= tMin;
	}

	public static explicit operator Bounds(AABB aabb)
	{
		return new Bounds(aabb.Center, aabb.Size);
	}

	public static implicit operator AABB(Bounds bounds)
	{
		return new AABB(bounds.min, bounds.max);
	}
}
