using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerExchangeStoreBase
{
	bool _0024UtD(int p1, int p2, int p3, out ExchangeStoreItem p4, out int p5);

	bool _0024vtD(int p1, Dictionary<int, int> p2, out Dictionary<int, ItemInfo> p3, out Dictionary<int, ItemInfo> p4, out int p5);

	bool _0024VtD(int p1, out int p2);
}
