using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace RendererFeatures;

public class FurShellRendererFeature : ScriptableRendererFeature
{
	public class FurShellPass : ScriptableRenderPass
	{
		private const string k_ProfilerTag = "Fur Shell Pass";

		private int m_ShellLayerCount;

		private ProfilingSampler m_ProfilingSampler;

		private ShaderTagId m_ShaderTagId;

		private FilteringSettings m_FilteringSettings;

		private static readonly int s_FurShellFactorID = Shader.PropertyToID("_FurShellFactor");

		public FurShellPass(int shellLayerCount)
		{
			m_ShellLayerCount = shellLayerCount;
			m_ColorAttachments = new RenderTargetIdentifier[8]
			{
				BuiltinRenderTextureType.CameraTarget,
				0,
				0,
				0,
				0,
				0,
				0,
				0
			};
			m_ProfilingSampler = new ProfilingSampler("Fur Shell Pass");
			m_ShaderTagId = new ShaderTagId("GFCharForward");
			m_FilteringSettings = new FilteringSettings(RenderQueueRange.opaque, -1, 2147483648u);
			renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
			if (forwardRenderer.MobilePlatform)
			{
				ConfigureTarget(forwardRenderer.activeCameraColorAttachment.Identifier(), forwardRenderer.activeCameraDepthAttachment.Identifier());
				return;
			}
			if (forwardRenderer != null)
			{
				m_DepthAttachment = forwardRenderer.activeCameraDepthAttachment.Identifier();
				m_ColorAttachments[0] = forwardRenderer.activeCameraColorAttachment.Identifier();
			}
			if (forwardRenderer != null && forwardRenderer.activeCameraColorAttachmentExt.Identifier() != BuiltinRenderTextureType.CameraTarget)
			{
				m_ColorAttachments[1] = forwardRenderer.activeCameraColorAttachmentExt.Identifier();
				if (SupportMotionVector)
				{
					m_ColorAttachments[2] = forwardRenderer.activeCameraMotionVectorAttchment.Identifier();
				}
			}
			ConfigureTarget(m_ColorAttachments, m_DepthAttachment);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get("Fur Shell Pass");
			using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
			{
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagId, ref renderingData, renderingData.cameraData.defaultOpaqueSortFlags);
				if (SupportMotionVector)
				{
					drawingSettings.perObjectData |= PerObjectData.MotionVectors;
					drawingSettings.enableDynamicBatching = renderingData.supportsDynamicBatching;
					drawingSettings.enableInstancing = true;
				}
				for (int i = 0; i < m_ShellLayerCount; i++)
				{
					commandBuffer.SetGlobalVector(s_FurShellFactorID, new Vector4((float)(i + 1) / (float)m_ShellLayerCount, 1f, 0f, 0f));
					context.ExecuteCommandBuffer(commandBuffer);
					context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings);
					commandBuffer.Clear();
				}
				commandBuffer.SetGlobalVector(s_FurShellFactorID, Vector4.zero);
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
			}
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Release();
		}
	}

	[Range(1f, 64f)]
	public int shellLayerCount = 32;

	private FurShellPass m_FurShellPass;

	public override void Create()
	{
		m_FurShellPass = new FurShellPass(shellLayerCount);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		renderer.EnqueuePass(m_FurShellPass);
	}
}
