using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerGiftStore : IGamePlayerGiftStoreBase
{
	IEnumerable<string> _0024lyd();

	void _0024Lyd(string p1, int p2, int p3, DateTime p4, int p5, bool p6, DateTime p7, DateTime p8);

	void _0024myd(string p1);

	void _0024Myd(int p1, List<BagItem> p2, DateTime p3);

	bool _0024nyd(ConfigDataGiftStoreItemInfo p1);
}
