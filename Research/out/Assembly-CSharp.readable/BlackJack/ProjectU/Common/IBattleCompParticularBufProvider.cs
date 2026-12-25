using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompParticularBufProvider : IBattleCompBase
{
	List<IBufProvider> _0024sGd(BattleActorChar p1);

	void _0024SGd(BattleTeamType p1, ParticularBufInfo p2);

	void _0024tGd(BattleTeamType p1, int p2, int p3, BufSrcType p4);
}
