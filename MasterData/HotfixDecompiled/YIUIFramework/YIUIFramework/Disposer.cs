namespace YIUIFramework
{
	public abstract class Disposer : IDisposer
	{
		private bool m_disposed;

		public bool Disposed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2357))
				{
					return WrappersManagerImpl.GetPatch(2357).__Gen_Wrap_21(this);
				}
				return m_disposed;
			}
		}

		public bool Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2358))
			{
				return WrappersManagerImpl.GetPatch(2358).__Gen_Wrap_21(this);
			}
			if (m_disposed)
			{
				return false;
			}
			m_disposed = true;
			OnDispose();
			return true;
		}

		protected abstract void OnDispose();
	}
}
