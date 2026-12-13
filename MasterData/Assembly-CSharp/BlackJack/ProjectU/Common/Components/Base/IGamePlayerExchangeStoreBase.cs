using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerExchangeStoreBase
{
	bool _0024SsD(int _1, int _1, int _1, out ExchangeStoreItem _1, out int _1);

	bool _0024tsD(int _1, Dictionary<int, int> _1, out Dictionary<int, ItemInfo> _1, out Dictionary<int, ItemInfo> _1, out int _1);

	bool _0024TsD(int _1, out int _1);
}
