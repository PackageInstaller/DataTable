namespace VGame.Battle.Function
{
	public static class CombatRoundTableCalculator
	{
		private const int PercentUnit = 100;

		public static FP CalculateCounterPower(FP counterValue, CombatRoundTableSettings settings)
		{
			FP fP = default;
			FP fP3 = default;
			FP fP2 = default;
			FP fP4 = default;
						goto __obf_state_13_default;
			__obf_state_13_5:
				fP = (counterValue) / (fP3);
				if (!(counterValue) > ((FP.MaxValue) / (fP)))
				{
					goto __obf_state_13_3;
				}
				return FP.MaxValue;
			__obf_state_13_4:
				fP3 = fP2;
				if (!(counterValue) <= (fP3))
				{
					goto __obf_state_13_5;
				}
				return counterValue;
			__obf_state_13_default:
				fP4 = ((!(counterValue) > (FP.Zero)) ? FP.Zero : counterValue);
				goto __obf_state_13_2;
			__obf_state_13_2:
				counterValue = fP4;
				if ((counterValue) <= (FP.Zero))
				{
					return FP.Zero;
				}
				goto __obf_state_13_0;
			__obf_state_13_0:
				fP2 = ((settings.CounterGrowthThreshold) > (FP.Zero) ? settings.CounterGrowthThreshold : FP.One);
				goto __obf_state_13_4;
			__obf_state_13_3:
				return (counterValue) * (fP);


		}

		public static FP CalculateEffectiveValue(FP value, FP counterValue, CombatRoundTableSettings settings)
		{
			int num = 7;
			FP fP5 = default;
			FP fP9 = default;
			FP fP2 = default;
			FP fP3 = default;
			FP fP8 = default;
			FP fP4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					value = fP5;
					fP9 = ((!(counterValue) > (FP.Zero)) ? FP.Zero : counterValue);
					num = 4;
					break;
				case 0:
					num = ((!(fP2) >= (fP3)) ? 6 : 8);
					break;
				case 4:
					counterValue = fP9;
					fP8 = (value) * (settings.MinimumEffectiveValueRate);
					fP2 = (CombatRoundTableCalculator.CalculateCounterPower((counterValue), (settings))) - (value);
					if ((fP2) <= (FP.Zero))
					{
						return value;
					}
					num = 2;
					break;
				case 2:
					fP3 = (value) * (settings.SuppressionSoftnessRate);
					num = ((fP3) <= (FP.Zero) ? 3 : 0);
					break;
				case 3:
					fP4 = FP.One;
					goto IL_0039;
				case 5:
				{
					FP fP6 = (FP.One) - (settings.MinimumEffectiveValueRate);
					FP fP7 = (value) * ((FP.One) - ((fP6) * (fP4)));
					if (!(fP7) > (fP8))
					{
						return fP8;
					}
					return fP7;
				}
				default:
					fP5 = ((!(value) > (FP.Zero)) ? FP.Zero : value);
					num = 1;
					break;
				case 8:
					fP4 = (FP.One) / ((FP.One) + ((fP3) / (fP2)));
					goto IL_0039;
				case 6:
					{
						FP fP = (fP2) / (fP3);
						fP4 = (fP) / ((FP.One) + (fP));
						goto IL_0039;
					}
					IL_0039:
					num = 5;
					break;
				}
			}
		}

		public static FP ValueToProbability(FP value, CombatRoundTableSettings settings)
		{
			int num = 5;
			FP fP = default;
			FP fP4 = default;
			FP fP3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					FP fP2 = (value) / (fP);
					return (fP2) / ((FP.One) + (fP2));
				}
				case 2:
					fP = fP4;
					num = ((!(value) > (((2147483647)) - (fP))) ? 6 : 4);
					break;
				case 3:
					value = fP3;
					fP4 = ((!(settings.ProbabilityK) > (FP.Zero)) ? FP.One : settings.ProbabilityK);
					num = 2;
					break;
				default:
					fP3 = ((value) > (FP.Zero) ? value : FP.Zero);
					num = 3;
					break;
				case 0:
					return (FP.One) / ((FP.One) + ((fP) / (value)));
				case 4:
					num = ((value) >= (fP) ? 0 : 1);
					break;
				case 6:
					return (value) / ((value) + (fP));
				}
			}
		}

		public static CombatRoundTableResult Calculate(CombatRoundTableSettings settings, FP focusValue, FP crushValue, FP dodgeValue, FP blockValue, FP focusProbabilityModifier = default(FP), FP crushProbabilityModifier = default(FP), FP dodgeProbabilityModifier = default(FP), FP blockProbabilityModifier = default(FP))
		{
			int num = 1;
			FP fP = default;
			FP fP10 = default;
			FP fP5 = default;
			FP fP6 = default;
			FP fP7 = default;
			FP fP8 = default;
			FP fP2 = default;
			FP fP3 = default;
			FP fP4 = default;
			while (true)
			{
				FP fP9;
				switch (num)
				{
				case 0:
				{
					fP9 = fP;
					FP fP11 = (settings.SpecialProbabilityCap) / (fP10);
					fP5 = (fP5) * (fP11);
					fP6 = (fP6) * (fP11);
					fP7 = (fP7) * (fP11);
					fP8 = (fP8) * (fP11);
					goto IL_0191;
				}
				default:
					fP9 = CombatRoundTableCalculator.CalculateEffectiveValue((focusValue), (blockValue), (settings));
					fP2 = CombatRoundTableCalculator.CalculateEffectiveValue((crushValue), (dodgeValue), (settings));
					fP3 = CombatRoundTableCalculator.CalculateEffectiveValue((dodgeValue), (focusValue), (settings));
					fP4 = CombatRoundTableCalculator.CalculateEffectiveValue((blockValue), (crushValue), (settings));
					fP5 = CombatRoundTableCalculator.ClampProbability(((CombatRoundTableCalculator.ValueToProbability((fP9), (settings))) + (focusProbabilityModifier)));
					fP6 = CombatRoundTableCalculator.ClampProbability(((CombatRoundTableCalculator.ValueToProbability((fP2), (settings))) + (crushProbabilityModifier)));
					fP7 = CombatRoundTableCalculator.ClampProbability(((CombatRoundTableCalculator.ValueToProbability((fP3), (settings))) + (dodgeProbabilityModifier)));
					fP8 = CombatRoundTableCalculator.ClampProbability(((CombatRoundTableCalculator.ValueToProbability((fP4), (settings))) + (blockProbabilityModifier)));
					fP10 = (((fP5) + (fP6)) + (fP7)) + (fP8);
					if ((fP10) > (settings.SpecialProbabilityCap))
					{
						fP = fP9;
						num = 0;
						break;
					}
					goto IL_0191;
				case 2:
					{
						return new CombatRoundTableResult(fP, fP2, fP3, fP4, fP5, fP6, fP7, fP8);
					}
					IL_0191:
					fP = fP9;
					num = 2;
					break;
				}
			}
		}

		public static CombatGroupProbabilities ApplyAdvantageWeight(FP firstProbability, FP secondProbability, bool firstIsAdvantage, bool secondIsAdvantage, FP advantageRate)
		{
			int num = 5;
			FP fP7 = default;
			FP fP4 = default;
			FP fP10 = default;
			FP fP8 = default;
			FP fP5 = default;
			FP fP2 = default;
			while (true)
			{
				FP fP9;
				FP fP6;
				switch (num)
				{
				case 0:
					fP9 = (secondProbability) * (fP7);
					goto IL_0130;
				case 6:
					fP4 = fP10;
					if (!secondIsAdvantage)
					{
						fP9 = secondProbability;
						goto IL_0130;
					}
					num = 0;
					break;
				case 2:
					fP8 = ((!(advantageRate) > (FP.Zero)) ? FP.Zero : advantageRate);
					num = 1;
					break;
				case 1:
					advantageRate = fP8;
					fP7 = (FP.One) + (advantageRate);
					if (!firstIsAdvantage)
					{
						fP6 = firstProbability;
						goto IL_0122;
					}
					num = 4;
					break;
				case 7:
					return new CombatGroupProbabilities(FP.Zero, FP.Zero);
				default:
					fP5 = (firstProbability) + (secondProbability);
					num = ((!(fP5) <= (FP.Zero)) ? 2 : 7);
					break;
				case 4:
					fP6 = (firstProbability) * (fP7);
					goto IL_0122;
				case 3:
					{
						FP fP = fP2;
						FP fP3 = (fP4) + (fP);
						return new CombatGroupProbabilities(((fP5) * (fP4)) / (fP3), ((fP5) * (fP)) / (fP3));
					}
					IL_0130:
					fP2 = fP9;
					num = 3;
					break;
					IL_0122:
					fP10 = fP6;
					num = 6;
					break;
				}
			}
		}

		public static CombatFirstRollProbabilities ApplySpecialDebt(FP attackProbability, FP defenseProbability, FP specialDebt, CombatRoundTableSettings settings)
		{
			int num = 0;
			FP fP2 = default;
			FP fP5 = default;
			FP fP4 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					FP fP6 = (FP.One) / (fP2);
					attackProbability = (attackProbability) * (fP6);
					defenseProbability = (defenseProbability) * (fP6);
					fP2 = FP.One;
					goto IL_00b0;
				}
				case 6:
					defenseProbability = fP5;
					fP2 = (attackProbability) + (defenseProbability);
					num = ((!(fP2) <= (FP.Zero)) ? 4 : 1);
					break;
				default:
					fP4 = ((!(attackProbability) > (FP.Zero)) ? FP.Zero : attackProbability);
					num = 2;
					break;
				case 4:
					if ((fP2) > (FP.One))
					{
						num = 5;
						break;
					}
					goto IL_00b0;
				case 1:
					return new CombatFirstRollProbabilities(FP.Zero, FP.Zero, FP.One);
				case 2:
					attackProbability = fP4;
					fP5 = ((!(defenseProbability) > (FP.Zero)) ? FP.Zero : defenseProbability);
					num = 6;
					break;
				case 3:
					{
						FP fP = CombatRoundTableCalculator.ClampProbability(((fP2) + ((settings.SpecialDebtStrengthRate) * (specialDebt))));
						FP fP3 = ((fP) * (attackProbability)) / (fP2);
						FP defenseProbability2 = (fP) - (fP3);
						return new CombatFirstRollProbabilities(fP3, defenseProbability2, (FP.One) - (fP));
					}
					IL_00b0:
					num = 3;
					break;
				}
			}
		}

		public static FP UpdateSpecialDebt(FP specialDebt, FP baseSpecialProbability, bool specialOccurred)
		{
			int num = 3;
			FP fP4 = default;
			FP fP = default;
			FP fP2 = default;
			while (true)
			{
				FP fP3;
				FP fP5;
				switch (num)
				{
				case 1:
					fP3 = fP4;
					fP5 = FP.One;
					goto IL_0066;
				case 2:
					fP3 = fP4;
					fP5 = FP.Zero;
					goto IL_0066;
				case 0:
					{
						return (fP) - (fP2);
					}
					IL_0066:
					fP2 = fP5;
					fP = fP3;
					num = 0;
					continue;
				}
				baseSpecialProbability = CombatRoundTableCalculator.ClampProbability((baseSpecialProbability));
				FP fP6 = (specialDebt) + (baseSpecialProbability);
				if (!specialOccurred)
				{
					fP4 = fP6;
					num = 2;
				}
				else
				{
					fP4 = fP6;
					num = 1;
				}
			}
		}

		public static FP CalculateAdvantageRate(CombatRoundTableSettings settings, FP ownAdvantageModifierPercent, FP opponentDisadvantageModifierPercent)
		{
			switch (0)
			{
			default:
			{
				FP fP = ((ownAdvantageModifierPercent) - (opponentDisadvantageModifierPercent)) / ((100));
				FP fP2 = (settings.AdvantageWeightRate) + (fP);
				if (!(fP2) > (FP.Zero))
				{
					return FP.Zero;
				}
				return fP2;
			}
			}
		}

		public static int ChooseWeightedIndex(FP unitRoll, FP firstWeight, FP secondWeight)
		{
			return CombatRoundTableCalculator.ChooseWeightedIndex((unitRoll), (firstWeight), (secondWeight), (FP.Zero), (FP.Zero));
		}

		public static int ChooseWeightedIndex(FP unitRoll, FP firstWeight, FP secondWeight, FP thirdWeight)
		{
			return CombatRoundTableCalculator.ChooseWeightedIndex((unitRoll), (firstWeight), (secondWeight), (thirdWeight), (FP.Zero));
		}

		public static int ChooseWeightedIndex(FP unitRoll, FP firstWeight, FP secondWeight, FP thirdWeight, FP fourthWeight)
		{
			int num = 11;
			FP fP4 = default;
			FP fP6 = default;
			FP fP3 = default;
			FP fP5 = default;
			FP fP7 = default;
			FP fP = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					num = ((secondWeight) > (FP.Zero) ? 14 : 8);
					break;
				case 13:
					thirdWeight = fP4;
					fP6 = ((fourthWeight) > (FP.Zero) ? fourthWeight : FP.Zero);
					num = 17;
					break;
				case 24:
					if ((thirdWeight) > (FP.Zero))
					{
						return 2;
					}
					num = 18;
					break;
				case 15:
					secondWeight = fP3;
					fP4 = ((thirdWeight) > (FP.Zero) ? thirdWeight : FP.Zero);
					num = 13;
					break;
				case 20:
					fP5 = (fP5) - (secondWeight);
					if ((thirdWeight) > (FP.Zero))
					{
						num = 4;
						break;
					}
					goto IL_01c4;
				case 17:
					fourthWeight = fP6;
					fP7 = (((firstWeight) + (secondWeight)) + (thirdWeight)) + (fourthWeight);
					if (!(fP7) <= (FP.Zero))
					{
						num = 0;
						break;
					}
					return -1;
				case 19:
					num = ((secondWeight) > (FP.Zero) ? 9 : 3);
					break;
				case 21:
					if ((fP5) < (firstWeight))
					{
						num = 12;
						break;
					}
					goto IL_02e0;
				case 16:
					firstWeight = fP;
					fP3 = ((secondWeight) > (FP.Zero) ? secondWeight : FP.Zero);
					num = 15;
					break;
				case 5:
					fP2 = ((unitRoll) > (FP.Zero) ? unitRoll : FP.Zero);
					num = 7;
					break;
				case 8:
					return 0;
				case 10:
					if ((fP5) < (secondWeight))
					{
						num = 2;
						break;
					}
					goto IL_0311;
				case 9:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 22:
					if ((thirdWeight) > (FP.Zero))
					{
						return 2;
					}
					num = 19;
					break;
				case 7:
					unitRoll = fP2;
					fP5 = (unitRoll) * (fP7);
					if ((firstWeight) > (FP.Zero))
					{
						num = 21;
						break;
					}
					goto IL_02e0;
				case 12:
					return 0;
				case 0:
					num = ((unitRoll) >= (FP.One) ? 1 : 5);
					break;
				case 23:
					fP5 = (fP5) - (firstWeight);
					if ((secondWeight) > (FP.Zero))
					{
						num = 10;
						break;
					}
					goto IL_0311;
				case 1:
					if ((fourthWeight) > (FP.Zero))
					{
						return 3;
					}
					num = 24;
					break;
				case 4:
					if ((fP5) < (thirdWeight))
					{
						return 2;
					}
					goto IL_01c4;
				case 6:
					if (!(fourthWeight) > (FP.Zero))
					{
						num = 22;
						break;
					}
					return 3;
				case 2:
					return 1;
				case 14:
					return 1;
				default:
					fP = ((!(firstWeight) > (FP.Zero)) ? FP.Zero : firstWeight);
					num = 16;
					break;
				case 3:
					{
						return 0;
					}
					IL_0311:
					num = 20;
					break;
					IL_01c4:
					num = 6;
					break;
					IL_02e0:
					num = 23;
					break;
				}
			}
		}

		private static FP ClampProbability(FP probability)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(probability) > (FP.One))
					{
						return probability;
					}
					return FP.One;
				}
				if ((probability) < (FP.Zero))
				{
					return FP.Zero;
				}
				num = 0;
			}
		}
	}
}
