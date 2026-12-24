namespace VGame.Battle.Model
{
	public readonly struct BattleThreadEligibilityReport(BattleThreadBlockReason reasons, string detail)
	{
		public BattleThreadBlockReason Reasons { get; } = reasons;

		public string Detail { get; } = detail;

		public unsafe bool Eligible => ((BattleThreadEligibilityReport*)((nint)Unsafe.AsPointer(ref this)))->Reasons == (BattleThreadBlockReason)(0);
	}
}
