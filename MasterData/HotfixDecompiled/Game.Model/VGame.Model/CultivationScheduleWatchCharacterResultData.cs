namespace VGame.Model
{
	public class CultivationScheduleWatchCharacterResultData
	{
		public cfg.ip_character.IPCharacterEnum CharacterIP;

		public int OriginPressure;

		public Dictionary<int, int> OriginAttributes;

		public List<CultivationScheduleWatchCharacterStepResultData> StepResults;
	}
}
