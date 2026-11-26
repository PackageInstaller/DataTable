using System;
using Lens.RenderPipeline.Splines;
using Unity.Collections;
using UnityEngine;

namespace Lens.Simulate.Boid;

[Serializable]
public struct SplineStruct
{
	[NativeDisableParallelForRestriction]
	public NativeArray<BakeNode> bakePoints;

	public bool close;

	public float pathLength;

	public Matrix4x4 localToWorldMatrix;

	private float SafeClamp(float t)
	{
		if (close)
		{
			if (t < 0f)
			{
				t = (t % 1f + 1f) % 1f;
			}
			else if (t > 1f)
			{
				t %= 1f;
			}
		}
		else
		{
			t = Mathf.Clamp01(t);
		}
		return t;
	}

	public float GetBakeIndex(float t, out int left, out int right)
	{
		t = SafeClamp(t);
		int length = bakePoints.Length;
		float num = t * (float)(length - 1);
		int num2 = Mathf.FloorToInt(num);
		int num3 = Mathf.Clamp(num2 + 1, 0, length - 1);
		float result = num - (float)num2;
		left = num2;
		right = num3;
		return result;
	}

	public Vector3 GetBakeForward(float t)
	{
		t = SafeClamp(t);
		float num = 0.0001f;
		Vector3 bakePoint = GetBakePoint(t - num);
		Vector3 bakePoint2 = GetBakePoint(t + num);
		Vector3 normalized = (bakePoint2 - bakePoint).normalized;
		Quaternion.LookRotation((bakePoint2 - bakePoint).normalized, Vector3.up);
		return normalized;
	}

	public Vector3 GetBakePoint(float t)
	{
		float bakeIndex = GetBakeIndex(t, out var left, out var right);
		Vector3 point = bakePoints.get_Item(left).point;
		Vector3 point2 = bakePoints.get_Item(right).point;
		return Vector3.Lerp(point, point2, bakeIndex);
	}

	public Vector3 GetBakeRot(float t)
	{
		float bakeIndex = GetBakeIndex(t, out var left, out var right);
		Vector3 rotate = bakePoints.get_Item(left).rotate;
		Vector3 rotate2 = bakePoints.get_Item(right).rotate;
		return Vector3.Slerp(rotate, rotate2, bakeIndex);
	}

	public float GetBakeDis(float t)
	{
		float bakeIndex = GetBakeIndex(t, out var left, out var right);
		float disFromStart = bakePoints.get_Item(left).disFromStart;
		float disFromStart2 = bakePoints.get_Item(right).disFromStart;
		return Mathf.Lerp(disFromStart, disFromStart2, bakeIndex);
	}

	public Vector3 GetPosition(float t, bool wordSpace = true)
	{
		Vector3 vector = GetBakePoint(t);
		if (wordSpace)
		{
			vector = localToWorldMatrix.MultiplyPoint(vector);
		}
		return vector;
	}

	public Quaternion GetRotation(float t, bool wordSpace = true, bool isInverse = false)
	{
		Vector3 vector = GetBakeForward(t);
		Quaternion quaternion = Quaternion.Euler(GetBakeRot(t));
		if (isInverse)
		{
			vector = -vector;
		}
		quaternion = Quaternion.LookRotation(vector, quaternion * Vector3.up);
		if (wordSpace)
		{
			quaternion = localToWorldMatrix.rotation * quaternion;
		}
		return quaternion;
	}

	public float GetFadeByDis(float dis, int resolution = 0)
	{
		if (resolution <= 0)
		{
			resolution = bakePoints.Length;
		}
		float num = 1f / (float)resolution * 0.5f;
		float num2 = 0f;
		for (float num3 = 0f; num3 < 1f; num3 += num)
		{
			float bakeDis = GetBakeDis(num3);
			if (num2 <= dis && dis <= bakeDis)
			{
				return num3;
			}
			num2 = bakeDis;
		}
		return 1f;
	}

	public void Destroy()
	{
		bakePoints.Dispose();
	}
}
