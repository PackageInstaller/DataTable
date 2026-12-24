namespace VGame.Model
{
	public struct Evt_PlayDormitoryDomainStory
	{
		public cfg.ip_character.IPCharacterEnum CharacterIP;

		public string LoadingPanelName;

		public Func<ETTask> PrepareTask;
	}
}
