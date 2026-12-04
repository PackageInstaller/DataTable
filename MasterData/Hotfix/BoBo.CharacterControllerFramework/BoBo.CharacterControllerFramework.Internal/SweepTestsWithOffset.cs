using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class SweepTestsWithOffset
{
	public struct SweepResult
	{
		public float safeDistance;

		public bool hasHit;

		public RaycastHit hit;

		public bool startedWithOverlap;
	}

	public static void SweepTestCapsule(Vector3 lowerCenter, Vector3 upperCenter, float radius, Vector3 direction, float maxDistance, float offset, LayerMask collisionMask, Collider colliderToIgnore, out SweepResult result)
	{
		result = default;
		if (GeometryCasts.CapsuleCast(lowerCenter, upperCenter, radius, direction, maxDistance + offset, collisionMask, colliderToIgnore, out result.hit, out result.startedWithOverlap))
		{
			result.hasHit = true;
			result.safeDistance = Mathf.Clamp(result.hit.distance - offset, 0f, maxDistance);
		}
		else
		{
			result.hasHit = false;
			result.safeDistance = maxDistance;
		}
	}

	public static void SweepTestSphere(Vector3 center, float radius, Vector3 direction, float maxDistance, float offset, LayerMask collisionMask, Collider colliderToIgnore, out SweepResult result)
	{
		result = default;
		if (GeometryCasts.SphereCast(center, radius, direction, maxDistance + offset, collisionMask, colliderToIgnore, out result.hit, out result.startedWithOverlap))
		{
			result.hasHit = true;
			result.safeDistance = Mathf.Clamp(result.hit.distance - offset, 0f, maxDistance);
		}
		else
		{
			result.hasHit = false;
			result.safeDistance = maxDistance;
		}
	}
}
