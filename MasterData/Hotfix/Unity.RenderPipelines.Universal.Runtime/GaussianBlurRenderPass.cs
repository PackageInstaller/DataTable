using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class GaussianBlurRenderPass : ScriptableRenderPass
{
	private const string profilerTag = "Gaussian Blur Pass";

	private ProfilingSampler verticalSampler = new ProfilingSampler("Gaussian Blur Vertical");

	private ProfilingSampler horizontalSampler = new ProfilingSampler("Gaussian Blur Horizontal");

	private static readonly string gaussianBlurTextureName = "_GaussianBlurTexture";

	private static readonly int gaussianBlurTextureID = Shader.PropertyToID(gaussianBlurTextureName);

	private RenderTargetHandle gaussianBlurTextureHandle;

	private RenderTargetIdentifier gaussianBlurTextureIden;

	private GaussianBlurRendererFeature.GaussianBlurSettings settings;

	private PlanarReflectionVolume planarReflectionVolume;

	private Material gaussianBlurMaterial;

	private Vector2Int textureSize;

	public GaussianBlurRenderPass(GaussianBlurRendererFeature.GaussianBlurSettings settings)
	{
		this.settings = settings;
		renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
		gaussianBlurTextureHandle.Init(gaussianBlurTextureName);
		gaussianBlurTextureIden = gaussianBlurTextureHandle.Identifier();
	}

	public void Setup(PlanarReflectionVolume planarReflectionVolume)
	{
		this.planarReflectionVolume = planarReflectionVolume;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		if (renderer.MobilePlatform)
		{
			clearFlag = ClearFlag.None;
			overrideCameraTarget = true;
			ConfigureTarget(ScriptableRenderer.GetActiveColorAttachments(), ScriptableRenderer.GetActiveDepthAttachment());
		}
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		CommandBuffer commandBuffer = CommandBufferPool.Get("Gaussian Blur Pass");
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
		textureSize = new Vector2Int(cameraTargetDescriptor.width, cameraTargetDescriptor.height);
		commandBuffer.GetTemporaryRT(gaussianBlurTextureID, cameraTargetDescriptor);
		ForwardRenderer forwardRenderer = (ForwardRenderer)renderer;
		gaussianBlurMaterial = forwardRenderer.m_GaussianBlurMaterial;
		float num = 7f - planarReflectionVolume.nearFarLerp.value;
		float value = planarReflectionVolume.blurRadius.value * num / Mathf.Max(num, 0f - renderingData.cameraData.camera.transform.position.y - planarReflectionVolume.nearFarLerp.value);
		gaussianBlurMaterial.SetFloat("_BlurRadius", value);
		gaussianBlurMaterial.SetColor("_Color", planarReflectionVolume.reflectionColor.value);
		gaussianBlurMaterial.SetVector("_TextureSize", new Vector4(textureSize.x, textureSize.y, 1f / (float)textureSize.x, 1f / (float)textureSize.y));
		commandBuffer.Blit(ScriptableRenderer.GetActiveColorAttachments()[0], gaussianBlurTextureIden, gaussianBlurMaterial, 0);
		commandBuffer.Blit(gaussianBlurTextureIden, ScriptableRenderer.GetActiveColorAttachments()[0], gaussianBlurMaterial, 1);
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		cmd.ReleaseTemporaryRT(gaussianBlurTextureID);
	}
}
