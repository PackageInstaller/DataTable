namespace UnityEngine.Rendering
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[Obsolete("VolumeIsolationScope is deprecated, it does not have any effect anymore.")]
	public struct VolumeIsolationScope : IDisposable
	{
		public VolumeIsolationScope(bool unused)
		{
		}

		void IDisposable.Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1765))
			{
				WrappersManagerImpl.GetPatch(1765).__Gen_Wrap_681(ref this);
			}
		}
	}
}
