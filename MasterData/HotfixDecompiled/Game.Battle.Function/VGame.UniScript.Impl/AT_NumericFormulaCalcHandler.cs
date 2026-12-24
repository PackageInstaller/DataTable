namespace VGame.UniScript.Impl
{
	public class AT_NumericFormulaCalcHandler : ASimpleTaskHandler<AT_NumericFormulaCalc>
	{
		protected override void OnExecute(AT_NumericFormulaCalc task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_023d;
			IL_023d:
			num = 7;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			ENumericId result = default;
			object obj3 = default;
			string text = default;
			string[] array = default;
			TeamEntity teamEntity = default;
			Unit unit2 = default;
			while (true)
			{
				object obj2;
				object obj;
				switch (num)
				{
				case 15:
					((NumericComponent)(((Entity)(((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).GetComponent<NumericComponent>())).Set((ENumericId)((int)result), (FormulaEvaluator.Evaluate((Unit)(unit), (string)(task.Formula))));
					return;
				case 17:
					((NumericComponent)(((Entity)(obj3)).GetComponent<NumericComponent>())).Set((ENumericId)((int)result), (FormulaEvaluator.Evaluate((Unit)(unit), (string)(task.Formula))));
					return;
				case 11:
					obj2 = null;
					goto IL_040e;
				case 1:
					if (!(text == "etMain"))
					{
						return;
					}
					num = 14;
					continue;
				case 5:
					text = array[0];
					num = ((!(text == "self")) ? 10 : 3);
					continue;
				case 4:
					num = ((text == "steam") ? 15 : 0);
					continue;
				case 3:
					((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).Set((ENumericId)((int)result), (FormulaEvaluator.Evaluate((Unit)(unit), (string)(task.Formula))));
					return;
				case 2:
					obj = ((TeamEntity)(((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity)).GetCurMainMember();
					goto IL_03e4;
				case 18:
					((NumericComponent)(((Entity)(((TeamEntity)(((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).GetCurMainMember())).GetComponent<NumericComponent>())).Set((ENumericId)((int)result), (FormulaEvaluator.Evaluate((Unit)(unit), (string)(task.Formula))));
					return;
				case 13:
				{
					TeamEntity teamEntity2 = ((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit));
					if (teamEntity2 == null)
					{
						teamEntity = teamEntity2;
						num = 11;
					}
					else
					{
						teamEntity = teamEntity2;
						num = 8;
					}
					continue;
				}
				case 0:
					num = ((!(text == "eteam")) ? 9 : 6);
					continue;
				case 16:
					unit = unit2;
					array = task.Src.Split((char)(46), (StringSplitOptions)(0));
					if (!Enum.TryParse<ENumericId>(array[ExprUtility.Xor((-2097817526), (-2097817525))], out result))
					{
						return;
					}
					num = 5;
					continue;
				case 7:
					obj = ((Task)(task)).Agent<Entity>() as Unit;
					if (obj == null)
					{
						unit2 = (Unit)obj;
						num = 2;
						continue;
					}
					goto IL_03e4;
				case 9:
					num = ((text == "stMain") ? 18 : 1);
					continue;
				case 8:
					obj2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_040e;
				case 10:
					num = ((text == "enemy") ? 13 : 4);
					continue;
				case 6:
					((NumericComponent)(((Entity)(((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit)))).GetComponent<NumericComponent>())).Set((ENumericId)((int)result), (FormulaEvaluator.Evaluate((Unit)(unit), (string)(task.Formula))));
					return;
				case 14:
					{
						((NumericComponent)(((Entity)(((TeamEntity)(((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit)))).GetCurMainMember())).GetComponent<NumericComponent>())).Set((ENumericId)((int)result), (FormulaEvaluator.Evaluate((Unit)(unit), (string)(task.Formula))));
						return;
					}
					IL_03e4:
					unit2 = (Unit)obj;
					num = 16;
					continue;
					IL_040e:
					obj3 = obj2;
					num = 17;
					continue;
				}
				break;
			}
			TraceRt.E0((509144219));
			goto IL_023d;
		}
	}
}
