using System;

namespace UnityEngine.Rendering.Universal.Internal;

public class CopyDepthPass : ScriptableRenderPass
{
	protected Material m_CopyDepthMaterial;

	protected string m_ProfilerTag;

	protected RenderTargetHandle source { get; set; }

	protected RenderTargetHandle destination { get; set; }

	public CopyDepthPass(RenderPassEvent evt, Material copyDepthMaterial)
	{
		m_CopyDepthMaterial = copyDepthMaterial;
		renderPassEvent = evt;
		m_ProfilerTag = ProfilerTag();
	}

	public virtual string ProfilerTag()
	{
		return "Copy Depth Pass";
	}

	public void Setup(RenderTargetHandle source, RenderTargetHandle destination)
	{
		this.source = source;
		this.destination = destination;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		cmd.ReleaseTemporaryRT(destination.id);
		RenderTextureDescriptor desc = cameraTextureDescriptor;
		desc.colorFormat = RenderTextureFormat.Depth;
		desc.depthBufferBits = cameraTextureDescriptor.depthBufferBits;
		desc.msaaSamples = 1;
		clearFlag = ClearFlag.None;
		isClearDepth = false;
		cmd.GetTemporaryRT(destination.id, desc, FilterMode.Point);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (m_CopyDepthMaterial == null)
		{
			Debug.LogErrorFormat("Missing {0}. {1} render pass will not execute. Check for missing reference in the renderer resources.", m_CopyDepthMaterial, GetType().Name);
			return;
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get(m_ProfilerTag);
		RenderTargetIdentifier renderTargetIdentifier = source.Identifier();
		RenderTargetIdentifier dest = destination.Identifier();
		RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
		int msaaSamples = cameraTargetDescriptor.msaaSamples;
		commandBuffer.SetGlobalTexture(source.id, source.Identifier());
		clearFlag = ClearFlag.Depth;
		if (msaaSamples > 1)
		{
			commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.DepthNoMsaa);
			if (msaaSamples == 4)
			{
				commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.DepthMsaa2);
				commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.DepthMsaa4);
			}
			else
			{
				commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.DepthMsaa2);
				commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.DepthMsaa4);
			}
			Blit(commandBuffer, renderTargetIdentifier, dest, m_CopyDepthMaterial);
		}
		else
		{
			commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.DepthNoMsaa);
			commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.DepthMsaa2);
			commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.DepthMsaa4);
			CopyTexture(commandBuffer, renderTargetIdentifier, dest, m_CopyDepthMaterial);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	protected void CopyTexture(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier dest, Material material)
	{
		Blit(cmd, source, dest, material);
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		if (cmd == null)
		{
			throw new ArgumentNullException("cmd");
		}
		cmd.ReleaseTemporaryRT(destination.id);
		destination = RenderTargetHandle.CameraTarget;
	}
}
