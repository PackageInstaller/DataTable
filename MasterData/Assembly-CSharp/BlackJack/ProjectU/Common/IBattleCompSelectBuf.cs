using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompSelectBuf : IBattleSelectBuf, IBattleCompBase
{
	void _0024Mcd(int _1);

	void _0024ncd(int _1, bool _1, List<int> _1 = null);

	bool _0024Ncd(ExploreLevelUpEvent _1);

	void _0024ocd(List<int> _1, int _1);
}
