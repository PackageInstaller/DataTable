namespace VGame.Model
{
	public struct CultivationCharacterStatusChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public List<CultivationCharacterStatusData> AddedStatuses;

		public List<CultivationCharacterStatusData> RemovedStatuses;

		public List<CultivationCharacterStatusData> UpdatedStatuses;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
