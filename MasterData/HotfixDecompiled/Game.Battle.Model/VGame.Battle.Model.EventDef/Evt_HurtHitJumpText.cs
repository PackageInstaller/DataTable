namespace VGame.Battle.Model.EventDef
{
	public struct Evt_HurtHitJumpText
	{
		public JumpTextType jumpTextType;

		public int AttackerId;

		public int DefenderId;

		public int RootAttackerId;

		public cfg.skill.EAttackResult AttackResult;

		public BattleHitJumpText JumpText;
	}
}
