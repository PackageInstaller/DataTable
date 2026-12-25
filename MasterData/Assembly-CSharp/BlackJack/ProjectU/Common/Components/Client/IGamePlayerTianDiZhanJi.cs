using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerTianDiZhanJi : IGamePlayerTianDiZhanJiBase
{
	int _0024PeD();

	void _0024qeD(int p1, int p2, IEnumerable<int> p3);

	void _0024QeD(bool p1, TianDiZhanJiChallengeLevelInfo p2, BattleResultStatInfo p3);

	void _0024reD(int p1);

	int _0024ReD(TianDiZhanJiChallengeLevelInfo p1);
}
