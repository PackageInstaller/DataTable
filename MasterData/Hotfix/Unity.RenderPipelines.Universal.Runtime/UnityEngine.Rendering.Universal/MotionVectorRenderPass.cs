using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal;

internal class MotionVectorRenderPass : ScriptableRenderPass
{
	private ProfilingSampler cameraProfilingSampler = new ProfilingSampler("Camera Motion Vectors");

	private ProfilingSampler objectProfilingSampler = new ProfilingSampler("Object Motion Vectors");

	private static readonly int previousViewProjectionMatrixID = Shader.PropertyToID("_PrevViewProjMatrix");

	private static readonly string motionVectorStr = "_MotionVectorBuffer";

	private RenderTargetHandle motionVectorHandle;

	private RenderTargetIdentifier motionVectorIden;

	private RenderTargetHandle depthHandle;

	private RenderTargetIdentifier depthIden;

	private ShaderTagId shaderTagID = new ShaderTagId("MotionVectors");

	private bool hasInitialized;

	private Matrix4x4 lastViewProjMatrix;

	private Material cameraMotionVectorsMaterial;

	private bool drawMotionVectors;

	private bool validDepthTexture;

	public MotionVectorRenderPass(RenderPassEvent renderPassEvent, Material cameraMotionVectorsMaterial)
	{
		base.renderPassEvent = renderPassEvent;
		motionVectorHandle.Init(motionVectorStr);
		motionVectorIden = motionVectorHandle.Identifier();
		this.cameraMotionVectorsMaterial = cameraMotionVectorsMaterial;
		hasInitialized = false;
	}

	public void Setup(RenderTargetHandle depthHandle, bool drawMotionVectors, bool validDepthTexture)
	{
		this.depthHandle = depthHandle;
		depthIden = depthHandle.Identifier();
		this.drawMotionVectors = drawMotionVectors;
		this.validDepthTexture = validDepthTexture;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		RenderTextureDescriptor desc = cameraTextureDescriptor;
		desc.graphicsFormat = GraphicsFormat.R16G16_SFloat;
		desc.depthBufferBits = 0;
		cmd.GetTemporaryRT(motionVectorHandle.id, desc);
		ConfigureTarget(motionVectorIden, depthIden);
		ConfigureClear(ClearFlag.Color, Color.black);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Motion Vectors Pass");
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		Camera camera = renderingData.cameraData.camera;
		using (new ProfilingScope(commandBuffer, cameraProfilingSampler))
		{
			Matrix4x4 gPUProjectionMatrix = GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: true);
			Matrix4x4 viewMatrix = renderingData.cameraData.viewMatrix;
			if (!hasInitialized)
			{
				hasInitialized = true;
				lastViewProjMatrix = gPUProjectionMatrix * viewMatrix;
			}
			commandBuffer.SetGlobalMatrix(previousViewProjectionMatrixID, lastViewProjMatrix);
			commandBuffer.SetGlobalTexture("_MotionVectorTexture", motionVectorIden);
			lastViewProjMatrix = gPUProjectionMatrix * viewMatrix;
			if (drawMotionVectors)
			{
				renderingData.cameraData.camera.depthTextureMode |= DepthTextureMode.Depth | DepthTextureMode.MotionVectors;
				commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, cameraMotionVectorsMaterial);
			}
		}
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
		CommandBuffer commandBuffer2 = CommandBufferPool.Get("Motion Vectors Pass");
		context.ExecuteCommandBuffer(commandBuffer2);
		commandBuffer2.Clear();
		using (new ProfilingScope(commandBuffer2, objectProfilingSampler))
		{
			if (drawMotionVectors && validDepthTexture)
			{
				SortingCriteria defaultOpaqueSortFlags = renderingData.cameraData.defaultOpaqueSortFlags;
				DrawingSettings drawingSettings = CreateDrawingSettings(shaderTagID, ref renderingData, defaultOpaqueSortFlags);
				drawingSettings.perObjectData = PerObjectData.MotionVectors;
				FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.all);
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
			}
		}
		context.ExecuteCommandBuffer(commandBuffer2);
		commandBuffer2.Clear();
		CommandBufferPool.Release(commandBuffer2);
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		cmd.ReleaseTemporaryRT(motionVectorHandle.id);
	}
}
