using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class SweepTestsWithPadding
{
	public struct SweepResult
	{
		public float safeDistance;

		public bool hasHit;

		public RaycastHit hit;

		public bool startedWithOverlap;
	}

	private const float extraDistanceOverPadding = 5f;

	public static void SweepTestCapsule(Vector3 lowerCenter, Vector3 upperCenter, float radius, Vector3 direction, float maxDistance, float padding, LayerMask collisionMask, Collider colliderToIgnore, out SweepResult result)
	{
		result = default;
		float num = 5f * padding;
		if (GeometryCasts.CapsuleCast(lowerCenter, upperCenter, radius, direction, maxDistance + num, collisionMask, colliderToIgnore, out result.hit, out result.startedWithOverlap))
		{
			float num2 = Math.Dot(direction, result.hit.normal);
			if (num2 >= 0f)
			{
				result.safeDistance = result.hit.distance - num;
			}
			else
			{
				result.safeDistance = result.hit.distance - Mathf.Min((0f - padding) / num2, num);
			}
			if (result.safeDistance > maxDistance)
			{
				result.safeDistance = maxDistance;
				result.hasHit = false;
				return;
			}
			if (result.safeDistance < 0f)
			{
				result.safeDistance = 0f;
			}
			result.hasHit = true;
		}
		else
		{
			result.safeDistance = maxDistance;
			result.hasHit = false;
		}
	}

	public static void SweepTestSphere(Vector3 center, float radius, Vector3 direction, float maxDistance, float padding, LayerMask collisionMask, Collider colliderToIgnore, out SweepResult result)
	{
		result = default;
		float num = 5f * padding;
		if (GeometryCasts.SphereCast(center, radius, direction, maxDistance + num, collisionMask, colliderToIgnore, out result.hit, out result.startedWithOverlap))
		{
			float num2 = Math.Dot(direction, result.hit.normal);
			if (num2 >= 0f)
			{
				result.safeDistance = result.hit.distance - num;
			}
			else
			{
				result.safeDistance = result.hit.distance - Mathf.Min((0f - padding) / num2, num);
			}
			if (result.safeDistance > maxDistance)
			{
				result.safeDistance = maxDistance;
				result.hasHit = false;
				return;
			}
			if (result.safeDistance < 0f)
			{
				result.safeDistance = 0f;
			}
			result.hasHit = true;
		}
		else
		{
			result.safeDistance = maxDistance;
			result.hasHit = false;
		}
	}
}
