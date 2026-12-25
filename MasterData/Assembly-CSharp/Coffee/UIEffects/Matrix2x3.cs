using UnityEngine;

namespace Coffee.UIEffects;

public struct Matrix2x3
{
	public float m00;

	public float m01;

	public float m02;

	public float m10;

	public float m11;

	public float m12;

	public Matrix2x3(Rect p1, float p2, float p3)
	{
		float num = (0f - p1.xMin) / p1.width - 0.5f;
		float num2 = (0f - p1.yMin) / p1.height - 0.5f;
		m00 = p2 / p1.width;
		m01 = (0f - p3) / p1.height;
		m02 = num * p2 - num2 * p3 + 0.5f;
		m10 = p3 / p1.width;
		m11 = p2 / p1.height;
		m12 = num * p3 + num2 * p2 + 0.5f;
	}

	public static Vector2 operator *(Matrix2x3 p1, Vector2 p2)
	{
		return new Vector2(p1.m00 * p2.x + p1.m01 * p2.y + p1.m02, p1.m10 * p2.x + p1.m11 * p2.y + p1.m12);
	}
}
