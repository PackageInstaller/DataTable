using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerGiftStore : IGamePlayerGiftStoreBase
{
	IEnumerable<string> _0024ESd();

	void _0024fSd(string _1, int _1, int _1, DateTime _1, int _1, bool _1, DateTime _1, DateTime _1);

	void _0024FSd(string _1);

	void _0024gSd(int _1, List<BagItem> _1, DateTime _1);

	bool _0024GSd(ConfigDataGiftStoreItemInfo _1);
}
