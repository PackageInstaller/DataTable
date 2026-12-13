using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorInnerPowerDataContainer
{
	Dictionary<InnerPowerBranch, int> _0024ORC();

	Dictionary<PropertiesId, int> _0024pRC();

	IEnumerable<int> _0024PRC(bool _1);

	int _0024qRC();
}
