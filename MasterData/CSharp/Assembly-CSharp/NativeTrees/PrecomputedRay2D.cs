using Unity.Mathematics;
using UnityEngine;

namespace NativeTrees;

public readonly struct PrecomputedRay2D
{
	public readonly float2 origin;

	public readonly float2 dir;

	public readonly float2 invDir;

	public PrecomputedRay2D(Ray2D ray)
	{
		origin = ray.origin;
		dir = ray.direction;
		invDir = 1f / dir;
	}

	public PrecomputedRay2D(PrecomputedRay2D source, float2 newOrigin)
	{
		dir = source.dir;
		invDir = source.invDir;
		origin = newOrigin;
	}

	public static explicit operator PrecomputedRay2D(Ray2D ray)
	{
		return new PrecomputedRay2D(ray);
	}

	public static explicit operator Ray2D(PrecomputedRay2D ray)
	{
		return new Ray2D(ray.origin, ray.dir);
	}
}
