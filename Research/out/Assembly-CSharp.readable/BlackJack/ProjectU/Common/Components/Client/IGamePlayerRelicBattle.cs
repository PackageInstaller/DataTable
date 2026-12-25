using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRelicBattle : IGamePlayerRelicBattleBase
{
	void _0024fAD(int p1, int p2);

	void _0024FAD(int p1, int p2, List<int> p3, List<BagItem> p4, BattleRecord p5, BattleResultStatInfo p6);

	void _0024gAD(int p1, int p2);

	IEnumerable<RelicBattleEntryInfo> _0024GAD();

	IEnumerable<int> _0024hAD();

	int _0024HAD();

	int _0024iAD();

	int _0024IAD();
}
