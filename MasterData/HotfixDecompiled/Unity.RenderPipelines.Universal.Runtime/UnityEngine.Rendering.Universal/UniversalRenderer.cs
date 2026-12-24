namespace UnityEngine.Rendering.Universal
{
	public sealed class UniversalRenderer : ScriptableRenderer
	{
		private static class Profiling
		{
			private const string k_Name = "UniversalRenderer";

			public static readonly ProfilingSampler createCameraRenderTarget = new ProfilingSampler("UniversalRenderer.CreateCameraRenderTarget");
		}

		public struct RenderPassInputSummary
		{
			public bool requiresDepthTexture;

			public bool requiresDepthPrepass;

			public bool requiresNormalsTexture;

			public bool requiresColorTexture;

			public bool requiresColorTextureCreated;

			public bool requiresMotionVectors;

			public int motionVectorsEarliestEvent;

			public RenderPassEvent requiresDepthNormalAtEvent;

			public RenderPassEvent requiresDepthTextureEarliestEvent;
		}

		internal class RenderGraphFrameResources
		{
			internal TextureHandle backBufferColor;

			internal TextureHandle cameraColor;

			internal TextureHandle cameraDepth;

			internal TextureHandle mainShadowsTexture;

			internal TextureHandle additionalShadowsTexture;

			internal TextureHandle[] gbuffer;

			internal TextureHandle cameraOpaqueTexture;

			internal TextureHandle cameraDepthTexture;

			internal TextureHandle cameraNormalsTexture;

			internal TextureHandle motionVectorColor;

			internal TextureHandle motionVectorDepth;

			internal TextureHandle internalColorLut;

			internal TextureHandle overlayUITexture;
		}

		private UniversalRenderPipelineAsset urpAsset;

		private const GraphicsFormat k_DepthStencilFormat = GraphicsFormat.D24_UNorm_S8_UInt;

		private const int k_DepthBufferBits = 24;

		private const int k_FinalBlitPassQueueOffset = 1;

		private const int k_AfterFinalBlitPassQueueOffset = 2;

		private static readonly List<ShaderTagId> k_DepthNormalsOnly = new List<ShaderTagId>
		{
			new ShaderTagId("DepthNormalsOnly")
		};

		private bool m_Clustering;

		private bool m_UseClusteredReflectionProbes;

		private bool m_UseForwardPlusZBinning;

		private DepthOnlyPass m_DepthPrepass;

		private DepthNormalOnlyPass m_DepthNormalPrepass;

		private CopyDepthPass m_PrimedDepthCopyPass;

		private MotionVectorRenderPass m_MotionVectorPass;

		private MainLightShadowCasterPass m_MainLightShadowCasterPass;

		private AdditionalLightsShadowCasterPass m_AdditionalLightsShadowCasterPass;

		private GBufferPass m_GBufferPass;

		private CopyDepthPass m_GBufferCopyDepthPass;

		private DeferredPass m_DeferredPass;

		private DrawObjectsPass m_RenderOpaqueForwardOnlyPass;

		private DrawObjectsPass m_RenderOpaqueForwardPass;

		private DrawObjectsWithRenderingLayersPass m_RenderOpaqueForwardWithRenderingLayersPass;

		private DrawSkyboxPass m_DrawSkyboxPass;

		private CopyDepthPass m_CopyDepthPass;

		private CopyColorPass m_CopyColorPass;

		private TransparentSettingsPass m_TransparentSettingsPass;

		private DrawObjectsPass m_RenderTransparentForwardPass;

		private DrawObjectsPass m_RenderTransparentWithEffectForwardPass;

		private InvokeOnRenderObjectCallbackPass m_OnRenderObjectCallbackPass;

		private FinalBlitPass m_FinalBlitPass;

		private CapturePass m_CapturePass;

		private SceneColorCapturePass m_SceneColorCapturePass;

		private FixingGammaPass m_FixingGammaPass;

		private FixingGammaPrePass m_FixingGammaPrepass;

		private DrawScreenSpaceUIPass m_DrawOffscreenUIPass;

		private DrawScreenSpaceUIPass m_DrawOverlayUIPass;

		internal RenderTargetBufferSystem m_ColorBufferSystem;

		internal RTHandle m_ActiveCameraColorAttachment;

		private RTHandle m_ColorFrontBuffer;

		internal RTHandle m_ActiveCameraDepthAttachment;

		internal RTHandle m_CameraDepthAttachment;

		private RTHandle m_XRTargetHandleAlias;

		internal RTHandle m_DepthTexture;

		private RTHandle m_NormalsTexture;

		private RTHandle m_DecalLayersTexture;

		private RTHandle m_OpaqueColor;

		private RTHandle m_MotionVectorColor;

		private RTHandle m_MotionVectorDepth;

		private RTHandle m_LowResDepthHandle;

		internal RenderTargetBufferSystem m_LowResColorBufferSystem;

		internal bool m_IsLowResPass;

		private const int k_LowResIdleFramesBeforeRelease = 60;

		private int m_LastLowResFrame = -1;

		private bool m_isUIRenderer;

		private ForwardLights m_ForwardLights;

		private DeferredLights m_DeferredLights;

		private RenderingMode m_RenderingMode;

		private DepthPrimingMode m_DepthPrimingMode;

		private CopyDepthMode m_CopyDepthMode;

		private bool m_DepthPrimingRecommended;

		private StencilState m_DefaultStencilState;

		private LightCookieManager m_LightCookieManager;

		private IntermediateTextureMode m_IntermediateTextureMode;

		private bool m_VulkanEnablePreTransform;

		private Material m_BlitMaterial;

		private Material m_BlitHDRMaterial;

		private Material m_CopyDepthMaterial;

		private Material m_SamplingMaterial;

		private Material m_StencilDeferredMaterial;

		private Material m_CameraMotionVecMaterial;

		private Material m_ObjectMotionVecMaterial;

		private PostProcessPasses m_PostProcessPasses;

		public static Action<CommandBuffer, int, int> StaticInstancingDrawAction = null;

		private static RTHandle m_RenderGraphCameraColorHandle;

		private static RTHandle m_RenderGraphCameraDepthHandle;

		internal static TextureHandle m_ActiveRenderGraphColor;

		internal static TextureHandle m_ActiveRenderGraphDepth;

		internal bool m_TargetIsBackbuffer;

		internal RenderGraphFrameResources frameResources = new RenderGraphFrameResources();

		private bool m_RequiresMotionVectors;

		private static bool m_UseIntermediateTexture = false;

		internal RenderingMode renderingModeRequested
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2135))
				{
					return WrappersManagerImpl.GetPatch(2135).__Gen_Wrap_548(this);
				}
				return m_RenderingMode;
			}
		}

		internal RenderingMode renderingModeActual
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2134))
				{
					return WrappersManagerImpl.GetPatch(2134).__Gen_Wrap_548(this);
				}
				if (renderingModeRequested != RenderingMode.Deferred || (!GL.wireframe && (DebugHandler == null || !DebugHandler.IsActiveModeUnsupportedForDeferred) && m_DeferredLights != null && m_DeferredLights.IsRuntimeSupportedThisFrame() && !m_DeferredLights.IsOverlay))
				{
					return renderingModeRequested;
				}
				return RenderingMode.Forward;
			}
		}

		public RenderingMode actualRenderingMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2461))
				{
					return WrappersManagerImpl.GetPatch(2461).__Gen_Wrap_548(this);
				}
				return renderingModeActual;
			}
		}

		internal bool usesClusterLightLoop
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2462))
				{
					return WrappersManagerImpl.GetPatch(2462).__Gen_Wrap_0(this);
				}
				return renderingModeActual == RenderingMode.ForwardPlus;
			}
		}

		internal bool usesClusteredReflectionProbes
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2463))
				{
					return WrappersManagerImpl.GetPatch(2463).__Gen_Wrap_0(this);
				}
				if (usesClusterLightLoop)
				{
					return m_UseClusteredReflectionProbes;
				}
				return false;
			}
		}

		internal bool usesForwardPlusZBinning
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2464))
				{
					return WrappersManagerImpl.GetPatch(2464).__Gen_Wrap_0(this);
				}
				if (usesClusterLightLoop)
				{
					return m_UseForwardPlusZBinning;
				}
				return false;
			}
		}

		internal bool clusterLightLoopProducerEnabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2465))
				{
					return WrappersManagerImpl.GetPatch(2465).__Gen_Wrap_0(this);
				}
				if (m_ForwardLights != null)
				{
					return m_ForwardLights.clusteredLightingEnabled;
				}
				return false;
			}
		}

		internal bool accurateGbufferNormals
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2143))
				{
					return WrappersManagerImpl.GetPatch(2143).__Gen_Wrap_0(this);
				}
				if (m_DeferredLights == null)
				{
					return false;
				}
				return m_DeferredLights.AccurateGbufferNormals;
			}
		}

		public DepthPrimingMode depthPrimingMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2467))
				{
					return WrappersManagerImpl.GetPatch(2467).__Gen_Wrap_808(this);
				}
				return m_DepthPrimingMode;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2468))
				{
					WrappersManagerImpl.GetPatch(2468).__Gen_Wrap_809(this, value);
				}
				else
				{
					m_DepthPrimingMode = value;
				}
			}
		}

		public RTHandle cameraDepthTextureHandle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2469))
				{
					return WrappersManagerImpl.GetPatch(2469).__Gen_Wrap_31(this);
				}
				return m_DepthTexture;
			}
		}

		public RTHandle cameraNormalsTextureHandle
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2470))
				{
					return WrappersManagerImpl.GetPatch(2470).__Gen_Wrap_31(this);
				}
				return m_NormalsTexture;
			}
		}

		public bool IsUI
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2472))
				{
					return WrappersManagerImpl.GetPatch(2472).__Gen_Wrap_0(this);
				}
				return m_isUIRenderer;
			}
		}

		internal ColorGradingLutPass colorGradingLutPass
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2474))
				{
					return WrappersManagerImpl.GetPatch(2474).__Gen_Wrap_302(this);
				}
				return m_PostProcessPasses.colorGradingLutPass;
			}
		}

		internal PostProcessPass postProcessPass
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2475))
				{
					return WrappersManagerImpl.GetPatch(2475).__Gen_Wrap_304(this);
				}
				return m_PostProcessPasses.postProcessPass;
			}
		}

		internal PostProcessPass finalPostProcessPass
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2476))
				{
					return WrappersManagerImpl.GetPatch(2476).__Gen_Wrap_304(this);
				}
				return m_PostProcessPasses.finalPostProcessPass;
			}
		}

		internal RTHandle colorGradingLut
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2477))
				{
					return WrappersManagerImpl.GetPatch(2477).__Gen_Wrap_31(this);
				}
				return m_PostProcessPasses.colorGradingLut;
			}
		}

		internal RTHandle colorGradingLut_Char
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2478))
				{
					return WrappersManagerImpl.GetPatch(2478).__Gen_Wrap_31(this);
				}
				return m_PostProcessPasses.colorGradingLut_Char;
			}
		}

		internal DeferredLights deferredLights
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2147))
				{
					return WrappersManagerImpl.GetPatch(2147).__Gen_Wrap_691(this);
				}
				return m_DeferredLights;
			}
		}

		public RenderPassInputSummary InputSummary { get; private set; }

		public override int SupportedCameraStackingTypes()
		{
			if (WrappersManagerImpl.IsPatched(2460))
			{
				return WrappersManagerImpl.GetPatch(2460).__Gen_Wrap_12(this);
			}
			switch (m_RenderingMode)
			{
			case RenderingMode.Forward:
			case RenderingMode.ForwardPlus:
				return 3;
			case RenderingMode.Deferred:
				return 1;
			default:
				return 0;
			}
		}

		public bool HasMotionVectorsForCamera(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(2471))
			{
				return WrappersManagerImpl.GetPatch(2471).__Gen_Wrap_129(this, camera);
			}
			return m_MotionVectorPass.HasRenderedCamera(camera);
		}

		public static IDisposable RequestSceneColorCapture(Camera camera, RenderTexture destination, Action<bool> onCopied)
		{
			if (WrappersManagerImpl.IsPatched(2473))
			{
				return WrappersManagerImpl.GetPatch(2473).__Gen_Wrap_593(camera, destination, onCopied);
			}
			return SceneColorCapturePass.RequestCapture(camera, destination, onCopied);
		}

		public RTHandle GetGBufferRTHandle(int index)
		{
			if (WrappersManagerImpl.IsPatched(2479))
			{
				return WrappersManagerImpl.GetPatch(2479).__Gen_Wrap_754(this, index);
			}
			if (m_DeferredLights == null || m_DeferredLights.GbufferAttachments == null)
			{
				return null;
			}
			if (index < 0 || index >= m_DeferredLights.GbufferAttachments.Length)
			{
				return null;
			}
			return m_DeferredLights.GbufferAttachments[index];
		}

		public UniversalRenderer(UniversalRendererData data)
			: base(data)
		{
			PlatformAutoDetect.Initialize();
			urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
			m_BlitMaterial = CoreUtils.CreateEngineMaterial(data.shaders.coreBlitPS);
			m_BlitHDRMaterial = CoreUtils.CreateEngineMaterial(data.shaders.blitHDROverlay);
			m_CopyDepthMaterial = CoreUtils.CreateEngineMaterial(data.shaders.copyDepthPS);
			m_SamplingMaterial = CoreUtils.CreateEngineMaterial(data.shaders.samplingPS);
			m_StencilDeferredMaterial = CoreUtils.CreateEngineMaterial(data.shaders.stencilDeferredPS);
			m_CameraMotionVecMaterial = CoreUtils.CreateEngineMaterial(data.shaders.cameraMotionVector);
			m_ObjectMotionVecMaterial = CoreUtils.CreateEngineMaterial(data.shaders.objectMotionVector);
			StencilStateData defaultStencilState = data.defaultStencilState;
			m_DefaultStencilState = StencilState.defaultValue;
			m_DefaultStencilState.enabled = defaultStencilState.overrideStencilState;
			m_DefaultStencilState.SetCompareFunction(defaultStencilState.stencilCompareFunction);
			m_DefaultStencilState.SetPassOperation(defaultStencilState.passOperation);
			m_DefaultStencilState.SetFailOperation(defaultStencilState.failOperation);
			m_DefaultStencilState.SetZFailOperation(defaultStencilState.zFailOperation);
			m_IntermediateTextureMode = data.intermediateTextureMode;
			UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
			if ((object)asset != null && asset.supportsLightCookies)
			{
				LightCookieManager.Settings settings = LightCookieManager.Settings.Create();
				UniversalRenderPipelineAsset asset2 = UniversalRenderPipeline.asset;
				if ((bool)asset2)
				{
					settings.atlas.format = asset2.additionalLightsCookieFormat;
					settings.atlas.resolution = asset2.additionalLightsCookieResolution;
				}
				m_LightCookieManager = new LightCookieManager(ref settings);
			}
			stripShadowsOffVariants = true;
			stripAdditionalLightOffVariants = true;
			ForwardLights.InitParams initParams = default;
			initParams.lightCookieManager = m_LightCookieManager;
			initParams.forwardPlus = data.renderingMode == RenderingMode.ForwardPlus;
			initParams.clusteredReflectionProbes = data.useClusteredReflectionProbes;
			initParams.zBinning = data.useForwardPlusZBinning;
			initParams.additionalLightBudget = data.useAdditionalLightBudget;
			initParams.additionalLightBudgetExemptMask = data.additionalLightBudgetExemptMask;
			m_Clustering = data.renderingMode == RenderingMode.ForwardPlus;
			m_UseClusteredReflectionProbes = data.useClusteredReflectionProbes;
			m_UseForwardPlusZBinning = data.useForwardPlusZBinning;
			m_ForwardLights = new ForwardLights(initParams);
			m_RenderingMode = data.renderingMode;
			m_DepthPrimingMode = data.depthPrimingMode;
			m_CopyDepthMode = data.copyDepthMode;
			useRenderPassEnabled = data.useNativeRenderPass && SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2;
			m_DepthPrimingRecommended = false;
			m_MainLightShadowCasterPass = new MainLightShadowCasterPass(RenderPassEvent.BeforeRenderingShadows);
			m_AdditionalLightsShadowCasterPass = new AdditionalLightsShadowCasterPass(RenderPassEvent.BeforeRenderingShadows);
			m_DepthPrepass = new DepthOnlyPass(RenderPassEvent.BeforeRenderingPrePasses, RenderQueueRange.opaque, data.opaqueLayerMask);
			m_DepthNormalPrepass = new DepthNormalOnlyPass(RenderPassEvent.BeforeRenderingPrePasses, RenderQueueRange.opaque, data.opaqueLayerMask);
			m_MotionVectorPass = new MotionVectorRenderPass(m_CameraMotionVecMaterial, m_ObjectMotionVecMaterial);
			if (renderingModeRequested == RenderingMode.Forward || renderingModeRequested == RenderingMode.ForwardPlus)
			{
				m_PrimedDepthCopyPass = new CopyDepthPass(RenderPassEvent.AfterRenderingPrePasses, m_CopyDepthMaterial, shouldClear: true);
			}
			if (renderingModeRequested == RenderingMode.Deferred)
			{
				m_DeferredLights = new DeferredLights(new DeferredLights.InitParams
				{
					stencilDeferredMaterial = m_StencilDeferredMaterial,
					lightCookieManager = m_LightCookieManager
				}, useRenderPassEnabled);
				m_DeferredLights.AccurateGbufferNormals = data.accurateGbufferNormals;
				m_GBufferPass = new GBufferPass(RenderPassEvent.BeforeRenderingGbuffer, RenderQueueRange.opaque, data.opaqueLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference, m_DeferredLights, data.characterSplit, data.characterLayerMask);
				StencilState stencilState = DeferredLights.OverwriteStencil(m_DefaultStencilState, 96);
				ShaderTagId[] shaderTagIds = new ShaderTagId[3]
				{
					new ShaderTagId("UniversalForwardOnly"),
					new ShaderTagId("SRPDefaultUnlit"),
					new ShaderTagId("LightweightForward")
				};
				int stencilReference = defaultStencilState.stencilReference | 0;
				m_GBufferCopyDepthPass = new CopyDepthPass((RenderPassEvent)211, m_CopyDepthMaterial, shouldClear: true);
				m_DeferredPass = new DeferredPass(RenderPassEvent.BeforeRenderingDeferredLights, m_DeferredLights);
				m_RenderOpaqueForwardOnlyPass = new DrawObjectsPass("Render Opaques Forward Only", shaderTagIds, opaque: true, RenderPassEvent.BeforeRenderingOpaques, RenderQueueRange.opaque, data.opaqueLayerMask, stencilState, stencilReference, EffectOffTheScreenState: false);
			}
			m_RenderOpaqueForwardPass = new DrawObjectsPass(URPProfileId.DrawOpaqueObjects, opaque: true, RenderPassEvent.BeforeRenderingOpaques, RenderQueueRange.opaque, data.opaqueLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
			m_RenderOpaqueForwardWithRenderingLayersPass = new DrawObjectsWithRenderingLayersPass(URPProfileId.DrawOpaqueObjects, opaque: true, RenderPassEvent.BeforeRenderingOpaques, RenderQueueRange.opaque, data.opaqueLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
			bool flag = m_CopyDepthMode == CopyDepthMode.AfterTransparents;
			m_CopyDepthPass = new CopyDepthPass(flag ? RenderPassEvent.AfterRenderingTransparents : RenderPassEvent.AfterRenderingSkybox, m_CopyDepthMaterial, shouldClear: true, copyToDepth: false, RenderingUtils.MultisampleDepthResolveSupported() & flag);
			m_DrawSkyboxPass = new DrawSkyboxPass(RenderPassEvent.BeforeRenderingSkybox);
			m_CopyColorPass = new CopyColorPass(RenderPassEvent.AfterRenderingSkybox, m_SamplingMaterial, m_BlitMaterial);
			m_TransparentSettingsPass = new TransparentSettingsPass(RenderPassEvent.BeforeRenderingTransparents, data.shadowTransparentReceive);
			m_RenderTransparentForwardPass = new DrawObjectsPass(URPProfileId.DrawTransparentObjects, opaque: false, RenderPassEvent.BeforeRenderingTransparents, RenderQueueRange.transparent, data.transparentLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
			m_RenderTransparentWithEffectForwardPass = new DrawObjectsPass(URPProfileId.DrawTransparentObjects, opaque: false, RenderPassEvent.BeforeRenderingTransparents, RenderQueueRange.transparent, data.transparentLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference, EffectOffTheScreen: true);
			m_OnRenderObjectCallbackPass = new InvokeOnRenderObjectCallbackPass(RenderPassEvent.BeforeRenderingPostProcessing);
			m_DrawOffscreenUIPass = new DrawScreenSpaceUIPass(RenderPassEvent.BeforeRenderingPostProcessing, renderOffscreen: true);
			m_DrawOverlayUIPass = new DrawScreenSpaceUIPass((RenderPassEvent)1002, renderOffscreen: false);
			PostProcessParams postProcessParams = PostProcessParams.Create();
			postProcessParams.blitMaterial = m_BlitMaterial;
			postProcessParams.requestHDRFormat = GraphicsFormat.B10G11R11_UFloatPack32;
			UniversalRenderPipelineAsset asset3 = UniversalRenderPipeline.asset;
			if ((bool)asset3)
			{
				postProcessParams.requestHDRFormat = UniversalRenderPipeline.MakeRenderTextureGraphicsFormat(asset3.supportsHDR, asset3.hdrColorBufferPrecision, needsAlpha: false);
			}
			m_PostProcessPasses = new PostProcessPasses(data.postProcessData, ref postProcessParams);
			m_CapturePass = new CapturePass(RenderPassEvent.AfterRendering);
			m_SceneColorCapturePass = new SceneColorCapturePass();
			m_FinalBlitPass = new FinalBlitPass((RenderPassEvent)1001, m_BlitMaterial, m_BlitHDRMaterial);
			m_FixingGammaPass = new FixingGammaPass(RenderPassEvent.BeforeRenderingOpaques);
			m_FixingGammaPrepass = new FixingGammaPrePass((RenderPassEvent)1020);
			m_isUIRenderer = data.IsUI;
			if (data.IsUI && urpAsset.m_SupportsUILinearSpace)
			{
				m_ColorBufferSystem = new RenderTargetBufferSystem("_UIColorTexture", enableSwapBuffer: false);
			}
			else
			{
				m_ColorBufferSystem = new RenderTargetBufferSystem("_CameraColorAttachment");
			}
			m_LowResColorBufferSystem = new RenderTargetBufferSystem("_LowResCameraColorAttachment");
			supportedRenderingFeatures = new RenderingFeatures();
			if (renderingModeRequested == RenderingMode.Deferred)
			{
				supportedRenderingFeatures.msaa = false;
				unsupportedGraphicsDeviceTypes = new GraphicsDeviceType[2]
				{
					GraphicsDeviceType.OpenGLCore,
					GraphicsDeviceType.OpenGLES2
				};
			}
			LensFlareCommonSRP.mergeNeeded = 0;
			LensFlareCommonSRP.maxLensFlareWithOcclusionTemporalSample = 1;
			LensFlareCommonSRP.Initialize();
			m_VulkanEnablePreTransform = GraphicsSettings.HasShaderDefine(BuiltinShaderDefine.UNITY_PRETRANSFORM_TO_DISPLAY_ORIENTATION);
		}

		protected override void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(2480))
			{
				WrappersManagerImpl.GetPatch(2480).__Gen_Wrap_30(this, disposing);
				return;
			}
			m_ForwardLights.Cleanup();
			m_GBufferPass?.Dispose();
			m_PostProcessPasses.Dispose();
			m_FinalBlitPass?.Dispose();
			m_FixingGammaPass?.Dispose();
			m_DrawOffscreenUIPass?.Dispose();
			m_DrawOverlayUIPass?.Dispose();
			m_XRTargetHandleAlias?.Release();
			ReleaseRenderTargets();
			base.Dispose(disposing);
			CoreUtils.Destroy(m_BlitMaterial);
			CoreUtils.Destroy(m_BlitHDRMaterial);
			CoreUtils.Destroy(m_CopyDepthMaterial);
			CoreUtils.Destroy(m_SamplingMaterial);
			CoreUtils.Destroy(m_StencilDeferredMaterial);
			CoreUtils.Destroy(m_CameraMotionVecMaterial);
			CoreUtils.Destroy(m_ObjectMotionVecMaterial);
			CleanupRenderGraphResources();
			LensFlareCommonSRP.Dispose();
		}

		internal override void ReleaseRenderTargets()
		{
			if (WrappersManagerImpl.IsPatched(2485))
			{
				WrappersManagerImpl.GetPatch(2485).__Gen_Wrap_1(this);
				return;
			}
			m_ColorBufferSystem.Dispose();
			if (m_DeferredLights != null && !m_DeferredLights.UseRenderPass)
			{
				m_GBufferPass?.Dispose();
			}
			m_PostProcessPasses.ReleaseRenderTargets();
			m_MainLightShadowCasterPass?.Dispose();
			m_AdditionalLightsShadowCasterPass?.Dispose();
			m_CameraDepthAttachment?.Release();
			m_DepthTexture?.Release();
			m_NormalsTexture?.Release();
			m_DecalLayersTexture?.Release();
			m_OpaqueColor?.Release();
			m_MotionVectorColor?.Release();
			m_MotionVectorDepth?.Release();
			m_LowResColorBufferSystem.Dispose();
			m_LowResDepthHandle?.Release();
			hasReleasedRTs = true;
		}

		private void SetupFinalPassDebug(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2488))
			{
				WrappersManagerImpl.GetPatch(2488).__Gen_Wrap_592(this, ref cameraData);
			}
			else
			{
				if (DebugHandler == null || !DebugHandler.IsActiveForCamera(ref cameraData))
				{
					return;
				}
				if (DebugHandler.TryGetFullscreenDebugMode(out var debugFullScreenMode, out var textureHeightPercent) && (debugFullScreenMode != DebugFullScreenMode.ReflectionProbeAtlas || m_Clustering))
				{
					Camera camera = cameraData.camera;
					float num = camera.pixelWidth;
					float num2 = camera.pixelHeight;
					float num3 = Mathf.Clamp01((float)textureHeightPercent / 100f);
					float num4 = num3 * num2;
					float num5 = num3 * num;
					if (debugFullScreenMode == DebugFullScreenMode.ReflectionProbeAtlas)
					{
						RenderTexture atlasRT = m_ForwardLights.reflectionProbeManager.atlasRT;
						float num6 = num4 * (float)atlasRT.width / (float)atlasRT.height;
						if (num6 > num5)
						{
							num4 = num5 * (float)atlasRT.height / (float)atlasRT.width;
						}
						else
						{
							num5 = num6;
						}
					}
					float num7 = num5 / num;
					float num8 = num4 / num2;
					Rect displayRect = new Rect(1f - num7, 1f - num8, num7, num8);
					switch (debugFullScreenMode)
					{
					case DebugFullScreenMode.Depth:
						DebugHandler.SetDebugRenderTarget(m_DepthTexture.nameID, displayRect, supportsStereo: true);
						break;
					case DebugFullScreenMode.AdditionalLightsShadowMap:
						DebugHandler.SetDebugRenderTarget(m_AdditionalLightsShadowCasterPass.m_AdditionalLightsShadowmapHandle, displayRect, supportsStereo: false);
						break;
					case DebugFullScreenMode.MainLightShadowMap:
						DebugHandler.SetDebugRenderTarget(m_MainLightShadowCasterPass.m_MainLightShadowmapTexture, displayRect, supportsStereo: false);
						break;
					case DebugFullScreenMode.ReflectionProbeAtlas:
						DebugHandler.SetDebugRenderTarget(m_ForwardLights.reflectionProbeManager.atlasRT, displayRect, supportsStereo: false);
						break;
					}
				}
				else
				{
					DebugHandler.ResetDebugRenderTarget();
				}
			}
		}

		private bool IsDepthPrimingEnabled(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2490))
			{
				return WrappersManagerImpl.GetPatch(2490).__Gen_Wrap_76(this, ref cameraData);
			}
			if (!CanCopyDepth(ref cameraData))
			{
				return false;
			}
			bool flag = !IsWebGL();
			bool num = (m_DepthPrimingRecommended && m_DepthPrimingMode == DepthPrimingMode.Auto) || m_DepthPrimingMode == DepthPrimingMode.Forced;
			bool flag2 = m_RenderingMode == RenderingMode.Forward || m_RenderingMode == RenderingMode.ForwardPlus;
			bool flag3 = cameraData.renderType == CameraRenderType.Base || cameraData.clearDepth;
			bool flag4 = cameraData.cameraType != CameraType.Reflection;
			return num & flag2 & flag3 & flag4 & flag;
		}

		private bool IsWebGL()
		{
			if (WrappersManagerImpl.IsPatched(2493))
			{
				return WrappersManagerImpl.GetPatch(2493).__Gen_Wrap_0(this);
			}
			return false;
		}

		private bool IsGLESDevice()
		{
			if (WrappersManagerImpl.IsPatched(2492))
			{
				return WrappersManagerImpl.GetPatch(2492).__Gen_Wrap_0(this);
			}
			if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.OpenGLES2)
			{
				return SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3;
			}
			return true;
		}

		private bool IsGLDevice()
		{
			if (WrappersManagerImpl.IsPatched(2494))
			{
				return WrappersManagerImpl.GetPatch(2494).__Gen_Wrap_0(this);
			}
			if (!IsGLESDevice())
			{
				return SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLCore;
			}
			return true;
		}

		public override void Setup(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2495))
			{
				WrappersManagerImpl.GetPatch(2495).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			m_MotionVectorPass.ResetRenderedCamera();
			m_ForwardLights.PreSetup(ref renderingData);
			ref CameraData cameraData = ref renderingData.cameraData;
			Camera camera = cameraData.camera;
			RenderTextureDescriptor descriptor = cameraData.cameraTargetDescriptor;
			m_IsLowResPass = false;
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			if (m_isUIRenderer && !cameraData.IsExternalUpscalerActive() && urpAsset.m_SupportsUILinearSpace)
			{
				descriptor.width = Screen.width;
				descriptor.height = Screen.height;
				descriptor.graphicsFormat = GraphicsFormat.R8G8B8A8_UNorm;
				cameraData.cameraTargetDescriptor = descriptor;
			}
			if (urpAsset.m_RendererPipelineQuality == UniversalRenderPipelineAsset.RendererPipelineQuality.High)
			{
				Shader.EnableKeyword("_RP_QUALITY_HIGH");
			}
			else
			{
				Shader.DisableKeyword("_RP_QUALITY_HIGH");
			}
			if (DebugHandler != null && DebugHandler.IsActiveForCamera(ref cameraData))
			{
				if (DebugHandler.WriteToDebugScreenTexture(ref cameraData))
				{
					RenderTextureDescriptor descriptor2 = cameraData.cameraTargetDescriptor;
					if (!cameraData.IsExternalUpscalerActive())
					{
						DebugHandler.ConfigureColorDescriptorForDebugScreen(ref descriptor2, cameraData.pixelWidth, cameraData.pixelHeight);
					}
					else
					{
						DebugHandler.ConfigureColorDescriptorForDebugScreen(ref descriptor2, cameraData.camera.pixelWidth, cameraData.camera.pixelHeight);
					}
					RenderingUtils.ReAllocateIfNeeded(ref DebugHandler.DebugScreenColorHandle, in descriptor2, FilterMode.Point, TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_DebugScreenColor");
					RenderTextureDescriptor descriptor3 = cameraData.cameraTargetDescriptor;
					DebugHandler.ConfigureDepthDescriptorForDebugScreen(ref descriptor3, 24, cameraData.pixelWidth, cameraData.pixelHeight);
					RenderingUtils.ReAllocateIfNeeded(ref DebugHandler.DebugScreenDepthHandle, in descriptor3, FilterMode.Point, TextureWrapMode.Repeat, isShadowMap: false, 1, 0f, "_DebugScreenDepth");
				}
				if (DebugHandler.HDRDebugViewIsActive(ref cameraData))
				{
					DebugHandler.hdrDebugViewPass.Setup(ref cameraData, DebugHandler.DebugDisplaySettings.lightingSettings.hdrDebugMode);
					EnqueuePass(DebugHandler.hdrDebugViewPass);
				}
			}
			if (cameraData.cameraType != CameraType.Game)
			{
				useRenderPassEnabled = false;
			}
			if (cameraData.targetTexture != null && cameraData.targetTexture.format == RenderTextureFormat.Depth)
			{
				ConfigureCameraTarget(ScriptableRenderer.k_CameraTarget, ScriptableRenderer.k_CameraTarget);
				SetupRenderPasses(in renderingData);
				EnqueuePass(m_RenderOpaqueForwardPass);
				EnqueuePass(m_DrawSkyboxPass);
				if (urpAsset.effectOffTheScreenFeatureState)
				{
					EnqueuePass(m_RenderTransparentForwardPass);
				}
				else
				{
					EnqueuePass(m_RenderTransparentWithEffectForwardPass);
				}
				return;
			}
			bool isPreviewCamera = cameraData.isPreviewCamera;
			bool flag = (rendererFeatures.Count != 0 && m_IntermediateTextureMode == IntermediateTextureMode.Always && !isPreviewCamera) || (Application.isEditor && m_Clustering);
			RenderPassInputSummary renderPassInputSummary = (InputSummary = GetRenderPassInputs(ref renderingData));
			bool flag2 = RenderingLayerUtils.RequireRenderingLayers(this, rendererFeatures, descriptor.msaaSamples, out var combinedEvent, out var combinedMaskSize);
			if (IsGLDevice())
			{
				flag2 = false;
			}
			bool flag3 = false;
			bool flag4 = false;
			if (flag2 && renderingModeActual != RenderingMode.Deferred)
			{
				switch (combinedEvent)
				{
				case RenderingLayerUtils.Event.DepthNormalPrePass:
					flag3 = true;
					break;
				case RenderingLayerUtils.Event.Opaque:
					flag4 = true;
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
			if (flag3)
			{
				renderPassInputSummary.requiresNormalsTexture = true;
			}
			if (m_DeferredLights != null)
			{
				m_DeferredLights.RenderingLayerMaskSize = combinedMaskSize;
				m_DeferredLights.UseDecalLayers = flag2;
				m_DeferredLights.HasNormalPrepass = renderPassInputSummary.requiresNormalsTexture;
				m_DeferredLights.ResolveMixedLightingMode(ref renderingData);
				m_DeferredLights.IsOverlay = cameraData.renderType == CameraRenderType.Overlay;
				if (m_DeferredLights.UseRenderPass)
				{
					foreach (ScriptableRenderPass item in activeRenderPassQueue)
					{
						if (item.renderPassEvent >= RenderPassEvent.AfterRenderingGbuffer && item.renderPassEvent <= RenderPassEvent.BeforeRenderingDeferredLights)
						{
							m_DeferredLights.DisableFramebufferFetchInput();
							break;
						}
					}
				}
			}
			bool flag5 = cameraData.postProcessEnabled && m_PostProcessPasses.isCreated;
			bool flag6 = renderingData.postProcessingEnabled && m_PostProcessPasses.isCreated;
			bool flag7 = flag5 && cameraData.postProcessingRequiresDepthTexture;
			bool flag8 = cameraData.postProcessEnabled && m_PostProcessPasses.isCreated;
			bool flag9 = cameraData.isSceneViewCamera || cameraData.isPreviewCamera;
			useDepthPriming = IsDepthPrimingEnabled(ref cameraData);
			bool num = cameraData.requiresDepthTexture || renderPassInputSummary.requiresDepthTexture || m_DepthPrimingMode == DepthPrimingMode.Forced;
			bool flag10 = false;
			bool flag11 = m_MainLightShadowCasterPass.Setup(ref renderingData);
			bool flag12 = m_TransparentSettingsPass.Setup(ref renderingData);
			bool flag13 = m_CopyDepthMode == CopyDepthMode.ForcePrepass;
			bool flag14 = (num | flag7) && (!CanCopyDepth(ref renderingData.cameraData) | flag13);
			flag14 |= flag9;
			flag14 |= flag10;
			flag14 |= isPreviewCamera;
			flag14 |= renderPassInputSummary.requiresDepthPrepass;
			flag14 |= renderPassInputSummary.requiresNormalsTexture;
			flag14 |= useDepthPriming;
			if (RenderingUtils.depthNormalPassForceClose)
			{
				flag14 = false;
			}
			if (RenderingUtils.motionVectorsOptimize && !UpscalerManager.NeedsTemporalInputs(ref renderingData.cameraData))
			{
				renderPassInputSummary.requiresMotionVectors = false;
			}
			if (num)
			{
				RenderPassEvent renderPassEvent = ((m_CopyDepthMode == CopyDepthMode.AfterTransparents) ? RenderPassEvent.AfterRenderingTransparents : RenderPassEvent.AfterRenderingOpaques);
				if (renderPassInputSummary.requiresDepthTexture)
				{
					renderPassEvent = (RenderPassEvent)Mathf.Min(500, (int)(renderPassInputSummary.requiresDepthTextureEarliestEvent - 1));
				}
				m_CopyDepthPass.renderPassEvent = renderPassEvent;
			}
			else if (flag7 | flag9 | flag10)
			{
				m_CopyDepthPass.renderPassEvent = RenderPassEvent.AfterRenderingTransparents;
			}
			bool flag15 = !m_isUIRenderer && SceneColorCapturePass.HasPending(in cameraData);
			flag |= flag15 || RequiresIntermediateColorTexture(ref cameraData);
			flag |= renderPassInputSummary.requiresColorTexture;
			flag |= renderPassInputSummary.requiresColorTextureCreated;
			flag &= !isPreviewCamera;
			bool flag16 = (num | flag7) && !flag14;
			flag16 |= !cameraData.resolveFinalTarget;
			flag16 |= renderingModeActual == RenderingMode.Deferred && !useRenderPassEnabled;
			flag16 |= useDepthPriming;
			flag16 |= flag4;
			if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Vulkan || m_VulkanEnablePreTransform)
			{
				flag |= flag16;
			}
			if (RTHandles.rtHandleProperties.rtHandleScale.x != 1f || RTHandles.rtHandleProperties.rtHandleScale.y != 1f)
			{
				flag |= flag16;
			}
			if (RTHandles.rtHandleProperties.rtHandleScale.x != 1f || RTHandles.rtHandleProperties.rtHandleScale.y != 1f)
			{
				flag |= flag16;
			}
			if (useRenderPassEnabled || useDepthPriming)
			{
				flag |= flag16;
			}
			RenderTextureDescriptor desc = descriptor;
			desc.useMipMap = false;
			desc.autoGenerateMips = false;
			desc.depthBufferBits = 0;
			IExternalUpscaler activeUpscaler = cameraData.activeUpscaler;
			bool flag17 = UpscalerManager.NeedsLowResRendering(ref cameraData);
			if (flag17)
			{
				m_LastLowResFrame = Time.frameCount;
			}
			else
			{
				ReleaseIdleLowResTargets();
			}
			int width = descriptor.width;
			int height = descriptor.height;
			if (flag17)
			{
				if (activeUpscaler.NeedsRandomWriteOnMainColor)
				{
					desc.enableRandomWrite = true;
				}
				if (activeUpscaler.InputSource == UpscalerInputSource.DrivenByUpscaler)
				{
					desc.width = cameraData.pixelWidth;
					desc.height = cameraData.pixelHeight;
				}
				else
				{
					desc.width = cameraData.pixelWidth;
					desc.height = cameraData.pixelHeight;
					descriptor.width = cameraData.pixelWidth;
					descriptor.height = cameraData.pixelHeight;
				}
			}
			m_ColorBufferSystem.SetCameraSettings(desc, FilterMode.Bilinear);
			if (cameraData.renderType == CameraRenderType.Base)
			{
				bool flag18 = camera.sceneViewFilterMode == Camera.SceneViewFilterMode.ShowFiltered;
				bool flag19 = (flag | flag16) && !flag18;
				flag16 |= flag;
				RenderTargetIdentifier renderTargetIdentifier = BuiltinRenderTextureType.CameraTarget;
				if (m_XRTargetHandleAlias == null)
				{
					m_XRTargetHandleAlias = RTHandles.Alloc(renderTargetIdentifier);
				}
				else if (m_XRTargetHandleAlias.nameID != renderTargetIdentifier)
				{
					RTHandleStaticHelpers.SetRTHandleUserManagedWrapper(ref m_XRTargetHandleAlias, renderTargetIdentifier);
				}
				if (flag19)
				{
					CreateCameraRenderTarget(context, ref descriptor, useDepthPriming, commandBuffer, ref cameraData, ref m_ColorBufferSystem, ref m_CameraDepthAttachment, isLowRes: false);
				}
				m_ActiveCameraColorAttachment = (flag ? m_ColorBufferSystem.PeekBackBuffer() : m_XRTargetHandleAlias);
				m_ActiveCameraDepthAttachment = (flag16 ? m_CameraDepthAttachment : m_XRTargetHandleAlias);
				if (flag17)
				{
					if (activeUpscaler.InputSource == UpscalerInputSource.DrivenByUpscaler)
					{
						activeUpscaler.GetInputPixelSize(ref cameraData, out var width2, out var height2);
						cameraData.pixelWidth = width2;
						cameraData.pixelHeight = height2;
						cameraData.cameraTargetDescriptor.width = width2;
						cameraData.cameraTargetDescriptor.height = height2;
					}
					else
					{
						cameraData.cameraTargetDescriptor.width = width;
						cameraData.cameraTargetDescriptor.height = height;
					}
					descriptor = cameraData.cameraTargetDescriptor;
					m_IsLowResPass = true;
					RenderTextureDescriptor desc2 = descriptor;
					desc2.useMipMap = false;
					desc2.autoGenerateMips = false;
					desc2.depthBufferBits = 0;
					desc2.msaaSamples = 1;
					m_LowResColorBufferSystem.SetCameraSettings(desc2, FilterMode.Bilinear);
					if (flag19)
					{
						CreateCameraRenderTarget(context, ref descriptor, useDepthPriming, commandBuffer, ref cameraData, ref m_LowResColorBufferSystem, ref m_LowResDepthHandle, isLowRes: true);
					}
					m_ActiveCameraColorAttachment = m_LowResColorBufferSystem.PeekBackBuffer();
					m_ActiveCameraDepthAttachment = m_LowResDepthHandle;
				}
			}
			else
			{
				cameraData.baseCamera.TryGetComponent<UniversalAdditionalCameraData>(out var component);
				UniversalRenderer universalRenderer = (UniversalRenderer)component.scriptableRenderer;
				if ((!m_isUIRenderer || !urpAsset.m_SupportsUILinearSpace) && m_ColorBufferSystem != universalRenderer.m_ColorBufferSystem)
				{
					m_ColorBufferSystem.Dispose();
					m_ColorBufferSystem = universalRenderer.m_ColorBufferSystem;
				}
				m_ActiveCameraColorAttachment = m_ColorBufferSystem.PeekBackBuffer();
				CreateCameraRenderTarget(context, ref descriptor, useDepthPriming, commandBuffer, ref cameraData, ref m_ColorBufferSystem, ref m_CameraDepthAttachment, isLowRes: false);
				m_ActiveCameraDepthAttachment = m_CameraDepthAttachment;
				m_XRTargetHandleAlias = universalRenderer.m_XRTargetHandleAlias;
			}
			if (rendererFeatures.Count != 0 && !isPreviewCamera)
			{
				ConfigureCameraColorTarget(m_ColorBufferSystem.PeekBackBuffer());
			}
			bool flag20 = renderingData.cameraData.requiresOpaqueTexture || renderPassInputSummary.requiresColorTexture;
			flag20 &= !isPreviewCamera;
			if (RenderingUtils.overlayCameraCopyColorOptimize && renderingData.cameraData.renderType == CameraRenderType.Overlay)
			{
				flag20 = false;
			}
			if (m_isUIRenderer && urpAsset.m_SupportsUILinearSpace)
			{
				flag20 = false;
				m_FixingGammaPass.EnableLinearToSRGB(urpAsset.m_SupportsUILinearSpace);
				EnqueuePass(m_FixingGammaPass);
			}
			ConfigureCameraTarget(m_ActiveCameraColorAttachment, m_ActiveCameraDepthAttachment);
			if (flag15)
			{
				EnqueuePass(m_SceneColorCapturePass);
			}
			bool flag21 = activeRenderPassQueue.Find((ScriptableRenderPass x) => x.renderPassEvent == RenderPassEvent.AfterRenderingPostProcessing) != null;
			if (flag11)
			{
				EnqueuePass(m_MainLightShadowCasterPass);
			}
			bool flag22 = m_AdditionalLightsShadowCasterPass.Setup(ref renderingData);
			if (flag22)
			{
				EnqueuePass(m_AdditionalLightsShadowCasterPass);
			}
			bool flag23 = ((!flag14 && ((renderingData.cameraData.requiresDepthTexture | flag7) || renderPassInputSummary.requiresDepthTexture)) & flag16) && cameraData.renderType != CameraRenderType.Overlay;
			if (DebugHandler != null && DebugHandler.IsActiveForCamera(ref cameraData))
			{
				DebugHandler.TryGetFullscreenDebugMode(out var debugFullScreenMode);
				if (debugFullScreenMode == DebugFullScreenMode.Depth)
				{
					flag14 = true;
				}
				if (!DebugHandler.IsLightingActive)
				{
					flag11 = false;
					flag22 = false;
					if (!flag9)
					{
						flag14 = false;
						useDepthPriming = false;
						flag8 = false;
						flag20 = false;
						flag23 = false;
					}
				}
				if (useRenderPassEnabled)
				{
					useRenderPassEnabled = DebugHandler.IsRenderPassSupported;
				}
			}
			cameraData.renderer.useDepthPriming = useDepthPriming;
			if (renderingModeActual == RenderingMode.Deferred && m_DeferredLights.UseRenderPass && (RenderPassEvent.AfterRenderingGbuffer == renderPassInputSummary.requiresDepthNormalAtEvent || !useRenderPassEnabled))
			{
				m_DeferredLights.DisableFramebufferFetchInput();
			}
			if (!useRenderPassEnabled | flag14 | flag23)
			{
				RenderTextureDescriptor descriptor4 = descriptor;
				if (flag14 || !RenderingUtils.SupportsGraphicsFormat(GraphicsFormat.R32_SFloat, FormatUsage.Render))
				{
					descriptor4.graphicsFormat = GraphicsFormat.None;
					descriptor4.depthStencilFormat = GraphicsFormat.D24_UNorm_S8_UInt;
					descriptor4.depthBufferBits = 24;
				}
				else
				{
					descriptor4.graphicsFormat = GraphicsFormat.R32_SFloat;
					descriptor4.depthStencilFormat = GraphicsFormat.None;
					descriptor4.depthBufferBits = 0;
				}
				descriptor4.msaaSamples = 1;
				RenderingUtils.ReAllocateIfNeeded(ref m_DepthTexture, in descriptor4, FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraDepthTexture");
				commandBuffer.SetGlobalTexture(m_DepthTexture.name, m_DepthTexture.nameID);
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
			}
			if (flag2 || (renderingModeActual == RenderingMode.Deferred && m_DeferredLights.UseRenderingLayers))
			{
				ref RTHandle reference = ref m_DecalLayersTexture;
				string name = "_CameraRenderingLayersTexture";
				if (renderingModeActual == RenderingMode.Deferred && m_DeferredLights.UseRenderingLayers)
				{
					reference = ref m_DeferredLights.GbufferAttachments[m_DeferredLights.GBufferRenderingLayers];
					name = reference.name;
				}
				RenderTextureDescriptor descriptor5 = descriptor;
				descriptor5.depthBufferBits = 0;
				if (!flag4)
				{
					descriptor5.msaaSamples = 1;
				}
				if (renderingModeActual == RenderingMode.Deferred && m_DeferredLights.UseRenderingLayers)
				{
					descriptor5.graphicsFormat = m_DeferredLights.GetGBufferFormat(m_DeferredLights.GBufferRenderingLayers);
				}
				else
				{
					descriptor5.graphicsFormat = RenderingLayerUtils.GetFormat(combinedMaskSize);
				}
				if (renderingModeActual == RenderingMode.Deferred && m_DeferredLights.UseRenderingLayers)
				{
					m_DeferredLights.ReAllocateGBufferIfNeeded(descriptor5, m_DeferredLights.GBufferRenderingLayers);
				}
				else
				{
					RenderingUtils.ReAllocateIfNeeded(ref reference, in descriptor5, FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name);
				}
				commandBuffer.SetGlobalTexture(reference.name, reference.nameID);
				RenderingLayerUtils.SetupProperties(commandBuffer, combinedMaskSize);
				if (renderingModeActual == RenderingMode.Deferred)
				{
					commandBuffer.SetGlobalTexture("_CameraRenderingLayersTexture", reference.nameID);
				}
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
			}
			if (flag14 && renderPassInputSummary.requiresNormalsTexture)
			{
				ref RTHandle reference2 = ref m_NormalsTexture;
				string name2 = "_CameraNormalsTexture";
				if (renderingModeActual == RenderingMode.Deferred)
				{
					reference2 = ref m_DeferredLights.GbufferAttachments[m_DeferredLights.GBufferNormalSmoothnessIndex];
					name2 = reference2.name;
				}
				RenderTextureDescriptor descriptor6 = descriptor;
				descriptor6.depthBufferBits = 0;
				descriptor6.msaaSamples = ((!useDepthPriming) ? 1 : descriptor.msaaSamples);
				if (renderingModeActual == RenderingMode.Deferred)
				{
					descriptor6.graphicsFormat = m_DeferredLights.GetGBufferFormat(m_DeferredLights.GBufferNormalSmoothnessIndex);
				}
				else
				{
					descriptor6.graphicsFormat = DepthNormalOnlyPass.GetGraphicsFormat();
				}
				if (renderingModeActual == RenderingMode.Deferred)
				{
					m_DeferredLights.ReAllocateGBufferIfNeeded(descriptor6, m_DeferredLights.GBufferNormalSmoothnessIndex);
				}
				else
				{
					RenderingUtils.ReAllocateIfNeeded(ref reference2, in descriptor6, FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name2);
				}
				commandBuffer.SetGlobalTexture(reference2.name, reference2.nameID);
				if (renderingModeActual == RenderingMode.Deferred)
				{
					commandBuffer.SetGlobalTexture("_CameraNormalsTexture", reference2.nameID);
				}
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
			}
			if (flag14)
			{
				if (renderPassInputSummary.requiresNormalsTexture)
				{
					if (renderingModeActual == RenderingMode.Deferred)
					{
						int gBufferNormalSmoothnessIndex = m_DeferredLights.GBufferNormalSmoothnessIndex;
						if (m_DeferredLights.UseRenderingLayers)
						{
							m_DepthNormalPrepass.Setup(m_ActiveCameraDepthAttachment, m_DeferredLights.GbufferAttachments[gBufferNormalSmoothnessIndex], m_DeferredLights.GbufferAttachments[m_DeferredLights.GBufferRenderingLayers]);
						}
						else if (flag3)
						{
							m_DepthNormalPrepass.Setup(m_ActiveCameraDepthAttachment, m_DeferredLights.GbufferAttachments[gBufferNormalSmoothnessIndex], m_DecalLayersTexture);
						}
						else
						{
							m_DepthNormalPrepass.Setup(m_ActiveCameraDepthAttachment, m_DeferredLights.GbufferAttachments[gBufferNormalSmoothnessIndex]);
						}
						if (RenderPassEvent.AfterRenderingGbuffer <= renderPassInputSummary.requiresDepthNormalAtEvent && renderPassInputSummary.requiresDepthNormalAtEvent <= RenderPassEvent.BeforeRenderingOpaques)
						{
							m_DepthNormalPrepass.shaderTagIds = k_DepthNormalsOnly;
						}
					}
					else if (flag3)
					{
						m_DepthNormalPrepass.Setup(m_DepthTexture, m_NormalsTexture, m_DecalLayersTexture);
					}
					else
					{
						m_DepthNormalPrepass.Setup(m_DepthTexture, m_NormalsTexture);
					}
					EnqueuePass(m_DepthNormalPrepass);
				}
				else
				{
					m_DepthPrepass.Setup(descriptor, m_DepthTexture);
					EnqueuePass(m_DepthPrepass);
				}
			}
			if (useDepthPriming)
			{
				m_PrimedDepthCopyPass.Setup(m_ActiveCameraDepthAttachment, m_DepthTexture);
				EnqueuePass(m_PrimedDepthCopyPass);
			}
			if (flag8)
			{
				colorGradingLutPass.ConfigureDescriptor(in renderingData.postProcessingData, out var descriptor7, out var filterMode);
				RenderingUtils.ReAllocateIfNeeded(ref m_PostProcessPasses.m_ColorGradingLut, in descriptor7, filterMode, TextureWrapMode.Clamp, isShadowMap: false, 0, 0f, "_InternalGradingLut");
				if (urpAsset.m_RendererPipelineQuality == UniversalRenderPipelineAsset.RendererPipelineQuality.High)
				{
					RenderingUtils.ReAllocateIfNeeded(ref m_PostProcessPasses.m_ColorGradingLut_Char, in descriptor7, filterMode, TextureWrapMode.Clamp, isShadowMap: false, 0, 0f, "_InternalGradingLut_Char");
					colorGradingLutPass.Setup(colorGradingLut, colorGradingLut_Char);
					EnqueuePass(colorGradingLutPass);
				}
				else if (urpAsset.m_RendererPipelineQuality == UniversalRenderPipelineAsset.RendererPipelineQuality.Medium)
				{
					colorGradingLutPass.Setup(colorGradingLut);
					EnqueuePass(colorGradingLutPass);
				}
			}
			bool resolveFinalTarget = cameraData.resolveFinalTarget;
			if (renderingModeActual == RenderingMode.Deferred)
			{
				if (m_DeferredLights.UseRenderPass && (RenderPassEvent.AfterRenderingGbuffer == renderPassInputSummary.requiresDepthNormalAtEvent || !useRenderPassEnabled))
				{
					m_DeferredLights.DisableFramebufferFetchInput();
				}
				EnqueueDeferred(ref renderingData, flag14, renderPassInputSummary.requiresNormalsTexture, flag3, flag11, flag22);
			}
			else
			{
				RenderBufferStoreAction storeAction = RenderBufferStoreAction.Store;
				if (descriptor.msaaSamples > 1)
				{
					storeAction = (flag20 ? RenderBufferStoreAction.StoreAndResolve : RenderBufferStoreAction.Store);
				}
				RenderBufferStoreAction renderBufferStoreAction = ((!(flag20 | flag23) && resolveFinalTarget) ? RenderBufferStoreAction.DontCare : RenderBufferStoreAction.Store);
				if (flag23 && descriptor.msaaSamples > 1 && RenderingUtils.MultisampleDepthResolveSupported() && m_CopyDepthPass.renderPassEvent == RenderPassEvent.AfterRenderingTransparents && !flag20)
				{
					switch (renderBufferStoreAction)
					{
					case RenderBufferStoreAction.Store:
						renderBufferStoreAction = RenderBufferStoreAction.StoreAndResolve;
						break;
					case RenderBufferStoreAction.DontCare:
						renderBufferStoreAction = RenderBufferStoreAction.Resolve;
						break;
					}
				}
				DrawObjectsPass drawObjectsPass = null;
				if (flag4)
				{
					drawObjectsPass = m_RenderOpaqueForwardWithRenderingLayersPass;
					m_RenderOpaqueForwardWithRenderingLayersPass.Setup(m_ActiveCameraColorAttachment, m_DecalLayersTexture, m_ActiveCameraDepthAttachment);
				}
				else
				{
					drawObjectsPass = m_RenderOpaqueForwardPass;
				}
				drawObjectsPass.ConfigureColorStoreAction(storeAction);
				drawObjectsPass.ConfigureDepthStoreAction(renderBufferStoreAction);
				ClearFlag clearFlag = ((activeRenderPassQueue.Find((ScriptableRenderPass x) => x.renderPassEvent <= RenderPassEvent.BeforeRenderingOpaques && !x.overrideCameraTarget) == null && cameraData.renderType == CameraRenderType.Base) ? ClearFlag.Color : ClearFlag.None);
				drawObjectsPass.ConfigureClear(clearFlag, Color.black);
				EnqueuePass(drawObjectsPass);
			}
			if (camera.clearFlags == CameraClearFlags.Skybox && cameraData.renderType != CameraRenderType.Overlay && (RenderSettings.skybox != null || (camera.TryGetComponent<Skybox>(out var component2) && component2.material != null)))
			{
				EnqueuePass(m_DrawSkyboxPass);
			}
			if (flag23 && (renderingModeActual != RenderingMode.Deferred || !useRenderPassEnabled || renderPassInputSummary.requiresDepthTexture))
			{
				m_CopyDepthPass.renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
				m_CopyDepthPass.Setup(m_ActiveCameraDepthAttachment, m_DepthTexture);
				EnqueuePass(m_CopyDepthPass);
			}
			if (cameraData.renderType == CameraRenderType.Base && !flag14 && !flag23)
			{
				Shader.SetGlobalTexture("_CameraDepthTexture", SystemInfo.usesReversedZBuffer ? Texture2D.blackTexture : Texture2D.whiteTexture);
			}
			if (flag20)
			{
				Downsampling downsampling = ((!flag17) ? UniversalRenderPipeline.asset.opaqueDownsampling : Downsampling.None);
				RenderTextureDescriptor descriptor8 = descriptor;
				CopyColorPass.ConfigureDescriptor(downsampling, ref descriptor8, out var filterMode2);
				RenderingUtils.ReAllocateIfNeeded(ref m_OpaqueColor, in descriptor8, filterMode2, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraOpaqueTexture");
				m_CopyColorPass.Setup(m_ActiveCameraColorAttachment, m_OpaqueColor, downsampling);
				EnqueuePass(m_CopyColorPass);
			}
			if (renderPassInputSummary.requiresMotionVectors)
			{
				RenderTextureDescriptor descriptor9 = descriptor;
				descriptor9.graphicsFormat = GraphicsFormat.R16G16_SFloat;
				descriptor9.depthBufferBits = 0;
				descriptor9.msaaSamples = 1;
				RenderingUtils.ReAllocateIfNeeded(ref m_MotionVectorColor, in descriptor9, FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_MotionVectorTexture");
				RenderTextureDescriptor descriptor10 = descriptor;
				descriptor10.graphicsFormat = GraphicsFormat.None;
				descriptor10.depthBufferBits = 16;
				descriptor10.depthStencilFormat = GraphicsFormat.D16_UNorm;
				descriptor10.msaaSamples = 1;
				RenderingUtils.ReAllocateIfNeeded(ref m_MotionVectorDepth, in descriptor10, FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_MotionVectorDepthTexture");
				m_MotionVectorPass.renderPassEvent = (RenderPassEvent)Mathf.Clamp(renderPassInputSummary.motionVectorsEarliestEvent - 1, 500, 550);
				m_MotionVectorPass.Setup(m_MotionVectorColor, m_MotionVectorDepth);
				EnqueuePass(m_MotionVectorPass);
			}
			if (flag12)
			{
				EnqueuePass(m_TransparentSettingsPass);
			}
			RenderBufferStoreAction storeAction2 = (((descriptor.msaaSamples > 1) & resolveFinalTarget) ? RenderBufferStoreAction.Resolve : RenderBufferStoreAction.Store);
			RenderBufferStoreAction storeAction3 = (resolveFinalTarget ? RenderBufferStoreAction.DontCare : RenderBufferStoreAction.Store);
			if (flag23 && m_CopyDepthPass.renderPassEvent >= RenderPassEvent.AfterRenderingTransparents)
			{
				storeAction3 = RenderBufferStoreAction.Store;
				if (descriptor.msaaSamples > 1 && RenderingUtils.MultisampleDepthResolveSupported())
				{
					storeAction3 = RenderBufferStoreAction.Resolve;
				}
			}
			if (urpAsset.effectOffTheScreenFeatureState)
			{
				m_RenderTransparentForwardPass.ConfigureColorStoreAction(storeAction2);
				m_RenderTransparentForwardPass.ConfigureDepthStoreAction(storeAction3);
				EnqueuePass(m_RenderTransparentForwardPass);
			}
			else
			{
				m_RenderTransparentWithEffectForwardPass.ConfigureColorStoreAction(storeAction2);
				m_RenderTransparentWithEffectForwardPass.ConfigureDepthStoreAction(storeAction3);
				EnqueuePass(m_RenderTransparentWithEffectForwardPass);
			}
			EnqueuePass(m_OnRenderObjectCallbackPass);
			bool rendersOverlayUI = cameraData.rendersOverlayUI;
			bool isHDROutputActive = cameraData.isHDROutputActive;
			if (rendersOverlayUI & isHDROutputActive)
			{
				m_DrawOffscreenUIPass.Setup(ref cameraData, 24);
				EnqueuePass(m_DrawOffscreenUIPass);
			}
			bool flag24 = (renderingData.cameraData.captureActions != null) & resolveFinalTarget;
			bool flag25 = (flag6 & resolveFinalTarget) && (renderingData.cameraData.antialiasing == AntialiasingMode.FastApproximateAntialiasing || (renderingData.cameraData.imageScalingMode == ImageScalingMode.Upscaling && renderingData.cameraData.upscalingFilter != ImageUpscalingFilter.Linear) || (renderingData.cameraData.IsTemporalAAEnabled() && renderingData.cameraData.taaSettings.contrastAdaptiveSharpening > 0f) || renderingData.cameraData.IsExternalUpscalerActive());
			bool flag26 = !flag24 && !flag21 && !flag25;
			bool flag27 = DebugHandler == null || !DebugHandler.HDRDebugViewIsActive(ref cameraData);
			if (flag5)
			{
				PostProcessPass.GetCompatibleDescriptor(descriptor, descriptor.width, descriptor.height, descriptor.graphicsFormat);
			}
			if (resolveFinalTarget)
			{
				SetupFinalPassDebug(ref cameraData);
				if (flag5)
				{
					bool enableColorEncoding = flag26 & flag27;
					postProcessPass.Setup(in descriptor, in m_ActiveCameraColorAttachment, flag26, in m_ActiveCameraDepthAttachment, colorGradingLut, colorGradingLut_Char, in m_MotionVectorColor, flag25, enableColorEncoding, urpAsset.m_SupportsUILinearSpace);
					EnqueuePass(postProcessPass);
				}
				RTHandle source = m_ActiveCameraColorAttachment;
				if (flag25)
				{
					if (!cameraData.postProcessEnabled && cameraData.renderType == CameraRenderType.Overlay && urpAsset.m_SupportsUILinearSpace)
					{
						finalPostProcessPass.SetupFinalPass(in source, urpAsset.m_SupportsUILinearSpace, useSwapBuffer: false, flag27);
					}
					else
					{
						finalPostProcessPass.SetupFinalPass(in source, urpAsset.m_SupportsUILinearSpace, useSwapBuffer: true, flag27);
					}
					EnqueuePass(finalPostProcessPass);
				}
				if (renderingData.cameraData.captureActions != null)
				{
					EnqueuePass(m_CapturePass);
				}
				if (!flag25 && (!flag5 || flag21 || flag24) && !(m_ActiveCameraColorAttachment.nameID == m_XRTargetHandleAlias.nameID))
				{
					m_FinalBlitPass.Setup(descriptor, source, urpAsset.m_SupportsUILinearSpace);
					EnqueuePass(m_FinalBlitPass);
				}
				if (rendersOverlayUI && !isHDROutputActive)
				{
					EnqueuePass(m_DrawOverlayUIPass);
				}
			}
			else
			{
				if (flag5)
				{
					postProcessPass.Setup(in descriptor, in m_ActiveCameraColorAttachment, resolveToScreen: false, in m_ActiveCameraDepthAttachment, colorGradingLut, colorGradingLut_Char, in m_MotionVectorColor, hasFinalPass: false, enableColorEncoding: false, FIXINGGAMMA_ENABLE: false);
					EnqueuePass(postProcessPass);
				}
				if (urpAsset.m_SupportsUILinearSpace && renderingData.cameraData.renderType == CameraRenderType.Base && renderingData.cameraData.camera.CompareTag("MainCamera"))
				{
					EnqueuePass(m_FixingGammaPrepass);
				}
			}
			if (postProcessPass != null)
			{
				postProcessPass.SetSwapBufferEnable(!m_isUIRenderer);
			}
			if (finalPostProcessPass != null)
			{
				finalPostProcessPass.SetSwapBufferEnable(!m_isUIRenderer);
			}
		}

		public override void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2579))
			{
				WrappersManagerImpl.GetPatch(2579).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			m_ForwardLights.Setup(context, ref renderingData);
			if (renderingModeActual == RenderingMode.Deferred)
			{
				m_DeferredLights.SetupLights(context, ref renderingData);
			}
		}

		public override void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2598))
			{
				WrappersManagerImpl.GetPatch(2598).__Gen_Wrap_334(this, ref cullingParameters, ref cameraData);
				return;
			}
			if (usesClusteredReflectionProbes)
			{
				cullingParameters.cullingOptions |= CullingOptions.DisablePerObjectCulling;
			}
			bool num = !UniversalRenderPipeline.asset.supportsMainLightShadows && !UniversalRenderPipeline.asset.supportsAdditionalLightShadows;
			bool flag = Mathf.Approximately(cameraData.maxShadowDistance, 0f);
			if (num | flag)
			{
				cullingParameters.cullingOptions &= ~CullingOptions.ShadowCasters;
			}
			if (renderingModeActual == RenderingMode.Deferred)
			{
				cullingParameters.maximumVisibleLights = 65535;
			}
			else if (renderingModeActual == RenderingMode.ForwardPlus)
			{
				cullingParameters.maximumVisibleLights = UniversalRenderPipeline.maxVisibleAdditionalLights;
				if (usesClusteredReflectionProbes)
				{
					cullingParameters.reflectionProbeSortingCriteria = ReflectionProbeSortingCriteria.ImportanceThenSize;
				}
			}
			else
			{
				cullingParameters.maximumVisibleLights = UniversalRenderPipeline.maxVisibleAdditionalLights + 1;
			}
			cullingParameters.shadowDistance = cameraData.maxShadowDistance;
			cullingParameters.conservativeEnclosingSphere = UniversalRenderPipeline.asset.conservativeEnclosingSphere;
			cullingParameters.numIterationsEnclosingSphere = UniversalRenderPipeline.asset.numIterationsEnclosingSphere;
		}

		public override void FinishRendering(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(2599))
			{
				WrappersManagerImpl.GetPatch(2599).__Gen_Wrap_38(this, cmd);
				return;
			}
			m_ColorBufferSystem.Clear();
			m_LowResColorBufferSystem.Clear();
			m_ActiveCameraColorAttachment = null;
			m_ActiveCameraDepthAttachment = null;
		}

		private void EnqueueDeferred(ref RenderingData renderingData, bool hasDepthPrepass, bool hasNormalPrepass, bool hasRenderingLayerPrepass, bool applyMainShadow, bool applyAdditionalShadow)
		{
			if (WrappersManagerImpl.IsPatched(2562))
			{
				WrappersManagerImpl.GetPatch(2562).__Gen_Wrap_824(this, ref renderingData, hasDepthPrepass, hasNormalPrepass, hasRenderingLayerPrepass, applyMainShadow, applyAdditionalShadow);
				return;
			}
			m_DeferredLights.Setup(ref renderingData, applyAdditionalShadow ? m_AdditionalLightsShadowCasterPass : null, hasDepthPrepass, hasNormalPrepass, hasRenderingLayerPrepass, m_DepthTexture, m_ActiveCameraDepthAttachment, m_ActiveCameraColorAttachment);
			if (useRenderPassEnabled && m_DeferredLights.UseRenderPass)
			{
				m_GBufferPass.Configure(null, renderingData.cameraData.cameraTargetDescriptor);
				m_DeferredPass.Configure(null, renderingData.cameraData.cameraTargetDescriptor);
			}
			EnqueuePass(m_GBufferPass);
			if (!useRenderPassEnabled || !m_DeferredLights.UseRenderPass)
			{
				m_GBufferCopyDepthPass.Setup(m_CameraDepthAttachment, m_DepthTexture);
				EnqueuePass(m_GBufferCopyDepthPass);
			}
			EnqueuePass(m_DeferredPass);
			EnqueuePass(m_RenderOpaqueForwardOnlyPass);
		}

		private RenderPassInputSummary GetRenderPassInputs(ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2503))
			{
				return WrappersManagerImpl.GetPatch(2503).__Gen_Wrap_811(this, ref renderingData);
			}
			RenderPassEvent renderPassEvent = ((m_RenderingMode == RenderingMode.Deferred) ? RenderPassEvent.BeforeRenderingGbuffer : RenderPassEvent.BeforeRenderingOpaques);
			RenderPassInputSummary result = new RenderPassInputSummary
			{
				requiresDepthNormalAtEvent = RenderPassEvent.BeforeRenderingOpaques,
				requiresDepthTextureEarliestEvent = RenderPassEvent.BeforeRenderingPostProcessing,
				motionVectorsEarliestEvent = 551
			};
			for (int i = 0; i < activeRenderPassQueue.Count; i++)
			{
				ScriptableRenderPass scriptableRenderPass = activeRenderPassQueue[i];
				bool flag = (scriptableRenderPass.input & ScriptableRenderPassInput.Depth) != 0;
				bool flag2 = (scriptableRenderPass.input & ScriptableRenderPassInput.Normal) != 0;
				bool flag3 = (scriptableRenderPass.input & ScriptableRenderPassInput.Color) != 0;
				bool flag4 = (scriptableRenderPass.input & ScriptableRenderPassInput.Motion) != 0;
				bool flag5 = scriptableRenderPass.renderPassEvent <= renderPassEvent;
				if (scriptableRenderPass is DBufferRenderPass)
				{
					result.requiresColorTextureCreated = true;
				}
				result.requiresDepthTexture |= flag;
				result.requiresDepthPrepass |= flag2 || (flag & flag5);
				result.requiresNormalsTexture |= flag2;
				result.requiresColorTexture |= flag3;
				result.requiresMotionVectors |= flag4;
				if (flag4)
				{
					result.motionVectorsEarliestEvent = Mathf.Min(result.motionVectorsEarliestEvent, (int)scriptableRenderPass.renderPassEvent);
				}
				if (flag)
				{
					result.requiresDepthTextureEarliestEvent = (RenderPassEvent)Mathf.Min((int)scriptableRenderPass.renderPassEvent, (int)result.requiresDepthTextureEarliestEvent);
				}
				if (flag2 | flag)
				{
					result.requiresDepthNormalAtEvent = (RenderPassEvent)Mathf.Min((int)scriptableRenderPass.renderPassEvent, (int)result.requiresDepthNormalAtEvent);
				}
			}
			if (renderingData.cameraData.IsTemporalAAEnabled() || UpscalerManager.NeedsTemporalInputs(ref renderingData.cameraData))
			{
				result.requiresMotionVectors = true;
			}
			if (!renderingData.cameraData.usesPrimaryRendererData || renderingData.cameraData.isUiRenderer || renderingData.cameraData.renderType != CameraRenderType.Base)
			{
				result.requiresMotionVectors = false;
			}
			if (result.requiresMotionVectors)
			{
				result.requiresDepthTexture = true;
			}
			return result;
		}

		private void CreateCameraRenderTarget(ScriptableRenderContext context, ref RenderTextureDescriptor descriptor, bool primedDepth, CommandBuffer cmd, ref CameraData cameraData, ref RenderTargetBufferSystem bufferSystem, ref RTHandle depthAttachment, bool isLowRes)
		{
			if (WrappersManagerImpl.IsPatched(2537))
			{
				WrappersManagerImpl.GetPatch(2537).__Gen_Wrap_813(this, context, ref descriptor, primedDepth, cmd, ref cameraData, ref bufferSystem, ref depthAttachment, isLowRes);
				return;
			}
			using (new ProfilingScope(null, Profiling.createCameraRenderTarget))
			{
				if (bufferSystem.PeekBackBuffer() == null || bufferSystem.PeekBackBuffer().nameID != BuiltinRenderTextureType.CameraTarget)
				{
					m_ActiveCameraColorAttachment = bufferSystem.GetBackBuffer(cmd);
					ConfigureCameraColorTarget(m_ActiveCameraColorAttachment);
					cmd.SetGlobalTexture("_CameraColorTexture", m_ActiveCameraColorAttachment.nameID);
				}
				if (depthAttachment == null || depthAttachment.nameID != BuiltinRenderTextureType.CameraTarget)
				{
					RenderTextureDescriptor descriptor2 = descriptor;
					descriptor2.useMipMap = false;
					descriptor2.autoGenerateMips = false;
					descriptor2.bindMS = false;
					bool flag = descriptor2.msaaSamples > 1 && SystemInfo.supportsMultisampledTextures != 0;
					if (flag)
					{
						if (IsDepthPrimingEnabled(ref cameraData))
						{
							descriptor2.bindMS = true;
						}
						else
						{
							descriptor2.bindMS = !RenderingUtils.MultisampleDepthResolveSupported() || m_CopyDepthMode != CopyDepthMode.AfterTransparents;
						}
					}
					if (IsGLESDevice())
					{
						if (urpAsset.m_SupportsOpenGLESMS)
						{
							descriptor2.bindMS = flag;
						}
						else
						{
							descriptor2.bindMS = false;
						}
					}
					descriptor2.graphicsFormat = GraphicsFormat.None;
					descriptor2.depthStencilFormat = GraphicsFormat.D24_UNorm_S8_UInt;
					RenderingUtils.ReAllocateIfNeeded(ref depthAttachment, in descriptor2, FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, isLowRes ? "_LowResCameraDepthAttachment" : "_CameraDepthAttachment");
					cmd.SetGlobalTexture(depthAttachment.name, depthAttachment.nameID);
				}
			}
			context.ExecuteCommandBuffer(cmd);
			cmd.Clear();
		}

		private bool PlatformRequiresExplicitMsaaResolve()
		{
			if (WrappersManagerImpl.IsPatched(2532))
			{
				return WrappersManagerImpl.GetPatch(2532).__Gen_Wrap_0(this);
			}
			if (!SystemInfo.supportsMultisampleAutoResolve || !Application.isMobilePlatform)
			{
				return SystemInfo.graphicsDeviceType != GraphicsDeviceType.Metal;
			}
			return false;
		}

		private bool RequiresIntermediateColorTexture(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2531))
			{
				return WrappersManagerImpl.GetPatch(2531).__Gen_Wrap_76(this, ref cameraData);
			}
			if (cameraData.renderType == CameraRenderType.Base && !cameraData.resolveFinalTarget)
			{
				return true;
			}
			if (renderingModeActual == RenderingMode.Deferred)
			{
				return true;
			}
			bool isSceneViewCamera = cameraData.isSceneViewCamera;
			RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
			int msaaSamples = cameraTargetDescriptor.msaaSamples;
			bool flag = cameraData.imageScalingMode != ImageScalingMode.None;
			bool flag2 = cameraTargetDescriptor.dimension == TextureDimension.Tex2D;
			bool flag3 = msaaSamples > 1 && PlatformRequiresExplicitMsaaResolve();
			bool num = cameraData.targetTexture != null && !isSceneViewCamera;
			bool flag4 = cameraData.captureActions != null;
			bool flag5 = (((cameraData.postProcessEnabled && m_PostProcessPasses.isCreated) || cameraData.requiresOpaqueTexture) | flag3) || !cameraData.isDefaultViewport;
			if (num)
			{
				return flag5;
			}
			if (!(((flag5 | isSceneViewCamera | flag) || cameraData.isHdrEnabled || !flag2) | flag4))
			{
				return cameraData.requireSrgbConversion;
			}
			return true;
		}

		private bool CanCopyDepth(ref CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2491))
			{
				return WrappersManagerImpl.GetPatch(2491).__Gen_Wrap_76(this, ref cameraData);
			}
			bool flag = cameraData.cameraTargetDescriptor.msaaSamples > 1;
			bool flag2 = SystemInfo.copyTextureSupport != CopyTextureSupport.None;
			bool flag3 = RenderingUtils.SupportsRenderTextureFormat(RenderTextureFormat.Depth);
			bool flag4 = !flag && (flag3 | flag2);
			bool flag5 = flag && SystemInfo.supportsMultisampledTextures != 0;
			if (IsGLESDevice() & flag5)
			{
				return false;
			}
			return flag4 | flag5;
		}

		internal override void DisableLowResPass()
		{
			if (WrappersManagerImpl.IsPatched(2601))
			{
				WrappersManagerImpl.GetPatch(2601).__Gen_Wrap_1(this);
			}
			else
			{
				m_IsLowResPass = false;
			}
		}

		private void ReleaseIdleLowResTargets()
		{
			if (WrappersManagerImpl.IsPatched(2534))
			{
				WrappersManagerImpl.GetPatch(2534).__Gen_Wrap_1(this);
			}
			else if (m_LastLowResFrame >= 0 && Time.frameCount - m_LastLowResFrame > 60)
			{
				if (m_LowResColorBufferSystem.HasAllocatedBuffers || m_LowResDepthHandle != null)
				{
					m_LowResColorBufferSystem.ReleaseBuffers();
					m_LowResDepthHandle?.Release();
					m_LowResDepthHandle = null;
					Debug.Log($"[UniversalRenderer] LowRes 缓冲已连续 {Time.frameCount - m_LastLowResFrame} 帧未使用，释放");
				}
				m_LastLowResFrame = -1;
			}
		}

		internal override void SwapColorBuffer(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(2602))
			{
				WrappersManagerImpl.GetPatch(2602).__Gen_Wrap_38(this, cmd);
				return;
			}
			if (m_IsLowResPass)
			{
				m_LowResColorBufferSystem.Swap();
				ConfigureCameraTarget(m_LowResColorBufferSystem.GetBackBuffer(cmd), m_LowResDepthHandle);
				m_ActiveCameraColorAttachment = m_LowResColorBufferSystem.GetBackBuffer(cmd);
			}
			else
			{
				m_ColorBufferSystem.Swap();
				if (m_ActiveCameraDepthAttachment.nameID != BuiltinRenderTextureType.CameraTarget)
				{
					ConfigureCameraTarget(m_ColorBufferSystem.GetBackBuffer(cmd), m_ColorBufferSystem.GetBufferA());
				}
				else
				{
					ConfigureCameraColorTarget(m_ColorBufferSystem.GetBackBuffer(cmd));
				}
				m_ActiveCameraColorAttachment = m_ColorBufferSystem.GetBackBuffer(cmd);
			}
			cmd.SetGlobalTexture("_CameraColorTexture", m_ActiveCameraColorAttachment.nameID);
		}

		public override RTHandle GetCameraColorFrontBuffer(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(2604))
			{
				return WrappersManagerImpl.GetPatch(2604).__Gen_Wrap_34(this, cmd);
			}
			if (m_IsLowResPass)
			{
				return m_LowResColorBufferSystem.GetFrontBuffer(cmd);
			}
			return m_ColorBufferSystem.GetFrontBuffer(cmd);
		}

		public override RTHandle GetCameraColorBackBuffer(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(2605))
			{
				return WrappersManagerImpl.GetPatch(2605).__Gen_Wrap_34(this, cmd);
			}
			if (m_IsLowResPass)
			{
				return m_LowResColorBufferSystem.GetBackBuffer(cmd);
			}
			return m_ColorBufferSystem.GetBackBuffer(cmd);
		}

		internal override void EnableSwapBufferMSAA(bool enable)
		{
			if (WrappersManagerImpl.IsPatched(2606))
			{
				WrappersManagerImpl.GetPatch(2606).__Gen_Wrap_30(this, enable);
				return;
			}
			if (m_IsLowResPass)
			{
				m_LowResColorBufferSystem.EnableMSAA(enable);
			}
			m_ColorBufferSystem.EnableMSAA(enable);
		}

		private void CleanupRenderGraphResources()
		{
			if (WrappersManagerImpl.IsPatched(2484))
			{
				WrappersManagerImpl.GetPatch(2484).__Gen_Wrap_1(this);
				return;
			}
			m_RenderGraphCameraColorHandle?.Release();
			m_RenderGraphCameraDepthHandle?.Release();
		}

		internal static TextureHandle CreateRenderGraphTexture(RenderGraph renderGraph, RenderTextureDescriptor desc, string name, bool clear, FilterMode filterMode = FilterMode.Point, TextureWrapMode wrapMode = TextureWrapMode.Clamp)
		{
			if (WrappersManagerImpl.IsPatched(1894))
			{
				return WrappersManagerImpl.GetPatch(1894).__Gen_Wrap_598(renderGraph, desc, name, clear, filterMode, wrapMode);
			}
			TextureDesc desc2 = new TextureDesc(desc.width, desc.height);
			desc2.dimension = desc.dimension;
			desc2.clearBuffer = clear;
			desc2.bindTextureMS = desc.bindMS;
			desc2.colorFormat = desc.graphicsFormat;
			desc2.depthBufferBits = (DepthBits)desc.depthBufferBits;
			desc2.slices = desc.volumeDepth;
			desc2.msaaSamples = (MSAASamples)desc.msaaSamples;
			desc2.name = name;
			desc2.enableRandomWrite = false;
			desc2.filterMode = filterMode;
			desc2.wrapMode = wrapMode;
			return renderGraph.CreateTexture(in desc2);
		}

		private bool RequiresColorAndDepthTextures(out bool createColorTexture, out bool createDepthTexture, ref RenderingData renderingData, RenderPassInputSummary renderPassInputs)
		{
			if (WrappersManagerImpl.IsPatched(2607))
			{
				return WrappersManagerImpl.GetPatch(2607).__Gen_Wrap_834(this, out createColorTexture, out createDepthTexture, ref renderingData, renderPassInputs);
			}
			bool isPreviewCamera = renderingData.cameraData.isPreviewCamera;
			bool flag = renderingData.cameraData.requiresDepthTexture || renderPassInputs.requiresDepthTexture || m_DepthPrimingMode == DepthPrimingMode.Forced;
			bool flag2 = false;
			bool flag3 = flag && !CanCopyDepth(ref renderingData.cameraData);
			flag3 |= renderingData.cameraData.isSceneViewCamera;
			flag3 |= flag2;
			flag3 |= isPreviewCamera;
			flag3 |= renderPassInputs.requiresDepthPrepass;
			flag3 |= renderPassInputs.requiresNormalsTexture;
			createColorTexture = rendererFeatures.Count != 0 && m_IntermediateTextureMode == IntermediateTextureMode.Always && !isPreviewCamera;
			createColorTexture |= RequiresIntermediateColorTexture(ref renderingData.cameraData);
			createColorTexture &= !isPreviewCamera;
			createDepthTexture = flag && !flag3;
			createDepthTexture |= !renderingData.cameraData.resolveFinalTarget;
			createDepthTexture |= renderingModeActual == RenderingMode.Deferred && !useRenderPassEnabled;
			createDepthTexture |= m_DepthPrimingMode == DepthPrimingMode.Forced;
			if (SystemInfo.graphicsDeviceType != GraphicsDeviceType.Vulkan)
			{
				createColorTexture |= createDepthTexture;
			}
			bool flag4 = IsDepthPrimingEnabled(ref renderingData.cameraData);
			flag4 &= flag3 && (createDepthTexture | createColorTexture) && m_RenderingMode == RenderingMode.Forward && (renderingData.cameraData.renderType == CameraRenderType.Base || renderingData.cameraData.clearDepth);
			if (useRenderPassEnabled | flag4)
			{
				createColorTexture |= createDepthTexture;
			}
			if (renderingData.cameraData.renderType == CameraRenderType.Base)
			{
				bool flag5 = renderingData.cameraData.camera.sceneViewFilterMode == Camera.SceneViewFilterMode.ShowFiltered;
				bool flag6 = (createColorTexture | createDepthTexture) && !flag5;
				createDepthTexture = flag6;
			}
			return createColorTexture | createDepthTexture;
		}

		private void CreateRenderGraphCameraRenderTargets(RenderGraph renderGraph, ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2608))
			{
				WrappersManagerImpl.GetPatch(2608).__Gen_Wrap_507(this, renderGraph, context, ref renderingData);
				return;
			}
			ref CameraData cameraData = ref renderingData.cameraData;
			RenderTargetIdentifier rt = ((cameraData.targetTexture != null) ? new RenderTargetIdentifier(cameraData.targetTexture) : ((RenderTargetIdentifier)BuiltinRenderTextureType.CameraTarget));
			frameResources.backBufferColor = renderGraph.ImportBackbuffer(rt);
			RenderPassInputSummary renderPassInputs = GetRenderPassInputs(ref renderingData);
			bool createColorTexture = false;
			bool createDepthTexture = false;
			if (cameraData.renderType == CameraRenderType.Base)
			{
				m_UseIntermediateTexture = RequiresColorAndDepthTextures(out createColorTexture, out createDepthTexture, ref renderingData, renderPassInputs);
			}
			if (m_UseIntermediateTexture)
			{
				RenderTextureDescriptor descriptor = cameraData.cameraTargetDescriptor;
				descriptor.useMipMap = false;
				descriptor.autoGenerateMips = false;
				descriptor.depthBufferBits = 0;
				RenderingUtils.ReAllocateIfNeeded(ref m_RenderGraphCameraColorHandle, in descriptor, FilterMode.Bilinear, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraTargetAttachment");
			}
			if (m_UseIntermediateTexture)
			{
				RenderTextureDescriptor descriptor2 = cameraData.cameraTargetDescriptor;
				descriptor2.useMipMap = false;
				descriptor2.autoGenerateMips = false;
				descriptor2.bindMS = false;
				if (descriptor2.msaaSamples > 1 && SystemInfo.supportsMultisampledTextures != 0)
				{
					descriptor2.bindMS = true;
				}
				if (IsGLESDevice())
				{
					descriptor2.bindMS = false;
				}
				descriptor2.graphicsFormat = GraphicsFormat.None;
				descriptor2.depthStencilFormat = GraphicsFormat.D24_UNorm_S8_UInt;
				RenderingUtils.ReAllocateIfNeeded(ref m_RenderGraphCameraDepthHandle, in descriptor2, FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_CameraDepthAttachment");
			}
			if (m_UseIntermediateTexture)
			{
				frameResources.cameraDepth = renderGraph.ImportTexture(m_RenderGraphCameraDepthHandle);
				frameResources.cameraColor = renderGraph.ImportTexture(m_RenderGraphCameraColorHandle);
				if (frameResources.cameraColor.IsValid())
				{
					m_ActiveRenderGraphColor = frameResources.cameraColor;
					m_TargetIsBackbuffer = false;
				}
				if (frameResources.cameraDepth.IsValid())
				{
					m_ActiveRenderGraphDepth = frameResources.cameraDepth;
				}
			}
			else
			{
				m_ActiveRenderGraphColor = frameResources.backBufferColor;
				m_ActiveRenderGraphDepth = frameResources.backBufferColor;
				m_TargetIsBackbuffer = true;
			}
			m_RequiresMotionVectors = renderPassInputs.requiresMotionVectors && !cameraData.xr.enabled;
			if (m_RequiresMotionVectors)
			{
				RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor.graphicsFormat = GraphicsFormat.R16G16_SFloat;
				cameraTargetDescriptor.depthBufferBits = 0;
				cameraTargetDescriptor.msaaSamples = 1;
				frameResources.motionVectorColor = CreateRenderGraphTexture(renderGraph, cameraTargetDescriptor, "_MotionVectorTexture", clear: true);
				RenderTextureDescriptor cameraTargetDescriptor2 = cameraData.cameraTargetDescriptor;
				cameraTargetDescriptor2.graphicsFormat = GraphicsFormat.None;
				cameraTargetDescriptor2.depthBufferBits = ((cameraTargetDescriptor2.depthBufferBits != 0) ? cameraTargetDescriptor2.depthBufferBits : 32);
				cameraTargetDescriptor2.msaaSamples = 1;
				frameResources.motionVectorDepth = CreateRenderGraphTexture(renderGraph, cameraTargetDescriptor2, "_MotionVectorDepthTexture", clear: true);
			}
		}

		internal override void OnRecordRenderGraph(RenderGraph renderGraph, ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2609))
			{
				WrappersManagerImpl.GetPatch(2609).__Gen_Wrap_507(this, renderGraph, context, ref renderingData);
				return;
			}
			useRenderPassEnabled = false;
			CreateRenderGraphCameraRenderTargets(renderGraph, context, ref renderingData);
			SetupRenderGraphCameraProperties(renderGraph, ref renderingData, m_TargetIsBackbuffer);
			OnBeforeRendering(renderGraph, context, ref renderingData);
			OnMainRendering(renderGraph, context, ref renderingData);
			OnAfterRendering(renderGraph, context, ref renderingData);
		}

		internal override void OnFinishRenderGraphRendering(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2712))
			{
				WrappersManagerImpl.GetPatch(2712).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			if (renderingModeActual == RenderingMode.Deferred)
			{
				m_DeferredPass.OnCameraCleanup(renderingData.commandBuffer);
			}
			m_CopyDepthPass.OnCameraCleanup(renderingData.commandBuffer);
			m_DepthNormalPrepass.OnCameraCleanup(renderingData.commandBuffer);
		}

		private void OnBeforeRendering(RenderGraph renderGraph, ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2610))
			{
				WrappersManagerImpl.GetPatch(2610).__Gen_Wrap_507(this, renderGraph, context, ref renderingData);
				return;
			}
			bool flag = false;
			if (m_MainLightShadowCasterPass.Setup(ref renderingData))
			{
				flag = true;
				frameResources.mainShadowsTexture = m_MainLightShadowCasterPass.Render(renderGraph, ref renderingData);
			}
			if (m_AdditionalLightsShadowCasterPass.Setup(ref renderingData))
			{
				flag = true;
				frameResources.additionalShadowsTexture = m_AdditionalLightsShadowCasterPass.Render(renderGraph, ref renderingData);
			}
			if (flag)
			{
				SetupRenderGraphCameraProperties(renderGraph, ref renderingData, m_TargetIsBackbuffer);
			}
		}

		private void OnMainRendering(RenderGraph renderGraph, ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2629))
			{
				WrappersManagerImpl.GetPatch(2629).__Gen_Wrap_507(this, renderGraph, context, ref renderingData);
				return;
			}
			RTClearFlags rTClearFlags = RTClearFlags.None;
			if (renderingData.cameraData.renderType == CameraRenderType.Base)
			{
				rTClearFlags = RTClearFlags.All;
			}
			else if (renderingData.cameraData.clearDepth)
			{
				rTClearFlags = RTClearFlags.Depth;
			}
			if (rTClearFlags != RTClearFlags.None)
			{
				ClearTargetsPass.Render(renderGraph, this, rTClearFlags, renderingData.cameraData.backgroundColor);
			}
			RecordCustomRenderGraphPasses(renderGraph, context, ref renderingData, RenderPassEvent.BeforeRenderingPrePasses);
			m_DepthNormalPrepass.Render(renderGraph, out frameResources.cameraDepthTexture, out frameResources.cameraNormalsTexture, ref renderingData);
			m_DepthPrepass.Render(renderGraph, out frameResources.cameraDepthTexture, ref renderingData);
			if (m_PostProcessPasses.isCreated)
			{
				m_PostProcessPasses.colorGradingLutPass.Render(renderGraph, out frameResources.internalColorLut, ref renderingData);
			}
			if (renderingModeActual == RenderingMode.Deferred)
			{
				m_DeferredLights.Setup(m_AdditionalLightsShadowCasterPass);
				if (m_DeferredLights != null)
				{
					m_DeferredLights.UseRenderPass = false;
					m_DeferredLights.ResolveMixedLightingMode(ref renderingData);
					m_DeferredLights.IsOverlay = renderingData.cameraData.renderType == CameraRenderType.Overlay;
				}
				m_GBufferPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, ref renderingData, ref frameResources);
				m_GBufferCopyDepthPass.Render(renderGraph, out frameResources.cameraDepthTexture, in frameResources.cameraDepth, ref renderingData);
				m_DeferredPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, frameResources.gbuffer, ref renderingData);
				m_RenderOpaqueForwardOnlyPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, frameResources.mainShadowsTexture, frameResources.additionalShadowsTexture, ref renderingData);
			}
			else
			{
				m_RenderOpaqueForwardPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, frameResources.mainShadowsTexture, frameResources.additionalShadowsTexture, ref renderingData);
			}
			if (renderingData.cameraData.renderType == CameraRenderType.Base)
			{
				m_DrawSkyboxPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, ref renderingData);
			}
			m_CopyDepthPass.Render(renderGraph, out frameResources.cameraDepthTexture, in m_ActiveRenderGraphDepth, ref renderingData);
			Downsampling opaqueDownsampling = UniversalRenderPipeline.asset.opaqueDownsampling;
			m_CopyColorPass.Render(renderGraph, out frameResources.cameraOpaqueTexture, in m_ActiveRenderGraphColor, opaqueDownsampling, ref renderingData);
			if (m_RequiresMotionVectors)
			{
				m_MotionVectorPass.Render(renderGraph, ref frameResources.cameraDepth, in frameResources.motionVectorColor, in frameResources.motionVectorDepth, ref renderingData);
			}
			m_RenderTransparentForwardPass.m_ShouldTransparentsReceiveShadows = !m_TransparentSettingsPass.Setup(ref renderingData);
			m_RenderTransparentForwardPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, frameResources.mainShadowsTexture, frameResources.additionalShadowsTexture, ref renderingData);
			m_OnRenderObjectCallbackPass.Render(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, ref renderingData);
		}

		private void OnAfterRendering(RenderGraph renderGraph, ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2705))
			{
				WrappersManagerImpl.GetPatch(2705).__Gen_Wrap_507(this, renderGraph, context, ref renderingData);
				return;
			}
			bool flag = DebugDisplaySettings<UniversalRenderPipelineDebugDisplaySettings>.Instance.renderingSettings.sceneOverrideMode == DebugSceneOverrideMode.None;
			if (flag)
			{
				DrawRenderGraphGizmos(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, GizmoSubset.PreImageEffects, ref renderingData);
			}
			if (flag)
			{
				DrawRenderGraphGizmos(renderGraph, m_ActiveRenderGraphColor, m_ActiveRenderGraphDepth, GizmoSubset.PostImageEffects, ref renderingData);
			}
			if (!m_TargetIsBackbuffer && renderingData.cameraData.resolveFinalTarget)
			{
				m_FinalBlitPass.Render(renderGraph, ref renderingData, frameResources.cameraColor, frameResources.backBufferColor, frameResources.overlayUITexture);
			}
		}

		public int <>iFixBaseProxy_SupportedCameraStackingTypes()
		{
			return base.SupportedCameraStackingTypes();
		}

		public void <>iFixBaseProxy_Dispose(bool P0)
		{
			base.Dispose(P0);
		}

		public void <>iFixBaseProxy_ReleaseRenderTargets()
		{
			base.ReleaseRenderTargets();
		}

		public void <>iFixBaseProxy_SetupLights(ScriptableRenderContext P0, ref RenderingData P1)
		{
			base.SetupLights(P0, ref P1);
		}

		public void <>iFixBaseProxy_SetupCullingParameters(ref ScriptableCullingParameters P0, ref CameraData P1)
		{
			base.SetupCullingParameters(ref P0, ref P1);
		}

		public void <>iFixBaseProxy_FinishRendering(CommandBuffer P0)
		{
			base.FinishRendering(P0);
		}

		public void <>iFixBaseProxy_DisableLowResPass()
		{
			base.DisableLowResPass();
		}

		public void <>iFixBaseProxy_SwapColorBuffer(CommandBuffer P0)
		{
			base.SwapColorBuffer(P0);
		}

		public RTHandle <>iFixBaseProxy_GetCameraColorFrontBuffer(CommandBuffer P0)
		{
			return base.GetCameraColorFrontBuffer(P0);
		}

		public RTHandle <>iFixBaseProxy_GetCameraColorBackBuffer(CommandBuffer P0)
		{
			return base.GetCameraColorBackBuffer(P0);
		}

		public void <>iFixBaseProxy_EnableSwapBufferMSAA(bool P0)
		{
			base.EnableSwapBufferMSAA(P0);
		}

		public void <>iFixBaseProxy_OnRecordRenderGraph(RenderGraph P0, ScriptableRenderContext P1, ref RenderingData P2)
		{
			base.OnRecordRenderGraph(P0, P1, ref P2);
		}

		public void <>iFixBaseProxy_OnFinishRenderGraphRendering(ScriptableRenderContext P0, ref RenderingData P1)
		{
			base.OnFinishRenderGraphRendering(P0, ref P1);
		}
	}
}
