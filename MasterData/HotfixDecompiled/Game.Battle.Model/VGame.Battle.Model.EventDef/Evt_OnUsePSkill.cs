namespace VGame.Battle.Model.EventDef
{
	public struct Evt_OnUsePSkill
	{
		public Entity owner;

		public int OwnerId;

		public int OwnerTeamId;

		public PassiveSkillInstance pskill;

		public int PskillId;
	}
}
