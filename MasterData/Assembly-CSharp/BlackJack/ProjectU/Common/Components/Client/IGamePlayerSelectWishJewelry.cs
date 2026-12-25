using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSelectWishJewelry : IGamePlayerSelectWishJewelryBase
{
	void _0024fbD(WishJewelrySelectResultInfo p1);

	void _0024FbD(int p1, int p2, int p3);

	void _0024gbD(ulong p1, List<BagItem> p2);
}
