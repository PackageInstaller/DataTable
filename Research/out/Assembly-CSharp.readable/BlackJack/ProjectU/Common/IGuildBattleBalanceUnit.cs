using System;

namespace BlackJack.ProjectU.Common;

public interface IGuildBattleBalanceUnit
{
	ulong GuildId { get; }

	int Score { get; }

	int Distance { get; }

	DateTime LastScoreUpdateTime { get; }

	DateTime ReachDestinationTime { get; }

	int SeasonTotalScore { get; }
}
