namespace VGame.Battle.Model.EventDef
{
	public struct Evt_AppendDamage
	{
		public Unit Atker;

		public int AtkerId;

		public Unit Defer;

		public int DeferId;

		public FP Damage;

		public FP HpDamage;

		public cfg.skill.EAttackResult Result;

		public EDamageSource Source;

		public bool IsExecute;
	}
}
