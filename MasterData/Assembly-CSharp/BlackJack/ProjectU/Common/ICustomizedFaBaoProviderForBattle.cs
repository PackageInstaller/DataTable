using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICustomizedFaBaoProviderForBattle
{
	IEnumerable<BattleType> _0024cLd();

	bool _0024CLd(BattleType p1);

	void _0024dLd(BattleType p1, PlayerTeamBattleFormationInfo p2);

	bool _0024DLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3);
}
