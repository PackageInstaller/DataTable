using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompSelectBuf : IBattleSelectBuf, IBattleCompBase
{
	void _0024QHd(int p1);

	void _0024rHd(int p1, bool p2, List<int> p3 = null);

	bool _0024RHd(ExploreLevelUpEvent p1);

	void _0024sHd(List<int> p1, int p2);
}
