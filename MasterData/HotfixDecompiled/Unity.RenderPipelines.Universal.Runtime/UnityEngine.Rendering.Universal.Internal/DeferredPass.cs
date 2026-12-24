namespace UnityEngine.Rendering.Universal.Internal
{
	internal class DeferredPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal TextureHandle color;

			internal TextureHandle depth;

			internal RenderingData renderingData;

			internal DeferredLights deferredLights;
		}

		private DeferredLights m_DeferredLights;

		public DeferredPass(RenderPassEvent evt, DeferredLights deferredLights)
		{
			profilingSampler = new ProfilingSampler("DeferredPass");
			renderPassEvent = evt;
			m_DeferredLights = deferredLights;
		}

		public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescripor)
		{
			if (WrappersManagerImpl.IsPatched(2943))
			{
				WrappersManagerImpl.GetPatch(2943).__Gen_Wrap_467(this, cmd, cameraTextureDescripor);
				return;
			}
			RTHandle rTHandle = m_DeferredLights.GbufferAttachments[m_DeferredLights.GBufferLightingIndex];
			RTHandle rTHandle2 = m_DeferredLights.DepthAttachmentHandle;
			if (m_DeferredLights.UseRenderPass)
			{
				ConfigureInputAttachments(m_DeferredLights.DeferredInputAttachments, m_DeferredLights.DeferredInputIsTransient);
			}
			ConfigureTarget(rTHandle, rTHandle2);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2944))
			{
				WrappersManagerImpl.GetPatch(2944).__Gen_Wrap_33(this, context, ref renderingData);
			}
			else
			{
				m_DeferredLights.ExecuteDeferredPass(context, ref renderingData);
			}
		}

		internal void Render(RenderGraph renderGraph, TextureHandle color, TextureHandle depth, TextureHandle[] gbuffer, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(2673))
			{
				WrappersManagerImpl.GetPatch(2673).__Gen_Wrap_862(this, renderGraph, color, depth, gbuffer, ref renderingData);
				return;
			}
			PassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<PassData>("Deferred Lighting Pass", out passData, profilingSampler);
			passData.color = renderGraphBuilder.UseColorBuffer(in color, 0);
			passData.depth = renderGraphBuilder.UseDepthBuffer(in depth, DepthAccess.ReadWrite);
			passData.deferredLights = m_DeferredLights;
			passData.renderingData = renderingData;
			for (int i = 0; i < gbuffer.Length; i++)
			{
				if (i != m_DeferredLights.GBufferLightingIndex)
				{
					renderGraphBuilder.ReadTexture(in gbuffer[i]);
				}
			}
			renderGraphBuilder.AllowPassCulling(value: false);
			renderGraphBuilder.SetRenderFunc((PassData data, RenderGraphContext context) =>
			{
				data.deferredLights.ExecuteDeferredPass(context.renderContext, ref data.renderingData);
			});
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(2945))
			{
				WrappersManagerImpl.GetPatch(2945).__Gen_Wrap_38(this, cmd);
			}
			else
			{
				m_DeferredLights.OnCameraCleanup(cmd);
			}
		}

		public void <>iFixBaseProxy_Configure(CommandBuffer P0, RenderTextureDescriptor P1)
		{
			base.Configure(P0, P1);
		}

		public void <>iFixBaseProxy_OnCameraCleanup(CommandBuffer P0)
		{
			base.OnCameraCleanup(P0);
		}
	}
}
