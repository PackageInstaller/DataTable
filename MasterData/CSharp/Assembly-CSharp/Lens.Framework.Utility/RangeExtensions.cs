using System;

namespace Lens.Framework.Utility;

public static class RangeExtensions
{
	public static RangeEnumerator GetEnumerator(this Range range)
	{
		if (range.Start.IsFromEnd || range.End.IsFromEnd)
		{
			throw new ArgumentException("Does not support range from end!");
		}
		return new RangeEnumerator(range.Start.Value, range.End.Value);
	}

	public static RangeStep By(this Range range, int step)
	{
		if (step == 0)
		{
			throw new ArgumentException("Step is invalid!");
		}
		return new RangeStep(range, step);
	}
}
