namespace VGame.Battle.Model
{
	public class PerformTrigger
	{
		public int regID;

		public int turnNum;

		public int teamID;

		public int unitID;

		public PassiveSkillInstance PSkill;

		public PassiveSkillInstance OverridePSkill;

		public bool bSkipSkillUseCount;

		public cfg.Perform.EPerformType value;

		public CPerformActionPriority conf;

		public bool bContinue;

		public bool bRoundFirstAgainst;

		public bool bAgainst;

		public bool bIgnoreConditions;
	}
}
