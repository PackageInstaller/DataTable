namespace VGame.Model
{
	public struct CultivationCharacterFormChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public cfg.Cultivation.EFormInTeam PrevForm;

		public cfg.Cultivation.EFormInTeam NextForm;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
