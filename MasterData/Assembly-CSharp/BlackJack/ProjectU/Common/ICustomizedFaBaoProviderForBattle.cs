using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ICustomizedFaBaoProviderForBattle
{
	IEnumerable<BattleType> _0024aKd();

	bool _0024AKd(BattleType _1);

	void _0024bKd(BattleType _1, PlayerTeamBattleFormationInfo _1);

	bool _0024BKd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1);
}
