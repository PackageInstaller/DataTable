using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerExchangeStore : IGamePlayerExchangeStoreBase
{
	bool _0024XVd(int _1, int _1, int _1, out int _1);

	bool _0024yVd(int _1, Dictionary<int, int> _1, out int _1);

	ExchangeStore _0024YVd(int _1);

	void _0024zVd(int _1);
}
