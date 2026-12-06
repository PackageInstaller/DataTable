using System;

namespace UnityEngine.Rendering.Universal;

public class RendererFeature_Rain : ScriptableRendererFeature
{
	[Serializable]
	public class RainSettings
	{
		public RenderPassEvent Event = RenderPassEvent.AfterRenderingTransparents;

		public FilterMode filterMode = FilterMode.Bilinear;

		public string textureId = "_MainTex";
	}

	public enum Target
	{
		Color,
		Texture
	}

	internal class RenderPass_ScreenRain : ScriptableRenderPass
	{
		public RainSettings settings;

		private RenderTargetHandle m_TemporaryColorTexture;

		private string m_ProfilerTag;

		private RenderTargetIdentifier source { get; set; }

		private RenderTargetHandle destination { get; set; }

		public RenderPass_ScreenRain(RainSettings rainSettings, string tag)
		{
			renderPassEvent = rainSettings.Event;
			settings = rainSettings;
			m_ProfilerTag = tag;
			m_TemporaryColorTexture.Init("_TemporaryColorTexture");
		}

		public void Setup(RenderTargetIdentifier source, RenderTargetHandle destination)
		{
			this.source = source;
			this.destination = destination;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get(m_ProfilerTag);
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.depthBufferBits = 0;
			if (destination == RenderTargetHandle.CameraTarget)
			{
				commandBuffer.GetTemporaryRT(m_TemporaryColorTexture.id, cameraTargetDescriptor, settings.filterMode);
				Blit(commandBuffer, source, m_TemporaryColorTexture.Identifier(), blitMaterial);
				Blit(commandBuffer, m_TemporaryColorTexture.Identifier(), source);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			if (destination == RenderTargetHandle.CameraTarget)
			{
				cmd.ReleaseTemporaryRT(m_TemporaryColorTexture.id);
			}
		}
	}

	public RainSettings settings = new RainSettings();

	private RenderTargetHandle m_RenderTextureHandle;

	private RenderPass_ScreenRain rainPass;

	private static Material blitMaterial;

	private static bool enableFeature;

	public static void SetActiveFeature(bool active)
	{
		enableFeature = active;
		if (!enableFeature)
		{
			blitMaterial = null;
		}
	}

	public static bool IsFeatureActive()
	{
		return enableFeature;
	}

	public static void SetRainMaterial(Material rainMaterial)
	{
		if (rainMaterial != null)
		{
			blitMaterial = rainMaterial;
		}
	}

	public override void Create()
	{
		rainPass = new RenderPass_ScreenRain(settings, name);
		m_RenderTextureHandle.Init(settings.textureId);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (enableFeature)
		{
			RenderTargetIdentifier cameraColorTarget = renderer.cameraColorTarget;
			RenderTargetHandle cameraTarget = RenderTargetHandle.CameraTarget;
			if (!(blitMaterial == null))
			{
				rainPass.Setup(cameraColorTarget, cameraTarget);
				renderer.EnqueuePass(rainPass);
			}
		}
	}
}
