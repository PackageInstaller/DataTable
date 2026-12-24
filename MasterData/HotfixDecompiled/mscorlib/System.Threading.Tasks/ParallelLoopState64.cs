namespace System.Threading.Tasks
{
	internal class ParallelLoopState64 : ParallelLoopState
	{
		private readonly ParallelLoopStateFlags64 _sharedParallelStateFlags;

		private long _currentIteration;

		internal long CurrentIteration
		{
			set
			{
				_currentIteration = value;
			}
		}

		internal ParallelLoopState64(ParallelLoopStateFlags64 sharedParallelStateFlags)
			: base(sharedParallelStateFlags)
		{
			_sharedParallelStateFlags = sharedParallelStateFlags;
		}
	}
}
