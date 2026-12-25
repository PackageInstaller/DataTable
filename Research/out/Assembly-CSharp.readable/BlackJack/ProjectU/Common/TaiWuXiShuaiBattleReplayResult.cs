using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public sealed class TaiWuXiShuaiBattleReplayResult
{
	public int RandomSeed;

	public List<TaiWuXiShuaiBattleCricketSnapshot> SelfCrickets;

	public List<TaiWuXiShuaiBattleCricketSnapshot> EnemyCrickets;

	public List<TaiWuXiShuaiBattleReplayMatchResult> MatchResults;

	public List<TaiWuXiShuaiBattleLogInfo> Logs;

	public TaiWuXiShuaiBattleReplayResult()
	{
		SelfCrickets = new List<TaiWuXiShuaiBattleCricketSnapshot>();
		EnemyCrickets = new List<TaiWuXiShuaiBattleCricketSnapshot>();
		MatchResults = new List<TaiWuXiShuaiBattleReplayMatchResult>();
		Logs = new List<TaiWuXiShuaiBattleLogInfo>();
	}
}
