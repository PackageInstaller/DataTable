namespace VGame.Model
{
	public class CultivationScheduleHistoryData
	{
		public List<CultivationCharacterScheduleHistoryData> CharacterScheduleHistories;

		public cfg.ip_character.IPCharacterEnum ScheduleWatchingCharacter;

		public cfg.ip_character.IPCharacterEnum NightHealingCharacter;

		public List<CultivationCharacterMatchHistoryData> CharacterMatchHistories;

		public int DungeonID;

		public EnumFightResult MatchResult;

		public int ScoreDelta;
	}
}
