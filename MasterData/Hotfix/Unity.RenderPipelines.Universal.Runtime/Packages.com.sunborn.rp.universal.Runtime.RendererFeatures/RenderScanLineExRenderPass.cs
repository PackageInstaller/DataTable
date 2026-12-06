using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Packages.com.sunborn.rp.universal.Runtime.RendererFeatures;

public class RenderScanLineExRenderPass : ScriptableRenderPass
{
	private ShaderTagId _scanLineExShaderTag;

	private static int _tempScanLineRTPropId = Shader.PropertyToID("_TempScanLineRT");

	private static readonly string _tempScanLineRTName = "_ScanLineExTexture";

	private RenderTargetHandle _tempScanLineRTHandle;

	private static readonly string _profilingName = "RenderScanLineEx";

	private ProfilingSampler _profilingSampler = new ProfilingSampler(_profilingName);

	private RenderTargetIdentifier _depthAttachmentIdentifier;

	public RenderScanLineExRenderPass()
	{
		_scanLineExShaderTag = new ShaderTagId("ScanLineEx");
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		ScanLineEx component = VolumeManager.instance.stack.GetComponent<ScanLineEx>();
		if (component.IsActive())
		{
			if (renderer is ForwardRenderer forwardRenderer)
			{
				_depthAttachmentIdentifier = forwardRenderer.activeCameraDepthAttachment.Identifier();
			}
			_tempScanLineRTHandle.Init(_tempScanLineRTName);
			cmd.GetTemporaryRT(_tempScanLineRTHandle.id, cameraTextureDescriptor);
			component.TempScanLineExRTIdentifier = _tempScanLineRTHandle.id;
			cmd.SetRenderTarget(_tempScanLineRTHandle.Identifier(), _depthAttachmentIdentifier);
			cmd.ClearRenderTarget(clearDepth: false, clearColor: true, clearColor);
		}
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (VolumeManager.instance.stack.GetComponent<ScanLineEx>().IsActive())
		{
			CommandBuffer commandBuffer = CommandBufferPool.Get(_profilingName);
			using (new ProfilingScope(commandBuffer, _profilingSampler))
			{
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				DrawingSettings drawingSettings = CreateDrawingSettings(_scanLineExShaderTag, ref renderingData, SortingCriteria.CommonTransparent);
				FilteringSettings filteringSettings = FilteringSettings.defaultValue;
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
				commandBuffer.SetGlobalTexture(_tempScanLineRTPropId, _tempScanLineRTHandle.Identifier());
			}
			context.ExecuteCommandBuffer(commandBuffer);
			CommandBufferPool.Release(commandBuffer);
		}
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		if (_tempScanLineRTHandle.id != -1)
		{
			cmd.ReleaseTemporaryRT(_tempScanLineRTHandle.id);
		}
	}
}
