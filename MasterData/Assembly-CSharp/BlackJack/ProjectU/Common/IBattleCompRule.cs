using System.Collections;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompRule : IBattleCompBase, IBattleEventProcessor
{
	IEnumerator _0024Tbd();

	string _0024ubd();

	BattleCamp _0024Ubd();

	void _0024vbd(BattleCamp p1);

	void _0024Vbd(BattleTeamBase p1);

	bool _0024wbd(BattleTeamBase p1);
}
