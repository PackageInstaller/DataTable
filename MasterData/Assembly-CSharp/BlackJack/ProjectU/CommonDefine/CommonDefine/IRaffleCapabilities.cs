using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public interface IRaffleCapabilities
{
	IEnumerable<ItemInfo> DrawWithCount(int _1, Random _1, out IDictionary<int, int> _1, out IEnumerable<PrizeRecord> _1, DateTime _1, int _1);
}
