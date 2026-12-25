using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorPerform
{
	void _0024skC(IEnumerable<GridPosition> p1, IList<ActionProcess> p2, int p3, bool p4 = false);

	void _0024SkC(GridPosition p1, IList<ActionProcess> p2, int p3, bool p4 = false);

	void _0024tkC(GridPosition p1, IList<ActionProcess> p2, int p3, bool p4 = false);
}
