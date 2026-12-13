using System;
using System.Collections.Generic;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompPathFind : IBattleActorComp, ICommonActorComp, IBattleActorPathFind
{
	List<BattleGrid> _0024IKC(BattleGrid _1, int _1, Func<DJNode, DJLink, int> _1);

	List<KeyValuePair<BattleGrid, int>> _0024jKC(BattleGrid _1, int _1, Func<DJNode, DJLink, int> _1);

	List<KeyValuePair<BattleGrid, int>> _0024JKC(BattleGrid _1, Func<DJNode, DJLink, int> _1);

	List<BattleGrid> _0024kKC(BattleGrid _1, BattleGrid _1, Func<DJNode, DJLink, int> _1, out int _1);
}
