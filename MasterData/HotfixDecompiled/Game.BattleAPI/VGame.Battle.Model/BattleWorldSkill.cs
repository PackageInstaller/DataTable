namespace VGame.Battle.Model
{
	public struct BattleWorldSkill
	{
		public int SkillId;

		public int Level;

		public int SourceId;

		public EPSkillSourceType SourceType;

		public int CurCharge;

		public int CostCharge;

		public bool AttrInsufficient;

		public int UseCount;

		public ERarityType Rarity;
	}
}
