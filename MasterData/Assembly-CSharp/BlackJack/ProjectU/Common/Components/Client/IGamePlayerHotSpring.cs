using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerHotSpring : IGamePlayerHotSpringBase
{
	int _0024zSd(int _1);

	HotSpringRoleInfo _0024ZSd(int _1);

	int _0024atd();

	int _0024Atd();

	IEnumerable<int> _0024btd();

	void _0024Btd(int _1, int _1, List<int> _1);

	void _0024ctd(int _1, HotSpringGameStatisticInfo _1);

	void _0024Ctd();

	void _0024dtd(int _1, int _1, List<BagItem> _1);

	void _0024Dtd(List<HotSpringBroadcastInfo> _1);

	bool _0024etd();

	HotSpringBroadcastInfo _0024Etd();
}
