namespace VGame.Model
{
	public class CultivationUnitStoryData
	{
		public int StoryID;

		public bool Completed;

		public bool SkipTwo;

		public List<int> RandomChoiceList;

		public List<int> SelectedDynamicChoice;

		public List<int> CmdList;

		public int DiaryID;

		public int EndType;
	}
}
