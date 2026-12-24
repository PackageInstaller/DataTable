namespace VGame.Model
{
	public class CultivationCycleScriptDetailData : ICultivationScriptDetailData
	{
		public int ScriptID { get; set; }

		public cfg.Cultivation.EScriptType ScriptType { get; set; }

		public EnumCultivateScriptStatus ScriptStatus { get; set; }

		public int ShowOrder { get; set; }

		public int UnlockTaskId { get; set; }

		public int StartCount { get; set; }

		public MemoryCardBriefData MemoryCard { get; set; }

		public int PassMaxDifficulty { get; set; }

		public List<int> DropRewardTypes { get; set; }

		public List<CultivationScriptSchedulePreviewData> SchedulePreviews { get; set; }

		public List<CultivationScriptAchievementPreviewData> AchievementPreviews { get; set; }

		public List<CultivationScriptBoardPreviewData> BoardPreviews { get; set; }

		public List<CultivationScriptChessPreviewData> ChessPreviews { get; set; }

		public CultivationInquiryInfo InquiryInfo { get; set; }

		public CultivationCommissionData Commission { get; set; }
	}
}
