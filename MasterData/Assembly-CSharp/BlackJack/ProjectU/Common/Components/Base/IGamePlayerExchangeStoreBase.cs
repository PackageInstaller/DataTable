using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerExchangeStoreBase
{
	bool _0024CnD(int _1, int _1, int _1, out ExchangeStoreItem _1, out int _1);

	bool _0024dnD(int _1, Dictionary<int, int> _1, out Dictionary<int, ItemInfo> _1, out Dictionary<int, ItemInfo> _1, out int _1);

	bool _0024DnD(int _1, out int _1);
}
