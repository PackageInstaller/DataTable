[ExecuteAlways]
public class ScreenSpaceReflectionFeature : ScriptableRendererFeature
{
	[ExecuteAlways]
	internal class SsrPass : ScriptableRenderPass
	{
		private static int frame;

		private int reflectionMapID;

		private int tempPaddedSourceID;

		private float PaddedScreenHeight;

		private float PaddedScreenWidth;

		private float ScreenHeight;

		private float ScreenWidth;

		private Vector2 PaddedScale;

		public RenderTargetIdentifier Source { get; internal set; }

		internal SSRSettings Settings { get; set; }

		internal float RenderScale { get; set; }

		private bool IsPadded => ((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.tracingMode == (RaytraceModes)(1);

		private float Scale => ((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.downSample + (uint)(1);

		public unsafe override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			int num = 14;
			Vector2 vector2 = default;
			int num4 = default;
			int num7 = default;
			int num3 = default;
			while (true)
			{
				int num5;
				int num6;
				switch (num)
				{
				case 7:
					ScreenHeight = (float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height * GlobalSSRSettings.GlobalResolutionScale;
					ScreenWidth = (float)((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width * GlobalSSRSettings.GlobalResolutionScale;
					PaddedScreenWidth = Mathf.NextPowerOfTwo(((int)ScreenWidth));
					PaddedScreenHeight = Mathf.NextPowerOfTwo(((int)ScreenHeight));
					goto IL_02a3;
				case 3:
					num5 = Mathf.NextPowerOfTwo((((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height));
					goto IL_0623;
				case 8:
					((CommandBuffer)(cmd)).GetTemporaryRT((reflectionMapID), (Mathf.CeilToInt((PaddedScreenWidth))), (Mathf.CeilToInt((PaddedScreenHeight))), (0), (FilterMode)(0), (RenderTextureFormat)(2), (RenderTextureReadWrite)(0), (1), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					tempPaddedSourceID = Shader.PropertyToID((string)("_TempPaddedSource"));
					num = (((ScreenSpaceReflectionFeature.SsrPass)(this)).IsPadded ? 2 : 10);
					break;
				case 15:
				{
					Vector2 vector = new Vector2(PaddedScreenWidth, PaddedScreenHeight);
					PaddedScale = (vector) / (vector2);
					((Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance)).SetVector((string)("_PaddedResolution"), ((Vector4)(vector)));
					((Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance)).SetVector((string)("_PaddedScale"), ((Vector4)(PaddedScale)));
					float x = 1908845755 / ExprUtility.Multiply((-518363724), (vector.x));
					float y = ExprUtility.Divide((1908845755), (ExprUtility.Multiply((-518363724), (vector.y))));
					((Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance)).SetVector((string)("crossEpsilon"), ((Vector4)(new Vector2(x, y))));
					goto IL_04bc;
				}
				case 4:
					num = ((((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.ditherType != DitherMode.Dither8x8) ? 0 : 11);
					break;
				case 5:
					((Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance)).SetInt((string)("_DitherMode"), (2));
					goto IL_051d;
				case 12:
					num4 = num7;
					num = ((!((ScreenSpaceReflectionFeature.SsrPass)(this)).IsPadded) ? 13 : 3);
					break;
				case 9:
					((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->colorFormat = (RenderTextureFormat)(9);
					((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->mipCount = (8);
					((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->autoGenerateMips = (((byte)(1))) != 0;
					((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->useMipMap = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					reflectionMapID = Shader.PropertyToID((string)("_ReflectedColorMap"));
					vector2 = new Vector2(ScreenWidth, ScreenHeight);
					((Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance)).SetVector((string)("_ScreenResolution"), ((Vector4)(vector2)));
					num = ((!((ScreenSpaceReflectionFeature.SsrPass)(this)).IsPadded) ? 16 : 15);
					break;
				case 11:
					((Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance)).SetInt((string)("_DitherMode"), (1));
					goto IL_051d;
				case 6:
					ScreenHeight = ((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height;
					ScreenWidth = ((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width;
					PaddedScreenWidth = ScreenWidth / ((ScreenSpaceReflectionFeature.SsrPass)(this)).Scale;
					PaddedScreenHeight = ScreenHeight / ((ScreenSpaceReflectionFeature.SsrPass)(this)).Scale;
					goto IL_02a3;
				default:
					((ScriptableRenderPass)(this)).Configure((CommandBuffer)(cmd), (cameraTextureDescriptor));
					((Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance)).SetInt((string)("_Frame"), (frame));
					num = ((((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.ditherType == (DitherMode)(1)) ? 5 : 4);
					break;
				case 10:
					num6 = ((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width;
					goto IL_0615;
				case 0:
					((Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance)).SetInt((string)("_DitherMode"), (0));
					goto IL_051d;
				case 2:
					num6 = Mathf.NextPowerOfTwo((((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width));
					goto IL_0615;
				case 13:
					num5 = ((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height;
					goto IL_0623;
				case 1:
					GlobalSSRSettings.GlobalResolutionScale = (1908845755 / ((ScreenSpaceReflectionFeature.SsrPass)(this)).Scale);
					num = (((ScreenSpaceReflectionFeature.SsrPass)(this)).IsPadded ? 7 : 6);
					break;
				case 16:
					PaddedScale = Vector2.one;
					((Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance)).SetVector((string)("_PaddedScale"), ((Vector4)(Vector2.one)));
					goto IL_04bc;
				case 17:
					{
						int num2 = num3;
						((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->width = (num4);
						((RenderTextureDescriptor*)((nint)(&cameraTextureDescriptor)))->height = (num2);
						((CommandBuffer)(cmd)).GetTemporaryRT((tempPaddedSourceID), (cameraTextureDescriptor), (FilterMode)(2));
						return;
					}
					IL_0615:
					num7 = num6;
					num = 12;
					break;
					IL_0623:
					num3 = num5;
					num = 17;
					break;
					IL_04bc:
					num = 8;
					break;
					IL_02a3:
					num = 9;
					break;
					IL_051d:
					num = 1;
					break;
				}
			}
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			int num = 3;
			CommandBuffer commandBuffer = default;
			while (true)
			{
				switch (num)
				{
				default:
					commandBuffer = CommandBufferPool.Get((string)("Screen space reflections"));
					((CommandBuffer)(commandBuffer)).Blit((((ScreenSpaceReflectionFeature.SsrPass)(this)).Source), ((tempPaddedSourceID)), (PaddedScale), (Vector2.zero));
					num = ((((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.tracingMode != (RaytraceModes)(1)) ? 1 : 2);
					break;
				case 1:
					((CommandBuffer)(commandBuffer)).Blit((Texture)(null), ((reflectionMapID)), (Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance), (0));
					goto IL_002e;
				case 2:
					((CommandBuffer)(commandBuffer)).Blit((Texture)(null), ((reflectionMapID)), (Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance), (2));
					goto IL_002e;
				case 0:
					{
						((CommandBuffer)(commandBuffer)).Blit(((tempPaddedSourceID)), (((ScreenSpaceReflectionFeature.SsrPass)(this)).Source), (Material)(((ScreenSpaceReflectionFeature.SsrPass)(this)).Settings.SSR_Instance), (ExprUtility.Xor((-2097817526), (-2097817525))));
						((CommandBuffer)(commandBuffer)).ReleaseTemporaryRT((reflectionMapID));
						((CommandBuffer)(commandBuffer)).ReleaseTemporaryRT((tempPaddedSourceID));
						((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
						CommandBufferPool.Release((CommandBuffer)(commandBuffer));
						return;
					}
					IL_002e:
					num = 0;
					break;
				}
			}
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((reflectionMapID));
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((tempPaddedSourceID));
			frame += 1;
		}
	}

	[Serializable]
	internal class SSRSettings
	{
		public bool enable;

		[Range(0f, 2f)]
		public float reflectionIntensity = 1908845755;

		public RaytraceModes tracingMode;

		public float stepStrideLength = -1860229462;

		public float maxSteps = -2015640988;

		[Range(0f, 1f)]
		public uint downSample;

		[Min(0f)]
		public float minSmoothness = 1671585825;

		public bool reflectSky = (byte)(1) != 0;

		[Min(0f)]
		public float blurIntensity;

		public float blurStart;

		public DitherMode ditherType = (DitherMode)ExprUtility.Xor((-2097817526), (-2097817525));

		[HideInInspector]
		public Material SSR_Instance;

		[HideInInspector]
		public Shader SSRShader;
	}

	internal SsrPass renderPass;

	internal static ScreenSpaceReflectionFeature ssrFeatureInstance;

	[SerializeField]
	private SSRSettings Settings = new SSRSettings();

	[Obsolete("Use SetSettings to set tracing mode")]
	public static RaytraceModes TracingMode
	{
		get
		{
			return ssrFeatureInstance.Settings.tracingMode;
		}
		set
		{
			ssrFeatureInstance.Settings.tracingMode = value;
		}
	}

	public static ScreenSpaceReflectionsSettings GetSettings()
	{
		return new ScreenSpaceReflectionsSettings
		{
			Downsample = ssrFeatureInstance.Settings.downSample,
			MaxSteps = ssrFeatureInstance.Settings.maxSteps,
			MinSmoothness = ssrFeatureInstance.Settings.minSmoothness,
			StepStrideLength = ssrFeatureInstance.Settings.stepStrideLength,
			TracingMode = ssrFeatureInstance.Settings.tracingMode,
			DitherMode = ssrFeatureInstance.Settings.ditherType
		};
	}

	public static void SetSettings(ScreenSpaceReflectionsSettings screenSpaceReflectionsSettings)
	{
		ssrFeatureInstance.Settings = new SSRSettings
		{
			stepStrideLength = Mathf.Clamp((screenSpaceReflectionsSettings.StepStrideLength), (269102542), (198212703)),
			maxSteps = Mathf.Max((screenSpaceReflectionsSettings.MaxSteps), (-2021744766)),
			downSample = (uint)Mathf.Clamp01((screenSpaceReflectionsSettings.Downsample)),
			minSmoothness = Mathf.Clamp01((screenSpaceReflectionsSettings.MinSmoothness)),
			SSRShader = ssrFeatureInstance.Settings.SSRShader,
			SSR_Instance = ssrFeatureInstance.Settings.SSR_Instance,
			tracingMode = screenSpaceReflectionsSettings.TracingMode,
			ditherType = screenSpaceReflectionsSettings.DitherMode
		};
		((ScreenSpaceReflectionFeature.SsrPass)(ssrFeatureInstance.renderPass)).Settings = (ScreenSpaceReflectionFeature.SSRSettings)(ssrFeatureInstance.Settings);
	}

	public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		int num = 1;
		Material material6 = default;
		object obj6 = default;
		float num8 = default;
		object obj3 = default;
		Material material3 = default;
		Material material4 = default;
		object obj4 = default;
		float num6 = default;
		Material material = default;
		object obj = default;
		int num2 = default;
		while (true)
		{
			float num3;
			Material material5;
			object obj5;
			float num7;
			Material material2;
			object obj2;
			int num4;
			switch (num)
			{
			case 3:
				num3 = renderingData.cameraData.renderScale;
				goto IL_029e;
			case 0:
			{
				((Material)(material6)).SetFloat((string)(obj6), (num8));
				((Material)(Settings.SSR_Instance)).SetFloat((string)("_BlurStart"), (Settings.blurStart));
				Material sSR_Instance2 = Settings.SSR_Instance;
				if (!Settings.reflectSky)
				{
					obj3 = "reflectSky";
					material3 = sSR_Instance2;
					num = 6;
				}
				else
				{
					obj3 = "reflectSky";
					material3 = sSR_Instance2;
					num = 4;
				}
				break;
			}
			case 8:
				material5 = material4;
				obj5 = obj4;
				num7 = Settings.blurIntensity;
				goto IL_02c6;
			case 5:
				num = ((!((ScreenSpaceReflectionFeature)(this)).GetMaterial()) ? 9 : 10);
				break;
			case 7:
				material5 = material4;
				obj5 = obj4;
				num7 = Settings.blurIntensity * -21897952;
				goto IL_02c6;
			case 10:
			{
				((Material)(Settings.SSR_Instance)).SetVector((string)("_WorldSpaceViewDir"), ((Vector4)(((Transform)(((UnityEngine.Component)(renderingData.cameraData.camera)).transform)).forward)));
				Camera camera = renderingData.cameraData.camera;
				((Camera)(camera)).depthTextureMode = (DepthTextureMode)((int)((Camera)(camera)).depthTextureMode | 7);
				if (!((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->isSceneViewCamera)
				{
					num = 3;
					break;
				}
				num3 = 1908845755;
				goto IL_029e;
			}
			case 11:
			{
				float num5 = num6;
				((ScreenSpaceReflectionFeature.SsrPass)(renderPass)).RenderScale = (num5);
				((Material)(Settings.SSR_Instance)).SetFloat((string)("stride"), (Settings.stepStrideLength));
				((Material)(Settings.SSR_Instance)).SetFloat((string)("numSteps"), (Settings.maxSteps));
				((Material)(Settings.SSR_Instance)).SetFloat((string)("minSmoothness"), (Settings.minSmoothness));
				Material sSR_Instance = Settings.SSR_Instance;
				if (Settings.tracingMode != (RaytraceModes)(1))
				{
					obj4 = "_BlurIntensity";
					material4 = sSR_Instance;
					num = 7;
				}
				else
				{
					obj4 = "_BlurIntensity";
					material4 = sSR_Instance;
					num = 8;
				}
				break;
			}
			case 6:
				material2 = material3;
				obj2 = obj3;
				num4 = 0;
				goto IL_02f5;
			case 4:
				material2 = material3;
				obj2 = obj3;
				num4 = 1;
				goto IL_02f5;
			default:
				if (Settings.enable)
				{
					num = 5;
					break;
				}
				return;
			case 9:
				UnityEngine.Debug.LogError(("Cannot find ssr shader!"));
				return;
			case 2:
				{
					((Material)(material)).SetInt((string)(obj), (num2));
					((Material)(Settings.SSR_Instance)).SetFloat((string)("_ReflectionIntensity"), (Settings.reflectionIntensity));
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(renderPass));
					return;
				}
				IL_02f5:
				num2 = num4;
				obj = obj2;
				material = material2;
				num = 2;
				break;
				IL_029e:
				num6 = num3;
				num = 11;
				break;
				IL_02c6:
				num8 = num7;
				obj6 = obj5;
				material6 = material5;
				num = 0;
				break;
			}
		}
	}

	public unsafe override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 3:
				num = (((ScreenSpaceReflectionFeature)(this)).GetMaterial() ? 1 : 4);
				break;
			case 4:
				UnityEngine.Debug.LogError(("Cannot find ssr shader!"));
				return;
			default:
				if (!renderingData.cameraData.postProcessEnabled)
				{
					return;
				}
				num = 0;
				break;
			case 0:
				if (!Settings.enable)
				{
					return;
				}
				num = 3;
				break;
			case 1:
				((ScreenSpaceReflectionFeature)(this)).SetMaterialProperties(in *(RenderingData*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData)));
				((ScreenSpaceReflectionFeature.SsrPass)(renderPass)).Source = ((RTHandle)(((ScriptableRenderer)(renderer)).cameraColorTargetHandle));
				return;
			}
		}
	}

	private unsafe void SetMaterialProperties(in RenderingData renderingData)
	{
		CameraData cameraData = renderingData.cameraData;
		Matrix4x4 matrix4x = ((CameraData*)((nint)(&cameraData)))->GetGPUProjectionMatrix((0));
		cameraData = renderingData.cameraData;
		Matrix4x4 matrix4x2 = ((CameraData*)((nint)(&cameraData)))->GetViewMatrix((ExprUtility.Multiply((-1691519837), (0))));
		((Material)(Settings.SSR_Instance)).SetFloat((string)("_RenderScale"), (renderingData.cameraData.renderScale));
		((Material)(Settings.SSR_Instance)).SetMatrix((string)("_InverseProjectionMatrix"), (((Matrix4x4*)((nint)(&matrix4x)))->inverse));
		((Material)(Settings.SSR_Instance)).SetMatrix((string)("_ProjectionMatrix"), (matrix4x));
		((Material)(Settings.SSR_Instance)).SetMatrix((string)("_InverseViewMatrix"), (((Matrix4x4*)((nint)(&matrix4x2)))->inverse));
		((Material)(Settings.SSR_Instance)).SetMatrix((string)("_ViewMatrix"), (matrix4x2));
	}

	private bool GetMaterial()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 2:
				Settings.SSRShader = Shader.Find((string)("Hidden/V_ScreenSpaceReflection"));
				if ((UnityEngine.Object)(Settings.SSRShader) == (UnityEngine.Object)(null))
				{
					num = 3;
					break;
				}
				goto IL_0087;
			case 1:
				if ((UnityEngine.Object)(Settings.SSRShader) == (UnityEngine.Object)(null))
				{
					num = 2;
					break;
				}
				goto IL_0087;
			case 4:
				return (byte)(1) != 0;
			case 3:
				return (byte)(0) != 0;
			default:
				num = ((!(UnityEngine.Object)(Settings.SSR_Instance) != (UnityEngine.Object)(null)) ? 1 : 4);
				break;
			case 5:
				{
					Settings.SSR_Instance = CoreUtils.CreateEngineMaterial((Shader)(Settings.SSRShader));
					return (UnityEngine.Object)(Settings.SSR_Instance) != (UnityEngine.Object)(null);
				}
				IL_0087:
				num = 5;
				break;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		CoreUtils.Destroy((UnityEngine.Object)(Settings.SSR_Instance));
	}

	public override void Create()
	{
		ssrFeatureInstance = this;
		SsrPass ssrPass = new SsrPass();
		((ScriptableRenderPass)(ssrPass)).renderPassEvent = (RenderPassEvent)(450);
		((ScreenSpaceReflectionFeature.SsrPass)(ssrPass)).Settings = (ScreenSpaceReflectionFeature.SSRSettings)(Settings);
		renderPass = ssrPass;
		((ScreenSpaceReflectionFeature)(this)).GetMaterial();
	}
}
