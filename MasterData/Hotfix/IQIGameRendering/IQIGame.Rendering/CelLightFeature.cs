using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public class CelLightFeature : ScriptableRendererFeature
{
	public enum LightDebugType
	{
		None,
		LightMap,
		Mesh
	}

	[Serializable]
	public class Setting
	{
		public bool useScreenSpaceShadowMap;

		[Range(0f, 8f)]
		public int ShadowMapDownSampling;

		public Vector3 offsetToMainCamera;

		public float orthographicSize;

		public LayerMask layerMask;

		[Space(10f)]
		public string[] cameras;
	}

	private class CelLightRenderPass : ScriptableRenderPass
	{
		private const string profilingKey = "CelLightFeature";

		private const string lightMapKey = "_CelLightLigtingMap";

		private const string lightMapBlurKey = "_CelLightLigtingMapBlur";

		private const string shadowMapKey = "_CelLightShadowMap";

		private Setting setting;

		private RenderTargetHandle lightMapHandle;

		private RenderTargetHandle shadowMapHandle;

		private RenderTargetHandle sourceColor;

		private RenderTargetHandle sourceDepth;

		public CelLightRenderPass(Setting set)
		{
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			GameRender.Instance.SetupLights(cmd);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}
	}

	private CelLightRenderPass lightPass;

	public Setting setting;

	public override void Create()
	{
		lightPass = new CelLightRenderPass(setting);
		lightPass.renderPassEvent = RenderPassEvent.BeforeRendering;
		GameRender.Instance.CreateLight();
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (GameRender.CameraTagsOrSceneCamera(setting.cameras, renderingData.cameraData))
		{
			renderer.EnqueuePass(lightPass);
		}
	}
}
