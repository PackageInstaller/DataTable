using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerHotSpring : IGamePlayerHotSpringBase
{
	int _0024FYd(int p1);

	HotSpringRoleInfo _0024gYd(int p1);

	int _0024GYd();

	int _0024hYd();

	IEnumerable<int> _0024HYd();

	void _0024iYd(int p1, int p2, List<int> p3);

	void _0024IYd(int p1, HotSpringGameStatisticInfo p2);

	void _0024jYd();

	void _0024JYd(int p1, int p2, List<BagItem> p3);

	void _0024kYd(List<HotSpringBroadcastInfo> p1);

	bool _0024KYd();

	HotSpringBroadcastInfo _0024lYd();
}
