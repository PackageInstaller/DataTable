using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompRecord : IBattleCompBase
{
	BattleRecord _0024XAd();

	void _0024yAd(FightCmd _1);

	void _0024YAd(PlayerTeamBattleFormationInfo _1);

	void _0024zAd(ControllerId _1, Dictionary<int, int> _1);

	List<int> _0024ZAd(ControllerId _1);

	void _0024abd(BattleCamp _1, int _1);

	bool _0024Abd(BattleCamp _1, int _1);

	void _0024bbd(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1);
}
