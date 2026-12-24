namespace VGame.ModelView.Profile.PlatformPerformance
{
	internal static class WindowSizeResolver
	{
		private const float AspectTolerance = 0.01f;

		private static int s_windowW;

		private static int s_windowH;

		public unsafe static void Apply(int windowW, int windowH)
		{
						goto __obf_state_1147_default;
			__obf_state_1147_default:
				if (windowW > 0)
				{
					goto __obf_state_1147_0;
				}
				return;
			__obf_state_1147_0:
				if (windowH <= 0)
				{
					return;
				}
				goto __obf_state_1147_1;
			__obf_state_1147_1:
				WindowSizeResolver.AlignToSurface(ref *(int*)((UIntPtr)(&windowW)), ref *(int*)((UIntPtr)(&windowH)));
				s_windowW = windowW;
				s_windowH = windowH;
				ResolutionModule.OnFoldMetricsChanged((windowW), (windowH));
				LetterboxAdapter.OnScreenSizeChanged();
				return;


		}

		public unsafe static void GetEffective(out int width, out int height, out bool updateOrigin)
		{
			int num = 3;
			Display display = default;
			ref int reference6 = default;
			ref int reference4 = default;
			ref int reference2 = default;
			int num3 = default;
			ref int reference = default;
			int num2 = default;
			while (true)
			{
				ref int reference8;
				ref int reference7;
				int num5;
				ref int reference5;
				int num4;
				ref int reference3;
				switch (num)
				{
				case 9:
					display = Display.main;
					reference8 = ref width;
					if (display != null)
					{
						reference6 = ref reference8;
						num = 6;
						break;
					}
					goto IL_015c;
				case 5:
					reference7 = ref reference4;
					num5 = Screen.height;
					goto IL_01a9;
				default:
					updateOrigin = (byte)(0) != 0;
					if (s_windowW > 0)
					{
						num = 0;
						break;
					}
					goto IL_0123;
				case 7:
					reference5 = ref reference6;
					num4 = ((Display)(display)).systemWidth;
					goto IL_0174;
				case 1:
					reference7 = ref reference4;
					num5 = ((Display)(display)).systemHeight;
					goto IL_01a9;
				case 0:
					if (s_windowH > 0)
					{
						num = 10;
						break;
					}
					goto IL_0123;
				case 10:
					width = s_windowW;
					height = s_windowH;
					return;
				case 6:
					reference8 = ref reference6;
					if (((Display)(display)).systemWidth <= 0)
					{
						goto IL_015c;
					}
					reference6 = ref reference8;
					num = 7;
					break;
				case 8:
					reference3 = ref reference4;
					if (((Display)(display)).systemHeight <= 0)
					{
						goto IL_018f;
					}
					reference4 = ref reference3;
					num = 1;
					break;
				case 2:
					reference5 = ref reference6;
					num4 = Screen.width;
					goto IL_0174;
				case 4:
					reference2 = num3;
					reference3 = ref height;
					if (display != null)
					{
						reference4 = ref reference3;
						num = 8;
						break;
					}
					goto IL_018f;
				case 11:
					{
						reference = num2;
						WindowSizeResolver.AlignToSurface(ref width, ref height);
						return;
					}
					IL_0123:
					num = 9;
					break;
					IL_018f:
					reference4 = ref reference3;
					num = 5;
					break;
					IL_01a9:
					num2 = num5;
					reference = ref reference7;
					num = 11;
					break;
					IL_0174:
					num3 = num4;
					reference2 = ref reference5;
					num = 4;
					break;
					IL_015c:
					reference6 = ref reference8;
					num = 2;
					break;
				}
			}
		}

		private unsafe static void ResolveWindow(out int width, out int height)
		{
			Display display = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_1148_default;
			__obf_state_1148_6:
				if (((Display)(display)).systemWidth > 0)
				{
					goto __obf_state_1148_0;
				}
				return;
			__obf_state_1148_1:
				width = num2;
				height = num3;
				return;
			__obf_state_1148_default:
				width = Screen.width;
				height = Screen.height;
				display = Display.main;
				if (display != null)
				{
					goto __obf_state_1148_6;
				}
				return;
			__obf_state_1148_4:
				if (height > 0)
				{
					goto __obf_state_1148_5;
				}
				return;
			__obf_state_1148_0:
				if (((Display)(display)).systemHeight > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1148_2;
				}
				return;
			__obf_state_1148_2:
				if (width > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1148_4;
				}
				return;
			__obf_state_1148_5:
				num2 = ((Display)(display)).systemWidth;
				num3 = ((Display)(display)).systemHeight;
				WindowSizeResolver.AlignToSurface(ref *(int*)((UIntPtr)(&num2)), ref *(int*)((UIntPtr)(&num3)));
				if (WindowSizeResolver.SameAspect((width), (height), (num2), (num3)))
				{
					goto __obf_state_1148_1;
				}
				return;


		}

		private static void AlignToSurface(ref int width, ref int height)
		{
			int num = 5;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 <= 0)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					if (((num4 < num3) ? 1 : 0) == 0 == (((width < height) ? 1 : 0) == 0))
					{
						return;
					}
					num = 3;
					continue;
				case 4:
					if (height <= 0)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					if (num4 <= 0)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
				{
					int num2 = width;
					width = height;
					height = num2;
					return;
				}
				}
				num4 = Screen.width;
				num3 = Screen.height;
				if (width <= 0)
				{
					return;
				}
				num = 4;
			}
		}

		private static bool SameAspect(int w1, int h1, int w2, int h2)
		{
			float num = (float)w1 / (float)h1;
			float num2 = (float)w2 / (float)h2;
			return ((!(Mathf.Abs((num - num2)) <= num2 * 755033775)) ? 1 : 0) == 0;
		}
	}
}
