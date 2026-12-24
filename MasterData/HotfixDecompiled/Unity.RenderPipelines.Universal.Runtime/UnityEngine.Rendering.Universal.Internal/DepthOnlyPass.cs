namespace UnityEngine.Rendering.Universal.Internal
{
	public class DepthOnlyPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal TextureHandle cameraDepthTexture;

			internal RenderingData renderingData;

			internal ShaderTagId shaderTagId;

			internal FilteringSettings filteringSettings;
		}

		private static readonly ShaderTagId k_ShaderTagId = new ShaderTagId("DepthOnly");

		private static readonly ShaderTagId k_OutlineDepthTagId = new ShaderTagId("OutlineDepth");

		private GraphicsFormat depthStencilFormat;

		private PassData m_PassData;

		private FilteringSettings m_FilteringSettings;

		private RTHandle destination { get; set; }

		internal ShaderTagId shaderTagId { get; set; } = k_ShaderTagId;

		public DepthOnlyPass(RenderPassEvent evt, RenderQueueRange renderQueueRange, LayerMask layerMask)
		{
			profilingSampler = new ProfilingSampler("DepthOnlyPass");
			m_PassData = new PassData();
			m_FilteringSettings = new FilteringSettings(renderQueueRange, layerMask);
			renderPassEvent = evt;
			useNativeRenderPass = false;
			shaderTagId = k_ShaderTagId;
		}

		public void Setup(RenderTextureDescriptor baseDescriptor, RTHandle depthAttachmentHandle)
		{
			if (WrappersManagerImpl.IsPatched(2559))
			{
				WrappersManagerImpl.GetPatch(2559).__Gen_Wrap_821(this, baseDescriptor, depthAttachmentHandle);
				return;
			}
			destination = depthAttachmentHandle;
			depthStencilFormat = baseDescriptor.depthStencilFormat;
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2952))
			{
				WrappersManagerImpl.GetPatch(2952).__Gen_Wrap_29(this, cmd, ref renderingData);
			}
			else if (renderingData.cameraData.renderer.useDepthPriming && (renderingData.cameraData.renderType == CameraRenderType.Base || renderingData.cameraData.clearDepth))
			{
				ConfigureTarget(renderingData.cameraData.renderer.cameraDepthTargetHandle);
				ConfigureClear(ClearFlag.Depth, Color.black);
			}
			else
			{
				useNativeRenderPass = true;
				ConfigureTarget(destination);
				ConfigureClear(ClearFlag.All, Color.black);
			}
		}

		private static void ExecutePass(ScriptableRenderContext context, PassData passData, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2646))
			{
				WrappersManagerImpl.GetPatch(2646).__Gen_Wrap_612(context, passData, ref renderingData);
				return;
			}
			CommandBuffer commandBuffer = renderingData.commandBuffer;
			ShaderTagId shaderTagId = passData.shaderTagId;
			FilteringSettings filteringSettings = passData.filteringSettings;
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(URPProfileId.DepthPrepass)))
			{
				context.ExecuteCommandBuffer(commandBuffer);
				commandBuffer.Clear();
				SortingCriteria defaultOpaqueSortFlags = renderingData.cameraData.defaultOpaqueSortFlags;
				DrawingSettings drawingSettings = RenderingUtils.CreateDrawingSettings(shaderTagId, ref renderingData, defaultOpaqueSortFlags);
				drawingSettings.perObjectData = PerObjectData.None;
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
				drawingSettings = RenderingUtils.CreateDrawingSettings(k_OutlineDepthTagId, ref renderingData, defaultOpaqueSortFlags);
				drawingSettings.perObjectData = PerObjectData.None;
				context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref filteringSettings);
				if (UniversalRenderer.StaticInstancingDrawAction != null)
				{
					UniversalRenderer.StaticInstancingDrawAction(commandBuffer, 2000, 2);
				}
			}
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2954))
			{
				WrappersManagerImpl.GetPatch(2954).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			m_PassData.shaderTagId = shaderTagId;
			m_PassData.filteringSettings = m_FilteringSettings;
			ExecutePass(context, m_PassData, ref renderingData);
		}

		internal void Render(RenderGraph renderGraph, out TextureHandle cameraDepthTexture, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2641))
			{
				WrappersManagerImpl.GetPatch(2641).__Gen_Wrap_847(this, renderGraph, out cameraDepthTexture, ref renderingData);
				return;
			}
			PassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<PassData>("DepthOnly Prepass", out passData, profilingSampler);
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.graphicsFormat = GraphicsFormat.None;
			cameraTargetDescriptor.depthStencilFormat = GraphicsFormat.D24_UNorm_S8_UInt;
			cameraTargetDescriptor.depthBufferBits = 24;
			cameraTargetDescriptor.msaaSamples = 1;
			cameraDepthTexture = UniversalRenderer.CreateRenderGraphTexture(renderGraph, cameraTargetDescriptor, "_CameraDepthTexture", clear: true);
			passData.cameraDepthTexture = renderGraphBuilder.UseDepthBuffer(in cameraDepthTexture, DepthAccess.Write);
			passData.renderingData = renderingData;
			passData.shaderTagId = shaderTagId;
			passData.filteringSettings = m_FilteringSettings;
			renderGraphBuilder.AllowPassCulling(value: false);
			renderGraphBuilder.SetRenderFunc((PassData data, RenderGraphContext context) =>
			{
				ExecutePass(context.renderContext, data, ref data.renderingData);
			});
		}

		public void <>iFixBaseProxy_OnCameraSetup(CommandBuffer P0, ref RenderingData P1)
		{
			base.OnCameraSetup(P0, ref P1);
		}
	}
}
