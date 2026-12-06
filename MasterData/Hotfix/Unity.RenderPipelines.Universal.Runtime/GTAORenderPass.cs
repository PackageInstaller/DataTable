using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GTAORenderPass : ScriptableRenderPass
{
	private const string profilerTag = "Ground Truth Ambient Occlusion";

	private ProfilingSampler profilingSampler;

	private ProfilingSampler edgeNormalSampler = new ProfilingSampler("Edge And Normal Pass");

	private ProfilingSampler ambientOcclusionSampler = new ProfilingSampler("Ambient Occlusion Pass");

	private ProfilingSampler blurSampler = new ProfilingSampler("Blur Pass");

	private ProfilingSampler composeSampler = new ProfilingSampler("Compose Pass");

	private RenderTargetHandle cameraColor;

	private RenderTargetHandle cameraColorAttachment;

	private RenderTargetHandle cameraDepth;

	private RenderTargetHandle cameraDepthAttachment;

	private RenderTargetIdentifier cameraColorIden;

	private RenderTargetIdentifier cameraColorAttachmentIden;

	private RenderTargetIdentifier cameraDepthIden;

	private RenderTargetIdentifier cameraDepthAttachmentIden;

	private static readonly string edgeTextureName = "_EdgeBuffer";

	private static readonly int edgeTextureID = Shader.PropertyToID(edgeTextureName);

	private RenderTargetHandle edgeTextureHandle;

	private RenderTargetIdentifier edgeTextureIden;

	private static readonly string normalTextureName = "_NormalBuffer";

	private static readonly int normalTextureID = Shader.PropertyToID(normalTextureName);

	private RenderTargetHandle normalTextureHandle;

	private RenderTargetIdentifier normalTextureIden;

	private static readonly string gtaoTextureName = "_GTAOBuffer";

	private static readonly int gtaoTextureID = Shader.PropertyToID(gtaoTextureName);

	private RenderTargetHandle gtaoTextureHandle;

	private RenderTargetIdentifier gtaoTextureIden;

	private static readonly string blurTextureName = "_BlurBuffer";

	private static readonly int blurTextureID = Shader.PropertyToID(blurTextureName);

	private RenderTargetHandle blurTextureHandle;

	private RenderTargetIdentifier blurTextureIden;

	private static readonly string tempTextureName = "_TempBuffer";

	private static readonly int tempTextureID = Shader.PropertyToID(tempTextureName);

	private RenderTargetHandle tempTextureHandle;

	private RenderTargetIdentifier tempTextureIden;

	private GTAORendererFeature.GTAOSettings settings;

	private ComputeShader gtaoComputeShader;

	private GroundTruthAmbientOcclusion groundTruthAmbientOcclusion;

	private Vector2Int textureSize;

	private int frameIndex;

	public GTAORenderPass(GTAORendererFeature.GTAOSettings settings)
	{
		profilingSampler = new ProfilingSampler("Ground Truth Ambient Occlusion");
		this.settings = settings;
		renderPassEvent = settings.renderPassEvent;
		gtaoComputeShader = settings.gtaoComputeShader;
		cameraColor.Init("_CameraColorTexture");
		cameraColorAttachment.Init("_CameraColorAttachment");
		cameraDepth.Init("_CameraDepthTexture");
		cameraDepthAttachment.Init("_CameraDepthAttachment");
		cameraColorIden = cameraColor.Identifier();
		cameraColorAttachmentIden = cameraColorAttachment.Identifier();
		cameraDepthIden = cameraDepth.Identifier();
		cameraDepthAttachmentIden = cameraDepthAttachment.Identifier();
		edgeTextureHandle.Init(edgeTextureName);
		edgeTextureIden = edgeTextureHandle.Identifier();
		normalTextureHandle.Init(normalTextureName);
		normalTextureIden = normalTextureHandle.Identifier();
		gtaoTextureHandle.Init(gtaoTextureName);
		gtaoTextureIden = gtaoTextureHandle.Identifier();
		blurTextureHandle.Init(blurTextureName);
		blurTextureIden = blurTextureHandle.Identifier();
		tempTextureHandle.Init(tempTextureName);
		tempTextureIden = tempTextureHandle.Identifier();
		frameIndex = 0;
	}

	public void Setup(GroundTruthAmbientOcclusion groundTruthAmbientOcclusion)
	{
		this.groundTruthAmbientOcclusion = groundTruthAmbientOcclusion;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		textureSize = new Vector2Int(cameraTextureDescriptor.width, cameraTextureDescriptor.height);
		RenderTextureDescriptor renderTextureDescriptor = cameraTextureDescriptor;
		renderTextureDescriptor.enableRandomWrite = true;
		renderTextureDescriptor.graphicsFormat = GraphicsFormat.R16G16B16A16_SFloat;
		cmd.GetTemporaryRT(tempTextureID, renderTextureDescriptor);
		cmd.GetTemporaryRT(normalTextureID, renderTextureDescriptor);
		RenderTextureDescriptor desc = renderTextureDescriptor;
		desc.graphicsFormat = GraphicsFormat.R16_SFloat;
		cmd.GetTemporaryRT(gtaoTextureID, desc);
		cmd.GetTemporaryRT(blurTextureID, desc);
		RenderTextureDescriptor desc2 = renderTextureDescriptor;
		desc2.graphicsFormat = GraphicsFormat.R8_UInt;
		cmd.GetTemporaryRT(edgeTextureID, desc2);
	}

	private void CalculateEdgeAndNormal(CommandBuffer cmd, RenderTargetIdentifier depthid, RenderTargetIdentifier edgeid, RenderTargetIdentifier normalid, ComputeShader computeShader)
	{
		int kernelIndex = computeShader.FindKernel("EdgeNormalMain");
		computeShader.GetKernelThreadGroupSizes(kernelIndex, out var x, out var y, out var _);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_DepthTexture", depthid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_RW_EdgeTexture", edgeid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_RW_NormalTexture", normalid);
		cmd.SetComputeVectorParam(computeShader, "_TextureSize", new Vector4(textureSize.x, textureSize.y, 1f / (float)textureSize.x, 1f / (float)textureSize.y));
		cmd.DispatchCompute(computeShader, kernelIndex, Mathf.CeilToInt((float)textureSize.x / (float)x), Mathf.CeilToInt((float)textureSize.y / (float)y), 1);
	}

	private void CalculateGTAO(CommandBuffer cmd, RenderTargetIdentifier normalid, RenderTargetIdentifier gtaoid, ComputeShader computeShader)
	{
		int kernelIndex = computeShader.FindKernel("GTAOMain");
		computeShader.GetKernelThreadGroupSizes(kernelIndex, out var x, out var y, out var _);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_NormalTexture", normalid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_RW_GTAOTexture", gtaoid);
		cmd.SetComputeFloatParam(computeShader, "_SampleRadius", groundTruthAmbientOcclusion.radius.value);
		cmd.SetComputeFloatParam(computeShader, "_DistributionPower", groundTruthAmbientOcclusion.distributionPower.value);
		cmd.SetComputeFloatParam(computeShader, "_FalloffRange", groundTruthAmbientOcclusion.falloffRange.value);
		cmd.SetComputeVectorParam(computeShader, "_TextureSize", new Vector4(textureSize.x, textureSize.y, 1f / (float)textureSize.x, 1f / (float)textureSize.y));
		frameIndex++;
		frameIndex %= 64;
		cmd.SetComputeIntParam(computeShader, "_FrameIndex", frameIndex);
		cmd.DispatchCompute(computeShader, kernelIndex, Mathf.CeilToInt((float)textureSize.x / (float)x), Mathf.CeilToInt((float)textureSize.y / (float)y), 1);
	}

	private void Blur(CommandBuffer cmd, RenderTargetIdentifier gtaoid, RenderTargetIdentifier edgeid, RenderTargetIdentifier blurid, ComputeShader computeShader)
	{
		int kernelIndex = computeShader.FindKernel("BlurMain");
		computeShader.GetKernelThreadGroupSizes(kernelIndex, out var x, out var y, out var _);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_GTAOTexture", gtaoid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_EdgeTexture", edgeid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_RW_BlurTexture", blurid);
		cmd.SetComputeFloatParam(computeShader, "_Intensity", groundTruthAmbientOcclusion.intensity.value);
		cmd.SetComputeVectorParam(computeShader, "_TextureSize", new Vector4(textureSize.x, textureSize.y, 1f / (float)textureSize.x, 1f / (float)textureSize.y));
		cmd.DispatchCompute(computeShader, kernelIndex, Mathf.CeilToInt((float)textureSize.x / (float)x), Mathf.CeilToInt((float)textureSize.y / (float)y), 1);
	}

	private void Compose(CommandBuffer cmd, RenderTargetIdentifier colorid, RenderTargetIdentifier blurid, RenderTargetIdentifier composeid, ComputeShader computeShader)
	{
		int kernelIndex = computeShader.FindKernel("ComposeMain");
		computeShader.GetKernelThreadGroupSizes(kernelIndex, out var x, out var y, out var _);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_ColorTexture", colorid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_BlurTexture", blurid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_RW_ComposeTexture", composeid);
		cmd.SetComputeVectorParam(computeShader, "_TextureSize", new Vector4(textureSize.x, textureSize.y, 1f / (float)textureSize.x, 1f / (float)textureSize.y));
		cmd.DispatchCompute(computeShader, kernelIndex, Mathf.CeilToInt((float)textureSize.x / (float)x), Mathf.CeilToInt((float)textureSize.y / (float)y), 1);
	}

	private void Debug(CommandBuffer cmd, RenderTargetIdentifier colorid, RenderTargetIdentifier edgeid, RenderTargetIdentifier normalid, RenderTargetIdentifier gtaoid, RenderTargetIdentifier composeid, ComputeShader computeShader)
	{
		int kernelIndex = computeShader.FindKernel("DebugMain");
		computeShader.GetKernelThreadGroupSizes(kernelIndex, out var x, out var y, out var _);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_ColorTexture", colorid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_EdgeTexture", edgeid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_NormalTexture", normalid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_GTAOTexture", gtaoid);
		cmd.SetComputeTextureParam(computeShader, kernelIndex, "_RW_ComposeTexture", composeid);
		cmd.SetComputeVectorParam(computeShader, "_TextureSize", new Vector4(textureSize.x, textureSize.y, 1f / (float)textureSize.x, 1f / (float)textureSize.y));
		cmd.DispatchCompute(computeShader, kernelIndex, Mathf.CeilToInt((float)textureSize.x / (float)x), Mathf.CeilToInt((float)textureSize.y / (float)y), 1);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Ground Truth Ambient Occlusion");
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		using (new ProfilingScope(commandBuffer, edgeNormalSampler))
		{
			if (renderingData.cameraData.isSceneViewCamera)
			{
				CalculateEdgeAndNormal(commandBuffer, cameraDepthIden, edgeTextureIden, normalTextureIden, gtaoComputeShader);
			}
			else
			{
				CalculateEdgeAndNormal(commandBuffer, cameraDepthAttachmentIden, edgeTextureIden, normalTextureIden, gtaoComputeShader);
			}
		}
		using (new ProfilingScope(commandBuffer, ambientOcclusionSampler))
		{
			CalculateGTAO(commandBuffer, normalTextureIden, gtaoTextureIden, gtaoComputeShader);
		}
		using (new ProfilingScope(commandBuffer, blurSampler))
		{
			Blur(commandBuffer, gtaoTextureIden, edgeTextureIden, blurTextureIden, gtaoComputeShader);
		}
		using (new ProfilingScope(commandBuffer, composeSampler))
		{
			Compose(commandBuffer, cameraColorAttachmentIden, blurTextureIden, tempTextureIden, gtaoComputeShader);
		}
		commandBuffer.Blit(tempTextureIden, cameraColorAttachmentIden);
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		cmd.ReleaseTemporaryRT(edgeTextureID);
		cmd.ReleaseTemporaryRT(normalTextureID);
		cmd.ReleaseTemporaryRT(gtaoTextureID);
		cmd.ReleaseTemporaryRT(blurTextureID);
		cmd.ReleaseTemporaryRT(tempTextureID);
	}
}
