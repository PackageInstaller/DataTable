namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public struct RenderGraphExecution : IDisposable
	{
		private RenderGraph renderGraph;

		internal RenderGraphExecution(RenderGraph renderGraph)
		{
			this.renderGraph = renderGraph;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(96))
			{
				WrappersManagerImpl.GetPatch(96).__Gen_Wrap_102(ref this);
			}
			else
			{
				renderGraph.Execute();
			}
		}
	}
}
