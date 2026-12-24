namespace VGame.Battle.Model
{
	public struct PassiveSkillInfo
	{
		public cfg.passive.EAgainstTag tacticType;

		public int skillID;

		public int level;

		public int SourceID;

		public cfg.Board.ERarityType rarity;

		public EPSkillSourceType sourceType;
	}
}
