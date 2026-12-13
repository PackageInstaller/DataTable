using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompParticularBufProvider : IBattleCompBase
{
	List<IBufProvider> _0024obd(BattleActorChar _1);

	void _0024Obd(BattleTeamType _1, ParticularBufInfo _1);

	void _0024pbd(BattleTeamType _1, int _1, int _1, BufSrcType _1);
}
