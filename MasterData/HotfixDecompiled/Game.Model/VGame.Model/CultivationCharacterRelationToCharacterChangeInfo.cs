namespace VGame.Model
{
	public struct CultivationCharacterRelationToCharacterChangeInfo : ICultivationCharacterPropertyChangeInfo
	{
		public cfg.ip_character.IPCharacterEnum DstCharacterIP;

		public int PrevRelation;

		public int NextRelation;

		public cfg.Cultivation.ERelationGradeType PrevGrade;

		public cfg.Cultivation.ERelationGradeType NextGrade;

		public cfg.ip_character.IPCharacterEnum CharacterIP { get; set; }

		public int StoryCharacterID { get; set; }

		public int Position { get; set; }
	}
}
