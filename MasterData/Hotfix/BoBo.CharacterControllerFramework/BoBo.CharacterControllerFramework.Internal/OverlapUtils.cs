using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class OverlapUtils
{
	private static readonly Collider[] colliders = new Collider[2];

	public static bool CheckCapsuleOverlap(Vector3 lowerCenter, Vector3 upperCenter, float radius, LayerMask collisionMask, Collider colliderToIgnore)
	{
		int num = Physics.OverlapCapsuleNonAlloc(lowerCenter, upperCenter, radius, colliders, collisionMask, QueryTriggerInteraction.Ignore);
		if (num <= 1)
		{
			if (num == 1)
			{
				return colliders[0] != colliderToIgnore;
			}
			return false;
		}
		return true;
	}

	public static bool CheckSphereOverlap(Vector3 center, float radius, LayerMask collisionMask, Collider colliderToIgnore)
	{
		int num = Physics.OverlapSphereNonAlloc(center, radius, colliders, collisionMask, QueryTriggerInteraction.Ignore);
		if (num <= 1)
		{
			if (num == 1)
			{
				return colliders[0] != colliderToIgnore;
			}
			return false;
		}
		return true;
	}

	public static bool CheckBoxOverlap(Vector3 center, Vector3 halfExtents, LayerMask collisionMask, Collider colliderToIgnore)
	{
		int num = Physics.OverlapBoxNonAlloc(center, halfExtents, colliders, Quaternion.identity, collisionMask, QueryTriggerInteraction.Ignore);
		if (num <= 1)
		{
			if (num == 1)
			{
				return colliders[0] != colliderToIgnore;
			}
			return false;
		}
		return true;
	}

	public static int OverlapCapsule(Vector3 lowerCenter, Vector3 upperCenter, float radius, Collider[] overlaps, LayerMask collisionMask, Collider colliderToIgnore)
	{
		int count = Physics.OverlapCapsuleNonAlloc(lowerCenter, upperCenter, radius, overlaps, collisionMask, QueryTriggerInteraction.Ignore);
		return RearrangeColliders(overlaps, colliderToIgnore, count);
	}

	public static Vector3 GetSeparationDirectionAverage(Vector3 position, Quaternion rotation, CapsuleCollider capsuleCollider, float overlapMargin, int overlapCount, Collider[] overlaps)
	{
		overlapCount = Mathf.Min(overlapCount, overlaps.Length);
		Vector3 vector = new Vector3(0f, 0f, 0f);
		int num = 0;
		CapsuleInflator capsuleInflator = new CapsuleInflator(capsuleCollider);
		capsuleInflator.InflateCapsule(overlapMargin);
		for (int i = 0; i < overlapCount; i++)
		{
			Collider collider = overlaps[i];
			if (Physics.ComputePenetration(capsuleCollider, position, rotation, collider, collider.transform.position, collider.transform.rotation, out var direction, out var _))
			{
				vector += direction;
				num++;
			}
		}
		capsuleInflator.DeflateCapsule();
		if (num == 0)
		{
			return new Vector3(0f, 0f, 0f);
		}
		return vector / num;
	}

	private static int RearrangeColliders(Collider[] colliders, Collider colliderToIgnore, int count)
	{
		for (int i = 0; i < count; i++)
		{
			if (colliders[i] == colliderToIgnore)
			{
				count--;
				if (i != count)
				{
					colliders[i] = colliders[count];
				}
				break;
			}
		}
		return count;
	}
}
