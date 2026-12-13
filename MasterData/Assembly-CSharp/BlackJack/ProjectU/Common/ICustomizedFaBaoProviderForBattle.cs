using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICustomizedFaBaoProviderForBattle
{
	IEnumerable<BattleType> _0024XFd();

	bool _0024yFd(BattleType _1);

	void _0024YFd(BattleType _1, PlayerTeamBattleFormationInfo _1);

	bool _0024zFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1);
}
