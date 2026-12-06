using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering.Universal.Internal;

public class KWS_WaterSystemRendererFeature : ScriptableRendererFeature, IDisposable
{
	[Serializable]
	public class RenderObjectsSettings
	{
		public RenderPassEvent Event = RenderPassEvent.AfterRenderingOpaques;

		public RenderObjects.FilterSettings filterSettings = new RenderObjects.FilterSettings();
	}

	private JCBLLFLFHJE maskDepthPass;

	private BFINDNDPPLB depthCopyPass;

	private NEHGHDKGBHM volumeLightingPass;

	private GHENNLFILHA causticDecalRenderPass;

	private DBEDGKJEINK screenSpaceReflectionPass;

	private KLGIDKFAKAN offscreenRenderingRenderPass;

	private CPEKDMEPNHG drawToDepthRenderPass;

	public RenderObjectsSettings settings = new RenderObjectsSettings();

	private RenderObjectsPass renderObjectsPass;

	private Shader samplingShader;

	private Material samplingMaterial;

	private CopyColorPass grabColorPass;

	private RenderTargetHandle tempHandler;

	public override void AddRenderPasses(ScriptableRenderer PIKMELFJMGI, ref RenderingData GJCEDKMLBNI)
	{
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		Camera camera = GJCEDKMLBNI.cameraData.camera;
		if (GJCEDKMLBNI.cameraData.camera.cameraType != CameraType.Preview && GJCEDKMLBNI.cameraData.camera.cameraType != CameraType.Reflection && !camera.name.Contains("Water") && !(waterSystem == null) && !(waterSystem.currentWaterMesh == null) && !(waterSystem.waterMeshGO == null) && waterSystem.waterMeshGO.activeSelf)
		{
			if (waterSystem.UseVolumetricLight || waterSystem.UseCausticEffect || waterSystem.UseUnderwaterEffect)
			{
				maskDepthPass.EKAFLOPAEEJ(camera);
				PIKMELFJMGI.EnqueuePass(maskDepthPass);
			}
			depthCopyPass.EKAFLOPAEEJ();
			PIKMELFJMGI.EnqueuePass(depthCopyPass);
			if (waterSystem.ReflectionMode == WaterSystem.AAGLBOIDABD.ScreenSpaceReflection)
			{
				screenSpaceReflectionPass.EKAFLOPAEEJ();
				PIKMELFJMGI.EnqueuePass(screenSpaceReflectionPass);
			}
			if (waterSystem.UseVolumetricLight)
			{
				volumeLightingPass.EKAFLOPAEEJ();
				PIKMELFJMGI.EnqueuePass(volumeLightingPass);
			}
			if (waterSystem.UseCausticEffect)
			{
				causticDecalRenderPass.EKAFLOPAEEJ();
				PIKMELFJMGI.EnqueuePass(causticDecalRenderPass);
			}
			if (waterSystem.OffscreenRendering)
			{
				PIKMELFJMGI.EnqueuePass(offscreenRenderingRenderPass);
			}
			if (waterSystem.DrawToPosteffectsDepth && GJCEDKMLBNI.cameraData.camera.cameraType != CameraType.SceneView)
			{
				drawToDepthRenderPass.EKAFLOPAEEJ();
				PIKMELFJMGI.EnqueuePass(drawToDepthRenderPass);
			}
			CIHHKNEMBCP();
			ForwardRenderer forwardRenderer = PIKMELFJMGI as ForwardRenderer;
			grabColorPass.Setup(forwardRenderer.activeCameraColorAttachment, tempHandler, Downsampling.None);
			PIKMELFJMGI.EnqueuePass(grabColorPass);
			renderObjectsPass.renderer = PIKMELFJMGI;
			PIKMELFJMGI.EnqueuePass(renderObjectsPass);
		}
	}

	protected void FKBEHNIDJED(bool IHBJCAIGINM)
	{
		maskDepthPass.GCOIBHGFMOC();
		depthCopyPass.GCOIBHGFMOC();
		screenSpaceReflectionPass.GCOIBHGFMOC();
		volumeLightingPass.GCOIBHGFMOC();
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(samplingShader);
	}

	private void CIHHKNEMBCP()
	{
		if (!(samplingMaterial != null) || !(samplingShader != null))
		{
			samplingShader = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Shader>("Packages/com.sunborn.rp.universal/Shaders/Utils/Sampling.shader");
			samplingMaterial = new Material(samplingShader);
			tempHandler = default;
			tempHandler.Init("_CameraColorForWater");
			grabColorPass = new CopyColorPass(settings.Event, samplingMaterial);
		}
	}

	public override void Create()
	{
		maskDepthPass = new JCBLLFLFHJE("Water.MaskDepthNormalPass", RenderPassEvent.BeforeRenderingOpaquePostProcessing);
		depthCopyPass = new BFINDNDPPLB("Water.DepthCopyPass", RenderPassEvent.BeforeRenderingOpaquePostProcessing);
		volumeLightingPass = new NEHGHDKGBHM("Water.VolumetricLighting", RenderPassEvent.BeforeRenderingOpaquePostProcessing);
		causticDecalRenderPass = new GHENNLFILHA("Water.Caustic", RenderPassEvent.BeforeRenderingOpaquePostProcessing);
		screenSpaceReflectionPass = new DBEDGKJEINK("Water.ScreenSpaceReflection", RenderPassEvent.BeforeRenderingTransparents);
		offscreenRenderingRenderPass = new KLGIDKFAKAN("Water.OffscreenMeshRendering", RenderPassEvent.AfterRenderingTransparents);
		drawToDepthRenderPass = new CPEKDMEPNHG("Water.DrawToDepthPostFX", RenderPassEvent.BeforeRenderingPostProcessing);
		RenderObjects.FilterSettings filterSettings = settings.filterSettings;
		renderObjectsPass = new RenderObjectsPass("WaterSet", settings.Event, filterSettings.PassNames, filterSettings.RenderQueueType, filterSettings.LayerMask, new RenderObjects.CustomCameraSettings(), "");
		CIHHKNEMBCP();
	}

	public void Dispose()
	{
		FKBEHNIDJED(IHBJCAIGINM: true);
	}
}
