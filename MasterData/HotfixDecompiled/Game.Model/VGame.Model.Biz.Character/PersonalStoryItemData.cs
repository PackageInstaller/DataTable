namespace VGame.Model.Biz.Character
{
	public class PersonalStoryItemData
	{
		public int StoryId;

		public EnumVtuberPersonalStoryType Status;

		public List<PersonalStoryTaskItemData> TaskItemList;
	}
}
