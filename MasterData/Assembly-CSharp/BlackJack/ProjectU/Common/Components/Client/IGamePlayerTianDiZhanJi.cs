using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerTianDiZhanJi : IGamePlayerTianDiZhanJiBase
{
	int _0024DYd();

	void _0024eYd(int _1, int _1, IEnumerable<int> _1);

	void _0024EYd(bool _1, TianDiZhanJiChallengeLevelInfo _1, BattleResultStatInfo _1);

	void _0024fYd(int _1);

	int _0024FYd(TianDiZhanJiChallengeLevelInfo _1);
}
