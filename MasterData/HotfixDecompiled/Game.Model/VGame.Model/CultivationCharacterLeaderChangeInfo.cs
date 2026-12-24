namespace VGame.Model
{
	public struct CultivationCharacterLeaderChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public bool PrevLeaderFlag;

		public bool NextLeaderFlag;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
