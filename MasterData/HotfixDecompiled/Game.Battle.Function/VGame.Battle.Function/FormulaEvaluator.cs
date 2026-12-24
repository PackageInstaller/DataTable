namespace VGame.Battle.Function
{
	public class FormulaEvaluator
	{
		public static FP Evaluate(Unit unit, string formula)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				IEnumerator enumerator = ((Regex)(new Regex("\\{(\\w+)\\.(\\w+)\\}"))).Matches((string)(formula)).GetEnumerator();
				try
				{
					Match match = default;
					string text2 = default;
					string text = default;
					ENumericId result = default;
					while (true)
					{
						IL_00ab:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0071;
								}
								num = 1;
								continue;
							case 2:
								break;
							default:
								match = (Match)enumerator.Current;
								text2 = ((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value;
								text = ((Capture)(((GroupCollection)(((Match)(match)).Groups))[(2)])).Value;
								num = (Enum.TryParse<ENumericId>(text, out result) ? 2 : 3);
								continue;
							case 3:
								throw new ArgumentException("Unknown attribute: " + text);
							}
							FP fP = FormulaEvaluator.GetNumericValue((Unit)(unit), (string)(text2), (ENumericId)((int)result));
							formula = formula.Replace(((Capture)(match)).Value, fP.ToString());
							goto IL_00ab;
							continue;
							end_IL_0071:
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
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
				switch (0)
				{
				default:
				{
					FP result2 = CSharpExpression.Evaluate<FP>((string)(formula), (ITypeResolver)(null));
					Log.Error((string)(ZString.Concat((string)(formula), (string)(" 已过时，新版本通过FormulaBinder在代码中绑定"))));
					return result2;
				}
				}
			}
			}
			TraceRt.E0((474601530));
			goto IL_003a;
		}

		public static FP GetNumericValue(Unit unit, string entity, ENumericId nid)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_029e;
			IL_029e:
			num = 8;
			goto IL_000b;
			IL_000b:
			object obj = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					return ((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)((int)nid));
				case 5:
					num = ((!(entity == "eteam")) ? 11 : 15);
					continue;
				case 14:
					num = ((!(entity == "etMain")) ? 6 : 0);
					continue;
				case 16:
					return ((NumericComponent)(((Entity)(obj)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)((int)nid));
				case 9:
					num = ((!(entity == "steam")) ? 5 : 10);
					continue;
				case 0:
					return ((NumericComponent)(((Entity)(((TeamEntity)(((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit)))).GetCurMainMember())).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)((int)nid));
				case 12:
				{
					TeamEntity teamEntity2 = ((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit));
					if (teamEntity2 == null)
					{
						teamEntity = teamEntity2;
						num = 13;
					}
					else
					{
						teamEntity = teamEntity2;
						num = 3;
					}
					continue;
				}
				case 7:
					return ((NumericComponent)(((Entity)(((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).GetCurMainMember())).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)((int)nid));
				case 13:
					obj2 = null;
					goto IL_02e9;
				case 8:
					num = ((entity == "self") ? 4 : 1);
					continue;
				case 1:
					num = ((entity == "enemy") ? 12 : 9);
					continue;
				case 10:
					return ((NumericComponent)(((Entity)(((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)((int)nid));
				case 3:
					obj2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_02e9;
				case 15:
					return ((NumericComponent)(((Entity)(((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit)))).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)((int)nid));
				case 11:
					num = ((!(entity == "stMain")) ? 14 : 7);
					continue;
				case 6:
					{
						throw new ArgumentException("Unknown entity: " + entity);
					}
					IL_02e9:
					obj = obj2;
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E0((0x40F97C32 ^ 1176235707));
			goto IL_029e;
		}
	}
}
