using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerHotSpring : IGamePlayerHotSpringBase
{
	int _0024DXd(int _1);

	HotSpringRoleInfo _0024eXd(int _1);

	int _0024EXd();

	int _0024fXd();

	IEnumerable<int> _0024FXd();

	void _0024gXd(int _1, int _1, List<int> _1);

	void _0024GXd(int _1, HotSpringGameStatisticInfo _1);

	void _0024hXd();

	void _0024HXd(int _1, int _1, List<BagItem> _1);

	void _0024iXd(List<HotSpringBroadcastInfo> _1);

	bool _0024IXd();

	HotSpringBroadcastInfo _0024jXd();
}
