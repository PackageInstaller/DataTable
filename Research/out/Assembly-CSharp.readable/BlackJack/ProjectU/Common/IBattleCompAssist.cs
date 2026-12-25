using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompAssist : IBattleCompBase, IBattleAssist
{
	List<IBufProvider> _0024Udd(BattleActorChar p1);

	void _0024vdd(BattleCamp p1, List<int> p2, bool p3);

	bool _0024Vdd(BattleCamp p1, int p2);

	bool _0024wdd(BattleCamp p1, int p2);

	void _0024Wdd(BattleTeamBase p1, int p2);

	void _0024xdd(BattleTeamBase p1, int p2);
}
