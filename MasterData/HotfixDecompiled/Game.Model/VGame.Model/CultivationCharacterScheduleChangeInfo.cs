namespace VGame.Model
{
	public struct CultivationCharacterScheduleChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public cfg.Cultivation.ECharacterScheduleType ScheduleType;

		public int PrevScheduleSubType;

		public int NextScheduleSubType;

		public int PrevScheduleID;

		public int NextScheduleID;

		public bool PrevLiveHostFlag;

		public bool NextLiveHostFlag;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
