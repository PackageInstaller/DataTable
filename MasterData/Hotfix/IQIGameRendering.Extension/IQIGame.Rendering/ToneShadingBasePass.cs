using System.Collections.Generic;
using IQIGame.Extension;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

internal abstract class ToneShadingBasePass : ScriptableRenderPass
{
	protected FilteringSettings filter;

	protected List<ShaderTagId> shaderTagList = new List<ShaderTagId>();

	protected abstract string mode { get; }

	protected abstract string passTag { get; }

	protected abstract RenderQueueType renderQueue { get; }

	protected abstract RenderPassEvent passEvent { get; }

	protected abstract bool ExecuteOperable { get; }

	protected void Init()
	{
		profilingSampler = new ProfilingSampler(passTag);
		filter = new FilteringSettings(RenderQueueRange.all);
		shaderTagList.Add(new ShaderTagId(mode));
		renderPassEvent = passEvent;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		SortingCriteria sortingCriteria = ((renderQueue == RenderQueueType.Transparent) ? SortingCriteria.CommonTransparent : renderingData.cameraData.defaultOpaqueSortFlags);
		DrawingSettings drawingSettings = CreateDrawingSettings(shaderTagList, ref renderingData, sortingCriteria);
		drawingSettings.overrideMaterial = null;
		drawingSettings.overrideMaterialPassIndex = 0;
		CommandBuffer commandBuffer = CommandBufferPool.Get();
		using (new ProfilingScope(commandBuffer, profilingSampler))
		{
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filter);
			if (ExecuteOperable)
			{
				Operable.Instance.Execute(commandBuffer);
			}
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
