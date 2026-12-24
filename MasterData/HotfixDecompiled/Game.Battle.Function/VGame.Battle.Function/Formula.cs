namespace VGame.Battle.Function
{
	public static class Formula
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass94_0
		{
			public ENumericId nid;

			internal bool <AgainstResult>b__0(CCharacterAttrShowConf x)
			{
				return ((CCharacterAttrShowConf)(x)).Numeric == nid;
			}
		}

		private const int BASE_TEAM_HP = 300;

		private const int TEAM_HP_FANS_CAP = 5000000;

		private static List<NumericComponent> _tempTeamMembers = new List<NumericComponent>(10);

		private static readonly Dictionary<ENumericId, Func<NumericComponent, FP>> _numericBinderMap = Formula.CreateNumericBinderMap();

		private static readonly Dictionary<EExpression, Func<NumericMap, FP>> _formulaBinderMap = Formula.CreateFormulaBinderMap();

		public static CombatRoundTableSettings GetCombatRoundTableSettings()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				TbConstant tbConstant = ((Tables)(CfgManager.tables)).TbConstant;
				return new CombatRoundTableSettings(((TbConstant)(tbConstant)).RoundTableProbabilityK, ((TbConstant)(tbConstant)).RoundTableSpecialCapPermyriad, ((TbConstant)(tbConstant)).RoundTableMinimumRetainedPermyriad, ((TbConstant)(tbConstant)).RoundTableAdvantageWeightPermyriad, ((TbConstant)(tbConstant)).RoundTableCounterGrowthThreshold, ((TbConstant)(tbConstant)).RoundTableSuppressionSoftnessPermyriad, ((TbConstant)(tbConstant)).RoundTableSpecialDebtStrengthPermyriad);
			}
			}
			TraceRt.E0((ExprUtility.Add((-607162225), (641751933))));
			goto IL_0041;
		}

		[NumericBinder(ENumericId.HpDamageReduction)]
		public static FP 同接减伤(this NumericComponent self)
		{
			return FP.Zero;
		}

		[NumericBinder(ENumericId.FocusProb)]
		public static FP 会心率_Base(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return CombatRoundTableCalculator.ValueToProbability((((NumericComponent)(self)).最终会心值()), (Formula.GetCombatRoundTableSettings()));
			}
			TraceRt.E0((69706663));
			goto IL_0020;
		}

		[NumericBinder(ENumericId.DodgeProb)]
		public static FP 闪避率_Base(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return CombatRoundTableCalculator.ValueToProbability((((NumericComponent)(self)).最终闪避值()), (Formula.GetCombatRoundTableSettings()));
			}
			TraceRt.E0((174042585));
			goto IL_0020;
		}

		[NumericBinder(ENumericId.CrushProb)]
		public static FP 破招率_Base(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return CombatRoundTableCalculator.ValueToProbability((((NumericComponent)(self)).最终破招值()), (Formula.GetCombatRoundTableSettings()));
			}
			TraceRt.E0((509125599));
			goto IL_0018;
		}

		[NumericBinder(ENumericId.BlockProb)]
		public static FP 格挡率_Base(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return CombatRoundTableCalculator.ValueToProbability((((NumericComponent)(self)).最终格挡值()), (Formula.GetCombatRoundTableSettings()));
			}
			TraceRt.E0((5791291));
			goto IL_0020;
		}

		[NumericBinder(ENumericId.MaxTeamHp)]
		public static FP 初始最大队伍血量(this NumericComponent self)
		{
			return (300);
		}

		internal static FP GetOpeningTeamHpBonus(int teamHpBonus, int fans, int? opponentFans)
		{
			int num = 0;
			FP fP4 = default;
			FP fP2 = default;
			while (true)
			{
				FP fP3;
				switch (num)
				{
				case 4:
					fP3 = (FP.One) + (fP4);
					goto IL_01b0;
				case 2:
					return (teamHpBonus);
				case 3:
				{
					FP fP5 = TSMath.Clamp(((fans)), (FP.Zero), ((5000000)));
					FP fP6 = TSMath.Clamp(((opponentFans.Value)), (FP.Zero), ((5000000)));
					FP fP7 = (TSMath.Abs(((fP5) - (fP6)))) / (((fP5) + (fP6)) + ((2000)));
					fP4 = ((fP7) + (((2)) * (((fP7) * (fP7)) * (fP7)))) / ((9));
					num = ((fP5) >= (fP6) ? 4 : 1);
					break;
				}
				default:
					num = ((!opponentFans.HasValue) ? 2 : 3);
					break;
				case 1:
					fP3 = (FP.One) - (fP4);
					goto IL_01b0;
				case 5:
					{
						FP fP = fP2;
						return (ExprUtility.Subtract((TSMath.FloorToInt((((((300)) + ((teamHpBonus))) * (fP)) + (FP.Half)))), (300)));
					}
					IL_01b0:
					fP2 = fP3;
					num = 5;
					break;
				}
			}
		}

		[NumericBinder(ENumericId.MaxGuard)]
		public static FP 初始最大抗压值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return (TSMath.RoundToInt((((NumericComponent)(self)).基础抗压值())));
			}
			TraceRt.E0((350346107));
			goto IL_0040;
		}

		[NumericBinder(ENumericId.MaxMana)]
		public static FP 初始最大援助值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(117));
			}
			TraceRt.E0((ExprUtility.Add((771015158), (-743470153))));
			goto IL_0018;
		}

		[NumericBinder(ENumericId.CureRate)]
		public static FP Curerate(NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).治疗();
			}
			TraceRt.E0((ExprUtility.Multiply((601348303), (1116090123))));
			goto IL_0041;
		}

		[NumericBinder(ENumericId.ManaGetRatio)]
		public static FP ManaGetRatio(NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).援助值获取值();
			}
			TraceRt.E0((19972564));
			goto IL_002f;
		}

		[NumericBinder(ENumericId.PositiveRatio)]
		public static FP PositiveRatio(NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((1)) / (TSMath.Max((((NumericComponent)(self)).PP值消耗值()), ((FP)(-2023107449))));
			}
			TraceRt.E0((227350130));
			goto IL_0020;
		}

		[NumericBinder(ENumericId.RealPenetrationRatio)]
		public static FP RealPenetrationRatio(NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return Formula.除法公式((((NumericComponent)(self)).最终穿防值()), ((10000)));
			}
			TraceRt.E0((ExprUtility.Multiply((1283905991), (-1484961956))));
			goto IL_0038;
		}

		[NumericBinder(ENumericId.RealFocusPPAdd)]
		public static FP RealFocusPPAdd(NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-1705688535), (-2088206810))));
			}
			TraceRt.E0((30918093));
			goto IL_0021;
		}

		[FormulaBinder(EExpression.AttrTotalScore)]
		public static FP AttrTotalScore(NumericMap map)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(map.self)).综合能力();
			}
			TraceRt.E0((297779817));
			goto IL_0029;
		}

		[FormulaBinder(EExpression.CombatDodgeProb)]
		public static FP CombatDodgeProb(NumericMap map)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(map.self)).最终闪避率();
			}
			TraceRt.E0((410904610));
			goto IL_0029;
		}

		[FormulaBinder(EExpression.CombatBlockProb)]
		public static FP CombatBlockProb(NumericMap map)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(map.self)).最终格挡率();
			}
			TraceRt.E0((267236960));
			goto IL_0040;
		}

		[FormulaBinder(EExpression.CombatFocusProb)]
		public static FP CombatFocusProb(NumericMap map)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(map.self)).最终会心率();
			}
			TraceRt.E0((426390637));
			goto IL_0031;
		}

		[FormulaBinder(EExpression.CombatCrushProb)]
		public static FP CombatCrushProb(NumericMap map)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(map.self)).最终破招率();
			}
			TraceRt.E0((ExprUtility.Add((1256388341), (-926861587))));
			goto IL_0021;
		}

		[FormulaBinder(EExpression.ManaRecover)]
		public static FP ManaRecover(NumericMap map)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_00d1;
			IL_00d1:
			num = 9;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			NumericComponent numericComponent = default;
			Unit unit2 = default;
			FP fP3 = default;
			object obj = default;
			FP fP2 = default;
			while (true)
			{
				FP fP4;
				object obj3;
				switch (num)
				{
				case 2:
					return (ExprUtility.Multiply((-1691519837), (0)));
				case 4:
					if (((Unit)(unit)).GetAttackResult() == (EAttackResult)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 6;
						continue;
					}
					goto IL_007c;
				case 6:
					fP4 = ((NumericComponent)(numericComponent)).当前会心回复();
					goto IL_01c0;
				case 1:
					obj3 = ((Unit)(unit2)).RootUnit;
					goto IL_01b2;
				case 0:
					obj3 = null;
					goto IL_01b2;
				case 9:
					numericComponent = ((Entity)(map.self)).获取主角色数值();
					num = ((numericComponent != null) ? 5 : 2);
					continue;
				case 5:
				{
					fP3 = ((((NumericComponent)(numericComponent)).援助值回复值()) * (((NumericComponent)(numericComponent)).当前PP消耗())) * (((NumericComponent)(map.self)).援助值获取率());
					Unit obj2 = ((Entity)(numericComponent)).Parent as Unit;
					if (obj2 == null)
					{
						unit2 = obj2;
						num = 0;
					}
					else
					{
						unit2 = obj2;
						num = 1;
					}
					continue;
				}
				case 7:
					unit = (Unit)obj;
					if (unit != null)
					{
						num = 4;
						continue;
					}
					goto IL_007c;
				case 8:
					{
						FP fP = fP2;
						return Formula.RecoverManaBySlot((map), (fP3), (fP));
					}
					IL_007c:
					fP4 = FP.Zero;
					goto IL_01c0;
					IL_01c0:
					fP2 = fP4;
					num = 8;
					continue;
					IL_01b2:
					obj = obj3;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((532449343));
			goto IL_00d1;
		}

		[FormulaBinder(EExpression.SkillManaRecover)]
		public static FP SkillManaRecover(NumericMap map)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				NumericComponent numericComponent = ((Entity)(map.self)).获取主角色数值();
				return Formula.RecoverManaBySlot((map), (FP.Zero), (((NumericComponent)(numericComponent)).当前会心回复()));
			}
			}
			TraceRt.E0((514438932));
			goto IL_0040;
		}

		private static FP RecoverManaBySlot(NumericMap map, FP baseRecover, FP focusRecover)
		{
			int num = 4;
			TeamEntity teamEntity = default;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((TeamEntity)(teamEntity)).GetMemberByIdx((2)) == ((Entity)(map.self)).Parent) ? 3 : 2);
					break;
				case 1:
					fP = ((focusRecover) * ((3))) / ((5));
					num = ((((TeamEntity)(teamEntity)).GetMemberByIdx((1)) == ((Entity)(map.self)).Parent) ? 0 : 6);
					break;
				case 5:
					return (0);
				case 3:
					return ((baseRecover) * ((FP)(1831191875))) + ((focusRecover) - (fP));
				case 0:
					return ((baseRecover) * ((FP)(-381574886))) + (fP);
				default:
					teamEntity = ((Entity)(map.selfTeam)).Parent as TeamEntity;
					num = ((teamEntity != null) ? 1 : 5);
					break;
				case 2:
					return (ExprUtility.Multiply((-1691519837), (0)));
				}
			}
		}

		[FormulaBinder(EExpression.PPCost)]
		public static FP PPCost(NumericMap map)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0077;
			IL_0077:
			num = 1;
			goto IL_0008;
			IL_0008:
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					numericComponent = ((Entity)(map.self)).获取主角色数值();
					num = ((numericComponent != null) ? 3 : 0);
					continue;
				case 0:
					return (ExprUtility.Multiply((-1691519837), (0)));
				case 3:
					return TSMath.Max(((0)), ((((NumericComponent)(numericComponent)).当前PP消耗()) * (((NumericComponent)(map.self)).PP值消耗率())));
				}
				break;
			}
			TraceRt.E0((207749071));
			goto IL_0077;
		}

		[FormulaBinder(EExpression.AttackDamage)]
		public static FP AttackDamage(NumericMap map)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00b0;
			IL_00b0:
			num = 3;
			goto IL_000c;
			IL_000c:
			FP fP12 = default;
			NumericComponent self = default;
			NumericComponent other = default;
			FP fP6 = default;
			TeamEntity teamEntity = default;
			CChangeAtk cChangeAtk = default;
			FP fP8 = default;
			FP fP5 = default;
			FP fP10 = default;
			FP fP4 = default;
			Unit unit = default;
			EAttackResult eAttackResult = default;
			FP fP14 = default;
			FP fP2 = default;
			while (true)
			{
				FP fP11;
				FP fP15;
				FP fP13;
				switch (num)
				{
				case 11:
					fP12 = ((1)) + (((NumericComponent)(self)).破招伤害加成());
					goto IL_0323;
				case 10:
					fP11 = ((1)) + (((NumericComponent)(self)).追击伤害提升());
					goto IL_042a;
				case 6:
					fP15 = ((NumericComponent)(other)).GetFinalValue((ENumericId)(ExprUtility.Multiply((1035940587), (1056997283))));
					goto IL_041c;
				case 1:
					fP6 = fP12;
					teamEntity = ((Entity)(self)).获取队伍();
					cChangeAtk = ((TeamEntity)(teamEntity)).changeSkill as CChangeAtk;
					if (cChangeAtk != null)
					{
						num = 13;
						continue;
					}
					goto IL_0319;
				case 7:
				{
					FP fP7 = fP8;
					fP7 = TSMath.Min((fP7), ((FP)(-318226239)));
					FP fP9 = ((((NumericComponent)(self)).GetFinalValue((ENumericId)(0x663CB294 ^ 1715253903))) + (((NumericComponent)(((NumericComponent)(self)).队伍数值())).GetFinalValue((ENumericId)(0x663CB294 ^ 1715253903)))) - (fP7);
					fP5 = TSMath.Max(((ExprUtility.Multiply((-1691519837), (0)))), ((((1)) + (fP9)) + (fP10)));
					fP4 = ((NumericComponent)(self)).GetFinalValue((ENumericId)(34));
					unit = ((Unit)(((Entity)(self)).获取角色())).RootUnit;
					eAttackResult = ((Unit)(unit)).GetAttackResult();
					num = ((eAttackResult != (EAttackResult)(4)) ? 15 : 16);
					continue;
				}
				case 15:
					if (eAttackResult != (EAttackResult)5)
					{
						fP12 = FP.One;
						goto IL_0323;
					}
					num = 11;
					continue;
				case 2:
					fP13 = ((NumericComponent)(self)).GetFinalValue((ENumericId)(103));
					goto IL_040e;
				case 9:
					fP15 = ((NumericComponent)(other)).GetFinalValue((ENumericId)(230));
					goto IL_041c;
				case 14:
					fP10 = fP14;
					num = ((((Entity)(other)).获取主角色数值() != other) ? 9 : 6);
					continue;
				case 3:
					self = map.self;
					other = map.other;
					num = ((((Entity)(self)).获取主角色数值() == self) ? 0 : 2);
					continue;
				case 13:
					if (((CChangeAtk)(cChangeAtk)).Type != EChangeAtkType.Skill)
					{
						num = 8;
						continue;
					}
					goto IL_0319;
				case 0:
					fP13 = ((NumericComponent)(self)).GetFinalValue((ENumericId)(102));
					goto IL_040e;
				case 16:
					fP12 = ((ExprUtility.Xor((-2097817526), (-2097817525)))) + (((NumericComponent)(self)).会心伤害加成());
					goto IL_0323;
				case 4:
					if (((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).CurrentLeafStateTag() == (cfg.action.EActionType)(0x7FE0CA88 ^ 2145438343))
					{
						num = 10;
						continue;
					}
					goto IL_0319;
				case 8:
					if (((TeamEntity)(teamEntity)).changeSkillNewMember == unit)
					{
						num = 4;
						continue;
					}
					goto IL_0319;
				case 12:
					{
						FP fP = fP2;
						FP fP3 = (((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Add((-867273380), (867273543))))) - (((NumericComponent)(other)).GetFinalValue((ENumericId)(162)));
						return (((((((NumericComponent)(self)).最终攻击力()) * (fP4)) * (fP5)) + (fP3)) * (fP6)) * (fP);
					}
					IL_042a:
					fP2 = fP11;
					num = 12;
					continue;
					IL_0323:
					num = 1;
					continue;
					IL_0319:
					fP11 = FP.One;
					goto IL_042a;
					IL_040e:
					fP14 = fP13;
					num = 14;
					continue;
					IL_041c:
					fP8 = fP15;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((52897623));
			goto IL_00b0;
		}

		public static NumericComponent 队伍数值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((Entity)(((Entity)(self)).获取队伍())).GetComponent<NumericComponent>();
			}
			TraceRt.E0((356810681));
			goto IL_0020;
		}

		public static NumericComponent 获取主角色数值(this Entity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((Entity)(((TeamEntity)(((Entity)(self)).获取队伍())).GetCurMainMember())).GetComponent<NumericComponent>();
			}
			TraceRt.E0((192322939));
			goto IL_0020;
		}

		public static List<NumericComponent> 所有队员(this Entity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005a;
			IL_005a:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<NumericComponent> list = default;
			NumericComponent numericComponent3 = default;
			List<NumericComponent> list3 = default;
			NumericComponent numericComponent2 = default;
			while (true)
			{
				List<NumericComponent> list4;
				switch (num)
				{
				case 1:
					list4 = list;
					TraceRt.WS((439009697));
					goto IL_007a;
				case 2:
					list4 = _tempTeamMembers;
					if (TraceRt.On)
					{
						list = list4;
						num = 1;
						continue;
					}
					goto IL_007a;
				case 3:
					{
						list.Clear();
						List<Unit>.Enumerator enumerator = ((TeamEntity)(((Entity)(self)).获取队伍())).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f9:
								num = 1;
								while (true)
								{
									List<NumericComponent> list2;
									NumericComponent numericComponent;
									switch (num)
									{
									default:
										numericComponent3 = ((Entity)(enumerator.Current)).GetComponent<NumericComponent>();
										if (numericComponent3 != null)
										{
											num = 4;
											continue;
										}
										break;
									case 0:
										list3.Add(numericComponent2);
										break;
									case 4:
										list2 = _tempTeamMembers;
										numericComponent = numericComponent3;
										if (TraceRt.On)
										{
											numericComponent2 = numericComponent;
											list3 = list2;
											num = 2;
											continue;
										}
										goto IL_0148;
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00ac;
										}
										num = 3;
										continue;
									case 2:
										{
											list2 = list3;
											numericComponent = numericComponent2;
											TraceRt.WS((366498910));
											goto IL_0148;
										}
										IL_0148:
										numericComponent2 = numericComponent;
										list3 = list2;
										num = 0;
										continue;
									}
									goto IL_00f9;
									continue;
									end_IL_00ac:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						return _tempTeamMembers;
					}
					IL_007a:
					list = list4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((429795201));
			goto IL_005a;
		}

		public static TeamEntity 获取队伍(this Entity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((Entity)(self)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
			}
			TraceRt.E0((201100699));
			goto IL_003a;
		}

		public static Unit 获取角色(this Entity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((Entity)(self)).GetRelativeEntity((((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as Unit;
			}
			TraceRt.E0((ExprUtility.Xor((-420979117), (-196555197))));
			goto IL_0038;
		}

		public static Func<NumericComponent, FP> TryGetNumericBinder(this ENumericId id)
		{
			return _numericBinderMap.GetValueOrDefault(id);
		}

		public static bool TryGetFormulaBindValue(this EExpression exp, Unit self, out FP val)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_008e;
			IL_008e:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					val = (0);
					if (!_formulaBinderMap.TryGetValue(exp, out var value))
					{
						goto IL_0044;
					}
					try
					{
						switch (0)
						{
						default:
						{
							NumericMap arg = new NumericMap(self);
							val = value(arg);
							return (byte)(1) != 0;
						}
						}
					}
					catch
					{
						switch (0)
						{
						default:
							val = (ExprUtility.Multiply((-1691519837), (0)));
							return (byte)(0) != 0;
						}
					}
				}
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
				IL_0044:
				num = 0;
			}
			TraceRt.E0((318449988));
			goto IL_008e;
		}

		private static FP 除法公式(FP value, FP constA, FP constB)
		{
			return ((constB) * (value)) / (((constB) * (value)) + (constA));
		}

		private static FP 除法公式(FP value, FP constA)
		{
			return Formula.除法公式((value), (constA), ((ExprUtility.Xor((-2097817526), (-2097817525)))));
		}

		[NumericBinder(ENumericId.RealAtk)]
		public static FP 基础攻击力(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(8));
			}
			TraceRt.E0((452013930));
			goto IL_0040;
		}

		public static FP 最终攻击力(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(9));
			}
			TraceRt.E0((513003164));
			goto IL_0021;
		}

		public static FP 最大队伍血量(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(((NumericComponent)(self)).队伍数值())).GetPart((ENumericId)(1), (ENumericPart)(7));
			}
			TraceRt.E0((410058953));
			goto IL_0037;
		}

		public static FP 当前队伍血量(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(((NumericComponent)(self)).队伍数值())).GetFinalValue((ENumericId)(1));
			}
			TraceRt.E0((84243113));
			goto IL_0021;
		}

		public static FP 最大抗压值(this NumericComponent self)
		{
			return ((NumericComponent)(self)).GetPart((ENumericId)(2), (ENumericPart)(7));
		}

		public static FP 当前抗压值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(2));
			}
			TraceRt.E0((436991930));
			goto IL_0020;
		}

		public static FP 基础抗压值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(12));
			}
			TraceRt.E0((361068628));
			goto IL_002f;
		}

		[NumericBinder(ENumericId.RealDef)]
		public static FP 基础防御力(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(13));
			}
			TraceRt.E0((199753043));
			goto IL_0020;
		}

		public static FP 最终防御力(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Multiply((310342353), (1257113086))));
			}
			TraceRt.E0((138762325));
			goto IL_0029;
		}

		[NumericBinder(ENumericId.RealPenetration)]
		public static FP 基础穿防值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(107));
			}
			TraceRt.E0((ExprUtility.Multiply((-1303724217), (-1442925317))));
			goto IL_0041;
		}

		public static FP 最终穿防值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(106));
			}
			TraceRt.E0((355237291));
			goto IL_0040;
		}

		public static FP 最终穿防率(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(90));
			}
			TraceRt.E0((154116300));
			goto IL_0029;
		}

		public static FP 援助值上限(this NumericComponent self)
		{
			return ((NumericComponent)(self)).GetPart((ENumericId)(100), (ENumericPart)(7));
		}

		public static FP 当前援助值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Add((-2060908889), (2060908989))));
			}
			TraceRt.E0((0x5FBD406F ^ 1095213443));
			goto IL_002f;
		}

		public static FP 连击值上限(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(((NumericComponent)(self)).队伍数值())).GetPart((ENumericId)(80), (ENumericPart)(7));
			}
			TraceRt.E0((351353039));
			goto IL_0029;
		}

		public static FP 当前连击值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(((NumericComponent)(self)).队伍数值())).GetFinalValue((ENumericId)(80));
			}
			TraceRt.E0((16142195));
			goto IL_0038;
		}

		public static FP 连击值消耗(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Xor((2086151994), (2086152043))));
			}
			TraceRt.E0((34511156));
			goto IL_0029;
		}

		[NumericBinder(ENumericId.RealFocusVal)]
		public static FP 基础会心值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(109));
			}
			TraceRt.E0((663254399 ^ 0x2EF28E23));
			goto IL_0038;
		}

		[NumericBinder(ENumericId.FocusForAgainst)]
		public static FP 最终会心值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(110));
			}
			TraceRt.E0((382997114));
			goto IL_0040;
		}

		public static FP 最终会心率(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(95));
			}
			TraceRt.E0((ExprUtility.Multiply((1984898891), (134402403))));
			goto IL_0020;
		}

		[NumericBinder(ENumericId.RealDodgeVal)]
		public static FP 基础闪避值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(111));
			}
			TraceRt.E0((5323546));
			goto IL_0029;
		}

		[NumericBinder(ENumericId.DodgeForAgainst)]
		public static FP 最终闪避值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(112));
			}
			TraceRt.E0((ExprUtility.Xor((1636126131), (1621940419))));
			goto IL_0049;
		}

		public static FP 最终闪避率(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(14));
			}
			TraceRt.E0((320036115));
			goto IL_0031;
		}

		[NumericBinder(ENumericId.RealCrushVal)]
		public static FP 基础破招值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Xor((1776063628), (1776063743))));
			}
			TraceRt.E0((97470968));
			goto IL_003a;
		}

		[NumericBinder(ENumericId.CrushForAgainst)]
		public static FP 最终破招值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Multiply((279410775), (1201556140))));
			}
			TraceRt.E0((80963618));
			goto IL_0032;
		}

		public static FP 最终破招率(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(537900291 ^ 0x200FB563));
			}
			TraceRt.E0((ExprUtility.Add((1516481330), (-1378143145))));
			goto IL_0029;
		}

		[NumericBinder(ENumericId.RealBlockVal)]
		public static FP 基础格挡值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(113));
			}
			TraceRt.E0((391676636));
			goto IL_0032;
		}

		[NumericBinder(ENumericId.BlockForAgainst)]
		public static FP 最终格挡值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(114));
			}
			TraceRt.E0((89302510));
			goto IL_0040;
		}

		public static FP 最终格挡率(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Xor((2145438344), (2145438343))));
			}
			TraceRt.E0((278153213));
			goto IL_0037;
		}

		public static FP 逻辑值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(123));
			}
			TraceRt.E0((88543822));
			goto IL_0020;
		}

		public static FP 感知值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(124));
			}
			TraceRt.E0((498886297));
			goto IL_0031;
		}

		public static FP 意志值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Multiply((1101543975), (1751648955))));
			}
			TraceRt.E0((228595565));
			goto IL_0020;
		}

		public static FP 前台伤害加成(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(102));
			}
			TraceRt.E0((4976866));
			goto IL_002f;
		}

		public static FP 后台伤害加成(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(103));
			}
			TraceRt.E0((432355886));
			goto IL_003a;
		}

		public static FP 穿血伤害加成(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Add((-2075063251), (2075063373))));
			}
			TraceRt.E0((4571509));
			goto IL_0020;
		}

		public static FP 会心伤害加成(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(231));
			}
			TraceRt.E0((ExprUtility.Multiply((-482241815), (-807265946))));
			goto IL_0020;
		}

		public static FP 破招伤害加成(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(232));
			}
			TraceRt.E0((513665486));
			goto IL_0020;
		}

		public static FP 追击伤害提升(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(233));
			}
			TraceRt.E0((28180275));
			goto IL_0031;
		}

		public static FP 破招同接伤害比例(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(234));
			}
			TraceRt.E0((378218707));
			goto IL_0029;
		}

		public static FP 治疗(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(183));
			}
			TraceRt.E0((291185775));
			goto IL_0018;
		}

		public static FP 治疗效果(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(121));
			}
			TraceRt.E0((369916548));
			goto IL_0029;
		}

		public static FP 当前PP消耗(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(0x7C58273A ^ 2086152043));
			}
			TraceRt.E0((137490623));
			goto IL_0040;
		}

		public static FP PP值消耗值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(87));
			}
			TraceRt.E0((ExprUtility.Add((-368536872), (742019559))));
			goto IL_0038;
		}

		public static FP PP值消耗率(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Add((-1630708005), (1630708093))));
			}
			TraceRt.E0((290115896));
			goto IL_0018;
		}

		public static FP 援助值回复值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-1393431985), (-46309109))));
			}
			TraceRt.E0((326018875));
			goto IL_0029;
		}

		public static FP 援助值获取值(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(91));
			}
			TraceRt.E0((360782974));
			goto IL_0020;
		}

		public static FP 援助值获取率(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(89));
			}
			TraceRt.E0((195967981));
			goto IL_0038;
		}

		public static FP 当前会心回复(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-1637440739), (-1612686977))));
			}
			TraceRt.E0((ExprUtility.Xor((433061056), (508911431))));
			goto IL_0020;
		}

		public static FP 获取Token数量(this NumericComponent self, ETokenType tokenType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return (((NumericComponent)(self)).GetFinalValue((ENumericId)((int)((CToken)(((ETokenType)((int)tokenType)).GetTokenCfg((0)))).HoldNum))) + (((NumericComponent)(((NumericComponent)(self)).队伍数值())).GetFinalValue((ENumericId)((int)((CToken)(((ETokenType)((int)tokenType)).GetTokenCfg((0)))).HoldNum)));
			}
			TraceRt.E0((0x74F88A16 ^ 2046364123));
			goto IL_0040;
		}

		public static FP 获取激活Token数量(this NumericComponent self, ETokenType tokenType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return (((NumericComponent)(self)).GetFinalValue((ENumericId)((int)((CToken)(((ETokenType)((int)tokenType)).GetTokenCfg((0)))).ActiveNum))) + (((NumericComponent)(((NumericComponent)(self)).队伍数值())).GetFinalValue((ENumericId)((int)((CToken)(((ETokenType)((int)tokenType)).GetTokenCfg((0)))).ActiveNum)));
			}
			TraceRt.E0((0x2921BA6E ^ 731650539));
			goto IL_002f;
		}

		[FormulaBinder(EExpression.One)]
		public static FP One(NumericMap numericMap)
		{
			return (ExprUtility.Xor((-2097817526), (-2097817525)));
		}

		[FormulaBinder(EExpression.PerformProb)]
		public static FP PerformProb(NumericMap numericMap)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(numericMap.self)).GetFinalValue((ENumericId)(16));
			}
			TraceRt.E0((282351316));
			goto IL_0040;
		}

		[FormulaBinder(EExpression.RoundPauseAPSelf)]
		public static FP RoundPauseAPSelf(NumericMap numericMap)
		{
			return (0);
		}

		[FormulaBinder(EExpression.RoundPauseAPEnemy)]
		public static FP RoundPauseAPEnemy(NumericMap numericMap)
		{
			return (1);
		}

		[FormulaBinder(EExpression.AsistDefProb)]
		public static FP AsistDefProb(NumericMap numericMap)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((NumericComponent)(numericMap.self)).GetFinalValue((ENumericId)(18));
			}
			TraceRt.E0((306740710));
			goto IL_0029;
		}

		[FormulaBinder(EExpression.ChangeAtkProb)]
		public static FP ChangeAtkProb(NumericMap numericMap)
		{
			return (0);
		}

		[FormulaBinder(EExpression.AsistAtkProb)]
		public static FP AsistAtkProb(NumericMap numericMap)
		{
			return (0);
		}

		[FormulaBinder(EExpression.AgainstResult)]
		public static FP AgainstResult(NumericMap numericMap)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00da;
			IL_00da:
			num = 0;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			<>c__DisplayClass94_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((BattleScriptComponent)(battleScriptComponent)).GetAgainstValueWithCounter((Unit)(((Entity)(numericMap.self)).GetParent<Unit>()));
				case 1:
					Log.Error((string)(ZString.Concat((string)("未找到数值评级定义"), (ENumericId)((int)obj.nid))));
					return (ExprUtility.Multiply((-1691519837), (0)));
				case 0:
					obj = new <>c__DisplayClass94_0();
					battleScriptComponent = ((Entity)(numericMap.self)).GetBattleScriptComponent();
					obj.nid = ((BattleScriptComponent)(battleScriptComponent)).GetLastAgainstNumeric();
					num = ((obj.nid == ENumericId.None) ? 3 : 5);
					continue;
				case 5:
					num = ((((IEnumerable<CCharacterAttrShowConf>)(((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList)).FirstOrDefault((Func<CCharacterAttrShowConf, bool>)(new Func<CCharacterAttrShowConf, bool>(obj.<AgainstResult>b__0))) != null) ? 2 : 1);
					continue;
				case 2:
					return ((NumericComponent)(numericMap.self)).GetFinalValue((ENumericId)((int)obj.nid));
				}
				break;
			}
			TraceRt.E0((376853648));
			goto IL_00da;
		}

		public static FP 结算积分(this NumericComponent self, int idx, bool isWin, params NumericComponent[] numericComponents)
		{
			int num;
			if (TraceRt.On)
			{
				num = 19;
				goto IL_000c;
			}
			goto IL_0432;
			IL_0432:
			num = 16;
			goto IL_000c;
			IL_000c:
			NumericComponent[] array = default;
			int num2 = default;
			FP fP11 = default;
			FP fP12 = default;
			FP fP13 = default;
			FP fP8 = default;
			FP fP = default;
			FP fP69 = default;
			FP fP48 = default;
			FP fP10 = default;
			FP fP9 = default;
			NumericComponent numericComponent2 = default;
			FP fP50 = default;
			FP fP49 = default;
			FP fP7 = default;
			FP fP68 = default;
			FP fP47 = default;
			FP fP61 = default;
			FP fP62 = default;
			FP fP37 = default;
			FP fP46 = default;
			FP fP27 = default;
			FP fP29 = default;
			FP fP20 = default;
			FP fP19 = default;
			FP fP31 = default;
			FP fP39 = default;
			FP fP38 = default;
			FP fP60 = default;
			FP fP22 = default;
			FP fP54 = default;
			FP fP56 = default;
			FP fP28 = default;
			FP fP18 = default;
			FP fP25 = default;
			FP fP45 = default;
			FP fP44 = default;
			FP fP43 = default;
			FP fP52 = default;
			FP fP34 = default;
			FP fP35 = default;
			FP fP36 = default;
			FP fP15 = default;
			FP fP17 = default;
			FP fP3 = default;
			FP fP5 = default;
			FP fP6 = default;
			while (true)
			{
				FP fP63;
				FP fP64;
				FP fP65;
				FP fP33;
				FP fP40;
				FP fP41;
				FP fP42;
				FP fP30;
				FP fP32;
				FP fP70;
				FP fP71;
				FP fP53;
				FP fP55;
				FP fP57;
				FP fP24;
				FP fP26;
				FP fP21;
				FP fP23;
				switch (num)
				{
				case 43:
				{
					NumericComponent numericComponent = array[num2];
					fP11 = (fP11) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(134)));
					fP12 = (fP12) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Add((1094467435), (-1094467299)))));
					fP13 = (fP13) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Multiply((1745150515), (-995840429)))));
					fP8 = (fP8) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(135)));
					num2 += 1;
					goto IL_0104;
				}
				case 21:
					fP = (TSMath.Pow((fP69), (TSMath.Pow((fP46), (fP48))))) * ((FP)(-1985535247));
					goto IL_011c;
				case 6:
					fP63 = fP10;
					fP64 = fP9;
					fP65 = (((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(135))) / (fP8);
					goto IL_0b21;
				case 9:
					fP33 = (0);
					goto IL_0b33;
				case 42:
					num = ((num2 < array.Length) ? 43 : 23);
					continue;
				case 8:
				{
					FP fP67 = (fP50) + ((fP49) * (fP7));
					if (!(fP8) == ((0)))
					{
						fP68 = fP67;
						num = 10;
					}
					else
					{
						fP68 = fP67;
						num = 15;
					}
					continue;
				}
				case 20:
					fP47 = (fP61) + ((fP62) * (fP37));
					num = ((numericComponents.Length == 0) ? 17 : 13);
					continue;
				case 40:
					fP46 = (fP47) / (fP27);
					fP46 = TSMath.Max((fP46), (FP.Zero));
					fP48 = ((1)) / (fP29);
					num = ((!isWin) ? 35 : 21);
					continue;
				case 18:
					fP40 = fP20;
					fP41 = fP19;
					fP42 = (((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(136))) / (fP12);
					goto IL_0abd;
				case 29:
					fP30 = fP31;
					fP32 = (0);
					goto IL_0b5d;
				case 23:
					array = numericComponents;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e0;
				case 27:
					num = ((num2 >= array.Length) ? 41 : 34);
					continue;
				case 39:
					fP63 = fP10;
					fP64 = fP9;
					fP65 = (ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0b21;
				case 25:
					fP30 = fP31;
					fP32 = (((NumericComponent)(self)).GetFinalValue((ENumericId)(136))) / (fP12);
					goto IL_0b5d;
				case 10:
					fP70 = fP68;
					fP71 = (((NumericComponent)(self)).GetFinalValue((ENumericId)(135))) / (fP8);
					goto IL_0bb5;
				case 0:
				{
					FP fP72 = (fP39) + ((fP38) * (fP60));
					if (!(fP13) == ((0)))
					{
						fP22 = fP72;
						num = 3;
					}
					else
					{
						fP22 = fP72;
						num = 7;
					}
					continue;
				}
				case 35:
					fP = (TSMath.Pow((fP69), (TSMath.Pow((fP46), (fP48))))) * ((FP)(1065072305));
					goto IL_011c;
				case 17:
					fP27 = (ExprUtility.Multiply((-1691519837), (0)));
					goto IL_087c;
				case 14:
					fP = (1);
					goto IL_011c;
				case 15:
					fP70 = fP68;
					fP71 = (0);
					goto IL_0bb5;
				case 37:
					fP53 = fP54;
					fP55 = fP56;
					fP57 = (0);
					goto IL_0aef;
				case 32:
					if (numericComponents.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00d4;
				case 4:
					fP11 = (0);
					(0);
					fP12 = (0);
					fP13 = (0);
					fP8 = (ExprUtility.Multiply((-1691519837), (0)));
					fP47 = (0);
					fP27 = (ExprUtility.Multiply((-1691519837), (0)));
					fP = (ExprUtility.Multiply((-1691519837), (0)));
					fP28 = (0);
					fP18 = (FP)(-682786733);
					fP60 = (FP)(-1364698239);
					fP7 = (FP)(748112055);
					fP37 = (FP)(748112055);
					fP69 = (5);
					fP29 = (3);
					array = numericComponents;
					num2 = 0;
					goto IL_0104;
				case 34:
				{
					numericComponent2 = array[num2];
					FP fP66 = fP28;
					if (!(fP11) == ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						fP25 = fP66;
						num = 11;
					}
					else
					{
						fP25 = fP66;
						num = 36;
					}
					continue;
				}
				case 5:
				{
					FP fP58 = fP45;
					FP fP59 = (fP44) + ((fP43) * (fP60));
					if (!(fP13) == ((0)))
					{
						fP56 = fP59;
						fP54 = fP58;
						num = 2;
					}
					else
					{
						fP56 = fP59;
						fP54 = fP58;
						num = 37;
					}
					continue;
				}
				case 2:
					fP53 = fP54;
					fP55 = fP56;
					fP57 = (((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(137))) / (fP13);
					goto IL_0aef;
				case 11:
					fP24 = fP25;
					fP26 = (((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(134))) / (fP11);
					goto IL_0a8d;
				case 33:
				{
					FP fP51 = (fP52) * (fP18);
					if (!(fP12) == ((0)))
					{
						fP31 = fP51;
						num = 25;
					}
					else
					{
						fP31 = fP51;
						num = 29;
					}
					continue;
				}
				case 7:
					fP21 = fP22;
					fP23 = (0);
					goto IL_0b89;
				case 16:
					if (numericComponents != null)
					{
						num = 32;
						continue;
					}
					goto IL_00d4;
				case 31:
					fP40 = fP20;
					fP41 = fP19;
					fP42 = (0);
					goto IL_0abd;
				case 30:
					if ((fP27) != ((0)))
					{
						num = 38;
						continue;
					}
					goto IL_07f4;
				case 41:
					num = ((fP11) == ((0)) ? 9 : 28);
					continue;
				case 24:
					fP28 = (fP34) + ((fP35) + ((fP36) * (fP37)));
					num2 += 1;
					goto IL_00e0;
				case 28:
					fP33 = (((NumericComponent)(self)).GetFinalValue((ENumericId)(134))) / (fP11);
					goto IL_0b33;
				case 38:
					if ((fP29) != ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						num = 40;
						continue;
					}
					goto IL_07f4;
				case 13:
					fP27 = (fP28) / ((numericComponents.Length));
					goto IL_087c;
				case 26:
					return (ExprUtility.Multiply((-1691519837), (0)));
				case 36:
					fP24 = fP25;
					fP26 = (0);
					goto IL_0a8d;
				case 3:
					fP21 = fP22;
					fP23 = (((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Multiply((1745150515), (-995840429))))) / (fP13);
					goto IL_0b89;
				case 22:
				{
					FP fP14 = fP15;
					FP fP16 = (fP17) * (fP18);
					if (!(fP12) == ((ExprUtility.Multiply((-1691519837), (0)))))
					{
						fP19 = fP16;
						fP20 = fP14;
						num = 18;
					}
					else
					{
						fP19 = fP16;
						fP20 = fP14;
						num = 31;
					}
					continue;
				}
				case 1:
				{
					FP fP2 = fP3;
					FP fP4 = (fP5) + ((fP6) * (fP7));
					if (!(fP8) == ((0)))
					{
						fP9 = fP4;
						fP10 = fP2;
						num = 6;
					}
					else
					{
						fP9 = fP4;
						fP10 = fP2;
						num = 39;
					}
					continue;
				}
				case 12:
					{
						return (TSMath.Round(((fP) * ((10))))) / ((ExprUtility.Add((-201418147), (201418157))));
					}
					IL_0104:
					num = 42;
					continue;
					IL_00e0:
					num = 27;
					continue;
					IL_0b5d:
					fP38 = fP32;
					fP39 = fP30;
					num = 0;
					continue;
					IL_0abd:
					fP43 = fP42;
					fP44 = fP41;
					fP45 = fP40;
					num = 5;
					continue;
					IL_07f4:
					num = 14;
					continue;
					IL_0b89:
					fP49 = fP23;
					fP50 = fP21;
					num = 8;
					continue;
					IL_0b33:
					fP52 = fP33;
					num = 33;
					continue;
					IL_0a8d:
					fP17 = fP26;
					fP15 = fP24;
					num = 22;
					continue;
					IL_0b21:
					fP36 = fP65;
					fP35 = fP64;
					fP34 = fP63;
					num = 24;
					continue;
					IL_00d4:
					num = 26;
					continue;
					IL_0aef:
					fP6 = fP57;
					fP5 = fP55;
					fP3 = fP53;
					num = 1;
					continue;
					IL_087c:
					num = 30;
					continue;
					IL_011c:
					num = 12;
					continue;
					IL_0bb5:
					fP62 = fP71;
					fP61 = fP70;
					num = 20;
					continue;
				}
				break;
			}
			TraceRt.E2((454710164), (idx), (isWin ? 1 : 0));
			goto IL_0432;
		}

		public static FP 综合能力(this NumericComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_002d;
			IL_002d:
			num = 1;
			goto IL_0009;
			IL_0009:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (self != null)
					{
						goto IL_001e;
					}
					return FP.Zero;
				case 0:
				{
					FP fP = (3);
					FP fP2 = (0x23965891 ^ 597055631);
					FP fP3 = (0x23965891 ^ 597055631);
					FP fP4 = (500);
					FP fP5 = (175);
					FP fP6 = (175);
					FP fP7 = (ExprUtility.Xor((-89465560), (-89465465)));
					FP fP8 = (ExprUtility.Xor((-89465560), (-89465465)));
					FP fP9 = (60);
					FP fP10 = (85);
					FP fP11 = (330);
					FP fP12 = (170);
					FP fP13 = (110);
					FP fP14 = TSMath.Max((((NumericComponent)(self)).GetFinalValue((ENumericId)(11))), (FP.Zero));
					FP fP15 = TSMath.Max((((NumericComponent)(self)).GetFinalValue((ENumericId)(9))), (FP.Zero));
					FP fP16 = TSMath.Max((((NumericComponent)(self)).GetFinalValue((ENumericId)(94))), (FP.Zero));
					FP fP17 = TSMath.Clamp((((NumericComponent)(self)).GetFinalValue((ENumericId)(90))), (FP.Zero), (FP.One));
					FP fP18 = ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Add((-2053832094), (2053832183))));
					FP fP19 = ((NumericComponent)(self)).GetFinalValue((ENumericId)(88));
					FP fP20 = TSMath.Clamp((((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Multiply((961009273), (-355420265))))), (FP.Zero), (FP.One));
					FP fP21 = TSMath.Clamp((((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Add((1343776737), (-1343776723))))), (FP.Zero), (FP.One));
					FP fP22 = TSMath.Clamp((((NumericComponent)(self)).GetFinalValue((ENumericId)(537900291 ^ 0x200FB563))), (FP.Zero), (FP.One));
					FP fP23 = TSMath.Clamp((((NumericComponent)(self)).GetFinalValue((ENumericId)(0x7FE0CA88 ^ 2145438343))), (FP.Zero), (FP.One));
					FP fP24 = TSMath.Max((((NumericComponent)(self)).GetFinalValue((ENumericId)(102))), (FP.Zero));
					FP fP25 = TSMath.Max((((NumericComponent)(self)).GetFinalValue((ENumericId)(103))), (FP.Zero));
					FP fP26 = ((NumericComponent)(self)).GetFinalValue((ENumericId)(ExprUtility.Add((-1668372350), (1668372471))));
					FP fP27 = (((((((((((((fP14) * (fP)) + ((fP15) * (fP2))) + ((fP16) * (fP3))) + (((fP17) * (fP4)) * ((ExprUtility.Add((-2060908889), (2060908989)))))) + ((TSMath.Max(((fP18) - ((1))), (FP.Zero))) * (fP10))) + ((TSMath.Max((((1)) - (fP19)), (FP.Zero))) * (fP11))) + (((fP20) * ((100))) * (fP5))) + (((fP21) * ((100))) * (fP6))) + (((fP22) * ((ExprUtility.Add((-2060908889), (2060908989))))) * (fP7))) + (((fP23) * ((100))) * (fP8))) + ((fP24) * (fP12))) + ((fP25) * (fP13))) + (((TSMath.Max(((fP26) - ((ExprUtility.Xor((-2097817526), (-2097817525))))), (FP.Zero))) * ((100))) * (fP9));
					fP27 = TSMath.Max((fP27), (FP.Zero));
					return TSMath.Floor((TSMath.Pow((((271828)) / ((100000))), (TSMath.Pow((fP27), (((1)) / ((6))))))));
				}
				}
				break;
				IL_001e:
				num = 0;
			}
			TraceRt.E0((ExprUtility.Multiply((-117574911), (-385193529))));
			goto IL_002d;
		}

		public static void 意志发挥度(FP basePercent, FP willPower, out FP percent, out FP finalPercent)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					percent = ((FP)(-939803011)) + (((FP)(694727763)) * (TSMath.Ln(((willPower) / ((2400))))));
					goto IL_03af;
				case 1:
					percent = ((FP)(2138531164)) + (((willPower) - ((ExprUtility.Xor((1652877727), (1652877539))))) * ((FP)(-774568340)));
					goto IL_03af;
				case 13:
					percent = ((FP)(-318226239)) + (((willPower) - ((720))) * ((FP)(-1419447556)));
					goto IL_03af;
				case 8:
					num = ((willPower) <= ((540)) ? 1 : 10);
					continue;
				case 9:
					num = ((!(willPower) <= ((0x6284E99F ^ 1652877539))) ? 8 : 12);
					continue;
				case 10:
					num = ((willPower) <= ((720)) ? 17 : 11);
					continue;
				case 7:
					num = ((!(willPower) <= ((0x57E6F0EB ^ 1474754531))) ? 6 : 16);
					continue;
				case 17:
					percent = ((FP)(1531173877)) + (((willPower) - ((540))) * ((FP)(1125560060)));
					goto IL_03af;
				case 4:
					percent = ((((FP)(-1684186132)) * (willPower)) * (willPower)) + (((FP)(-1698538057)) * (willPower));
					goto IL_03af;
				case 14:
					percent = ((FP)(1810124723)) + (((FP)(1665642572)) * (TSMath.Ln(((willPower) / ((0x57E6F0EB ^ 1474754531))))));
					goto IL_03af;
				case 11:
					num = ((!(willPower) <= ((0x3508B6C7 ^ 889763139))) ? 7 : 13);
					continue;
				case 6:
					num = ((!(willPower) <= ((2400))) ? 0 : 14);
					continue;
				case 12:
					percent = ((FP)(-1364698239)) + (((willPower) - ((240))) * ((FP)(294090400)));
					goto IL_03af;
				case 15:
					percent = (0);
					goto IL_03af;
				case 16:
					percent = ((1)) + (((FP)(509591094)) * (TSMath.Ln(((willPower) / ((0x3508B6C7 ^ 889763139))))));
					goto IL_03af;
				case 2:
					num = ((!(willPower) <= ((240))) ? 9 : 4);
					continue;
				case 3:
					{
						finalPercent = (basePercent) + (percent);
						return;
					}
					IL_03af:
					num = 3;
					continue;
				}
				percent = (ExprUtility.Multiply((-1691519837), (0)));
				finalPercent = (1);
				num = ((!(willPower) <= ((0))) ? 2 : 15);
			}
		}

		private static Dictionary<ENumericId, Func<NumericComponent, FP>> CreateNumericBinderMap()
		{
			return new Dictionary<ENumericId, Func<NumericComponent, FP>>
			{
				{
					(ENumericId)(260),
					同接减伤
				},
				{
					(ENumericId)(95),
					会心率_Base
				},
				{
					(ENumericId)ExprUtility.Add((1343776737), (-1343776723)),
					闪避率_Base
				},
				{
					(ENumericId)(537900291 ^ 0x200FB563),
					破招率_Base
				},
				{
					(ENumericId)(0x7FE0CA88 ^ 2145438343),
					格挡率_Base
				},
				{
					(ENumericId)(10),
					初始最大队伍血量
				},
				{
					(ENumericId)(11),
					初始最大抗压值
				},
				{
					(ENumericId)98,
					初始最大援助值
				},
				{
					(ENumericId)(121),
					Curerate
				},
				{
					(ENumericId)ExprUtility.Add((-2053832094), (2053832183)),
					ManaGetRatio
				},
				{
					(ENumericId)ExprUtility.Add((-1630708005), (1630708093)),
					PositiveRatio
				},
				{
					(ENumericId)90,
					RealPenetrationRatio
				},
				{
					(ENumericId)(99),
					RealFocusPPAdd
				},
				{
					(ENumericId)9,
					基础攻击力
				},
				{
					(ENumericId)ExprUtility.Multiply((310342353), (1257113086)),
					基础防御力
				},
				{
					(ENumericId)106,
					基础穿防值
				},
				{
					(ENumericId)110,
					基础会心值
				},
				{
					(ENumericId)184,
					最终会心值
				},
				{
					(ENumericId)(112),
					基础闪避值
				},
				{
					(ENumericId)ExprUtility.Xor((-747224382), (-747224453)),
					最终闪避值
				},
				{
					(ENumericId)(116),
					基础破招值
				},
				{
					(ENumericId)187,
					最终破招值
				},
				{
					(ENumericId)(114),
					基础格挡值
				},
				{
					(ENumericId)186,
					最终格挡值
				}
			};
		}

		public static Func<NumericComponent, FP> GetNumericBinderMethod(ENumericId id)
		{
			return _numericBinderMap[id];
		}

		private static Dictionary<EExpression, Func<NumericMap, FP>> CreateFormulaBinderMap()
		{
			return new Dictionary<EExpression, Func<NumericMap, FP>>
			{
				{
					(EExpression)16,
					AttrTotalScore
				},
				{
					(EExpression)8,
					CombatDodgeProb
				},
				{
					(EExpression)9,
					CombatBlockProb
				},
				{
					(EExpression)ExprUtility.Multiply((-1698596379), (-1555418321)),
					CombatFocusProb
				},
				{
					(EExpression)(12),
					CombatCrushProb
				},
				{
					(EExpression)13,
					ManaRecover
				},
				{
					(EExpression)17,
					SkillManaRecover
				},
				{
					(EExpression)(14),
					PPCost
				},
				{
					(EExpression)(0x7FE0CA88 ^ 2145438343),
					AttackDamage
				},
				{
					(EExpression)ExprUtility.Xor((-2097817526), (-2097817525)),
					One
				},
				{
					(EExpression)2,
					PerformProb
				},
				{
					(EExpression)3,
					RoundPauseAPSelf
				},
				{
					(EExpression)(4),
					RoundPauseAPEnemy
				},
				{
					(EExpression)5,
					AsistDefProb
				},
				{
					(EExpression)6,
					ChangeAtkProb
				},
				{
					(EExpression)7,
					AsistAtkProb
				},
				{
					(EExpression)(10),
					AgainstResult
				}
			};
		}

		public static Func<NumericMap, FP> GetFormulaBinderMethod(EExpression id)
		{
			return _formulaBinderMap[id];
		}
	}
}
