namespace UnityEngine.Rendering.Universal.Internal;

public class SetVolumeGlobalParamsPass : ScriptableRenderPass
{
	private static class ShaderConstants
	{
		public static readonly int _SceneShadows = Shader.PropertyToID("_SceneShadows");

		public static readonly int _SceneMidtones = Shader.PropertyToID("_SceneMidtones");

		public static readonly int _SceneHighlights = Shader.PropertyToID("_SceneHighlights");

		public static readonly int _SceneShaHiLimits = Shader.PropertyToID("_SceneShaHiLimits");

		public static readonly int _SceneLutTex = Shader.PropertyToID("_SceneLutTex");

		public static readonly int _SceneLutParams = Shader.PropertyToID("_SceneLutParams");

		public static readonly int _GFFogParams = Shader.PropertyToID("_GFFogParams");

		public static readonly int _GFFogColor = Shader.PropertyToID("_GFFogColor");
	}

	private ExponentialHeightFog m_ExponentialHeightFog;

	private bool m_IsTransparent;

	private bool m_MobilePlatform;

	private RenderTargetIdentifier[] m_lColorAttachments;

	private RenderTargetIdentifier m_lDepthAttachment;

	public SetVolumeGlobalParamsPass(bool isTransparent, bool mobilePlatform)
	{
		m_IsTransparent = isTransparent;
		m_MobilePlatform = mobilePlatform;
		if (!m_IsTransparent)
		{
			renderPassEvent = (RenderPassEvent)245;
		}
		else
		{
			renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
		}
		m_lColorAttachments = new RenderTargetIdentifier[8]
		{
			BuiltinRenderTextureType.CameraTarget,
			0,
			0,
			0,
			0,
			0,
			0,
			0
		};
	}

	private void ConfigureMobile(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
		_ = forwardRenderer.MSAASamples;
		DepthPassPipeline depthPassPipeline = forwardRenderer.DepthPassPipeline;
		depthStoreAction = RenderBufferStoreAction.Store;
		colorStoreAction = RenderBufferStoreAction.Store;
		bool flag = !m_IsTransparent;
		if (forwardRenderer.MSAASamples > 1)
		{
			depthStoreAction = RenderBufferStoreAction.DontCare;
			if (depthPassPipeline == DepthPassPipeline.PostPass)
			{
				if (m_IsTransparent)
				{
					ConfigureTarget(ScriptableRenderer.GetActiveColorAttachments(), ScriptableRenderer.GetActiveDepthAttachment());
				}
				else if (!forwardRenderer.MultiRenderTarget)
				{
					depthStoreAction = RenderBufferStoreAction.Store;
				}
			}
		}
		else
		{
			switch (depthPassPipeline)
			{
			case DepthPassPipeline.RegularPass:
				depthStoreAction = RenderBufferStoreAction.DontCare;
				break;
			case DepthPassPipeline.PostPass:
				if (m_IsTransparent)
				{
					if (!forwardRenderer.NeedStencilInTransparentPass)
					{
						ConfigureTarget(ScriptableRenderer.GetActiveColorAttachments(), ScriptableRenderer.GetActiveDepthAttachment());
					}
					else
					{
						flag = true;
					}
				}
				break;
			}
		}
		if (flag)
		{
			m_lColorAttachments[0] = forwardRenderer.activeCameraColorAttachment.Identifier();
			m_lColorAttachments[1] = ((forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget) ? forwardRenderer.activeCameraColorAttachmentExt.Identifier() : ((RenderTargetIdentifier)0));
			m_lDepthAttachment = forwardRenderer.activeCameraDepthAttachment.Identifier();
			ConfigureTarget(m_lColorAttachments, m_lDepthAttachment);
		}
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
		if (forwardRenderer.RenderType != CameraRenderType.Base)
		{
			return;
		}
		if (forwardRenderer.MobilePlatform)
		{
			ConfigureMobile(cmd, cameraTextureDescriptor);
			return;
		}
		if (forwardRenderer != null)
		{
			m_lDepthAttachment = forwardRenderer.activeCameraDepthAttachment.Identifier();
			m_lColorAttachments[0] = forwardRenderer.activeCameraColorAttachment.Identifier();
		}
		if (forwardRenderer != null && forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget)
		{
			m_lColorAttachments[1] = forwardRenderer.activeCameraColorAttachmentExt.Identifier();
			if (SupportMotionVector)
			{
				m_lColorAttachments[2] = forwardRenderer.activeCameraMotionVectorAttchment.Identifier();
			}
		}
		if (0 == 0 || !m_IsTransparent)
		{
			ConfigureTarget(m_lColorAttachments, m_lDepthAttachment);
		}
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		overrideCameraTarget = false;
		m_lColorAttachments[0] = BuiltinRenderTextureType.CameraTarget;
		for (int i = 1; i < m_lColorAttachments.Length; i++)
		{
			m_lColorAttachments[i] = 0;
		}
		m_lDepthAttachment = BuiltinRenderTextureType.CameraTarget;
		m_ColorAttachments[0] = BuiltinRenderTextureType.CameraTarget;
		m_ColorAttachments[1] = 0;
		m_DepthAttachment = BuiltinRenderTextureType.CameraTarget;
		ConfigureClear(ClearFlag.None, Color.black);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CameraData cameraData = renderingData.cameraData;
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		VolumeStack stack = VolumeManager.instance.stack;
		m_ExponentialHeightFog = stack.GetComponent<ExponentialHeightFog>();
		bool flag = m_ExponentialHeightFog.IsActive();
		if (flag && m_ExponentialHeightFog.LinearFogEnabled.value)
		{
			if (m_MobilePlatform || m_IsTransparent)
			{
				Vector4 value = new Vector4(0f, 1f, 1f / (m_ExponentialHeightFog.LinearFogEnd.value - m_ExponentialHeightFog.LinearFogStart.value), (0f - m_ExponentialHeightFog.LinearFogStart.value) / (m_ExponentialHeightFog.LinearFogEnd.value - m_ExponentialHeightFog.LinearFogStart.value));
				value = new Vector4(0f, m_ExponentialHeightFog.LinearFogEnabled.value ? 1f : 0f, value.z, value.w);
				commandBuffer.SetGlobalVector(ShaderConstants._GFFogParams, value);
				commandBuffer.SetGlobalVector(ShaderConstants._GFFogColor, m_ExponentialHeightFog.LinearFogColor.value.linear);
				commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.LinearFog);
			}
			else
			{
				commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.LinearFog);
			}
		}
		else
		{
			commandBuffer.SetGlobalVector(ShaderConstants._GFFogParams, new Vector4(0f, 1f, -1f, -100000f));
			commandBuffer.SetGlobalColor(ShaderConstants._GFFogColor, Color.white);
			commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.LinearFog);
		}
		m_ExponentialHeightFog.ReInitValue(commandBuffer);
		if (flag && m_ExponentialHeightFog.ExponentialHeightFogEnabled.value && cameraData.postProcessEnabled)
		{
			m_ExponentialHeightFog.CaculateExponentialHeightFog(cameraData.camera.transform.position.y, commandBuffer);
			if (m_MobilePlatform || m_IsTransparent)
			{
				commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.ExponentialHeightFog);
			}
			else
			{
				commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.ExponentialHeightFog);
			}
		}
		else
		{
			commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.ExponentialHeightFog);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
