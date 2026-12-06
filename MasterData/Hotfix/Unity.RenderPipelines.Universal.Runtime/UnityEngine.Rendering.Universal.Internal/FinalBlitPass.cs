namespace UnityEngine.Rendering.Universal.Internal;

public class FinalBlitPass : ScriptableRenderPass
{
	private const string m_ProfilerTag = "Final Blit Pass";

	private RenderTargetHandle m_ColorSource;

	private RenderTargetHandle m_DepthSource;

	private Material m_BlitMaterial;

	private TextureDimension m_TargetDimension;

	private RenderTargetHandle m_ColorDestination;

	private RenderTargetHandle m_DepthDestination;

	public FinalBlitPass(RenderPassEvent evt, Material blitMaterial)
	{
		m_BlitMaterial = blitMaterial;
		renderPassEvent = evt;
	}

	public void Setup(RenderTextureDescriptor baseDescriptor, RenderTargetHandle colorSource, RenderTargetHandle depthSource, RenderTargetHandle colorDestination = default(RenderTargetHandle), RenderTargetHandle depthDestination = default(RenderTargetHandle))
	{
		m_ColorSource = colorSource;
		m_DepthSource = depthSource;
		m_TargetDimension = baseDescriptor.dimension;
		m_ColorDestination = ((colorDestination == default(RenderTargetHandle)) ? RenderTargetHandle.CameraTarget : colorDestination);
		m_DepthDestination = ((depthDestination == default(RenderTargetHandle)) ? RenderTargetHandle.CameraTarget : depthDestination);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (m_BlitMaterial == null)
		{
			Debug.LogErrorFormat("Missing {0}. {1} render pass will not execute. Check for missing reference in the renderer resources.", m_BlitMaterial, GetType().Name);
			return;
		}
		ref CameraData cameraData = ref renderingData.cameraData;
		RenderTargetIdentifier renderTargetIdentifier = ((cameraData.targetTexture != null) ? new RenderTargetIdentifier(cameraData.targetTexture) : m_ColorDestination.Identifier());
		RenderTargetIdentifier renderTargetIdentifier2 = ((cameraData.targetTexture != null) ? new RenderTargetIdentifier(cameraData.targetTexture) : m_ColorDestination.Identifier());
		bool requiresSrgbBlitToBackbuffer = Display.main.requiresSrgbBlitToBackbuffer;
		CommandBuffer commandBuffer = CommandBufferPool.Get("Final Blit Pass");
		if (requiresSrgbBlitToBackbuffer)
		{
			commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.LinearToSRGBConversion);
		}
		else
		{
			commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.LinearToSRGBConversion);
		}
		if (cameraData.renderType == CameraRenderType.CustomUIGamma)
		{
			m_BlitMaterial.DisableKeyword(ShaderKeywordStrings.ForGammaUILinearToSRGBConversion);
			m_BlitMaterial.EnableKeyword(ShaderKeywordStrings.ForGammaUISRGBToLinearConversion);
		}
		else if (m_ColorDestination == RenderTargetHandle.VirtualColorCameraTarget)
		{
			m_BlitMaterial.DisableKeyword(ShaderKeywordStrings.ForGammaUISRGBToLinearConversion);
			m_BlitMaterial.EnableKeyword(ShaderKeywordStrings.ForGammaUILinearToSRGBConversion);
		}
		else
		{
			m_BlitMaterial.DisableKeyword(ShaderKeywordStrings.ForGammaUILinearToSRGBConversion);
			m_BlitMaterial.DisableKeyword(ShaderKeywordStrings.ForGammaUISRGBToLinearConversion);
		}
		if (renderer.MultiRenderSubpass)
		{
			if (cameraData.isSceneViewCamera && SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan)
			{
				m_BlitMaterial.SetFloat(ShaderConstants._Invers_Y, 0f);
			}
			else
			{
				m_BlitMaterial.SetFloat(ShaderConstants._Invers_Y, 1f);
			}
		}
		commandBuffer.SetGlobalTexture((renderer as ForwardRenderer).ColorTexture.id, m_ColorSource.Identifier());
		if (m_DepthSource != RenderTargetHandle.CameraTarget)
		{
			commandBuffer.SetGlobalTexture((renderer as ForwardRenderer).DepthTexture.id, m_DepthSource.Identifier());
		}
		if (cameraData.isStereoEnabled || cameraData.isSceneViewCamera || cameraData.isDefaultViewport)
		{
			Camera camera = cameraData.camera;
			commandBuffer.SetRenderTarget(m_ColorDestination.Identifier(), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, m_DepthDestination.Identifier(), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
			commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: false, Color.black);
			commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
			commandBuffer.SetViewport(cameraData.pixelRect);
			if (!cameraData.requiresDepthTextureForSucceedingOperation)
			{
				commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_BlitMaterial, 0, 0);
			}
			else
			{
				commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_BlitMaterial, 0, 1);
			}
			commandBuffer.SetViewProjectionMatrices(camera.worldToCameraMatrix, camera.projectionMatrix);
		}
		else
		{
			SetRenderTarget(commandBuffer, renderTargetIdentifier, RenderBufferLoadAction.Load, RenderBufferStoreAction.Store, renderTargetIdentifier2, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, ClearFlag.None, Color.black, m_TargetDimension);
			commandBuffer.ClearRenderTarget(clearDepth: true, clearColor: false, Color.black);
			Camera camera2 = cameraData.camera;
			commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
			commandBuffer.SetViewport(cameraData.pixelRect);
			commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, m_BlitMaterial);
			commandBuffer.SetViewProjectionMatrices(camera2.worldToCameraMatrix, camera2.projectionMatrix);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}
}
