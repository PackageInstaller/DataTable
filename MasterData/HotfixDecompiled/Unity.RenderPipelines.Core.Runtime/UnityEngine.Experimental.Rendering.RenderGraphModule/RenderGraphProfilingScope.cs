namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public struct RenderGraphProfilingScope : IDisposable
	{
		private bool m_Disposed;

		private ProfilingSampler m_Sampler;

		private RenderGraph m_RenderGraph;

		public RenderGraphProfilingScope(RenderGraph renderGraph, ProfilingSampler sampler)
		{
			m_RenderGraph = renderGraph;
			m_Sampler = sampler;
			m_Disposed = false;
			renderGraph.BeginProfilingSampler(sampler);
		}

		[IDTag(1)]
		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(355))
			{
				WrappersManagerImpl.GetPatch(355).__Gen_Wrap_145(ref this);
			}
			else
			{
				Dispose(disposing: true);
			}
		}

		[IDTag(0)]
		private void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(356))
			{
				WrappersManagerImpl.GetPatch(356).__Gen_Wrap_144(ref this, disposing);
			}
			else if (!m_Disposed)
			{
				if (disposing)
				{
					m_RenderGraph.EndProfilingSampler(m_Sampler);
				}
				m_Disposed = true;
			}
		}
	}
}
