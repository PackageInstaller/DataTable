namespace UnityEngine.Rendering
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct ProfilingScope : IDisposable
	{
		public ProfilingScope(CommandBuffer cmd, ProfilingSampler sampler)
		{
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(56))
			{
				WrappersManagerImpl.GetPatch(56).__Gen_Wrap_26(ref this);
			}
		}
	}
}
