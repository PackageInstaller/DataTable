namespace UnityEngine.Rendering.Universal
{
	[ImageEffectAllowedInSceneView]
	[ExecuteAlways]
	[RequireComponent(typeof(Camera))]
	[DisallowMultipleComponent]
	public class UniversalAdditionalCameraData : MonoBehaviour, ISerializationCallbackReceiver, IAdditionalData
	{
		private const string k_GizmoPath = "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/";

		private const string k_BaseCameraGizmoPath = "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_Base.png";

		private const string k_OverlayCameraGizmoPath = "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_Base.png";

		private const string k_PostProcessingGizmoPath = "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_PostProcessing.png";

		[FormerlySerializedAs("renderShadows")]
		[SerializeField]
		private bool m_RenderShadows = true;

		[SerializeField]
		private CameraOverrideOption m_RequiresDepthTextureOption = CameraOverrideOption.UsePipelineSettings;

		[SerializeField]
		private CameraOverrideOption m_RequiresOpaqueTextureOption = CameraOverrideOption.UsePipelineSettings;

		[SerializeField]
		private CameraRenderType m_CameraType;

		[SerializeField]
		private List<Camera> m_Cameras = new List<Camera>();

		[SerializeField]
		private int m_RendererIndex = -1;

		[SerializeField]
		private LayerMask m_VolumeLayerMask = 1;

		[SerializeField]
		private Transform m_VolumeTrigger;

		[SerializeField]
		private VolumeFrameworkUpdateMode m_VolumeFrameworkUpdateModeOption = VolumeFrameworkUpdateMode.UsePipelineSettings;

		[Tooltip("Allow SGSR2 temporal upscaling on this camera")]
		public bool allowSGSR2;

		public SGSR2Mode sgsr2Mode;

		public float sgsr2QualityScale = 1.5f;

		[Range(0f, 1f)]
		public float sgsr2MinLerpContribution = 0.3f;

		public bool sgsr2DetectCameraCuts = true;

		public bool sgsr2EnableJitter = true;

		public bool sgsr2Use5Tap = true;

		public bool sgsr2ComputeThinFeature;

		public bool sgsr2EnablePixelLock = true;

		public bool sgsr2EnableSharpening = true;

		[Range(1f, 1.5f)]
		public float sgsr2Sharpness = 1.12f;

		public bool sgsr2CSUse5Tap;

		[Tooltip("3-Pass CS stopped-motion history rejection A/B mode. Changing this option resets history.")]
		public SGSR2CSStoppedHistoryMode sgsr2CSStoppedHistory = SGSR2CSStoppedHistoryMode.TightBoxClip;

		[Tooltip("3-Pass CS edge-history motion/color rejection A/B mode. Changing this option resets history.")]
		public SGSR2CSEdgeHistoryMode sgsr2CSEdgeHistory = SGSR2CSEdgeHistoryMode.MotionColorRejection;

		public bool sgsr2CSDetectCameraCuts = true;

		public bool sgsr2CSEnableJitter = true;

		[SerializeField]
		private bool m_RenderPostProcessing;

		[SerializeField]
		private AntialiasingMode m_Antialiasing;

		[SerializeField]
		private AntialiasingQuality m_AntialiasingQuality = AntialiasingQuality.High;

		[SerializeField]
		private bool m_StopNaN;

		[SerializeField]
		private bool m_Dithering;

		[SerializeField]
		private bool m_ClearDepth = true;

		[SerializeField]
		private bool m_AllowXRRendering = true;

		[SerializeField]
		private bool m_AllowHDROutput = true;

		[SerializeField]
		internal bool m_OverrideDOF;

		[SerializeField]
		internal bool m_OverrideDOF_Mode;

		[SerializeField]
		internal DepthOfFieldMode m_DOFMode;

		[SerializeField]
		internal bool m_OverrideDOF_FocusMode;

		[SerializeField]
		internal DepthOfFieldFocusMode m_DOFFocusMode;

		[SerializeField]
		internal bool m_OverrideDOF_GaussianStart;

		[SerializeField]
		internal float m_DOFGaussianStart = 10f;

		[SerializeField]
		internal bool m_OverrideDOF_GaussianEnd;

		[SerializeField]
		internal float m_DOFGaussianEnd = 30f;

		[SerializeField]
		internal bool m_OverrideDOF_GaussianMaxRadius;

		[SerializeField]
		internal float m_DOFGaussianMaxRadius = 1f;

		[SerializeField]
		internal bool m_OverrideDOF_HighQualitySampling;

		[SerializeField]
		internal bool m_DOFHighQualitySampling;

		[SerializeField]
		internal bool m_OverrideDOF_BokehQuality;

		[SerializeField]
		internal BokehQuality m_DOFBokehQuality = BokehQuality.High;

		[SerializeField]
		internal bool m_OverrideDOF_FocusDistance;

		[SerializeField]
		internal float m_DOFFocusDistance = 10f;

		[SerializeField]
		internal bool m_OverrideDOF_Aperture;

		[SerializeField]
		internal float m_DOFAperture = 5.6f;

		[SerializeField]
		internal bool m_OverrideDOF_FocalLength;

		[SerializeField]
		internal float m_DOFFocalLength = 50f;

		[SerializeField]
		internal bool m_OverrideDOF_BladeCount;

		[SerializeField]
		internal int m_DOFBladeCount = 5;

		[SerializeField]
		internal bool m_OverrideDOF_BladeCurvature;

		[SerializeField]
		internal float m_DOFBladeCurvature = 1f;

		[SerializeField]
		internal bool m_OverrideDOF_BladeRotation;

		[SerializeField]
		internal float m_DOFBladeRotation;

		[SerializeField]
		internal bool m_OverrideDOF_NearBlurIntensity;

		[SerializeField]
		internal float m_DOFNearBlurIntensity = 1f;

		[SerializeField]
		internal bool m_OverrideDOF_FarBlurIntensity;

		[SerializeField]
		internal float m_DOFFarBlurIntensity = 1f;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProFocusDistance;

		[SerializeField]
		internal float m_DOFBokehProFocusDistance = 10f;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProAperture;

		[SerializeField]
		internal float m_DOFBokehProAperture = 5.6f;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProFocalLength;

		[SerializeField]
		internal float m_DOFBokehProFocalLength = 50f;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProBladeCount;

		[SerializeField]
		internal int m_DOFBokehProBladeCount = 5;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProBladeCurvature;

		[SerializeField]
		internal float m_DOFBokehProBladeCurvature = 1f;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProBladeRotation;

		[SerializeField]
		internal float m_DOFBokehProBladeRotation;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProNearBlurIntensity;

		[SerializeField]
		internal float m_DOFBokehProNearBlurIntensity = 1f;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProFarBlurIntensity;

		[SerializeField]
		internal float m_DOFBokehProFarBlurIntensity = 1f;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProMaxBackgroundCoc;

		[SerializeField]
		internal float m_DOFBokehProMaxBackgroundCoc = 16f;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProMaxForegroundCoc;

		[SerializeField]
		internal float m_DOFBokehProMaxForegroundCoc = 16f;

		[SerializeField]
		internal bool m_OverrideDOF_SimpleFarStart;

		[SerializeField]
		internal float m_DOFSimpleFarStart = 10f;

		[SerializeField]
		internal bool m_OverrideDOF_SimpleFarMaxRadius;

		[SerializeField]
		internal float m_DOFSimpleFarMaxRadius = 1f;

		[SerializeField]
		internal bool m_OverrideDOF_SimpleNearEnd;

		[SerializeField]
		internal float m_DOFSimpleNearEnd = 3f;

		[SerializeField]
		internal bool m_OverrideDOF_SimpleNearMaxRadius;

		[SerializeField]
		internal float m_DOFSimpleNearMaxRadius = 1f;

		[SerializeField]
		internal bool m_OverrideDOF_IsIgnoreCharacter;

		[SerializeField]
		internal bool m_DOFIsIgnoreCharacter;

		[SerializeField]
		internal bool m_OverrideDOF_BokehShowRegions;

		[SerializeField]
		internal bool m_DOFBokehShowRegions;

		[SerializeField]
		internal bool m_OverrideDOF_BokehProShowRegions;

		[SerializeField]
		internal bool m_DOFBokehProShowRegions;

		[SerializeField]
		internal bool m_OverrideDOF_SimpleFarDebugMode;

		[SerializeField]
		internal bool m_DOFSimpleFarDebugMode;

		[SerializeField]
		internal bool m_OverrideDOF_SimpleNearDebugMode;

		[SerializeField]
		internal bool m_DOFSimpleNearDebugMode;

		[SerializeField]
		private bool m_UseScreenCoordOverride;

		[SerializeField]
		private Vector4 m_ScreenSizeOverride;

		[SerializeField]
		private Vector4 m_ScreenCoordScaleBias;

		[NonSerialized]
		private Camera m_Camera;

		[SerializeField]
		[FormerlySerializedAs("requiresDepthTexture")]
		private bool m_RequiresDepthTexture;

		[FormerlySerializedAs("requiresColorTexture")]
		[SerializeField]
		private bool m_RequiresColorTexture;

		[HideInInspector]
		[SerializeField]
		private float m_Version = 2f;

		[NonSerialized]
		private MotionVectorsPersistentData m_MotionVectorsPersistentData = new MotionVectorsPersistentData();

		[NonSerialized]
		private TaaPersistentData m_TaaPersistentData = new TaaPersistentData();

		[SerializeField]
		internal TemporalAA.Settings m_TaaSettings = TemporalAA.Settings.Create();

		private static UniversalAdditionalCameraData s_DefaultAdditionalCameraData;

		private static List<VolumeStack> s_CachedVolumeStacks;

		private VolumeStack m_VolumeStack;

		public float version
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2336))
				{
					return WrappersManagerImpl.GetPatch(2336).__Gen_Wrap_7(this);
				}
				return m_Version;
			}
		}

		internal static UniversalAdditionalCameraData defaultAdditionalCameraData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2337))
				{
					return WrappersManagerImpl.GetPatch(2337).__Gen_Wrap_778();
				}
				if (s_DefaultAdditionalCameraData == null)
				{
					s_DefaultAdditionalCameraData = new UniversalAdditionalCameraData();
				}
				return s_DefaultAdditionalCameraData;
			}
		}

		internal Camera camera
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(790))
				{
					return WrappersManagerImpl.GetPatch(790).__Gen_Wrap_313(this);
				}
				if (!m_Camera)
				{
					gameObject.TryGetComponent<Camera>(out m_Camera);
				}
				return m_Camera;
			}
		}

		public bool renderShadows
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2338))
				{
					return WrappersManagerImpl.GetPatch(2338).__Gen_Wrap_0(this);
				}
				return m_RenderShadows;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2339))
				{
					WrappersManagerImpl.GetPatch(2339).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_RenderShadows = value;
				}
			}
		}

		public CameraOverrideOption requiresDepthOption
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2340))
				{
					return WrappersManagerImpl.GetPatch(2340).__Gen_Wrap_779(this);
				}
				return m_RequiresDepthTextureOption;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2341))
				{
					WrappersManagerImpl.GetPatch(2341).__Gen_Wrap_780(this, value);
				}
				else
				{
					m_RequiresDepthTextureOption = value;
				}
			}
		}

		public CameraOverrideOption requiresColorOption
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2342))
				{
					return WrappersManagerImpl.GetPatch(2342).__Gen_Wrap_779(this);
				}
				return m_RequiresOpaqueTextureOption;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2343))
				{
					WrappersManagerImpl.GetPatch(2343).__Gen_Wrap_780(this, value);
				}
				else
				{
					m_RequiresOpaqueTextureOption = value;
				}
			}
		}

		public CameraRenderType renderType
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2294))
				{
					return WrappersManagerImpl.GetPatch(2294).__Gen_Wrap_759(this);
				}
				return m_CameraType;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2344))
				{
					WrappersManagerImpl.GetPatch(2344).__Gen_Wrap_541(this, value);
				}
				else
				{
					m_CameraType = value;
				}
			}
		}

		public List<Camera> cameraStack
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2295))
				{
					return WrappersManagerImpl.GetPatch(2295).__Gen_Wrap_760(this);
				}
				if (renderType != CameraRenderType.Base)
				{
					Camera component = gameObject.GetComponent<Camera>();
					Debug.LogWarning($"{component.name}: This camera is of {renderType} type. Only Base cameras can have a camera stack.");
					return null;
				}
				if (!scriptableRenderer.SupportsCameraStackingType(CameraRenderType.Base))
				{
					Camera component2 = gameObject.GetComponent<Camera>();
					Debug.LogWarning($"{component2.name}: This camera has a ScriptableRenderer that doesn't support camera stacking. Camera stack is null.");
					return null;
				}
				return m_Cameras;
			}
		}

		public bool clearDepth
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2349))
				{
					return WrappersManagerImpl.GetPatch(2349).__Gen_Wrap_0(this);
				}
				return m_ClearDepth;
			}
		}

		public bool requiresDepthTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2350))
				{
					return WrappersManagerImpl.GetPatch(2350).__Gen_Wrap_0(this);
				}
				if (m_RequiresDepthTextureOption == CameraOverrideOption.UsePipelineSettings)
				{
					return UniversalRenderPipeline.asset.supportsCameraDepthTexture;
				}
				return m_RequiresDepthTextureOption == CameraOverrideOption.On;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2351))
				{
					WrappersManagerImpl.GetPatch(2351).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_RequiresDepthTextureOption = (value ? CameraOverrideOption.On : CameraOverrideOption.Off);
				}
			}
		}

		public bool requiresColorTexture
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2352))
				{
					return WrappersManagerImpl.GetPatch(2352).__Gen_Wrap_0(this);
				}
				if (m_RequiresOpaqueTextureOption == CameraOverrideOption.UsePipelineSettings)
				{
					return UniversalRenderPipeline.asset.supportsCameraOpaqueTexture;
				}
				return m_RequiresOpaqueTextureOption == CameraOverrideOption.On;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2353))
				{
					WrappersManagerImpl.GetPatch(2353).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_RequiresOpaqueTextureOption = (value ? CameraOverrideOption.On : CameraOverrideOption.Off);
				}
			}
		}

		public ScriptableRenderer scriptableRenderer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(787))
				{
					return WrappersManagerImpl.GetPatch(787).__Gen_Wrap_316(this);
				}
				if ((object)UniversalRenderPipeline.asset == null)
				{
					return null;
				}
				if (!UniversalRenderPipeline.asset.ValidateRendererData(m_RendererIndex))
				{
					int defaultRendererIndex = UniversalRenderPipeline.asset.m_DefaultRendererIndex;
					Debug.LogWarning("Renderer at <b>index " + m_RendererIndex + "</b> is missing for camera <b>" + camera.name + "</b>, falling back to Default Renderer. <b>" + UniversalRenderPipeline.asset.m_RendererDataList[defaultRendererIndex].name + "</b>", UniversalRenderPipeline.asset);
					return UniversalRenderPipeline.asset.GetRenderer(defaultRendererIndex);
				}
				return UniversalRenderPipeline.asset.GetRenderer(m_RendererIndex);
			}
		}

		public LayerMask volumeLayerMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1433))
				{
					return WrappersManagerImpl.GetPatch(1433).__Gen_Wrap_6(this);
				}
				return m_VolumeLayerMask;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2355))
				{
					WrappersManagerImpl.GetPatch(2355).__Gen_Wrap_546(this, value);
				}
				else
				{
					m_VolumeLayerMask = value;
				}
			}
		}

		public Transform volumeTrigger
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2331))
				{
					return WrappersManagerImpl.GetPatch(2331).__Gen_Wrap_775(this);
				}
				return m_VolumeTrigger;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2356))
				{
					WrappersManagerImpl.GetPatch(2356).__Gen_Wrap_38(this, value);
				}
				else
				{
					m_VolumeTrigger = value;
				}
			}
		}

		internal VolumeFrameworkUpdateMode volumeFrameworkUpdateMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2323))
				{
					return WrappersManagerImpl.GetPatch(2323).__Gen_Wrap_403(this);
				}
				return m_VolumeFrameworkUpdateModeOption;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2326))
				{
					WrappersManagerImpl.GetPatch(2326).__Gen_Wrap_774(this, value);
				}
				else
				{
					m_VolumeFrameworkUpdateModeOption = value;
				}
			}
		}

		public bool requiresVolumeFrameworkUpdate
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2325))
				{
					return WrappersManagerImpl.GetPatch(2325).__Gen_Wrap_0(this);
				}
				if (m_VolumeFrameworkUpdateModeOption == VolumeFrameworkUpdateMode.UsePipelineSettings)
				{
					return UniversalRenderPipeline.asset.volumeFrameworkUpdateMode != VolumeFrameworkUpdateMode.ViaScripting;
				}
				return m_VolumeFrameworkUpdateModeOption == VolumeFrameworkUpdateMode.EveryFrame;
			}
		}

		public VolumeStack volumeStack
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1431))
				{
					return WrappersManagerImpl.GetPatch(1431).__Gen_Wrap_445(this);
				}
				return m_VolumeStack;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2329))
				{
					WrappersManagerImpl.GetPatch(2329).__Gen_Wrap_38(this, value);
					return;
				}
				if (value == null && m_VolumeStack != null)
				{
					if (s_CachedVolumeStacks == null)
					{
						s_CachedVolumeStacks = new List<VolumeStack>(4);
					}
					s_CachedVolumeStacks.Add(m_VolumeStack);
				}
				m_VolumeStack = value;
			}
		}

		public bool renderPostProcessing
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2357))
				{
					return WrappersManagerImpl.GetPatch(2357).__Gen_Wrap_0(this);
				}
				return m_RenderPostProcessing;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2358))
				{
					WrappersManagerImpl.GetPatch(2358).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_RenderPostProcessing = value;
				}
			}
		}

		public bool overrideDOF
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2359))
				{
					return WrappersManagerImpl.GetPatch(2359).__Gen_Wrap_0(this);
				}
				return m_OverrideDOF;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2360))
				{
					WrappersManagerImpl.GetPatch(2360).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_OverrideDOF = value;
				}
			}
		}

		public AntialiasingMode antialiasing
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2361))
				{
					return WrappersManagerImpl.GetPatch(2361).__Gen_Wrap_782(this);
				}
				return m_Antialiasing;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2362))
				{
					WrappersManagerImpl.GetPatch(2362).__Gen_Wrap_783(this, value);
				}
				else
				{
					m_Antialiasing = value;
				}
			}
		}

		public AntialiasingQuality antialiasingQuality
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2363))
				{
					return WrappersManagerImpl.GetPatch(2363).__Gen_Wrap_784(this);
				}
				return m_AntialiasingQuality;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2364))
				{
					WrappersManagerImpl.GetPatch(2364).__Gen_Wrap_785(this, value);
				}
				else
				{
					m_AntialiasingQuality = value;
				}
			}
		}

		internal ref TemporalAA.Settings taaSettings
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2076))
				{
					return ref WrappersManagerImpl.GetPatch(2076).__Gen_Wrap_673(this);
				}
				return ref m_TaaSettings;
			}
		}

		internal TaaPersistentData taaPersistentData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2365))
				{
					return WrappersManagerImpl.GetPatch(2365).__Gen_Wrap_786(this);
				}
				return m_TaaPersistentData;
			}
		}

		internal MotionVectorsPersistentData motionVectorsPersistentData
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1926))
				{
					return WrappersManagerImpl.GetPatch(1926).__Gen_Wrap_610(this);
				}
				return m_MotionVectorsPersistentData;
			}
		}

		public bool resetHistory
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2366))
				{
					return WrappersManagerImpl.GetPatch(2366).__Gen_Wrap_0(this);
				}
				return m_TaaSettings.resetHistoryFrames != 0;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2367))
				{
					WrappersManagerImpl.GetPatch(2367).__Gen_Wrap_30(this, value);
					return;
				}
				m_TaaSettings.resetHistoryFrames += (value ? 1 : 0);
				m_MotionVectorsPersistentData.Reset();
				m_TaaSettings.jitterFrameCountOffset = -Time.frameCount;
			}
		}

		public bool stopNaN
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2368))
				{
					return WrappersManagerImpl.GetPatch(2368).__Gen_Wrap_0(this);
				}
				return m_StopNaN;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2369))
				{
					WrappersManagerImpl.GetPatch(2369).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_StopNaN = value;
				}
			}
		}

		public bool dithering
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2370))
				{
					return WrappersManagerImpl.GetPatch(2370).__Gen_Wrap_0(this);
				}
				return m_Dithering;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2371))
				{
					WrappersManagerImpl.GetPatch(2371).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_Dithering = value;
				}
			}
		}

		public bool allowXRRendering
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2372))
				{
					return WrappersManagerImpl.GetPatch(2372).__Gen_Wrap_0(this);
				}
				return m_AllowXRRendering;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2373))
				{
					WrappersManagerImpl.GetPatch(2373).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_AllowXRRendering = value;
				}
			}
		}

		public bool useScreenCoordOverride
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2374))
				{
					return WrappersManagerImpl.GetPatch(2374).__Gen_Wrap_0(this);
				}
				return m_UseScreenCoordOverride;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2375))
				{
					WrappersManagerImpl.GetPatch(2375).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_UseScreenCoordOverride = value;
				}
			}
		}

		public Vector4 screenSizeOverride
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2376))
				{
					return WrappersManagerImpl.GetPatch(2376).__Gen_Wrap_452(this);
				}
				return m_ScreenSizeOverride;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2377))
				{
					WrappersManagerImpl.GetPatch(2377).__Gen_Wrap_787(this, value);
				}
				else
				{
					m_ScreenSizeOverride = value;
				}
			}
		}

		public Vector4 screenCoordScaleBias
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2378))
				{
					return WrappersManagerImpl.GetPatch(2378).__Gen_Wrap_452(this);
				}
				return m_ScreenCoordScaleBias;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2379))
				{
					WrappersManagerImpl.GetPatch(2379).__Gen_Wrap_787(this, value);
				}
				else
				{
					m_ScreenCoordScaleBias = value;
				}
			}
		}

		public bool allowHDROutput
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2380))
				{
					return WrappersManagerImpl.GetPatch(2380).__Gen_Wrap_0(this);
				}
				return m_AllowHDROutput;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2381))
				{
					WrappersManagerImpl.GetPatch(2381).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_AllowHDROutput = value;
				}
			}
		}

		internal void UpdateCameraStack()
		{
			if (WrappersManagerImpl.IsPatched(2345))
			{
				WrappersManagerImpl.GetPatch(2345).__Gen_Wrap_1(this);
				return;
			}
			int count = m_Cameras.Count;
			m_Cameras.RemoveAll((Camera cam) => cam == null);
			int count2 = m_Cameras.Count;
			int num = count - count2;
			if (num != 0)
			{
				Debug.LogWarning(name + ": " + num + " camera overlay" + ((num > 1) ? "s" : "") + " no longer exists and will be removed from the camera stack.");
			}
		}

		public void SetRenderer(int index)
		{
			if (WrappersManagerImpl.IsPatched(2354))
			{
				WrappersManagerImpl.GetPatch(2354).__Gen_Wrap_14(this, index);
			}
			else
			{
				m_RendererIndex = index;
			}
		}

		internal void GetOrCreateVolumeStack()
		{
			if (WrappersManagerImpl.IsPatched(2328))
			{
				WrappersManagerImpl.GetPatch(2328).__Gen_Wrap_1(this);
				return;
			}
			if (s_CachedVolumeStacks != null && s_CachedVolumeStacks.Count > 0)
			{
				int index = s_CachedVolumeStacks.Count - 1;
				volumeStack = s_CachedVolumeStacks[index];
				s_CachedVolumeStacks.RemoveAt(index);
			}
			if (volumeStack == null)
			{
				volumeStack = VolumeManager.instance.CreateStack();
			}
		}

		internal void ApplyDOFOverrides(DepthOfField dof)
		{
			if (WrappersManagerImpl.IsPatched(1946))
			{
				WrappersManagerImpl.GetPatch(1946).__Gen_Wrap_38(this, dof);
			}
			else if (m_OverrideDOF)
			{
				if (m_OverrideDOF_Mode)
				{
					dof.mode.Override(m_DOFMode);
				}
				if (m_OverrideDOF_FocusMode)
				{
					dof.focusMode.Override(m_DOFFocusMode);
				}
				if (m_OverrideDOF_GaussianStart)
				{
					dof.gaussianStart.Override(m_DOFGaussianStart);
				}
				if (m_OverrideDOF_GaussianEnd)
				{
					dof.gaussianEnd.Override(m_DOFGaussianEnd);
				}
				if (m_OverrideDOF_GaussianMaxRadius)
				{
					dof.gaussianMaxRadius.Override(m_DOFGaussianMaxRadius);
				}
				if (m_OverrideDOF_HighQualitySampling)
				{
					dof.highQualitySampling.Override(m_DOFHighQualitySampling);
				}
				if (m_OverrideDOF_BokehQuality)
				{
					dof.bokehQuality.Override(m_DOFBokehQuality);
				}
				if (m_OverrideDOF_FocusDistance)
				{
					dof.focusDistance.Override(m_DOFFocusDistance);
				}
				if (m_OverrideDOF_Aperture)
				{
					dof.aperture.Override(m_DOFAperture);
				}
				if (m_OverrideDOF_FocalLength)
				{
					dof.focalLength.Override(m_DOFFocalLength);
				}
				if (m_OverrideDOF_BladeCount)
				{
					dof.bladeCount.Override(m_DOFBladeCount);
				}
				if (m_OverrideDOF_BladeCurvature)
				{
					dof.bladeCurvature.Override(m_DOFBladeCurvature);
				}
				if (m_OverrideDOF_BladeRotation)
				{
					dof.bladeRotation.Override(m_DOFBladeRotation);
				}
				if (m_OverrideDOF_NearBlurIntensity)
				{
					dof.nearBlurIntensity.Override(m_DOFNearBlurIntensity);
				}
				if (m_OverrideDOF_FarBlurIntensity)
				{
					dof.farBlurIntensity.Override(m_DOFFarBlurIntensity);
				}
				if (m_OverrideDOF_BokehProFocusDistance)
				{
					dof.bokehProFocusDistance.Override(m_DOFBokehProFocusDistance);
				}
				if (m_OverrideDOF_BokehProAperture)
				{
					dof.bokehProAperture.Override(m_DOFBokehProAperture);
				}
				if (m_OverrideDOF_BokehProFocalLength)
				{
					dof.bokehProFocalLength.Override(m_DOFBokehProFocalLength);
				}
				if (m_OverrideDOF_BokehProBladeCount)
				{
					dof.bokehProBladeCount.Override(m_DOFBokehProBladeCount);
				}
				if (m_OverrideDOF_BokehProBladeCurvature)
				{
					dof.bokehProBladeCurvature.Override(m_DOFBokehProBladeCurvature);
				}
				if (m_OverrideDOF_BokehProBladeRotation)
				{
					dof.bokehProBladeRotation.Override(m_DOFBokehProBladeRotation);
				}
				if (m_OverrideDOF_BokehProNearBlurIntensity)
				{
					dof.bokehProNearBlurIntensity.Override(m_DOFBokehProNearBlurIntensity);
				}
				if (m_OverrideDOF_BokehProFarBlurIntensity)
				{
					dof.bokehProFarBlurIntensity.Override(m_DOFBokehProFarBlurIntensity);
				}
				if (m_OverrideDOF_BokehProMaxBackgroundCoc)
				{
					dof.bokehProMaxBackgroundCoc.Override(m_DOFBokehProMaxBackgroundCoc);
				}
				if (m_OverrideDOF_BokehProMaxForegroundCoc)
				{
					dof.bokehProMaxForegroundCoc.Override(m_DOFBokehProMaxForegroundCoc);
				}
				if (m_OverrideDOF_SimpleFarStart)
				{
					dof.simpleFarStart.Override(m_DOFSimpleFarStart);
				}
				if (m_OverrideDOF_SimpleFarMaxRadius)
				{
					dof.simpleFarMaxRadius.Override(m_DOFSimpleFarMaxRadius);
				}
				if (m_OverrideDOF_SimpleNearEnd)
				{
					dof.simpleNearEnd.Override(m_DOFSimpleNearEnd);
				}
				if (m_OverrideDOF_SimpleNearMaxRadius)
				{
					dof.simpleNearMaxRadius.Override(m_DOFSimpleNearMaxRadius);
				}
				if (m_OverrideDOF_IsIgnoreCharacter)
				{
					dof.isIgnoreCharacter.Override(m_DOFIsIgnoreCharacter);
				}
				if (m_OverrideDOF_BokehShowRegions)
				{
					dof.bokehShowRegions.Override(m_DOFBokehShowRegions);
				}
				if (m_OverrideDOF_BokehProShowRegions)
				{
					dof.bokehProShowRegions.Override(m_DOFBokehProShowRegions);
				}
				if (m_OverrideDOF_SimpleFarDebugMode)
				{
					dof.simpleFarDebugMode.Override(m_DOFSimpleFarDebugMode);
				}
				if (m_OverrideDOF_SimpleNearDebugMode)
				{
					dof.simpleNearDebugMode.Override(m_DOFSimpleNearDebugMode);
				}
			}
		}

		public void OnBeforeSerialize()
		{
			if (WrappersManagerImpl.IsPatched(2382))
			{
				WrappersManagerImpl.GetPatch(2382).__Gen_Wrap_1(this);
			}
		}

		public void OnAfterDeserialize()
		{
			if (WrappersManagerImpl.IsPatched(2383))
			{
				WrappersManagerImpl.GetPatch(2383).__Gen_Wrap_1(this);
			}
			else if (version <= 1f)
			{
				m_RequiresDepthTextureOption = (m_RequiresDepthTexture ? CameraOverrideOption.On : CameraOverrideOption.Off);
				m_RequiresOpaqueTextureOption = (m_RequiresColorTexture ? CameraOverrideOption.On : CameraOverrideOption.Off);
			}
		}

		public void OnDrawGizmos()
		{
			if (WrappersManagerImpl.IsPatched(2384))
			{
				WrappersManagerImpl.GetPatch(2384).__Gen_Wrap_1(this);
				return;
			}
			string value = "";
			Color white = Color.white;
			if (m_CameraType == CameraRenderType.Base)
			{
				value = "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_Base.png";
			}
			else if (m_CameraType == CameraRenderType.Overlay)
			{
				value = "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_Base.png";
			}
			if (!string.IsNullOrEmpty(value))
			{
				Gizmos.DrawIcon(transform.position, value, allowScaling: true, white);
			}
			if (renderPostProcessing)
			{
				Gizmos.DrawIcon(transform.position, "Packages/com.unity.render-pipelines.universal/Editor/Gizmos/Camera_PostProcessing.png", allowScaling: true, white);
			}
		}

		public void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2385))
			{
				WrappersManagerImpl.GetPatch(2385).__Gen_Wrap_1(this);
				return;
			}
			if (camera.cameraType != CameraType.SceneView)
			{
				scriptableRenderer?.ReleaseRenderTargets();
			}
			m_Camera.DestroyVolumeStack(this);
			m_TaaPersistentData?.DeallocateTargets();
		}
	}
}
