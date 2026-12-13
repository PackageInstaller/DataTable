using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorManualActionCtx : IBattleActorCompOpCtx
{
	bool _0024TfC();

	bool _0024ufC();

	bool _0024UfC();

	bool _0024vfC(Grid2D _1);

	bool _0024VfC(int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false);

	bool _0024wfC(Grid2D _1, bool _1, out int _1);

	bool _0024WfC(int _1, Grid2D _1, Grid2D _1, out int _1);

	IEnumerable<BattleGrid> _0024mMC(Grid2D _1);

	bool _0024XfC(Grid2D _1, out int _1);
}
