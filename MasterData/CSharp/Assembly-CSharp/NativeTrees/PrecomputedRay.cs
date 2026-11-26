using Unity.Mathematics;
using UnityEngine;

namespace NativeTrees;

public readonly struct PrecomputedRay
{
	public readonly float3 origin;

	public readonly float3 dir;

	public readonly float3 invDir;

	public PrecomputedRay(Ray ray)
	{
		origin = ray.origin;
		dir = ray.direction;
		invDir = 1f / dir;
	}

	public PrecomputedRay(PrecomputedRay source, float3 newOrigin)
	{
		dir = source.dir;
		invDir = source.invDir;
		origin = newOrigin;
	}

	public static explicit operator PrecomputedRay(Ray ray)
	{
		return new PrecomputedRay(ray);
	}

	public static explicit operator Ray(PrecomputedRay ray)
	{
		return new Ray(ray.origin, ray.dir);
	}
}
