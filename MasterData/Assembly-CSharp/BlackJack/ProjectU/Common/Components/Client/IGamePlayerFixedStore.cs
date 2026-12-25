using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFixedStore : IGamePlayerFixedStoreBase
{
	bool _0024aXd(FixedStore p1, FixedStoreItem p2, int p3, out int p4);

	bool _0024AXd(int p1, int p2, int p3, DateTime p4, out int p5);
}
