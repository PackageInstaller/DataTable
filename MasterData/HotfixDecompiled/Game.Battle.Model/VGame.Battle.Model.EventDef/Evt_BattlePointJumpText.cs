namespace VGame.Battle.Model.EventDef
{
	public struct Evt_BattlePointJumpText
	{
		public JumpTextType jumpTextType;

		public int EventID;

		public Unit Unit;

		public int UnitId;

		public TeamEntity Team;

		public int TeamId;

		public List<cfg.battle_point_event.EBPTag> Tags;

		public cfg.skill.EAttackResult AttackResult;

		public FP HpDamage;

		public FP GuardDamage;
	}
}
