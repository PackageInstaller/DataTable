using System;
using IQIGame.Extension;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public class SceneViewBakeFeature : ScriptableRendererFeature
{
	[Serializable]
	public struct Setting
	{
		public RenderPassEvent _event;

		public RenderTexture rtAsset;

		public bool enable;
	}

	private class SceneViewBakePass : ScriptableRenderPass
	{
		private string passTag;

		private ProfilingSampler sampler;

		private RenderTexture targetRT;

		private bool enabled;

		private RenderTargetIdentifier sourceTarget;

		public SceneViewBakePass(Setting setting)
		{
			passTag = GameRender.Weather;
			sampler = new ProfilingSampler(passTag);
			renderPassEvent = setting._event;
			enabled = setting.enable;
			targetRT = setting.rtAsset;
		}

		public void Setup(ref RenderingData renderingData)
		{
			sourceTarget = renderingData.cameraData.renderer.cameraColorTarget;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (!enabled)
			{
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get(GameRender.Weather);
			using (new ProfilingScope(null, sampler))
			{
				ScriptableRenderer renderer = renderingData.cameraData.renderer;
				SceneViewBake.Instance.SetCameraData(renderPassEvent, renderingData.cameraData);
				RenderTexture orAddCachedCapture = SceneViewBake.Instance.GetOrAddCachedCapture(renderPassEvent, targetRT);
				if (orAddCachedCapture != null)
				{
					commandBuffer.Blit(renderer.cameraColorTarget, orAddCachedCapture);
				}
			}
			commandBuffer.SetRenderTarget(sourceTarget);
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		public void Dispose()
		{
			SceneViewBake.Instance.RemoveCapture(renderPassEvent);
		}
	}

	private SceneViewBakePass pass;

	public Setting setting;

	public override void Create()
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (pass != null && setting.enable && renderingData.cameraData.isSceneViewCamera)
		{
			pass.Setup(ref renderingData);
			renderer.EnqueuePass(pass);
		}
	}

	protected override void Dispose(bool disposing)
	{
		SceneViewBake.Instance.ClearCatures();
		pass?.Dispose();
	}
}
