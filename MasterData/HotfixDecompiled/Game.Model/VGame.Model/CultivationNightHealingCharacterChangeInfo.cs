namespace VGame.Model
{
	public struct CultivationNightHealingCharacterChangeInfo : ICultivationTeamPropertyChangeInfo
	{
		public cfg.ip_character.IPCharacterEnum PrevCharacter;

		public cfg.ip_character.IPCharacterEnum NextCharacter;
	}
}
