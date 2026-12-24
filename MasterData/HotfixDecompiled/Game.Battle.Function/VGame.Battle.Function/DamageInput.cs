namespace VGame.Battle.Function
{
	public struct DamageInput
	{
		public Unit Attacker;

		public Unit Defender;

		public FP GuardDamage;

		public FP HpDamage;

		public EAttackResult Result;

		public EDamageSource Source;
	}
}
