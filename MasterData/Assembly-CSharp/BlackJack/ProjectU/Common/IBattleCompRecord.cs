using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompRecord : IBattleCompBase
{
	BattleRecord _0024YBd();

	void _0024zBd(FightCmd p1);

	void _0024ZBd(PlayerTeamBattleFormationInfo p1);

	void _0024acd(ControllerId p1, Dictionary<int, int> p2);

	List<int> _0024Acd(ControllerId p1);

	void _0024bcd(BattleCamp p1, int p2);

	bool _0024Bcd(BattleCamp p1, int p2);

	void _0024ccd(ControllerId p1, PlayerTeamBattleFormationInfo.HuanShouItem p2);
}
