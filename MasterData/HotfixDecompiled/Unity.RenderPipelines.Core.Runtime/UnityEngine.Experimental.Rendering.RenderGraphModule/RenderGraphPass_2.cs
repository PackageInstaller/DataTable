namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
	internal sealed class RenderGraphPass<PassData> : RenderGraphPass where PassData : class, new()
	{
		internal PassData data;

		internal RenderFunc<PassData> renderFunc;

		public override void Execute(RenderGraphContext renderGraphContext)
		{
			GetExecuteDelegate<PassData>()(data, renderGraphContext);
		}

		public void Initialize(int passIndex, PassData passData, string passName, ProfilingSampler sampler)
		{
			Clear();
			index = passIndex;
			data = passData;
			name = passName;
			customSampler = sampler;
		}

		public override void Release(RenderGraphObjectPool pool)
		{
			Clear();
			pool.Release(data);
			data = null;
			renderFunc = null;
			pool.Release(this);
		}

		public override bool HasRenderFunc()
		{
			return renderFunc != null;
		}
	}
}
