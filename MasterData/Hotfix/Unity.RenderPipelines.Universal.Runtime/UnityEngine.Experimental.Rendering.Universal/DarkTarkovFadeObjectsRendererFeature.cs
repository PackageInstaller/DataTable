using UnityEngine.Rendering.Universal;

namespace UnityEngine.Experimental.Rendering.Universal;

public class DarkTarkovFadeObjectsRendererFeature : ScriptableRendererFeature
{
	public RenderObjects.RenderObjectsSettings settings = new RenderObjects.RenderObjectsSettings();

	private DarkTarkovFadeObjectsRenderPass renderObjectsPass;

	public override void Create()
	{
		RenderObjects.FilterSettings filterSettings = settings.filterSettings;
		renderObjectsPass = new DarkTarkovFadeObjectsRenderPass(settings.passTag, settings.Event, filterSettings.PassNames, filterSettings.RenderQueueType, filterSettings.LayerMask, settings.cameraSettings, settings.cullCameraName);
		renderObjectsPass.overrideMaterial = settings.overrideMaterial;
		renderObjectsPass.overrideMaterialPassIndex = settings.overrideMaterialPassIndex;
		if (settings.overrideDepthState)
		{
			renderObjectsPass.SetDetphState(settings.enableWrite, settings.depthCompareFunction);
		}
		if (settings.stencilSettings.overrideStencilState)
		{
			renderObjectsPass.SetStencilState(settings.stencilSettings.stencilReference, settings.stencilSettings.stencilCompareFunction, settings.stencilSettings.passOperation, settings.stencilSettings.failOperation, settings.stencilSettings.zFailOperation);
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		renderObjectsPass.renderer = renderer;
		renderer.EnqueuePass(renderObjectsPass);
		MainRenderPass = renderObjectsPass;
	}
}
