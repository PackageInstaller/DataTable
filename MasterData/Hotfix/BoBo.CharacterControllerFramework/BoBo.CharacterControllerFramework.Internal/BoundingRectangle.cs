using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public struct BoundingRectangle
{
	public Vector3 center;

	public Vector3 forwardDirection;

	public Vector3 rightDirection;

	public float forwardExtent;

	public float rightExtent;

	public bool IsPointInside(Vector3 point)
	{
		Vector3 v = point - center;
		if (Mathf.Abs(Math.Dot(v, forwardDirection)) - forwardExtent <= 0f)
		{
			return Mathf.Abs(Math.Dot(v, rightDirection)) - rightExtent <= 0f;
		}
		return false;
	}

	public bool CheckLineIntersectionFromInsideToOutside(Vector3 lineStart, Vector3 lineEnd, out Vector3 intersectionPoint)
	{
		Vector3 v = lineStart - center;
		Vector3 vector = lineEnd - lineStart;
		float num = Math.Dot(vector, forwardDirection);
		float num2 = Math.Dot(vector, rightDirection);
		float num3 = float.MaxValue;
		if (num > 0f)
		{
			float num4 = (0f - (Math.Dot(v, forwardDirection) - forwardExtent)) / num;
			if (0f <= num4 && num4 <= 1f)
			{
				num3 = num4;
			}
		}
		else if (num < 0f)
		{
			float num5 = (0f - Math.Dot(v, forwardDirection) - forwardExtent) / num;
			if (0f <= num5 && num5 <= 1f)
			{
				num3 = num5;
			}
		}
		if (num2 > 0f)
		{
			float num6 = (0f - (Math.Dot(v, rightDirection) - rightExtent)) / num2;
			if (0f <= num6 && num6 <= 1f && num6 < num3)
			{
				num3 = num6;
			}
		}
		else if (num2 < 0f)
		{
			float num7 = (0f - Math.Dot(v, rightDirection) - rightExtent) / num2;
			if (0f <= num7 && num7 <= 1f && num7 < num3)
			{
				num3 = num7;
			}
		}
		if (num3 <= 1f)
		{
			intersectionPoint = lineStart + num3 * vector;
			return true;
		}
		intersectionPoint = default;
		return false;
	}
}
