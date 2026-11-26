using System;

namespace Lens.Framework.Utility;

public readonly struct RangeStep(Range range, int step)
{
	public readonly Range range = range;

	public readonly int step = step;

	public RangeEnumerator GetEnumerator()
	{
		if (range.Start.IsFromEnd || range.End.IsFromEnd)
		{
			throw new ArgumentException("Does not support range from end!");
		}
		return new RangeEnumerator(range.Start.Value, range.End.Value, step);
	}
}
