using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorCompMoveable : IBattleActorComp, ICommonActorComp, IBattleActorMoveable
{
	List<BattleGridInfo4Move> _0024XKC(Grid2D? _1 = null);

	List<BattleGridInfo4Move> _0024yKC();

	IEnumerable<BattleGrid> _0024YKC(Grid2D? _1 = null);

	IEnumerable<BattleGrid> _0024zKC(Grid2D? _1 = null);

	IEnumerable<KeyValuePair<BattleGrid, int>> _0024ZKC(Grid2D? _1 = null);

	IEnumerable<KeyValuePair<BattleGrid, int>> _0024alC(Grid2D? _1 = null);

	IEnumerable<BattleGrid> _0024AlC(Grid2D _1, Grid2D _1);

	IEnumerable<BattleGrid> _0024blC(Grid2D _1, Grid2D _1, out int _1);

	List<BattleGrid> _0024BlC(Grid2D _1, Grid2D _1, out int _1);

	void _0024ClC(int? _1 = null, bool _1 = false);

	void _0024clC(Grid2D _1);

	bool _0024dlC(Grid2D _1, bool _1, List<BattleGrid> _1 = null, int _1 = 0, int? _1 = null, bool _1 = false);

	bool _0024DlC(Grid2D _1, bool _1, out List<BattleGrid> _1);

	void _0024elC(IEnumerable<GridPosition> _1, IList<ActionProcess> _1, int _1, bool _1 = false);

	void _0024ElC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false);

	void _0024flC(GridPosition _1, IList<ActionProcess> _1, int _1, bool _1 = false);

	void _0024FlC();

	int _0024hlC();

	void _0024HlC();

	void _0024glC();

	void _0024GlC();
}
