namespace VGame.Model
{
	public interface ICultivationCharacterPropertyChangeInfo
	{
		cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		int StoryCharacterID { get; set; }

		int Position { get; set; }
	}
}
