namespace VGame.Model
{
	public struct CultivationLiveGuestCharacterChangeInfo : ICultivationTeamPropertyChangeInfo
	{
		public cfg.ip_character.IPCharacterEnum PrevCharacter;

		public cfg.ip_character.IPCharacterEnum NextCharacter;
	}
}
