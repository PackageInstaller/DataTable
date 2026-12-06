using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace HorizonBasedAmbientOcclusion.Universal;

public class CameraNormalsRendererFeature : ScriptableRendererFeature
{
	private class CameraNormalsRenderPass : ScriptableRenderPass
	{
		private ShaderTagId m_ShaderTagId;

		private FilteringSettings m_FilteringSettings;

		private RenderStateBlock m_RenderStateBlock;

		private RenderTexture m_RenderTexture;

		private int m_PreviousWidth;

		private int m_PreviousHeight;

		private Material material { get; set; }

		private RenderTargetIdentifier source { get; set; }

		private RenderTextureDescriptor sourceDesc { get; set; }

		private RenderTargetIdentifier renderTarget { get; set; }

		private RenderTextureDescriptor renderTargetDesc { get; set; }

		private bool isRenderTargetDirty
		{
			get
			{
				if (m_RenderTexture == null || m_PreviousWidth != sourceDesc.width || m_PreviousHeight != sourceDesc.height)
				{
					m_PreviousWidth = sourceDesc.width;
					m_PreviousHeight = sourceDesc.height;
					return true;
				}
				return false;
			}
		}

		public void Setup(Shader shader, ScriptableRenderer renderer, RenderPassEvent renderPassEvent)
		{
			if (material == null)
			{
				material = CoreUtils.CreateEngineMaterial(shader);
			}
			source = renderer.cameraColorTarget;
			base.renderPassEvent = renderPassEvent;
			m_ShaderTagId = new ShaderTagId("UniversalForward");
			m_FilteringSettings = new FilteringSettings(RenderQueueRange.opaque);
			m_RenderStateBlock = new RenderStateBlock(RenderStateMask.Nothing);
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			cameraTextureDescriptor.msaaSamples = 1;
			cameraTextureDescriptor.depthBufferBits = 0;
			sourceDesc = cameraTextureDescriptor;
			if (isRenderTargetDirty)
			{
				renderTargetDesc = GetStereoCompatibleDescriptor(sourceDesc.width, sourceDesc.height, RenderTextureFormat.ARGB2101010, 16, RenderTextureReadWrite.Linear);
				if (m_RenderTexture != null)
				{
					m_RenderTexture.Release();
				}
				m_RenderTexture = new RenderTexture(renderTargetDesc);
				m_RenderTexture.Create();
				renderTarget = new RenderTargetIdentifier(m_RenderTexture);
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (material == null)
			{
				Debug.LogError("Material has not been correctly initialized...");
				return;
			}
			CommandBuffer commandBuffer = CommandBufferPool.Get("CameraNormals");
			int num = Shader.PropertyToID("_SourceTex");
			commandBuffer.GetTemporaryRT(num, sourceDesc);
			Blit(commandBuffer, source, num);
			CoreUtils.SetRenderTarget(commandBuffer, renderTarget);
			CoreUtils.ClearRenderTarget(commandBuffer, ClearFlag.All, new Color(0.5f, 0.5f, 1f));
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			DrawingSettings drawingSettings = CreateDrawingSettings(m_ShaderTagId, ref renderingData, renderingData.cameraData.defaultOpaqueSortFlags);
			drawingSettings.overrideMaterial = material;
			drawingSettings.overrideMaterialPassIndex = 0;
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings, ref m_RenderStateBlock);
			Blit(commandBuffer, num, source);
			commandBuffer.ReleaseTemporaryRT(num);
			commandBuffer.SetGlobalTexture(Shader.PropertyToID("_CameraNormalsTexture"), renderTarget);
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		public void Cleanup()
		{
			if (m_RenderTexture != null)
			{
				m_RenderTexture.Release();
				m_RenderTexture = null;
			}
			CoreUtils.Destroy(material);
		}

		private RenderTextureDescriptor GetStereoCompatibleDescriptor(int width, int height, RenderTextureFormat format = RenderTextureFormat.Default, int depthBufferBits = 0, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default)
		{
			RenderTextureDescriptor result = sourceDesc;
			result.depthBufferBits = depthBufferBits;
			result.msaaSamples = 1;
			result.width = width;
			result.height = height;
			result.colorFormat = format;
			switch (readWrite)
			{
			case RenderTextureReadWrite.sRGB:
				result.sRGB = true;
				break;
			case RenderTextureReadWrite.Linear:
				result.sRGB = false;
				break;
			case RenderTextureReadWrite.Default:
				result.sRGB = QualitySettings.activeColorSpace != ColorSpace.Gamma;
				break;
			}
			return result;
		}

		public CameraNormalsRenderPass()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 50 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	[SerializeField]
	[HideInInspector]
	private Shader shader;

	private CameraNormalsRenderPass m_RenderPass;

	private void OnDisable()
	{
		if (m_RenderPass != null)
		{
			m_RenderPass.Cleanup();
		}
	}

	public override void Create()
	{
		name = "CameraNormals";
		m_RenderPass = new CameraNormalsRenderPass();
		shader = Shader.Find("Hidden/Universal Render Pipeline/CameraNormals");
		if (shader == null)
		{
			Debug.LogWarning("Shader was not found. Please ensure it compiles correctly");
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		m_RenderPass.Setup(shader, renderer, RenderPassEvent.AfterRenderingOpaques);
		renderer.EnqueuePass(m_RenderPass);
	}

	public CameraNormalsRendererFeature()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}
}
