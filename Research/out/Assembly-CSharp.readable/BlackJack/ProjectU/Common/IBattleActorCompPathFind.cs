using System;
using System.Collections.Generic;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompPathFind : IBattleActorComp, ICommonActorComp, IBattleActorPathFind
{
	List<BattleGrid> _0024DqC(BattleGrid p1, int p2, Func<DJNode, DJLink, int> p3);

	List<KeyValuePair<BattleGrid, int>> _0024eqC(BattleGrid p1, int p2, Func<DJNode, DJLink, int> p3);

	List<KeyValuePair<BattleGrid, int>> _0024EqC(BattleGrid p1, Func<DJNode, DJLink, int> p2);

	List<BattleGrid> _0024fqC(BattleGrid p1, BattleGrid p2, Func<DJNode, DJLink, int> p3, out int p4);
}
