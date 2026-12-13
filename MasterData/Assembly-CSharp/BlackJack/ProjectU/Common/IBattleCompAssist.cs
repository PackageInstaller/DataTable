using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompAssist : IBattleCompBase, IBattleAssist
{
	List<IBufProvider> _0024RXC(BattleActorChar _1);

	void _0024sXC(BattleCamp _1, List<int> _1, bool _1);

	void _0024SXC(BattleTeamBase _1, int _1);

	void _0024tXC(BattleTeamBase _1, int _1);
}
