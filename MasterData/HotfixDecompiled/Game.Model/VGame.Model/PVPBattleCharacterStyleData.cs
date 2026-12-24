namespace VGame.Model
{
	public class PVPBattleCharacterStyleData
	{
		public int StyleID { get; set; }

		public bool Unlocked { get; set; }

		public int Level { get; set; }

		public List<PVPBattleCharacterStyleSkillData> Skills { get; set; }

		public List<int> SkillIds { get; set; }

		public List<PVPStyleExtraNumeric> ExtraNumericList { get; set; }

		public int Status { get; set; }
	}
}
