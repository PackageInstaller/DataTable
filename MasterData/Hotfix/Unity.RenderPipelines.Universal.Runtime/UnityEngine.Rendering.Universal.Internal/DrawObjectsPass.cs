using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal.Internal;

public class DrawObjectsPass : ScriptableRenderPass
{
	private FilteringSettings m_FilteringSettings;

	private RenderStateBlock m_RenderStateBlock;

	private List<ShaderTagId> m_ShaderTagIdList = new List<ShaderTagId>();

	private string m_ProfilerTag;

	private ProfilingSampler m_ProfilingSampler;

	private bool m_IsOpaque;

	private RenderTargetIdentifier[] m_lColorAttachments;

	private RenderTargetIdentifier m_lDepthAttachment;

	private Material m_Mat;

	private Material m_CopyDepthMat;

	private ResolutionQuality m_ResQuality;

	public DrawObjectsPass(string profilerTag, bool opaque, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference)
	{
		m_ProfilerTag = profilerTag;
		m_ProfilingSampler = new ProfilingSampler(profilerTag);
		if (!opaque)
		{
			m_ShaderTagIdList.Add(new ShaderTagId("SRPDefaultUnlit"));
			m_ShaderTagIdList.Add(new ShaderTagId("RGBSeparateR"));
			m_ShaderTagIdList.Add(new ShaderTagId("RGBSeparateG"));
			m_ShaderTagIdList.Add(new ShaderTagId("RGBSeparateB"));
			m_ShaderTagIdList.Add(new ShaderTagId("GFCharTransBack"));
			m_ShaderTagIdList.Add(new ShaderTagId("GFLiquidTransBack"));
			m_ShaderTagIdList.Add(new ShaderTagId("UniversalForward"));
			m_ShaderTagIdList.Add(new ShaderTagId("GFCharTransDirOutline"));
		}
		else
		{
			m_ShaderTagIdList.Add(new ShaderTagId("GFCharOpaqueBack"));
			m_ShaderTagIdList.Add(new ShaderTagId("UniversalForward"));
			m_ShaderTagIdList.Add(new ShaderTagId("SRPDefaultUnlit"));
		}
		renderPassEvent = evt;
		m_FilteringSettings = new FilteringSettings(renderQueueRange, layerMask);
		m_FilteringSettings.renderingLayerMask = (uint)(~(1 << ScriptableRenderPass.AdditionallightShadowRenderLayer));
		m_RenderStateBlock = new RenderStateBlock(RenderStateMask.Nothing);
		m_IsOpaque = opaque;
		if (stencilState.enabled)
		{
			m_RenderStateBlock.stencilReference = stencilReference;
			m_RenderStateBlock.mask = RenderStateMask.Stencil;
			m_RenderStateBlock.stencilState = stencilState;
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
		bool flag = m_IsOpaque;
		if (forwardRenderer.MSAASamples > 1)
		{
			depthStoreAction = RenderBufferStoreAction.DontCare;
			if (depthPassPipeline == DepthPassPipeline.PostPass)
			{
				if (!m_IsOpaque)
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
				if (!m_IsOpaque)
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
		bool flag = m_ResQuality != ResolutionQuality.Full;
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
		if (!flag || m_IsOpaque)
		{
			ConfigureTarget(m_lColorAttachments, m_lDepthAttachment);
		}
	}

	public void SetResolutionParams(Material mat, Material copyDepthMat, ResolutionQuality resQuality)
	{
		m_Mat = mat;
		m_CopyDepthMat = copyDepthMat;
		m_ResQuality = resQuality;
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
		CommandBuffer commandBuffer = CommandBufferPool.Get(m_ProfilerTag);
		ref CameraData cameraData = ref renderingData.cameraData;
		using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
		{
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			SortingCriteria sortingCriteria = (m_IsOpaque ? renderingData.cameraData.defaultOpaqueSortFlags : SortingCriteria.CommonTransparent);
			_ = renderer;
			if (cameraData.opaqueDepthOnlyEnabled && m_IsOpaque)
			{
				DrawingSettings drawingSettings = CreateDrawingSettings(new ShaderTagId("DepthOnly"), ref renderingData, sortingCriteria);
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings, ref m_RenderStateBlock);
			}
			DrawingSettings drawingSettings2 = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, sortingCriteria);
			if (SupportMotionVector && m_IsOpaque)
			{
				drawingSettings2.perObjectData |= PerObjectData.MotionVectors;
				drawingSettings2.enableDynamicBatching = renderingData.supportsDynamicBatching;
				drawingSettings2.enableInstancing = true;
			}
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings2, ref m_FilteringSettings, ref m_RenderStateBlock);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
