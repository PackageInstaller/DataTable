using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

internal class IntervalStartComparer : IComparer<Interval>
{
	public int Compare(Interval a, Interval b)
	{
		return a.Start - b.Start;
	}
}
