using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Internal;

namespace Lens.UIOutline.UIFX;

[ExcludeFromDocs]
public static class ColorUtils
{
	private static Gradient s_softRainbowGradient;

	private static Gradient s_grey80ToClearGradient;

	[ExcludeFromDocs]
	public static Gradient GetBuiltInGradient(BuiltInGradient b)
	{
		Gradient gradient = null;
		switch (b)
		{
		case BuiltInGradient.SoftRainbow:
			gradient = s_softRainbowGradient;
			break;
		case BuiltInGradient.Grey80ToClear:
			gradient = s_grey80ToClearGradient;
			break;
		}
		return CloneGradient(gradient);
	}

	static ColorUtils()
	{
		GradientColorKey[] array = new GradientColorKey[5];
		array[0].time = 0f;
		array[0].color = new Color(0.03116761f, 103f / 106f, 0.5848317f);
		array[1].time = 0.25f;
		array[1].color = new Color(0.3635457f, 0.4478632f, 0.8679245f);
		array[2].time = 0.5f;
		array[2].color = new Color(0.8301887f, 0.4025632f, 0.829066f);
		array[3].time = 0.75f;
		array[3].color = new Color(0.8490566f, 0.1874332f, 0.5700046f);
		array[4].time = 1f;
		array[4].color = new Color(87f / 106f, 0.7230087f, 0.1966714f);
		GradientAlphaKey[] array2 = new GradientAlphaKey[2];
		array2[0].time = 0f;
		array2[0].alpha = 1f;
		array2[1].time = 1f;
		array2[1].alpha = 1f;
		s_softRainbowGradient = new Gradient();
		s_softRainbowGradient.SetKeys(array, array2);
		GradientColorKey[] array3 = new GradientColorKey[2];
		array3[0].time = 0f;
		array3[0].color = Color.white * 0.8f;
		array3[1].time = 1f;
		array3[1].color = Color.white * 0.8f;
		GradientAlphaKey[] array4 = new GradientAlphaKey[2];
		array4[0].time = 0f;
		array4[0].alpha = 1f;
		array4[1].time = 1f;
		array4[1].alpha = 0f;
		s_grey80ToClearGradient = new Gradient();
		s_grey80ToClearGradient.SetKeys(array3, array4);
	}

	public static Gradient CloneGradient(Gradient gradient)
	{
		Gradient gradient2 = new Gradient();
		gradient2.SetKeys(gradient.colorKeys, gradient.alphaKeys);
		return gradient2;
	}

	public static Color Blend(Color a, Color b, BlendMode mode)
	{
		switch (mode)
		{
		case BlendMode.Source:
			return a;
		case BlendMode.Replace:
			return b;
		case BlendMode.Replace_Multiply:
			b.a *= a.a;
			return b;
		case BlendMode.Multiply:
			return a * b;
		case BlendMode.Add_Multiply:
			a.r += b.r;
			a.g += b.g;
			a.b += b.b;
			a.a *= b.a;
			return a;
		default:
			return a;
		}
	}

	public static Color EvalGradient(float t, Gradient gradient, GradientWrapMode wrapMode, float offset = 0f, float scale = 1f, float scalePivot = 0f)
	{
		t -= scalePivot;
		t *= scale;
		t += scalePivot;
		t += offset;
		switch (wrapMode)
		{
		case GradientWrapMode.Wrap:
			if (t < 0f || t > 1f)
			{
				t = Mathf.Repeat(t, 1f);
			}
			break;
		case GradientWrapMode.Mirror:
			t = Mathf.PingPong(t, 1f);
			if (Mathf.Sign(scale) < 0f)
			{
				t = 1f - t;
			}
			break;
		}
		return gradient.Evaluate(t);
	}

	public static Vector3 LinearToOklab(Color c)
	{
		float v = 0.41222146f * c.r + 0.53633255f * c.g + 0.051445995f * c.b;
		float v2 = 0.2119035f * c.r + 0.6806995f * c.g + 0.10739696f * c.b;
		float v3 = 0.08830246f * c.r + 0.28171885f * c.g + 0.6299787f * c.b;
		float num = cbrtf(v);
		float num2 = cbrtf(v2);
		float num3 = cbrtf(v3);
		return new Vector3
		{
			x = 0.21045426f * num + 0.7936178f * num2 - 0.004072047f * num3,
			y = 1.9779985f * num - 2.4285922f * num2 + 0.4505937f * num3,
			z = 0.025904037f * num + 0.78277177f * num2 - 0.80867577f * num3
		};
	}

	private static float cbrtf(float v)
	{
		return Mathf.Sign(v) * Mathf.Pow(Mathf.Abs(v), 1f / 3f);
	}

	internal static void ConvertMeshVertexColorsToLinear(Mesh mesh, ref List<Color> colorCache)
	{
		int vertexCount = mesh.vertexCount;
		if (colorCache != null && colorCache.Count != vertexCount)
		{
			colorCache = null;
		}
		if (colorCache == null)
		{
			colorCache = new List<Color>(vertexCount);
		}
		mesh.GetColors(colorCache);
		if (colorCache.Count > 0)
		{
			for (int i = 0; i < vertexCount; i++)
			{
				colorCache.set_Item(i, colorCache.get_Item(i).linear);
			}
			mesh.SetColors(colorCache);
		}
	}
}
