using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IBagDataContainer : IBagDataContainerBase
{
	bool _0024XfD(long p1, List<CommonPropertyInfo> p2);

	void _0024yfD(long p1);

	IEnumerable<int> _0024YfD();
}
