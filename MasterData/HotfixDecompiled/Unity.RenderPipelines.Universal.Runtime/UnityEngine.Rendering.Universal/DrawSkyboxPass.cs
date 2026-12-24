namespace UnityEngine.Rendering.Universal
{
	public class DrawSkyboxPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal TextureHandle color;

			internal TextureHandle depth;

			internal RenderingData renderingData;

			internal DrawSkyboxPass pass;
		}

		public DrawSkyboxPass(RenderPassEvent evt)
		{
			profilingSampler = new ProfilingSampler("DrawSkyboxPass");
			renderPassEvent = evt;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1900))
			{
				WrappersManagerImpl.GetPatch(1900).__Gen_Wrap_33(this, context, ref renderingData);
				return;
			}
			Camera camera = renderingData.cameraData.camera;
			DebugHandler activeDebugHandler = ScriptableRenderPass.GetActiveDebugHandler(ref renderingData);
			if (activeDebugHandler == null || !activeDebugHandler.IsScreenClearNeeded)
			{
				if (UpscalerManager.ApplyShaderGlobals(renderingData.commandBuffer, ref renderingData.cameraData))
				{
					CommandBuffer commandBuffer = renderingData.commandBuffer;
					context.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
				}
				context.DrawSkybox(camera);
				if (UpscalerManager.ClearShaderGlobals(renderingData.commandBuffer, ref renderingData.cameraData))
				{
					CommandBuffer commandBuffer2 = renderingData.commandBuffer;
					context.ExecuteCommandBuffer(commandBuffer2);
					commandBuffer2.Clear();
				}
			}
		}

		internal void Render(RenderGraph renderGraph, TextureHandle colorTarget, TextureHandle depthTarget, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1901))
			{
				WrappersManagerImpl.GetPatch(1901).__Gen_Wrap_603(this, renderGraph, colorTarget, depthTarget, ref renderingData);
				return;
			}
			PassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<PassData>("Draw Skybox Pass", out passData, profilingSampler);
			passData.color = renderGraphBuilder.UseColorBuffer(in colorTarget, 0);
			passData.depth = renderGraphBuilder.UseDepthBuffer(in depthTarget, DepthAccess.Read);
			passData.renderingData = renderingData;
			passData.pass = this;
			renderGraphBuilder.AllowPassCulling(value: false);
			renderGraphBuilder.SetRenderFunc((PassData data, RenderGraphContext context) =>
			{
				data.pass.Execute(context.renderContext, ref data.renderingData);
			});
		}
	}
}
