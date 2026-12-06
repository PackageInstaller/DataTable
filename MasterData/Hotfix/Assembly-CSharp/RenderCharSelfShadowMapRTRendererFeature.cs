using UnityEngine.Rendering.Universal;

public class RenderCharSelfShadowMapRTRendererFeature : ScriptableRendererFeature
{
	private GFDLAMFINLM _renderPass;

	public override void Create()
	{
		_renderPass = new GFDLAMFINLM();
		_renderPass.renderPassEvent = RenderPassEvent.BeforeRenderingPrepasses;
	}

	public override void AddRenderPasses(ScriptableRenderer PIKMELFJMGI, ref RenderingData GJCEDKMLBNI)
	{
		PIKMELFJMGI.EnqueuePass(_renderPass);
	}
}
