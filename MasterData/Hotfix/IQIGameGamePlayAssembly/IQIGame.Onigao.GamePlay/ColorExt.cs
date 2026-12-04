using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class ColorExt
{
	public static Color RGB(int r, int g, int b, float a = 1f)
	{
		return new Color((float)r / 255f, (float)g / 255f, (float)b / 255f, a);
	}

	public static Color FromHex(int hexColor, float alpha = 1f)
	{
		float r = (float)((hexColor >> 16) & 0xFF) / 255f;
		float g = (float)((hexColor >> 8) & 0xFF) / 255f;
		float b = (float)(hexColor & 0xFF) / 255f;
		return new Color(r, g, b, Mathf.Clamp01(alpha));
	}
}
