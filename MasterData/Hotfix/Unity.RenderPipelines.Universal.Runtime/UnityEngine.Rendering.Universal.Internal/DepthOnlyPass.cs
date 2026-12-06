using System;

namespace UnityEngine.Rendering.Universal.Internal;

public class DepthOnlyPass : ScriptableRenderPass
{
	private int kDepthBufferBits = 16;

	private int m_Scale = 1;

	private FilteringSettings m_FilteringSettings;

	private const string m_ProfilerTag = "Pre Depth Pass";

	private ProfilingSampler m_ProfilingSampler = new ProfilingSampler("Pre Depth Pass");

	private ShaderTagId m_ShaderTagId = new ShaderTagId("DepthOnly");

	private RenderTargetHandle destination { get; set; }

	private RenderTextureDescriptor descriptor { get; set; }

	public DepthOnlyPass(RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask)
	{
		m_FilteringSettings = new FilteringSettings(renderQueueRange, layerMask);
		renderPassEvent = evt;
	}

	public void Setup(RenderTargetHandle destination, int scale = 1)
	{
		this.destination = destination;
		m_Scale = scale;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		RenderTextureDescriptor desc = cameraTextureDescriptor;
		desc.colorFormat = RenderTextureFormat.Depth;
		desc.depthBufferBits = kDepthBufferBits;
		desc.width = cameraTextureDescriptor.width / m_Scale;
		desc.height = cameraTextureDescriptor.height / m_Scale;
		desc.msaaSamples = 1;
		cmd.GetTemporaryRT(destination.id, desc, FilterMode.Point);
		ConfigureTarget(destination.Identifier());
		ConfigureClear(ClearFlag.Depth, Color.black);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Pre Depth Pass");
		using (new ProfilingScope(commandBuffer, m_ProfilingSampler))
		{
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			SortingCriteria defaultOpaqueSortFlags = renderingData.cameraData.defaultOpaqueSortFlags;
			DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagId, ref renderingData, defaultOpaqueSortFlags);
			drawingSettings.perObjectData = PerObjectData.None;
			ref CameraData cameraData = ref renderingData.cameraData;
			Camera camera = cameraData.camera;
			if (cameraData.isStereoEnabled)
			{
				context.StartMultiEye(camera, eyeIndex);
			}
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings);
			commandBuffer.SetGlobalTexture(destination.id, destination.Identifier());
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		if (cmd == null)
		{
			throw new ArgumentNullException("cmd");
		}
		if (destination != RenderTargetHandle.CameraTarget)
		{
			cmd.ReleaseTemporaryRT(destination.id);
			destination = RenderTargetHandle.CameraTarget;
		}
	}
}
