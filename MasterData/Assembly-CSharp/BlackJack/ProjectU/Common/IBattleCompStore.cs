using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompStore : IBattleCompBase, IBattleStore
{
	bool _0024LGd(BattleActorBase _1, List<int> _1, out int _1);

	bool _0024mGd(BattleActorBase _1, List<int> _1, out int _1);
}
