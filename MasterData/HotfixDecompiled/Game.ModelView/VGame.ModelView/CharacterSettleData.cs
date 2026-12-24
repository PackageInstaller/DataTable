namespace VGame.ModelView
{
	[Serializable]
	public class CharacterSettleData
	{
		public IPCharacterEnum ipID;

		public int outputDamage;

		public int explosivePointCount;

		public int takeDamage;

		public int TotalTreatment;

		public int killCount;

		public long score;

		public bool isMvp;

		public List<SkillCountInfo> SkillInfos;

		public List<BuffTokenCountInfo> BuffInfos;

		public int vTypeID;

		public int styleID;

		public int isOnStage;

		public int teamIndex;
	}
}
