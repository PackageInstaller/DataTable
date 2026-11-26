using UnityEngine;

namespace Lens.Gameplay.Utility;

public static class HSVColorUtility
{
	public static Color HSVToRGB(float h, float s, float v)
	{
		if (s == 0f)
		{
			return new Color(v, v, v, 1f);
		}
		h /= 60f;
		int num = (int)Mathf.Floor(h);
		float num2 = h - (float)num;
		float num3 = v * (1f - s);
		float num4 = v * (1f - s * num2);
		float num5 = v * (1f - s * (1f - num2));
		float r;
		float g;
		float b;
		switch (num)
		{
		case 0:
			r = v;
			g = num5;
			b = num3;
			break;
		case 1:
			r = num4;
			g = v;
			b = num3;
			break;
		case 2:
			r = num3;
			g = v;
			b = num5;
			break;
		case 3:
			r = num3;
			g = num4;
			b = v;
			break;
		case 4:
			r = num5;
			g = num3;
			b = v;
			break;
		default:
			r = v;
			g = num3;
			b = num4;
			break;
		}
		return new Color(r, g, b, 1f);
	}

	public static HSVColor RGBToHSV(Color color)
	{
		float r = color.r;
		float b = color.b;
		float g = color.g;
		float num = Mathf.Min(Mathf.Min(r, g), b);
		float num2 = Mathf.Max(Mathf.Max(r, g), b);
		float v = num2;
		float num3 = num2 - num;
		float s;
		float num4;
		if (num2 != 0f)
		{
			s = num3 / num2;
			if (!approx(r, num2))
			{
				num4 = ((!approx(g, num2)) ? (4f + (r - g) / num3) : (2f + (b - r) / num3));
			}
			else
			{
				num4 = (g - b) / num3;
				if (float.IsNaN(num4))
				{
					num4 = 0f;
				}
			}
			num4 *= 60f;
			if (num4 < 0f)
			{
				num4 += 360f;
			}
			return new HSVColor(num4, s, v);
		}
		s = 0f;
		num4 = 0f;
		return new HSVColor(num4, s, v);
	}

	private static bool approx(float lhs, float rhs)
	{
		return Mathf.Abs(lhs - rhs) < Mathf.Epsilon;
	}
}
