namespace VGame.Battle.Function
{
	public readonly struct CombatGroupProbabilities
	{
		public readonly FP FirstProbability;

		public readonly FP SecondProbability;

		public FP TotalProbability => (FirstProbability) + (SecondProbability);

		public CombatGroupProbabilities(FP firstProbability, FP secondProbability)
		{
			FirstProbability = firstProbability;
			SecondProbability = secondProbability;
		}
	}
}
