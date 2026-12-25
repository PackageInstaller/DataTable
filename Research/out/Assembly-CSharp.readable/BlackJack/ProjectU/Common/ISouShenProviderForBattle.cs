using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ISouShenProviderForBattle
{
	IEnumerable<BattleType> _0024Yld();

	bool _0024zld(BattleType p1);

	void _0024Zld(BattleType p1, PlayerTeamBattleFormationInfo p2);

	bool _0024aLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3);

	bool _0024ALd(BattleType p1);

	void _0024bLd(BattleType p1, PlayerTeamBattleFormationInfo p2);

	bool _0024BLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3);
}
