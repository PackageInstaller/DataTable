namespace VGame.Battle.Model.EventDef
{
	public struct Evt_OnTokenModify
	{
		public Unit Owner;

		public cfg.token.ETokenType Type;

		public int Num;

		public PassiveSkillInstance pSkill;
	}
}
