namespace VGame.Model
{
	public struct CultivationCharacterSpecialityChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public Dictionary<int, int> PrevSpecialities;

		public Dictionary<int, int> NextSpecialities;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
