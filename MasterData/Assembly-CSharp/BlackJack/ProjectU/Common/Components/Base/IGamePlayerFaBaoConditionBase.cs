using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerFaBaoConditionBase
{
	bool _0024GSD(IFaBaoActor _1, FaBaoCondInfo _1, out int _1);

	bool _0024hSD(IFaBaoActor _1, List<FaBaoCondInfo> _1, out int _1);
}
