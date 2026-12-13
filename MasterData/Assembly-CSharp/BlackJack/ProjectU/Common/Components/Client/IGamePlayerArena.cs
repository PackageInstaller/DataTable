using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerArena : IGamePlayerArenaBase
{
	List<ArenaTopRankUserSummary> ArenaTopRankPlayers { get; }

	void _0024zod(ArenaBattleInfo _1, bool _1);

	void _0024aOd(ulong _1, bool _1, ArenaBattleInfo _1);

	void _0024bOd(int _1, bool _1, BattleRecord _1);

	void _0024cOd(List<ArenaBattleReportInfo> _1, int _1);

	void _0024Zod(ArenaBattleInfo _1);

	void _0024BOd(List<ArenaPlayerSimpleInfo> _1, long _1);

	int _0024AOd(ulong _1);

	ArenaBattleReportInfo _0024COd(ulong _1);

	void _0024dOd(ArenaPlayerInfo _1);

	void _0024DOd(bool _1);

	int _0024eOd();

	int _0024EOd();

	int _0024fOd();

	int _0024FOd();

	int _0024gOd();

	void _0024GOd(int _1, bool _1, int _1, int _1, int _1, List<int> _1, ArenaSeasonHistoryInfo _1);
}
