namespace BlackJack.ProjectU.Common;

public sealed class TaiWuXiShuaiBattleReplayMatchResult
{
	public int MatchIndex;

	public long SelfRuntimeId;

	public long EnemyRuntimeId;

	public long SelfCricketUid;

	public int EnemyCricketIndex;

	public bool IsSelfWin;

	public TaiWuXiShuaiBattleEndReason EndReason;

	public TaiWuXiShuaiBattleCricketState SelfFinalState;

	public TaiWuXiShuaiBattleCricketState EnemyFinalState;

	public int LogStartIndex;

	public int LogCount;
}
