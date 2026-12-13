using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerArena : IGamePlayerArenaBase
{
	List<ArenaTopRankUserSummary> ArenaTopRankPlayers { get; }

	void _0024dtd(ArenaBattleInfo _1, bool _1);

	void _0024etd(ulong _1, bool _1, ArenaBattleInfo _1);

	void _0024ftd(int _1, bool _1, BattleRecord _1);

	void _0024gtd(List<ArenaBattleReportInfo> _1, int _1);

	void _0024Dtd(ArenaBattleInfo _1);

	void _0024Ftd(List<ArenaPlayerSimpleInfo> _1, long _1);

	int _0024Etd(ulong _1);

	ArenaBattleReportInfo _0024Gtd(ulong _1);

	void _0024htd(ArenaPlayerInfo _1);

	void _0024Htd(bool _1);

	int _0024itd();

	int _0024Itd();

	int _0024jtd();

	int _0024Jtd();

	int _0024ktd();

	void _0024Ktd(int _1, bool _1, int _1, int _1, int _1, List<int> _1, ArenaSeasonHistoryInfo _1);
}
