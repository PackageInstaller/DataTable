using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal.Internal;

public class PostProcessMaskPass : ScriptableRenderPass
{
	private FilteringSettings m_OpaqueFilteringSettings;

	private FilteringSettings m_TransparentFilteringSettings;

	private RenderStateBlock m_RenderStateBlock;

	private List<ShaderTagId> m_ShaderTagIdList = new List<ShaderTagId>();

	private string m_ProfilerTag;

	private ProfilingSampler m_ProfilingSampler;

	private RenderTargetIdentifier[] m_lColorAttachments;

	private RenderTargetIdentifier m_lDepthAttachment;

	private RenderTargetHandle m_Mask;

	public PostProcessMaskPass(string profilerTag, RenderPassEvent evt)
	{
		m_ProfilerTag = profilerTag;
		m_ProfilingSampler = new ProfilingSampler(profilerTag);
		renderPassEvent = evt;
		m_OpaqueFilteringSettings = new FilteringSettings(RenderQueueRange.opaque);
		m_TransparentFilteringSettings = new FilteringSettings(RenderQueueRange.transparent);
		m_RenderStateBlock = new RenderStateBlock(RenderStateMask.Nothing);
		m_lColorAttachments = new RenderTargetIdentifier[2]
		{
			BuiltinRenderTextureType.CameraTarget,
			BuiltinRenderTextureType.CameraTarget
		};
	}

	public void Setup(in RenderTargetHandle mask, string[] shaderTags, LayerMask layerMask)
	{
		m_Mask = mask;
		m_ShaderTagIdList.Clear();
		if (shaderTags != null && shaderTags.Length != 0)
		{
			foreach (string name in shaderTags)
			{
				m_ShaderTagIdList.Add(new ShaderTagId(name));
			}
		}
		else
		{
			m_ShaderTagIdList.Add(new ShaderTagId("UniversalForward"));
			m_ShaderTagIdList.Add(new ShaderTagId("LightweightForward"));
			m_ShaderTagIdList.Add(new ShaderTagId("SRPDefaultUnlit"));
			m_ShaderTagIdList.Add(new ShaderTagId("GFCharForward"));
		}
		m_OpaqueFilteringSettings.layerMask = layerMask;
		m_TransparentFilteringSettings.layerMask = layerMask;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		RenderTextureDescriptor desc = cameraTextureDescriptor;
		desc.msaaSamples = 1;
		desc.depthBufferBits = 0;
		cmd.GetTemporaryRT(m_Mask.id, desc, FilterMode.Bilinear);
		ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
		if (forwardRenderer != null && forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget)
		{
			m_lColorAttachments[0] = m_Mask.Identifier();
			m_lColorAttachments[1] = forwardRenderer.activeCameraColorAttachmentExt.Identifier();
			m_lDepthAttachment = forwardRenderer.activeCameraDepthAttachment.Identifier();
			ConfigureTarget(m_lColorAttachments, m_lDepthAttachment);
			ConfigureClear(ClearFlag.Color, Color.black);
		}
		else
		{
			ConfigureTarget(m_Mask.Identifier(), forwardRenderer.activeCameraDepthAttachment.Identifier());
			ConfigureClear(ClearFlag.Color, Color.black);
		}
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		overrideCameraTarget = false;
		m_ColorAttachments[0] = BuiltinRenderTextureType.CameraTarget;
		m_ColorAttachments[1] = 0;
		m_DepthAttachment = BuiltinRenderTextureType.CameraTarget;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get(m_ProfilerTag);
		using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
		{
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			SortingCriteria defaultOpaqueSortFlags = renderingData.cameraData.defaultOpaqueSortFlags;
			DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, defaultOpaqueSortFlags);
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_OpaqueFilteringSettings, ref m_RenderStateBlock);
			SortingCriteria sortingCriteria = SortingCriteria.CommonTransparent;
			DrawingSettings drawingSettings2 = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, sortingCriteria);
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings2, ref m_TransparentFilteringSettings, ref m_RenderStateBlock);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
