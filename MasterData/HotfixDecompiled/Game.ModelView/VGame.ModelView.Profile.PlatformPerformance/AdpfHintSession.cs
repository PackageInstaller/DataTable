namespace VGame.ModelView.Profile.PlatformPerformance
{
	[DefaultExecutionOrder(-32000)]
	public sealed class AdpfHintSession : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <EndOfFrameLoop>d__52 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public AdpfHintSession <>4__this;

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
			public <EndOfFrameLoop>d__52(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				AdpfHintSession adpfHintSession = default;
				long num2 = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 9:
						adpfHintSession.reportArgs[ExprUtility.Multiply((-1691519837), (0))].j = num2;
						AndroidJNI.CallVoidMethod((((AndroidJavaObject)(adpfHintSession.session)).GetRawObject()), (adpfHintSession.reportMethod), (adpfHintSession.reportArgs));
						if (AndroidJNI.ExceptionOccurred() != IntPtr.Zero)
						{
							num = 6;
							break;
						}
						goto IL_0055;
					case 4:
						num = ((num3 == (1)) ? 10 : 0);
						break;
					case 1:
						if (num2 <= ExprUtility.Multiply((adpfHintSession.targetNs), (3)))
						{
							num = 9;
							break;
						}
						goto IL_0055;
					default:
						num3 = <>1__state;
						adpfHintSession = <>4__this;
						num = ((num3 != 0) ? 4 : 8);
						break;
					case 7:
						<>2__current = adpfHintSession.waitForEndOfFrame;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 10:
						<>1__state = -1;
						if (adpfHintSession.session != null)
						{
							num = 3;
							break;
						}
						goto IL_0055;
					case 3:
						if (adpfHintSession.frameStartTicks != 0L)
						{
							num = 5;
							break;
						}
						goto IL_0055;
					case 5:
						num2 = (long)((double)ExprUtility.Subtract((Stopwatch.GetTimestamp()), (adpfHintSession.frameStartTicks)) * adpfHintSession.nsPerTick);
						((AdpfHintSession)(adpfHintSession)).UpdateTargetIfChanged();
						if (num2 > 0)
						{
							num = 1;
							break;
						}
						goto IL_0055;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 8:
						<>1__state = -1;
						goto IL_0055;
					case 6:
						{
							AndroidJNI.ExceptionClear();
							Log.LogWarning((string)("[ADPF] reportActualWorkDuration 异常，关闭会话"));
							((AdpfHintSession)(adpfHintSession)).Shutdown((string)("上报异常，已停用"));
							goto IL_0055;
						}
						IL_0055:
						num = 7;
						break;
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

		[CompilerGenerated]
		private sealed class <IdleLoop>d__46 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public AdpfHintSession <>4__this;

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
			public <IdleLoop>d__46(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 4;
				AdpfHintSession adpfHintSession = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 8:
						<>2__current = adpfHintSession.idleWait;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 2:
						adpfHintSession.idleLoop = null;
						if (adpfHintSession.session != null)
						{
							num = 10;
							break;
						}
						goto IL_01b5;
					case 10:
						((AdpfHintSession)(adpfHintSession)).EnterActive();
						goto IL_01b5;
					case 0:
						num = ((num2 != (1)) ? 12 : 7);
						break;
					case 11:
						adpfHintSession.stateText = "待机（未发热）";
						goto IL_0051;
					case 6:
						if (!adpfHintSession.unsupported)
						{
							goto IL_0051;
						}
						goto IL_00b5;
					case 13:
						if (Time.frameCount >= adpfHintSession.createAfterFrame)
						{
							num = 5;
							break;
						}
						goto IL_0051;
					case 3:
						return (byte)(0) != 0;
					case 12:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					default:
						num2 = <>1__state;
						adpfHintSession = <>4__this;
						num = ((num2 == 0) ? 9 : 0);
						break;
					case 9:
						<>1__state = -1;
						goto IL_00e6;
					case 1:
						num = (((AdpfHintSession)(adpfHintSession)).IsSessionWanted() ? 13 : 11);
						break;
					case 5:
						((AdpfHintSession)(adpfHintSession)).CreateSession();
						if (adpfHintSession.session == null)
						{
							num = 6;
							break;
						}
						goto IL_00b5;
					case 7:
						{
							<>1__state = -1;
							goto IL_00e6;
						}
						IL_0051:
						num = 8;
						break;
						IL_00e6:
						num = 1;
						break;
						IL_01b5:
						num = 3;
						break;
						IL_00b5:
						num = 2;
						break;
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

		private const int MinSdkLevel = 31;

		private const int PowerEfficiencySdkLevel = 35;

		private const int CreateDelayFrames = 180;

		private const int SpikeRatio = 3;

		private const float ThermalReleaseSeconds = 10f;

		private const int TargetCheckIntervalFrames = 30;

		private const float IdleCheckSeconds = 0.5f;

		private const string RenderThreadName = "UnityGfxDeviceW";

		private static AdpfHintSession instance;

		private static AdpfMode mode = (AdpfMode)2;

		private static AdpfMode lastOnMode = (AdpfMode)2;

		private readonly WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();

		private readonly WaitForSecondsRealtime idleWait = new WaitForSecondsRealtime(1671585825);

		private readonly jvalue[] reportArgs = new jvalue[1];

		private readonly jvalue[] targetArgs = new jvalue[ExprUtility.Xor((-2097817526), (-2097817525))];

		private readonly double nsPerTick = 294116283 / (double)Stopwatch.Frequency;

		private int sdkLevel;

		private AndroidJavaObject session;

		private IntPtr reportMethod;

		private IntPtr updateTargetMethod;

		private int createAfterFrame = ExprUtility.Multiply((1183583639), (-1468365972));

		private bool unsupported;

		private bool preferPowerEfficiency;

		private string stateText = "等待创建";

		private long frameStartTicks;

		private int targetFps;

		private long targetNs;

		private int nextTargetCheckFrame;

		private bool thermalActive;

		private float coolSince = 943836882;

		private Coroutine idleLoop;

		private Coroutine reportLoop;

		public static AdpfMode Mode
		{
			get
			{
				return mode;
			}
			set
			{
								goto __obf_state_1139_default;
				__obf_state_1139_default:
					if (mode == value)
					{
						return;
					}
					goto __obf_state_1139_1;
				__obf_state_1139_3:
					if ((UnityEngine.Object)(instance) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1139_2;
					}
					return;
				__obf_state_1139_1:
					mode = value;
					if (mode != AdpfMode.Off)
					{
						lastOnMode = mode;
					}
					goto __obf_state_1139_3;
				__obf_state_1139_2:
					((AdpfHintSession)(instance)).OnModeChanged();
					return;


			}
		}

		public static bool Enabled
		{
			get
			{
				return (uint)mode > (uint)(0);
			}
			set
			{
				int num;
				if (value)
				{
					num = (int)lastOnMode;
					goto IL_0039;
				}
				int num2 = 1;
				goto IL_0008;
				IL_0039:
				int num3 = num;
				num2 = 0;
				goto IL_0008;
				IL_0008:
				switch (num2)
				{
				case 0:
					AdpfHintSession.Mode = (AdpfMode)(num3);
					return;
				}
				num = 0;
				goto IL_0039;
			}
		}

		public static bool IsActive
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return instance.session != null;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!(UnityEngine.Object)(instance) != (UnityEngine.Object)(null)) ? 0 : 2);
				}
			}
		}

		public static string StateText
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(instance) != (UnityEngine.Object)(null))
						{
							return "未创建";
						}
						break;
					case 0:
						return instance.stateText;
					}
					num = 0;
				}
			}
		}

		public static void EnsureRunner()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(instance) != (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					GameObject gameObject = new GameObject("[AdpfHintSession]");
					((UnityEngine.Object)(gameObject)).hideFlags = (HideFlags)(61);
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
					instance = ((GameObject)(gameObject)).AddComponent<AdpfHintSession>();
					return;
				}
				}
				num = 0;
			}
		}

		private void Awake()
		{
			switch (0)
			{
			default:
			{
				((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build$VERSION"))
				{
					switch (0)
					{
					default:
						sdkLevel = ((AndroidJavaObject)(androidJavaClass)).GetStatic<int>((string)("SDK_INT"));
						break;
					}
				}
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((sdkLevel >= 31) ? 1 : 0);
						break;
					case 0:
						((AdpfHintSession)(this)).Shutdown((string)("系统版本过低"));
						return;
					case 1:
						((AdpfHintSession)(this)).EnterIdle();
						return;
					}
				}
			}
			}
		}

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((AdpfHintSession)(this)).CloseSession();
					((AdpfHintSession)(this)).EnterIdle();
					return;
				}
				frameStartTicks = Stopwatch.GetTimestamp();
				if (!((AdpfHintSession)(this)).IsSessionWanted())
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void EnterIdle()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 6:
					((MonoBehaviour)(this)).StopCoroutine((Coroutine)(reportLoop));
					reportLoop = null;
					goto IL_0032;
				case 1:
					stateText = "已关闭（GM 关闭）";
					if (idleLoop != null)
					{
						num = 2;
						break;
					}
					return;
				default:
					((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					if (reportLoop != null)
					{
						num = 6;
						break;
					}
					goto IL_0032;
				case 5:
					if (unsupported)
					{
						return;
					}
					num = ((mode == AdpfMode.Off) ? 1 : 0);
					break;
				case 2:
					((MonoBehaviour)(this)).StopCoroutine((Coroutine)(idleLoop));
					idleLoop = null;
					return;
				case 3:
					idleLoop = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((AdpfHintSession)(this)).IdleLoop()));
					return;
				case 0:
					{
						if (idleLoop == null)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_0032:
					num = 5;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<IdleLoop>d__46))]
		private IEnumerator IdleLoop()
		{
			return new <IdleLoop>d__46(0)
			{
				<>4__this = this
			};
		}

		private void EnterActive()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					frameStartTicks = 0;
					((Behaviour)(this)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					if (reportLoop == null)
					{
						break;
					}
					return;
				case 0:
					reportLoop = ((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(((AdpfHintSession)(this)).EndOfFrameLoop()));
					return;
				}
				num = 0;
			}
		}

		private void Shutdown(string reason)
		{
			((AdpfHintSession)(this)).CloseSession();
			unsupported = (byte)(1) != 0;
			stateText = reason;
			((Behaviour)(this)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
			((MonoBehaviour)(this)).StopAllCoroutines();
			idleLoop = null;
			reportLoop = null;
		}

		private bool IsSessionWanted()
		{
			int num = 2;
			AdpfMode adpfMode = default;
			while (true)
			{
				switch (num)
				{
				default:
					adpfMode = mode;
					num = ((adpfMode != (AdpfMode)(1)) ? 0 : 4);
					break;
				case 1:
					return ((AdpfHintSession)(this)).UpdateThermalActive();
				case 0:
					num = ((adpfMode != (AdpfMode)2) ? 3 : 1);
					break;
				case 4:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		private bool UpdateThermalActive()
		{
			int num = 5;
			PerformanceTools performanceTools = default;
			float num3 = default;
			int num4 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num2 = (((((int)performanceTools.CurrrentThermalStatus < (1)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_017b;
				case 10:
					num2 = 0;
					goto IL_017b;
				case 4:
					if (num3 - coolSince >= -649406715)
					{
						num = 3;
						break;
					}
					goto IL_015d;
				case 1:
					num3 = Time.realtimeSinceStartup;
					num = ((!(coolSince < 1913848805)) ? 4 : 6);
					break;
				case 0:
					num = ((num4 == 0) ? 9 : 8);
					break;
				case 3:
					thermalActive = (byte)(0) != 0;
					goto IL_015d;
				case 8:
					thermalActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					coolSince = 943836882;
					goto IL_015d;
				default:
					performanceTools = PerformanceTools.Instance;
					num = ((!(UnityEngine.Object)(performanceTools) != (UnityEngine.Object)(null)) ? 10 : 2);
					break;
				case 6:
					coolSince = num3;
					goto IL_015d;
				case 9:
					if (thermalActive)
					{
						num = 1;
						break;
					}
					goto IL_015d;
				case 7:
					{
						return thermalActive;
					}
					IL_017b:
					num4 = num2;
					num = 0;
					break;
					IL_015d:
					num = 7;
					break;
				}
			}
		}

		private void OnModeChanged()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (session == null)
					{
						num = 5;
						continue;
					}
					goto IL_0100;
				case 0:
					if (session == null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((AdpfHintSession)(this)).EnterIdle();
					return;
				case 4:
					((AdpfHintSession)(this)).CloseSession();
					goto IL_0100;
				case 5:
					{
						createAfterFrame = Mathf.Max((180), (Time.frameCount + ExprUtility.Xor((-2097817526), (-2097817525))));
						goto IL_0100;
					}
					IL_0100:
					num = 0;
					continue;
				}
				thermalActive = (byte)(0) != 0;
				coolSince = 943836882;
				if (unsupported)
				{
					return;
				}
				num = ((mode == AdpfMode.Off) ? 4 : 2);
			}
		}

		[IteratorStateMachine(typeof(<EndOfFrameLoop>d__52))]
		private IEnumerator EndOfFrameLoop()
		{
			return new <EndOfFrameLoop>d__52(ExprUtility.Multiply((-1691519837), (0)))
			{
				<>4__this = this
			};
		}

		private void UpdateTargetIfChanged()
		{
			int num2 = default;
						goto __obf_state_1140_default;
			__obf_state_1140_0:
				targetFps = num2;
				targetNs = (long)ExprUtility.Xor((-1385505117), (-1762650973)) / (long)num2;
				targetArgs[0].j = targetNs;
				AndroidJNI.CallVoidMethod((((AndroidJavaObject)(session)).GetRawObject()), (updateTargetMethod), (targetArgs));
				if (AndroidJNI.ExceptionOccurred() != IntPtr.Zero)
				{
					AndroidJNI.ExceptionClear();
				}
				goto __obf_state_1140_2;
			__obf_state_1140_1:
				nextTargetCheckFrame = ExprUtility.Add((Time.frameCount), (ExprUtility.Xor((597055633), (597055631))));
				num2 = AdpfHintSession.CurrentTargetFps();
				if (num2 != targetFps)
				{
					goto __obf_state_1140_0;
				}
				return;
			__obf_state_1140_default:
				if (Time.frameCount >= nextTargetCheckFrame)
				{
					goto __obf_state_1140_1;
				}
				return;
			__obf_state_1140_2:
				stateText = ((AdpfHintSession)(this)).FormatRunningState();
				return;


		}

		private static int CurrentTargetFps()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = FrameRateController.LogicalTargetFps;
					if (num2 <= 0)
					{
						num2 = 60;
					}
					break;
				case 1:
					return FrameRateUtil.GetPacedFpsAtCurrentRefreshRate((num2));
				}
				num = 1;
			}
		}

		private void CreateSession()
		{
			try
			{
				switch (0)
				{
				default:
				{
					int num;
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Process"))
					{
						num = 0 switch
						{
							_ => ((AndroidJavaObject)(androidJavaClass)).CallStatic<int>((string)("myTid"), (Array.Empty<object>())), 
						};
					}
					int num2 = 3;
					int num3 = default;
					int[] array2 = default;
					while (true)
					{
						int[] array6;
						switch (num2)
						{
						default:
							num3 = AdpfHintSession.FindBusiestThread((string)("UnityGfxDeviceW"));
							if (num3 > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 1;
								break;
							}
							goto IL_0096;
						case 4:
							array6 = new int[ExprUtility.Xor((-2097817526), (-2097817525))];
							array6[0] = num;
							goto IL_0143;
						case 1:
							if (num3 == num)
							{
								goto IL_0096;
							}
							num2 = 2;
							break;
						case 2:
							array6 = new int[2];
							array6[0] = num;
							array6[1] = num3;
							goto IL_0143;
						case 0:
							{
								int[] array = array2;
								targetFps = AdpfHintSession.CurrentTargetFps();
								targetNs = (long)(1000000000) / (long)targetFps;
								using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
								{
									switch (0)
									{
									default:
									{
										using (AndroidJavaObject androidJavaObject = ((AndroidJavaObject)(androidJavaClass2)).GetStatic<AndroidJavaObject>((string)("currentActivity")))
										{
											switch (0)
											{
											default:
											{
												object[] array3 = new object[ExprUtility.Xor((-2097817526), (-2097817525))];
												array3[0] = "performance_hint";
												using (AndroidJavaObject androidJavaObject2 = ((AndroidJavaObject)(androidJavaObject)).Call<AndroidJavaObject>((string)("getSystemService"), (array3)))
												{
													switch ((androidJavaObject2 == null) ? 0 : 1)
													{
													default:
														unsupported = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
														stateText = "设备不支持 performance_hint";
														return;
													case 1:
													{
														object[] array4 = new object[2];
														array4[0] = array;
														array4[ExprUtility.Xor((-2097817526), (-2097817525))] = targetNs;
														session = ((AndroidJavaObject)(androidJavaObject2)).Call<AndroidJavaObject>((string)("createHintSession"), (array4));
														break;
													}
													}
												}
												break;
											}
											}
										}
										break;
									}
									}
								}
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 1:
										unsupported = (byte)(1) != 0;
										stateText = "createHintSession 返回空";
										return;
									default:
										num2 = ((session != null) ? 2 : 1);
										break;
									case 2:
									{
										IntPtr intPtr = AndroidJNI.GetObjectClass((((AndroidJavaObject)(session)).GetRawObject()));
										reportMethod = AndroidJNIHelper.GetMethodID((intPtr), (string)("reportActualWorkDuration"), (string)("(J)V"));
										updateTargetMethod = AndroidJNIHelper.GetMethodID((intPtr), (string)("updateTargetWorkDuration"), (string)("(J)V"));
										AndroidJNI.DeleteLocalRef((intPtr));
										preferPowerEfficiency = (byte)(0) != 0;
										if (sdkLevel >= ExprUtility.Multiply((-1468429859), (1466438143)))
										{
											try
											{
												switch (0)
												{
												default:
												{
													AndroidJavaObject androidJavaObject3 = session;
													object[] array5 = new object[1];
													array5[0] = (byte)(1) != 0;
													((AndroidJavaObject)(androidJavaObject3)).Call((string)("setPreferPowerEfficiency"), (array5));
													preferPowerEfficiency = (byte)(1) != 0;
													break;
												}
												}
											}
											catch (Exception ex)
											{
												switch (0)
												{
												default:
												{
													Exception ex2 = ex;
													Log.LogWarning((string)("[ADPF] setPreferPowerEfficiency 失败：{0}"), (string)(ex2.Message));
													break;
												}
												}
											}
										}
										switch (0)
										{
										}
										stateText = ((AdpfHintSession)(this)).FormatRunningState();
										Log.LogInfo((string)("[ADPF] 会话已创建 tids={0},{1} target={2}fps mode={3} preferPowerEfficiency={4}"), (num), (num3), (targetFps), (AdpfMode)((int)mode), ((preferPowerEfficiency ? ((byte)1) : ((byte)0))) != 0);
										return;
									}
									}
								}
							}
							IL_0143:
							array2 = array6;
							num2 = 0;
							break;
							IL_0096:
							num2 = 4;
							break;
						}
					}
				}
				}
			}
			catch (Exception ex3)
			{
				switch (0)
				{
				}
				Exception ex4 = ex3;
				Log.LogWarning((string)("[ADPF] 创建会话失败：{0}"), (string)(ex4.Message));
				((AdpfHintSession)(this)).CloseSession();
				unsupported = (byte)(1) != 0;
				stateText = "创建失败";
			}
		}

		private string FormatRunningState()
		{
			int num = 2;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 1:
					text2 = ((!preferPowerEfficiency) ? " 省电偏好失败" : " 省电偏好");
					goto IL_005e;
				default:
					if (sdkLevel >= 35)
					{
						num = 1;
						break;
					}
					text2 = string.Empty;
					goto IL_005e;
				case 0:
					{
						string text = (string)obj;
						return ZString.Format((string)("运行中（{0}）目标 {1}fps{2}"), (AdpfMode)((int)mode), (targetFps), (string)(text));
					}
					IL_005e:
					obj = text2;
					num = 0;
					break;
				}
			}
		}

		private static int FindBusiestThread(string threadName)
		{
			int num = 1;
			int result = default;
			long num3 = default;
			string[] directories = default;
			int num2 = default;
			long num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = -1;
					num3 = -1;
					directories = Directory.GetDirectories("/proc/self/task");
					num2 = 0;
					goto IL_01ac;
				case 0:
					{
						string text = directories[num2];
						try
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
								{
									string text2 = File.ReadAllText(System.IO.Path.Combine(text, "stat"));
									string[] array = text2.Substring(ExprUtility.Add((text2.LastIndexOf((char)(41))), (2))).Split((char)32, (StringSplitOptions)ExprUtility.Multiply((-1691519837), (0)));
									num4 = long.Parse(array[11]) + long.Parse(array[ExprUtility.Xor((-2121671537), (-2121671549))]);
									if (num4 > num3)
									{
										num = 0;
										continue;
									}
									break;
								}
								default:
									if (!(File.ReadAllText(System.IO.Path.Combine(text, "comm")).Trim() != threadName))
									{
										num = 1;
										continue;
									}
									break;
								case 0:
									num3 = num4;
									result = int.Parse(System.IO.Path.GetFileName(text));
									break;
								}
								break;
							}
						}
						catch (Exception)
						{
							switch (0)
							{
							case 0:
								break;
							}
						}
						num = 0;
						goto IL_0190;
					}
					IL_0190:
					switch (num)
					{
					case 1:
						if (num2 >= directories.Length)
						{
							return result;
						}
						goto end_IL_0009;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01ac;
					IL_01ac:
					num = 1;
					goto IL_0190;
					end_IL_0009:
					break;
				}
				num = 0;
			}
		}

		private void CloseSession()
		{
			switch (0)
			{
			}
			if (session == null)
			{
				return;
			}
			try
			{
				switch (0)
				{
				default:
					((AndroidJavaObject)(session)).Call((string)("close"), (Array.Empty<object>()));
					break;
				}
			}
			catch (Exception)
			{
				switch (0)
				{
				case 0:
					break;
				}
			}
			int num = 0;
			AdpfHintSession adpfHintSession3 = default;
			AdpfHintSession adpfHintSession = default;
			object obj = default;
			while (true)
			{
				AdpfHintSession adpfHintSession2;
				string text;
				switch (num)
				{
				case 1:
					adpfHintSession2 = adpfHintSession3;
					text = "已关闭（GM 关闭）";
					goto IL_00e6;
				case 2:
					adpfHintSession2 = adpfHintSession3;
					text = "已关闭";
					goto IL_00e6;
				case 3:
					{
						adpfHintSession.stateText = (string)obj;
						return;
					}
					IL_00e6:
					obj = text;
					adpfHintSession = adpfHintSession2;
					num = 3;
					continue;
				}
				((AndroidJavaObject)(session)).Dispose();
				session = null;
				if (mode != AdpfMode.Off)
				{
					adpfHintSession3 = this;
					num = 2;
				}
				else
				{
					adpfHintSession3 = this;
					num = 1;
				}
			}
		}

		private void OnApplicationPause(bool paused)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((AdpfHintSession)(this)).CloseSession();
					goto IL_0033;
				case 1:
					createAfterFrame = Time.frameCount + (1);
					goto IL_0033;
				case 3:
					{
						((AdpfHintSession)(this)).EnterIdle();
						return;
					}
					IL_0033:
					num = 3;
					continue;
				}
				if (unsupported)
				{
					return;
				}
				num = ((!paused) ? 1 : 0);
			}
		}

		private void OnDestroy()
		{
			switch (0)
			{
			}
			((AdpfHintSession)(this)).CloseSession();
			if ((UnityEngine.Object)(instance) == (UnityEngine.Object)(this))
			{
				instance = null;
			}
		}
	}
}
