namespace VGame.RenderCore
{
	public static class SoftwareOcclusionManager
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<SoftwareOcclusionData> <>9__29_0;

			internal bool <RemoveInvalidRegistrations>b__29_0(SoftwareOcclusionData data)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (((SoftwareOcclusionData)(data)).IsReady ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 1:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((!(UnityEngine.Object)(data) == (UnityEngine.Object)(null)) ? 0 : 1);
				}
			}
		}

		private static int s_lastStatisticsCameraId;

		private static readonly Dictionary<int, SoftwareOcclusionCameraContext> s_cameraContexts = new Dictionary<int, SoftwareOcclusionCameraContext>();

		private static readonly List<int> s_staleCameraContextIds = new List<int>();

		private static readonly HashSet<SoftwareOcclusionData> s_registeredData = new HashSet<SoftwareOcclusionData>();

		public const bool CompiledIn = true;

		private static bool s_subscribed;

		private static bool s_active = true;

		private static int s_revision;

		public static bool Active
		{
			get
			{
				return s_active;
			}
			set
			{
				int num = 3;
				bool flag = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						s_active = flag;
						num = (s_active ? 2 : 1);
						continue;
					case 1:
						SoftwareOcclusionManager.Unsubscribe();
						SoftwareOcclusionManager.DisposeCameraContexts();
						return;
					case 2:
						SoftwareOcclusionManager.Invalidate();
						SoftwareOcclusionManager.RefreshSubscription();
						return;
					}
					flag = value;
					if (s_active == flag)
					{
						return;
					}
					num = 0;
				}
			}
		}

		public static SoftwareOcclusionOccludeeQueryMode OccludeeQueryMode
		{
			get
			{
				int num = 1;
				SoftwareOcclusionData softwareOcclusionData = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (SoftwareOcclusionOccludeeQueryMode)(0);
					case 2:
						return ((SoftwareOcclusionData)(softwareOcclusionData)).OccludeeQueryMode;
					}
					softwareOcclusionData = SoftwareOcclusionManager.GetCurrentSceneSoftwareOcclusionData();
					num = ((UnityEngine.Object)(softwareOcclusionData) != (UnityEngine.Object)(null) ? 2 : 0);
				}
			}
			set
			{
				int num = 0;
				SoftwareOcclusionData softwareOcclusionData = default;
				while (true)
				{
					switch (num)
					{
					default:
						softwareOcclusionData = SoftwareOcclusionManager.GetCurrentSceneSoftwareOcclusionData();
						if ((UnityEngine.Object)(softwareOcclusionData) != (UnityEngine.Object)(null))
						{
							break;
						}
						return;
					case 1:
						((SoftwareOcclusionData)(softwareOcclusionData)).OccludeeQueryMode = (SoftwareOcclusionOccludeeQueryMode)((int)value);
						return;
					}
					num = 1;
				}
			}
		}

		public static bool SynchronousFallbackWhenHistoryInvalid
		{
			get
			{
				int num = 1;
				SoftwareOcclusionData softwareOcclusionData = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((SoftwareOcclusionData)(softwareOcclusionData)).SynchronousFallbackWhenHistoryInvalid;
					case 0:
						return (byte)(1) != 0;
					}
					softwareOcclusionData = SoftwareOcclusionManager.GetCurrentSceneSoftwareOcclusionData();
					num = ((!(UnityEngine.Object)(softwareOcclusionData) == (UnityEngine.Object)(null)) ? 2 : 0);
				}
			}
			set
			{
				int num = 0;
				SoftwareOcclusionData softwareOcclusionData = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						((SoftwareOcclusionData)(softwareOcclusionData)).SynchronousFallbackWhenHistoryInvalid = ((value ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					softwareOcclusionData = SoftwareOcclusionManager.GetCurrentSceneSoftwareOcclusionData();
					if ((UnityEngine.Object)(softwareOcclusionData) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		public static bool TryGetStatistics(Camera camera, out SoftwareOcclusionStatistics statistics)
		{
			SoftwareOcclusionCameraContext value = default;
			SoftwareOcclusionData softwareOcclusionData = default;
						goto __obf_state_68_default;
			__obf_state_68_6:
				if (((SoftwareOcclusionCameraContext)(value)).IsForOcclusionData((SoftwareOcclusionData)(softwareOcclusionData)))
				{
					goto __obf_state_68_0;
				}
				goto IL_0085;
			__obf_state_68_1:
				if ((UnityEngine.Object)(softwareOcclusionData) != (UnityEngine.Object)(null))
				{
					goto __obf_state_68_5;
				}
				goto IL_0085;
			__obf_state_68_2:
				if (s_cameraContexts.TryGetValue(((UnityEngine.Object)(camera)).GetInstanceID(), out value))
				{
					goto __obf_state_68_6;
				}
				goto IL_0085;
			__obf_state_68_default:
				softwareOcclusionData = SoftwareOcclusionManager.GetCurrentSoftwareOcclusionData();
				if (SoftwareOcclusionManager.Active)
				{
					goto __obf_state_68_1;
				}
				goto IL_0085;
			__obf_state_68_5:
				if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_68_2;
				}
				goto IL_0085;
			__obf_state_68_0:
				statistics = value.Statistics;
				return (byte)(1) != 0;
			__obf_state_68_3:
				{
					statistics = default;
					return (byte)(0) != 0;
				}
			IL_0085:
				goto __obf_state_68_3;


		}

		public static bool TryGetStatistics(SoftwareOcclusionData occlusionData, out SoftwareOcclusionStatistics statistics)
		{
			SoftwareOcclusionCameraContext value = default;
			SoftwareOcclusionData softwareOcclusionData = default;
						goto __obf_state_69_default;
			__obf_state_69_4:
				if (s_cameraContexts.TryGetValue(s_lastStatisticsCameraId, out value))
				{
					goto __obf_state_69_0;
				}
				goto IL_009c;
			__obf_state_69_default:
				softwareOcclusionData = SoftwareOcclusionManager.GetCurrentSoftwareOcclusionData();
				if (SoftwareOcclusionManager.Active)
				{
					goto __obf_state_69_3;
				}
				goto IL_009c;
			__obf_state_69_2:
				if ((UnityEngine.Object)(occlusionData) == (UnityEngine.Object)(softwareOcclusionData) && s_lastStatisticsCameraId != 0)
				{
					goto __obf_state_69_4;
				}
				goto IL_009c;
			__obf_state_69_3:
				if ((UnityEngine.Object)(occlusionData) != (UnityEngine.Object)(null))
				{
					goto __obf_state_69_2;
				}
				goto IL_009c;
			__obf_state_69_0:
				if (((SoftwareOcclusionCameraContext)(value)).IsForOcclusionData((SoftwareOcclusionData)(occlusionData)))
				{
					goto __obf_state_69_6;
				}
				goto IL_009c;
			__obf_state_69_6:
				statistics = value.Statistics;
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_69_5:
				{
					statistics = default;
					return (byte)(0) != 0;
				}
			IL_009c:
				goto __obf_state_69_5;


		}

		public static bool TryGetStatistics(out SoftwareOcclusionStatistics statistics)
		{
			SoftwareOcclusionData softwareOcclusionData = default;
			SoftwareOcclusionCameraContext value = default;
						goto __obf_state_70_default;
			__obf_state_70_default:
				softwareOcclusionData = SoftwareOcclusionManager.GetCurrentSoftwareOcclusionData();
				if (SoftwareOcclusionManager.Active)
				{
					goto __obf_state_70_5;
				}
				goto IL_00ad;
			__obf_state_70_2:
				if (s_cameraContexts.TryGetValue(s_lastStatisticsCameraId, out value))
				{
					goto __obf_state_70_4;
				}
				goto IL_00ad;
			__obf_state_70_5:
				if ((UnityEngine.Object)(softwareOcclusionData) != (UnityEngine.Object)(null) && s_lastStatisticsCameraId != 0)
				{
					goto __obf_state_70_2;
				}
				goto IL_00ad;
			__obf_state_70_4:
				if (((SoftwareOcclusionCameraContext)(value)).IsForOcclusionData((SoftwareOcclusionData)(softwareOcclusionData)))
				{
					goto __obf_state_70_1;
				}
				goto IL_00ad;
			__obf_state_70_1:
				statistics = value.Statistics;
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			__obf_state_70_0:
				{
					statistics = default;
					return (byte)(0) != 0;
				}
			IL_00ad:
				goto __obf_state_70_0;


		}

		public static void Invalidate()
		{
			s_revision += 1;
		}

		internal static void Register(SoftwareOcclusionData occlusionData)
		{
			if ((object)occlusionData == null)
			{
				return;
			}
						goto __obf_state_71_default;
			__obf_state_71_3:
				if (!((SoftwareOcclusionData)(occlusionData)).IsReady)
				{
					goto IL_00a3;
				}
				goto __obf_state_71_1;
			__obf_state_71_0:
				SoftwareOcclusionManager.Unregister((SoftwareOcclusionData)(occlusionData));
				return;
			__obf_state_71_1:
				if (((HashSet<SoftwareOcclusionData>)(s_registeredData)).Add((SoftwareOcclusionData)(occlusionData)) | SoftwareOcclusionManager.RemoveInvalidRegistrations())
				{
					SoftwareOcclusionManager.Invalidate();
				}
				goto __obf_state_71_2;
			__obf_state_71_default:
				if (!(UnityEngine.Object)(occlusionData) == (UnityEngine.Object)(null))
				{
					goto __obf_state_71_3;
				}
				goto IL_00a3;
			__obf_state_71_2:
				{
					SoftwareOcclusionManager.RefreshSubscription();
					return;
				}
			IL_00a3:
				goto __obf_state_71_0;


		}

		internal static void Unregister(SoftwareOcclusionData occlusionData)
		{
			if ((object)occlusionData == null)
			{
				return;
			}
						goto __obf_state_72_default;
			__obf_state_72_default:
				if (((HashSet<SoftwareOcclusionData>)(s_registeredData)).Remove((SoftwareOcclusionData)(occlusionData)) | SoftwareOcclusionManager.RemoveInvalidRegistrations())
				{
					goto __obf_state_72_0;
				}
				goto IL_003b;
			__obf_state_72_0:
				SoftwareOcclusionManager.Invalidate();
				SoftwareOcclusionManager.DisposeCameraContexts();
				goto IL_003b;
			__obf_state_72_2:
				{
					SoftwareOcclusionManager.RefreshSubscription();
					return;
				}
			IL_003b:
				goto __obf_state_72_2;


		}

		public unsafe static bool TryGetInstanceVisibility(Camera camera, StaticInstanceManager instanceManager, out NativeArray<byte> visibility, out int occludeeOffset)
		{
			SoftwareOcclusionData softwareOcclusionData = default;
			SoftwareOcclusionCameraContext value = default;
						goto __obf_state_73_default;
			__obf_state_73_3:
				if ((UnityEngine.Object)(instanceManager) != (UnityEngine.Object)(null))
				{
					goto __obf_state_73_0;
				}
				goto IL_004d;
			__obf_state_73_5:
				if ((UnityEngine.Object)(softwareOcclusionData) != (UnityEngine.Object)(null))
				{
					goto __obf_state_73_1;
				}
				goto IL_004d;
			__obf_state_73_1:
				if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_73_3;
				}
				goto IL_004d;
			__obf_state_73_0:
				if (s_cameraContexts.TryGetValue(((UnityEngine.Object)(camera)).GetInstanceID(), out value))
				{
					goto __obf_state_73_6;
				}
				goto IL_004d;
			__obf_state_73_6:
				return ((SoftwareOcclusionCameraContext)(value)).TryGetInstanceVisibility((SoftwareOcclusionData)(softwareOcclusionData), (StaticInstanceManager)(instanceManager), out visibility, out occludeeOffset);
			__obf_state_73_default:
				softwareOcclusionData = SoftwareOcclusionManager.GetCurrentSoftwareOcclusionData();
				if (SoftwareOcclusionManager.Active)
				{
					goto __obf_state_73_5;
				}
				goto IL_004d;
			__obf_state_73_4:
				{
					visibility = default;
					occludeeOffset = 0;
					return (byte)(0) != 0;
				}
			IL_004d:
				goto __obf_state_73_4;


		}

		private unsafe static void OnBeforeCameraCull(CameraData cameraData)
		{
			int num = 9;
			Camera camera2 = default;
			SoftwareOcclusionCameraContext value = default;
			int num2 = default;
			Camera camera = default;
			SoftwareOcclusionCameraContext value2;
			SoftwareOcclusionData softwareOcclusionData = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (s_cameraContexts.TryGetValue(((UnityEngine.Object)(camera2)).GetInstanceID(), out value))
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					num2 = ((UnityEngine.Object)(camera)).GetInstanceID();
					SoftwareOcclusionManager.OnStatisticsCameraUsed((num2));
					if (!s_cameraContexts.TryGetValue(num2, out value2))
					{
						num = 5;
						continue;
					}
					break;
				case 8:
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						goto IL_00d2;
					}
					num = 1;
					continue;
				case 5:
					value2 = new SoftwareOcclusionCameraContext(camera);
					s_cameraContexts.Add(num2, value2);
					break;
				case 4:
					((SoftwareOcclusionCameraContext)(value)).InvalidateCurrentResult();
					return;
				case 3:
					SoftwareOcclusionManager.CleanupStaleCameraContexts();
					num = (SoftwareOcclusionManager.Active ? 2 : 6);
					continue;
				case 2:
					softwareOcclusionData = SoftwareOcclusionManager.GetCurrentSoftwareOcclusionData();
					camera = cameraData.camera;
					if (!(UnityEngine.Object)(softwareOcclusionData) == (UnityEngine.Object)(null))
					{
						num = 8;
						continue;
					}
					goto IL_00d2;
				case 10:
					camera2 = cameraData.camera;
					if (!(UnityEngine.Object)(camera2) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					continue;
				default:
					num = (SoftwareOcclusionManager.ShouldProcess(in *(CameraData*)((UIntPtr)(&cameraData))) ? 3 : 10);
					continue;
				case 0:
					SoftwareOcclusionManager.DisposeCameraContexts();
					SoftwareOcclusionManager.RefreshSubscription();
					return;
				case 6:
					{
						SoftwareOcclusionManager.DisposeCameraContexts();
						return;
					}
					IL_00d2:
					num = 0;
					continue;
				}
				break;
			}
			try
			{
				switch (0)
				{
				}
				((SoftwareOcclusionCameraContext)(value2)).BeforeCull((SoftwareOcclusionData)(softwareOcclusionData), in *(CameraData*)((UIntPtr)(&cameraData)), (s_revision));
			}
			catch
			{
				switch (0)
				{
				default:
					SoftwareOcclusionManager.RecoverCameraContextSafely((Camera)(camera));
					throw;
				}
			}
		}

		private static void OnAfterCameraCull(CameraData cameraData)
		{
			int num = 2;
			Camera camera = default;
			SoftwareOcclusionCameraContext value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (s_cameraContexts.TryGetValue(((UnityEngine.Object)(camera)).GetInstanceID(), out value))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((SoftwareOcclusionCameraContext)(value)).RestoreRenderers();
					return;
				}
				camera = cameraData.camera;
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 0;
			}
		}

		private unsafe static bool ShouldProcess(in CameraData cameraData)
		{
			Camera camera = default;
						goto __obf_state_74_default;
			__obf_state_74_6:
				if (((Camera)(camera)).cameraType == (CameraType)(1))
				{
					goto __obf_state_74_4;
				}
				goto IL_002a;
			__obf_state_74_default:
				camera = cameraData.camera;
				if (Application.isPlaying)
				{
					goto __obf_state_74_2;
				}
				goto IL_002a;
			__obf_state_74_3:
				return (((XRPass)(((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cameraData)))->xr)).enabled ? 1 : 0) == 0;
			__obf_state_74_0:
				if (!((Camera)(camera)).orthographic)
				{
					goto __obf_state_74_3;
				}
				goto IL_002a;
			__obf_state_74_4:
				if (cameraData.renderType == CameraRenderType.Base)
				{
					goto __obf_state_74_0;
				}
				goto IL_002a;
			__obf_state_74_2:
				if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_74_6;
				}
				goto IL_002a;
			__obf_state_74_1:
				{
					return (byte)(0) != 0;
				}
			IL_002a:
				goto __obf_state_74_1;


		}

		private static SoftwareOcclusionData GetCurrentSoftwareOcclusionData()
		{
			int num = 1;
			SoftwareOcclusionData softwareOcclusionData = default;
			while (true)
			{
				switch (num)
				{
				default:
					softwareOcclusionData = SoftwareOcclusionManager.GetCurrentSceneSoftwareOcclusionData();
					if ((UnityEngine.Object)(softwareOcclusionData) != (UnityEngine.Object)(null))
					{
						break;
					}
					goto IL_0039;
				case 0:
					{
						if (!((SoftwareOcclusionData)(softwareOcclusionData)).IsReady)
						{
							goto IL_0039;
						}
						return softwareOcclusionData;
					}
					IL_0039:
					return null;
				}
				num = 0;
			}
		}

		private static SoftwareOcclusionData GetCurrentSceneSoftwareOcclusionData()
		{
			VGameScene vGameScene = default;
						goto __obf_state_75_default;
			__obf_state_75_default:
				vGameScene = ((VGameSceneManager)(VGameSceneManager.Instance)).GetCurrentScene();
				if (!(UnityEngine.Object)(vGameScene) == (UnityEngine.Object)(null))
				{
					goto __obf_state_75_0;
				}
				goto IL_001a;
			__obf_state_75_0:
				if (((Behaviour)(vGameScene)).isActiveAndEnabled)
				{
					goto __obf_state_75_2;
				}
				goto IL_001a;
			__obf_state_75_2:
				{
					return ((VGameScene)(vGameScene)).GetSoftwareOcclusionData();
				}
			IL_001a:
				return null;


		}

		private static bool RemoveInvalidRegistrations()
		{
			int num = 2;
			HashSet<SoftwareOcclusionData> hashSet = default;
			Predicate<SoftwareOcclusionData> predicate = default;
			while (true)
			{
				HashSet<SoftwareOcclusionData> hashSet2;
				Predicate<SoftwareOcclusionData> predicate2;
				switch (num)
				{
				case 1:
					hashSet2 = hashSet;
					predicate2 = (<>c.<>9__29_0 = (SoftwareOcclusionData data) =>
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								return (((SoftwareOcclusionData)(data)).IsReady ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							default:
								num2 = ((!(UnityEngine.Object)(data) == (UnityEngine.Object)(null)) ? 0 : 1);
								break;
							case 1:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
						}
					});
					goto IL_0056;
				default:
					hashSet2 = s_registeredData;
					predicate2 = <>c.<>9__29_0;
					if (predicate2 == null)
					{
						predicate = predicate2;
						hashSet = hashSet2;
						num = 1;
						break;
					}
					goto IL_0056;
				case 0:
					{
						return ((HashSet<SoftwareOcclusionData>)(hashSet)).RemoveWhere((Predicate<SoftwareOcclusionData>)(predicate)) > 0;
					}
					IL_0056:
					predicate = predicate2;
					hashSet = hashSet2;
					num = 0;
					break;
				}
			}
		}

		private static void RefreshSubscription()
		{
						goto __obf_state_76_default;
			__obf_state_76_0:
				SoftwareOcclusionManager.Subscribe();
				return;
			__obf_state_76_2:
				SoftwareOcclusionManager.Invalidate();
				SoftwareOcclusionManager.DisposeCameraContexts();
				goto IL_00d1;
			__obf_state_76_3:
				SoftwareOcclusionManager.Unsubscribe();
				if (s_cameraContexts.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					SoftwareOcclusionManager.DisposeCameraContexts();
				}
				return;
			__obf_state_76_4:
				if (((HashSet<SoftwareOcclusionData>)(s_registeredData)).Count > 0)
				{
					goto __obf_state_76_0;
				}
				goto IL_00f8;
			__obf_state_76_default:
				if (SoftwareOcclusionManager.RemoveInvalidRegistrations())
				{
					goto __obf_state_76_2;
				}
				goto IL_00d1;
			__obf_state_76_5:
				if (SoftwareOcclusionManager.Active)
				{
					goto __obf_state_76_4;
				}
				goto IL_00f8;
			__obf_state_76_1:
				{
					if (Application.isPlaying)
					{
						goto __obf_state_76_5;
					}
					goto IL_00f8;
				}
			IL_00d1:
				goto __obf_state_76_1;
			IL_00f8:
				goto __obf_state_76_3;


		}

		private static void Subscribe()
		{
			if (!s_subscribed)
			{
				switch (0)
				{
				}
				UniversalRenderPipeline.SoftwareOcclusionBeforeCameraCull += (Action<CameraData>)(new Action<CameraData>(OnBeforeCameraCull));
				UniversalRenderPipeline.SoftwareOcclusionAfterCameraCull += (Action<CameraData>)(new Action<CameraData>(OnAfterCameraCull));
				s_subscribed = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
		}

		private static void Unsubscribe()
		{
			if (s_subscribed)
			{
				switch (0)
				{
				}
				UniversalRenderPipeline.SoftwareOcclusionBeforeCameraCull -= (Action<CameraData>)(new Action<CameraData>(OnBeforeCameraCull));
				UniversalRenderPipeline.SoftwareOcclusionAfterCameraCull -= (Action<CameraData>)(new Action<CameraData>(OnAfterCameraCull));
				s_subscribed = (byte)(0) != 0;
			}
		}

		private static void RecoverCameraContextSafely(Camera camera)
		{
			try
			{
				switch (0)
				{
				}
				SoftwareOcclusionManager.RecoverCameraContext((Camera)(camera));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				UnityEngine.Debug.LogException((Exception)(ex));
			}
		}

		private static void RecoverCameraContext(Camera camera)
		{
			int num2 = default;
			SoftwareOcclusionCameraContext value = default;
						goto __obf_state_77_default;
			__obf_state_77_default:
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_77_1;
			__obf_state_77_1:
				num2 = ((UnityEngine.Object)(camera)).GetInstanceID();
				if (s_cameraContexts.TryGetValue(num2, out value))
				{
					goto __obf_state_77_2;
				}
				return;
			__obf_state_77_2:
				s_cameraContexts.Remove(num2);
				SoftwareOcclusionManager.DisposeCameraContextSafely((SoftwareOcclusionCameraContext)(value), (UnityEngine.Object)(camera));
				SoftwareOcclusionManager.OnStatisticsCameraRemoved((num2));
				return;


		}

		private static void CleanupStaleCameraContexts()
		{
			switch (0)
			{
			default:
			{
				s_staleCameraContextIds.Clear();
				Dictionary<int, SoftwareOcclusionCameraContext>.Enumerator enumerator = s_cameraContexts.GetEnumerator();
				int num;
				try
				{
					KeyValuePair<int, SoftwareOcclusionCameraContext> current = default;
					while (true)
					{
						IL_0076:
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (!((SoftwareOcclusionCameraContext)(current.Value)).IsCameraAlive)
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_003b;
							case 2:
								s_staleCameraContextIds.Add(current.Key);
								break;
							}
							goto IL_0076;
							continue;
							end_IL_003b:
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
				num = 3;
				int num3 = default;
				int num2 = default;
				SoftwareOcclusionCameraContext value = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						s_cameraContexts.Remove(num3);
						SoftwareOcclusionManager.OnStatisticsCameraRemoved((num3));
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0114;
					case 2:
						SoftwareOcclusionManager.DisposeCameraContextSafely((SoftwareOcclusionCameraContext)(value), (UnityEngine.Object)(null));
						break;
					default:
						num2 = 0;
						goto IL_0114;
					case 4:
						num3 = s_staleCameraContextIds[num2];
						if (s_cameraContexts.TryGetValue(num3, out value))
						{
							num = 2;
							continue;
						}
						break;
					case 1:
						{
							if (num2 < s_staleCameraContextIds.Count)
							{
								num = 4;
								continue;
							}
							return;
						}
						IL_0114:
						num = 1;
						continue;
					}
					num = 0;
				}
			}
			}
		}

		private static void DisposeCameraContexts()
		{
			switch (0)
			{
			}
			Dictionary<int, SoftwareOcclusionCameraContext>.ValueCollection.Enumerator enumerator = s_cameraContexts.Values.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0042:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0032;
							}
							num = 0;
							continue;
						}
						SoftwareOcclusionManager.DisposeCameraContextSafely((SoftwareOcclusionCameraContext)(enumerator.Current), (UnityEngine.Object)(null));
						goto IL_0042;
						continue;
						end_IL_0032:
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
			switch (0)
			{
			}
			s_cameraContexts.Clear();
			s_staleCameraContextIds.Clear();
			SoftwareOcclusionManager.OnStatisticsContextsDisposed();
		}

		private static void DisposeCameraContextSafely(SoftwareOcclusionCameraContext cameraContext, UnityEngine.Object logContext)
		{
			if (cameraContext == null)
			{
				return;
			}
			try
			{
				switch (0)
				{
				}
				((SoftwareOcclusionCameraContext)(cameraContext)).Dispose();
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				UnityEngine.Debug.LogException((Exception)(ex), (UnityEngine.Object)(logContext));
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetStatics()
		{
			Application.quitting -= Shutdown;
			Unsubscribe();
			DisposeCameraContexts();
			s_registeredData.Clear();
			s_revision = 0;
			s_active = true;
			ResetStatisticsState();
			Application.quitting += Shutdown;
		}

		private static void Shutdown()
		{
			SoftwareOcclusionManager.Unsubscribe();
			SoftwareOcclusionManager.DisposeCameraContexts();
			((HashSet<SoftwareOcclusionData>)(s_registeredData)).Clear();
			Application.quitting -= (Action)(new Action(Shutdown));
		}

		private static void ResetStatisticsState()
		{
			s_lastStatisticsCameraId = 0;
		}

		private static void OnStatisticsCameraUsed(int cameraId)
		{
			s_lastStatisticsCameraId = cameraId;
		}

		private static void OnStatisticsCameraRemoved(int cameraId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (s_lastStatisticsCameraId == cameraId)
					{
						break;
					}
					return;
				case 0:
					s_lastStatisticsCameraId = 0;
					return;
				}
				num = 0;
			}
		}

		private static void OnStatisticsContextsDisposed()
		{
			s_lastStatisticsCameraId = 0;
		}
	}
}
