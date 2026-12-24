namespace VGame.Model
{
	public struct CultivationCharacterRelationToPlayerChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public int PrevRelation;

		public int NextRelation;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
