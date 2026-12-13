using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBackFlow : IGamePlayerBackFlowBase
{
	void _0024hOd(int _1);

	List<int> _0024HOd();

	bool _0024iOd(int _1);

	List<BackFlowRecommendItemInfo> _0024IOd();

	List<ConfigDataBackFlowBlessItemInfo> _0024jOd();

	ConfigDataBackFlowBlessItemInfo[] _0024JOd();
}
