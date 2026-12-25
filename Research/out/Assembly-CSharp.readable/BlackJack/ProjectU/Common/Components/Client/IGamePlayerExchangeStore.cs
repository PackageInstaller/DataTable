using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerExchangeStore : IGamePlayerExchangeStoreBase
{
	bool _0024ZWd(int p1, int p2, int p3, out int p4);

	bool _0024axd(int p1, Dictionary<int, int> p2, out int p3);

	ExchangeStore _0024Axd(int p1);

	void _0024bxd(int p1);
}
