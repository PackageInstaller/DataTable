namespace System.Threading.Tasks
{
	public struct ParallelLoopResult
	{
		internal bool _completed;

		internal long? _lowestBreakIteration;
	}
}
