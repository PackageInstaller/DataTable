using System;
using UnityEngine;
using UnityEngine.Internal;

namespace Lens.UIOutline.UIFX;

[ExcludeFromDocs]
public static class MathUtils
{
	[ExcludeFromDocs]
	public static float Snap(float v, float snap)
	{
		float num = 1f / snap;
		return (float)Mathf.FloorToInt(v * num) / num;
	}

	[ExcludeFromDocs]
	public static int PadAndRoundToNextMultiple(float v, int pad, int multiple)
	{
		return Mathf.CeilToInt((float)Math.Ceiling((v + (float)pad) / (float)multiple) * (float)multiple);
	}

	[ExcludeFromDocs]
	public static float GetDampLerpFactor(float lambda, float deltaTime)
	{
		return 1f - Mathf.Exp((0f - lambda) * deltaTime);
	}

	[ExcludeFromDocs]
	public static float DampTowards(float a, float b, float lambda, float deltaTime)
	{
		return Mathf.Lerp(a, b, GetDampLerpFactor(lambda, deltaTime));
	}

	[ExcludeFromDocs]
	public static Vector2 DampTowards(Vector2 a, Vector2 b, float lambda, float deltaTime)
	{
		return Vector2.Lerp(a, b, GetDampLerpFactor(lambda, deltaTime));
	}

	[ExcludeFromDocs]
	public static Vector3 DampTowards(Vector3 a, Vector3 b, float lambda, float deltaTime)
	{
		return Vector3.Lerp(a, b, GetDampLerpFactor(lambda, deltaTime));
	}

	[ExcludeFromDocs]
	public static Vector4 DampTowards(Vector4 a, Vector4 b, float lambda, float deltaTime)
	{
		return Vector4.Lerp(a, b, GetDampLerpFactor(lambda, deltaTime));
	}

	[ExcludeFromDocs]
	public static Color DampTowards(Color a, Color b, float lambda, float deltaTime)
	{
		return Color.Lerp(a, b, GetDampLerpFactor(lambda, deltaTime));
	}

	[ExcludeFromDocs]
	public static Matrix4x4 DampTowards(Matrix4x4 a, Matrix4x4 b, float lambda, float deltaTime)
	{
		GetDampLerpFactor(lambda, deltaTime);
		return Matrix4x4.identity;
	}

	[ExcludeFromDocs]
	public static Matrix4x4 LerpUnclamped(Matrix4x4 a, Matrix4x4 b, float t, bool preserveScale)
	{
		Vector3 vector = Vector3.zero;
		if (preserveScale)
		{
			vector = Vector3.LerpUnclamped(a.lossyScale, b.lossyScale, t);
		}
		Matrix4x4 matrix4x = default;
		matrix4x.SetColumn(0, Vector4.LerpUnclamped(a.GetColumn(0), b.GetColumn(0), t));
		matrix4x.SetColumn(1, Vector4.LerpUnclamped(a.GetColumn(1), b.GetColumn(1), t));
		matrix4x.SetColumn(2, Vector4.LerpUnclamped(a.GetColumn(2), b.GetColumn(2), t));
		matrix4x.SetColumn(3, Vector4.LerpUnclamped(a.GetColumn(3), b.GetColumn(3), t));
		if (preserveScale)
		{
			Vector3 lossyScale = matrix4x.lossyScale;
			return matrix4x * Matrix4x4.Scale(new Vector3(vector.x / lossyScale.x, vector.y / lossyScale.y, vector.z / lossyScale.z));
		}
		return matrix4x;
	}

	[ExcludeFromDocs]
	public static void LerpUnclamped(ref Matrix4x4 result, Matrix4x4 b, float t, bool preserveScale)
	{
		Vector3 vector = Vector3.zero;
		if (preserveScale)
		{
			vector = Vector3.LerpUnclamped(result.lossyScale, b.lossyScale, t);
		}
		result.SetColumn(0, Vector4.LerpUnclamped(result.GetColumn(0), b.GetColumn(0), t));
		result.SetColumn(1, Vector4.LerpUnclamped(result.GetColumn(1), b.GetColumn(1), t));
		result.SetColumn(2, Vector4.LerpUnclamped(result.GetColumn(2), b.GetColumn(2), t));
		result.SetColumn(3, Vector4.LerpUnclamped(result.GetColumn(3), b.GetColumn(3), t));
		if (preserveScale)
		{
			Vector3 lossyScale = result.lossyScale;
			result *= Matrix4x4.Scale(new Vector3(vector.x / lossyScale.x, vector.y / lossyScale.y, vector.z / lossyScale.z));
		}
	}

	[ExcludeFromDocs]
	public static float Lerp3(float a, float b, float c, float t)
	{
		t *= 2f;
		float num = 1f - Mathf.Clamp01(t);
		float num2 = 1f - Mathf.Abs(1f - t);
		float num3 = Mathf.Clamp01(t - 1f);
		return a * num + b * num2 + c * num3;
	}

	[ExcludeFromDocs]
	public static bool HasMatrixChanged(Matrix4x4 a, Matrix4x4 b, bool ignoreTranslation)
	{
		if (!ignoreTranslation && (a.m03 != b.m03 || a.m13 != b.m13 || a.m23 != b.m23))
		{
			return true;
		}
		if (a.m00 != b.m00 || a.m01 != b.m01 || a.m02 != b.m02 || a.m10 != b.m10 || a.m11 != b.m11 || a.m12 != b.m12 || a.m20 != b.m20 || a.m21 != b.m21 || a.m22 != b.m22 || a.m30 != b.m30 || a.m31 != b.m31 || a.m32 != b.m32 || a.m33 != b.m33)
		{
			return true;
		}
		return false;
	}

	[ExcludeFromDocs]
	public static void CreateRandomIndices(ref int[] array, int length)
	{
		if (array == null || array.Length < length)
		{
			array = new int[length];
		}
		for (int i = 0; i < length; i++)
		{
			array[i] = i;
		}
		for (int j = 0; j < length; j++)
		{
			int num = UnityEngine.Random.Range(0, length);
			int num2 = UnityEngine.Random.Range(0, length);
			if (num != num2)
			{
				int num3 = array[num];
				array[num] = array[num2];
				array[num2] = num3;
			}
		}
	}

	public static Rect GetRelativeRect(Rect src, Rect dst)
	{
		Rect zero = Rect.zero;
		zero.x = (src.x - dst.x) / dst.width;
		zero.y = (src.y - dst.y) / dst.height;
		zero.width = src.width / dst.width;
		zero.height = src.height / dst.height;
		return zero;
	}

	private static Rect SnapRectToRectHoriz(Rect rect, Rect target, float sizeT)
	{
		float num = Mathf.LerpUnclamped(target.xMin, target.xMax, sizeT);
		float num2 = Mathf.LerpUnclamped(rect.xMin, rect.xMax, sizeT);
		rect.x += num - num2;
		return rect;
	}

	private static Rect SnapRectToRectVert(Rect rect, Rect target, float sizeT)
	{
		float num = Mathf.LerpUnclamped(target.yMin, target.yMax, sizeT);
		float num2 = Mathf.LerpUnclamped(rect.yMin, rect.yMax, sizeT);
		rect.y += num - num2;
		return rect;
	}

	public static Rect SnapRectToRectEdges(Rect rect, Rect target, bool applyWidth, bool applyHeight, float widthT, float heightT)
	{
		if (applyWidth)
		{
			rect = SnapRectToRectHoriz(rect, target, widthT);
		}
		if (applyHeight)
		{
			rect = SnapRectToRectVert(rect, target, heightT);
		}
		return rect;
	}

	public static Rect ResizeRectToAspectRatio(Rect rect, ScaleMode scaleMode, float aspect)
	{
		float num = rect.width / rect.height;
		float num2 = 1f;
		num2 = ((!(aspect > num)) ? (aspect / num) : (num / aspect));
		Rect result = rect;
		switch (scaleMode)
		{
		case ScaleMode.ScaleAndCrop:
			if (aspect > num)
			{
				float num3 = rect.width / num2;
				result = new Rect(rect.xMin - (num3 - rect.width) * 0.5f, rect.yMin, num3, rect.height);
			}
			else
			{
				float num4 = rect.height / num2;
				result = new Rect(rect.xMin, rect.yMin - (num4 - rect.height) * 0.5f, rect.width, num4);
			}
			break;
		case ScaleMode.ScaleToFit:
			result = ((!(aspect > num)) ? new Rect(rect.xMin + rect.width * (1f - num2) * 0.5f, rect.yMin, num2 * rect.width, rect.height) : new Rect(rect.xMin, rect.yMin + rect.height * (1f - num2) * 0.5f, rect.width, num2 * rect.height));
			break;
		}
		return result;
	}
}
