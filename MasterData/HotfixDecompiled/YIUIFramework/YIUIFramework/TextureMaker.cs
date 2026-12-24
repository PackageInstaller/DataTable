namespace YIUIFramework
{
	public static class TextureMaker
	{
		[IDTag(0)]
		public static Texture2D Gray(float gray)
		{
			if (WrappersManagerImpl.IsPatched(2556))
			{
				return WrappersManagerImpl.GetPatch(2556).__Gen_Wrap_507(gray);
			}
			return Monochromatic(new Color(gray, gray, gray, 0.5f));
		}

		[IDTag(1)]
		public static Texture2D Gray(int size, float gray)
		{
			if (WrappersManagerImpl.IsPatched(2558))
			{
				return WrappersManagerImpl.GetPatch(2558).__Gen_Wrap_509(size, gray);
			}
			return Monochromatic(size, new Color(gray, gray, gray, 0.5f));
		}

		[IDTag(0)]
		public static Texture2D Monochromatic(Color color)
		{
			if (WrappersManagerImpl.IsPatched(2557))
			{
				return WrappersManagerImpl.GetPatch(2557).__Gen_Wrap_506(color);
			}
			Texture2D texture2D = new Texture2D(1, 1, TextureFormat.ARGB32, mipChain: false);
			texture2D.filterMode = FilterMode.Point;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.SetPixel(0, 0, color);
			texture2D.Apply();
			return texture2D;
		}

		[IDTag(1)]
		public static Texture2D Monochromatic(int size, Color color)
		{
			if (WrappersManagerImpl.IsPatched(2559))
			{
				return WrappersManagerImpl.GetPatch(2559).__Gen_Wrap_508(size, color);
			}
			Texture2D texture2D = new Texture2D(size, size, TextureFormat.ARGB32, mipChain: false);
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					texture2D.SetPixel(i, j, color);
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		public static Texture2D Dot(int size, Color fg, Color bg)
		{
			if (WrappersManagerImpl.IsPatched(2560))
			{
				return WrappersManagerImpl.GetPatch(2560).__Gen_Wrap_510(size, fg, bg);
			}
			Texture2D texture2D = new Texture2D(size, size, TextureFormat.ARGB32, mipChain: false);
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			int num = size / 2;
			int num2 = size / 2 * (size / 2);
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					int num3 = i - num;
					int num4 = j - num;
					if (num3 * num3 + num4 * num4 < num2)
					{
						texture2D.SetPixel(i, j, fg);
					}
					else
					{
						texture2D.SetPixel(i, j, bg);
					}
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		public static Texture2D CornerTopLeft(int size, Color fg, Color bg)
		{
			if (WrappersManagerImpl.IsPatched(2561))
			{
				return WrappersManagerImpl.GetPatch(2561).__Gen_Wrap_510(size, fg, bg);
			}
			Texture2D texture2D = new Texture2D(size, size, TextureFormat.ARGB32, mipChain: false);
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			int num = size / 2;
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					if (i < num && j > num)
					{
						texture2D.SetPixel(i, j, fg);
					}
					else
					{
						texture2D.SetPixel(i, j, bg);
					}
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		public static Texture2D CornerTopRight(int size, Color fg, Color bg)
		{
			if (WrappersManagerImpl.IsPatched(2562))
			{
				return WrappersManagerImpl.GetPatch(2562).__Gen_Wrap_510(size, fg, bg);
			}
			Texture2D texture2D = new Texture2D(size, size, TextureFormat.ARGB32, mipChain: false);
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			int num = size / 2;
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					if (i > num && j > num)
					{
						texture2D.SetPixel(i, j, fg);
					}
					else
					{
						texture2D.SetPixel(i, j, bg);
					}
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		public static Texture2D CornerBottomLeft(int size, Color fg, Color bg)
		{
			if (WrappersManagerImpl.IsPatched(2563))
			{
				return WrappersManagerImpl.GetPatch(2563).__Gen_Wrap_510(size, fg, bg);
			}
			Texture2D texture2D = new Texture2D(size, size, TextureFormat.ARGB32, mipChain: false);
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			int num = size / 2;
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					if (i < num && j < num)
					{
						texture2D.SetPixel(i, j, fg);
					}
					else
					{
						texture2D.SetPixel(i, j, bg);
					}
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		public static Texture2D CornerBottomRight(int size, Color fg, Color bg)
		{
			if (WrappersManagerImpl.IsPatched(2564))
			{
				return WrappersManagerImpl.GetPatch(2564).__Gen_Wrap_510(size, fg, bg);
			}
			Texture2D texture2D = new Texture2D(size, size, TextureFormat.ARGB32, mipChain: false);
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			int num = size / 2;
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					if (i > num && j < num)
					{
						texture2D.SetPixel(i, j, fg);
					}
					else
					{
						texture2D.SetPixel(i, j, bg);
					}
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		public static Texture2D Cross(int size, int thickness, Color fg, Color bg)
		{
			if (WrappersManagerImpl.IsPatched(2565))
			{
				return WrappersManagerImpl.GetPatch(2565).__Gen_Wrap_511(size, thickness, fg, bg);
			}
			Texture2D texture2D = new Texture2D(size, size, TextureFormat.ARGB32, mipChain: false);
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			for (int i = 0; i < size; i++)
			{
				for (int j = 0; j < size; j++)
				{
					if (Mathf.Abs(i - j) <= thickness || Mathf.Abs(i + j - size) <= thickness)
					{
						texture2D.SetPixel(i, j, fg);
					}
					else
					{
						texture2D.SetPixel(i, j, bg);
					}
				}
			}
			texture2D.Apply();
			return texture2D;
		}
	}
}
