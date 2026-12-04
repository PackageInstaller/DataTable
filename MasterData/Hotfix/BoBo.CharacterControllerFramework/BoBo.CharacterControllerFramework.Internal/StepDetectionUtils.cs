using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class StepDetectionUtils
{
	public static bool CheckFloorAbovePoint(Vector3 point, float capsuleRadius, float minFloorUp, Vector3 upDirection, LayerMask collisionMask, Collider colliderToIgnore, out RaycastHit floorHit)
	{
		float num = 0.6f * capsuleRadius;
		float num2 = 0.25f * capsuleRadius;
		float num3 = num + num2;
		if (GeometryCasts.SphereCast(point + num3 * upDirection, num2, -upDirection, num3, collisionMask, colliderToIgnore, out floorHit, out var hasInitialOverlap))
		{
			if (!hasInitialOverlap)
			{
				return Math.Dot(floorHit.normal, upDirection) > minFloorUp;
			}
			return false;
		}
		return false;
	}

	public static bool CheckSpaceAbovePoint(Vector3 point, float capsuleRadius, float capsuleHeight, Vector3 upDirection, LayerMask collisionMask, Collider colliderToIgnore)
	{
		float num = 0.4f * capsuleRadius;
		float num2 = 0.8f * capsuleRadius;
		float num3 = capsuleHeight - num;
		float num4 = num + num2;
		Vector3 vector = point + num4 * upDirection;
		Vector3 upperCenter = vector + (num3 - 2f * num2) * upDirection;
		return !OverlapUtils.CheckCapsuleOverlap(vector, upperCenter, num2, collisionMask, colliderToIgnore);
	}
}
