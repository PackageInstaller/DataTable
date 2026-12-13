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

	public Matrix2x3(Rect _1, float _1, float _1)
	{
		float num = (0f - _1.xMin) / _1.width - 0.5f;
		float num2 = (0f - _1.yMin) / _1.height - 0.5f;
		m00 = _1 / _1.width;
		m01 = (0f - _1) / _1.height;
		m02 = num * _1 - num2 * _1 + 0.5f;
		m10 = _1 / _1.width;
		m11 = _1 / _1.height;
		m12 = num * _1 + num2 * _1 + 0.5f;
	}

	public static Vector2 operator *(Matrix2x3 _1, Vector2 _1)
	{
		return new Vector2(_1.m00 * _1.x + _1.m01 * _1.y + _1.m02, _1.m10 * _1.x + _1.m11 * _1.y + _1.m12);
	}
}
