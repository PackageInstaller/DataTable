using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompSelectBuf : IBattleSelectBuf, IBattleCompBase
{
	void _0024OGd(int _1);

	void _0024pGd(int _1, bool _1, List<int> _1 = null);

	bool _0024PGd(ExploreLevelUpEvent _1);

	void _0024qGd(List<int> _1, int _1);
}
