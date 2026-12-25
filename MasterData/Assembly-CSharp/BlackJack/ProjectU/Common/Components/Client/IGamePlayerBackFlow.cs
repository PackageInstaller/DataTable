using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBackFlow : IGamePlayerBackFlowBase
{
	void _0024nud(int p1);

	List<int> _0024Nud();

	bool _0024oud(int p1);

	List<BackFlowRecommendItemInfo> _0024Oud();

	List<ConfigDataBackFlowBlessItemInfo> _0024pud();

	ConfigDataBackFlowBlessItemInfo[] _0024Pud();
}
