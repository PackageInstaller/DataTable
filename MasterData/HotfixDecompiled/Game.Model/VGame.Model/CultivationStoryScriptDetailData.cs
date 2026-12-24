namespace VGame.Model
{
	public class CultivationStoryScriptDetailData : ICultivationScriptDetailData
	{
		public int ScriptID { get; set; }

		public cfg.Cultivation.EScriptType ScriptType { get; set; }

		public EnumCultivateScriptStatus ScriptStatus { get; set; }

		public int ShowOrder { get; set; }

		public int UnlockTaskId { get; set; }

		public int StartCount { get; set; }

		public List<int> DropRewardTypes { get; set; }

		public List<CultivationScriptSchedulePreviewData> SchedulePreviews { get; set; }

		public List<CultivationScriptAchievementPreviewData> AchievementPreviews { get; set; }

		public List<CultivationScriptBoardPreviewData> BoardPreviews { get; set; }

		public List<CultivationScriptChessPreviewData> ChessPreviews { get; set; }

		public CultivationInquiryInfo InquiryInfo { get; set; }

		public List<CultivationStoryScriptRewardData> Rewards { get; set; }

		public CCultivationCycleStoryInitInfo CycleStoryInitInfo { get; set; }

		public List<Item_AssistCardData> InitAssistCards { get; set; }
	}
}
