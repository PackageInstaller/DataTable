namespace VGame.YIUI.CultivationSurvey
{
	public class CultivationSurveyItemData
	{
		public int ID;

		public int InquiryStoryID;

		public string Name;

		public EnumCultivateInquiryStoryStatus Status;

		public List<Cfg.Cultivation.InquiryRewardBase> Rewards;

		public int PreSurveyComplete;

		public List<SectionItemData> Sections;

		public string Condition = "达成xx个目标任务";

		public int CompletePrepositionStory;
	}
}
