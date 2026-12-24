namespace VGame.Model
{
	public struct CultivationCharacterAttributeChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public Dictionary<int, int> PrevAttributes;

		public Dictionary<int, int> NextAttributes;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
