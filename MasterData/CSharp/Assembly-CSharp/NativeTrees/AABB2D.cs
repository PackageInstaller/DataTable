using System.Runtime.CompilerServices;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace NativeTrees;

public struct AABB2D
{
	public readonly float2 min;

	public readonly float2 max;

	private float m_Y;

	public float Radius;

	public float range;

	public float2 Center => 0.5f * (min + max);

	public float2 Size => max - min;

	public bool IsValid => math.all(max >= min);

	public Vector3 Pos => new Vector3(Center.x, m_Y, Center.y);

	public AABB2D(float2 min, float2 max)
	{
		this.min = min;
		this.max = max;
		m_Y = 0f;
		float2 float5 = max - min;
		Radius = 0f;
		range = ((float5.x >= float5.y) ? float5.x : float5.y);
	}

	public AABB2D(Vector3 min, Vector3 max, float y)
	{
		this.min = min.ToVector2XZ();
		this.max = max.ToVector2XZ();
		m_Y = y;
		Vector3 vector = max - min;
		Radius = 0f;
		range = ((vector.x >= vector.y) ? vector.x : vector.y);
	}

	public AABB2D(Vector3 pos, float range, float radius = 0f)
	{
		min = pos.ToVector2XZ(0f - range);
		max = pos.ToVector2XZ(range);
		m_Y = pos.y;
		Radius = radius;
		this.range = range;
	}

	[MethodImpl((MethodImplOptions)256)]
	public readonly bool Overlaps(in AABB2D other)
	{
		if (math.all(max >= other.min))
		{
			return math.all(other.max >= min);
		}
		return false;
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool Contains(in AABB2D other)
	{
		if (math.all(min <= other.min))
		{
			return math.all(max >= other.max);
		}
		return false;
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool Contains(float2 point)
	{
		if (math.all(point >= min))
		{
			return math.all(point <= max);
		}
		return false;
	}

	[MethodImpl((MethodImplOptions)256)]
	public float2 ClosestPoint(float2 point)
	{
		return math.clamp(point, min, max);
	}

	[MethodImpl((MethodImplOptions)256)]
	public float DistanceSquared(float2 point)
	{
		return math.distancesq(point, ClosestPoint(point));
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool ContainsPoint(in float2 point)
	{
		if (math.all(point >= min))
		{
			return math.all(point <= max);
		}
		return false;
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool IntersectsRay(in Ray2D ray)
	{
		return IntersectsRay((PrecomputedRay2D)ray);
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool IntersectsRay(in PrecomputedRay2D ray)
	{
		float tMin;
		return IntersectsRay(in ray.origin, in ray.invDir, out tMin);
	}

	[MethodImpl((MethodImplOptions)256)]
	public bool IntersectsRay(in PrecomputedRay2D ray, out float2 point)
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
	public bool IntersectsRay(in float2 rayPos, in float2 rayInvDir, out float tMin)
	{
		float2 x = (min - rayPos) * rayInvDir;
		float2 y = (max - rayPos) * rayInvDir;
		float2 x2 = math.min(x, y);
		float2 x3 = math.max(x, y);
		tMin = math.max(0f, math.cmax(x2));
		return math.cmin(x3) >= tMin;
	}
}
