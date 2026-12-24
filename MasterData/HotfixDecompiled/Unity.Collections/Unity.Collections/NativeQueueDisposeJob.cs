namespace Unity.Collections
{
	[BurstCompile]
	internal struct NativeQueueDisposeJob : IJob
	{
		public NativeQueueDispose Data;

		public void Execute()
		{
			Data.Dispose();
		}
	}
}
