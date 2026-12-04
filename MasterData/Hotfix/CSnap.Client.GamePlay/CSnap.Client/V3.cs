using System;
using UnityEngine;

namespace CSnap.Client;

public struct V3(float x, float y, float z)
{
	public float X = x;

	public float Y = y;

	public float Z = z;

	public static V3 operator +(V3 a, V3 b)
	{
		return new V3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
	}

	public static V3 operator -(V3 a, V3 b)
	{
		return new V3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
	}

	public static V3 operator *(V3 v, float scalar)
	{
		return new V3(v.X * scalar, v.Y * scalar, v.Z * scalar);
	}

	public float Length()
	{
		return (float)System.Math.Sqrt(X * X + Y * Y + Z * Z);
	}

	public V3 Normalize()
	{
		float num = Length();
		if (!(num > 0f))
		{
			return default;
		}
		return this * (1f / num);
	}

	public override string ToString()
	{
		return $"({X:F2}, {Y:F2}, {Z:F2})";
	}

	public Vector3 ToVector3()
	{
		return new Vector3
		{
			x = X,
			y = Y,
			z = Z
		};
	}
}
