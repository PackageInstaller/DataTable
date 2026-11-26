using System;
using UnityEngine;

namespace Lens.Framework.Utility;

public static class Vector3Utils
{
	public static Vector3 GetIntersectionWithLineAndPlane(Vector3 point, Vector3 direct, Vector3 planeNormal, Vector3 planePoint, float maxDistance = 100f)
	{
		float num = Vector3.Dot(direct.normalized, planeNormal);
		if (Mathf.Abs(num) <= float.Epsilon)
		{
			return point + direct.normalized * maxDistance;
		}
		return Vector3.Dot(planePoint - point, planeNormal) / num * direct.normalized + point;
	}

	public static float GetDistanceFromPointToPlane(Vector3 point, Vector3 planeNormal, Vector3 planePoint)
	{
		return new Plane(planePoint, planeNormal).GetDistanceToPoint(point);
	}

	public static float GetDistanceFromPointToLine(Vector3 point, Vector3 linePoint, Vector3 lineDir)
	{
		Vector3 rhs = point - linePoint;
		return Vector3.Cross(lineDir, rhs).magnitude / lineDir.magnitude;
	}

	public static Vector3 GetProjectionPointFromPlane(Vector3 point, Vector3 planeNormal, Vector3 planePoint)
	{
		return Vector3.ProjectOnPlane(point - planePoint, planeNormal) + planePoint;
	}

	public static Vector3 GetProjectionVectorFromPlane(Vector3 vect, Vector3 planeNormal)
	{
		return Vector3.ProjectOnPlane(vect, planeNormal);
	}

	public static Vector3 GetProjectionPointFromLine(Vector3 point, Vector3 lineDir, Vector3 linePoint)
	{
		Vector3 vector = Vector3.Dot(point - linePoint, lineDir) * lineDir / lineDir.sqrMagnitude;
		return linePoint + vector;
	}

	public static Vector3 GetProjectionOnVector(Vector3 vectA, Vector3 vectB)
	{
		return Vector3.Dot(vectA, vectB) * vectB / vectB.sqrMagnitude;
	}

	public static float GetAngleBetweenVector(Vector3 vectA, Vector3 vectB)
	{
		return Vector3.AngleBetween(vectA, vectB) * 57.29578f;
	}

	public static Vector2 GetBoxMullerVect2()
	{
		float f = UnityEngine.Random.Range(Mathf.Epsilon, 1f);
		float num = UnityEngine.Random.Range(Mathf.Epsilon, 1f);
		float x = Mathf.Sqrt(-2f * Mathf.Log(f)) * Mathf.Cos(MathF.PI * 2f * num);
		float y = Mathf.Sqrt(-2f * Mathf.Log(f)) * Mathf.Sin(MathF.PI * 2f * num);
		return new Vector2(x, y);
	}

	public static Vector3 GetRandomVect2()
	{
		return UnityEngine.Random.insideUnitCircle;
	}

	public static Vector3 GetRandomVect3()
	{
		return UnityEngine.Random.insideUnitSphere;
	}
}
