namespace VGame.Model
{
	public struct CultivationCharacterPressureChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public int PrevPressure;

		public int NextPressure;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
