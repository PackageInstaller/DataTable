namespace VGame.ModelView
{
	[Serializable]
	public class CharacterSkillCountInfo
	{
		public CharacterInfo CharacterInfo = new CharacterInfo();

		public List<SkillCountInfo> SkillCountInfos = new List<SkillCountInfo>();

		public List<BuffTokenCountInfo> BuffTokenCountInfos = new List<BuffTokenCountInfo>();
	}
}
