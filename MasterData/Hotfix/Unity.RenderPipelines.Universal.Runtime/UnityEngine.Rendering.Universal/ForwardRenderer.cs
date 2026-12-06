using System.Collections.Generic;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Rendering.Universal;

public sealed class ForwardRenderer : ScriptableRenderer
{
	private const int k_DepthStencilBufferBits = 32;

	private const string k_CreateCameraTextures = "Create Camera Texture";

	private ColorGradingLutPass m_ColorGradingLutPass;

	private MainLightShadowCasterPass m_MainLightShadowCasterPass;

	private AdditionalLightsShadowCasterPass m_AdditionalLightsShadowCasterPass;

	private TAASetupPass m_TAASetupPassOpaque;

	private DrawObjectsPass m_RenderOpaqueForwardPass;

	private DrawSkyboxPass m_DrawSkyboxPass;

	private TransparentBlitPass m_TransparentBlitPass;

	private CopyDepthPass m_CopyDepthPass;

	private CopyColorPass m_CopyColorPass;

	private OpaquePostProcessPass m_OpaquePostProcessPass;

	private TAASetupPass m_TAASetupPassTransparent;

	private TransparentSettingsPass m_TransparentSettingsPass;

	private DrawObjectsPass m_RenderSceneTransparentForwardPass;

	private DepthScanRenderPass m_DepthScanRenderPass;

	private DrawObjectsPass m_RenderEffectTransparentForwardPass;

	private PostProcessMaskPass m_PostProcessMaskPass;

	private InvokeOnRenderObjectCallbackPass m_OnRenderObjectCallbackPass;

	private PostProcessPass m_PostProcessPass;

	private PostProcessPass m_FinalPostProcessPass;

	private FinalBlitPass m_FinalBlitPass;

	private CapturePass m_CapturePass;

	private DepthOnlyPass m_PreDepthPass;

	private PostResolvePass m_PostResolvePass;

	private FxDistortionRenderPass m_FxDistortionRenderPass;

	private ContourLineRenderPass m_ContourLineRenderPass;

	private SetVolumeGlobalParamsPass m_SetVolumeGlobalParamsOpaquePass;

	private SetVolumeGlobalParamsPass m_SetVolumeGlobalParamsTransparentPass;

	private FogOfWarRenderPass m_FogOfWarRenderPass;

	private DarKovFogOfWarRenderPass m_DarKovFogOfWarRenderPass;

	private ScreenSpaceOutlinePass m_ScreenSpaceOutlinePass;

	private RenderTargetHandle m_ActiveCameraColorAttachment;

	private RenderTargetHandle m_ActiveCameraColorAttachmentExt;

	private RenderTargetHandle m_ActiveCameraDepthAttachment;

	private RenderTargetHandle m_CameraColorAttachment;

	private RenderTargetHandle m_CameraColorAttachmentExt;

	private RenderTargetHandle m_CameraDepthAttachment;

	private RenderTargetHandle m_CameraMotionVectorAttachment;

	private RenderTargetHandle m_VarResColorAttachment = RenderTargetHandle.CameraTarget;

	private RenderTargetHandle m_VarResDepthAttachment = RenderTargetHandle.CameraTarget;

	private RenderTargetHandle m_DepthTexture;

	private RenderTargetHandle m_ColorTexture;

	private RenderTargetHandle m_ColorTextureExt;

	private RenderTargetHandle m_overlayCameraColorTexture;

	private RenderTargetHandle m_overlayCameraDepthTexture;

	private RenderTargetHandle m_AfterPostProcessColor;

	private RenderTargetHandle m_ColorGradingLut;

	private RenderTargetHandle m_PostProcessMask;

	private ForwardLights m_ForwardLights;

	private StencilState m_DefaultStencilState;

	private Material m_BlitMaterial;

	private Material m_TransparentBlitMaterial;

	private Material m_CopyDepthMaterial;

	private Material m_SamplingMaterial;

	private Material m_ScreenspaceShadowsMaterial;

	private Material m_CameraAttachmentBlitMaterial;

	private Material m_ContourBlit;

	private Material m_DepthScanMaterial;

	private Material m_TemporalAntiAliasingMaterial;

	private Material m_ResolveMaterial;

	private Material m_FogOfWarMaterial;

	private Material m_IDMaskMaterial;

	private Material m_CharacterRimLightMaterial;

	private Material m_DarKovFogOfWarMaterial;

	public Material m_GaussianBlurMaterial;

	private Material m_ClearMrtMaterial;

	private ForwardRendererData.OffScreenDrawBehavior m_OffScreenDrawBehavior;

	private LayerMask m_opaqueLayerMask;

	private LayerMask m_transparentLayerMask;

	private ResolutionQuality m_ResQuality;

	private CameraRenderType m_renderType;

	private bool m_HasTAA;

	private bool m_HasMotionVector;

	public bool supportVolumetricFog;

	private bool m_NeedStencilInTransparentPass;

	public bool EnableDepthOnlyPass;

	private bool EnableOpenGLES3;

	public ForwardRendererData m_ForwardRendererData;

	public RenderTargetHandle activeCameraColorAttachment => m_ActiveCameraColorAttachment;

	public RenderTargetHandle activeCameraColorAttachmentExt => m_ActiveCameraColorAttachmentExt;

	public RenderTargetHandle activeCameraDepthAttachment => m_ActiveCameraDepthAttachment;

	public RenderTargetHandle activeCameraMotionVectorAttchment => m_CameraMotionVectorAttachment;

	public RenderTargetHandle VarResColorAttachment => m_VarResColorAttachment;

	public RenderTargetHandle VarResDepthAttachment => m_VarResDepthAttachment;

	public RenderTargetHandle DepthTexture => m_DepthTexture;

	public RenderTargetHandle ColorTexture => m_ColorTexture;

	public RenderTargetHandle ColorTextureExt => m_ColorTextureExt;

	public RenderTargetHandle OverlayCameraColorTexture => m_overlayCameraColorTexture;

	public RenderTargetHandle OverlayCameraDepthTexture => m_overlayCameraDepthTexture;

	public Material CopyDepthMaterial => m_CopyDepthMaterial;

	public Material MatContourBlit => m_ContourBlit;

	public Material ClearMrtMaterial => m_ClearMrtMaterial;

	public Material IDMaskMaterial => m_IDMaskMaterial;

	public Material CharacterRimLightMaterial => m_CharacterRimLightMaterial;

	public ResolutionQuality ResQuality => m_ResQuality;

	public CameraRenderType RenderType => m_renderType;

	public bool HasTAA => m_HasTAA;

	public bool NeedStencilInTransparentPass => m_NeedStencilInTransparentPass;

	public ForwardRenderer(ForwardRendererData data)
		: base(data)
	{
		m_MultiRenderTarget = data.MultiRenderTarget;
		m_MobilePlatform = data.MobileTarget;
		m_ForwardRendererData = data;
		if (m_MobilePlatform)
		{
			ForwardRendererMobile(data);
		}
		else
		{
			ForwardRendererConsole(data);
		}
	}

	protected override void Dispose(bool disposing)
	{
		m_ScreenSpaceOutlinePass?.Dispose();
		if (m_OpaquePostProcessPass != null)
		{
			m_OpaquePostProcessPass.Cleanup();
		}
		m_PostProcessPass.Cleanup();
		m_DarKovFogOfWarRenderPass.Dispose();
		CoreUtils.Destroy(m_BlitMaterial);
		CoreUtils.Destroy(m_CopyDepthMaterial);
		CoreUtils.Destroy(m_SamplingMaterial);
		CoreUtils.Destroy(m_ScreenspaceShadowsMaterial);
		CoreUtils.Destroy(m_GaussianBlurMaterial);
		CoreUtils.Destroy(m_DepthScanMaterial);
		CoreUtils.Destroy(m_FogOfWarMaterial);
		CoreUtils.Destroy(m_DarKovFogOfWarMaterial);
		base.Dispose(disposing);
	}

	public void ForwardRendererConsole(ForwardRendererData data)
	{
		m_BlitMaterial = CoreUtils.CreateEngineMaterial(data.shaders.blitPS);
		m_TransparentBlitMaterial = CoreUtils.CreateEngineMaterial(data.shaders.TransparentBlitPS);
		m_CameraAttachmentBlitMaterial = CoreUtils.CreateEngineMaterial(data.shaders.CameraAttachmentBlitPS);
		m_CopyDepthMaterial = CoreUtils.CreateEngineMaterial(data.shaders.copyDepthPS);
		m_SamplingMaterial = CoreUtils.CreateEngineMaterial(data.shaders.samplingPS);
		m_ScreenspaceShadowsMaterial = CoreUtils.CreateEngineMaterial(data.shaders.screenSpaceShadowPS);
		m_GaussianBlurMaterial = CoreUtils.CreateEngineMaterial(data.shaders.gaussianBlurShader);
		m_ContourBlit = CoreUtils.CreateEngineMaterial(data.shaders.contourBlitShader);
		m_DepthScanMaterial = CoreUtils.CreateEngineMaterial(data.shaders.depthScanShader);
		m_FogOfWarMaterial = CoreUtils.CreateEngineMaterial(data.shaders.fogOfWarShader);
		m_DarKovFogOfWarMaterial = CoreUtils.CreateEngineMaterial(data.shaders.darKovFogOfWarShader);
		m_IDMaskMaterial = CoreUtils.CreateEngineMaterial(data.shaders.IDMaskShader);
		m_CharacterRimLightMaterial = CoreUtils.CreateEngineMaterial(data.shaders.CharacterRimLightShader);
		m_TemporalAntiAliasingMaterial = CoreUtils.CreateEngineMaterial(data.shaders.temporalAntiAliasingShader);
		StencilStateData defaultStencilState = data.defaultStencilState;
		m_DefaultStencilState = StencilState.defaultValue;
		m_DefaultStencilState.enabled = defaultStencilState.overrideStencilState;
		m_DefaultStencilState.SetCompareFunction(defaultStencilState.stencilCompareFunction);
		m_DefaultStencilState.SetPassOperation(defaultStencilState.passOperation);
		m_DefaultStencilState.SetFailOperation(defaultStencilState.failOperation);
		m_DefaultStencilState.SetZFailOperation(defaultStencilState.zFailOperation);
		m_OffScreenDrawBehavior = data.offscreenDrawBehavior;
		m_MainLightShadowCasterPass = new MainLightShadowCasterPass(RenderPassEvent.BeforeRenderingShadows);
		m_AdditionalLightsShadowCasterPass = new AdditionalLightsShadowCasterPass(RenderPassEvent.BeforeRenderingShadows);
		m_opaqueLayerMask = data.opaqueLayerMask;
		m_ColorGradingLutPass = new ColorGradingLutPass(RenderPassEvent.BeforeRenderingPrepasses, data.postProcessData);
		m_TAASetupPassOpaque = new TAASetupPass("TAA Setup Pass Opaque", opaque: true, RenderPassEvent.AfterRenderingPrePasses);
		m_RenderOpaqueForwardPass = new DrawObjectsPass("Render Opaques Pass", opaque: true, RenderPassEvent.BeforeRenderingOpaques, RenderQueueRange.opaque, m_opaqueLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
		m_DrawSkyboxPass = new DrawSkyboxPass(RenderPassEvent.BeforeRenderingSkybox);
		m_CopyDepthPass = new CopyDepthPass(RenderPassEvent.CopyDepth, m_CopyDepthMaterial);
		m_CopyColorPass = new CopyColorPass(RenderPassEvent.CopyColor, m_SamplingMaterial);
		m_OpaquePostProcessPass = new OpaquePostProcessPass(RenderPassEvent.BeforeRenderingOpaquePostProcessing, data.postProcessData, m_BlitMaterial);
		m_TAASetupPassTransparent = new TAASetupPass("TAA Setup Pass Opaque", opaque: false, RenderPassEvent.AfterRenderingOpaquePostProcessing);
		m_TransparentSettingsPass = new TransparentSettingsPass(RenderPassEvent.BeforeRenderingTransparents, data.shadowTransparentReceive);
		m_transparentLayerMask = data.transparentLayerMask;
		RenderQueueRange renderQueueRange = new RenderQueueRange(2501, 2999);
		m_RenderSceneTransparentForwardPass = new DrawObjectsPass("Render Scene Transparents Pass", opaque: false, (RenderPassEvent)451, renderQueueRange, m_transparentLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
		m_DepthScanRenderPass = new DepthScanRenderPass((RenderPassEvent)452, m_DepthScanMaterial);
		RenderQueueRange renderQueueRange2 = new RenderQueueRange(3000, 5000);
		m_RenderEffectTransparentForwardPass = new DrawObjectsPass("Render Effect Transparents Pass", opaque: false, (RenderPassEvent)453, renderQueueRange2, m_transparentLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
		m_TransparentBlitPass = new TransparentBlitPass(RenderPassEvent.BeforeRenderingPostProcessing, m_TransparentBlitMaterial);
		m_PostProcessMaskPass = new PostProcessMaskPass("PostProcessMask Pass", (RenderPassEvent)454);
		m_OnRenderObjectCallbackPass = new InvokeOnRenderObjectCallbackPass(RenderPassEvent.AfterRenderingTransparents);
		m_FxDistortionRenderPass = new FxDistortionRenderPass(data.MobileTarget);
		m_ContourLineRenderPass = new ContourLineRenderPass();
		m_FogOfWarRenderPass = new FogOfWarRenderPass(RenderPassEvent.BeforeRenderingPostProcessing, m_FogOfWarMaterial);
		m_DarKovFogOfWarRenderPass = new DarKovFogOfWarRenderPass(RenderPassEvent.BeforeRenderingPostProcessing, m_DarKovFogOfWarMaterial);
		m_PostProcessPass = new PostProcessPass(RenderPassEvent.BeforeRenderingPostProcessing, data.postProcessData, m_BlitMaterial, m_CameraAttachmentBlitMaterial);
		m_CapturePass = new CapturePass(RenderPassEvent.AfterRendering);
		m_FinalPostProcessPass = new PostProcessPass(RenderPassEvent.AfterRenderingPostProcessing, data.postProcessData, m_BlitMaterial);
		m_FinalBlitPass = new FinalBlitPass((RenderPassEvent)1001, m_CameraAttachmentBlitMaterial);
		m_CameraColorAttachment.Init("_CameraColorAttachment");
		m_CameraColorAttachmentExt.Init("_CameraColorAttachmentExt");
		m_CameraDepthAttachment.Init("_CameraDepthAttachment");
		m_CameraMotionVectorAttachment.Init("_CameraMotionVectorAttachment");
		m_DepthTexture.Init("_CameraDepthTexture");
		m_ColorTexture.Init("_CameraColorTexture");
		m_AfterPostProcessColor.Init("_AfterPostProcessTexture");
		m_ColorGradingLut.Init("_InternalGradingLut");
		m_PostProcessMask.Init("_PostProcessMask");
		m_overlayCameraColorTexture = RenderTargetHandle.CameraTarget;
		m_overlayCameraDepthTexture = RenderTargetHandle.CameraTarget;
		m_ForwardLights = new ForwardLights();
		supportedRenderingFeatures = new RenderingFeatures
		{
			cameraStacking = true
		};
		m_MRTFormat = RenderTextureFormat.ARGB32;
		m_SetVolumeGlobalParamsOpaquePass = new SetVolumeGlobalParamsPass(isTransparent: false, mobilePlatform: false);
		m_SetVolumeGlobalParamsTransparentPass = new SetVolumeGlobalParamsPass(isTransparent: true, mobilePlatform: false);
	}

	public void SetupConsole(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		Camera camera = renderingData.cameraData.camera;
		ref CameraData cameraData = ref renderingData.cameraData;
		RenderTextureDescriptor baseDescriptor = renderingData.cameraData.cameraTargetDescriptor;
		m_ResQuality = cameraData.resolutionQuality;
		bool flag = cameraData.renderType != CameraRenderType.Overlay && cameraData.renderType != CameraRenderType.CustomUILinear && cameraData.renderType != CameraRenderType.CustomUIGamma;
		bool flag2 = flag && DepthScanManager.instance != null && DepthScanManager.instance.Active();
		if (cameraData.targetTexture != null && (cameraData.targetTexture.format == RenderTextureFormat.Depth || cameraData.targetTexture.format == RenderTextureFormat.Shadowmap))
		{
			m_ActiveCameraColorAttachment = RenderTargetHandle.CameraTarget;
			m_ActiveCameraColorAttachmentExt = RenderTargetHandle.CameraTarget;
			m_ActiveCameraDepthAttachment = RenderTargetHandle.CameraTarget;
			ConfigureCameraTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget);
			if (ForwardRendererData.OffScreenDrawBehavior.DrawRenderFeature == (ForwardRendererData.OffScreenDrawBehavior.DrawRenderFeature & m_OffScreenDrawBehavior))
			{
				for (int i = 0; i < rendererFeatures.Count; i++)
				{
					if (rendererFeatures.get_Item(i).isActive)
					{
						rendererFeatures.get_Item(i).AddRenderPasses(this, ref renderingData);
						if (rendererFeatures.get_Item(i).MainRenderPass != null)
						{
							rendererFeatures.get_Item(i).MainRenderPass.SupportMotionVector = m_HasMotionVector;
							rendererFeatures.get_Item(i).MainRenderPass.SupportTAA = m_HasTAA;
						}
					}
				}
			}
			if (ForwardRendererData.OffScreenDrawBehavior.DrawDefaultPass == (ForwardRendererData.OffScreenDrawBehavior.DrawDefaultPass & m_OffScreenDrawBehavior))
			{
				EnqueuePass(m_RenderOpaqueForwardPass);
				EnqueuePass(m_DrawSkyboxPass);
				EnqueuePass(m_RenderSceneTransparentForwardPass);
			}
			return;
		}
		bool postProcessEnabled = cameraData.postProcessEnabled;
		bool flag3 = postProcessEnabled;
		bool anyPostProcessingEnabled = renderingData.anyPostProcessingEnabled;
		_ = UniversalRenderPipeline.asset.postProcessingFeatureSet;
		bool flag4 = anyPostProcessingEnabled && cameraData.renderType == CameraRenderType.Base;
		bool isSceneViewCamera = cameraData.isSceneViewCamera;
		bool hasTAA = m_HasTAA;
		bool flag5 = flag;
		bool flag6 = cameraData.requiresDepthTexture && baseDescriptor.depthBufferBits > 0;
		bool requiresDepthTextureForOpaquePostFX = cameraData.requiresDepthTextureForOpaquePostFX;
		bool requiresDepthTextureForPostFX = cameraData.requiresDepthTextureForPostFX;
		bool requiresDepthTextureForSucceedingOperation = cameraData.requiresDepthTextureForSucceedingOperation;
		bool flag7 = isSceneViewCamera | flag6 | requiresDepthTextureForOpaquePostFX | requiresDepthTextureForPostFX | requiresDepthTextureForSucceedingOperation;
		flag7 |= flag2;
		flag7 |= hasTAA;
		bool isStereoEnabled = cameraData.isStereoEnabled;
		bool flag8 = (supportVolumetricFog = m_MainLightShadowCasterPass.Setup(ref renderingData));
		bool flag9 = m_AdditionalLightsShadowCasterPass.Setup(ref renderingData);
		bool flag10 = m_TransparentSettingsPass.Setup(ref renderingData);
		bool useVirtualBackbuffer = renderingData.useVirtualBackbuffer;
		bool flag11 = false;
		bool flag12 = RequiresIntermediateColorTexture(ref renderingData, baseDescriptor) || (rendererFeatures.Count != 0 && !flag11);
		m_renderType = cameraData.renderType;
		if (cameraData.renderType == CameraRenderType.Base)
		{
			m_ActiveCameraColorAttachment = (flag12 ? m_CameraColorAttachment : RenderTargetHandle.CameraTarget);
			m_ActiveCameraDepthAttachment = m_CameraDepthAttachment;
			bool num = flag12 | flag7;
			if (num)
			{
				CreateCameraRenderTarget(context, ref renderingData.cameraData);
			}
			int msaaSamples = (num ? 1 : baseDescriptor.msaaSamples);
			if (Camera.main == camera && camera.cameraType == CameraType.Game && cameraData.targetTexture == null)
			{
				SetupBackbufferFormat(msaaSamples, isStereoEnabled);
			}
		}
		else if (cameraData.renderType == CameraRenderType.Overlay)
		{
			m_ActiveCameraColorAttachment = m_CameraColorAttachment;
			m_ActiveCameraDepthAttachment = m_CameraDepthAttachment;
			m_ActiveCameraColorAttachmentExt = m_CameraColorAttachmentExt;
		}
		else if (cameraData.renderType == CameraRenderType.CustomUIGamma)
		{
			m_ActiveCameraColorAttachment = RenderTargetHandle.VirtualColorCameraTarget;
			m_ActiveCameraDepthAttachment = RenderTargetHandle.VirtualDepthCameraTarget;
		}
		else
		{
			m_ActiveCameraColorAttachment = RenderTargetHandle.CameraTarget;
			m_ActiveCameraDepthAttachment = RenderTargetHandle.CameraTarget;
			m_ActiveCameraColorAttachmentExt = RenderTargetHandle.CameraTarget;
		}
		ConfigureCameraTarget(m_ActiveCameraColorAttachment.Identifier(), m_ActiveCameraDepthAttachment.Identifier());
		for (int j = 0; j < rendererFeatures.Count; j++)
		{
			if (rendererFeatures.get_Item(j).isActive)
			{
				rendererFeatures.get_Item(j).AddRenderPasses(this, ref renderingData);
				if (rendererFeatures.get_Item(j).MainRenderPass != null)
				{
					rendererFeatures.get_Item(j).MainRenderPass.SupportMotionVector = m_HasMotionVector;
					rendererFeatures.get_Item(j).MainRenderPass.SupportTAA = m_HasTAA;
				}
			}
		}
		for (int num2 = activeRenderPassQueue.Count - 1; num2 >= 0; num2--)
		{
			if (activeRenderPassQueue.get_Item(num2) == null)
			{
				activeRenderPassQueue.RemoveAt(num2);
			}
		}
		bool flag13 = activeRenderPassQueue.Find((ScriptableRenderPass x) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ != /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}) != null;
		if (flag8)
		{
			EnqueuePass(m_MainLightShadowCasterPass);
		}
		if (flag9)
		{
			EnqueuePass(m_AdditionalLightsShadowCasterPass);
		}
		if (flag4)
		{
			m_ColorGradingLutPass.Setup(in m_ColorGradingLut);
			EnqueuePass(m_ColorGradingLutPass);
		}
		if (m_HasTAA)
		{
			m_TAASetupPassOpaque.renderer = this;
			EnqueuePass(m_TAASetupPassOpaque);
			m_TAASetupPassOpaque.SupportMotionVector = m_HasMotionVector;
		}
		if ((int)m_opaqueLayerMask != 0)
		{
			EnqueuePass(m_RenderOpaqueForwardPass);
			m_RenderOpaqueForwardPass.SupportTAA = m_HasTAA;
			m_RenderOpaqueForwardPass.SupportMotionVector = m_HasMotionVector;
		}
		if ((camera.clearFlags == CameraClearFlags.Skybox && RenderSettings.skybox != null) & flag)
		{
			EnqueuePass(m_DrawSkyboxPass);
		}
		if (flag)
		{
			EnqueuePass(m_OnRenderObjectCallbackPass);
		}
		if (flag7)
		{
			m_CopyDepthPass.Setup(m_ActiveCameraDepthAttachment, m_DepthTexture);
			EnqueuePass(m_CopyDepthPass);
		}
		if (renderingData.cameraData.requiresOpaqueTexture && !flag3)
		{
			Downsampling opaqueDownsampling = UniversalRenderPipeline.asset.opaqueDownsampling;
			m_CopyColorPass.Setup(m_ActiveCameraColorAttachment, m_ColorTexture, opaqueDownsampling);
			EnqueuePass(m_CopyColorPass);
		}
		if (((int)m_opaqueLayerMask != 0 || (int)m_transparentLayerMask != 0) && ((cameraData.renderType != CameraRenderType.CustomUILinear) & postProcessEnabled))
		{
			EnqueuePass(m_ContourLineRenderPass);
			EnqueuePass(m_FxDistortionRenderPass);
		}
		if (flag3)
		{
			_ = RenderTargetHandle.CameraTarget;
			if (flag7)
			{
				_ = m_DepthTexture;
			}
			if (m_OpaquePostProcessPass.Setup(in baseDescriptor, in m_ActiveCameraColorAttachment, in m_DepthTexture, in m_ActiveCameraColorAttachmentExt))
			{
				EnqueuePass(m_OpaquePostProcessPass);
			}
			if (renderingData.cameraData.requiresOpaqueTexture)
			{
				m_CopyColorPass.Setup(m_ActiveCameraColorAttachment, m_ColorTexture, UniversalRenderPipeline.asset.opaqueDownsampling);
				EnqueuePass(m_CopyColorPass);
			}
		}
		if (m_HasTAA)
		{
			EnqueuePass(m_TAASetupPassTransparent);
			m_TAASetupPassOpaque.SupportMotionVector = m_HasMotionVector;
		}
		if (flag10)
		{
			EnqueuePass(m_TransparentSettingsPass);
		}
		if ((int)m_transparentLayerMask != 0)
		{
			m_RenderSceneTransparentForwardPass.renderer = this;
			m_RenderSceneTransparentForwardPass.SetResolutionParams(m_TransparentBlitMaterial, m_CopyDepthMaterial, cameraData.resolutionQuality);
			EnqueuePass(m_RenderSceneTransparentForwardPass);
			m_RenderSceneTransparentForwardPass.SupportMotionVector = m_HasMotionVector;
			m_RenderSceneTransparentForwardPass.SupportTAA = m_HasTAA;
			m_RenderEffectTransparentForwardPass.renderer = this;
			m_RenderEffectTransparentForwardPass.SetResolutionParams(m_TransparentBlitMaterial, m_CopyDepthMaterial, cameraData.resolutionQuality);
			EnqueuePass(m_RenderEffectTransparentForwardPass);
			m_RenderEffectTransparentForwardPass.SupportMotionVector = m_HasMotionVector;
			m_RenderEffectTransparentForwardPass.SupportTAA = m_HasTAA;
		}
		if (flag2)
		{
			m_DepthScanRenderPass.Setup(DepthScanManager.instance);
			EnqueuePass(m_DepthScanRenderPass);
		}
		if (hasTAA)
		{
			m_FogOfWarRenderPass.Setup(in m_ActiveCameraColorAttachment, in m_ActiveCameraDepthAttachment);
			EnqueuePass(m_FogOfWarRenderPass);
		}
		if (flag5)
		{
			m_DarKovFogOfWarRenderPass.Setup(in m_ActiveCameraColorAttachment);
			EnqueuePass(m_DarKovFogOfWarRenderPass);
		}
		if (cameraData.resolutionQuality != ResolutionQuality.Full)
		{
			m_TransparentBlitPass.Setup(m_ActiveCameraColorAttachment, m_ActiveCameraDepthAttachment, m_VarResColorAttachment);
			EnqueuePass(m_TransparentBlitPass);
		}
		VolumeStack stack = VolumeManager.instance.stack;
		if (stack.GetComponent<GenerateMask>().IsActive())
		{
			m_PostProcessMaskPass.Setup(in m_PostProcessMask, stack.GetComponent<GenerateMask>().passNames.value, stack.GetComponent<GenerateMask>().layerMask.value);
			EnqueuePass(m_PostProcessMaskPass);
		}
		bool lastCamera = renderingData.lastCamera;
		bool flag14 = (renderingData.cameraData.captureActions != null) & lastCamera;
		bool flag15 = (anyPostProcessingEnabled & lastCamera) && (renderingData.cameraData.antialiasing == AntialiasingMode.FastApproximateAntialiasing || stack.GetComponent<Crack>().IsActive() || stack.GetComponent<FidelityFXSuperResolution>().IsActive() || stack.GetComponent<BarrelDistortion>().IsActive() || stack.GetComponent<SplitScreen>().IsActive());
		bool flag16 = flag14 | flag13 | flag15;
		RenderTargetHandle colorSource;
		int num3;
		RenderTargetHandle renderTargetHandle3;
		if (lastCamera)
		{
			if (postProcessEnabled)
			{
				RenderTargetHandle renderTargetHandle = ((useVirtualBackbuffer && cameraData.renderType != CameraRenderType.CustomUIGamma) ? RenderTargetHandle.VirtualColorCameraTarget : RenderTargetHandle.CameraTarget);
				RenderTargetHandle colorDestination = (flag16 ? m_AfterPostProcessColor : renderTargetHandle);
				RenderTargetHandle renderTargetHandle2 = ((useVirtualBackbuffer && cameraData.renderType != CameraRenderType.CustomUIGamma) ? RenderTargetHandle.VirtualDepthCameraTarget : RenderTargetHandle.CameraTarget);
				RenderTargetHandle depthDestination = (flag16 ? m_AfterPostProcessColor : renderTargetHandle2);
				bool enableSRGBConversion = !flag16 && !(m_ActiveCameraColorAttachment != renderTargetHandle);
				m_PostProcessPass.SupportMotionVector = m_HasMotionVector;
				m_PostProcessPass.Setup(in baseDescriptor, FetchColor0Target(), in colorDestination, flag7 ? FetchDepthTarget() : RenderTargetHandle.CameraTarget, in depthDestination, FetchColor1Target(), in m_ColorGradingLut, in m_PostProcessMask, flag15, enableSRGBConversion);
				EnqueuePass(m_PostProcessPass);
			}
			colorSource = (postProcessEnabled ? m_AfterPostProcessColor : FetchColor0Target());
			if (flag15)
			{
				RenderTargetHandle colorDestination2 = ((useVirtualBackbuffer && cameraData.renderType != CameraRenderType.CustomUIGamma) ? RenderTargetHandle.VirtualColorCameraTarget : RenderTargetHandle.CameraTarget);
				RenderTargetHandle depthDestination2 = ((useVirtualBackbuffer && cameraData.renderType != CameraRenderType.CustomUIGamma) ? RenderTargetHandle.VirtualDepthCameraTarget : RenderTargetHandle.CameraTarget);
				m_FinalPostProcessPass.SetupFinalPass(in baseDescriptor, in colorSource, in colorDestination2, flag7 ? FetchDepthTarget() : RenderTargetHandle.CameraTarget, in depthDestination2);
				EnqueuePass(m_FinalPostProcessPass);
			}
			if (renderingData.cameraData.captureActions != null)
			{
				RenderTargetHandle colorHandle = (postProcessEnabled ? m_AfterPostProcessColor : FetchColor0Target());
				m_CapturePass.Setup(colorHandle);
				EnqueuePass(m_CapturePass);
			}
			if (flag15 || (postProcessEnabled && !flag13 && !flag14) || m_ActiveCameraColorAttachment == RenderTargetHandle.CameraTarget)
			{
				return;
			}
			if (useVirtualBackbuffer)
			{
				num3 = ((cameraData.renderType != CameraRenderType.CustomUIGamma) ? 1 : 0);
				if (num3 != 0)
				{
					renderTargetHandle3 = RenderTargetHandle.VirtualColorCameraTarget;
					goto IL_0b04;
				}
			}
			else
			{
				num3 = 0;
			}
			renderTargetHandle3 = RenderTargetHandle.CameraTarget;
			goto IL_0b04;
		}
		if (postProcessEnabled)
		{
			m_PostProcessPass.Setup(in baseDescriptor, FetchColor0Target(), in m_AfterPostProcessColor, flag7 ? FetchDepthTarget() : RenderTargetHandle.CameraTarget, in m_AfterPostProcessColor, FetchColor1Target(), in m_ColorGradingLut, in m_PostProcessMask, hasFinalPass: false, enableSRGBConversion: false);
			m_PostProcessPass.SupportMotionVector = m_HasMotionVector;
			EnqueuePass(m_PostProcessPass);
		}
		return;
		IL_0b04:
		RenderTargetHandle colorDestination3 = renderTargetHandle3;
		RenderTargetHandle depthDestination3 = ((num3 != 0) ? RenderTargetHandle.VirtualDepthCameraTarget : RenderTargetHandle.CameraTarget);
		m_FinalBlitPass.Setup(baseDescriptor, colorSource, flag7 ? FetchDepthTarget() : RenderTargetHandle.CameraTarget, colorDestination3, depthDestination3);
		EnqueuePass(m_FinalBlitPass);
	}

	public void ForwardRendererMobile(ForwardRendererData data)
	{
		m_BlitMaterial = CoreUtils.CreateEngineMaterial(data.shaders.blitPS);
		m_TransparentBlitMaterial = CoreUtils.CreateEngineMaterial(data.shaders.TransparentBlitPS);
		m_CameraAttachmentBlitMaterial = CoreUtils.CreateEngineMaterial(data.shaders.CameraAttachmentBlitPS);
		m_ResolveMaterial = CoreUtils.CreateEngineMaterial(data.shaders.resolveShader);
		m_ClearMrtMaterial = CoreUtils.CreateEngineMaterial(data.shaders.ClearMrtColorPS);
		m_GaussianBlurMaterial = CoreUtils.CreateEngineMaterial(data.shaders.gaussianBlurShader);
		m_ContourBlit = CoreUtils.CreateEngineMaterial(data.shaders.contourBlitShader);
		m_DepthScanMaterial = CoreUtils.CreateEngineMaterial(data.shaders.depthScanShader);
		m_FogOfWarMaterial = CoreUtils.CreateEngineMaterial(data.shaders.fogOfWarShader);
		m_DarKovFogOfWarMaterial = CoreUtils.CreateEngineMaterial(data.shaders.darKovFogOfWarShader);
		m_IDMaskMaterial = CoreUtils.CreateEngineMaterial(data.shaders.IDMaskShader);
		m_CharacterRimLightMaterial = CoreUtils.CreateEngineMaterial(data.shaders.CharacterRimLightShader);
		m_TemporalAntiAliasingMaterial = CoreUtils.CreateEngineMaterial(data.shaders.temporalAntiAliasingShader);
		StencilStateData defaultStencilState = data.defaultStencilState;
		m_DefaultStencilState = StencilState.defaultValue;
		m_DefaultStencilState.enabled = defaultStencilState.overrideStencilState;
		m_DefaultStencilState.SetCompareFunction(defaultStencilState.stencilCompareFunction);
		m_DefaultStencilState.SetPassOperation(defaultStencilState.passOperation);
		m_DefaultStencilState.SetFailOperation(defaultStencilState.failOperation);
		m_DefaultStencilState.SetZFailOperation(defaultStencilState.zFailOperation);
		m_OffScreenDrawBehavior = data.offscreenDrawBehavior;
		m_MainLightShadowCasterPass = new MainLightShadowCasterPass(RenderPassEvent.BeforeRenderingShadows);
		m_AdditionalLightsShadowCasterPass = new AdditionalLightsShadowCasterPass(RenderPassEvent.BeforeRenderingShadows);
		m_opaqueLayerMask = data.opaqueLayerMask;
		m_ColorGradingLutPass = new ColorGradingLutPass(RenderPassEvent.BeforeRenderingPrepasses, data.postProcessData);
		m_TAASetupPassOpaque = null;
		m_RenderOpaqueForwardPass = new DrawObjectsPass("Render Opaques Pass", opaque: true, RenderPassEvent.BeforeRenderingOpaques, RenderQueueRange.opaque, m_opaqueLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
		m_DrawSkyboxPass = new DrawSkyboxPass(RenderPassEvent.BeforeRenderingSkybox);
		m_PreDepthPass = new DepthOnlyPass(RenderPassEvent.BeforeRenderingPrepasses, RenderQueueRange.opaque, m_opaqueLayerMask);
		m_PostResolvePass = new PostResolvePass(RenderPassEvent.AfterRenderingSkybox, m_ResolveMaterial, m_FogOfWarMaterial, m_DarKovFogOfWarMaterial);
		m_OpaquePostProcessPass = null;
		m_transparentLayerMask = data.transparentLayerMask;
		RenderQueueRange renderQueueRange = new RenderQueueRange(2501, 2999);
		m_RenderSceneTransparentForwardPass = new DrawObjectsPass("Render Scene Transparents Pass", opaque: false, (RenderPassEvent)451, renderQueueRange, m_transparentLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
		m_DepthScanRenderPass = new DepthScanRenderPass((RenderPassEvent)452, m_DepthScanMaterial);
		RenderQueueRange renderQueueRange2 = new RenderQueueRange(3000, 5000);
		m_RenderEffectTransparentForwardPass = new DrawObjectsPass("Render Effect Transparents Pass", opaque: false, (RenderPassEvent)453, renderQueueRange2, m_transparentLayerMask, m_DefaultStencilState, defaultStencilState.stencilReference);
		m_FxDistortionRenderPass = new FxDistortionRenderPass(data.MobileTarget);
		m_ContourLineRenderPass = new ContourLineRenderPass();
		m_FogOfWarRenderPass = new FogOfWarRenderPass(RenderPassEvent.BeforeRenderingPostProcessing, m_FogOfWarMaterial);
		m_DarKovFogOfWarRenderPass = new DarKovFogOfWarRenderPass(RenderPassEvent.BeforeRenderingPostProcessing, m_DarKovFogOfWarMaterial);
		m_PostProcessPass = new PostProcessPass(RenderPassEvent.BeforeRenderingPostProcessing, data.postProcessData, m_BlitMaterial, m_CameraAttachmentBlitMaterial);
		m_CapturePass = new CapturePass(RenderPassEvent.AfterRendering);
		m_FinalPostProcessPass = new PostProcessPass(RenderPassEvent.AfterRenderingPostProcessing, data.postProcessData, m_BlitMaterial);
		m_FinalBlitPass = new FinalBlitPass((RenderPassEvent)1001, m_CameraAttachmentBlitMaterial);
		m_CameraColorAttachment.Init("_CameraColorAttachment");
		m_CameraColorAttachmentExt.Init("_CameraColorAttachmentExt");
		m_CameraDepthAttachment.Init("_CameraDepthAttachment");
		m_DepthTexture.Init("_CameraDepthTexture");
		m_ColorTexture.Init("_CameraColorTexture");
		m_ColorTextureExt.Init("_CameraColorTextureExt");
		m_AfterPostProcessColor.Init("_AfterPostProcessTexture");
		m_ColorGradingLut.Init("_InternalGradingLut");
		m_overlayCameraColorTexture.Init("OverlayCameraColorTexture");
		m_overlayCameraDepthTexture.Init("OverlayCameraDepthTexture");
		m_ForwardLights = new ForwardLights();
		supportedRenderingFeatures = new RenderingFeatures
		{
			cameraStacking = true
		};
		if (SystemInfo.IsFormatSupported(GraphicsFormat.R32_SFloat, FormatUsage.Render))
		{
			m_MRTFormat = RenderTextureFormat.RFloat;
		}
		else if (SystemInfo.IsFormatSupported(GraphicsFormat.R16_UNorm, FormatUsage.Render))
		{
			m_MRTFormat = RenderTextureFormat.R16;
		}
		else
		{
			m_MRTFormat = RenderTextureFormat.ARGB32;
		}
		EnableOpenGLES3 = SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3;
		m_SetVolumeGlobalParamsOpaquePass = new SetVolumeGlobalParamsPass(isTransparent: false, mobilePlatform: true);
		m_SetVolumeGlobalParamsTransparentPass = new SetVolumeGlobalParamsPass(isTransparent: true, mobilePlatform: true);
	}

	public void SetupMobile(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		Camera camera = renderingData.cameraData.camera;
		ref CameraData cameraData = ref renderingData.cameraData;
		RenderTextureDescriptor baseDescriptor = renderingData.cameraData.cameraTargetDescriptor;
		m_ResQuality = cameraData.resolutionQuality;
		m_NeedStencilInTransparentPass = false;
		bool flag = cameraData.renderType != CameraRenderType.Overlay && cameraData.renderType != CameraRenderType.CustomUILinear;
		bool flag2 = flag && DepthScanManager.instance != null && DepthScanManager.instance.Active();
		if (cameraData.targetTexture != null && (cameraData.targetTexture.format == RenderTextureFormat.Depth || cameraData.targetTexture.format == RenderTextureFormat.Shadowmap))
		{
			m_ActiveCameraColorAttachment = RenderTargetHandle.CameraTarget;
			m_ActiveCameraColorAttachmentExt = RenderTargetHandle.CameraTarget;
			m_ActiveCameraDepthAttachment = RenderTargetHandle.CameraTarget;
			ConfigureCameraTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget);
			if (ForwardRendererData.OffScreenDrawBehavior.DrawRenderFeature == (ForwardRendererData.OffScreenDrawBehavior.DrawRenderFeature & m_OffScreenDrawBehavior))
			{
				for (int i = 0; i < rendererFeatures.Count; i++)
				{
					if (rendererFeatures.get_Item(i).isActive)
					{
						rendererFeatures.get_Item(i).AddRenderPasses(this, ref renderingData);
					}
				}
			}
			if (ForwardRendererData.OffScreenDrawBehavior.DrawDefaultPass == (ForwardRendererData.OffScreenDrawBehavior.DrawDefaultPass & m_OffScreenDrawBehavior))
			{
				EnqueuePass(m_RenderOpaqueForwardPass);
				EnqueuePass(m_DrawSkyboxPass);
				EnqueuePass(m_RenderSceneTransparentForwardPass);
				EnqueuePass(m_RenderEffectTransparentForwardPass);
			}
			return;
		}
		bool useVirtualBackbuffer = renderingData.useVirtualBackbuffer;
		bool postProcessEnabled = cameraData.postProcessEnabled;
		bool anyPostProcessingEnabled = renderingData.anyPostProcessingEnabled;
		_ = UniversalRenderPipeline.asset.postProcessingFeatureSet;
		bool flag3 = anyPostProcessingEnabled && cameraData.renderType == CameraRenderType.Base;
		bool hasTAA = m_HasTAA;
		bool flag4 = flag;
		if (flag2)
		{
			m_NeedStencilInTransparentPass = true;
			cameraData.cameraTargetDescriptor.msaaSamples = 1;
		}
		m_MSAASamples = cameraData.cameraTargetDescriptor.msaaSamples;
		bool num = cameraData.requiresDepthTexture && baseDescriptor.depthBufferBits > 0;
		bool requiresDepthTextureForPostFX = cameraData.requiresDepthTextureForPostFX;
		bool requiresDepthTextureForSucceedingOperation = cameraData.requiresDepthTextureForSucceedingOperation;
		m_DepthPassPipeline = DepthPassPipeline.RegularPass;
		if (num | requiresDepthTextureForPostFX | requiresDepthTextureForSucceedingOperation | flag2)
		{
			m_DepthPassPipeline = DepthPassPipeline.PostPass;
		}
		bool flag5 = (supportVolumetricFog = m_MainLightShadowCasterPass.Setup(ref renderingData));
		m_renderType = cameraData.renderType;
		if (cameraData.renderType == CameraRenderType.Base)
		{
			CreateCameraRenderTargetMobile(context, ref cameraData, renderingData.lastCamera);
			SetupBackbufferFormat(1, stereo: false);
		}
		else if (cameraData.renderType == CameraRenderType.Overlay)
		{
			m_ActiveCameraColorAttachment = m_overlayCameraColorTexture;
			m_ActiveCameraDepthAttachment = m_overlayCameraDepthTexture;
		}
		else if (cameraData.renderType == CameraRenderType.CustomUIGamma)
		{
			m_ActiveCameraColorAttachment = RenderTargetHandle.VirtualColorCameraTarget;
			m_ActiveCameraDepthAttachment = RenderTargetHandle.VirtualDepthCameraTarget;
		}
		else
		{
			m_ActiveCameraColorAttachment = RenderTargetHandle.CameraTarget;
			m_ActiveCameraDepthAttachment = RenderTargetHandle.CameraTarget;
			m_ActiveCameraColorAttachmentExt = RenderTargetHandle.CameraTarget;
		}
		ConfigureCameraTarget(m_ActiveCameraColorAttachment.Identifier(), m_ActiveCameraDepthAttachment.Identifier());
		for (int j = 0; j < rendererFeatures.Count; j++)
		{
			if (rendererFeatures.get_Item(j).isActive)
			{
				rendererFeatures.get_Item(j).AddRenderPasses(this, ref renderingData);
				if (rendererFeatures.get_Item(j).MainRenderPass != null)
				{
					rendererFeatures.get_Item(j).MainRenderPass.SupportMotionVector = m_HasMotionVector;
					rendererFeatures.get_Item(j).MainRenderPass.SupportTAA = m_HasTAA;
				}
			}
		}
		for (int num2 = activeRenderPassQueue.Count - 1; num2 >= 0; num2--)
		{
			if (activeRenderPassQueue.get_Item(num2) == null)
			{
				activeRenderPassQueue.RemoveAt(num2);
			}
		}
		bool flag6 = activeRenderPassQueue.Find((ScriptableRenderPass x) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (int)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ != /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}) != null;
		if (flag5)
		{
			EnqueuePass(m_MainLightShadowCasterPass);
		}
		if (m_DepthPassPipeline == DepthPassPipeline.PrePass)
		{
			m_PreDepthPass.Setup(m_DepthTexture);
			EnqueuePass(m_PreDepthPass);
		}
		else if (m_DepthPassPipeline == DepthPassPipeline.PostPass)
		{
			RenderTargetHandle colorSourceExt = (m_MultiRenderTarget ? m_ActiveCameraColorAttachmentExt : RenderTargetHandle.CameraTarget);
			if (!m_MultiRenderTarget)
			{
				_ = RenderTargetHandle.CameraTarget;
			}
			else
			{
				_ = m_ColorTextureExt;
			}
			m_PostResolvePass.Setup(in m_ActiveCameraColorAttachment, in m_ColorTexture, in m_ActiveCameraDepthAttachment, in m_DepthTexture, in colorSourceExt);
			EnqueuePass(m_PostResolvePass);
		}
		if (flag3)
		{
			m_ColorGradingLutPass.Setup(in m_ColorGradingLut);
			EnqueuePass(m_ColorGradingLutPass);
		}
		if ((int)m_opaqueLayerMask != 0)
		{
			EnqueuePass(m_RenderOpaqueForwardPass);
		}
		if ((camera.clearFlags == CameraClearFlags.Skybox && RenderSettings.skybox != null) & flag)
		{
			EnqueuePass(m_DrawSkyboxPass);
		}
		if ((int)m_transparentLayerMask != 0)
		{
			EnqueuePass(m_RenderSceneTransparentForwardPass);
			EnqueuePass(m_RenderEffectTransparentForwardPass);
		}
		if (flag2)
		{
			m_DepthScanRenderPass.Setup(DepthScanManager.instance);
			EnqueuePass(m_DepthScanRenderPass);
		}
		if (((int)m_opaqueLayerMask != 0 || (int)m_transparentLayerMask != 0) && ((cameraData.renderType != CameraRenderType.CustomUILinear) & postProcessEnabled))
		{
			EnqueuePass(m_FxDistortionRenderPass);
			EnqueuePass(m_ContourLineRenderPass);
		}
		if (hasTAA)
		{
			m_FogOfWarRenderPass.Setup(in m_ActiveCameraColorAttachment, in m_ActiveCameraDepthAttachment);
			EnqueuePass(m_FogOfWarRenderPass);
		}
		if (flag4)
		{
			m_DarKovFogOfWarRenderPass.Setup(in m_ActiveCameraColorAttachment);
			EnqueuePass(m_DarKovFogOfWarRenderPass);
		}
		bool lastCamera = renderingData.lastCamera;
		bool flag7 = (renderingData.cameraData.captureActions != null) & lastCamera;
		VolumeStack stack = VolumeManager.instance.stack;
		bool enableSGSR = renderingData.cameraData.enableSGSR;
		bool flag8 = (anyPostProcessingEnabled & lastCamera) && ((renderingData.cameraData.antialiasing == AntialiasingMode.FastApproximateAntialiasing || stack.GetComponent<Crack>().IsActive() || stack.GetComponent<FidelityFXSuperResolution>().IsActive() || stack.GetComponent<BarrelDistortion>().IsActive() || stack.GetComponent<SplitScreen>().IsActive()) | enableSGSR);
		bool flag9 = flag7 | flag6 | flag8;
		RenderTargetHandle colorSource;
		int num3;
		RenderTargetHandle renderTargetHandle3;
		if (lastCamera)
		{
			m_PostProcessPass.SetIsLastCameraInStack(isLastCameraInStack: true);
			if (postProcessEnabled)
			{
				RenderTargetHandle renderTargetHandle = ((useVirtualBackbuffer && cameraData.renderType != CameraRenderType.CustomUIGamma) ? RenderTargetHandle.VirtualColorCameraTarget : RenderTargetHandle.CameraTarget);
				RenderTargetHandle colorDestination = (flag9 ? m_AfterPostProcessColor : renderTargetHandle);
				RenderTargetHandle renderTargetHandle2 = ((useVirtualBackbuffer && cameraData.renderType != CameraRenderType.CustomUIGamma) ? RenderTargetHandle.VirtualDepthCameraTarget : RenderTargetHandle.CameraTarget);
				RenderTargetHandle depthDestination = (flag9 ? m_AfterPostProcessColor : renderTargetHandle2);
				bool enableSRGBConversion = !flag9 && !(m_ActiveCameraColorAttachment != renderTargetHandle);
				m_PostProcessPass.SupportMotionVector = m_HasMotionVector;
				m_PostProcessPass.Setup(in baseDescriptor, FetchColor0Target(), in colorDestination, FetchDepthTarget(), in depthDestination, FetchColor1Target(), in m_ColorGradingLut, in m_PostProcessMask, flag8, enableSRGBConversion);
				m_PostProcessPass.SetEnableMultiSubpass(m_MultiRenderSubpass);
				EnqueuePass(m_PostProcessPass);
			}
			colorSource = (postProcessEnabled ? m_AfterPostProcessColor : FetchColor0Target());
			if (cameraData.renderType == CameraRenderType.Overlay)
			{
				colorSource = m_overlayCameraColorTexture;
			}
			if (flag8)
			{
				RenderTargetHandle colorDestination2 = ((useVirtualBackbuffer && cameraData.renderType != CameraRenderType.CustomUIGamma) ? RenderTargetHandle.VirtualColorCameraTarget : RenderTargetHandle.CameraTarget);
				RenderTargetHandle depthDestination2 = ((useVirtualBackbuffer && cameraData.renderType != CameraRenderType.CustomUIGamma) ? RenderTargetHandle.VirtualDepthCameraTarget : RenderTargetHandle.CameraTarget);
				m_FinalPostProcessPass.SetupFinalPass(in baseDescriptor, in colorSource, in colorDestination2, FetchDepthTarget(), in depthDestination2);
				EnqueuePass(m_FinalPostProcessPass);
			}
			if (renderingData.cameraData.captureActions != null)
			{
				RenderTargetHandle colorHandle = (postProcessEnabled ? m_AfterPostProcessColor : FetchColor0Target());
				m_CapturePass.Setup(colorHandle);
				EnqueuePass(m_CapturePass);
			}
			if (flag8 || (postProcessEnabled && !flag6 && !flag7) || m_ActiveCameraColorAttachment == RenderTargetHandle.CameraTarget)
			{
				return;
			}
			if (useVirtualBackbuffer)
			{
				num3 = ((cameraData.renderType != CameraRenderType.CustomUIGamma) ? 1 : 0);
				if (num3 != 0)
				{
					renderTargetHandle3 = RenderTargetHandle.VirtualColorCameraTarget;
					goto IL_0825;
				}
			}
			else
			{
				num3 = 0;
			}
			renderTargetHandle3 = RenderTargetHandle.CameraTarget;
			goto IL_0825;
		}
		if (postProcessEnabled)
		{
			m_PostProcessPass.SetIsLastCameraInStack(isLastCameraInStack: false);
			m_PostProcessPass.Setup(in baseDescriptor, FetchColor0Target(), in m_AfterPostProcessColor, FetchDepthTarget(), in m_AfterPostProcessColor, FetchColor1Target(), in m_ColorGradingLut, in m_PostProcessMask, hasFinalPass: false, enableSRGBConversion: false);
			m_PostProcessPass.SupportMotionVector = m_HasMotionVector;
			EnqueuePass(m_PostProcessPass);
		}
		else
		{
			m_FinalBlitPass.Setup(baseDescriptor, FetchColor0Target(), FetchDepthTarget(), m_overlayCameraColorTexture, m_overlayCameraDepthTexture);
			EnqueuePass(m_FinalBlitPass);
		}
		return;
		IL_0825:
		RenderTargetHandle colorDestination3 = renderTargetHandle3;
		RenderTargetHandle depthDestination3 = ((num3 != 0) ? RenderTargetHandle.VirtualDepthCameraTarget : RenderTargetHandle.CameraTarget);
		m_FinalBlitPass.Setup(baseDescriptor, colorSource, FetchDepthTarget(), colorDestination3, depthDestination3);
		EnqueuePass(m_FinalBlitPass);
	}

	public override void Setup(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		EnqueuePass(m_SetVolumeGlobalParamsOpaquePass);
		EnqueuePass(m_SetVolumeGlobalParamsTransparentPass);
		ref CameraData cameraData = ref renderingData.cameraData;
		m_HasTAA = cameraData.postProcessEnabled && cameraData.camera.cameraType == CameraType.Game && cameraData.renderType == CameraRenderType.Base;
		VolumeStack stack = VolumeManager.instance.stack;
		if (m_MobilePlatform)
		{
			m_HasTAA = false;
			m_HasMotionVector = false;
			SetupMobile(context, ref renderingData);
		}
		else
		{
			TemporalAntiAliasing component = stack.GetComponent<TemporalAntiAliasing>();
			m_HasTAA = m_HasTAA && component.IsActive();
			if (m_HasTAA)
			{
				TemporalAntiAliasing.GetJitterParameters(cameraData, component.jitterIntensity.value);
				Shader.EnableKeyword(ShaderKeywordStrings.TemporalAntiAliasingOn);
			}
			else
			{
				Shader.DisableKeyword(ShaderKeywordStrings.TemporalAntiAliasingOn);
				Shader.SetGlobalVector("_TAAOffsets", Vector4.zero);
			}
			m_HasMotionVector = m_HasTAA && component.drawMotionVectors == rhs: true && m_MultiRenderTarget;
			SetupConsole(context, ref renderingData);
		}
		if (ScreenSpaceOutlinePass.HasActiveRequests)
		{
			if (m_ScreenSpaceOutlinePass == null)
			{
				m_ScreenSpaceOutlinePass = new ScreenSpaceOutlinePass();
			}
			m_ScreenSpaceOutlinePass.Enqueue(this, ref renderingData);
		}
	}

	public override void SetupLights(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		m_ForwardLights.Setup(context, ref renderingData);
	}

	public override void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
	{
		if (ScreenSpaceOutlinePass.HasActiveRequests)
		{
			if (m_ScreenSpaceOutlinePass == null)
			{
				m_ScreenSpaceOutlinePass = new ScreenSpaceOutlinePass();
			}
			m_ScreenSpaceOutlinePass.PrepareCamera(this, ref cameraData);
		}
		bool num = !UniversalRenderPipeline.asset.supportsMainLightShadows && !UniversalRenderPipeline.asset.supportsAdditionalLightShadows;
		bool flag = Mathf.Approximately(cameraData.maxShadowDistance, 0f);
		if (num | flag)
		{
			cullingParameters.cullingOptions &= ~CullingOptions.ShadowCasters;
		}
		cullingParameters.shadowDistance = cameraData.maxShadowDistance;
	}

	public override void FinishRendering(CommandBuffer cmd)
	{
		m_ActiveCameraColorAttachment = RenderTargetHandle.CameraTarget;
		m_ActiveCameraColorAttachmentExt = RenderTargetHandle.CameraTarget;
		m_ActiveCameraDepthAttachment = RenderTargetHandle.CameraTarget;
		if (m_overlayCameraColorTexture != RenderTargetHandle.CameraTarget)
		{
			cmd.ReleaseTemporaryRT(m_overlayCameraColorTexture.id);
		}
		if (m_overlayCameraDepthTexture != RenderTargetHandle.CameraTarget)
		{
			cmd.ReleaseTemporaryRT(m_overlayCameraDepthTexture.id);
		}
		if (m_CameraColorAttachment != RenderTargetHandle.CameraTarget)
		{
			cmd.ReleaseTemporaryRT(m_CameraColorAttachment.id);
			if (m_CameraColorAttachmentExt.id != -1)
			{
				cmd.ReleaseTemporaryRT(m_CameraColorAttachmentExt.id);
			}
		}
		if (m_CameraDepthAttachment != RenderTargetHandle.CameraTarget)
		{
			cmd.ReleaseTemporaryRT(m_CameraDepthAttachment.id);
		}
		if (m_VarResColorAttachment != RenderTargetHandle.CameraTarget && m_ActiveCameraColorAttachment != RenderTargetHandle.VirtualColorCameraTarget)
		{
			cmd.ReleaseTemporaryRT(m_VarResColorAttachment.id);
			m_VarResColorAttachment = RenderTargetHandle.CameraTarget;
		}
		if (m_VarResDepthAttachment != RenderTargetHandle.CameraTarget && m_ActiveCameraColorAttachment != RenderTargetHandle.VirtualColorCameraTarget)
		{
			cmd.ReleaseTemporaryRT(m_VarResDepthAttachment.id);
			m_VarResDepthAttachment = RenderTargetHandle.CameraTarget;
		}
		if (m_HasMotionVector && m_CameraMotionVectorAttachment != RenderTargetHandle.CameraTarget)
		{
			cmd.ReleaseTemporaryRT(m_CameraMotionVectorAttachment.id);
		}
	}

	private void CreateCameraRenderTarget(ScriptableRenderContext context, ref CameraData cameraData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Create Camera Texture");
		RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
		int msaaSamples = cameraTargetDescriptor.msaaSamples;
		if (m_ActiveCameraColorAttachment != RenderTargetHandle.CameraTarget && m_ActiveCameraColorAttachment != RenderTargetHandle.VirtualColorCameraTarget)
		{
			bool flag = m_ActiveCameraDepthAttachment == RenderTargetHandle.CameraTarget;
			RenderTextureDescriptor desc = cameraTargetDescriptor;
			desc.depthBufferBits = (flag ? cameraTargetDescriptor.depthBufferBits : 0);
			commandBuffer.GetTemporaryRT(m_ActiveCameraColorAttachment.id, desc, FilterMode.Bilinear);
			if (MultiRenderTarget)
			{
				m_ActiveCameraColorAttachmentExt = m_CameraColorAttachmentExt;
				RenderTextureDescriptor desc2 = cameraTargetDescriptor;
				desc2.colorFormat = MRTFORMAT;
				desc2.depthBufferBits = 0;
				commandBuffer.GetTemporaryRT(m_ActiveCameraColorAttachmentExt.id, desc2, FilterMode.Bilinear);
				if (m_HasMotionVector)
				{
					RenderTextureDescriptor desc3 = cameraTargetDescriptor;
					desc3.colorFormat = RenderTextureFormat.ARGBHalf;
					desc3.depthBufferBits = 0;
					commandBuffer.GetTemporaryRT(m_CameraMotionVectorAttachment.id, desc3, FilterMode.Bilinear);
					commandBuffer.SetGlobalTexture("_CameraMotionVector", m_CameraMotionVectorAttachment.id);
				}
			}
			else
			{
				m_ActiveCameraColorAttachmentExt = RenderTargetHandle.CameraTarget;
			}
		}
		if (m_ActiveCameraDepthAttachment != RenderTargetHandle.CameraTarget && m_ActiveCameraDepthAttachment != RenderTargetHandle.VirtualColorCameraTarget)
		{
			RenderTextureDescriptor desc4 = cameraTargetDescriptor;
			desc4.colorFormat = RenderTextureFormat.Depth;
			desc4.depthBufferBits = cameraTargetDescriptor.depthBufferBits;
			desc4.bindMS = msaaSamples > 1 && SystemInfo.supportsMultisampledTextures != 0;
			commandBuffer.GetTemporaryRT(m_ActiveCameraDepthAttachment.id, desc4, FilterMode.Point);
		}
		if (cameraData.resolutionQuality != ResolutionQuality.Full)
		{
			m_VarResColorAttachment.Init("_VarResColorAttachment");
			m_VarResDepthAttachment.Init("_VarResDepthAttachment");
			int num = 1;
			switch (cameraData.resolutionQuality)
			{
			case ResolutionQuality.Half:
				num = 2;
				break;
			case ResolutionQuality.Quarter:
				num = 4;
				break;
			case ResolutionQuality.Octant:
				num = 8;
				break;
			}
			RenderTextureDescriptor desc5 = cameraTargetDescriptor;
			desc5.depthBufferBits = 0;
			desc5.msaaSamples = msaaSamples;
			desc5.width /= num;
			desc5.height /= num;
			desc5.graphicsFormat = GraphicsFormat.R8G8B8A8_SRGB;
			commandBuffer.GetTemporaryRT(m_VarResColorAttachment.id, desc5, FilterMode.Bilinear);
			desc5 = cameraTargetDescriptor;
			desc5.colorFormat = RenderTextureFormat.Depth;
			desc5.depthBufferBits = cameraTargetDescriptor.depthBufferBits;
			desc5.msaaSamples = msaaSamples;
			desc5.width /= num;
			desc5.height /= num;
			commandBuffer.GetTemporaryRT(m_VarResDepthAttachment.id, desc5, FilterMode.Point);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	private void CreateCameraRenderTargetMobile(ScriptableRenderContext context, ref CameraData cameraData, bool lastCamera)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Create Camera Texture");
		RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
		m_ActiveCameraColorAttachment = m_CameraColorAttachment;
		RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
		renderTextureDescriptor.depthBufferBits = 0;
		commandBuffer.GetTemporaryRT(m_ActiveCameraColorAttachment.id, renderTextureDescriptor, FilterMode.Bilinear);
		if (m_MultiRenderTarget)
		{
			m_ActiveCameraColorAttachmentExt = m_CameraColorAttachmentExt;
			RenderTextureDescriptor desc = renderTextureDescriptor;
			desc.colorFormat = MRTFORMAT;
			commandBuffer.GetTemporaryRT(m_ActiveCameraColorAttachmentExt.id, desc, FilterMode.Point);
		}
		else
		{
			m_ActiveCameraColorAttachmentExt = RenderTargetHandle.CameraTarget;
		}
		m_ActiveCameraDepthAttachment = m_CameraDepthAttachment;
		RenderTextureDescriptor desc2 = cameraTargetDescriptor;
		desc2.colorFormat = RenderTextureFormat.Depth;
		desc2.depthBufferBits = cameraTargetDescriptor.depthBufferBits;
		if (m_MSAASamples > 1 && m_DepthPassPipeline == DepthPassPipeline.PostPass && !m_MultiRenderTarget)
		{
			desc2.bindMS = true;
		}
		commandBuffer.GetTemporaryRT(m_ActiveCameraDepthAttachment.id, desc2, FilterMode.Point);
		if (!lastCamera)
		{
			RenderTextureDescriptor desc3 = cameraTargetDescriptor;
			desc3.msaaSamples = 1;
			desc3.depthBufferBits = 0;
			commandBuffer.GetTemporaryRT(m_overlayCameraColorTexture.id, desc3, FilterMode.Bilinear);
			RenderTextureDescriptor desc4 = cameraTargetDescriptor;
			desc4.colorFormat = RenderTextureFormat.Depth;
			desc4.depthBufferBits = 24;
			desc4.msaaSamples = 1;
			commandBuffer.GetTemporaryRT(m_overlayCameraDepthTexture.id, desc4, FilterMode.Point);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	private void SetupBackbufferFormat(int msaaSamples, bool stereo)
	{
		QualitySettings.antiAliasing = msaaSamples;
	}

	private bool RequiresIntermediateColorTexture(ref RenderingData renderingData, RenderTextureDescriptor baseDescriptor)
	{
		if (renderingData.cameraData.renderType == CameraRenderType.Base && !renderingData.lastCamera)
		{
			return true;
		}
		ref CameraData cameraData = ref renderingData.cameraData;
		int msaaSamples = cameraData.cameraTargetDescriptor.msaaSamples;
		bool isStereoEnabled = renderingData.cameraData.isStereoEnabled;
		bool flag = !Mathf.Approximately(cameraData.renderScale, 1f) && !cameraData.isStereoEnabled;
		bool flag2 = baseDescriptor.dimension == TextureDimension.Tex2D;
		bool flag3 = msaaSamples > 1 && !SystemInfo.supportsMultisampleAutoResolve;
		bool num = cameraData.targetTexture != null && !cameraData.isSceneViewCamera;
		bool flag4 = cameraData.captureActions != null;
		bool flag5 = (cameraData.postProcessEnabled || cameraData.requiresOpaqueTexture) | flag3;
		if (num)
		{
			return flag5;
		}
		if (!((((flag5 || cameraData.isSceneViewCamera) | flag) || cameraData.isHdrEnabled || !flag2 || !cameraData.isDefaultViewport) | flag4))
		{
			if (Display.main.requiresBlitToBackbuffer)
			{
				return !isStereoEnabled;
			}
			return false;
		}
		return true;
	}

	private bool CanCopyDepth(ref CameraData cameraData)
	{
		bool flag = cameraData.cameraTargetDescriptor.msaaSamples > 1;
		bool flag2 = SystemInfo.copyTextureSupport != CopyTextureSupport.None;
		bool flag3 = RenderingUtils.SupportsRenderTextureFormat(RenderTextureFormat.Depth);
		bool flag4 = !flag && (flag3 | flag2);
		bool flag5 = flag && SystemInfo.supportsMultisampledTextures != 0;
		return flag4 | flag5;
	}

	public List<ScriptableRendererFeature> GetRendererFeatures()
	{
		return rendererFeatures;
	}

	public RenderTargetHandle FetchColor0Target()
	{
		if (m_MobilePlatform)
		{
			if (m_DepthPassPipeline == DepthPassPipeline.PostPass && (MSAASamples > 1 || !NeedStencilInTransparentPass))
			{
				return m_ColorTexture;
			}
			return m_ActiveCameraColorAttachment;
		}
		return m_ActiveCameraColorAttachment;
	}

	private RenderTargetHandle FetchColor1Target()
	{
		if (!m_MultiRenderTarget)
		{
			return RenderTargetHandle.CameraTarget;
		}
		if (m_MobilePlatform)
		{
			if (m_DepthPassPipeline == DepthPassPipeline.PostPass && m_MultiRenderTarget)
			{
				return m_ActiveCameraColorAttachmentExt;
			}
			return RenderTargetHandle.CameraTarget;
		}
		return m_ActiveCameraColorAttachmentExt;
	}

	private RenderTargetHandle FetchDepthTarget()
	{
		if (m_MobilePlatform)
		{
			if (m_DepthPassPipeline == DepthPassPipeline.RegularPass)
			{
				return RenderTargetHandle.CameraTarget;
			}
			if (m_DepthPassPipeline == DepthPassPipeline.PostPass)
			{
				if (MSAASamples > 1)
				{
					return m_ActiveCameraColorAttachmentExt;
				}
				if (!NeedStencilInTransparentPass)
				{
					return m_ActiveCameraDepthAttachment;
				}
				return m_DepthTexture;
			}
			return m_DepthTexture;
		}
		return m_DepthTexture;
	}
}
