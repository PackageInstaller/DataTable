using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CharacterRimLightRenderFeature;

public class CharacterRimLightFeature : ScriptableRendererFeature
{
	public static class ShaderConstants
	{
		public static readonly int _CharacterIDBuffer = Shader.PropertyToID("_CharacterIDBuffer");

		public static readonly int _DepthBuffer = Shader.PropertyToID("_DepthBuffer");

		public static readonly int _RimLightData = Shader.PropertyToID("_RimLightData");

		public static readonly int _RimLightColor = Shader.PropertyToID("_RimLightColor");
	}

	private class CharacterRimLightRenderPass : ScriptableRenderPass
	{
		private RenderTargetHandle _rtHandleCharacter;

		private List<ShaderTagId> _shaderTagIds = new List<ShaderTagId>
		{
			new ShaderTagId("GFOutline"),
			new ShaderTagId("GFCharForward")
		};

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			_rtHandleCharacter.Init("_RT_CharacterID");
			RenderTextureDescriptor desc = cameraTextureDescriptor;
			desc.colorFormat = RenderTextureFormat.R8;
			desc.depthBufferBits = 0;
			desc.msaaSamples = 1;
			cmd.GetTemporaryRT(_rtHandleCharacter.id, desc);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
			CommandBuffer commandBuffer = CommandBufferPool.Get("CharacterRimLight");
			RenderTargetIdentifier color = _rtHandleCharacter.Identifier();
			RenderTargetIdentifier depth = forwardRenderer.DepthTexture.Identifier();
			if (forwardRenderer.HasTAA)
			{
				commandBuffer.SetViewProjectionMatrices(renderingData.cameraData.viewMatrix, TemporalAntiAliasing.jitteredProjectMatrix);
			}
			else
			{
				commandBuffer.SetViewProjectionMatrices(renderingData.cameraData.viewMatrix, renderingData.cameraData.projectionMatrix);
			}
			commandBuffer.SetRenderTarget(color, depth);
			commandBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, Color.clear);
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			DrawingSettings drawingSettings = CreateDrawingSettings(_shaderTagIds, ref renderingData, SortingCriteria.CommonTransparent);
			drawingSettings.overrideMaterial = forwardRenderer.CharacterRimLightMaterial;
			drawingSettings.overrideMaterialPassIndex = 0;
			int layerMask = int.MaxValue;
			uint renderingLayerMask = uint.MaxValue;
			FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.all, layerMask, renderingLayerMask);
			context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
		}
	}

	public class CharacterRimLightBlitPass : ScriptableRenderPass
	{
		private RenderTargetHandle _rtHandleCharacter;

		private Vector4 _rimLightData;

		private Color _color;

		public void Setup(Vector4 rimLightData, Color color)
		{
			_rimLightData = rimLightData;
			_color = color;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
		{
			_rtHandleCharacter.Init("_RT_CharacterID");
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			ForwardRenderer forwardRenderer = renderer as ForwardRenderer;
			CommandBuffer commandBuffer = CommandBufferPool.Get("CharacterRimLight Blit");
			RenderTargetIdentifier value = _rtHandleCharacter.Identifier();
			RenderTargetIdentifier value2 = forwardRenderer.DepthTexture.Identifier();
			commandBuffer.SetGlobalTexture(ShaderConstants._CharacterIDBuffer, value);
			commandBuffer.SetGlobalTexture(ShaderConstants._DepthBuffer, value2);
			commandBuffer.SetGlobalColor(ShaderConstants._RimLightColor, _color);
			commandBuffer.SetGlobalVector(ShaderConstants._RimLightData, _rimLightData);
			commandBuffer.Blit(_rtHandleCharacter.Identifier(), forwardRenderer.cameraColorTarget, forwardRenderer.CharacterRimLightMaterial, 1);
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			cmd.ReleaseTemporaryRT(_rtHandleCharacter.id);
		}
	}

	private CharacterRimLightRenderPass m_ScriptablePass;

	private CharacterRimLightBlitPass m_BlitPass;

	public override void Create()
	{
		m_ScriptablePass = new CharacterRimLightRenderPass();
		m_ScriptablePass.renderPassEvent = RenderPassEvent.AfterRenderingTransparents;
		m_BlitPass = new CharacterRimLightBlitPass();
		m_BlitPass.renderPassEvent = (RenderPassEvent)501;
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (renderer is ForwardRenderer { MobilePlatform: false } && VolumeManager.instance.stack.GetComponent<CharacterRimLightVolume>().GetEnabledPackValue(out var color, out var rimLightData))
		{
			renderer.EnqueuePass(m_ScriptablePass);
			m_BlitPass.Setup(rimLightData, color);
			renderer.EnqueuePass(m_BlitPass);
		}
	}
}
