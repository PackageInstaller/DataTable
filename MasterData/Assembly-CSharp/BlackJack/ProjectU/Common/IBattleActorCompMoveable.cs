using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompMoveable : IBattleActorComp, ICommonActorComp, IBattleActorMoveable
{
	List<BattleGridInfo4Move> _0024SqC(Grid2D? p1 = null);

	List<BattleGridInfo4Move> _0024tqC();

	IEnumerable<BattleGrid> _0024TqC(Grid2D? p1 = null);

	IEnumerable<BattleGrid> _0024uqC(Grid2D? p1 = null);

	IEnumerable<KeyValuePair<BattleGrid, int>> _0024UqC(Grid2D? p1 = null);

	IEnumerable<KeyValuePair<BattleGrid, int>> _0024vqC(Grid2D? p1 = null);

	IEnumerable<BattleGrid> _0024VqC(Grid2D p1, Grid2D p2);

	IEnumerable<BattleGrid> _0024wqC(Grid2D p1, Grid2D p2, out int p3);

	List<BattleGrid> _0024WqC(Grid2D p1, Grid2D p2, out int p3);

	void _0024XqC(int? p1 = null, bool p2 = false);

	void _0024xqC(Grid2D p1);

	bool _0024yqC(Grid2D p1, bool p2, List<BattleGrid> p3 = null, int p4 = 0, int? p5 = null, bool p6 = false);

	bool _0024YqC(Grid2D p1, bool p2, out List<BattleGrid> p3);

	void _0024zqC(IEnumerable<GridPosition> p1, IList<ActionProcess> p2, int p3, bool p4 = false);

	void _0024ZqC(GridPosition p1, IList<ActionProcess> p2, int p3, bool p4 = false);

	void _0024aQC(GridPosition p1, IList<ActionProcess> p2, int p3, bool p4 = false);

	void _0024AQC();

	int _0024cQC();

	void _0024CQC();

	void _0024bQC();

	void _0024BQC();
}
