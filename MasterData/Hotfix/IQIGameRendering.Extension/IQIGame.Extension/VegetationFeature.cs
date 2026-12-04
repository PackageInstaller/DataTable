using System;
using IQIGame.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Extension;

public class VegetationFeature : ScriptableRendererFeature
{
	[Serializable]
	public struct Setting
	{
		public string camera;

		public ComputeShader cullingCS;

		public bool editorNoCulling;
	}

	private class VegetationPass : ScriptableRenderPass
	{
		private string passTag;

		private ProfilingSampler sampler;

		private bool surportBuffer;

		private bool noCullingInEditorMode;

		public VegetationPass(Setting setting, bool surportStructedBuffer)
		{
			passTag = GameRender.Vegetation;
			sampler = new ProfilingSampler(passTag);
			renderPassEvent = RenderPassEvent.BeforeRenderingOpaques;
			surportBuffer = surportStructedBuffer;
			noCullingInEditorMode = setting.editorNoCulling;
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			Vegetation.Instance.OnCameraSetup(renderingData.cameraData.renderer.cameraColorTarget, renderingData.cameraData.renderer.cameraDepthTarget);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get(GameRender.Vegetation);
			int vegetationFieldLength = GameRenderLOD.Instance.VegetationFieldLength;
			int vegetationFieldTolerance = GameRenderLOD.Instance.VegetationFieldTolerance;
			bool culling = GameRenderLOD.Instance.VegetationCulling;
			if (!Application.isPlaying && noCullingInEditorMode)
			{
				culling = false;
			}
			using (new ProfilingScope(null, sampler))
			{
				Vegetation.Instance.Execute(commandBuffer, renderingData.cameraData, vegetationFieldLength, vegetationFieldTolerance, culling, surportBuffer);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		public void Dispose()
		{
			Vegetation.Instance.Dispose();
		}
	}

	private VegetationPass pass;

	public Setting setting;

	public override void Create()
	{
		if (!GameRenderLOD.Instance.SupportInstancing)
		{
			Debug.LogWarning("当前驱动不支持Instancing");
			return;
		}
		if (!GameRenderLOD.Instance.SupportComputeBuffer)
		{
			Debug.LogWarning("当前驱动不支持间接绘制");
		}
		pass = new VegetationPass(setting, GameRenderLOD.Instance.SupportComputeBuffer);
		Vegetation.Instance.Init(setting.cullingCS);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (pass != null)
		{
			if (renderingData.cameraData.isSceneViewCamera)
			{
				renderer.EnqueuePass(pass);
			}
			else if (GameRenderLOD.Instance.SupportInstancing && GameRenderLOD.Instance.GetState(GameRender.FeatureStateType.Vegetation) && GameRender.CameraTagEqual(setting.camera, ref renderingData.cameraData))
			{
				renderer.EnqueuePass(pass);
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		pass?.Dispose();
		pass = null;
	}
}
