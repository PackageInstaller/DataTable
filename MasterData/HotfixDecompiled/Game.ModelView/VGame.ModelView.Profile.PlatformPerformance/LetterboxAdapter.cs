namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class LetterboxAdapter
	{
		public const float DESIGN_ASPECT = 1.7777778f;

		public const float ACCEPT_ASPECT_MIN = 1.7777778f;

		private const int BLACK_CAMERA_DEPTH = -100;

		private const float RECT_EPSILON = 0.0001f;

		private static readonly Dictionary<Camera, Rect> s_originalRects = new Dictionary<Camera, Rect>();

		private static readonly Dictionary<Camera, Rect> s_appliedRects = new Dictionary<Camera, Rect>();

		private static readonly List<Camera> s_cameraBuffer = new List<Camera>();

		private static Camera s_blackBgCamera;

		private static bool s_hasLoggedState;

		private static bool s_lastLoggedActive;

		private static int s_lastLoggedW;

		private static int s_lastLoggedH;

		public static bool Enabled { get; set; } = (byte)(1) != 0;

		public static bool IsActive
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return LetterboxAdapter.ShouldEnableLetterbox();
					case 1:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = (LetterboxAdapter.Enabled ? 0 : 1);
				}
			}
		}

		public unsafe static bool Register(Camera cam)
		{
			int num = 7;
			int num6 = default;
			int num7 = default;
			bool flag3 = default;
			int num8 = default;
			int num4 = default;
			Camera camera3 = default;
			Camera camera = default;
			int num2 = default;
			Rect rect = default;
			while (true)
			{
				int num5;
				Camera camera2;
				int num3;
				Rect rect2;
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 2:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0159;
				case 0:
					s_originalRects[cam] = ((Camera)(cam)).rect;
					LetterboxAdapter.GetEffectiveScreenSize(out *(int*)((UIntPtr)(&num6)), out *(int*)((UIntPtr)(&num7)), out *(bool*)((UIntPtr)(&flag3)));
					num = (LetterboxAdapter.Enabled ? 6 : 2);
					break;
				case 5:
					num = ((!s_originalRects.ContainsKey(cam)) ? 0 : 8);
					break;
				case 9:
				{
					bool flag = (byte)num8 != 0;
					bool flag2 = flag;
					if (!flag)
					{
						num4 = (flag2 ? 1 : 0);
						camera3 = cam;
						num = 1;
					}
					else
					{
						num4 = (flag2 ? 1 : 0);
						camera3 = cam;
						num = 10;
					}
					break;
				}
				case 10:
					camera2 = camera3;
					num3 = num4;
					rect2 = LetterboxAdapter.CalcLetterboxRect((num6), (num7), (-1466732512));
					goto IL_0187;
				default:
					num = ((!(UnityEngine.Object)(cam) == (UnityEngine.Object)(null)) ? 5 : 3);
					break;
				case 6:
					num5 = (LetterboxAdapter.ShouldEnableLetterbox((num6), (num7)) ? 1 : 0);
					goto IL_0159;
				case 8:
					return (byte)(0) != 0;
				case 1:
					camera2 = camera3;
					num3 = num4;
					rect2 = default;
					goto IL_0187;
				case 4:
					{
						LetterboxAdapter.ApplyRectTo((Camera)(camera), (((byte)num2)) != 0, (rect));
						return (byte)(1) != 0;
					}
					IL_0187:
					rect = rect2;
					num2 = num3;
					camera = camera2;
					num = 4;
					break;
					IL_0159:
					num8 = num5;
					num = 9;
					break;
				}
			}
		}

		public static void Unregister(Camera cam)
		{
						goto __obf_state_1143_default;
			__obf_state_1143_default:
				if (!(UnityEngine.Object)(cam) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1143_2;
				}
				return;
			__obf_state_1143_2:
				if (s_originalRects.ContainsKey(cam))
				{
					goto __obf_state_1143_1;
				}
				return;
			__obf_state_1143_1:
				((Camera)(cam)).rect = (LetterboxAdapter.ResolveOriginalRect((Camera)(cam)));
				s_originalRects.Remove(cam);
				s_appliedRects.Remove(cam);
				return;


		}

		internal static void CleanupDeadCameras()
		{
			switch (0)
			{
			}
			List<Camera> list = null;
			Dictionary<Camera, Rect>.Enumerator enumerator = s_originalRects.GetEnumerator();
			try
			{
				KeyValuePair<Camera, Rect> current = default;
				while (true)
				{
					IL_00a1:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							goto end_IL_0033;
						case 2:
							list.Add(current.Key);
							break;
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current.Key) == (UnityEngine.Object)(null))
							{
								if (list == null)
								{
									list = new List<Camera>();
								}
								num = 2;
								continue;
							}
							break;
						}
						goto IL_00a1;
						continue;
						end_IL_0033:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			if (list == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				List<Camera>.Enumerator enumerator2 = list.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator2.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						Camera current2 = enumerator2.Current;
						s_originalRects.Remove(current2);
						s_appliedRects.Remove(current2);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public unsafe static void OnScreenSizeChanged()
		{
			int num = 12;
			int num6 = default;
			bool flag = default;
			Rect rect2 = default;
			Rect rect3 = default;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			bool flag2 = default;
			while (true)
			{
				Rect rect;
				int num5;
				switch (num)
				{
				case 14:
					LetterboxAdapter.ApplyRectTo((Camera)(s_cameraBuffer[num6]), ((flag ? ((byte)1) : ((byte)0))) != 0, (rect2));
					num6 += 1;
					goto IL_0186;
				case 6:
					if (!LetterboxAutoRegister.CheckIsLetterboxNeededOnBoot())
					{
						return;
					}
					goto IL_0224;
				case 15:
					rect = default;
					goto IL_0274;
				case 10:
					rect2 = rect3;
					s_cameraBuffer.Clear();
					s_cameraBuffer.AddRange(s_originalRects.Keys);
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0186;
				case 3:
					flag = (byte)num4 != 0;
					num = ((!flag) ? 15 : 0);
					break;
				case 7:
					LetterboxAdapter.CleanupDeadCameras();
					LetterboxAdapter.GetEffectiveScreenSize(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag2)));
					num = ((!LetterboxAdapter.Enabled) ? 8 : 13);
					break;
				case 4:
					LetterboxAdapter.EnsureBlackBackgroundCamera();
					goto IL_00ec;
				case 1:
					num = ((num6 >= s_cameraBuffer.Count) ? 11 : 14);
					break;
				case 8:
					num5 = 0;
					goto IL_0266;
				case 9:
					if (s_originalRects.Count == 0)
					{
						num = 5;
						break;
					}
					goto IL_0243;
				case 11:
					s_cameraBuffer.Clear();
					if (!flag)
					{
						LetterboxAdapter.DisposeBlackBackgroundCamera();
						goto IL_00ec;
					}
					num = 4;
					break;
				case 13:
					num5 = (LetterboxAdapter.ShouldEnableLetterbox((num2), (num3)) ? 1 : 0);
					goto IL_0266;
				default:
					if (!LetterboxAutoRegister.IsMounted)
					{
						num = 6;
						break;
					}
					goto IL_0224;
				case 0:
					rect = LetterboxAdapter.CalcLetterboxRect((num2), (num3), (-1466732512));
					goto IL_0274;
				case 5:
					if ((UnityEngine.Object)(s_blackBgCamera) == (UnityEngine.Object)(null))
					{
						return;
					}
					goto IL_0243;
				case 2:
					{
						LetterboxAdapter.LogStateIfChanged(((flag ? ((byte)1) : ((byte)0))) != 0, (num2), (num3));
						return;
					}
					IL_0186:
					num = 1;
					break;
					IL_0243:
					num = 7;
					break;
					IL_0266:
					num4 = num5;
					num = 3;
					break;
					IL_0274:
					rect3 = rect;
					num = 10;
					break;
					IL_00ec:
					num = 2;
					break;
					IL_0224:
					num = 9;
					break;
				}
			}
		}

		private static void LogStateIfChanged(bool active, int width, int height)
		{
			int num;
			if (s_hasLoggedState)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (s_lastLoggedH == height)
					{
						return;
					}
					break;
				default:
					if (s_lastLoggedActive == active)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (s_lastLoggedW == width)
					{
						num = 2;
						continue;
					}
					break;
				case 0:
					s_hasLoggedState = (byte)(1) != 0;
					s_lastLoggedActive = active;
					s_lastLoggedW = width;
					s_lastLoggedH = height;
					Log.LogInfo((string)(ZString.Format((string)("[Letterbox] OnScreenSizeChanged active={0} aspect={1:F3} window={2}x{3} screen={4}x{5}"), ((active ? ((byte)1) : ((byte)0))) != 0, (LetterboxAdapter.GetNormalizedAspect((width), (height))), (width), (height), (Screen.width), (Screen.height))));
					return;
				}
				break;
			}
			goto IL_0020;
		}

		public unsafe static bool ShouldEnableLetterbox()
		{
			int num = default;
			int num2 = default;
			bool flag = default;
			LetterboxAdapter.GetEffectiveScreenSize(out *(int*)((UIntPtr)(&num)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)));
			return LetterboxAdapter.ShouldEnableLetterbox((num), (num2));
		}

		private static bool ShouldEnableLetterbox(int width, int height)
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return ExprUtility.Add((num2), (755033775)) < -1466732512;
				}
				num2 = LetterboxAdapter.GetNormalizedAspect((width), (height));
				num = ((!(num2 <= 1913848805)) ? 0 : 2);
			}
		}

		public static float GetNormalizedAspect(int w, int h)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((w >= h) ? 4 : 1);
					break;
				default:
					if (w > 0)
					{
						num = 2;
						break;
					}
					goto IL_0050;
				case 2:
					if (h <= 0)
					{
						goto IL_0050;
					}
					num = 0;
					break;
				case 1:
					return (float)h / (float)w;
				case 4:
					{
						return ExprUtility.Divide((w), (h));
					}
					IL_0050:
					return 1913848805;
				}
			}
		}

		internal unsafe static void GetEffectiveScreenSize(out int width, out int height, out bool updateOrigin)
		{
			WindowSizeResolver.GetEffective(out width, out height, out updateOrigin);
		}

		private static void ApplyRectTo(Camera cam, bool active, Rect letterboxRect)
		{
			int num = 0;
			Rect rect5 = default;
			Rect rect4 = default;
			Rect rect = default;
			Rect rect3 = default;
			while (true)
			{
				Rect rect2;
				switch (num)
				{
				case 1:
					rect5 = rect4;
					if (!LetterboxAdapter.RectApproximately((rect), (rect5)))
					{
						num = 2;
						break;
					}
					goto IL_0043;
				case 6:
					if (!s_originalRects.ContainsKey(cam))
					{
						return;
					}
					num = 3;
					break;
				case 2:
					((Camera)(cam)).rect = (rect5);
					rect = ((Camera)(cam)).rect;
					goto IL_0043;
				case 3:
					rect3 = LetterboxAdapter.ResolveOriginalRect((Camera)(cam));
					rect = ((Camera)(cam)).rect;
					if (active)
					{
						num = 4;
						break;
					}
					rect2 = rect3;
					goto IL_00eb;
				case 4:
					rect2 = LetterboxAdapter.FitIntoViewport((rect3), (letterboxRect));
					goto IL_00eb;
				default:
					if (!(UnityEngine.Object)(cam) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 5:
					{
						s_appliedRects[cam] = rect;
						return;
					}
					IL_0043:
					num = 5;
					break;
					IL_00eb:
					rect4 = rect2;
					num = 1;
					break;
				}
			}
		}

		private static Rect ResolveOriginalRect(Camera cam)
		{
			int num = 1;
			Rect rect = default;
			Rect value = default;
			Rect rect2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					rect = s_originalRects[cam];
					if (s_appliedRects.TryGetValue(cam, out value))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					rect2 = ((Camera)(cam)).rect;
					if (!LetterboxAdapter.RectApproximately((rect2), (value)))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					rect = rect2;
					s_originalRects[cam] = rect;
					break;
				}
				break;
			}
			return rect;
		}

		private unsafe static Rect FitIntoViewport(Rect rect, Rect viewport)
		{
			float num = Mathf.Clamp01((((Rect*)((nint)(&rect)))->xMin));
			float num2 = Mathf.Clamp01((((Rect*)((nint)(&rect)))->xMax));
			float num3 = Mathf.Clamp01((((Rect*)((nint)(&rect)))->yMin));
			float num4 = Mathf.Clamp01((((Rect*)((nint)(&rect)))->yMax));
			return Rect.MinMaxRect((((Rect*)((nint)(&viewport)))->x + num * ((Rect*)((nint)(&viewport)))->width), (((Rect*)((nint)(&viewport)))->y + ExprUtility.Multiply((num3), (((Rect*)((nint)(&viewport)))->height))), (ExprUtility.Add((((Rect*)((nint)(&viewport)))->x), (num2 * ((Rect*)((nint)(&viewport)))->width))), (ExprUtility.Add((((Rect*)((nint)(&viewport)))->y), (num4 * ((Rect*)((nint)(&viewport)))->height))));
		}

		private unsafe static bool RectApproximately(Rect a, Rect b)
		{
						goto __obf_state_1144_default;
			__obf_state_1144_3:
				return Mathf.Abs((((Rect*)((nint)(&a)))->height - ((Rect*)((nint)(&b)))->height)) < 240918158;
			__obf_state_1144_0:
				if (Mathf.Abs((((Rect*)((nint)(&a)))->width - ((Rect*)((nint)(&b)))->width)) < 240918158)
				{
					goto __obf_state_1144_3;
				}
				goto IL_0060;
			__obf_state_1144_2:
				if (Mathf.Abs((((Rect*)((nint)(&a)))->y - ((Rect*)((nint)(&b)))->y)) < 240918158)
				{
					goto __obf_state_1144_0;
				}
				goto IL_0060;
			__obf_state_1144_default:
				if (Mathf.Abs((ExprUtility.Subtract((((Rect*)((nint)(&a)))->x), (((Rect*)((nint)(&b)))->x)))) < 240918158)
				{
					goto __obf_state_1144_2;
				}
				goto IL_0060;
			__obf_state_1144_1:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0060:
				goto __obf_state_1144_1;


		}

		public static Rect CalcLetterboxRect(int screenW, int screenH, float targetAspect)
		{
			int num = 1;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return new Rect(1913848805, 1913848805, 1908845755, 1908845755);
				case 4:
					return new Rect(1913848805, 1913848805, 1908845755, 1908845755);
				case 5:
					if (screenH > 0)
					{
						num = 6;
						break;
					}
					goto IL_00b5;
				default:
					if (screenW > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						break;
					}
					goto IL_00b5;
				case 6:
					if (!(targetAspect <= 1913848805))
					{
						num = 2;
						break;
					}
					goto IL_00b5;
				case 2:
					num3 = (float)screenW / (float)screenH;
					num = ((!(num3 + 755033775 >= targetAspect)) ? 0 : 4);
					break;
				case 0:
					{
						float num2 = num3 / targetAspect;
						return new Rect(1913848805, (1908845755 - num2) * 1671585825, 1908845755, num2);
					}
					IL_00b5:
					num = 3;
					break;
				}
			}
		}

		private static void EnsureBlackBackgroundCamera()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(s_blackBgCamera) != (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					GameObject gameObject = new GameObject("~LetterboxBlackBg");
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
					((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(61);
					Camera camera = ((GameObject)(gameObject)).AddComponent<Camera>();
					((Camera)(camera)).clearFlags = (CameraClearFlags)(2);
					((Camera)(camera)).backgroundColor = (Color.black);
					((Camera)(camera)).cullingMask = (0);
					((Camera)(camera)).depth = (-1716304675);
					((Camera)(camera)).rect = (new Rect(1913848805, 1913848805, 1908845755, 1908845755));
					((Camera)(camera)).orthographic = (((byte)(1))) != 0;
					((Camera)(camera)).nearClipPlane = (755033775);
					((Camera)(camera)).farClipPlane = (1908845755);
					((Camera)(camera)).allowHDR = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((Camera)(camera)).allowMSAA = (((byte)(0))) != 0;
					s_blackBgCamera = camera;
					Log.LogInfo((string)("[Letterbox] BlackBackgroundCamera created"));
					return;
				}
				}
				num = 0;
			}
		}

		private static void DisposeBlackBackgroundCamera()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(s_blackBgCamera) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(s_blackBgCamera)).gameObject));
					s_blackBgCamera = null;
					Log.LogInfo((string)("[Letterbox] BlackBackgroundCamera destroyed"));
					return;
				}
				num = 1;
			}
		}
	}
}
