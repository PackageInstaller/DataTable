using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBackFlow : IGamePlayerBackFlowBase
{
	void _0024ltd(int _1);

	List<int> _0024Ltd();

	bool _0024mtd(int _1);

	List<BackFlowRecommendItemInfo> _0024Mtd();

	List<ConfigDataBackFlowBlessItemInfo> _0024ntd();

	ConfigDataBackFlowBlessItemInfo[] _0024Ntd();
}
