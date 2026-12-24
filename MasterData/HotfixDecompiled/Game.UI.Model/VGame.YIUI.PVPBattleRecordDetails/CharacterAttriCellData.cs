namespace VGame.YIUI.PVPBattleRecordDetails
{
	public class CharacterAttriCellData
	{
		public RecordHeadData Head;

		public RecordTokenData Token;

		public List<SkillRecordData> ActiveSkills = new List<SkillRecordData>();

		public List<SkillRecordData> PassiveSkills = new List<SkillRecordData>();

		public List<AttrRecordData> CharacterAttrs = new List<AttrRecordData>();

		public List<AttrRecordData> BonusAttrs = new List<AttrRecordData>();
	}
}
