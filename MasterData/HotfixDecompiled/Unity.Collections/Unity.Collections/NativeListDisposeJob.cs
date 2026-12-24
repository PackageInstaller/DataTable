namespace Unity.Collections
{
	[BurstCompatible]
	[BurstCompile]
	internal struct NativeListDisposeJob : IJob
	{
		internal NativeListDispose Data;

		public void Execute()
		{
			Data.Dispose();
		}
	}
}
