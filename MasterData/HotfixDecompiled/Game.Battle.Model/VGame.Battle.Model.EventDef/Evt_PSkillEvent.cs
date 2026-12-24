namespace VGame.Battle.Model.EventDef
{
	public struct Evt_PSkillEvent : IPassiveEventArg, IScriptEventArg
	{
		public EPSkillSlotType slotType;

		public Entity owner;

		public int skillID;

		public int level;

		public cfg.passive.EPSkillEvent pSkillEvent;
	}
}
