using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public struct SummonDropItem(int p1, BagItem p2, bool p3)
{
	public readonly int TargetDrawTimes = p1;

	public readonly BagItem bagItem = p2;

	public readonly bool Achieved = p3;
}
