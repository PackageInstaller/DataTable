using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public class CustomPrePassFeature : ScriptableRendererFeature
{
	[Serializable]
	public struct Setting
	{
		public string cameraTag;

		public LayerMask layerMask;

		public RenderPassEvent _event;
	}

	private class CustomPrePass : ScriptableRenderPass
	{
		private string passTag;

		private ProfilingSampler sampler;

		private RenderTargetHandle sourceColor;

		private RenderTargetHandle sourceDepth;

		private RenderQueueType renderQueue;

		private ShaderTagId shaderTag;

		private FilteringSettings filter;

		private RenderTargetHandle targetHandle;

		public CustomPrePass(Setting setting)
		{
			passTag = GameRender.PrePlanarShadow;
			sampler = new ProfilingSampler(passTag);
			renderPassEvent = setting._event;
			renderQueue = RenderQueueType.Opaque;
			filter = new FilteringSettings(RenderQueueRange.all, setting.layerMask);
			shaderTag = new ShaderTagId(GameRender.PrePlanarShadow);
			targetHandle = default;
			targetHandle.Init(GameRender.PrePlanarShadow);
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			sourceColor = new RenderTargetHandle(renderingData.cameraData.renderer.cameraColorTarget);
			sourceDepth = new RenderTargetHandle(renderingData.cameraData.renderer.cameraDepthTarget);
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.colorFormat = RenderTextureFormat.R8;
			cameraTargetDescriptor.msaaSamples = 1;
			cameraTargetDescriptor.depthBufferBits = 0;
			cameraTargetDescriptor.depthStencilFormat = GraphicsFormat.None;
			cmd.GetTemporaryRT(targetHandle.id, cameraTargetDescriptor, FilterMode.Point);
			cmd.SetGlobalTexture("_CustomPrePassTex", targetHandle.Identifier());
			ConfigureTarget(targetHandle.Identifier());
			ConfigureClear(ClearFlag.All, Color.black);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get(GameRender.PrePlanarShadow);
			using (new ProfilingScope(commandBuffer, sampler))
			{
				SortingCriteria sortingCriteria = ((renderQueue == RenderQueueType.Transparent) ? SortingCriteria.CommonTransparent : renderingData.cameraData.defaultOpaqueSortFlags);
				DrawingSettings drawingSettings = CreateDrawingSettings(shaderTag, ref renderingData, sortingCriteria);
				drawingSettings.overrideMaterial = null;
				drawingSettings.overrideMaterialPassIndex = 0;
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filter);
			}
			commandBuffer.SetRenderTarget(sourceColor.Identifier(), sourceDepth.Identifier());
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			CommandBufferPool.Release(commandBuffer);
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
			if (cmd == null)
			{
				throw new ArgumentNullException("cmd");
			}
			cmd.ReleaseTemporaryRT(targetHandle.id);
		}
	}

	private CustomPrePass pass;

	public Setting setting;

	public override void Create()
	{
		pass = new CustomPrePass(setting);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (GameRenderLOD.Instance.GetState(GameRender.FeatureStateType.PrePass) && GameRender.CameraTagOrSceneCamera(setting.cameraTag, renderingData.cameraData))
		{
			renderer.EnqueuePass(pass);
		}
	}
}
