using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorManualActionCtx : IBattleActorCompOpCtx
{
	bool _0024NKC();

	bool _0024oKC();

	bool _0024OKC();

	bool _0024pKC(Grid2D p1);

	bool _0024PKC(int p1, Grid2D p2, Grid2D p3, Grid2D p4, out int p5, List<int> p6 = null, bool p7 = false);

	bool _0024qKC(Grid2D p1, bool p2, out int p3);

	bool _0024QKC(int p1, Grid2D p2, Grid2D p3, out int p4);

	IEnumerable<BattleGrid> _0024hsC(Grid2D p1);

	bool _0024RKC(Grid2D p1, out int p2);
}
