namespace VGame.Model
{
	public struct CultivationScheduleWatchCharacterChangeInfo : ICultivationTeamPropertyChangeInfo
	{
		public cfg.ip_character.IPCharacterEnum PrevCharacter;

		public cfg.ip_character.IPCharacterEnum NextCharacter;
	}
}
