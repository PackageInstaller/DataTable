namespace Unity.Collections
{
	[BurstCompatible]
	[NativeContainer]
	internal struct NativeListDispose
	{
		[NativeDisableUnsafePtrRestriction]
		public unsafe UntypedUnsafeList* m_ListData;

		public unsafe void Dispose()
		{
			UnsafeList<int>* listData = (UnsafeList<int>*)m_ListData;
			UnsafeList<int>.Destroy(listData);
		}
	}
}
