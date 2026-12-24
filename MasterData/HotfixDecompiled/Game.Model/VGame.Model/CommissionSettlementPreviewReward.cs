namespace VGame.Model
{
	public class CommissionSettlementPreviewReward
	{
		public int ScriptId { get; set; }

		public int Difficulty { get; set; }

		public int AssistExp { get; set; }

		public int RewardGrade { get; set; }

		public int RewardPoint { get; set; }

		public int MaxChessNum { get; set; }

		public List<CultivationInheritChessData> ChessAwards { get; set; } = new List<CultivationInheritChessData>();
	}
}
