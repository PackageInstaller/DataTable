using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public struct SummonDropItem(int _1, BagItem _1, bool _1)
{
	public readonly int TargetDrawTimes = _1;

	public readonly BagItem bagItem = _1;

	public readonly bool Achieved = _1;
}
