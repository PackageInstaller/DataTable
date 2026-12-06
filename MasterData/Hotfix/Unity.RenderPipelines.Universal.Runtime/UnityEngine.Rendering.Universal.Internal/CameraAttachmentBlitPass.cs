namespace UnityEngine.Rendering.Universal.Internal;

public class CameraAttachmentBlitPass : ScriptableRenderPass
{
	private const string m_ProfilerTag = "CameraAttachment Blit Pass";

	private RenderTargetHandle m_DestColor;

	private RenderTargetHandle m_DestDepth;

	private RenderTargetHandle m_SourceColor;

	private RenderTargetHandle m_SourceDepth;

	private Material m_BlitMaterial;

	public CameraAttachmentBlitPass(RenderPassEvent evt, Material blitMaterial)
	{
		m_BlitMaterial = blitMaterial;
		renderPassEvent = evt;
	}

	public void Setup(RenderTargetHandle sourceColorHandle, RenderTargetHandle SourceDepthHandle, RenderTargetHandle TargetColorHandle, RenderTargetHandle TargetDepthHandle)
	{
		m_DestColor = TargetColorHandle;
		m_DestDepth = TargetDepthHandle;
		m_SourceColor = sourceColorHandle;
		m_SourceDepth = SourceDepthHandle;
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (m_BlitMaterial == null)
		{
			Debug.LogErrorFormat("Missing {0}. {1} render pass will not execute. Check for missing reference in the renderer resources.", m_BlitMaterial, GetType().Name);
			return;
		}
		ref CameraData cameraData = ref renderingData.cameraData;
		CommandBuffer commandBuffer = CommandBufferPool.Get("CameraAttachment Blit Pass");
		commandBuffer.SetRenderTarget(m_DestColor.Identifier(), m_DestDepth.Identifier());
		commandBuffer.SetGlobalTexture("_ColorBlitTex", m_SourceColor.id);
		commandBuffer.SetGlobalTexture("_DepthBlitTex", m_SourceDepth.id);
		commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
		commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_BlitMaterial);
		commandBuffer.SetViewProjectionMatrices(cameraData.camera.worldToCameraMatrix, cameraData.camera.projectionMatrix);
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
