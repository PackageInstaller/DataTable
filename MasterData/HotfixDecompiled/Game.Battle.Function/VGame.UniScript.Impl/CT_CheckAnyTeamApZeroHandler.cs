namespace VGame.UniScript.Impl
{
	public class CT_CheckAnyTeamApZeroHandler : AConditionTaskHandler<CT_CheckAnyTeamApZero>
	{
		protected override bool OnCheck(CT_CheckAnyTeamApZero task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0045;
			IL_0045:
			num = 0;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 3;
						continue;
					}
					goto IL_0167;
				case 3:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						num = 1;
						continue;
					}
					goto IL_0167;
				case 1:
					{
						List<TeamEntity>.Enumerator enumerator = ((BattleScriptComponent)(battleScriptComponent)).BattleTeamList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0114:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00c6;
										}
										num = 2;
										continue;
									case 1:
										return (byte)(1) != 0;
									}
									if (((TeamEntity)(enumerator.Current)).GetAp() == 0)
									{
										num = 1;
										continue;
									}
									goto IL_0114;
									continue;
									end_IL_00c6:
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
						goto IL_0167;
					}
					IL_0167:
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				break;
			}
			TraceRt.E0((491329078));
			goto IL_0045;
		}
	}
}
