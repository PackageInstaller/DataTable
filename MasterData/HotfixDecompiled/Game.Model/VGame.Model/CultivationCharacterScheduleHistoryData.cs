namespace VGame.Model
{
	public class CultivationCharacterScheduleHistoryData
	{
		public cfg.ip_character.IPCharacterEnum CharacterIP;

		public int StoryCharacterID;

		public List<CultivationCharacterArrangeHistoryData> ArrangeHistories;

		public bool IsLiveHost;
	}
}
