namespace YIUIFramework
{
	public static class ColorExtensions
	{
		[IDTag(0)]
		public static Color[] SetAlpha(this Color[] colors, float alpha)
		{
			if (WrappersManagerImpl.IsPatched(2359))
			{
				return WrappersManagerImpl.GetPatch(2359).__Gen_Wrap_419(colors, alpha);
			}
			for (int i = 0; i < colors.Length; i++)
			{
				colors[i].a = alpha;
			}
			return colors;
		}

		[IDTag(1)]
		public static Color SetAlpha(this Color color, float alpha)
		{
			if (WrappersManagerImpl.IsPatched(2360))
			{
				return WrappersManagerImpl.GetPatch(2360).__Gen_Wrap_420(color, alpha);
			}
			color.a = alpha;
			return color;
		}

		[IDTag(2)]
		public static void SetAlpha(this MaskableGraphic self, float alpha)
		{
			if (WrappersManagerImpl.IsPatched(2361))
			{
				WrappersManagerImpl.GetPatch(2361).__Gen_Wrap_16(self, alpha);
			}
			else
			{
				self.color = self.color.SetAlpha(alpha);
			}
		}

		public static Color Clamp(this Color c)
		{
			if (WrappersManagerImpl.IsPatched(2362))
			{
				return WrappersManagerImpl.GetPatch(2362).__Gen_Wrap_421(c);
			}
			for (int i = 0; i < 4; i++)
			{
				if (float.IsNaN(c[i]) || float.IsNegativeInfinity(c[i]))
				{
					c[i] = 0f;
				}
				else if (float.IsPositiveInfinity(c[i]))
				{
					c[i] = 1f;
				}
				else
				{
					c[i] = Mathf.Clamp(c[i], 0f, 1f);
				}
			}
			return c;
		}

		public static float Luminance(this Color c)
		{
			if (WrappersManagerImpl.IsPatched(2363))
			{
				return WrappersManagerImpl.GetPatch(2363).__Gen_Wrap_422(c);
			}
			return 0.3f * c.r + 0.59f * c.g + 0.11f * c.b;
		}

		public static Color LerpRGB(Color a, Color b, float t)
		{
			if (WrappersManagerImpl.IsPatched(2364))
			{
				return WrappersManagerImpl.GetPatch(2364).__Gen_Wrap_423(a, b, t);
			}
			return new Color(Mathf.Lerp(a.r, b.r, t), Mathf.Lerp(a.g, b.g, t), Mathf.Lerp(a.b, b.b, t), a.a);
		}
	}
}
