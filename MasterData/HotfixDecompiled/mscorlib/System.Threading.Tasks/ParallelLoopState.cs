namespace System.Threading.Tasks
{
	[DebuggerDisplay("ShouldExitCurrentIteration = {ShouldExitCurrentIteration}")]
	public class ParallelLoopState
	{
		private readonly ParallelLoopStateFlags _flagsBase;

		internal ParallelLoopState(ParallelLoopStateFlags fbase)
		{
			_flagsBase = fbase;
		}
	}
}
