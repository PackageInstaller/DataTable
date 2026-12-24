namespace UnityEngine.Rendering.Universal
{
	[ExcludeFromPreset]
	public class UniversalRenderPipelineAsset : RenderPipelineAsset, ISerializationCallbackReceiver
	{
		[Serializable]
		[ReloadGroup]
		public sealed class TextureResources
		{
			[Reload("Textures/BlueNoise64/L/LDR_LLL1_0.png", ReloadAttribute.Package.Root)]
			public Texture2D blueNoise64LTex;

			[Reload("Textures/BayerMatrix.png", ReloadAttribute.Package.Root)]
			public Texture2D bayerMatrixTex;

			public bool NeedsReload()
			{
				if (WrappersManagerImpl.IsPatched(1141))
				{
					return WrappersManagerImpl.GetPatch(1141).__Gen_Wrap_0(this);
				}
				if (!(blueNoise64LTex == null))
				{
					return bayerMatrixTex == null;
				}
				return true;
			}
		}

		[Serializable]
		public sealed class CustomSplitProcessingData
		{
			public VolumeProfile profile;
		}

		public enum RendererPipelineQuality
		{
			High,
			Medium
		}

		private Shader m_DefaultShader;

		private ScriptableRenderer[] m_Renderers = new ScriptableRenderer[1];

		[SerializeField]
		private int k_AssetVersion = 11;

		[SerializeField]
		private int k_AssetPreviousVersion = 11;

		[SerializeField]
		private RendererType m_RendererType = RendererType.UniversalRenderer;

		[SerializeField]
		[Obsolete("Use m_RendererDataList instead.")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal ScriptableRendererData m_RendererData;

		[SerializeField]
		internal ScriptableRendererData[] m_RendererDataList = new ScriptableRendererData[1];

		[SerializeField]
		internal int m_DefaultRendererIndex;

		[SerializeField]
		private bool m_RequireDepthTexture;

		[SerializeField]
		private bool m_RequireOpaqueTexture;

		[SerializeField]
		private Downsampling m_OpaqueDownsampling = Downsampling._2xBilinear;

		[SerializeField]
		private bool m_SupportsTerrainHoles = true;

		[SerializeField]
		private bool m_SupportsHDR = true;

		[SerializeField]
		private HDRColorBufferPrecision m_HDRColorBufferPrecision;

		[SerializeField]
		private MsaaQuality m_MSAA = MsaaQuality.Disabled;

		[SerializeField]
		private float m_RenderScale = 1f;

		[SerializeField]
		private UpscalingFilterSelection m_UpscalingFilter;

		[SerializeField]
		private bool m_FsrOverrideSharpness;

		[SerializeField]
		private float m_FsrSharpness = 0.92f;

		[SerializeField]
		private bool m_EnableLODCrossFade = true;

		[SerializeField]
		private LODCrossFadeDitheringType m_LODCrossFadeDitheringType = LODCrossFadeDitheringType.BlueNoise;

		[SerializeField]
		private ShEvalMode m_ShEvalMode;

		[SerializeField]
		private LightRenderingMode m_MainLightRenderingMode = LightRenderingMode.PerPixel;

		[SerializeField]
		private bool m_MainLightShadowsSupported = true;

		[SerializeField]
		private ShadowResolution m_MainLightShadowmapResolution = ShadowResolution._2048;

		[SerializeField]
		private LightRenderingMode m_AdditionalLightsRenderingMode = LightRenderingMode.PerPixel;

		[SerializeField]
		private int m_AdditionalLightsPerObjectLimit = 4;

		[SerializeField]
		private bool m_AdditionalLightShadowsSupported;

		[SerializeField]
		private ShadowResolution m_AdditionalLightsShadowmapResolution = ShadowResolution._2048;

		[SerializeField]
		private int m_AdditionalLightsShadowResolutionTierLow = AdditionalLightsDefaultShadowResolutionTierLow;

		[SerializeField]
		private int m_AdditionalLightsShadowResolutionTierMedium = AdditionalLightsDefaultShadowResolutionTierMedium;

		[SerializeField]
		private int m_AdditionalLightsShadowResolutionTierHigh = AdditionalLightsDefaultShadowResolutionTierHigh;

		[SerializeField]
		private bool m_ReflectionProbeBlending;

		[SerializeField]
		private bool m_ReflectionProbeBoxProjection;

		[SerializeField]
		private float m_ShadowDistance = 50f;

		[SerializeField]
		private int m_ShadowCascadeCount = 1;

		[SerializeField]
		private float m_Cascade2Split = 0.25f;

		[SerializeField]
		private Vector2 m_Cascade3Split = new Vector2(0.1f, 0.3f);

		[SerializeField]
		private Vector3 m_Cascade4Split = new Vector3(0.067f, 0.2f, 0.467f);

		[SerializeField]
		private float m_CascadeBorder = 0.2f;

		[SerializeField]
		private float m_ShadowDepthBias = 1f;

		[SerializeField]
		private float m_ShadowNormalBias = 1f;

		[SerializeField]
		private bool m_SoftShadowsSupported;

		[SerializeField]
		private bool m_ConservativeEnclosingSphere;

		[SerializeField]
		private int m_NumIterationsEnclosingSphere = 64;

		[SerializeField]
		private SoftShadowQuality m_SoftShadowQuality = SoftShadowQuality.Medium;

		[SerializeField]
		private LightCookieResolution m_AdditionalLightsCookieResolution = LightCookieResolution._2048;

		[SerializeField]
		private LightCookieFormat m_AdditionalLightsCookieFormat = LightCookieFormat.ColorHigh;

		[SerializeField]
		private bool m_UseSRPBatcher = true;

		[SerializeField]
		private bool m_SupportsDynamicBatching;

		[SerializeField]
		private bool m_MixedLightingSupported = true;

		[SerializeField]
		private bool m_SupportsLightCookies = true;

		[SerializeField]
		private bool m_SupportsLightLayers;

		[SerializeField]
		[Obsolete]
		private PipelineDebugLevel m_DebugLevel;

		[SerializeField]
		private StoreActionsOptimization m_StoreActionsOptimization;

		[SerializeField]
		private bool m_EnableRenderGraph;

		[SerializeField]
		private bool m_UseAdaptivePerformance = true;

		[SerializeField]
		private ColorGradingMode m_ColorGradingMode;

		[SerializeField]
		private int m_ColorGradingLutSize = 32;

		[SerializeField]
		private bool m_UseFastSRGBLinearConversion;

		[SerializeField]
		private bool m_SupportDataDrivenLensFlare = true;

		[SerializeField]
		private ShadowQuality m_ShadowType = ShadowQuality.HardShadows;

		[SerializeField]
		private bool m_LocalShadowsSupported;

		[SerializeField]
		private ShadowResolution m_LocalShadowsAtlasResolution = ShadowResolution._256;

		[SerializeField]
		private int m_MaxPixelLights;

		[SerializeField]
		private ShadowResolution m_ShadowAtlasResolution = ShadowResolution._256;

		[SerializeField]
		private VolumeFrameworkUpdateMode m_VolumeFrameworkUpdateMode;

		[SerializeField]
		private TextureResources m_Textures;

		public const int k_MinLutSize = 16;

		public const int k_MaxLutSize = 65;

		internal const int k_ShadowCascadeMinCount = 1;

		internal const int k_ShadowCascadeMaxCount = 4;

		public static readonly int AdditionalLightsDefaultShadowResolutionTierLow = 256;

		public static readonly int AdditionalLightsDefaultShadowResolutionTierMedium = 512;

		public static readonly int AdditionalLightsDefaultShadowResolutionTierHigh = 1024;

		private static GraphicsFormat[][] s_LightCookieFormatList = new GraphicsFormat[5][]
		{
			new GraphicsFormat[1] { GraphicsFormat.R8_UNorm },
			new GraphicsFormat[1] { GraphicsFormat.R16_UNorm },
			new GraphicsFormat[4]
			{
				GraphicsFormat.R5G6B5_UNormPack16,
				GraphicsFormat.B5G6R5_UNormPack16,
				GraphicsFormat.R5G5B5A1_UNormPack16,
				GraphicsFormat.B5G5R5A1_UNormPack16
			},
			new GraphicsFormat[3]
			{
				GraphicsFormat.A2B10G10R10_UNormPack32,
				GraphicsFormat.R8G8B8A8_SRGB,
				GraphicsFormat.B8G8R8A8_SRGB
			},
			new GraphicsFormat[1] { GraphicsFormat.B10G11R11_UFloatPack32 }
		};

		public bool effectOffTheScreenFeatureState;

		public bool useCustomToneMapping;

		[SerializeField]
		public bool m_SupportsUILinearSpace;

		[SerializeField]
		public bool m_SupportsOpenGLESMS;

		[SerializeField]
		public RendererPipelineQuality m_RendererPipelineQuality = RendererPipelineQuality.Medium;

		[SerializeField]
		private bool m_UseSplitProcessingData;

		[SerializeField]
		private CustomSplitProcessingData m_EffectProcessingData;

		[SerializeField]
		private int m_ShaderVariantLogLevel;

		[SerializeField]
		[Obsolete("This is obsolete, please use shadowCascadeCount instead.", false)]
		private ShadowCascadesOption m_ShadowCascades;

		public ScriptableRenderer scriptableRenderer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(997))
				{
					return WrappersManagerImpl.GetPatch(997).__Gen_Wrap_316(this);
				}
				if (m_RendererDataList?.Length > m_DefaultRendererIndex && m_RendererDataList[m_DefaultRendererIndex] == null)
				{
					Debug.LogError("Default renderer is missing from the current Pipeline Asset.", this);
					return null;
				}
				if (scriptableRendererData.isInvalidated || m_Renderers[m_DefaultRendererIndex] == null)
				{
					DestroyRenderer(ref m_Renderers[m_DefaultRendererIndex]);
					m_Renderers[m_DefaultRendererIndex] = scriptableRendererData.InternalCreateRenderer();
				}
				return m_Renderers[m_DefaultRendererIndex];
			}
		}

		internal ScriptableRendererData scriptableRendererData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(998))
				{
					return WrappersManagerImpl.GetPatch(998).__Gen_Wrap_382(this);
				}
				if (m_RendererDataList[m_DefaultRendererIndex] == null)
				{
					CreatePipeline();
				}
				return m_RendererDataList[m_DefaultRendererIndex];
			}
		}

		internal GraphicsFormat additionalLightsCookieFormat
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(999))
				{
					return WrappersManagerImpl.GetPatch(999).__Gen_Wrap_383(this);
				}
				GraphicsFormat graphicsFormat = GraphicsFormat.None;
				GraphicsFormat[] array = s_LightCookieFormatList[(int)m_AdditionalLightsCookieFormat];
				foreach (GraphicsFormat graphicsFormat2 in array)
				{
					if (SystemInfo.IsFormatSupported(graphicsFormat2, FormatUsage.Render))
					{
						graphicsFormat = graphicsFormat2;
						break;
					}
				}
				if (QualitySettings.activeColorSpace == ColorSpace.Gamma)
				{
					graphicsFormat = GraphicsFormatUtility.GetLinearFormat(graphicsFormat);
				}
				if (graphicsFormat == GraphicsFormat.None)
				{
					graphicsFormat = GraphicsFormat.R8G8B8A8_UNorm;
					Debug.LogWarning($"Additional Lights Cookie Format ({m_AdditionalLightsCookieFormat.ToString()}) is not supported by the platform. Falling back to {GraphicsFormatUtility.GetBlockSize(graphicsFormat) * 8}-bit format ({GraphicsFormatUtility.GetFormatString(graphicsFormat)})");
				}
				return graphicsFormat;
			}
		}

		internal Vector2Int additionalLightsCookieResolution
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1000))
				{
					return WrappersManagerImpl.GetPatch(1000).__Gen_Wrap_62(this);
				}
				return new Vector2Int((int)m_AdditionalLightsCookieResolution, (int)m_AdditionalLightsCookieResolution);
			}
		}

		internal int[] rendererIndexList
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1001))
				{
					return WrappersManagerImpl.GetPatch(1001).__Gen_Wrap_179(this);
				}
				int[] array = new int[m_RendererDataList.Length + 1];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = i - 1;
				}
				return array;
			}
		}

		public bool supportsCameraDepthTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1002))
				{
					return WrappersManagerImpl.GetPatch(1002).__Gen_Wrap_0(this);
				}
				return m_RequireDepthTexture;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1003))
				{
					WrappersManagerImpl.GetPatch(1003).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_RequireDepthTexture = value;
				}
			}
		}

		public bool supportsCameraOpaqueTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1004))
				{
					return WrappersManagerImpl.GetPatch(1004).__Gen_Wrap_0(this);
				}
				return m_RequireOpaqueTexture;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1005))
				{
					WrappersManagerImpl.GetPatch(1005).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_RequireOpaqueTexture = value;
				}
			}
		}

		public Downsampling opaqueDownsampling
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1006))
				{
					return WrappersManagerImpl.GetPatch(1006).__Gen_Wrap_253(this);
				}
				return m_OpaqueDownsampling;
			}
		}

		public bool supportsTerrainHoles
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1007))
				{
					return WrappersManagerImpl.GetPatch(1007).__Gen_Wrap_0(this);
				}
				return m_SupportsTerrainHoles;
			}
		}

		public StoreActionsOptimization storeActionsOptimization
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1008))
				{
					return WrappersManagerImpl.GetPatch(1008).__Gen_Wrap_384(this);
				}
				return m_StoreActionsOptimization;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1009))
				{
					WrappersManagerImpl.GetPatch(1009).__Gen_Wrap_385(this, value);
				}
				else
				{
					m_StoreActionsOptimization = value;
				}
			}
		}

		public bool supportsHDR
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(825))
				{
					return WrappersManagerImpl.GetPatch(825).__Gen_Wrap_0(this);
				}
				return m_SupportsHDR;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1010))
				{
					WrappersManagerImpl.GetPatch(1010).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_SupportsHDR = value;
				}
			}
		}

		public HDRColorBufferPrecision hdrColorBufferPrecision
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1011))
				{
					return WrappersManagerImpl.GetPatch(1011).__Gen_Wrap_386(this);
				}
				return m_HDRColorBufferPrecision;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1012))
				{
					WrappersManagerImpl.GetPatch(1012).__Gen_Wrap_387(this, value);
				}
				else
				{
					m_HDRColorBufferPrecision = value;
				}
			}
		}

		public int msaaSampleCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1013))
				{
					return WrappersManagerImpl.GetPatch(1013).__Gen_Wrap_12(this);
				}
				return (int)m_MSAA;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1014))
				{
					WrappersManagerImpl.GetPatch(1014).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_MSAA = (MsaaQuality)value;
				}
			}
		}

		public float renderScale
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1015))
				{
					return WrappersManagerImpl.GetPatch(1015).__Gen_Wrap_7(this);
				}
				return m_RenderScale;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1016))
				{
					WrappersManagerImpl.GetPatch(1016).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_RenderScale = ValidateRenderScale(value);
				}
			}
		}

		public bool enableLODCrossFade
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1020))
				{
					return WrappersManagerImpl.GetPatch(1020).__Gen_Wrap_0(this);
				}
				return m_EnableLODCrossFade;
			}
		}

		public LODCrossFadeDitheringType lodCrossFadeDitheringType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1021))
				{
					return WrappersManagerImpl.GetPatch(1021).__Gen_Wrap_389(this);
				}
				return m_LODCrossFadeDitheringType;
			}
		}

		public UpscalingFilterSelection upscalingFilter
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1022))
				{
					return WrappersManagerImpl.GetPatch(1022).__Gen_Wrap_390(this);
				}
				return m_UpscalingFilter;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1023))
				{
					WrappersManagerImpl.GetPatch(1023).__Gen_Wrap_391(this, value);
				}
				else
				{
					m_UpscalingFilter = value;
				}
			}
		}

		public bool fsrOverrideSharpness
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1024))
				{
					return WrappersManagerImpl.GetPatch(1024).__Gen_Wrap_0(this);
				}
				return m_FsrOverrideSharpness;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1025))
				{
					WrappersManagerImpl.GetPatch(1025).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_FsrOverrideSharpness = value;
				}
			}
		}

		public float fsrSharpness
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1026))
				{
					return WrappersManagerImpl.GetPatch(1026).__Gen_Wrap_7(this);
				}
				return m_FsrSharpness;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1027))
				{
					WrappersManagerImpl.GetPatch(1027).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_FsrSharpness = value;
				}
			}
		}

		public ShEvalMode shEvalMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1028))
				{
					return WrappersManagerImpl.GetPatch(1028).__Gen_Wrap_392(this);
				}
				return m_ShEvalMode;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(1029))
				{
					WrappersManagerImpl.GetPatch(1029).__Gen_Wrap_393(this, value);
				}
				else
				{
					m_ShEvalMode = value;
				}
			}
		}

		public LightRenderingMode mainLightRenderingMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1030))
				{
					return WrappersManagerImpl.GetPatch(1030).__Gen_Wrap_394(this);
				}
				return m_MainLightRenderingMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1031))
				{
					WrappersManagerImpl.GetPatch(1031).__Gen_Wrap_395(this, value);
				}
				else
				{
					m_MainLightRenderingMode = value;
				}
			}
		}

		public bool supportsMainLightShadows
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1032))
				{
					return WrappersManagerImpl.GetPatch(1032).__Gen_Wrap_0(this);
				}
				return m_MainLightShadowsSupported;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1033))
				{
					WrappersManagerImpl.GetPatch(1033).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_MainLightShadowsSupported = value;
				}
			}
		}

		public int mainLightShadowmapResolution
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1034))
				{
					return WrappersManagerImpl.GetPatch(1034).__Gen_Wrap_12(this);
				}
				return (int)m_MainLightShadowmapResolution;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1035))
				{
					WrappersManagerImpl.GetPatch(1035).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_MainLightShadowmapResolution = (ShadowResolution)value;
				}
			}
		}

		public LightRenderingMode additionalLightsRenderingMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1036))
				{
					return WrappersManagerImpl.GetPatch(1036).__Gen_Wrap_394(this);
				}
				return m_AdditionalLightsRenderingMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1037))
				{
					WrappersManagerImpl.GetPatch(1037).__Gen_Wrap_395(this, value);
				}
				else
				{
					m_AdditionalLightsRenderingMode = value;
				}
			}
		}

		public int maxAdditionalLightsCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1038))
				{
					return WrappersManagerImpl.GetPatch(1038).__Gen_Wrap_12(this);
				}
				return m_AdditionalLightsPerObjectLimit;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1039))
				{
					WrappersManagerImpl.GetPatch(1039).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_AdditionalLightsPerObjectLimit = ValidatePerObjectLights(value);
				}
			}
		}

		public bool supportsAdditionalLightShadows
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1042))
				{
					return WrappersManagerImpl.GetPatch(1042).__Gen_Wrap_0(this);
				}
				return m_AdditionalLightShadowsSupported;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1043))
				{
					WrappersManagerImpl.GetPatch(1043).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_AdditionalLightShadowsSupported = value;
				}
			}
		}

		public int additionalLightsShadowmapResolution
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1044))
				{
					return WrappersManagerImpl.GetPatch(1044).__Gen_Wrap_12(this);
				}
				return (int)m_AdditionalLightsShadowmapResolution;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1045))
				{
					WrappersManagerImpl.GetPatch(1045).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_AdditionalLightsShadowmapResolution = (ShadowResolution)value;
				}
			}
		}

		public int additionalLightsShadowResolutionTierLow
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1046))
				{
					return WrappersManagerImpl.GetPatch(1046).__Gen_Wrap_12(this);
				}
				return m_AdditionalLightsShadowResolutionTierLow;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(1047))
				{
					WrappersManagerImpl.GetPatch(1047).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_AdditionalLightsShadowResolutionTierLow = value;
				}
			}
		}

		public int additionalLightsShadowResolutionTierMedium
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1048))
				{
					return WrappersManagerImpl.GetPatch(1048).__Gen_Wrap_12(this);
				}
				return m_AdditionalLightsShadowResolutionTierMedium;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(1049))
				{
					WrappersManagerImpl.GetPatch(1049).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_AdditionalLightsShadowResolutionTierMedium = value;
				}
			}
		}

		public int additionalLightsShadowResolutionTierHigh
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1050))
				{
					return WrappersManagerImpl.GetPatch(1050).__Gen_Wrap_12(this);
				}
				return m_AdditionalLightsShadowResolutionTierHigh;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(1051))
				{
					WrappersManagerImpl.GetPatch(1051).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_AdditionalLightsShadowResolutionTierHigh = value;
				}
			}
		}

		public LightCookieResolution additionalLightsCookieResolutionPublic
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1053))
				{
					return WrappersManagerImpl.GetPatch(1053).__Gen_Wrap_398(this);
				}
				return m_AdditionalLightsCookieResolution;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1054))
				{
					WrappersManagerImpl.GetPatch(1054).__Gen_Wrap_399(this, value);
				}
				else
				{
					m_AdditionalLightsCookieResolution = value;
				}
			}
		}

		public bool reflectionProbeBlending
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1055))
				{
					return WrappersManagerImpl.GetPatch(1055).__Gen_Wrap_0(this);
				}
				return m_ReflectionProbeBlending;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(1056))
				{
					WrappersManagerImpl.GetPatch(1056).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_ReflectionProbeBlending = value;
				}
			}
		}

		public bool reflectionProbeBoxProjection
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1057))
				{
					return WrappersManagerImpl.GetPatch(1057).__Gen_Wrap_0(this);
				}
				return m_ReflectionProbeBoxProjection;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(1058))
				{
					WrappersManagerImpl.GetPatch(1058).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_ReflectionProbeBoxProjection = value;
				}
			}
		}

		public float shadowDistance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1059))
				{
					return WrappersManagerImpl.GetPatch(1059).__Gen_Wrap_7(this);
				}
				return m_ShadowDistance;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1060))
				{
					WrappersManagerImpl.GetPatch(1060).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_ShadowDistance = Mathf.Max(0f, value);
				}
			}
		}

		public int shadowCascadeCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1061))
				{
					return WrappersManagerImpl.GetPatch(1061).__Gen_Wrap_12(this);
				}
				return m_ShadowCascadeCount;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1062))
				{
					WrappersManagerImpl.GetPatch(1062).__Gen_Wrap_14(this, value);
					return;
				}
				if (value < 1 || value > 4)
				{
					throw new ArgumentException($"Value ({value}) needs to be between {1} and {4}.");
				}
				m_ShadowCascadeCount = value;
			}
		}

		public float cascade2Split
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1063))
				{
					return WrappersManagerImpl.GetPatch(1063).__Gen_Wrap_7(this);
				}
				return m_Cascade2Split;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(1064))
				{
					WrappersManagerImpl.GetPatch(1064).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_Cascade2Split = value;
				}
			}
		}

		public Vector2 cascade3Split
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1065))
				{
					return WrappersManagerImpl.GetPatch(1065).__Gen_Wrap_26(this);
				}
				return m_Cascade3Split;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(1066))
				{
					WrappersManagerImpl.GetPatch(1066).__Gen_Wrap_27(this, value);
				}
				else
				{
					m_Cascade3Split = value;
				}
			}
		}

		public Vector3 cascade4Split
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1067))
				{
					return WrappersManagerImpl.GetPatch(1067).__Gen_Wrap_251(this);
				}
				return m_Cascade4Split;
			}
			internal set
			{
				if (WrappersManagerImpl.IsPatched(1068))
				{
					WrappersManagerImpl.GetPatch(1068).__Gen_Wrap_400(this, value);
				}
				else
				{
					m_Cascade4Split = value;
				}
			}
		}

		public float cascadeBorder
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1069))
				{
					return WrappersManagerImpl.GetPatch(1069).__Gen_Wrap_7(this);
				}
				return m_CascadeBorder;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1070))
				{
					WrappersManagerImpl.GetPatch(1070).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_CascadeBorder = value;
				}
			}
		}

		public float shadowDepthBias
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1071))
				{
					return WrappersManagerImpl.GetPatch(1071).__Gen_Wrap_7(this);
				}
				return m_ShadowDepthBias;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1072))
				{
					WrappersManagerImpl.GetPatch(1072).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_ShadowDepthBias = ValidateShadowBias(value);
				}
			}
		}

		public float shadowNormalBias
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1075))
				{
					return WrappersManagerImpl.GetPatch(1075).__Gen_Wrap_7(this);
				}
				return m_ShadowNormalBias;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1076))
				{
					WrappersManagerImpl.GetPatch(1076).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_ShadowNormalBias = ValidateShadowBias(value);
				}
			}
		}

		public bool supportsSoftShadows
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1077))
				{
					return WrappersManagerImpl.GetPatch(1077).__Gen_Wrap_0(this);
				}
				return m_SoftShadowsSupported;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1078))
				{
					WrappersManagerImpl.GetPatch(1078).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_SoftShadowsSupported = value;
				}
			}
		}

		internal SoftShadowQuality softShadowQuality
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1079))
				{
					return WrappersManagerImpl.GetPatch(1079).__Gen_Wrap_401(this);
				}
				return m_SoftShadowQuality;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1080))
				{
					WrappersManagerImpl.GetPatch(1080).__Gen_Wrap_402(this, value);
				}
				else
				{
					m_SoftShadowQuality = value;
				}
			}
		}

		public bool supportsDynamicBatching
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1081))
				{
					return WrappersManagerImpl.GetPatch(1081).__Gen_Wrap_0(this);
				}
				return m_SupportsDynamicBatching;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1082))
				{
					WrappersManagerImpl.GetPatch(1082).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_SupportsDynamicBatching = value;
				}
			}
		}

		public bool supportsMixedLighting
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1083))
				{
					return WrappersManagerImpl.GetPatch(1083).__Gen_Wrap_0(this);
				}
				return m_MixedLightingSupported;
			}
		}

		public bool supportsLightCookies
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1084))
				{
					return WrappersManagerImpl.GetPatch(1084).__Gen_Wrap_0(this);
				}
				return m_SupportsLightCookies;
			}
		}

		[Obsolete("This is obsolete, UnityEngine.Rendering.ShaderVariantLogLevel instead.", false)]
		public bool supportsLightLayers
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1085))
				{
					return WrappersManagerImpl.GetPatch(1085).__Gen_Wrap_0(this);
				}
				return m_SupportsLightLayers;
			}
		}

		public bool useRenderingLayers
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1086))
				{
					return WrappersManagerImpl.GetPatch(1086).__Gen_Wrap_0(this);
				}
				return m_SupportsLightLayers;
			}
		}

		public VolumeFrameworkUpdateMode volumeFrameworkUpdateMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1087))
				{
					return WrappersManagerImpl.GetPatch(1087).__Gen_Wrap_403(this);
				}
				return m_VolumeFrameworkUpdateMode;
			}
		}

		[Obsolete("PipelineDebugLevel is deprecated and replaced to use the profiler. Calling debugLevel is not necessary.", false)]
		public PipelineDebugLevel debugLevel
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1088))
				{
					return WrappersManagerImpl.GetPatch(1088).__Gen_Wrap_404(this);
				}
				return PipelineDebugLevel.Disabled;
			}
		}

		public bool useSRPBatcher
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1089))
				{
					return WrappersManagerImpl.GetPatch(1089).__Gen_Wrap_0(this);
				}
				return m_UseSRPBatcher;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1090))
				{
					WrappersManagerImpl.GetPatch(1090).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_UseSRPBatcher = value;
				}
			}
		}

		internal bool enableRenderGraph
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1091))
				{
					return WrappersManagerImpl.GetPatch(1091).__Gen_Wrap_0(this);
				}
				return m_EnableRenderGraph;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1092))
				{
					WrappersManagerImpl.GetPatch(1092).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_EnableRenderGraph = value;
				}
			}
		}

		public ColorGradingMode colorGradingMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1093))
				{
					return WrappersManagerImpl.GetPatch(1093).__Gen_Wrap_405(this);
				}
				return m_ColorGradingMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1094))
				{
					WrappersManagerImpl.GetPatch(1094).__Gen_Wrap_406(this, value);
				}
				else
				{
					m_ColorGradingMode = value;
				}
			}
		}

		public int colorGradingLutSize
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1095))
				{
					return WrappersManagerImpl.GetPatch(1095).__Gen_Wrap_12(this);
				}
				return m_ColorGradingLutSize;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1096))
				{
					WrappersManagerImpl.GetPatch(1096).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_ColorGradingLutSize = Mathf.Clamp(value, 16, 65);
				}
			}
		}

		public bool useFastSRGBLinearConversion
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1097))
				{
					return WrappersManagerImpl.GetPatch(1097).__Gen_Wrap_0(this);
				}
				return m_UseFastSRGBLinearConversion;
			}
		}

		public bool supportDataDrivenLensFlare
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1098))
				{
					return WrappersManagerImpl.GetPatch(1098).__Gen_Wrap_0(this);
				}
				return m_SupportDataDrivenLensFlare;
			}
		}

		public bool useAdaptivePerformance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1099))
				{
					return WrappersManagerImpl.GetPatch(1099).__Gen_Wrap_0(this);
				}
				return m_UseAdaptivePerformance;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1100))
				{
					WrappersManagerImpl.GetPatch(1100).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_UseAdaptivePerformance = value;
				}
			}
		}

		public bool conservativeEnclosingSphere
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1101))
				{
					return WrappersManagerImpl.GetPatch(1101).__Gen_Wrap_0(this);
				}
				return m_ConservativeEnclosingSphere;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1102))
				{
					WrappersManagerImpl.GetPatch(1102).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_ConservativeEnclosingSphere = value;
				}
			}
		}

		public int numIterationsEnclosingSphere
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1103))
				{
					return WrappersManagerImpl.GetPatch(1103).__Gen_Wrap_12(this);
				}
				return m_NumIterationsEnclosingSphere;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1104))
				{
					WrappersManagerImpl.GetPatch(1104).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_NumIterationsEnclosingSphere = value;
				}
			}
		}

		public override Material defaultMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1105))
				{
					return WrappersManagerImpl.GetPatch(1105).__Gen_Wrap_82(this);
				}
				return GetMaterial(DefaultMaterialType.Standard);
			}
		}

		public override Material defaultParticleMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1106))
				{
					return WrappersManagerImpl.GetPatch(1106).__Gen_Wrap_82(this);
				}
				return GetMaterial(DefaultMaterialType.Particle);
			}
		}

		public override Material defaultLineMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1107))
				{
					return WrappersManagerImpl.GetPatch(1107).__Gen_Wrap_82(this);
				}
				return GetMaterial(DefaultMaterialType.Particle);
			}
		}

		public override Material defaultTerrainMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1108))
				{
					return WrappersManagerImpl.GetPatch(1108).__Gen_Wrap_82(this);
				}
				return GetMaterial(DefaultMaterialType.Terrain);
			}
		}

		public override Material defaultUIMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1109))
				{
					return WrappersManagerImpl.GetPatch(1109).__Gen_Wrap_82(this);
				}
				return GetMaterial(DefaultMaterialType.UnityBuiltinDefault);
			}
		}

		public override Material defaultUIOverdrawMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1110))
				{
					return WrappersManagerImpl.GetPatch(1110).__Gen_Wrap_82(this);
				}
				return GetMaterial(DefaultMaterialType.UnityBuiltinDefault);
			}
		}

		public override Material defaultUIETC1SupportedMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1111))
				{
					return WrappersManagerImpl.GetPatch(1111).__Gen_Wrap_82(this);
				}
				return GetMaterial(DefaultMaterialType.UnityBuiltinDefault);
			}
		}

		public override Material default2DMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1112))
				{
					return WrappersManagerImpl.GetPatch(1112).__Gen_Wrap_82(this);
				}
				return GetMaterial(DefaultMaterialType.Sprite);
			}
		}

		public override Material default2DMaskMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1113))
				{
					return WrappersManagerImpl.GetPatch(1113).__Gen_Wrap_82(this);
				}
				return GetMaterial(DefaultMaterialType.SpriteMask);
			}
		}

		public Material decalMaterial
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1114))
				{
					return WrappersManagerImpl.GetPatch(1114).__Gen_Wrap_82(this);
				}
				return GetMaterial(DefaultMaterialType.Decal);
			}
		}

		public override Shader defaultShader
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1115))
				{
					return WrappersManagerImpl.GetPatch(1115).__Gen_Wrap_268(this);
				}
				if (m_DefaultShader == null)
				{
					m_DefaultShader = Shader.Find(ShaderUtils.GetShaderPath(ShaderPathID.Lit));
				}
				return m_DefaultShader;
			}
		}

		public override string[] renderingLayerMaskNames
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1117))
				{
					return WrappersManagerImpl.GetPatch(1117).__Gen_Wrap_409(this);
				}
				return UniversalRenderPipelineGlobalSettings.instance.renderingLayerMaskNames;
			}
		}

		public override string[] prefixedRenderingLayerMaskNames
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1123))
				{
					return WrappersManagerImpl.GetPatch(1123).__Gen_Wrap_409(this);
				}
				return UniversalRenderPipelineGlobalSettings.instance.prefixedRenderingLayerMaskNames;
			}
		}

		[Obsolete("This is obsolete, please use renderingLayerMaskNames instead.", false)]
		public string[] lightLayerMaskNames
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1126))
				{
					return WrappersManagerImpl.GetPatch(1126).__Gen_Wrap_409(this);
				}
				return new string[0];
			}
		}

		public TextureResources textures
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1127))
				{
					return WrappersManagerImpl.GetPatch(1127).__Gen_Wrap_410(this);
				}
				if (m_Textures == null)
				{
					m_Textures = new TextureResources();
				}
				return m_Textures;
			}
		}

		public bool UseSplitProcessingData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1131))
				{
					return WrappersManagerImpl.GetPatch(1131).__Gen_Wrap_0(this);
				}
				return false;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1132))
				{
					WrappersManagerImpl.GetPatch(1132).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_UseSplitProcessingData = value;
				}
			}
		}

		public CustomSplitProcessingData effectProcessingData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1133))
				{
					return WrappersManagerImpl.GetPatch(1133).__Gen_Wrap_412(this);
				}
				return m_EffectProcessingData;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1134))
				{
					WrappersManagerImpl.GetPatch(1134).__Gen_Wrap_38(this, value);
				}
				else
				{
					m_EffectProcessingData = value;
				}
			}
		}

		[Obsolete("Use UniversalRenderPipelineGlobalSettings.instance.shaderVariantLogLevel", false)]
		public ShaderVariantLogLevel shaderVariantLogLevel
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1135))
				{
					return WrappersManagerImpl.GetPatch(1135).__Gen_Wrap_414(this);
				}
				return (ShaderVariantLogLevel)UniversalRenderPipelineGlobalSettings.instance.shaderVariantLogLevel;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1137))
				{
					WrappersManagerImpl.GetPatch(1137).__Gen_Wrap_416(this, value);
				}
				else
				{
					UniversalRenderPipelineGlobalSettings.instance.shaderVariantLogLevel = (UnityEngine.Rendering.ShaderVariantLogLevel)value;
				}
			}
		}

		[Obsolete("This is obsolete, please use shadowCascadeCount instead.", false)]
		public ShadowCascadesOption shadowCascadeOption
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1139))
				{
					return WrappersManagerImpl.GetPatch(1139).__Gen_Wrap_417(this);
				}
				return shadowCascadeCount switch
				{
					1 => ShadowCascadesOption.NoCascades, 
					2 => ShadowCascadesOption.TwoCascades, 
					4 => ShadowCascadesOption.FourCascades, 
					_ => throw new InvalidOperationException("Cascade count is not compatible with obsolete API, please use shadowCascadeCount instead."), 
				};
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1140))
				{
					WrappersManagerImpl.GetPatch(1140).__Gen_Wrap_418(this, value);
					return;
				}
				switch (value)
				{
				case ShadowCascadesOption.NoCascades:
					shadowCascadeCount = 1;
					break;
				case ShadowCascadesOption.TwoCascades:
					shadowCascadeCount = 2;
					break;
				case ShadowCascadesOption.FourCascades:
					shadowCascadeCount = 4;
					break;
				default:
					throw new InvalidOperationException("Cascade count is not compatible with obsolete API, please use shadowCascadeCount instead.");
				}
			}
		}

		public ScriptableRendererData LoadBuiltinRendererData(RendererType type = RendererType.UniversalRenderer)
		{
			if (WrappersManagerImpl.IsPatched(992))
			{
				return WrappersManagerImpl.GetPatch(992).__Gen_Wrap_379(this, type);
			}
			m_RendererDataList[0] = null;
			return m_RendererDataList[0];
		}

		protected override RenderPipeline CreatePipeline()
		{
			if (WrappersManagerImpl.IsPatched(993))
			{
				return WrappersManagerImpl.GetPatch(993).__Gen_Wrap_380(this);
			}
			if (m_RendererDataList == null)
			{
				m_RendererDataList = new ScriptableRendererData[1];
			}
			if (m_RendererDataList[m_DefaultRendererIndex] == null)
			{
				if (k_AssetPreviousVersion != k_AssetVersion)
				{
					return null;
				}
				if (m_RendererDataList[m_DefaultRendererIndex].GetType().ToString().Contains("Universal.ForwardRendererData"))
				{
					return null;
				}
				Debug.LogError("Default Renderer is missing, make sure there is a Renderer assigned as the default on the current Universal RP asset:" + UniversalRenderPipeline.asset.name, this);
				return null;
			}
			DestroyRenderers();
			UniversalRenderPipeline result = new UniversalRenderPipeline(this);
			CreateRenderers();
			ScriptableRendererData[] rendererDataList = m_RendererDataList;
			for (int i = 0; i < rendererDataList.Length; i++)
			{
				if (rendererDataList[i] is UniversalRendererData universalRendererData)
				{
					Blitter.Initialize(universalRendererData.shaders.coreBlitPS, universalRendererData.shaders.coreBlitColorAndDepthPS);
					break;
				}
			}
			return result;
		}

		internal void DestroyRenderers()
		{
			if (WrappersManagerImpl.IsPatched(792))
			{
				WrappersManagerImpl.GetPatch(792).__Gen_Wrap_1(this);
			}
			else if (m_Renderers != null)
			{
				for (int i = 0; i < m_Renderers.Length; i++)
				{
					DestroyRenderer(ref m_Renderers[i]);
				}
			}
		}

		private void DestroyRenderer(ref ScriptableRenderer renderer)
		{
			if (WrappersManagerImpl.IsPatched(793))
			{
				WrappersManagerImpl.GetPatch(793).__Gen_Wrap_315(this, ref renderer);
			}
			else if (renderer != null)
			{
				renderer.Dispose();
				renderer = null;
			}
		}

		protected override void OnValidate()
		{
			if (WrappersManagerImpl.IsPatched(994))
			{
				WrappersManagerImpl.GetPatch(994).__Gen_Wrap_1(this);
				return;
			}
			DestroyRenderers();
			base.OnValidate();
		}

		protected override void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(995))
			{
				WrappersManagerImpl.GetPatch(995).__Gen_Wrap_1(this);
				return;
			}
			DestroyRenderers();
			base.OnDisable();
		}

		private void CreateRenderers()
		{
			if (WrappersManagerImpl.IsPatched(798))
			{
				WrappersManagerImpl.GetPatch(798).__Gen_Wrap_1(this);
				return;
			}
			if (m_Renderers != null)
			{
				for (int i = 0; i < m_Renderers.Length; i++)
				{
					if (m_Renderers[i] != null)
					{
						Debug.LogError($"Creating renderers but previous instance wasn't properly destroyed: m_Renderers[{i}]");
					}
				}
			}
			if (m_Renderers == null || m_Renderers.Length != m_RendererDataList.Length)
			{
				m_Renderers = new ScriptableRenderer[m_RendererDataList.Length];
			}
			for (int j = 0; j < m_RendererDataList.Length; j++)
			{
				if (m_RendererDataList[j] != null)
				{
					m_Renderers[j] = m_RendererDataList[j].InternalCreateRenderer();
				}
			}
		}

		private Material GetMaterial(DefaultMaterialType materialType)
		{
			if (WrappersManagerImpl.IsPatched(996))
			{
				return WrappersManagerImpl.GetPatch(996).__Gen_Wrap_381(this, materialType);
			}
			return null;
		}

		public ScriptableRenderer GetRenderer(int index)
		{
			if (WrappersManagerImpl.IsPatched(791))
			{
				return WrappersManagerImpl.GetPatch(791).__Gen_Wrap_317(this, index);
			}
			if (index == -1)
			{
				index = m_DefaultRendererIndex;
			}
			if (index >= m_RendererDataList.Length || index < 0 || m_RendererDataList[index] == null)
			{
				Debug.LogWarning("Renderer at index " + index + " is missing, falling back to Default Renderer " + m_RendererDataList[m_DefaultRendererIndex].name, this);
				index = m_DefaultRendererIndex;
			}
			if (m_Renderers == null || m_Renderers.Length < m_RendererDataList.Length)
			{
				DestroyRenderers();
				CreateRenderers();
			}
			if (m_RendererDataList[index].isInvalidated || m_Renderers[index] == null)
			{
				DestroyRenderer(ref m_Renderers[index]);
				m_Renderers[index] = m_RendererDataList[index].InternalCreateRenderer();
			}
			return m_Renderers[index];
		}

		internal int GetAdditionalLightsShadowResolution(int additionalLightsShadowResolutionTier)
		{
			if (WrappersManagerImpl.IsPatched(1052))
			{
				return WrappersManagerImpl.GetPatch(1052).__Gen_Wrap_397(this, additionalLightsShadowResolutionTier);
			}
			if (additionalLightsShadowResolutionTier <= UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierLow)
			{
				return additionalLightsShadowResolutionTierLow;
			}
			if (additionalLightsShadowResolutionTier == UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierMedium)
			{
				return additionalLightsShadowResolutionTierMedium;
			}
			if (additionalLightsShadowResolutionTier >= UniversalAdditionalLightData.AdditionalLightsShadowResolutionTierHigh)
			{
				return additionalLightsShadowResolutionTierHigh;
			}
			return additionalLightsShadowResolutionTierMedium;
		}

		public void OnBeforeSerialize()
		{
			if (WrappersManagerImpl.IsPatched(1128))
			{
				WrappersManagerImpl.GetPatch(1128).__Gen_Wrap_1(this);
			}
		}

		public void OnAfterDeserialize()
		{
			if (WrappersManagerImpl.IsPatched(1129))
			{
				WrappersManagerImpl.GetPatch(1129).__Gen_Wrap_1(this);
				return;
			}
			if (k_AssetVersion < 3)
			{
				m_SoftShadowsSupported = m_ShadowType == ShadowQuality.SoftShadows;
				k_AssetPreviousVersion = k_AssetVersion;
				k_AssetVersion = 3;
			}
			if (k_AssetVersion < 4)
			{
				m_AdditionalLightShadowsSupported = m_LocalShadowsSupported;
				m_AdditionalLightsShadowmapResolution = m_LocalShadowsAtlasResolution;
				m_AdditionalLightsPerObjectLimit = m_MaxPixelLights;
				m_MainLightShadowmapResolution = m_ShadowAtlasResolution;
				k_AssetPreviousVersion = k_AssetVersion;
				k_AssetVersion = 4;
			}
			if (k_AssetVersion < 5)
			{
				if (m_RendererType == RendererType.Custom)
				{
					m_RendererDataList[0] = m_RendererData;
				}
				k_AssetPreviousVersion = k_AssetVersion;
				k_AssetVersion = 5;
			}
			if (k_AssetVersion < 6)
			{
				int shadowCascades = (int)m_ShadowCascades;
				if (shadowCascades == 2)
				{
					m_ShadowCascadeCount = 4;
				}
				else
				{
					m_ShadowCascadeCount = shadowCascades + 1;
				}
				k_AssetVersion = 6;
			}
			if (k_AssetVersion < 7)
			{
				k_AssetPreviousVersion = k_AssetVersion;
				k_AssetVersion = 7;
			}
			if (k_AssetVersion < 8)
			{
				k_AssetPreviousVersion = k_AssetVersion;
				m_CascadeBorder = 0.1f;
				k_AssetVersion = 8;
			}
			if (k_AssetVersion < 9)
			{
				if (m_AdditionalLightsShadowResolutionTierHigh == AdditionalLightsDefaultShadowResolutionTierHigh && m_AdditionalLightsShadowResolutionTierMedium == AdditionalLightsDefaultShadowResolutionTierMedium && m_AdditionalLightsShadowResolutionTierLow == AdditionalLightsDefaultShadowResolutionTierLow)
				{
					m_AdditionalLightsShadowResolutionTierHigh = (int)m_AdditionalLightsShadowmapResolution;
					m_AdditionalLightsShadowResolutionTierMedium = Mathf.Max(m_AdditionalLightsShadowResolutionTierHigh / 2, UniversalAdditionalLightData.AdditionalLightsShadowMinimumResolution);
					m_AdditionalLightsShadowResolutionTierLow = Mathf.Max(m_AdditionalLightsShadowResolutionTierMedium / 2, UniversalAdditionalLightData.AdditionalLightsShadowMinimumResolution);
				}
				k_AssetPreviousVersion = k_AssetVersion;
				k_AssetVersion = 9;
			}
			if (k_AssetVersion < 10)
			{
				k_AssetPreviousVersion = k_AssetVersion;
				k_AssetVersion = 10;
			}
			if (k_AssetVersion < 11)
			{
				k_AssetPreviousVersion = k_AssetVersion;
				k_AssetVersion = 11;
			}
		}

		private float ValidateShadowBias(float value)
		{
			if (WrappersManagerImpl.IsPatched(1073))
			{
				return WrappersManagerImpl.GetPatch(1073).__Gen_Wrap_60(this, value);
			}
			return Mathf.Max(0f, Mathf.Min(value, UniversalRenderPipeline.maxShadowBias));
		}

		private int ValidatePerObjectLights(int value)
		{
			if (WrappersManagerImpl.IsPatched(1040))
			{
				return WrappersManagerImpl.GetPatch(1040).__Gen_Wrap_397(this, value);
			}
			return Math.Max(0, Math.Min(value, UniversalRenderPipeline.maxPerObjectLights));
		}

		private float ValidateRenderScale(float value)
		{
			if (WrappersManagerImpl.IsPatched(1017))
			{
				return WrappersManagerImpl.GetPatch(1017).__Gen_Wrap_60(this, value);
			}
			return Mathf.Max(UniversalRenderPipeline.minRenderScale, Mathf.Min(value, UniversalRenderPipeline.maxRenderScale));
		}

		internal bool ValidateRendererDataList(bool partial = false)
		{
			if (WrappersManagerImpl.IsPatched(1130))
			{
				return WrappersManagerImpl.GetPatch(1130).__Gen_Wrap_411(this, partial);
			}
			int num = 0;
			for (int i = 0; i < m_RendererDataList.Length; i++)
			{
				num += ((!ValidateRendererData(i)) ? 1 : 0);
			}
			if (partial)
			{
				return num == 0;
			}
			return num != m_RendererDataList.Length;
		}

		internal bool ValidateRendererData(int index)
		{
			if (WrappersManagerImpl.IsPatched(789))
			{
				return WrappersManagerImpl.GetPatch(789).__Gen_Wrap_229(this, index);
			}
			if (index == -1)
			{
				index = m_DefaultRendererIndex;
			}
			if (index >= m_RendererDataList.Length)
			{
				return false;
			}
			return m_RendererDataList[index] != null;
		}

		public void <>iFixBaseProxy_OnValidate()
		{
			base.OnValidate();
		}

		public void <>iFixBaseProxy_OnDisable()
		{
			base.OnDisable();
		}

		public Material <>iFixBaseProxy_get_defaultMaterial()
		{
			return base.defaultMaterial;
		}

		public Material <>iFixBaseProxy_get_defaultParticleMaterial()
		{
			return base.defaultParticleMaterial;
		}

		public Material <>iFixBaseProxy_get_defaultLineMaterial()
		{
			return base.defaultLineMaterial;
		}

		public Material <>iFixBaseProxy_get_defaultTerrainMaterial()
		{
			return base.defaultTerrainMaterial;
		}

		public Material <>iFixBaseProxy_get_defaultUIMaterial()
		{
			return base.defaultUIMaterial;
		}

		public Material <>iFixBaseProxy_get_defaultUIOverdrawMaterial()
		{
			return base.defaultUIOverdrawMaterial;
		}

		public Material <>iFixBaseProxy_get_defaultUIETC1SupportedMaterial()
		{
			return base.defaultUIETC1SupportedMaterial;
		}

		public Material <>iFixBaseProxy_get_default2DMaterial()
		{
			return base.default2DMaterial;
		}

		public Material <>iFixBaseProxy_get_default2DMaskMaterial()
		{
			return base.default2DMaskMaterial;
		}

		public Shader <>iFixBaseProxy_get_defaultShader()
		{
			return base.defaultShader;
		}

		public string[] <>iFixBaseProxy_get_renderingLayerMaskNames()
		{
			return base.renderingLayerMaskNames;
		}

		public string[] <>iFixBaseProxy_get_prefixedRenderingLayerMaskNames()
		{
			return base.prefixedRenderingLayerMaskNames;
		}
	}
}
