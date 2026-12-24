namespace Spine
{
	internal static class ColorExtensions
	{
		public static Color Clamp(this Color color)
		{
			color.r = MathUtils.Clamp(color.r, 0f, 1f);
			color.g = MathUtils.Clamp(color.g, 0f, 1f);
			color.b = MathUtils.Clamp(color.b, 0f, 1f);
			color.a = MathUtils.Clamp(color.a, 0f, 1f);
			return color;
		}

		public static Color ClampRGB(this Color color)
		{
			color.r = MathUtils.Clamp(color.r, 0f, 1f);
			color.g = MathUtils.Clamp(color.g, 0f, 1f);
			color.b = MathUtils.Clamp(color.b, 0f, 1f);
			return color;
		}

		public static Color RGBA8888ToColor(this uint rgba8888)
		{
			float r = (float)((rgba8888 & 0xFF000000u) >> 24) / 255f;
			float g = (float)((rgba8888 & 0xFF0000) >> 16) / 255f;
			float b = (float)((rgba8888 & 0xFF00) >> 8) / 255f;
			float a = (float)(rgba8888 & 0xFF) / 255f;
			return new Color(r, g, b, a);
		}

		public static Color XRGB888ToColor(this uint xrgb888)
		{
			float r = (float)((xrgb888 & 0xFF0000) >> 16) / 255f;
			float g = (float)((xrgb888 & 0xFF00) >> 8) / 255f;
			float b = (float)(xrgb888 & 0xFF) / 255f;
			return new Color(r, g, b);
		}
	}
}
