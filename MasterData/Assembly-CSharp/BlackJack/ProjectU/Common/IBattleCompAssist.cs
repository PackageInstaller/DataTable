using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompAssist : IBattleCompBase, IBattleAssist
{
	List<IBufProvider> _0024Tcd(BattleActorChar _1);

	void _0024ucd(BattleCamp _1, List<int> _1, bool _1);

	void _0024Ucd(BattleTeamBase _1, int _1);

	void _0024vcd(BattleTeamBase _1, int _1);
}
