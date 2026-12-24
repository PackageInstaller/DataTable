namespace VGame.Battle.Function
{
	public readonly struct CombatFirstRollProbabilities
	{
		public readonly FP AttackProbability;

		public readonly FP DefenseProbability;

		public readonly FP HitProbability;

		public FP SpecialProbability => (AttackProbability) + (DefenseProbability);

		public CombatFirstRollProbabilities(FP attackProbability, FP defenseProbability, FP hitProbability)
		{
			AttackProbability = attackProbability;
			DefenseProbability = defenseProbability;
			HitProbability = hitProbability;
		}
	}
}
