using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public class WeatherFeature : ScriptableRendererFeature
{
	[Serializable]
	public struct Setting
	{
		public List<string> camera;

		public Mesh curtainMesh;

		public Texture rippleTex;
	}

	private class WeatherPass : ScriptableRenderPass
	{
		private string passTag;

		private ProfilingSampler sampler;

		private Mesh curtainMesh;

		private Texture rippleTex;

		public WeatherPass(Setting setting)
		{
			passTag = GameRender.Weather;
			sampler = new ProfilingSampler(passTag);
			renderPassEvent = RenderPassEvent.AfterRendering;
			curtainMesh = setting.curtainMesh;
			rippleTex = setting.rippleTex;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get(GameRender.Weather);
			using (new ProfilingScope(null, sampler))
			{
				Weather.Instance.Execute(commandBuffer, renderingData.cameraData, curtainMesh, rippleTex);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}
	}

	private WeatherPass pass;

	public Setting setting;

	public override void Create()
	{
		if (setting.camera == null)
		{
			setting.camera = new List<string>();
		}
		pass = new WeatherPass(setting);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (GameRenderLOD.Instance.GetState(GameRender.FeatureStateType.Weather) && GameRender.CameraTagsOrSceneCamera(setting.camera, renderingData.cameraData))
		{
			renderer.EnqueuePass(pass);
		}
	}
}
