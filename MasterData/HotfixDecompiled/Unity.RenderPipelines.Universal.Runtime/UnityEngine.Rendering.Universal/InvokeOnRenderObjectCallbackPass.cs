namespace UnityEngine.Rendering.Universal
{
	internal class InvokeOnRenderObjectCallbackPass : ScriptableRenderPass
	{
		private class PassData
		{
			internal TextureHandle colorTarget;

			internal TextureHandle depthTarget;
		}

		public InvokeOnRenderObjectCallbackPass(RenderPassEvent evt)
		{
			profilingSampler = new ProfilingSampler("InvokeOnRenderObjectCallbackPass");
			renderPassEvent = evt;
			useNativeRenderPass = false;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1915))
			{
				WrappersManagerImpl.GetPatch(1915).__Gen_Wrap_33(this, context, ref renderingData);
			}
			else
			{
				context.InvokeOnRenderObjectCallback();
			}
		}

		internal void Render(RenderGraph renderGraph, TextureHandle colorTarget, TextureHandle depthTarget, ref RenderingData renderingData)
		{
			if (WrappersManagerImpl.IsPatched(1916))
			{
				WrappersManagerImpl.GetPatch(1916).__Gen_Wrap_603(this, renderGraph, colorTarget, depthTarget, ref renderingData);
				return;
			}
			PassData passData;
			using RenderGraphBuilder renderGraphBuilder = renderGraph.AddRenderPass<PassData>("OnRenderObject Callback Pass", out passData, profilingSampler);
			passData.colorTarget = renderGraphBuilder.UseColorBuffer(in colorTarget, 0);
			passData.depthTarget = renderGraphBuilder.UseDepthBuffer(in depthTarget, DepthAccess.ReadWrite);
			renderGraphBuilder.AllowPassCulling(value: false);
			renderGraphBuilder.SetRenderFunc((PassData data, RenderGraphContext context) =>
			{
				context.renderContext.InvokeOnRenderObjectCallback();
			});
		}
	}
}
