namespace VGame.Battle.Function
{
	public readonly struct CombatRoundTableSettings
	{
		private const int PermyriadUnit = 10000;

		public readonly FP ProbabilityK;

		public readonly FP SpecialProbabilityCap;

		public readonly FP MinimumEffectiveValueRate;

		public readonly FP AdvantageWeightRate;

		public readonly FP CounterGrowthThreshold;

		public readonly FP SuppressionSoftnessRate;

		public readonly FP SpecialDebtStrengthRate;

		public CombatRoundTableSettings(int probabilityK, int specialProbabilityCapPermyriad, int minimumEffectiveValuePermyriad, int advantageWeightPermyriad, int counterGrowthThreshold, int suppressionSoftnessPermyriad, int specialDebtStrengthPermyriad)
		{
			int num = 1;
			ref CombatRoundTableSettings reference9 = default;
			FP probabilityK2 = default;
			ref CombatRoundTableSettings reference5 = default;
			ref CombatRoundTableSettings reference3 = default;
			ref CombatRoundTableSettings reference7 = default;
			ref CombatRoundTableSettings reference8 = default;
			FP counterGrowthThreshold2 = default;
			ref CombatRoundTableSettings reference = default;
			FP suppressionSoftnessRate = default;
			while (true)
			{
				ref CombatRoundTableSettings reference2;
				FP fP;
				ref CombatRoundTableSettings reference4;
				FP fP2;
				ref CombatRoundTableSettings reference6;
				FP fP3;
				switch (num)
				{
				case 9:
					reference9.ProbabilityK = probabilityK2;
					SpecialProbabilityCap = CombatRoundTableSettings.PermyriadToProbability((specialProbabilityCapPermyriad));
					MinimumEffectiveValueRate = CombatRoundTableSettings.PermyriadToProbability((minimumEffectiveValuePermyriad));
					AdvantageWeightRate = CombatRoundTableSettings.PermyriadToNonNegativeRate((advantageWeightPermyriad));
					if (counterGrowthThreshold <= 0)
					{
						reference5 = ref this;
						num = 3;
					}
					else
					{
						reference5 = ref this;
						num = 0;
					}
					break;
				default:
					if (probabilityK <= 0)
					{
						reference3 = ref this;
						num = 8;
					}
					else
					{
						reference3 = ref this;
						num = 7;
					}
					break;
				case 7:
					reference2 = ref reference3;
					fP = (probabilityK);
					goto IL_0126;
				case 0:
					reference4 = ref reference5;
					fP2 = (counterGrowthThreshold);
					goto IL_014d;
				case 2:
					reference6 = ref reference7;
					fP3 = FP.One;
					goto IL_0176;
				case 4:
					reference8.CounterGrowthThreshold = counterGrowthThreshold2;
					if (suppressionSoftnessPermyriad <= 0)
					{
						reference7 = ref this;
						num = 2;
					}
					else
					{
						reference7 = ref this;
						num = 6;
					}
					break;
				case 6:
					reference6 = ref reference7;
					fP3 = CombatRoundTableSettings.PermyriadToProbability((suppressionSoftnessPermyriad));
					goto IL_0176;
				case 3:
					reference4 = ref reference5;
					fP2 = FP.One;
					goto IL_014d;
				case 8:
					reference2 = ref reference3;
					fP = FP.One;
					goto IL_0126;
				case 5:
					{
						reference.SuppressionSoftnessRate = suppressionSoftnessRate;
						SpecialDebtStrengthRate = CombatRoundTableSettings.PermyriadToProbability((specialDebtStrengthPermyriad));
						return;
					}
					IL_0176:
					suppressionSoftnessRate = fP3;
					reference = ref reference6;
					num = 5;
					break;
					IL_014d:
					counterGrowthThreshold2 = fP2;
					reference8 = ref reference4;
					num = 4;
					break;
					IL_0126:
					probabilityK2 = fP;
					reference9 = ref reference2;
					num = 9;
					break;
				}
			}
		}

		private static FP PermyriadToProbability(int value)
		{
						goto __obf_state_12_default;
			__obf_state_12_default:
				if (value > 0)
				{
					goto __obf_state_12_0;
				}
				return FP.Zero;
			__obf_state_12_0:
				if (value < 10000)
				{
					goto __obf_state_12_2;
				}
				return FP.One;
			__obf_state_12_2:
				return ((value)) / ((10000));


		}

		private static FP PermyriadToNonNegativeRate(int value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (value <= 0)
					{
						return FP.Zero;
					}
					break;
				case 0:
					return ((value)) / ((10000));
				}
				num = 0;
			}
		}
	}
}
