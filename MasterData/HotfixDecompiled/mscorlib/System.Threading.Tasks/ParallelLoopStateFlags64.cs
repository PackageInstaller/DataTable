namespace System.Threading.Tasks
{
	internal class ParallelLoopStateFlags64 : ParallelLoopStateFlags
	{
		internal long _lowestBreakIteration = long.MaxValue;

		internal long LowestBreakIteration
		{
			get
			{
				if (IntPtr.Size >= 8)
				{
					return _lowestBreakIteration;
				}
				return Interlocked.Read(ref _lowestBreakIteration);
			}
		}

		internal bool ShouldExitLoop(long CallerIteration)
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
	}
}
