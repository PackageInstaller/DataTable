using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IRaffleCapabilities
{
	IEnumerable<ItemInfo> DrawWithCount(int p1, Random p2, out IDictionary<int, int> p3, out IEnumerable<PrizeRecord> p4, DateTime p5, int p6);
}
