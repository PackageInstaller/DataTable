using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCompose : IGamePlayerComposeBase
{
	bool _0024Kwd(List<BagItem> p1, List<BagItem> p2, out int p3);

	void _0024lwd(int p1, bool p2);
}
