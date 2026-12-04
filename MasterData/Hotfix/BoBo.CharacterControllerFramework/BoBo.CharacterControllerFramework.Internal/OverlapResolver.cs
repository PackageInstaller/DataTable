using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class OverlapResolver
{
	internal const int maxOverlaps = 5;

	private const int maxIterations = 3;

	private static readonly Collider[] overlaps = new Collider[5];

	private static readonly Vector3[] directions = new Vector3[5];

	private static readonly float[] distances = new float[5];

	public static bool TryResolveCapsuleOverlap(Vector3 position, Quaternion rotation, CapsuleCollider capsuleCollider, float overlapMargin, float contactOffset, LayerMask collisionMask, out Vector3 suggestedPosition)
	{
		Vector3 vector = rotation * CapsuleUtils.GetLocalLowerCenter_YAxis(capsuleCollider.radius, capsuleCollider.height, capsuleCollider.center);
		Vector3 vector2 = rotation * CapsuleUtils.GetLocalUpperCenter_YAxis(capsuleCollider.radius, capsuleCollider.height, capsuleCollider.center);
		float radius = capsuleCollider.radius + overlapMargin;
		CapsuleInflator capsuleInflator = new CapsuleInflator(capsuleCollider);
		Vector3 vector3 = position;
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			Vector3 vector4 = vector3 + vector;
			Vector3 vector5 = vector3 + vector2;
			if (!OverlapUtils.CheckCapsuleOverlap(vector4, vector5, radius, collisionMask, capsuleCollider))
			{
				flag = true;
				break;
			}
			if (!capsuleInflator.IsInflated)
			{
				capsuleInflator.InflateCapsule(contactOffset);
			}
			int overlapsCount = Physics.OverlapCapsuleNonAlloc(vector4, vector5, capsuleCollider.radius, overlaps, collisionMask, QueryTriggerInteraction.Ignore);
			if (TryGetSeparation(vector3, in rotation, capsuleCollider, overlapsCount, out var separation))
			{
				vector3 += separation;
				if (Math.IsNearlyZero(separation))
				{
					break;
				}
				continue;
			}
			flag = false;
			break;
		}
		if (capsuleInflator.IsInflated)
		{
			capsuleInflator.DeflateCapsule();
		}
		suggestedPosition = vector3;
		if (!flag)
		{
			return !OverlapUtils.CheckCapsuleOverlap(vector3 + vector, vector3 + vector2, radius, collisionMask, capsuleCollider);
		}
		return true;
	}

	private static bool TryGetSeparation(Vector3 position, in Quaternion rotation, CapsuleCollider capsuleCollider, int overlapsCount, out Vector3 separation)
	{
		int num = PopulateSeparations(position, in rotation, capsuleCollider, overlapsCount);
		if (num < 1)
		{
			separation = default;
			return false;
		}
		if (num > 1)
		{
			separation = SeparationOfBestFitCalculator.GetSeparationOfBestFit(directions, distances, num);
			Math.ClampMagnitude(ref separation, capsuleCollider.radius);
		}
		else
		{
			separation = distances[0] * directions[0];
		}
		return true;
	}

	private static int PopulateSeparations(Vector3 position, in Quaternion rotation, CapsuleCollider capsuleCollider, int overlapsCount)
	{
		int num = 0;
		for (int i = 0; i < overlapsCount; i++)
		{
			Collider collider = overlaps[i];
			if (!(capsuleCollider == collider) && Physics.ComputePenetration(capsuleCollider, position, rotation, collider, collider.transform.position, collider.transform.rotation, out var direction, out var distance))
			{
				directions[num] = direction;
				distances[num++] = distance;
			}
		}
		return num;
	}
}
