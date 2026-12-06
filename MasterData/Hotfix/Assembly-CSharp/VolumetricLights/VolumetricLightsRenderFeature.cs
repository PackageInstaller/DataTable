using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace VolumetricLights;

public class VolumetricLightsRenderFeature : ScriptableRendererFeature
{
	private class VolumetricLightsRenderPass : ScriptableRenderPass
	{
		private enum Pass
		{
			BlurHorizontal,
			BlurVertical,
			BlurVerticalAndBlend
		}

		private static class ShaderParams
		{
			public static int lightBuffer = Shader.PropertyToID("_LightBuffer");

			public static int mainTex = Shader.PropertyToID("_MainTex");

			public static int blurRT = Shader.PropertyToID("_BlurTex");

			public static int blurRT2 = Shader.PropertyToID("_BlurTex2");

			public static int blurScale = Shader.PropertyToID("_BlurScale");

			public static int BlendDest = Shader.PropertyToID("_BlendDest");

			public static int BlendSrc = Shader.PropertyToID("_BlendSrc");

			public static int Brightness = Shader.PropertyToID("_Brightness");
		}

		private ScriptableRenderer renderer;

		private Material mat;

		private RenderTextureDescriptor rtSourceDesc;

		private RenderTextureDescriptor rtBlurDesc;

		private static Matrix4x4 matrix4x4identity = Matrix4x4.identity;

		private VolumetricLightsRenderFeature settings;

		public void Setup(Shader shader, ScriptableRenderer renderer, VolumetricLightsRenderFeature settings)
		{
			this.settings = settings;
			renderPassEvent = settings.renderPassEvent;
			this.renderer = renderer;
			if (mat == null)
			{
				mat = CoreUtils.CreateEngineMaterial(shader);
			}
			switch (settings.blendMode)
			{
			case BlendMode.Additive:
				mat.SetInt(ShaderParams.BlendSrc, 1);
				mat.SetInt(ShaderParams.BlendDest, 1);
				break;
			case BlendMode.Blend:
				mat.SetInt(ShaderParams.BlendSrc, 1);
				mat.SetInt(ShaderParams.BlendDest, 10);
				break;
			case BlendMode.PreMultiply:
				mat.SetInt(ShaderParams.BlendSrc, 5);
				mat.SetInt(ShaderParams.BlendDest, 1);
				break;
			}
			mat.SetFloat(ShaderParams.Brightness, settings.brightness);
			mat.SetFloat(ShaderParams.blurScale, settings.blurSpread);
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			rtSourceDesc = cameraTextureDescriptor;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (settings.blurPasses < 1)
			{
				Cleanup();
				return;
			}
			RenderTargetIdentifier cameraColorTarget = renderer.cameraColorTarget;
			CommandBuffer commandBuffer = CommandBufferPool.Get("Volumetric Lights Render Feature");
			rtBlurDesc = rtSourceDesc;
			rtBlurDesc.colorFormat = RenderTextureFormat.ARGB32;
			rtBlurDesc.depthBufferBits = 0;
			rtBlurDesc.useMipMap = false;
			int num = 0;
			Camera camera = renderingData.cameraData.camera;
			foreach (VolumetricLight volumetricLight in VolumetricLight.volumetricLights)
			{
				if (!(volumetricLight != null) || !(volumetricLight.meshRenderer != null))
				{
					continue;
				}
				volumetricLight.ToggleVolumetrics(visible: false);
				if (volumetricLight.meshRenderer.isVisible && (camera.cullingMask & (1 << volumetricLight.gameObject.layer)) != 0 && volumetricLight.material != null)
				{
					if (num++ == 0)
					{
						commandBuffer.GetTemporaryRT(ShaderParams.lightBuffer, rtBlurDesc, FilterMode.Bilinear);
						commandBuffer.SetRenderTarget(ShaderParams.lightBuffer, cameraColorTarget);
						commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, new Color(0f, 0f, 0f, 0f));
					}
					commandBuffer.DrawRenderer(volumetricLight.meshRenderer, volumetricLight.material);
				}
			}
			if (num > 0)
			{
				rtBlurDesc.width = Mathf.Max(1, rtSourceDesc.width / settings.blurDownscaling);
				rtBlurDesc.height = Mathf.Max(1, rtSourceDesc.height / settings.blurDownscaling);
				commandBuffer.GetTemporaryRT(ShaderParams.blurRT, rtBlurDesc, FilterMode.Bilinear);
				commandBuffer.GetTemporaryRT(ShaderParams.blurRT2, rtBlurDesc, FilterMode.Bilinear);
				FullScreenBlit(commandBuffer, ShaderParams.lightBuffer, ShaderParams.blurRT, mat, 0);
				for (int i = 0; i < settings.blurPasses - 1; i++)
				{
					FullScreenBlit(commandBuffer, ShaderParams.blurRT, ShaderParams.blurRT2, mat, 1);
					FullScreenBlit(commandBuffer, ShaderParams.blurRT2, ShaderParams.blurRT, mat, 0);
				}
				FullScreenBlit(commandBuffer, ShaderParams.blurRT, cameraColorTarget, mat, 2);
				commandBuffer.ReleaseTemporaryRT(ShaderParams.blurRT2);
				commandBuffer.ReleaseTemporaryRT(ShaderParams.blurRT);
				commandBuffer.ReleaseTemporaryRT(ShaderParams.lightBuffer);
				context.ExecuteCommandBuffer(commandBuffer);
			}
			CommandBufferPool.Release(commandBuffer);
		}

		private void FullScreenBlit(CommandBuffer cmd, RenderTargetIdentifier source, RenderTargetIdentifier destination, Material material, int passIndex)
		{
			destination = new RenderTargetIdentifier(destination, 0, CubemapFace.Unknown, -1);
			cmd.SetRenderTarget(destination);
			cmd.SetGlobalTexture(ShaderParams.mainTex, source);
			cmd.DrawMesh(RenderingUtils.fullscreenMesh, matrix4x4identity, material, 0, passIndex);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
		}

		public void Cleanup()
		{
			foreach (VolumetricLight volumetricLight in VolumetricLight.volumetricLights)
			{
				if (volumetricLight != null && volumetricLight.meshRenderer != null)
				{
					volumetricLight.ToggleVolumetrics(visible: true);
				}
			}
			CoreUtils.Destroy(mat);
		}
	}

	[SerializeField]
	[HideInInspector]
	private Shader shader;

	private VolumetricLightsRenderPass m_VLRenderPass;

	public static bool installed;

	public BlendMode blendMode;

	public RenderPassEvent renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;

	[Range(0f, 6f)]
	public int blurPasses = 1;

	[Range(1f, 8f)]
	public int blurDownscaling = 1;

	[Range(1f, 4f)]
	public float blurSpread = 1f;

	public float brightness = 1f;

	private void OnDisable()
	{
		installed = false;
		if (m_VLRenderPass != null)
		{
			m_VLRenderPass.Cleanup();
		}
	}

	private void OnValidate()
	{
		brightness = Mathf.Max(0f, brightness);
	}

	public override void Create()
	{
		name = "Volumetric Lights";
		m_VLRenderPass = new VolumetricLightsRenderPass();
		shader = Shader.Find("Hidden/VolumetricLights/Blur");
		_ = shader == null;
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		m_VLRenderPass.Setup(shader, renderer, this);
		renderer.EnqueuePass(m_VLRenderPass);
		installed = true;
	}
}
