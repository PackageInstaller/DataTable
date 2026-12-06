using UnityEngine.Rendering.Universal;

namespace GPUGrass;

public class DrawGrassRendererFeature : ScriptableRendererFeature
{
	private ENONKKFLOPN _renderPass;

	private ENONKKFLOPN _depthRenderPass;

	public override void Create()
	{
		_renderPass = new ENONKKFLOPN();
		_renderPass.renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
		_depthRenderPass = new ENONKKFLOPN();
		_depthRenderPass.renderPassEvent = RenderPassEvent.BeforeRenderingOpaques;
	}

	public override void AddRenderPasses(ScriptableRenderer PIKMELFJMGI, ref RenderingData GJCEDKMLBNI)
	{
		_renderPass.renderer = PIKMELFJMGI;
		PIKMELFJMGI.EnqueuePass(_renderPass);
		if (JIGFEFMMCMJ.IMEHFOJFKKB.PIGEEBOOFGM)
		{
			_depthRenderPass.renderer = PIKMELFJMGI;
			PIKMELFJMGI.EnqueuePass(_depthRenderPass);
		}
	}
}
