using System.Collections;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompRule : IBattleCompBase, IBattleEventProcessor
{
	IEnumerator _0024QVC();

	string _0024rVC();

	BattleCamp _0024RVC();

	void _0024sVC(BattleCamp _1);

	void _0024SVC(BattleTeamBase _1);

	bool _0024tVC(BattleTeamBase _1);
}
