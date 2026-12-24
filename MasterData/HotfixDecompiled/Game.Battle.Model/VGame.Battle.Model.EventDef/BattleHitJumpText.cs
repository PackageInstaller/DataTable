namespace VGame.Battle.Model.EventDef
{
	public struct BattleHitJumpText
	{
		public int AttackSessionId;

		public FP HpDamage;

		public FP GuardDamage;

		public DamageJumpTextInfo DurationInfo;

		public FP ModificationIndicator;

		public BattleModSources ModSources;
	}
}
