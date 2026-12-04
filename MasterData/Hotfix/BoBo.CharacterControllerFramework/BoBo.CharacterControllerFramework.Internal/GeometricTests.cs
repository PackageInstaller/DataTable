using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class GeometricTests
{
	public static bool CheckLineAndPlaneIntersection(Vector3 lineStart, Vector3 lineEnd, in Plane plane, out Vector3 intersectionPoint)
	{
		float d = plane.d;
		Vector3 normal = plane.normal;
		float num = Math.Dot(lineStart, normal);
		float num2 = Math.Dot(lineEnd, normal);
		if (num == d)
		{
			intersectionPoint = lineStart;
			return true;
		}
		if (num2 == d)
		{
			intersectionPoint = lineEnd;
			return true;
		}
		if ((num > d) ^ (num2 > d))
		{
			float num3 = (d - num) / (num2 - num);
			if (num3 <= 0f)
			{
				intersectionPoint = lineStart;
			}
			else if (num3 >= 1f)
			{
				intersectionPoint = lineEnd;
			}
			else
			{
				intersectionPoint = lineStart + num3 * (lineEnd - lineStart);
			}
			return true;
		}
		intersectionPoint = default;
		return false;
	}

	public static bool IsPointInFrontOfPlane(Vector3 point, in Plane plane)
	{
		return Math.Dot(point, plane.normal) > plane.d;
	}
}
