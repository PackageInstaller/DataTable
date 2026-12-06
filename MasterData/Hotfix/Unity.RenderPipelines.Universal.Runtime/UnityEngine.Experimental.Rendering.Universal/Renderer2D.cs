using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.Universal.Internal;

namespace UnityEngine.Experimental.Rendering.Universal;

internal class Renderer2D : ScriptableRenderer
{
	private ColorGradingLutPass m_ColorGradingLutPass;

	private Render2DLightingPass m_Render2DLightingPass;

	private PostProcessPass m_PostProcessPass;

	private FinalBlitPass m_FinalBlitPass;

	private PostProcessPass m_FinalPostProcessPass;

	private bool m_UseDepthStencilBuffer = true;

	private RenderTargetHandle m_ColorTargetHandle;

	private RenderTargetHandle m_AfterPostProcessColorHandle;

	private RenderTargetHandle m_ColorGradingLutHandle;

	private RenderTargetHandle m_PostProcessMaskHandle;

	private Material m_BlitMaterial;

	private Renderer2DData m_Renderer2DData;

	public Renderer2D(Renderer2DData data)
		: base(data)
	{
		m_BlitMaterial = CoreUtils.CreateEngineMaterial(data.blitShader);
		m_ColorGradingLutPass = new ColorGradingLutPass(RenderPassEvent.BeforeRenderingOpaques, data.postProcessData);
		m_Render2DLightingPass = new Render2DLightingPass(data);
		m_PostProcessPass = new PostProcessPass(RenderPassEvent.BeforeRenderingPostProcessing, data.postProcessData, m_BlitMaterial);
		m_FinalPostProcessPass = new PostProcessPass(RenderPassEvent.AfterRenderingPostProcessing, data.postProcessData, m_BlitMaterial);
		m_FinalBlitPass = new FinalBlitPass(RenderPassEvent.AfterRendering, m_BlitMaterial);
		m_UseDepthStencilBuffer = data.useDepthStencilBuffer;
		m_AfterPostProcessColorHandle.Init("_AfterPostProcessTexture");
		m_ColorGradingLutHandle.Init("_InternalGradingLut");
		m_PostProcessMaskHandle.Init("_PostProcessMask");
		m_Renderer2DData = data;
	}

	protected override void Dispose(bool disposing)
	{
		CoreUtils.Destroy(m_BlitMaterial);
	}

	public Renderer2DData GetRenderer2DData()
	{
		return m_Renderer2DData;
	}

	public override void Setup(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		ref CameraData cameraData = ref renderingData.cameraData;
		ref RenderTextureDescriptor cameraTargetDescriptor = ref cameraData.cameraTargetDescriptor;
		cameraData.camera.TryGetComponent<PixelPerfectCamera>(out var component);
		Vector2Int vector2Int = ((component != null) ? component.offscreenRTSize : Vector2Int.zero);
		bool flag = vector2Int != Vector2Int.zero;
		PostProcessingFeatureSet postProcessingFeatureSet = UniversalRenderPipeline.asset.postProcessingFeatureSet;
		bool postProcessEnabled = renderingData.cameraData.postProcessEnabled;
		bool flag2 = (flag | postProcessEnabled) || cameraData.isHdrEnabled || cameraData.isSceneViewCamera || !cameraData.isDefaultViewport || !m_UseDepthStencilBuffer;
		if (flag)
		{
			cameraTargetDescriptor.width = vector2Int.x;
			cameraTargetDescriptor.height = vector2Int.y;
		}
		if (flag2)
		{
			FilterMode filterMode = ((!(component != null)) ? FilterMode.Bilinear : component.finalBlitFilterMode);
			m_ColorTargetHandle = CreateOffscreenColorTexture(context, ref cameraTargetDescriptor, filterMode);
		}
		else
		{
			m_ColorTargetHandle = RenderTargetHandle.CameraTarget;
		}
		ConfigureCameraTarget(m_ColorTargetHandle.Identifier(), BuiltinRenderTextureType.CameraTarget);
		m_Render2DLightingPass.ConfigureTarget(m_ColorTargetHandle.Identifier());
		EnqueuePass(m_Render2DLightingPass);
		bool flag3 = flag2;
		RenderTargetHandle colorSource = m_ColorTargetHandle;
		if (postProcessEnabled && postProcessingFeatureSet == PostProcessingFeatureSet.Integrated)
		{
			m_ColorGradingLutPass.Setup(in m_ColorGradingLutHandle);
			EnqueuePass(m_ColorGradingLutPass);
			if (component != null && component.upscaleRT && component.isRunning)
			{
				m_PostProcessPass.Setup(in cameraTargetDescriptor, in m_ColorTargetHandle, in m_AfterPostProcessColorHandle, in RenderTargetHandle.CameraTarget, in RenderTargetHandle.CameraTarget, in RenderTargetHandle.CameraTarget, in m_ColorGradingLutHandle, in m_PostProcessMaskHandle, hasFinalPass: false, enableSRGBConversion: false);
				EnqueuePass(m_PostProcessPass);
				flag3 = true;
				colorSource = m_AfterPostProcessColorHandle;
			}
			else if (renderingData.cameraData.antialiasing == AntialiasingMode.FastApproximateAntialiasing)
			{
				m_PostProcessPass.Setup(in cameraTargetDescriptor, in m_ColorTargetHandle, in m_AfterPostProcessColorHandle, in RenderTargetHandle.CameraTarget, in RenderTargetHandle.CameraTarget, in RenderTargetHandle.CameraTarget, in m_ColorGradingLutHandle, in m_PostProcessMaskHandle, hasFinalPass: true, enableSRGBConversion: false);
				EnqueuePass(m_PostProcessPass);
				m_FinalPostProcessPass.SetupFinalPass(in cameraTargetDescriptor, in m_AfterPostProcessColorHandle, in RenderTargetHandle.CameraTarget, in RenderTargetHandle.CameraTarget, in RenderTargetHandle.CameraTarget);
				EnqueuePass(m_FinalPostProcessPass);
				flag3 = false;
			}
			else
			{
				m_PostProcessPass.Setup(in cameraTargetDescriptor, in m_ColorTargetHandle, in RenderTargetHandle.CameraTarget, in RenderTargetHandle.CameraTarget, in RenderTargetHandle.CameraTarget, in RenderTargetHandle.CameraTarget, in m_ColorGradingLutHandle, in m_PostProcessMaskHandle, hasFinalPass: false, enableSRGBConversion: true);
				EnqueuePass(m_PostProcessPass);
				flag3 = false;
			}
		}
		if (flag3)
		{
			m_FinalBlitPass.Setup(cameraTargetDescriptor, colorSource, RenderTargetHandle.CameraTarget);
			EnqueuePass(m_FinalBlitPass);
		}
	}

	public override void SetupCullingParameters(ref ScriptableCullingParameters cullingParameters, ref CameraData cameraData)
	{
		cullingParameters.cullingOptions = CullingOptions.None;
		cullingParameters.isOrthographic = cameraData.camera.orthographic;
		cullingParameters.shadowDistance = 0f;
	}

	private RenderTargetHandle CreateOffscreenColorTexture(ScriptableRenderContext context, ref RenderTextureDescriptor cameraTargetDescriptor, FilterMode filterMode)
	{
		RenderTargetHandle result = default;
		result.Init("_CameraColorTexture");
		RenderTextureDescriptor desc = cameraTargetDescriptor;
		desc.depthBufferBits = (m_UseDepthStencilBuffer ? 32 : 0);
		CommandBuffer commandBuffer = CommandBufferPool.Get("Create Camera Textures");
		commandBuffer.GetTemporaryRT(result.id, desc, filterMode);
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
		return result;
	}

	public override void FinishRendering(CommandBuffer cmd)
	{
		if (m_ColorTargetHandle != RenderTargetHandle.CameraTarget)
		{
			cmd.ReleaseTemporaryRT(m_ColorTargetHandle.id);
		}
	}
}
