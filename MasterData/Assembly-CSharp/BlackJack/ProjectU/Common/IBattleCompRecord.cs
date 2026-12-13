using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompRecord : IBattleCompBase
{
	BattleRecord _0024VwC();

	void _0024wwC(FightCmd _1);

	void _0024WwC(PlayerTeamBattleFormationInfo _1);

	void _0024xwC(ControllerId _1, Dictionary<int, int> _1);

	List<int> _0024XwC(ControllerId _1);

	void _0024ywC(BattleCamp _1, int _1);

	bool _0024YwC(BattleCamp _1, int _1);

	void _0024zwC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1);
}
