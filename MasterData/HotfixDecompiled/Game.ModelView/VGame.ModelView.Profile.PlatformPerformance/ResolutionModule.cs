namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class ResolutionModule
	{
		private static int _originScreenWidth = 1920;

		private static int _originScreenHeight = 1080;

		private static bool s_originSampled;

		private static bool s_windowOriginLocked;

		private const float OriginAspectTolerance = 0.01f;

		private static int s_windowTargetWidth;

		private static int s_windowTargetHeight;

		private static bool s_hasLastApplied;

		private static ResolutionQuality s_lastQuality = (ResolutionQuality)(0);

		private static ResolutionMode s_lastMode = (ResolutionMode)ExprUtility.Multiply((-1691519837), (0));

		private static int s_lastOriginWidth;

		private static int s_lastOriginHeight;

		public static bool HasSampledOrigin => s_originSampled;

		public static int OriginScreenWidth
		{
			get
			{
				return _originScreenWidth;
			}
			set
			{
				_originScreenWidth = value;
			}
		}

		public static int OriginScreenHeight
		{
			get
			{
				return _originScreenHeight;
			}
			set
			{
				_originScreenHeight = value;
			}
		}

		public static bool HasWindowedTarget
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return s_windowTargetHeight > 0;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((s_windowTargetWidth <= 0) ? 2 : 0);
				}
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		public static void RegisterHooks()
		{
			UnityEngine.Rendering.Universal.RenderManager.OnAwake -= (Action)(new Action(OnAwake));
			UnityEngine.Rendering.Universal.RenderManager.OnAwake += (Action)(new Action(OnAwake));
		}

		private static void OnAwake()
		{
			ResolutionModule.SampleOriginScreenSize();
		}

		public static void SampleOriginScreenSize()
		{
			if (s_windowOriginLocked)
			{
				return;
			}
			int num = 7;
			int num6 = default;
			int num7 = default;
			object obj4 = default;
			int num13 = default;
			int num15 = default;
			int num17 = default;
			object obj2 = default;
			int num11 = default;
			int num10 = default;
			object obj6 = default;
			int num20 = default;
			int num22 = default;
			int num24 = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				object obj3;
				int num12;
				int num14;
				int num16;
				int num18;
				object obj7;
				int num25;
				int num26;
				int num27;
				switch (num)
				{
				default:
					num6 = 0;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					num6 = ((Display)(Display.main)).systemWidth;
					num7 = ((Display)(Display.main)).systemHeight;
					if (num6 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_0128;
				case 0:
					obj3 = obj4;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = 0;
					goto IL_022a;
				case 6:
					if (num7 > 0)
					{
						goto IL_00f4;
					}
					goto IL_0128;
				case 5:
					obj7 = obj2;
					num25 = num11;
					num26 = num10;
					num27 = ((Display)(Display.main)).systemWidth;
					goto IL_01f1;
				case 3:
					obj7 = obj2;
					num25 = num11;
					num26 = num10;
					num27 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01f1;
				case 9:
				{
					object obj5 = obj6;
					int num19 = num20;
					int num21 = num22;
					int num23 = num24;
					if (Display.main == null)
					{
						num17 = num23;
						num15 = num21;
						num13 = num19;
						obj4 = obj5;
						num = 0;
					}
					else
					{
						num17 = num23;
						num15 = num21;
						num13 = num19;
						obj4 = obj5;
						num = 2;
					}
					break;
				}
				case 4:
					num6 = Screen.width;
					num7 = Screen.height;
					goto IL_00f4;
				case 2:
					obj3 = obj4;
					num12 = num13;
					num14 = num15;
					num16 = num17;
					num18 = ((Display)(Display.main)).systemHeight;
					goto IL_022a;
				case 1:
				{
					_originScreenWidth = num6;
					_originScreenHeight = num7;
					s_originSampled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					int num8 = num6;
					int num9 = num7;
					if (Display.main == null)
					{
						num10 = num9;
						num11 = num8;
						obj2 = "[Resolution] SampleOrigin origin={0}x{1} system={2}x{3} screen={4}x{5} mode={6} window={7}";
						num = 3;
					}
					else
					{
						num10 = num9;
						num11 = num8;
						obj2 = "[Resolution] SampleOrigin origin={0}x{1} system={2}x{3} screen={4}x{5} mode={6} window={7}";
						num = 5;
					}
					break;
				}
				case 8:
					{
						UnityEngine.Debug.LogWarning((ZString.Format((string)(obj), (num2), (num3), (num4), (num5), (Screen.width), (Screen.height), (FullScreenMode)((int)Screen.fullScreenMode), (string)(ResolutionModule.DescribeWindowForLog()))));
						return;
					}
					IL_022a:
					num5 = num18;
					num4 = num16;
					num3 = num14;
					num2 = num12;
					obj = obj3;
					num = 8;
					break;
					IL_0128:
					num = 4;
					break;
					IL_01f1:
					num24 = num27;
					num22 = num26;
					num20 = num25;
					obj6 = obj7;
					num = 9;
					break;
					IL_00f4:
					num = 1;
					break;
				}
			}
		}

		private static string DescribeWindowForLog()
		{
			return "n/a";
		}

		public static bool IsWindowedDisplayMode(FullScreenMode mode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return mode == (FullScreenMode)2;
				case 1:
					return (byte)(1) != 0;
				}
				num = ((mode != (FullScreenMode)3) ? 2 : 1);
			}
		}

		public static void ApplyWindowedTarget(int width, int height)
		{
			s_windowTargetWidth = width;
			s_windowTargetHeight = height;
			float num = ResolutionModule.RefreshWindowedRenderScale();
			Log.LogInfo((string)(ZString.Format((string)("[Resolution] 窗口化改用 renderScale target={0}x{1} screen={2}x{3} factor={4:F3} mode={5} window={6}"), (width), (height), (Screen.width), (Screen.height), (num), (FullScreenMode)((int)Screen.fullScreenMode), (string)(ResolutionModule.DescribeWindowForLog()))));
		}

		public static void ClearWindowedTarget()
		{
			s_windowTargetWidth = 0;
			s_windowTargetHeight = 0;
			RenderScaleSetting.SetWindowResolutionFactor((1908845755));
		}

		public static float RefreshWindowedRenderScale()
		{
			int num4 = default;
			int num3 = default;
						goto __obf_state_1149_default;
			__obf_state_1149_3:
				if (num4 > 0)
				{
					goto __obf_state_1149_1;
				}
				goto IL_0091;
			__obf_state_1149_default:
				if (!ResolutionModule.HasWindowedTarget)
				{
					return 1908845755;
				}
				goto __obf_state_1149_2;
			__obf_state_1149_2:
				num3 = Screen.width;
				num4 = Screen.height;
				if (num3 > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1149_3;
				}
				goto IL_0091;
			__obf_state_1149_1:
				{
					float num2 = (float)s_windowTargetWidth * (float)s_windowTargetHeight / ExprUtility.Multiply((num3), (num4));
					float num5 = Mathf.Min((1908845755), (Mathf.Sqrt((num2))));
					RenderScaleSetting.SetWindowResolutionFactor((num5));
					return num5;
				}
			IL_0091:
				return 1908845755;


		}

		public static void RecordLastApplied(ResolutionQuality quality, ResolutionMode mode, int originW, int originH)
		{
			s_lastQuality = quality;
			s_lastMode = mode;
			s_lastOriginWidth = originW;
			s_lastOriginHeight = originH;
			s_hasLastApplied = (byte)(1) != 0;
		}

		public static void ReapplyLast()
		{
			if (s_hasLastApplied)
			{
				switch (0)
				{
				}
				ResolutionSetting.SetResolution((ResolutionQuality)((int)s_lastQuality), (ResolutionMode)((int)s_lastMode), (s_lastOriginWidth), (s_lastOriginHeight));
			}
		}

		public static void SetSimulatedOrigin(int width, int height)
		{
						goto __obf_state_1150_default;
			__obf_state_1150_default:
				if (width <= 0)
				{
					return;
				}
				goto __obf_state_1150_1;
			__obf_state_1150_1:
				if (height <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1150_0;
			__obf_state_1150_0:
				s_originSampled = (byte)(1) != 0;
				s_windowOriginLocked = (byte)(1) != 0;
				_originScreenWidth = width;
				_originScreenHeight = height;
				PerformanceManager.ReApplyCustomSetting((PerformanceType)(8));
				Log.LogInfo((string)(ZString.Format((string)("[DeviceSim][Resolution] origin={0}x{1}"), (width), (height))));
				return;


		}

		public static void ClearSimulatedOrigin()
		{
			s_windowOriginLocked = (byte)(0) != 0;
			ResolutionModule.SampleOriginScreenSize();
			PerformanceManager.ReApplyCustomSetting((PerformanceType)(8));
		}

		public static bool ShouldAdoptOrigin(int width, int height)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					if (height <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_003d;
					}
					num = 6;
					break;
				case 6:
					if (width == _originScreenWidth)
					{
						num = 2;
						break;
					}
					goto IL_0035;
				case 2:
					if (height == _originScreenHeight)
					{
						num = 4;
						break;
					}
					goto IL_0035;
				case 8:
					return (byte)(0) != 0;
				default:
					if (width > 0)
					{
						num = 1;
						break;
					}
					goto IL_003d;
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((!ResolutionModule.IsUniformDownscale((width), (height), (_originScreenWidth), (_originScreenHeight))) ? 7 : 8);
					break;
				case 7:
					{
						return (byte)(1) != 0;
					}
					IL_0035:
					num = 0;
					break;
					IL_003d:
					num = 5;
					break;
				}
			}
		}

		internal static bool IsUniformDownscale(int width, int height, int originW, int originH)
		{
						goto __obf_state_1151_default;
			__obf_state_1151_default:
				if (originW > 0)
				{
					goto __obf_state_1151_8;
				}
				goto IL_00ad;
			__obf_state_1151_7:
				return (byte)(0) != 0;
			__obf_state_1151_5:
				if (width > 0)
				{
					goto __obf_state_1151_6;
				}
				goto IL_00ad;
			__obf_state_1151_6:
				if (height > 0)
				{
					goto __obf_state_1151_2;
				}
				goto IL_00ad;
			__obf_state_1151_0:
				return (byte)(0) != 0;
			__obf_state_1151_2:
				if (width <= originW)
				{
					goto __obf_state_1151_4;
				}
				goto IL_00cc;
			__obf_state_1151_4:
				if (height <= originH)
				{
					goto __obf_state_1151_1;
				}
				goto IL_00cc;
			__obf_state_1151_8:
				if (originH > 0)
				{
					goto __obf_state_1151_5;
				}
				goto IL_00ad;
			__obf_state_1151_1:
				{
					float num2 = (float)originW / (float)originH;
					return ((!(Mathf.Abs((ExprUtility.Divide((width), (height)) - num2)) <= num2 * 755033775)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				}
			IL_00ad:
				goto __obf_state_1151_0;
			IL_00cc:
				goto __obf_state_1151_7;


		}

		public static void OnFoldMetricsChanged(int width, int height)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!ResolutionModule.ShouldAdoptOrigin((width), (height)))
					{
						return;
					}
					break;
				case 1:
					s_originSampled = (byte)(1) != 0;
					s_windowOriginLocked = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_originScreenWidth = width;
					_originScreenHeight = height;
					PerformanceManager.ReApplyCustomSetting((PerformanceType)(8));
					Log.LogInfo((string)(ZString.Format((string)("[FoldScreen][Resolution] window={0}x{1} quality={2}"), (width), (height), (ResolutionQuality)((int)s_lastQuality))));
					return;
				}
				num = 1;
			}
		}
	}
}
