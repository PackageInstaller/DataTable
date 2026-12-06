using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal;

public class TAARenderPass : ScriptableRenderPass
{
	private const string k_TAA_SETUP = "TAA Setup";

	private const string k_TAA_EXECUTE = "TAA Pass";

	private ProfilingSampler taaSampler = ProfilingSampler.Get(URPProfileId.TemporalAntiAliasing);

	private RenderTargetHandle srcHandle;

	private RenderTargetIdentifier srcIden;

	private RenderTargetHandle dstHandle;

	private RenderTargetIdentifier dstIden;

	private RenderTargetHandle depthHandle;

	private RenderTargetIdentifier depthIden;

	private string debugStr = "_DebugBuffer";

	private int debugID;

	private RenderTargetHandle debugHandle;

	private RenderTargetIdentifier debugIden;

	private TemporalAntiAliasing taaVolume;

	private Material taaMaterial;

	private RenderTexture[] historyBuffers;

	private int readFrom;

	private Vector4 textureSize;

	public TAARenderPass(RenderPassEvent renderPassEvent, Material taaMaterial)
	{
		base.renderPassEvent = renderPassEvent;
		this.taaMaterial = taaMaterial;
		historyBuffers = new RenderTexture[2];
		debugHandle.Init(debugStr);
		debugID = debugHandle.id;
		debugIden = debugHandle.Identifier();
	}

	public void Setup(RenderTargetHandle srcHandle, RenderTargetHandle dstHandle, RenderTargetHandle depthHandle)
	{
		this.srcHandle = srcHandle;
		srcIden = srcHandle.Identifier();
		this.dstHandle = dstHandle;
		dstIden = dstHandle.Identifier();
		this.depthHandle = depthHandle;
		depthIden = depthHandle.Identifier();
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		RenderTextureDescriptor renderTextureDescriptor = cameraTextureDescriptor;
		textureSize = new Vector4(renderTextureDescriptor.width, renderTextureDescriptor.height, 1f / (float)renderTextureDescriptor.width, 1f / (float)renderTextureDescriptor.height);
		EnsureRenderTexture(ref historyBuffers[0], renderTextureDescriptor);
		EnsureRenderTexture(ref historyBuffers[1], renderTextureDescriptor);
		cmd.GetTemporaryRT(debugID, renderTextureDescriptor);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("TAA Pass");
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		if (m_SupportMotionVector)
		{
			commandBuffer.EnableShaderKeyword(ShaderKeywordStrings.MotionVector);
		}
		else
		{
			commandBuffer.DisableShaderKeyword(ShaderKeywordStrings.MotionVector);
		}
		using (new ProfilingScope(commandBuffer, taaSampler))
		{
			int num = 1 - readFrom;
			taaMaterial.SetVector("_TextureSize", textureSize);
			commandBuffer.SetGlobalTexture("_DepthTexture", depthIden);
			RenderTexture renderTexture = historyBuffers[0];
			RenderTexture renderTexture2 = historyBuffers[1];
			commandBuffer.SetGlobalTexture("_HistoryBuffer", renderTexture2);
			commandBuffer.Blit(srcIden, renderTexture, taaMaterial, 0);
			commandBuffer.Blit(renderTexture, renderTexture2);
			commandBuffer.Blit(srcIden, debugIden, taaMaterial, 1);
			commandBuffer.Blit(debugIden, dstIden);
			readFrom = num;
		}
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		cmd.ReleaseTemporaryRT(debugID);
	}

	private void EnsureRenderTexture(ref RenderTexture rt, RenderTextureDescriptor descriptor)
	{
		if (rt != null && (rt.width != descriptor.width || rt.height != descriptor.height))
		{
			RenderTexture.ReleaseTemporary(rt);
			rt = null;
		}
		if (rt == null)
		{
			RenderTextureDescriptor desc = descriptor;
			desc.graphicsFormat = GraphicsFormat.R16G16B16A16_SFloat;
			desc.depthBufferBits = 0;
			rt = RenderTexture.GetTemporary(desc);
			if (!rt.IsCreated())
			{
				rt.Create();
			}
		}
	}
}
