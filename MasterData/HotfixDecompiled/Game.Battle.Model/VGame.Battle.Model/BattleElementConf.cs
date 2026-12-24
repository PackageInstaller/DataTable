namespace VGame.Battle.Model
{
	public class BattleElementConf
	{
		public PassiveSkillInfo skill;

		public BlackboardSource extraArgs;

		public BattleElementConf()
		{
			extraArgs = new BlackboardSource();
		}

		public unsafe BattleElementConf(IBlackboard _extraArgs, PassiveSkillInfo newSkill, cfg.passiveSkill.PassiveSkill conf, FP TotalCost)
		{
			int num = 1;
			cfg.passiveSkill.CInsightCardLogicCurve cInsightCardLogicCurve = default;
			cfg.common.BParam current = default;
			int num2 = default;
			int index = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					extraArgs = new BlackboardSource();
					((IBlackboard)(extraArgs)).OverwriteFromWithHead((IBlackboard)(_extraArgs), (string)("v_"));
					skill = newSkill;
					if (skill.sourceType == (EPSkillSourceType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						break;
					}
					return;
				case 0:
				{
					List<cfg.common.BParam>.Enumerator enumerator = ((cfg.buff.BuffGraph)(((cfg.passiveSkill.PassiveSkill)(conf)).GraphId)).Args.GetEnumerator();
					try
					{
						while (true)
						{
							num = 6;
							while (true)
							{
								switch (num)
								{
								case 7:
								{
									int num4 = ((cfg.common.BInt)(((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).Values[((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).Values.Count - (1)] as cfg.common.BInt)).Value;
									((IBlackboard)(extraArgs)).SetVariableValue((string)(((cfg.common.BParam)(current)).Name), (num4));
									break;
								}
								case 3:
									num = ((current is cfg.common.BFP) ? 4 : 9);
									continue;
								case 6:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									return;
								default:
									current = enumerator.Current;
									cInsightCardLogicCurve = ((cfg.passiveSkill.TBInsightCardLogicCurve)(((Tables)(CfgManager.tables)).TBInsightCardLogicCurve)).Get((((cfg.passiveSkill.PassiveSkill)(conf)).Id), (string)(((cfg.common.BParam)(current)).Name));
									if (cInsightCardLogicCurve != null)
									{
										num = 8;
										continue;
									}
									break;
								case 9:
									if (!(current is cfg.common.BInt))
									{
										break;
									}
									num = 7;
									continue;
								case 1:
									if (!(current is cfg.common.BInt))
									{
										break;
									}
									num = 2;
									continue;
								case 10:
								{
									FP fP5 = TSMath.Lerp((((cfg.common.BFP)(((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).Values[num2] as cfg.common.BFP)).Value), (((cfg.common.BFP)(((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).Values[index] as cfg.common.BFP)).Value), ((fP2) - ((FP)(num2))));
									((IBlackboard)(extraArgs)).SetVariableValue((string)(((cfg.common.BParam)(current)).Name), (fP5));
									break;
								}
								case 4:
								{
									FP fP4 = ((cfg.common.BFP)(((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).Values[((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).Values.Count - (1)] as cfg.common.BFP)).Value;
									((IBlackboard)(extraArgs)).SetVariableValue((string)(((cfg.common.BParam)(current)).Name), (fP4));
									break;
								}
								case 8:
								{
									FP fP3 = (FP)(((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).Step);
									fP2 = (TotalCost) / (fP3);
									num = ((fP2) >= ((FP)(((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).Values.Count - (1))) ? 3 : 0);
									continue;
								}
								case 0:
									num2 = TSMath.FloorToInt((fP2));
									index = TSMath.CeilToInt((fP2));
									num = ((current is cfg.common.BFP) ? 10 : 1);
									continue;
								case 2:
								{
									FP fP = TSMath.Lerp(((FP)(((cfg.common.BInt)(((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).Values[num2] as cfg.common.BInt)).Value)), ((FP)(((cfg.common.BInt)(((cfg.passiveSkill.CInsightCardLogicCurve)(cInsightCardLogicCurve)).Values[index] as cfg.common.BInt)).Value)), ((fP2) - ((FP)(num2))));
									int num3 = ((FP*)((nint)(&fP)))->AsInt();
									((IBlackboard)(extraArgs)).SetVariableValue((string)(((cfg.common.BParam)(current)).Name), (num3));
									break;
								}
								}
								break;
							}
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
				}
				}
				num = 0;
			}
		}
	}
}
