using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompParticularBufProvider : IBattleCompBase
{
	List<IBufProvider> _0024qFd(BattleActorChar _1);

	void _0024QFd(BattleTeamType _1, ParticularBufInfo _1);

	void _0024rFd(BattleTeamType _1, int _1, int _1, BufSrcType _1);
}
