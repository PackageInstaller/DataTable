using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerUseItem : IGamePlayerUseItemBase
{
	bool _0024kED(ItemType p1, int p2, long p3, int p4, List<int> p5, bool p6, GameFunctionType p7, string p8);
}
