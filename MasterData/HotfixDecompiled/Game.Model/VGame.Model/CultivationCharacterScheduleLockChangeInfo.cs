namespace VGame.Model
{
	public struct CultivationCharacterScheduleLockChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public Dictionary<(cfg.Cultivation.ECharacterScheduleType, int), CultivationCharacterScheduleLockData> NextScheduleLocks;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
