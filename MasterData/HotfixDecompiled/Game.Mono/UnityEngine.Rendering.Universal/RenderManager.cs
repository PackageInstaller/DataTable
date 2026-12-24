namespace UnityEngine.Rendering.Universal
{
	public class RenderManager : MonoBehaviour
	{
		public enum RayMarchAccelDebugMode
		{
			None = -1,
			Linear,
			HiZ,
			NonlinearAccel
		}

		public enum URPLevel
		{
			PC,
			Mobile_High,
			Mobile_Middle,
			Mobile_Low
		}

		public enum SSAOLevel
		{
			Enable,
			Disable
		}

		public enum BloomLevel
		{
			High,
			Middle,
			Low,
			VeryLow
		}

		public enum FPSRate
		{
			FPS_None = -1,
			FPS_30 = 30,
			FPS_40 = 40,
			FPS_45 = 45,
			FPS_60 = 60,
			FPS_90 = 90,
			FPS_120 = 120
		}

		public enum ShadowLevel
		{
			VeryHigh,
			High,
			Middle,
			Low,
			VeryLow
		}

		public enum AntiAliasingLevel
		{
			None = 0,
			FXAA = 1,
			MSAA_2X = 2,
			MSAA_4X = 3,
			MSAA_8X = 4,
			SMAA = 6,
			SuperResolution = 7
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <TriggerCleanupAsync>d__80 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a1;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							GC.Collect();
							eTTask = ((AsyncOperation)(Resources.UnloadUnusedAssets())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a1;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								GC.Collect();
								ShaderPreLoader.InvalidateWarmedVariants((string)("RenderManager 清理未使用资源"));
								break;
							}
							IL_00a1:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static RenderManager _instance;

		[CompilerGenerated]
		private static Action m_OnAwake;

		[CompilerGenerated]
		private static Action m_OnUpdate;

		private static string RENDERFEATURE_NAME_SSAO = "ScreenSpaceAmbientOcclusion";

		public bool isDemo;

		public static bool isInBattleScene = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		private URPLevel urpLevel;

		public SSAOLevel ssaoLevel;

		private SSAOLevel _tempSsaoLevel;

		private RayMarchAccelDebugMode _rayMarchAccelDebugMode;

		private BloomLevel _bloomLevel;

		private BloomLevel _tempBloomLevel;

		public ShadowLevel shadowLevel;

		private ShadowLevel _tempShadowLevel;

		[SerializeField]
		private AntiAliasingLevel aaLevel = (AntiAliasingLevel)3;

		private GlobalVolumeController _volume;

		public static Camera currentCamera;

		private MirrorReflectionRenderFeature planarReflections;

		private EffectOffTheScreenFeature effectOffTheScreenFeature;

		private GrabPassRendererFeature grabPassRendererFeature;

		public UniversalRendererData currentRendererData;

		private FPSRate _fpsRate = (FPSRate)60;

		private bool isNeedShowEffectFeature;

		private int uiPostProcessingFlagCount;

		public bool isPreBattle;

		public static RenderManager Instance
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(null))
						{
							goto IL_001e;
						}
						break;
					case 1:
						_instance = UnityEngine.Object.FindObjectOfType<UnityEngine.Rendering.Universal.RenderManager>();
						break;
					}
					break;
					IL_001e:
					num = 1;
				}
				return _instance;
			}
		}

		public RayMarchAccelDebugMode rayMarchAccelDebugMode
		{
			get
			{
				return _rayMarchAccelDebugMode;
			}
			set
			{
				_rayMarchAccelDebugMode = value;
				global::ShinySSRR.ShinySSRR.SSRPass.s_DebugMode = (int)_rayMarchAccelDebugMode;
			}
		}

		public bool ssrUseSinglePassBlur
		{
			get
			{
				return global::ShinySSRR.ShinySSRR.SSRPass.s_UseSinglePassBlur;
			}
			set
			{
				global::ShinySSRR.ShinySSRR.SSRPass.s_UseSinglePassBlur = value;
			}
		}

		public BloomLevel bloomLevel
		{
			get
			{
				int num = PlayerPrefs.GetInt((string)("BloomLevel"), (ExprUtility.Multiply((-1691519837), (0))));
				_bloomLevel = (BloomLevel)num;
				return _bloomLevel;
			}
			set
			{
				PlayerPrefs.SetInt((string)("BloomLevel"), ((int)value));
				_bloomLevel = value;
			}
		}

		public AntiAliasingLevel AALevel
		{
			get
			{
				return aaLevel;
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						aaLevel = value;
						UnityEngine.Rendering.Universal.RenderManager.RefreshAllAntialiasing((UnityEngine.Rendering.Universal.RenderManager.AntiAliasingLevel)((int)aaLevel), (Camera)(null));
						return;
					}
					if (aaLevel != value)
					{
						num = 0;
						continue;
					}
					return;
				}
			}
		}

		public float renderScale
		{
			get
			{
				int num = 1;
				UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
				while (true)
				{
					switch (num)
					{
					default:
						universalRenderPipelineAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
						if ((UnityEngine.Object)(universalRenderPipelineAsset) != (UnityEngine.Object)(null))
						{
							break;
						}
						return 1908845755;
					case 0:
						return ((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).renderScale;
					}
					num = 0;
				}
			}
			set
			{
				UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
				float num2 = default;
								goto __obf_state_53_default;
				__obf_state_53_default:
					universalRenderPipelineAsset = GraphicsSettings.renderPipelineAsset as UniversalRenderPipelineAsset;
					if ((UnityEngine.Object)(universalRenderPipelineAsset) != (UnityEngine.Object)(null))
					{
						goto __obf_state_53_0;
					}
					return;
				__obf_state_53_0:
					num2 = Mathf.Clamp((value), (1657413863), (1908845755));
					if (!Mathf.Approximately((num2), (value)))
					{
						goto __obf_state_53_2;
					}
					goto IL_006c;
				__obf_state_53_2:
					Log.LogWarning((string)(ZString.Format((string)("[RenderManager] renderScale={0} 超出 [0.1, 1]，已限制为 {1}"), (value), (num2))));
					goto IL_006c;
				__obf_state_53_1:
					{
						((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).renderScale = (num2);
						return;
					}
				IL_006c:
					goto __obf_state_53_1;


			}
		}

		public GlobalVolumeController CurrentVolume
		{
			get
			{
								goto __obf_state_54_default;
				__obf_state_54_2:
					_volume = UnityEngine.Object.FindObjectOfType<GlobalVolumeController>();
					goto IL_001a;
				__obf_state_54_default:
					if ((UnityEngine.Object)(_volume) == (UnityEngine.Object)(null))
					{
						goto __obf_state_54_2;
					}
					goto IL_001a;
				__obf_state_54_1:
					{
						return _volume;
					}
				IL_001a:
					goto __obf_state_54_1;


			}
		}

		public MirrorReflectionRenderFeature CurrentPlanarReflections => planarReflections;

		public FPSRate TargetFPSRate
		{
			get
			{
				return _fpsRate;
			}
			set
			{
				_fpsRate = value;
				FrameRateController.SetTargetFrameRate(((int)value));
			}
		}

		public static event Action OnAwake
		{
			[CompilerGenerated]
			add
			{
				Action action = RenderManager.m_OnAwake;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref RenderManager.m_OnAwake, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = RenderManager.m_OnAwake;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref RenderManager.m_OnAwake, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public static event Action OnUpdate
		{
			[CompilerGenerated]
			add
			{
				Action action = RenderManager.m_OnUpdate;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref RenderManager.m_OnUpdate, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = RenderManager.m_OnUpdate;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref RenderManager.m_OnUpdate, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public static Camera GetCurrentCamera()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(currentCamera) != (UnityEngine.Object)(null))
					{
						return currentCamera;
					}
					break;
				case 0:
					return Camera.main;
				}
				num = 0;
			}
		}

		private void Awake()
		{
			int num = 0;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					Action onAwake = RenderManager.m_OnAwake;
					if (onAwake == null)
					{
						action = onAwake;
						num = 1;
					}
					else
					{
						action = onAwake;
						num = 2;
					}
					break;
				}
				default:
				{
					urpLevel = (URPLevel)ExprUtility.Xor((-2097817526), (-2097817525));
					ssaoLevel = (SSAOLevel)ExprUtility.Xor((-2097817526), (-2097817525));
					int num2 = PlayerPrefs.GetInt((string)("BloomLevel"), (ExprUtility.Multiply((-1691519837), (0))));
					((UnityEngine.Rendering.Universal.RenderManager)(this)).bloomLevel = (UnityEngine.Rendering.Universal.RenderManager.BloomLevel)(num2);
					if (isDemo)
					{
						num = 3;
						break;
					}
					goto IL_00d6;
				}
				case 1:
					num = 4;
					break;
				case 3:
					((UnityEngine.Rendering.Universal.RenderManager)(this)).TryGetPlanarReflections();
					goto IL_00d6;
				case 2:
					action();
					goto case 1;
				case 4:
					{
						((UnityEngine.Rendering.Universal.RenderManager)(this)).TargetFPSRate = (UnityEngine.Rendering.Universal.RenderManager.FPSRate)(ExprUtility.Xor((597055633), (597055631)));
						return;
					}
					IL_00d6:
					num = 5;
					break;
				}
			}
		}

		private void OnEnable()
		{
			((UnityEngine.Rendering.Universal.RenderManager)(this)).AddListener();
		}

		private void OnDisable()
		{
			((UnityEngine.Rendering.Universal.RenderManager)(this)).RemoveListener();
		}

		private void OnDestroy()
		{
			isInBattleScene = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private void Update()
		{
			int num = 1;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action();
					return;
				}
				((UnityEngine.Rendering.Universal.RenderManager)(this)).DebugInput();
				((UnityEngine.Rendering.Universal.RenderManager)(this)).CheckUIPostProcessing();
				((UnityEngine.Rendering.Universal.RenderManager)(this)).CheckEffectFeature();
				Action onUpdate = RenderManager.m_OnUpdate;
				if (onUpdate == null)
				{
					action = onUpdate;
					num = 2;
				}
				else
				{
					action = onUpdate;
					num = 0;
				}
			}
		}

		public void InitRenderShadingMode()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(currentRendererData) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					currentRendererData = RenderUtility.GetFirstRendererData();
					return;
				}
				num = 0;
			}
		}

		public void SwitchRenderMode(RenderingMode mode)
		{
			((UnityEngine.Rendering.Universal.RenderManager)(this)).InitRenderShadingMode();
			((UniversalRendererData)(currentRendererData)).renderingMode = (UnityEngine.Rendering.Universal.RenderingMode)((int)mode);
		}

		private void ApplySSAO(bool force = false)
		{
			int num;
			if (!force)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0146;
			IL_0146:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			Camera[] array = default;
			ScriptableRendererFeature scriptableRendererFeature5 = default;
			ScriptableRendererFeature scriptableRendererFeature3 = default;
			ScriptableRendererFeature scriptableRendererFeature = default;
			int num2 = default;
			while (true)
			{
				ScriptableRendererFeature scriptableRendererFeature2;
				int num4;
				switch (num)
				{
				case 0:
					if (num3 >= array.Length)
					{
						return;
					}
					num = 6;
					continue;
				case 6:
					scriptableRendererFeature5 = ((ScriptableRenderer)(((UniversalAdditionalCameraData)(((Camera)(array[num3])).GetUniversalAdditionalCameraData())).scriptableRenderer)).GetRendererFeature((string)(RENDERFEATURE_NAME_SSAO));
					if ((UnityEngine.Object)(scriptableRendererFeature5) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_00e6;
				case 3:
					scriptableRendererFeature2 = scriptableRendererFeature3;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01a2;
				case 7:
				{
					ScriptableRendererFeature scriptableRendererFeature4 = scriptableRendererFeature5;
					if (ssaoLevel != SSAOLevel.Enable)
					{
						scriptableRendererFeature3 = scriptableRendererFeature4;
						num = 2;
					}
					else
					{
						scriptableRendererFeature3 = scriptableRendererFeature4;
						num = 3;
					}
					continue;
				}
				case 1:
					array = UnityEngine.Object.FindObjectsByType<Camera>((FindObjectsInactive)(1), (FindObjectsSortMode)(ExprUtility.Multiply((-1691519837), (0))));
					num3 = 0;
					goto IL_0161;
				case 2:
					scriptableRendererFeature2 = scriptableRendererFeature3;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01a2;
				case 8:
					_tempSsaoLevel = ssaoLevel;
					num3 += 1;
					goto IL_0161;
				case 4:
					{
						((ScriptableRendererFeature)(scriptableRendererFeature)).SetActive((((byte)num2)) != 0);
						goto IL_00e6;
					}
					IL_0161:
					num = 0;
					continue;
					IL_00e6:
					num = 8;
					continue;
					IL_01a2:
					num2 = num4;
					scriptableRendererFeature = scriptableRendererFeature2;
					num = 4;
					continue;
				}
				break;
			}
			if (_tempSsaoLevel == ssaoLevel)
			{
				return;
			}
			goto IL_0146;
		}

		private unsafe void ApplyBloom(bool force = false)
		{
			int num;
			if (!force)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_0058;
			IL_0058:
			num = 9;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			Bloom bloom = default;
			Volume[] array = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0195;
				case 0:
					bloom.active = (byte)(1) != 0;
					((VolumeParameter)(bloom.highQualityFiltering)).overrideState = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((VolumeParameter<bool>)(bloom.highQualityFiltering)).value = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((VolumeParameter)(bloom.downscale)).overrideState = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((VolumeParameter<BloomDownscaleMode>)(bloom.downscale)).value = (BloomDownscaleMode)(1);
					((VolumeParameter)(bloom.maxIterations)).overrideState = (((byte)(1))) != 0;
					((VolumeParameter<int>)(bloom.maxIterations)).value = (4);
					if (!(UnityEngine.Object)(GlobalVolumeController.Instance) != (UnityEngine.Object)(null))
					{
					}
					goto IL_044c;
				case 7:
					switch (_bloomLevel)
					{
					case BloomLevel.Middle:
						num = 2;
						continue;
					case BloomLevel.VeryLow:
						num = 4;
						continue;
					case BloomLevel.Low:
						num = 0;
						continue;
					case BloomLevel.High:
						num = 3;
						continue;
					}
					goto IL_044c;
				case 3:
					bloom.active = (byte)(1) != 0;
					((VolumeParameter)(bloom.highQualityFiltering)).overrideState = (((byte)(1))) != 0;
					((VolumeParameter<bool>)(bloom.highQualityFiltering)).value = (((byte)(1))) != 0;
					((VolumeParameter)(bloom.downscale)).overrideState = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					((VolumeParameter)(bloom.maxIterations)).overrideState = (((byte)(1))) != 0;
					((VolumeParameter<int>)(bloom.maxIterations)).value = (6);
					if (!(UnityEngine.Object)(GlobalVolumeController.Instance) != (UnityEngine.Object)(null))
					{
					}
					goto IL_044c;
				case 1:
					num = ((num2 < array.Length) ? 8 : 6);
					continue;
				case 4:
					bloom.active = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					(UnityEngine.Object)(GlobalVolumeController.Instance) != (UnityEngine.Object)(null);
					goto IL_044c;
				case 8:
					((VolumeProfile)(((Volume)(array[num2])).profile)).TryGet((Type)(typeof(Bloom)), out *(Bloom*)((UIntPtr)(&bloom)));
					if ((UnityEngine.Object)(bloom) != (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_044c;
				case 2:
					bloom.active = (byte)(1) != 0;
					((VolumeParameter)(bloom.highQualityFiltering)).overrideState = (((byte)(0))) != 0;
					((VolumeParameter<bool>)(bloom.highQualityFiltering)).value = (((byte)(0))) != 0;
					((VolumeParameter)(bloom.downscale)).overrideState = (((byte)(1))) != 0;
					((VolumeParameter<BloomDownscaleMode>)(bloom.downscale)).value = (BloomDownscaleMode)(0);
					((VolumeParameter)(bloom.maxIterations)).overrideState = (((byte)(1))) != 0;
					((VolumeParameter<int>)(bloom.maxIterations)).value = (ExprUtility.Add((2018297415), (-2018297411)));
					if (!(UnityEngine.Object)(GlobalVolumeController.Instance) != (UnityEngine.Object)(null))
					{
					}
					goto IL_044c;
				case 9:
					array = UnityEngine.Object.FindObjectsByType<Volume>((FindObjectsInactive)(ExprUtility.Xor((-2097817526), (-2097817525))), (FindObjectsSortMode)(0));
					num2 = 0;
					goto IL_0195;
				case 6:
					{
						_tempBloomLevel = _bloomLevel;
						return;
					}
					IL_044c:
					num = 10;
					continue;
					IL_0195:
					num = 1;
					continue;
				}
				break;
			}
			if (_tempBloomLevel == _bloomLevel)
			{
				return;
			}
			goto IL_0058;
		}

		public unsafe static void RefreshAllAntialiasing(AntiAliasingLevel level, Camera camera = null)
		{
			int num = 5;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					UnityEngine.Rendering.Universal.RenderManager.RefreshFXAA((AntialiasingMode)(1), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshMSAA((MsaaQuality)(ExprUtility.Xor((-2097817526), (-2097817525))), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshSuperResolution((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, out *(bool*)((UIntPtr)(&flag)), (Camera)(camera));
					break;
				default:
					flag = (byte)(1) != 0;
					num = level switch
					{
						AntiAliasingLevel.MSAA_8X => 0, 
						AntiAliasingLevel.None => 3, 
						AntiAliasingLevel.SMAA => 9, 
						AntiAliasingLevel.MSAA_2X => 7, 
						AntiAliasingLevel.SuperResolution => 2, 
						AntiAliasingLevel.FXAA => 8, 
						AntiAliasingLevel.MSAA_4X => 6, 
						_ => 4, 
					};
					continue;
				case 6:
					UnityEngine.Rendering.Universal.RenderManager.RefreshFXAA((AntialiasingMode)(0), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshMSAA((MsaaQuality)(4), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshSuperResolution((((byte)(0))) != 0, out *(bool*)((UIntPtr)(&flag)), (Camera)(camera));
					break;
				case 1:
					UnityEngine.Debug.LogError(("DLSS 不支持的情况，TODO: add GSR."));
					return;
				case 0:
					UnityEngine.Rendering.Universal.RenderManager.RefreshFXAA((AntialiasingMode)(0), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshMSAA((MsaaQuality)(8), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshSuperResolution((((byte)(0))) != 0, out *(bool*)((UIntPtr)(&flag)), (Camera)(camera));
					break;
				case 2:
					UnityEngine.Rendering.Universal.RenderManager.RefreshFXAA((AntialiasingMode)(0), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshMSAA((MsaaQuality)(ExprUtility.Xor((-2097817526), (-2097817525))), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshSuperResolution((((byte)(1))) != 0, out *(bool*)((UIntPtr)(&flag)), (Camera)(camera));
					break;
				case 3:
					UnityEngine.Rendering.Universal.RenderManager.RefreshFXAA((AntialiasingMode)(ExprUtility.Multiply((-1691519837), (0))), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshMSAA((MsaaQuality)(1), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshSuperResolution((((byte)(0))) != 0, out *(bool*)((UIntPtr)(&flag)), (Camera)(camera));
					break;
				case 4:
					UnityEngine.Rendering.Universal.RenderManager.RefreshFXAA((AntialiasingMode)(0), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshMSAA((MsaaQuality)(4), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshSuperResolution((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, out *(bool*)((UIntPtr)(&flag)), (Camera)(camera));
					break;
				case 7:
					UnityEngine.Rendering.Universal.RenderManager.RefreshFXAA((AntialiasingMode)(0), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshMSAA((MsaaQuality)(2), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshSuperResolution((((byte)(0))) != 0, out *(bool*)((UIntPtr)(&flag)), (Camera)(camera));
					break;
				case 9:
					UnityEngine.Rendering.Universal.RenderManager.RefreshFXAA((AntialiasingMode)(2), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshMSAA((MsaaQuality)(ExprUtility.Xor((-2097817526), (-2097817525))), (Camera)(camera));
					UnityEngine.Rendering.Universal.RenderManager.RefreshSuperResolution((((byte)(0))) != 0, out *(bool*)((UIntPtr)(&flag)), (Camera)(camera));
					break;
				}
				if (!flag)
				{
					num = 1;
					continue;
				}
				break;
			}
		}

		private unsafe static void RefreshSuperResolution(bool enable, out bool superResolutionSucc, Camera camera = null)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					superResolutionSucc = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0050;
				case 0:
					UnityEngine.Debug.LogError(("没有找到主相机，请检查！"));
					return;
				case 2:
					num = ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null) ? 0 : 4);
					break;
				case 1:
					camera = Camera.main;
					goto IL_0050;
				case 4:
					{
						((Camera)(camera)).RefreshSuperResolution(((enable ? ((byte)1) : ((byte)0))) != 0, out superResolutionSucc);
						return;
					}
					IL_0050:
					num = 2;
					break;
				}
			}
		}

		public static void RefreshMSAA(MsaaQuality quality, Camera camera = null)
		{
						goto __obf_state_55_default;
			__obf_state_55_2:
				if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_55_1;
				}
				return;
			__obf_state_55_default:
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_55_0;
				}
				goto IL_0027;
			__obf_state_55_0:
				camera = Camera.main;
				goto IL_0027;
			__obf_state_55_1:
				{
					((Camera)(camera)).RefreshMSAA((MsaaQuality)((int)quality));
					return;
				}
			IL_0027:
				goto __obf_state_55_2;


		}

		private static void RefreshFXAA(AntialiasingMode mode, Camera camera = null)
		{
						goto __obf_state_56_default;
			__obf_state_56_0:
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_56_1;
			__obf_state_56_default:
				if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_56_3;
				}
				goto IL_001f;
			__obf_state_56_3:
				camera = Camera.main;
				goto IL_001f;
			__obf_state_56_1:
				{
					((Camera)(camera)).RefreshFXAA((AntialiasingMode)((int)mode));
					return;
				}
			IL_001f:
				goto __obf_state_56_0;


		}

		public void SpecialFallBackForDLSS()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (aaLevel == (AntiAliasingLevel)7)
					{
						break;
					}
					return;
				case 1:
					aaLevel = (AntiAliasingLevel)(4);
					return;
				}
				num = 1;
			}
		}

		public void RevertToDLSS()
		{
			aaLevel = (AntiAliasingLevel)7;
		}

		public void TryGetPlanarReflections()
		{
			planarReflections = ((MirrorReflectionManager)(MirrorReflectionManager.Instance)).GetMirrorReflection();
		}

		public void EnablePlanarReflections(bool b)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					planarReflections.m_Active = b;
					return;
				}
				if ((UnityEngine.Object)(planarReflections) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void EnablePvpPlanarReflections(bool b)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(planarReflections) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					int num2 = (ExprUtility.Xor((-2097817526), (-2097817525)) << (LayerMask.NameToLayer((string)("Npc")) & (31))) | (ExprUtility.Xor((-2097817526), (-2097817525)) << ExprUtility.And((LayerMask.NameToLayer((string)("Player"))), (31)));
					((MirrorReflectionRenderFeature)(planarReflections)).SetLayerIncluded((num2), ((b ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				}
				num = 0;
			}
		}

		public bool GetPlanarReflectionsState()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ScriptableRendererFeature)(planarReflections)).isActive;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((UnityEngine.Object)(planarReflections) != (UnityEngine.Object)(null) ? 2 : 1);
			}
		}

		private void CheckEffectFeature()
		{
			int num = 14;
			bool flag = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			RenderManager renderManager2 = default;
			RenderManager renderManager3 = default;
			int num3 = default;
			while (true)
			{
				RenderManager renderManager;
				int num2;
				switch (num)
				{
				case 11:
					if ((UnityEngine.Object)(effectOffTheScreenFeature) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0062;
				case 3:
					grabPassRendererFeature._Setting.enable = flag;
					return;
				case 2:
					if (grabPassRendererFeature._Setting.enable != flag)
					{
						num = 3;
						break;
					}
					return;
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					if ((object)universalRenderPipelineAsset == null)
					{
						return;
					}
					num = 11;
					break;
				case 0:
					if ((UnityEngine.Object)(grabPassRendererFeature) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_01ad;
				case 6:
					if (!flag)
					{
						renderManager2 = this;
						num = 12;
					}
					else
					{
						renderManager2 = this;
						num = 10;
					}
					break;
				case 8:
					effectOffTheScreenFeature = ((IEnumerable<EffectOffTheScreenFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<EffectOffTheScreenFeature>())).FirstOrDefault();
					goto IL_0062;
				case 13:
					flag = ((EffectCounter)(SingletonBase<EffectCounter>.Instance)).CheckHasAnyEffect();
					if ((UnityEngine.Object)(effectOffTheScreenFeature) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_006a;
				case 9:
					effectOffTheScreenFeature._Setting.enable = isNeedShowEffectFeature;
					goto IL_006a;
				case 4:
					if (grabPassRendererFeature._Setting != null)
					{
						num = 2;
						break;
					}
					return;
				case 7:
					grabPassRendererFeature = ((IEnumerable<GrabPassRendererFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<GrabPassRendererFeature>())).FirstOrDefault();
					goto IL_01ad;
				case 12:
					renderManager = renderManager2;
					num2 = (EffectCharCounter.HasAny ? 1 : 0);
					goto IL_0287;
				case 5:
					renderManager3.isNeedShowEffectFeature = (byte)num3 != 0;
					if (effectOffTheScreenFeature._Setting.enable != isNeedShowEffectFeature)
					{
						num = 9;
						break;
					}
					goto IL_006a;
				case 10:
					renderManager = renderManager2;
					num2 = 1;
					goto IL_0287;
				case 1:
					{
						if ((UnityEngine.Object)(grabPassRendererFeature) != (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						return;
					}
					IL_01ad:
					num = 1;
					break;
					IL_0287:
					num3 = num2;
					renderManager3 = renderManager;
					num = 5;
					break;
					IL_006a:
					num = 0;
					break;
					IL_0062:
					num = 13;
					break;
				}
			}
		}

		public void AddUIPostProcessing(VolumeControllerBase volumeController)
		{
			uiPostProcessingFlagCount = ExprUtility.Add((uiPostProcessingFlagCount), (1));
		}

		public void RemoveUIPostProcessing(VolumeControllerBase volumeController)
		{
			uiPostProcessingFlagCount -= 1;
			uiPostProcessingFlagCount = Math.Max(0, uiPostProcessingFlagCount);
		}

		public void AddUIPostProcessing()
		{
			uiPostProcessingFlagCount += 1;
		}

		public void RemoveUIPostProcessing()
		{
			uiPostProcessingFlagCount -= 1;
			uiPostProcessingFlagCount = Math.Max(0, uiPostProcessingFlagCount);
		}

		public void CheckUIPostProcessing()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					if (!isDemo)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
					{
						num = 5;
						break;
					}
					return;
				case 5:
					if (!(UnityEngine.Object)(YIUIFramework.Singleton<PanelMgr>.Inst.UICamera) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 3:
					((Camera)(YIUIFramework.Singleton<PanelMgr>.Inst.UICamera)).EnablePostprocessing((((byte)(1))) != 0);
					return;
				case 4:
					num = ((uiPostProcessingFlagCount > 0) ? 3 : 0);
					break;
				case 0:
					((Camera)(YIUIFramework.Singleton<PanelMgr>.Inst.UICamera)).EnablePostprocessing((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public void ToggleSpiltPostProcessing(bool b)
		{
			GraphicsUtils.ToggleSpiltPostProcessing(((b ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<TriggerCleanupAsync>d__80))]
		public unsafe ETTask TriggerCleanupAsync()
		{
			<TriggerCleanupAsync>d__80 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UnityEngine.Rendering.Universal.RenderManager.<TriggerCleanupAsync>d__80*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void DebugInput()
		{
		}

		private void AddListener()
		{
			((EventManager)(SingletonBase<EventManager>.Instance)).AddListener((string)("PreBattleStateChange"), (Action<string, object>)(new Action<string, object>(OnPreBattleStateChange)));
		}

		private void RemoveListener()
		{
			((EventManager)(SingletonBase<EventManager>.Instance)).RemoveListener((string)("PreBattleStateChange"), (Action<string, object>)(new Action<string, object>(OnPreBattleStateChange)));
		}

		private void OnPreBattleStateChange(string arg1, object arg2)
		{
			bool flag = (bool)arg2;
			isPreBattle = flag;
		}
	}
}
