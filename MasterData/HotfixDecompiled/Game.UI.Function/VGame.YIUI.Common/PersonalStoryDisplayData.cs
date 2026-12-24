namespace VGame.YIUI.Common
{
	public class PersonalStoryDisplayData
	{
		public int StoryId;

		public int ConfigTaskId;

		public int PlotTaskId;

		public cfg.ip_character.IPCharacterEnum IP;

		public EnumVtuberPersonalStoryType Status;

		public string StoryTitle;

		public string Icon;

		public string LockedTitle;

		public string LockedText;

		public string StoryDes;

		public int ArchiveStoryId;

		public int BranchId = -1;

		public List<PersonalStoryTaskItemData> ServerTaskItems;
	}
}
