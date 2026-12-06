using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal.Internal;

public class DrawFurPass : ScriptableRenderPass
{
	private FilteringSettings m_FilteringSettings;

	private RenderStateBlock m_RenderStateBlock;

	private List<ShaderTagId> m_ShaderTagIdList = new List<ShaderTagId>();

	private string m_ProfilerTag;

	private ProfilingSampler m_ProfilingSampler;

	private int m_FurPassNum = 15;

	public DrawFurPass(string profilerTag, RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask, StencilState stencilState, int stencilReference)
	{
		m_ProfilerTag = profilerTag;
		m_ProfilingSampler = new ProfilingSampler(profilerTag);
		m_ShaderTagIdList.Add(new ShaderTagId("GFFurSurface"));
		for (int i = 1; i < m_FurPassNum; i++)
		{
			m_ShaderTagIdList.Add(new ShaderTagId("GFFurStep" + i));
		}
		renderPassEvent = evt;
		m_FilteringSettings = new FilteringSettings(renderQueueRange, layerMask);
		m_RenderStateBlock = new RenderStateBlock(RenderStateMask.Nothing);
		if (stencilState.enabled)
		{
			m_RenderStateBlock.stencilReference = stencilReference;
			m_RenderStateBlock.mask = RenderStateMask.Stencil;
			m_RenderStateBlock.stencilState = stencilState;
		}
		depthStoreAction = ((renderQueueRange == RenderQueueRange.transparent) ? RenderBufferStoreAction.DontCare : RenderBufferStoreAction.Store);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get(m_ProfilerTag);
		using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
		{
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			SortingCriteria sortingCriteria = SortingCriteria.CommonTransparent;
			DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagIdList, ref renderingData, sortingCriteria);
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings, ref m_RenderStateBlock);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
