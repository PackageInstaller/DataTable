namespace UnityEngine.Rendering
{
	[IgnoredByDeepProfiler]
	[Obsolete("Please use ProfilingScope")]
	public struct ProfilingSample : IDisposable
	{
		private readonly CommandBuffer m_Cmd;

		private readonly string m_Name;

		private bool m_Disposed;

		private CustomSampler m_Sampler;

		public ProfilingSample(CommandBuffer cmd, string name, CustomSampler sampler = null)
		{
			m_Cmd = cmd;
			m_Name = name;
			m_Disposed = false;
			if (cmd != null && name != "")
			{
				cmd.BeginSample(name);
			}
			m_Sampler = sampler;
		}

		public ProfilingSample(CommandBuffer cmd, string format, object arg)
			: this(cmd, string.Format(format, arg))
		{
		}

		public ProfilingSample(CommandBuffer cmd, string format, params object[] args)
			: this(cmd, string.Format(format, args))
		{
		}

		[IDTag(1)]
		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(865))
			{
				WrappersManagerImpl.GetPatch(865).__Gen_Wrap_289(ref this);
			}
			else
			{
				Dispose(disposing: true);
			}
		}

		[IDTag(0)]
		private void Dispose(bool disposing)
		{
			if (WrappersManagerImpl.IsPatched(866))
			{
				WrappersManagerImpl.GetPatch(866).__Gen_Wrap_288(ref this, disposing);
			}
			else if (!m_Disposed)
			{
				if (disposing && m_Cmd != null && m_Name != "")
				{
					m_Cmd.EndSample(m_Name);
				}
				m_Disposed = true;
			}
		}
	}
}
