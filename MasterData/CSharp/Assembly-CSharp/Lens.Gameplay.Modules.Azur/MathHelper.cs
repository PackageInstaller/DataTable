using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public static class MathHelper
{
	private const float SQUARE_MAGNITUDE_ZERO_THRESHOLD = 1E-06f;

	public static float Remap(float value, float oMin, float oMax, float nMin, float nMax)
	{
		return (value - oMin) * (nMax - nMin) / (oMax - oMin) + nMin;
	}

	public static Vector3 GetLineSegmentSphereIntersectionInOut(Vector3 pIn, Vector3 pOut, Vector3 center, float radius)
	{
		Vector3 vector = pIn - pOut;
		Vector3 vector2 = pOut - center;
		float num = Vector3.Dot(vector, vector);
		float num2 = Vector3.Dot(vector2, vector);
		float num3 = Vector3.Dot(vector2, vector2);
		float num4 = Mathf.Sqrt(num2 * num2 - num * (num3 - radius * radius));
		float num5 = (0f - num2 - num4) / num;
		return pOut + num5 * vector;
	}

	public static Vector3 GetClosestPointOnSphereToRay(Vector3 rayPos, Vector3 rayDir, Vector3 center, float radius)
	{
		Vector3 vector = center - rayPos;
		float num = Vector3.Dot(vector, rayDir);
		if (Vector3.Distance(rayPos + num * rayDir, center) <= radius)
		{
			Vector3.Dot(rayDir, vector);
			_ = vector.sqrMagnitude;
			float num2 = num * num + radius * radius - vector.sqrMagnitude;
			if (num2 >= 0f)
			{
				float num3 = Mathf.Sqrt(num2);
				float num4 = num - num3;
				float num5 = num + num3;
				if (num4 >= 0f)
				{
					return rayPos + num4 * rayDir;
				}
				if (num5 >= 0f)
				{
					return rayPos + num5 * rayDir;
				}
			}
		}
		Vector3 normalized = (rayPos + Mathf.Max(num, 0f) * rayDir - center).normalized;
		return center + radius * normalized;
	}

	public static void GetClosestPointOnCircleToRayApprox(Vector3 rayPos, Vector3 rayDir, Vector3 center, float radius, Vector3 circleUp, out Vector3 point, out Vector3 tangent)
	{
		Vector3 vector = rayPos + Vector3.Dot(center - rayPos, circleUp) * circleUp;
		Vector3 vector2 = rayDir - Vector3.Dot(rayDir, circleUp) * circleUp;
		if (vector2.sqrMagnitude < 1E-06f)
		{
			Vector3 vector3 = vector - center;
			vector3 = ((vector3.sqrMagnitude < 1E-06f) ? Vector3.forward : vector3.normalized);
			point = center + radius * vector3;
			tangent = Vector3.Cross(circleUp, vector3).normalized;
		}
		else
		{
			vector2 = vector2.normalized;
			point = GetClosestPointOnSphereToRay(vector, vector2, center, radius);
			Vector3 normalized = Vector3.Cross(circleUp, point - center).normalized;
			Vector3 vector4 = -normalized;
			tangent = ((Vector3.Dot(normalized, vector2) > Vector3.Dot(vector4, vector2)) ? normalized : vector4);
		}
	}
}
