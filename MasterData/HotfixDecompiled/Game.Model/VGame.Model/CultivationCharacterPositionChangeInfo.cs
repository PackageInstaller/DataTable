namespace VGame.Model
{
	public struct CultivationCharacterPositionChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public int PrevPosition;

		public int NextPosition;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
