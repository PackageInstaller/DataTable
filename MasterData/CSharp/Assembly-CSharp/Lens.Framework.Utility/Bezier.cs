using UnityEngine;

namespace Lens.Framework.Utility;

public static class Bezier
{
	public static Vector3 BezierCurve(Vector3 P0, Vector3 P1, float t)
	{
		_ = Vector3.zero;
		return (1f - t) * P0 + P1 * t;
	}

	public static Vector3 BezierCurve(Vector3 P0, Vector3 P1, Vector3 P2, float t)
	{
		_ = Vector3.zero;
		float num = (1f - t) * (1f - t);
		float num2 = t * (1f - t);
		float num3 = t * t;
		return P0 * num + 2f * num2 * P1 + num3 * P2;
	}

	public static Vector3 BezierCurve(Vector3 P0, Vector3 P1, Vector3 P2, Vector3 P3, float t)
	{
		_ = Vector3.zero;
		float num = (1f - t) * (1f - t) * (1f - t);
		float num2 = (1f - t) * (1f - t) * t;
		float num3 = t * t * (1f - t);
		float num4 = t * t * t;
		return P0 * num + 3f * num2 * P1 + 3f * num3 * P2 + P3 * num4;
	}
}
