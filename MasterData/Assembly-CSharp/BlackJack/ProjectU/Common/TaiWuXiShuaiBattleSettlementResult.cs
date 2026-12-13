using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public sealed class TaiWuXiShuaiBattleSettlementResult
{
	public bool IsWin;

	public int SelfWinCount;

	public int EnemyWinCount;

	public int CompletedMatchCount;

	public List<TaiWuXiShuaiBattleSettlementMatchInfo> MatchInfos;

	public TaiWuXiShuaiBattleSettlementResult()
	{
		MatchInfos = new List<TaiWuXiShuaiBattleSettlementMatchInfo>();
	}
}
