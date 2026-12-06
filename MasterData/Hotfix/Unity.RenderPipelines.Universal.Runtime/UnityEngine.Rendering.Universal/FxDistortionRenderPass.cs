using System;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal;

public class FxDistortionRenderPass : ScriptableRenderPass
{
	public class FxDistortionCounter : RendererCounter
	{
		public void DebugGUI()
		{
		}

		public FxDistortionCounter()
		{
			//IL_0003: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((object)/*Error near IL_0005: Stack underflow*/ == null)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	private static FxDistortionCounter rendererCounter;

	private const string k_renderTag = "FX Distortion";

	private readonly ProfilingSampler samplerInitRT = new ProfilingSampler("Depth And ClearRT");

	private readonly ProfilingSampler samplerDrawT = new ProfilingSampler("Distortion Objects");

	private readonly string colorRTName = "_DistortionUVMap";

	private readonly string depthRTName = "_DistortionDepth";

	private RenderTargetHandle colorHandle;

	private RenderTargetHandle depthHandle;

	private readonly int propID_EnableDistortion = Shader.PropertyToID("_Use_GfEffect_Distortion");

	private readonly int propID_RT_DistortionMap = Shader.PropertyToID("_RT_DistortionMap");

	private readonly ShaderTagId fxDistortionTag = new ShaderTagId("Distortion");

	private readonly bool isMobile;

	private RenderTextureDescriptor colorRTDescriptor;

	private RenderTextureDescriptor depthRTDescriptor;

	public static FxDistortionCounter RendererCounter
	{
		get
		{
			if (rendererCounter == null)
			{
				rendererCounter = new FxDistortionCounter();
			}
			return rendererCounter;
		}
	}

	public FxDistortionRenderPass(bool isMobile)
	{
		renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
		this.isMobile = isMobile;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
		float num = 0.5f;
		if (isMobile || RendererCounter.MobileMode)
		{
			num *= 0.5f;
		}
		int width = Mathf.CeilToInt(num * (float)cameraTextureDescriptor.width);
		int height = Mathf.CeilToInt(num * (float)cameraTextureDescriptor.height);
		colorRTDescriptor = new RenderTextureDescriptor(width, height, GraphicsFormat.R16G16_SFloat, 0);
		colorRTDescriptor.msaaSamples = 1;
		depthRTDescriptor = new RenderTextureDescriptor(width, height, RenderTextureFormat.Depth, 16);
		depthRTDescriptor.msaaSamples = 1;
		depthRTDescriptor.memoryless = RenderTextureMemoryless.Depth;
		colorHandle.Init(colorRTName);
		depthHandle.Init(depthRTName);
	}

	public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		if (!(renderer is ForwardRenderer forwardRenderer))
		{
			return;
		}
		CommandBuffer commandBuffer = CommandBufferPool.Get("FX Distortion");
		commandBuffer.Clear();
		if (!RendererCounter.Enable)
		{
			commandBuffer.SetGlobalFloat(propID_EnableDistortion, 0f);
		}
		else
		{
			MatchSceneViewSizeIfNeed(renderingData.cameraData);
			using (new ProfilingScope(commandBuffer, samplerInitRT))
			{
				commandBuffer.GetTemporaryRT(colorHandle.id, colorRTDescriptor);
				commandBuffer.GetTemporaryRT(depthHandle.id, depthRTDescriptor);
				commandBuffer.SetRenderTarget(colorHandle.Identifier(), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, depthHandle.Identifier(), RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
				commandBuffer.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.identity);
				commandBuffer.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, forwardRenderer.MatContourBlit, 0, 0);
				commandBuffer.SetViewProjectionMatrices(renderingData.cameraData.viewMatrix, renderingData.cameraData.projectionMatrix);
			}
			context.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Clear();
			using (new ProfilingScope(commandBuffer, samplerDrawT))
			{
				DrawingSettings drawingSettings = CreateDrawingSettings(fxDistortionTag, ref renderingData, SortingCriteria.CommonTransparent);
				FilteringSettings filteringSettings = FilteringSettings.defaultValue;
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
			}
			commandBuffer.SetGlobalFloat(propID_EnableDistortion, 1f);
			commandBuffer.SetGlobalTexture(propID_RT_DistortionMap, colorHandle.id);
		}
		context.ExecuteCommandBuffer(commandBuffer);
		commandBuffer.Clear();
		CommandBufferPool.Release(commandBuffer);
	}

	private void MatchSceneViewSizeIfNeed(CameraData cameraData)
	{
		if (cameraData.isSceneViewCamera)
		{
			colorRTDescriptor.width = cameraData.pixelWidth;
			colorRTDescriptor.height = cameraData.pixelHeight;
			depthRTDescriptor.width = cameraData.pixelWidth;
			depthRTDescriptor.height = cameraData.pixelHeight;
		}
	}

	public override void FrameCleanup(CommandBuffer cmd)
	{
		if (cmd == null)
		{
			throw new ArgumentNullException("FxDistortionRenderPass FrameCleanup");
		}
		CheckAndReleaseRT(ref colorHandle);
		CheckAndReleaseRT(ref depthHandle);
		void CheckAndReleaseRT(ref RenderTargetHandle handle)
		{
			if (handle.id != RenderTargetHandle.CameraTarget.id)
			{
				cmd.ReleaseTemporaryRT(handle.id);
				handle = RenderTargetHandle.CameraTarget;
			}
		}
	}
}
