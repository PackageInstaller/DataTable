namespace BlackJack.ProjectU.Common;

public sealed class TaiWuXiShuaiBattleCalcResult
{
	public TaiWuXiShuaiBattleReplayResult ReplayResult;

	public TaiWuXiShuaiBattleSettlementResult SettlementResult;

	public TaiWuXiShuaiBattleCalcResult()
	{
		ReplayResult = new TaiWuXiShuaiBattleReplayResult();
		SettlementResult = new TaiWuXiShuaiBattleSettlementResult();
	}
}
