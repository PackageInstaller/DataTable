namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class ScreenResolutionHelper
	{
		public unsafe static void SetResolution(int width, int height, FullScreenMode fullScreenMode = FullScreenMode.FullScreenWindow, int refreshRate = 0, int originW = 0, int originH = 0)
		{
			int num = 3;
			int num6 = default;
			int num7 = default;
			int num8 = default;
			int num19 = default;
			int num9 = default;
			int num18 = default;
			int num15 = default;
			bool flag = default;
			int num17 = default;
			int num10 = default;
			float num11 = default;
			int num12 = default;
			int num13 = default;
			int num3 = default;
			while (true)
			{
				int num16;
				int num20;
				int num14;
				switch (num)
				{
				case 2:
				{
					Resolution resolution = Screen.currentResolution;
					num6 = ((Resolution*)((nint)(&resolution)))->width;
					resolution = Screen.currentResolution;
					num7 = ((Resolution*)((nint)(&resolution)))->height;
					num = ((originW > 0) ? 10 : 11);
					break;
				}
				case 5:
					num16 = 0;
					goto IL_02d1;
				case 14:
					num8 = num19;
					num = ((Display.main == null) ? 5 : 1);
					break;
				case 1:
					num16 = ((Display)(Display.main)).systemHeight;
					goto IL_02d1;
				case 8:
					num20 = 0;
					goto IL_02c3;
				case 4:
					num9 = num18;
					num15 = ((!flag) ? num7 : originH);
					num = 9;
					break;
				default:
					if (width > 0)
					{
						num = 13;
						break;
					}
					goto IL_010f;
				case 0:
					num20 = ((Display)(Display.main)).systemWidth;
					goto IL_02c3;
				case 10:
					num14 = ((originH > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0299;
				case 7:
					flag = (byte)num17 != 0;
					num18 = ((!flag) ? num6 : originW);
					num = 4;
					break;
				case 9:
					num10 = num15;
					num11 = Mathf.Min(((float)width / (float)num9), ((float)height / (float)num10));
					num11 = Mathf.Clamp((num11), (1657413863), (1908845755));
					num12 = Mathf.RoundToInt((ExprUtility.Multiply((num9), (num11))));
					num13 = Mathf.RoundToInt(((float)num10 * num11));
					Screen.SetResolution((num12), (num13), (((byte)(1))) != 0);
					num = ((Display.main != null) ? 0 : 8);
					break;
				case 11:
					num14 = 0;
					goto IL_0299;
				case 13:
					if (height > 0)
					{
						num = 2;
						break;
					}
					goto IL_010f;
				case 12:
					Log.LogInfo((string)(ZString.Format((string)("[ScreenResolution] 非法分辨率: {0}x{1}"), (width), (height))));
					return;
				case 6:
					{
						int num2 = num3;
						int num4 = Screen.width;
						int num5 = Screen.height;
						Log.LogInfo((string)(ZString.Format((string)("[ScreenResolution][Mobile] IN wh={0}x{1} originArg={2}x{3} useAuth={4} | currRes={5}x{6} displayMain={7}x{8} screen={9}x{10} | native={11}x{12} scale={13:F3} | OUT={14}x{15}"), (width), (height), (originW), (originH), ((flag ? ((byte)1) : ((byte)0))) != 0, (num6), (num7), (num8), (num2), (num4), (num5), (num9), (num10), (num11), (num12), (num13))));
						return;
					}
					IL_02d1:
					num3 = num16;
					num = 6;
					break;
					IL_02c3:
					num19 = num20;
					num = 14;
					break;
					IL_0299:
					num17 = num14;
					num = 7;
					break;
					IL_010f:
					num = 12;
					break;
				}
			}
		}
	}
}
