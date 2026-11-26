using System;
using System.Threading;

namespace Azur.Gameplay.Units.World;

internal static class UpdateBucketIdAllocator
{
	private static int s_NextBucketId;

	public static int Allocate()
	{
		int num = Interlocked.Increment(ref s_NextBucketId);
		if (num <= 0)
		{
			throw new InvalidOperationException("Update bucket ID has reached its maximum value.");
		}
		return num;
	}
}
