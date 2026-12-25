using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGiftStoreDataContainerBase
{
	IEnumerable<GiftStoreItem> _0024bbE();

	void _0024BbE(GiftStoreItem p1);

	GiftStoreItem _0024cbE(int p1);

	void _0024CbE(int p1, DateTime p2);

	void _0024dbE(IEnumerable<int> p1);

	void _0024DbE(GiftStoreItem p1);
}
