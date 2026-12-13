using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompMoveable : IBattleActorComp, ICommonActorComp, IBattleActorMoveable
{
	List<BattleGridInfo4Move> _0024upC(Grid2D? _1 = null);

	List<BattleGridInfo4Move> _0024UpC();

	IEnumerable<BattleGrid> _0024vpC(Grid2D? _1 = null);

	IEnumerable<BattleGrid> _0024VpC(Grid2D? _1 = null);

	IEnumerable<KeyValuePair<BattleGrid, int>> _0024wpC(Grid2D? _1 = null);

	IEnumerable<KeyValuePair<BattleGrid, int>> _0024WpC(Grid2D? _1 = null);

	IEnumerable<BattleGrid> _0024xpC(Grid2D _1, Grid2D _1);

	IEnumerable<BattleGrid> _0024XpC(Grid2D _1, Grid2D _1, out int _1);

	List<BattleGrid> _0024ypC(Grid2D _1, Grid2D _1, out int _1);

	void _0024zpC(int? _1 = null, bool _1 = false);

	void _0024YpC(Grid2D _1);

	bool _0024ZpC(Grid2D _1, bool _1, List<BattleGrid> _1 = null, int _1 = 0, int? _1 = null, bool _1 = false);

	bool _0024aPC(Grid2D _1, bool _1, out List<BattleGrid> _1);

	void _0024APC(IEnumerable<GridPosition> _1, IList<ActionProcess> _1, int _1, bool _1 = false);

	void _0024bPC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false);

	void _0024BPC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false);

	void _0024cPC();

	int _0024DPC();

	void _0024ePC();

	void _0024CPC();

	void _0024dPC();
}
