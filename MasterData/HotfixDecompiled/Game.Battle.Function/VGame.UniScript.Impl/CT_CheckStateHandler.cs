namespace VGame.UniScript.Impl
{
	public class CT_CheckStateHandler : AConditionTaskHandler<CT_CheckState>
	{
		protected override bool OnCheck(CT_CheckState task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_002b;
			IL_002b:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				string text = "";
				List<cfg.action.EActionType>.Enumerator enumerator = task.StateList.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0075:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0062;
							}
							text += ZString.Concat((string)(enumerator.Current.ToString()), (string)(" "));
							goto IL_0075;
							continue;
							end_IL_0062:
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
				num = 4;
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						unit = ((TeamEntity)(((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).GetOtherTeam((Unit)(unit)))).GetCurMainMember();
						goto IL_0119;
					case 1:
						if (task.Target == (ECheckUnitTarget)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							num = 3;
							break;
						}
						goto IL_0119;
					default:
						unit = ((Task)(task)).Agent<Unit>();
						num = ((unit != null) ? 1 : 0);
						break;
					case 2:
					{
						FSMComponent fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
						return task.StateList.Contains(((FSMComponent)(fSMComponent)).CurrentLeafStateTag());
					}
					case 0:
						{
							return (byte)(0) != 0;
						}
						IL_0119:
						num = 2;
						break;
					}
				}
			}
			}
			TraceRt.E0((65832676));
			goto IL_002b;
		}
	}
}
