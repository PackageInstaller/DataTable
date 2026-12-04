using System;
using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class PhysicsUtils
{
	public static bool SphereCastWithIgnoreColliders(Vector3 origin, float radius, Vector3 direction, float maxDistance, int layerMask, Collider[] collidersToIgnore, out RaycastHit raycastHit, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
	{
		RaycastHit[] array = Physics.SphereCastAll(origin, radius, direction, maxDistance, layerMask, queryTriggerInteraction);
		Array.Sort(array, (RaycastHit left, RaycastHit right) => left.distance.CompareTo(right.distance));
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit2 in array2)
		{
			if (!CollidersToIgnoreContains(collidersToIgnore, raycastHit2))
			{
				raycastHit = raycastHit2;
				return true;
			}
		}
		raycastHit = default;
		return false;
	}

	public static bool SphereCastWithIgnoreActors(Vector3 origin, float radius, Vector3 direction, float maxDistance, int layerMask, GameObject[] actorsToIgnore, out RaycastHit raycastHit, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
	{
		RaycastHit[] array = Physics.SphereCastAll(origin, radius, direction, maxDistance, layerMask, queryTriggerInteraction);
		Array.Sort(array, (RaycastHit left, RaycastHit right) => left.distance.CompareTo(right.distance));
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit2 in array2)
		{
			if (!ActorsToIgnoreContains(actorsToIgnore, raycastHit2))
			{
				raycastHit = raycastHit2;
				return true;
			}
		}
		raycastHit = default;
		return false;
	}

	public static bool BoxCastWithIgnoreColliders(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask, Collider[] collidersToIgnore, out RaycastHit raycastHit, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
	{
		RaycastHit[] array = Physics.BoxCastAll(center, halfExtents, direction, orientation, maxDistance, layerMask, queryTriggerInteraction);
		Array.Sort(array, (RaycastHit left, RaycastHit right) => left.distance.CompareTo(right.distance));
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit2 in array2)
		{
			if (!CollidersToIgnoreContains(collidersToIgnore, raycastHit2))
			{
				raycastHit = raycastHit2;
				return true;
			}
		}
		raycastHit = default;
		return false;
	}

	public static bool BoxCastWithIgnoreActors(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask, GameObject[] actorsToIgnore, out RaycastHit raycastHit, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
	{
		RaycastHit[] array = Physics.BoxCastAll(center, halfExtents, direction, orientation, maxDistance, layerMask, queryTriggerInteraction);
		Array.Sort(array, (RaycastHit left, RaycastHit right) => left.distance.CompareTo(right.distance));
		RaycastHit[] array2 = array;
		foreach (RaycastHit raycastHit2 in array2)
		{
			if (!ActorsToIgnoreContains(actorsToIgnore, raycastHit2))
			{
				raycastHit = raycastHit2;
				return true;
			}
		}
		raycastHit = default;
		return false;
	}

	public static bool CollidersToIgnoreContains(Collider[] collidersToIgnore, RaycastHit hit)
	{
		foreach (Collider collider in collidersToIgnore)
		{
			if (collider == hit.collider || collider.bounds.Contains(hit.point))
			{
				return true;
			}
		}
		return false;
	}

	public static bool ActorsToIgnoreContains(GameObject[] actorsToIgnore, RaycastHit hit)
	{
		foreach (GameObject gameObject in actorsToIgnore)
		{
			if (hit.collider.gameObject == gameObject)
			{
				return true;
			}
		}
		return false;
	}
}
