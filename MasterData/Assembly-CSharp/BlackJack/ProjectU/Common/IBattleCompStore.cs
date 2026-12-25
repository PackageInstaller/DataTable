using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompStore : IBattleCompBase, IBattleStore
{
	bool _0024NHd(BattleActorBase p1, List<int> p2, out int p3);

	bool _0024oHd(BattleActorBase p1, List<int> p2, out int p3);
}
