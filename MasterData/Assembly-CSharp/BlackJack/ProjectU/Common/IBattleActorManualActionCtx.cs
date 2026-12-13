using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorManualActionCtx : IBattleActorCompOpCtx
{
	bool _0024qJC();

	bool _0024QJC();

	bool _0024rJC();

	bool _0024RJC(Grid2D _1);

	bool _0024sJC(int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false);

	bool _0024SJC(Grid2D _1, bool _1, out int _1);

	bool _0024tJC(int _1, Grid2D _1, Grid2D _1, out int _1);

	IEnumerable<BattleGrid> _0024IrC(Grid2D _1);

	bool _0024uJC(Grid2D _1, out int _1);
}
