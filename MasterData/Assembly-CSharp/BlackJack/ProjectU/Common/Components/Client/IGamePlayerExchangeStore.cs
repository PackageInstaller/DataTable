using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerExchangeStore : IGamePlayerExchangeStoreBase
{
	bool _0024Trd(int _1, int _1, int _1, out int _1);

	bool _0024urd(int _1, Dictionary<int, int> _1, out int _1);

	ExchangeStore _0024Urd(int _1);

	void _0024vrd(int _1);
}
