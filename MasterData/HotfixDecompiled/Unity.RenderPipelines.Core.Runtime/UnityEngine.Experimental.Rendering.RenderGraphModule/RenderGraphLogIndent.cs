namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal struct RenderGraphLogIndent : IDisposable
	{
		private int m_Indentation;

		private RenderGraphLogger m_Logger;

		private bool m_Disposed;

		public RenderGraphLogIndent(RenderGraphLogger logger, int indentation = 1)
		{
			m_Disposed = false;
			m_Indentation = indentation;
			m_Logger = logger;
			m_Logger.IncrementIndentation(m_Indentation);
		}

		[IDTag(1)]
		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(123))
			{
				WrappersManagerImpl.GetPatch(123).__Gen_Wrap_55(ref this);
			}
			else
			{
				Dispose(disposing: true);
			}
		}

		[IDTag(0)]
		private void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(124))
			{
				WrappersManagerImpl.GetPatch(124).__Gen_Wrap_54(ref this, disposing);
			}
			else if (!m_Disposed)
			{
				if (disposing && m_Logger != null)
				{
					m_Logger.DecrementIndentation(m_Indentation);
				}
				m_Disposed = true;
			}
		}
	}
}
