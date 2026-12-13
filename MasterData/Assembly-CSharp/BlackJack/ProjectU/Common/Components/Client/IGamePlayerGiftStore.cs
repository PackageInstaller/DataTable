using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerGiftStore : IGamePlayerGiftStoreBase
{
	IEnumerable<string> _0024jxd();

	void _0024Jxd(string _1, int _1, int _1, DateTime _1, int _1, bool _1, DateTime _1, DateTime _1);

	void _0024kxd(string _1);

	void _0024Kxd(int _1, List<BagItem> _1, DateTime _1);

	bool _0024lxd(ConfigDataGiftStoreItemInfo _1);
}
