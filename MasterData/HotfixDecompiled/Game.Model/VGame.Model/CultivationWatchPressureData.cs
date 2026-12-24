namespace VGame.Model
{
	public class CultivationWatchPressureData : ICultivationWatchItemData
	{
		public cfg.ip_character.IPCharacterEnum IP;

		public int StoryCharacterID;

		public int Pressure;

		public bool Increase;

		public ECultivationWatchItemType Type => (ECultivationWatchItemType)(4);

		public bool GreatSuccess { get; set; }
	}
}
