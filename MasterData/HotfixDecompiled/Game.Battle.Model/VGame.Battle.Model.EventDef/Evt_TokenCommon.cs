namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TokenCommon
	{
		public Unit Owner;

		public int OwnerId;

		public cfg.token.ETokenType Type;

		public int Num;

		public PassiveSkillInstance pSkill;

		public int PSkillId;

		public int TokenState;
	}
}
