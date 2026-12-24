namespace VGame.Mono
{
	[IgnoredByDeepProfiler]
	public readonly struct ProfilerScope : IDisposable
	{
		[NativeDisableUnsafePtrRestriction]
		private readonly IntPtr m_Ptr;

		public unsafe ProfilerScope(string name)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					ProfilerMarker profilerMarker = new ProfilerMarker(name);
					m_Ptr = ((ProfilerMarker*)((nint)(&profilerMarker)))->Handle;
					if (!(m_Ptr != IntPtr.Zero))
					{
						return;
					}
					break;
				}
				case 0:
					ProfilerUnsafeUtility.BeginSample((m_Ptr));
					return;
				}
				num = 0;
			}
		}

		public void Dispose()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(m_Ptr != IntPtr.Zero))
					{
						return;
					}
					break;
				case 1:
					ProfilerUnsafeUtility.EndSample((m_Ptr));
					return;
				}
				num = 1;
			}
		}
	}
}
