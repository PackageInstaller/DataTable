using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ISouShenProviderForBattle
{
	IEnumerable<BattleType> _0024Wkd();

	bool _0024xkd(BattleType _1);

	void _0024Xkd(BattleType _1, PlayerTeamBattleFormationInfo _1);

	bool _0024ykd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1);

	bool _0024Ykd(BattleType _1);

	void _0024zkd(BattleType _1, PlayerTeamBattleFormationInfo _1);

	bool _0024Zkd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1);
}
