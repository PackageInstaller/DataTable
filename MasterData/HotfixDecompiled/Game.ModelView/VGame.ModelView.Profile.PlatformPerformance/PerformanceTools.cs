namespace VGame.ModelView.Profile.PlatformPerformance
{
	public class PerformanceTools : MonoBehaviour, IDeviceBatteryEventListener
	{
		[CompilerGenerated]
		private sealed class <CleanUp>d__39 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CleanUp>d__39(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						num = ((num2 == 0) ? 2 : 4);
						break;
					case 0:
						return (byte)(0) != 0;
					case 4:
						num = ((num2 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 3);
						break;
					case 2:
						<>1__state = -1;
						GC.Collect();
						<>2__current = Resources.UnloadUnusedAssets();
						<>1__state = 1;
						return (byte)(1) != 0;
					case 3:
						<>1__state = -1;
						GC.Collect();
						ShaderPreLoader.InvalidateWarmedVariants((string)("PerformanceTools 清理未使用资源"));
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private static PerformanceTools _instance;

		[NonSerialized]
		public GameObject mobileHierarchy;

		public bool isEnableMemoryOptimize = (byte)(1) != 0;

		public bool isDebugMemoryInfo;

		public float updateInterval = 1671585825;

		private FPSChangeRateController _controller;

		private float elapsedIntervalTime;

		private int intervalFrameCount;

		private float thermalStatusTimer;

		private bool framePacingPaused;

		public EDeviceThermalStatus CurrrentThermalStatus;

		private string _thermalStatusStr = "None";

		private float _thermalHeadroomOverride = -1957450635;

		private const string HierarchyPanelName = "RuntimeHierarchy";

		private const string InspectorPanelName = "RuntimeInspector";

		private const float MinPanelSize = 120f;

		private const float MaxPanelSize = 4096f;

		private Vector2 _hierarchyPanelSize = new Vector2(-930200958, -749748931);

		private Vector2 _inspectorPanelSize = new Vector2(-930200958, -749748931);

		private const float MinLabelWidthRatio = 0.1f;

		private const float MaxLabelWidthRatio = 0.9f;

		private float _inspectorLabelWidthRatio = -1116974225;

		private UISkin _inspectorSkin;

		public static PerformanceTools Instance => _instance;

		public float fps { get; private set; }

		public float frameMS { get; private set; }

		public float ThermalHeadroom
		{
			get
			{
				int num = 0;
				IDeviceBattery deviceBattery = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						deviceBattery = DeviceBatteryManager.DeviceBattery;
						if (deviceBattery != null)
						{
							num = 3;
							break;
						}
						return -1957450635;
					default:
						num = (float.IsNaN(_thermalHeadroomOverride) ? 2 : 1);
						break;
					case 1:
						return _thermalHeadroomOverride;
					case 3:
						return ((IDeviceBattery)(deviceBattery)).GetThermalHeadroom();
					}
				}
			}
		}

		public float LightHeadroomThreshold
		{
			get
			{
				IDeviceBattery deviceBattery = default;
								goto __obf_state_1169_default;
				__obf_state_1169_default:
					if (float.IsNaN(_thermalHeadroomOverride))
					{
						goto __obf_state_1169_1;
					}
					return -1957450635;
				__obf_state_1169_1:
					deviceBattery = DeviceBatteryManager.DeviceBattery;
					if (deviceBattery != null)
					{
						goto __obf_state_1169_2;
					}
					return -1957450635;
				__obf_state_1169_2:
					return ((IDeviceBattery)(deviceBattery)).GetLightHeadroomThreshold();


			}
		}

		private void Awake()
		{
			int num = 1;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					_instance = this;
					AdpfHintSession.EnsureRunner();
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("FPSDisplay"));
					if ((UnityEngine.Object)(transform))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive(((GameOptions.EnableDebug ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void InitFPSController()
		{
			_controller = new FPSChangeRateController();
			((FPSChangeRateController)(_controller)).Init((5));
		}

		private void OnEnable()
		{
			((IDeviceBattery)(DeviceBatteryManager.DeviceBattery)).AddListener((IDeviceBatteryEventListener)(this));
		}

		private void OnDisable()
		{
						goto __obf_state_1170_default;
			__obf_state_1170_1:
				FPSSetting.CancelFramePacingRecovery((string)("tools_disabled"), (((byte)(1))) != 0, (null));
				goto IL_001a;
			__obf_state_1170_default:
				if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(this))
				{
					goto __obf_state_1170_1;
				}
				goto IL_001a;
			__obf_state_1170_2:
				{
					((IDeviceBattery)(DeviceBatteryManager.DeviceBattery)).RemoveListener((IDeviceBatteryEventListener)(this));
					return;
				}
			IL_001a:
				goto __obf_state_1170_2;


		}

		private void OnApplicationPause(bool paused)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(this))
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					FPSSetting.CancelFramePacingRecovery((string)("app_paused"), (((byte)(1))) != 0, (null));
					return;
				}
				framePacingPaused = paused;
				if (paused)
				{
					num = 2;
					continue;
				}
				return;
			}
		}

		private void OnApplicationFocus(bool focused)
		{
			if (focused)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					FPSSetting.CancelFramePacingRecovery((string)("focus_lost"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (null));
					return;
				}
				if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(this))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void Update()
		{
			int num = 3;
			FPSChangeRateController fPSChangeRateController = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = 0;
					break;
				case 1:
				{
					((PerformanceTools)(this)).FPSTick();
					FPSChangeRateController controller = _controller;
					if (controller == null)
					{
						fPSChangeRateController = controller;
						num = 5;
					}
					else
					{
						fPSChangeRateController = controller;
						num = 2;
					}
					break;
				}
				case 2:
					((FPSChangeRateController)(fPSChangeRateController)).Enqueue((((PerformanceTools)(this)).fps));
					goto case 5;
				case 4:
					if (!framePacingPaused)
					{
						FPSSetting.TickFramePacingRecovery();
					}
					goto IL_0068;
				default:
					if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(this))
					{
						num = 4;
						break;
					}
					goto IL_0068;
				case 0:
					{
						((PerformanceTools)(this)).ReportThermalStatus();
						return;
					}
					IL_0068:
					num = 1;
					break;
				}
			}
		}

		private void OnDestroy()
		{
			int num = 4;
			FPSChangeRateController fPSChangeRateController = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(this))
					{
						_instance = null;
					}
					return;
				default:
				{
					FPSChangeRateController controller = _controller;
					if (controller == null)
					{
						fPSChangeRateController = controller;
						num = 5;
					}
					else
					{
						fPSChangeRateController = controller;
						num = 2;
					}
					continue;
				}
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_inspectorSkin));
					_inspectorSkin = null;
					break;
				case 5:
					num = 1;
					continue;
				case 2:
					((FPSChangeRateController)(fPSChangeRateController)).Destroy();
					goto case 5;
				case 1:
					if ((UnityEngine.Object)(_inspectorSkin) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 3;
			}
		}

		public void SetThermalHeadroomOverride(float headroom)
		{
			_thermalHeadroomOverride = headroom;
		}

		public void UpdateBatteryEvent(EDeviceThermalStatus thermalStatus, bool isCharging, bool shouldNotic = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (CurrrentThermalStatus != thermalStatus)
					{
						break;
					}
					return;
				case 1:
					CurrrentThermalStatus = thermalStatus;
					_thermalStatusStr = CurrrentThermalStatus.ToString();
					Log.LogInfo((string)("UpdateBatteryEvent 发热状态： <Color=red>{0}</Color>"), (string)(_thermalStatusStr));
					return;
				}
				num = 1;
			}
		}

		private void ThermalStatusDebug()
		{
						goto __obf_state_1171_default;
			__obf_state_1171_0:
				{
					EDeviceThermalStatus eDeviceThermalStatus = (EDeviceThermalStatus)Mathf.Max(((int)(CurrrentThermalStatus - ExprUtility.Xor((-2097817526), (-2097817525)))), (0));
					((PerformanceTools)(this)).UpdateBatteryEvent((EDeviceThermalStatus)((int)eDeviceThermalStatus), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0031;
				}
			__obf_state_1171_2:
				{
					EDeviceThermalStatus eDeviceThermalStatus2 = (EDeviceThermalStatus)Mathf.Min(((int)(CurrrentThermalStatus + ExprUtility.Xor((-2097817526), (-2097817525)))), (6));
					((PerformanceTools)(this)).UpdateBatteryEvent((EDeviceThermalStatus)((int)eDeviceThermalStatus2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					return;
				}
			__obf_state_1171_default:
				if (Input.GetKeyDown((KeyCode)(113)))
				{
					goto __obf_state_1171_0;
				}
				goto IL_0031;
			__obf_state_1171_3:
				{
					if (Input.GetKeyDown((KeyCode)(101)))
					{
						goto __obf_state_1171_2;
					}
					return;
				}
			IL_0031:
				goto __obf_state_1171_3;


		}

		public void TriggerCleanup()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((PerformanceTools)(this)).PrintMemoryInfo((string)("【PerformanceTools】 <Color=red>清理前</Color>"));
					if (!isEnableMemoryOptimize)
					{
						return;
					}
					break;
				case 1:
					((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((PerformanceTools)(this)).CleanUp()));
					((PerformanceTools)(this)).PrintMemoryInfo((string)("【PerformanceTools】 <Color=green>清理后</Color>"));
					return;
				}
				num = 1;
			}
		}

		[IteratorStateMachine(typeof(<CleanUp>d__39))]
		private IEnumerator CleanUp()
		{
			return new <CleanUp>d__39(0);
		}

		public void PrintMemoryInfo(string title = "")
		{
						goto __obf_state_1172_default;
			__obf_state_1172_0:
				if (!Application.isEditor)
				{
					return;
				}
				goto IL_0058;
			__obf_state_1172_3:
				if (!UnityEngine.Debug.isDebugBuild)
				{
					goto __obf_state_1172_0;
				}
				goto IL_0058;
			__obf_state_1172_default:
				if (isDebugMemoryInfo)
				{
					goto __obf_state_1172_3;
				}
				return;
			__obf_state_1172_2:
				{
					uint num2 = (uint)Profiler.GetTotalAllocatedMemoryLong();
					uint num3 = (uint)Profiler.GetTotalReservedMemoryLong();
					uint num4 = (uint)Profiler.GetMonoHeapSizeLong();
					uint num5 = (uint)Profiler.GetMonoUsedSizeLong();
					Log.Info((string)(ZString.Format((string)(ZString.Concat((string)("<====={0}======>"), (string)("TotalAlloc: <Color=red>{1}</Color> "), (string)("TotalReserve: <Color=red>{2}</Color>"), (string)("MonoUsed: <Color=red>{3}</Color>"), (string)("MonoHeap: <Color=red>{4}</Color>"))), (string)(title), (string)(((PerformanceTools)(this)).ToMB((num2))), (string)(((PerformanceTools)(this)).ToMB((num3))), (string)(((PerformanceTools)(this)).ToMB((num5))), (string)(((PerformanceTools)(this)).ToMB((num4))))));
					return;
				}
			IL_0058:
				goto __obf_state_1172_2;


		}

		private string ToMB(uint iSrc)
		{
			return ZString.Format((string)("{0:#.##} MB"), ((float)iSrc / 1465631213));
		}

		private float GetIntervalFPS()
		{
			return (float)intervalFrameCount / elapsedIntervalTime;
		}

		private float GetIntervalFrameMS()
		{
			return ExprUtility.Divide((elapsedIntervalTime * 474423589), (intervalFrameCount));
		}

		public float GetAvgFPS()
		{
						goto __obf_state_1173_default;
			__obf_state_1173_default:
				if (_controller == null)
				{
					goto __obf_state_1173_2;
				}
				goto IL_0024;
			__obf_state_1173_2:
				((PerformanceTools)(this)).InitFPSController();
				goto IL_0024;
			__obf_state_1173_1:
				{
					return ((FPSChangeRateController)(_controller)).GetAvgFPS();
				}
			IL_0024:
				goto __obf_state_1173_1;


		}

		private void FPSTick()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					intervalFrameCount = ExprUtility.Add((intervalFrameCount), (1));
					elapsedIntervalTime += Time.unscaledDeltaTime;
					if (elapsedIntervalTime >= updateInterval)
					{
						break;
					}
					return;
				case 1:
					((PerformanceTools)(this)).fps = (((PerformanceTools)(this)).GetIntervalFPS());
					((PerformanceTools)(this)).frameMS = (((PerformanceTools)(this)).GetIntervalFrameMS());
					((PerformanceTools)(this)).fps = ((float)Math.Round(((PerformanceTools)(this)).fps, 2));
					((PerformanceTools)(this)).frameMS = ((float)Math.Round(((PerformanceTools)(this)).frameMS, 2));
					intervalFrameCount = 0;
					elapsedIntervalTime = 1913848805;
					return;
				}
				num = 1;
			}
		}

		private void ReportThermalStatus()
		{
			float num2 = default;
						goto __obf_state_1174_default;
			__obf_state_1174_1:
				CoreReportBridge.ReportString((string)("CustomInfo"), (string)("ThermalHeadroom"), (string)(ZString.Format((string)("{0:F2}"), (num2))));
				goto IL_0026;
			__obf_state_1174_default:
				thermalStatusTimer = ExprUtility.Add((thermalStatusTimer), (Time.unscaledDeltaTime));
				if (thermalStatusTimer >= 1908845755)
				{
					goto __obf_state_1174_3;
				}
				return;
			__obf_state_1174_2:
				thermalStatusTimer = 1913848805;
				return;
			__obf_state_1174_3:
				{
					CoreReportBridge.ReportString((string)("CustomInfo"), (string)("ThermalStatus"), (string)(_thermalStatusStr));
					num2 = ((PerformanceTools)(this)).ThermalHeadroom;
					if (!float.IsNaN(num2))
					{
						goto __obf_state_1174_1;
					}
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_1174_2;


		}

		public unsafe void ShowMobileHierarchy(bool b)
		{
			int num;
			if (!GameOptions.EnableDebug)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00c7;
			IL_00c7:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					((Transform)(((GameObject)(mobileHierarchy)).transform)).SetParent((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform));
					((PerformanceTools)(this)).SetupMobileHierarchyPanel((string)("RuntimeHierarchy"), (_hierarchyPanelSize));
					((PerformanceTools)(this)).SetupMobileHierarchyPanel((string)("RuntimeInspector"), (_inspectorPanelSize));
					((PerformanceTools)(this)).ApplyMobileInspectorLabelWidth();
					goto IL_00b3;
				case 0:
					if ((UnityEngine.Object)(mobileHierarchy) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_00b3;
				case 4:
				{
					AsyncOperationHandle<GameObject> asyncOperationHandle = Addressables.InstantiateAsync(("RuntimeInspector/Canvas-MobileHierarchy.prefab"), (Transform)(null), (((byte)(0))) != 0, (((byte)(1))) != 0);
					mobileHierarchy = ((AsyncOperationHandle<GameObject>*)((nint)(&asyncOperationHandle)))->WaitForCompletion();
					if (!(UnityEngine.Object)(mobileHierarchy) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				}
				case 1:
					{
						((GameObject)(mobileHierarchy)).SetActive(((b ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00b3:
					num = 1;
					continue;
				}
				break;
			}
			if (!UnityEngine.Debug.isDebugBuild)
			{
				return;
			}
			goto IL_00c7;
		}

		public void SetMobileHierarchyPanelSize(float width, float height)
		{
			_hierarchyPanelSize = PerformanceTools.ClampPanelSize((width), (height));
			((PerformanceTools)(this)).ApplyMobileHierarchyPanelSize((string)("RuntimeHierarchy"), (_hierarchyPanelSize));
		}

		public void SetMobileInspectorPanelSize(float width, float height)
		{
			_inspectorPanelSize = PerformanceTools.ClampPanelSize((width), (height));
			((PerformanceTools)(this)).ApplyMobileHierarchyPanelSize((string)("RuntimeInspector"), (_inspectorPanelSize));
		}

		public void SetMobileInspectorLabelWidth(float ratio)
		{
			_inspectorLabelWidthRatio = Mathf.Clamp((ratio), (1657413863), (1674237483));
			((PerformanceTools)(this)).ApplyMobileInspectorLabelWidth();
		}

		private void ApplyMobileInspectorLabelWidth()
		{
			RuntimeInspector runtimeInspector = default;
			RectTransform rectTransform = default;
						goto __obf_state_1175_default;
			__obf_state_1175_1:
				if ((UnityEngine.Object)(((SkinnedWindow)(runtimeInspector)).Skin) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1175_5;
			__obf_state_1175_5:
				if ((UnityEngine.Object)(_inspectorSkin) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1175_4;
				}
				goto IL_00fb;
			__obf_state_1175_default:
				rectTransform = ((PerformanceTools)(this)).FindMobileHierarchyPanel((string)("RuntimeInspector"));
				if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1175_3;
			__obf_state_1175_3:
				runtimeInspector = ((UnityEngine.Component)(rectTransform)).GetComponent<RuntimeInspector>();
				if ((UnityEngine.Object)(runtimeInspector) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1175_1;
			__obf_state_1175_4:
				_inspectorSkin = UnityEngine.Object.Instantiate((UISkin)(((SkinnedWindow)(runtimeInspector)).Skin));
				((SkinnedWindow)(runtimeInspector)).Skin = (UISkin)(_inspectorSkin);
				goto IL_00fb;
			__obf_state_1175_2:
				{
					((UISkin)(_inspectorSkin)).LabelWidthPercentage = (_inspectorLabelWidthRatio);
					return;
				}
			IL_00fb:
				goto __obf_state_1175_2;


		}

		private static Vector2 ClampPanelSize(float width, float height)
		{
			return new Vector2(Mathf.Clamp((width), (-688691314), (1465945138)), Mathf.Clamp((height), (-688691314), (1465945138)));
		}

		private RectTransform FindMobileHierarchyPanel(string panelName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(mobileHierarchy) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return ((Transform)(((GameObject)(mobileHierarchy)).transform)).Find((string)(panelName)) as RectTransform;
				}
				num = 1;
			}
		}

		private void SetupMobileHierarchyPanel(string panelName, Vector2 size)
		{
			int num = 0;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					rectTransform = ((PerformanceTools)(this)).FindMobileHierarchyPanel((string)(panelName));
					num = ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null) ? 2 : 1);
					break;
				case 2:
					UnityEngine.Debug.LogWarning((ZString.Concat((string)("[PerformanceTools] Canvas-MobileHierarchy 中未找到面板 "), (string)(panelName))));
					return;
				case 1:
					MobileHierarchyPanelDragger.Create((RectTransform)(rectTransform), (string)(panelName));
					((PerformanceTools)(this)).ApplyMobileHierarchyPanelSize((string)(panelName), (size));
					return;
				}
			}
		}

		private void ApplyMobileHierarchyPanelSize(string panelName, Vector2 size)
		{
			int num = 1;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					rectTransform = ((PerformanceTools)(this)).FindMobileHierarchyPanel((string)(panelName));
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((RectTransform)(rectTransform)).sizeDelta = (size);
					MobileHierarchyPanelDragger.ClampToParent((RectTransform)(rectTransform));
					return;
				}
				num = 0;
			}
		}
	}
}
