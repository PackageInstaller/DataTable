using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface ISouShenProviderForBattle
{
	IEnumerable<BattleType> _0024uFd();

	bool _0024UFd(BattleType _1);

	void _0024vFd(BattleType _1, PlayerTeamBattleFormationInfo _1);

	bool _0024VFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1);

	bool _0024wFd(BattleType _1);

	void _0024WFd(BattleType _1, PlayerTeamBattleFormationInfo _1);

	bool _0024xFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1);
}
