namespace VGame.Battle.Function
{
	public readonly struct CombatRoundTableResult
	{
		public readonly FP EffectiveFocusValue;

		public readonly FP EffectiveCrushValue;

		public readonly FP EffectiveDodgeValue;

		public readonly FP EffectiveBlockValue;

		public readonly FP FocusProbability;

		public readonly FP CrushProbability;

		public readonly FP DodgeProbability;

		public readonly FP BlockProbability;

		public FP AttackProbability => (FocusProbability) + (CrushProbability);

		public FP DefenseProbability => (DodgeProbability) + (BlockProbability);

		public unsafe FP SpecialProbability => (((CombatRoundTableResult*)((nint)Unsafe.AsPointer(ref this)))->AttackProbability) + (((CombatRoundTableResult*)((nint)Unsafe.AsPointer(ref this)))->DefenseProbability);

		public unsafe FP HitProbability => (FP.One) - (((CombatRoundTableResult*)((nint)Unsafe.AsPointer(ref this)))->SpecialProbability);

		public CombatRoundTableResult(FP effectiveFocusValue, FP effectiveCrushValue, FP effectiveDodgeValue, FP effectiveBlockValue, FP focusProbability, FP crushProbability, FP dodgeProbability, FP blockProbability)
		{
			EffectiveFocusValue = effectiveFocusValue;
			EffectiveCrushValue = effectiveCrushValue;
			EffectiveDodgeValue = effectiveDodgeValue;
			EffectiveBlockValue = effectiveBlockValue;
			FocusProbability = focusProbability;
			CrushProbability = crushProbability;
			DodgeProbability = dodgeProbability;
			BlockProbability = blockProbability;
		}
	}
}
