using System;
using System.Collections.Generic;
using BlackJack.PathFinding;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompPathFind : IBattleActorComp, ICommonActorComp, IBattleActorPathFind
{
	List<BattleGrid> _0024fpC(BattleGrid _1, int _1, Func<DJNode, DJLink, int> _1);

	List<KeyValuePair<BattleGrid, int>> _0024FpC(BattleGrid _1, int _1, Func<DJNode, DJLink, int> _1);

	List<KeyValuePair<BattleGrid, int>> _0024gpC(BattleGrid _1, Func<DJNode, DJLink, int> _1);

	List<BattleGrid> _0024GpC(BattleGrid _1, BattleGrid _1, Func<DJNode, DJLink, int> _1, out int _1);
}
