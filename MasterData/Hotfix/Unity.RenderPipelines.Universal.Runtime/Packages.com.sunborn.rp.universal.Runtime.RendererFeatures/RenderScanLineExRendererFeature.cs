using UnityEngine.Rendering.Universal;

namespace Packages.com.sunborn.rp.universal.Runtime.RendererFeatures;

public class RenderScanLineExRendererFeature : ScriptableRendererFeature
{
	private RenderScanLineExRenderPass _renderPass;

	public override void Create()
	{
		name = "RenderScanLineExRendererFeature";
		_renderPass = new RenderScanLineExRenderPass();
		_renderPass.renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		_renderPass.renderer = renderer;
		renderer.EnqueuePass(_renderPass);
	}
}
