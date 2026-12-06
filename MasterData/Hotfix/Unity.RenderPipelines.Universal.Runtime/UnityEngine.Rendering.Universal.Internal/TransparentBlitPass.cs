namespace UnityEngine.Rendering.Universal.Internal;

public class TransparentBlitPass : ScriptableRenderPass
{
	private const string m_ProfilerTag = "Transparent Blit Pass";

	private RenderTargetHandle m_DestColor;

	private RenderTargetHandle m_DestDepth;

	private RenderTargetHandle m_SourceColor;

	private Material m_BlitMaterial;

	public TransparentBlitPass(RenderPassEvent evt, Material blitMaterial)
	{
		m_BlitMaterial = blitMaterial;
		renderPassEvent = evt;
	}

	public void Setup(RenderTargetHandle colorHandle, RenderTargetHandle depthHandle, RenderTargetHandle sourceHandle)
	{
		m_DestColor = colorHandle;
		m_DestDepth = depthHandle;
		m_SourceColor = sourceHandle;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (m_BlitMaterial == null)
		{
			Debug.LogErrorFormat("Missing {0}. {1} render pass will not execute. Check for missing reference in the renderer resources.", m_BlitMaterial, GetType().Name);
			return;
		}
		ref CameraData cameraData = ref renderingData.cameraData;
		CommandBuffer commandBuffer = CommandBufferPool.Get("Transparent Blit Pass");
		commandBuffer.SetRenderTarget(m_DestColor.id, m_DestDepth.id);
		commandBuffer.SetGlobalTexture("_BlitTex", m_SourceColor.id);
		commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_BlitMaterial);
		commandBuffer.SetViewProjectionMatrices(cameraData.camera.worldToCameraMatrix, cameraData.camera.projectionMatrix);
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
