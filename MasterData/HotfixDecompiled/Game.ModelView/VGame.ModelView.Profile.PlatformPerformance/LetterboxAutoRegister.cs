namespace VGame.ModelView.Profile.PlatformPerformance
{
	public class LetterboxAutoRegister : MonoBehaviour
	{
		private static LetterboxAutoRegister _instance;

		private static bool _loggedSkipBootstrap;

		private static Camera[] s_cameraBuffer = new Camera[16];

		[Tooltip("扫描间隔（秒），0 = 不轮询，仅事件驱动")]
		public float ScanInterval = 1908845755;

		private float _nextScanTime;

		private int _lastScreenW;

		private int _lastScreenH;

		public static bool IsMounted => (UnityEngine.Object)(_instance) != (UnityEngine.Object)(null);

		public static bool ForceForSimulation { get; set; }

		public unsafe static void EnsureBootstrap()
		{
			int num = 0;
			int num3 = default;
			int num4 = default;
			bool flag = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					LetterboxAdapter.GetEffectiveScreenSize(out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num4)), out *(bool*)((UIntPtr)(&flag)));
					num2 = LetterboxAdapter.GetNormalizedAspect((num3), (num4));
					if (!LetterboxAutoRegister.CheckIsLetterboxNeededOnBoot())
					{
						if (_loggedSkipBootstrap)
						{
							return;
						}
						num = 3;
					}
					else
					{
						num = 1;
					}
					break;
				case 3:
					_loggedSkipBootstrap = (byte)(1) != 0;
					Log.LogInfo((string)(ZString.Format((string)("[Letterbox] 当前设备判定为普通手机，跳过 AutoRegister 挂载 aspect={0:F3} foldable={1} screen={2}x{3}"), (num2), ((FoldScreenStatusHolder.IsFoldableDevice ? ((byte)1) : ((byte)0))) != 0, (num3), (num4))));
					return;
				default:
					if (!(UnityEngine.Object)(_instance) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 1:
				{
					GameObject gameObject = new GameObject("~LetterboxAutoRegister");
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
					((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(61);
					_instance = ((GameObject)(gameObject)).AddComponent<LetterboxAutoRegister>();
					Log.LogInfo((string)(ZString.Format((string)("[Letterbox] AutoRegister mounted aspect={0:F3} foldable={1} unfolded={2} screen={3}x{4}"), (num2), ((FoldScreenStatusHolder.IsFoldableDevice ? ((byte)1) : ((byte)0))) != 0, ((FoldScreenStatusHolder.IsUnfolded ? ((byte)1) : ((byte)0))) != 0, (num3), (num4))));
					return;
				}
				}
			}
		}

		public static void EnsureBootstrapIfNeeded()
		{
						goto __obf_state_1145_default;
			__obf_state_1145_2:
				if (!LetterboxAutoRegister.CheckIsLetterboxNeededOnBoot())
				{
					return;
				}
				goto __obf_state_1145_0;
			__obf_state_1145_default:
				if ((UnityEngine.Object)(_instance) != (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1145_2;
			__obf_state_1145_0:
				LetterboxAutoRegister.EnsureBootstrap();
				return;


		}

		public unsafe static bool CheckIsLetterboxNeededOnBoot()
		{
			int num = default;
			int num2 = default;
			bool flag = default;
			LetterboxAdapter.GetEffectiveScreenSize(out *(int*)((UIntPtr)(&num)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)));
			return LetterboxAutoRegister.CheckIsLetterboxNeededOnBoot((num), (num2));
		}

		public static bool CheckIsLetterboxNeededOnBoot(int w, int h)
		{
			int num = 8;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 6:
					num2 = LetterboxAdapter.GetNormalizedAspect((w), (h));
					num = ((num2 > 1913848805) ? 1 : 5);
					break;
				case 0:
					if (h <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0094;
					}
					num = 6;
					break;
				case 7:
					return (byte)(1) != 0;
				case 1:
					return num2 < -1466732512;
				case 9:
					if (w > 0)
					{
						num = 0;
						break;
					}
					goto IL_0094;
				case 2:
					return (byte)(1) != 0;
				default:
					num = (LetterboxAutoRegister.ForceForSimulation ? 7 : 3);
					break;
				case 3:
					num = ((!FoldScreenStatusHolder.IsFoldableDevice) ? 9 : 2);
					break;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0094:
					num = 4;
					break;
				}
			}
		}

		private void OnDestroy()
		{
			switch (0)
			{
			}
			if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(this))
			{
				_instance = null;
			}
		}

		private unsafe void Start()
		{
			bool flag = default;
			LetterboxAdapter.GetEffectiveScreenSize(out _lastScreenW, out _lastScreenH, out *(bool*)((UIntPtr)(&flag)));
			LetterboxAutoRegister.ScanAndRegisterAll();
			LetterboxAdapter.OnScreenSizeChanged();
		}

		private unsafe void Update()
		{
			int num2 = default;
			int num3 = default;
			bool flag = default;
						goto __obf_state_1146_default;
			__obf_state_1146_0:
				_lastScreenW = num2;
				_lastScreenH = num3;
				if (flag)
				{
					goto __obf_state_1146_4;
				}
				goto IL_006e;
			__obf_state_1146_3:
				if (Time.unscaledTime >= _nextScanTime)
				{
					goto __obf_state_1146_2;
				}
				return;
			__obf_state_1146_1:
				LetterboxAutoRegister.ScanAndRegisterAll();
				LetterboxAdapter.OnScreenSizeChanged();
				return;
			__obf_state_1146_2:
				_nextScanTime = Time.unscaledTime + ScanInterval;
				LetterboxAutoRegister.ScanAndRegisterAll();
				LetterboxAdapter.OnScreenSizeChanged();
				return;
			__obf_state_1146_7:
				if (ScanInterval > 1913848805)
				{
					goto __obf_state_1146_3;
				}
				return;
			__obf_state_1146_4:
				ResolutionModule.OnFoldMetricsChanged((num2), (num3));
				goto IL_006e;
			__obf_state_1146_6:
				if (num3 == _lastScreenH)
				{
					goto __obf_state_1146_7;
				}
				goto IL_0125;
			__obf_state_1146_default:
				{
					LetterboxAdapter.GetEffectiveScreenSize(out *(int*)((UIntPtr)(&num2)), out *(int*)((UIntPtr)(&num3)), out *(bool*)((UIntPtr)(&flag)));
					if (num2 == _lastScreenW)
					{
						goto __obf_state_1146_6;
					}
					goto IL_0125;
				}
			IL_0125:
				goto __obf_state_1146_0;
			IL_006e:
				goto __obf_state_1146_1;


		}

		private static void ScanAndRegisterAll()
		{
			int num = 1;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num4 = Camera.GetAllCameras((s_cameraBuffer));
					num3 = 0;
					num2 = 0;
					goto IL_007f;
				case 0:
					s_cameraBuffer = new Camera[Mathf.NextPowerOfTwo((num5))];
					goto IL_0169;
				case 8:
					num3 += 1;
					goto IL_0114;
				case 6:
					Array.Clear(s_cameraBuffer, 0, num4);
					if (num3 > 0)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					Log.LogInfo((string)(ZString.Format((string)("[Letterbox] AutoRegister scanned, +{0} cameras, total={1}"), (num3), (num4))));
					return;
				case 5:
					camera = s_cameraBuffer[num2];
					if (LetterboxAutoRegister.IsEligible((Camera)(camera)))
					{
						num = 9;
						break;
					}
					goto IL_0114;
				default:
					LetterboxAdapter.CleanupDeadCameras();
					num5 = Camera.allCamerasCount;
					if (s_cameraBuffer.Length < num5)
					{
						num = 0;
						break;
					}
					goto IL_0169;
				case 4:
					num = ((num2 >= num4) ? 6 : 5);
					break;
				case 9:
					if (LetterboxAdapter.Register((Camera)(camera)))
					{
						num = 8;
						break;
					}
					goto IL_0114;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_007f;
					}
					IL_0114:
					num = 3;
					break;
					IL_0169:
					num = 7;
					break;
					IL_007f:
					num = 4;
					break;
				}
			}
		}

		private static bool IsEligible(Camera cam)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((UnityEngine.Object)(((Camera)(cam)).targetTexture) != (UnityEngine.Object)(null) ? 5 : 0);
					break;
				case 2:
					num = ((((UnityEngine.Object)(((UnityEngine.Component)(cam)).gameObject)).name == "~LetterboxBlackBg") ? 6 : 3);
					break;
				default:
					num = ((!(UnityEngine.Object)(cam) == (UnityEngine.Object)(null)) ? 2 : 4);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				}
			}
		}
	}
}
