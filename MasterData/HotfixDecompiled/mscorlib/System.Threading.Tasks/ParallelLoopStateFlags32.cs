namespace System.Threading.Tasks
{
	internal class ParallelLoopStateFlags32 : ParallelLoopStateFlags
	{
		internal volatile int _lowestBreakIteration = int.MaxValue;

		internal int LowestBreakIteration => _lowestBreakIteration;

		internal bool ShouldExitLoop(int CallerIteration)
		{
			int loopStateFlags = LoopStateFlags;
			if (loopStateFlags != 0)
			{
				if ((loopStateFlags & 0xD) == 0)
				{
					if ((loopStateFlags & 2) != 0)
					{
						return CallerIteration > LowestBreakIteration;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		internal bool ShouldExitLoop()
		{
			int loopStateFlags = LoopStateFlags;
			if (loopStateFlags != 0)
			{
				return (loopStateFlags & 9) != 0;
			}
			return false;
		}
	}
}
