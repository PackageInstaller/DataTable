using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class GeometryCasts
{
	private const int maxHitCount = 20;

	private static readonly RaycastHit[] hits = new RaycastHit[20];

	public static bool RayCast(Vector3 origin, Vector3 direction, float maxDistance, LayerMask collisionMask, Collider colliderToIgnore, out RaycastHit hit)
	{
		bool foundZeroDistanceHit;
		return TryGetCloserHit(Physics.RaycastNonAlloc(origin, direction, hits, maxDistance, collisionMask, QueryTriggerInteraction.Ignore), colliderToIgnore, out hit, out foundZeroDistanceHit);
	}

	public static bool RayCast(Vector3 origin, Vector3 direction, float maxDistance, LayerMask collisionMask, Collider colliderToIgnore, out RaycastHit hit, out bool hasInitialOverlap)
	{
		return TryGetCloserHit(Physics.RaycastNonAlloc(origin, direction, hits, maxDistance, collisionMask, QueryTriggerInteraction.Ignore), colliderToIgnore, out hit, out hasInitialOverlap);
	}

	public static bool SphereCast(Vector3 center, float radius, Vector3 direction, float maxDistance, LayerMask collisionMask, Collider colliderToIgnore, out RaycastHit hit)
	{
		bool foundZeroDistanceHit;
		return TryGetCloserHit(Physics.SphereCastNonAlloc(center, radius, direction, hits, maxDistance, collisionMask, QueryTriggerInteraction.Ignore), colliderToIgnore, out hit, out foundZeroDistanceHit);
	}

	public static bool SphereCast(Vector3 center, float radius, Vector3 direction, float maxDistance, LayerMask collisionMask, Collider colliderToIgnore, out RaycastHit hit, out bool hasInitialOverlap)
	{
		return TryGetCloserHit(Physics.SphereCastNonAlloc(center, radius, direction, hits, maxDistance, collisionMask, QueryTriggerInteraction.Ignore), colliderToIgnore, out hit, out hasInitialOverlap);
	}

	public static bool CapsuleCast(Vector3 lowerCenter, Vector3 upperCenter, float radius, Vector3 direction, float maxDistance, LayerMask collisionMask, Collider colliderToIgnore, out RaycastHit hit)
	{
		bool foundZeroDistanceHit;
		return TryGetCloserHit(Physics.CapsuleCastNonAlloc(lowerCenter, upperCenter, radius, direction, hits, maxDistance, collisionMask, QueryTriggerInteraction.Ignore), colliderToIgnore, out hit, out foundZeroDistanceHit);
	}

	public static bool CapsuleCast(Vector3 lowerCenter, Vector3 upperCenter, float radius, Vector3 direction, float maxDistance, LayerMask collisionMask, Collider colliderToIgnore, out RaycastHit hit, out bool hasInitialOverlap)
	{
		return TryGetCloserHit(Physics.CapsuleCastNonAlloc(lowerCenter, upperCenter, radius, direction, hits, maxDistance, collisionMask, QueryTriggerInteraction.Ignore), colliderToIgnore, out hit, out hasInitialOverlap);
	}

	private static bool TryGetCloserHit(int hitCount, Collider colliderToIgnore, out RaycastHit hit, out bool foundZeroDistanceHit)
	{
		int num = -1;
		float num2 = float.MaxValue;
		foundZeroDistanceHit = false;
		for (int i = 0; i < hitCount; i++)
		{
			ref RaycastHit reference = ref hits[i];
			if (!(reference.collider == colliderToIgnore))
			{
				if (reference.distance == 0f)
				{
					foundZeroDistanceHit = true;
				}
				else if (reference.distance < num2)
				{
					num2 = reference.distance;
					num = i;
				}
			}
		}
		if (num < 0)
		{
			hit = default;
			return false;
		}
		hit = hits[num];
		return true;
	}
}
