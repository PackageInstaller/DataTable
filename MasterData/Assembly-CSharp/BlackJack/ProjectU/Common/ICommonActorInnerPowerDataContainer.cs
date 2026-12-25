using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICommonActorInnerPowerDataContainer
{
	Dictionary<InnerPowerBranch, int> _0024nSC();

	Dictionary<PropertiesId, int> _0024NSC();

	IEnumerable<int> _0024oSC(bool p1);

	int _0024OSC();
}
