using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerArena : IGamePlayerArenaBase
{
	List<ArenaTopRankUserSummary> ArenaTopRankPlayers { get; }

	void _0024fud(ArenaBattleInfo p1, bool p2);

	void _0024gud(ulong p1, bool p2, ArenaBattleInfo p3);

	void _0024hud(int p1, bool p2, BattleRecord p3);

	void _0024iud(List<ArenaBattleReportInfo> p1, int p2);

	void _0024Fud(ArenaBattleInfo p1);

	void _0024Hud(List<ArenaPlayerSimpleInfo> p1, long p2);

	int _0024Gud(ulong p1);

	ArenaBattleReportInfo _0024Iud(ulong p1);

	void _0024jud(ArenaPlayerInfo p1);

	void _0024Jud(bool p1);

	int _0024kud();

	int _0024Kud();

	int _0024lud();

	int _0024Lud();

	int _0024mud();

	void _0024Mud(int p1, bool p2, int p3, int p4, int p5, List<int> p6, ArenaSeasonHistoryInfo p7);
}
