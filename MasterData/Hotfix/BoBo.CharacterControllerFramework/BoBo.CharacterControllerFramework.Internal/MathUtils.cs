using System;
using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class MathUtils
{
	public static Vector3 NormalFromThreePoints(Vector3 point1, Vector3 point2, Vector3 point3)
	{
		return Math.Normalized(Math.Cross(point1 - point2, point1 - point3));
	}

	public static void ComputeTriangleVertices(Vector3 center, Vector3 forward, Vector3 right, float size, out Vector3 a, out Vector3 b, out Vector3 c)
	{
		a = size * (0.866f * right + -0.5f * forward) + center;
		b = size * (-0.866f * right + -0.5f * forward) + center;
		c = size * forward + center;
	}

	public static void CalculateSteepestDescentVector(Vector3 planeNormal, float downwardDistance, Vector3 upDirection, out Vector3 descentDirection, out float descentLenght)
	{
		descentDirection = Math.Normalized(Math.ProjectOnPlane(-upDirection, planeNormal));
		descentLenght = downwardDistance / (0f - Math.Dot(descentDirection, upDirection));
	}

	public static bool IsPointWithinDistanceFromLine(Vector3 point, Vector3 linePoint, Vector3 lineDirection, float distance)
	{
		return Math.ProjectOnPlane(point - linePoint, lineDirection).sqrMagnitude <= distance * distance;
	}

	public static bool TryResizeToTargetVerticalComponent(Vector3 v, Vector3 target, Vector3 upDirection, out Vector3 resized)
	{
		float num = Math.Dot(v, upDirection);
		if (Math.IsNearlyZero(num))
		{
			resized = default;
			return false;
		}
		float num2 = Math.Dot(target, upDirection) / num;
		resized = num2 * v;
		return true;
	}

	public static float DegreeBetweenTwoVectorsClockWise(Vector3 A, Vector3 B, Vector3 N)
	{
		float num = Vector3.Angle(A, B);
		if (!IsClockWiseFromAtoB(A, B, N))
		{
			return 360f - num;
		}
		return num;
	}

	public static bool IsClockWiseFromAtoB(Vector3 A, Vector3 B, Vector3 N)
	{
		return Vector3.Dot(N, Vector3.Cross(A, B)) >= 0f;
	}

	public static float DegreeBetweenTwoVectorsClockWise_2D(Vector3 A, Vector3 B)
	{
		A.y = 0f;
		B.y = 0f;
		return DegreeBetweenTwoVectorsClockWise(A, B, Vector3.up);
	}

	public static Vector3 GetCapsuleLocationFromBottom(Vector3 baseLocation, float zOffset, CharacterCapsule capsule)
	{
		baseLocation.y += capsule.Height * 0.5f + zOffset;
		return baseLocation;
	}

	public static bool CapsuleHasRoomCheck(CharacterCapsule capsule, Vector3 targetLocation, float heightOffset, float radiusOffset, LayerMask collisionMask, out RaycastHit outHit, bool bDebug = false)
	{
		float num = capsule.Height * 0.5f - capsule.Radius - radiusOffset + heightOffset;
		Vector3 vector = targetLocation;
		vector.y += num;
		float radius = capsule.Radius + radiusOffset;
		float maxDistance = 2f * num;
		bool flag = PhysicsUtils.SphereCastWithIgnoreActors(vector, radius, Vector3.down, maxDistance, collisionMask, new GameObject[1] { capsule.gameObject }, out var raycastHit);
		bool flag2 = OverlapUtils.CheckSphereOverlap(vector, radius, collisionMask, capsule.Collider);
		outHit = raycastHit;
		return !(flag | flag2);
	}

	public static Vector3 RandomUnitVectorInConeInDegrees(Vector3 coneDir, float coneHalfAngleInDegrees)
	{
		if (coneHalfAngleInDegrees < 0.01f)
		{
			return coneDir;
		}
		Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
		if (insideUnitCircle.x < 0.01f && insideUnitCircle.y < 0.01f)
		{
			return coneDir;
		}
		float f = coneHalfAngleInDegrees * (MathF.PI / 180f);
		float z = 1f / Mathf.Tan(f);
		return Quaternion.FromToRotation(toDirection: new Vector3(insideUnitCircle.x, insideUnitCircle.y, z), fromDirection: Vector3.forward) * coneDir;
	}

	public static Vector3 VectorRotateRound(Vector3 rotateVector, Vector3 axis, float angle)
	{
		return Quaternion.AngleAxis(angle, axis) * rotateVector;
	}

	public static Vector3[] GetCircleVectorByNum(int num, Vector3 circleForward, Vector3 axis)
	{
		Vector3[] array = new Vector3[num];
		float num2 = 0f;
		float num3 = 360f / (float)num;
		for (int i = 0; i < num; i++)
		{
			Vector3 vector = VectorRotateRound(circleForward, axis, num2);
			array[i] = vector;
			num2 += num3;
		}
		return array;
	}
}
