using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerTianDiZhanJi : IGamePlayerTianDiZhanJiBase
{
	int _0024NdD();

	void _0024odD(int _1, int _1, IEnumerable<int> _1);

	void _0024OdD(bool _1, TianDiZhanJiChallengeLevelInfo _1, BattleResultStatInfo _1);

	void _0024pdD(int _1);

	int _0024PdD(TianDiZhanJiChallengeLevelInfo _1);
}
