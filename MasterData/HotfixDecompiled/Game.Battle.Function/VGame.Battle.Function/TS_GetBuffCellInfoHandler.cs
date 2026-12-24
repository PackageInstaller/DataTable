namespace VGame.Battle.Function
{
	public class TS_GetBuffCellInfoHandler : AFlowNodeHandler<TS_GetBuffCellInfo>
	{
		public override void RegisterPorts(TS_GetBuffCellInfo flowNode)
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
				((FlowNode)(flowNode)).AddValueOutput((string)("心得卡数量"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 3;
						goto IL_000b;
					}
					goto IL_00fd;
					IL_00fd:
					num2 = 5;
					goto IL_000b;
					IL_000b:
					TeamEntity teamEntity = default;
					Scene scene = default;
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
							goto IL_016b;
						case 0:
							return 0;
						case 5:
							scene = ((Node)(flowNode)).Domain();
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
							if (unit != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_016b;
						case 7:
							return ((TeamEntity)(teamEntity)).GetBattleConf().BuffChessCnt[flowNode.Buff];
						case 4:
							num2 = ((((Unit)(unit)).Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 0);
							continue;
						case 6:
							if (((TeamEntity)(teamEntity)).GetBattleConf().BuffChessCnt.ContainsKey(flowNode.Buff))
							{
								num2 = 7;
								continue;
							}
							goto IL_006b;
						case 2:
							{
								return 0;
							}
							IL_016b:
							if (teamEntity != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_006b;
							IL_006b:
							num2 = 2;
							continue;
						}
						break;
					}
					TraceRt.E0((0x6112CB02 ^ 1918684923));
					goto IL_00fd;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("角色卡数量"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 5;
						goto IL_000b;
					}
					goto IL_004e;
					IL_004e:
					num2 = 3;
					goto IL_000b;
					IL_000b:
					Scene scene = default;
					Unit unit = default;
					TeamEntity teamEntity = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							scene = ((Node)(flowNode)).Domain();
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
							if (unit != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0056;
						case 7:
							return ExprUtility.Multiply((-1691519837), (0));
						case 2:
							if (((TeamEntity)(teamEntity)).GetBattleConf().BuffCharacterCnt.ContainsKey(flowNode.Buff))
							{
								num2 = 1;
								continue;
							}
							goto IL_0036;
						case 0:
							teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
							goto IL_0056;
						case 6:
							num2 = ((((Unit)(unit)).Type == (EEntityType)ExprUtility.Add((2018297415), (-2018297411))) ? 7 : 0);
							continue;
						case 1:
							return ((TeamEntity)(teamEntity)).GetBattleConf().BuffCharacterCnt[flowNode.Buff];
						case 4:
							{
								return 0;
							}
							IL_0036:
							num2 = 4;
							continue;
							IL_0056:
							if (teamEntity != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0036;
						}
						break;
					}
					TraceRt.E0((2996639));
					goto IL_004e;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("解锁格子数量"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 7;
						goto IL_000b;
					}
					goto IL_013e;
					IL_013e:
					num2 = 1;
					goto IL_000b;
					IL_000b:
					Unit unit = default;
					TeamEntity teamEntity = default;
					Scene scene = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num2 = ((((Unit)(unit)).Type == (EEntityType)(4)) ? 4 : 0);
							continue;
						case 0:
							teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
							goto IL_0139;
						case 5:
							return ((TeamEntity)(teamEntity)).GetBattleConf().BuffUnlockCnt[flowNode.Buff];
						case 4:
							return ExprUtility.Multiply((-1691519837), (0));
						case 1:
							scene = ((Node)(flowNode)).Domain();
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
							if (unit != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0139;
						case 6:
							if (((TeamEntity)(teamEntity)).GetBattleConf().BuffUnlockCnt.ContainsKey(flowNode.Buff))
							{
								num2 = 5;
								continue;
							}
							goto IL_0123;
						case 2:
							{
								return 0;
							}
							IL_0123:
							num2 = 2;
							continue;
							IL_0139:
							if (teamEntity != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0123;
						}
						break;
					}
					TraceRt.E0((403288574));
					goto IL_013e;
				})), (string)(""));
				((FlowNode)(flowNode)).AddValueOutput((string)("未解锁格子数量"), (ValueHandler<int>)((ValueHandler<int>)(() =>
				{
					int num2;
					if (TraceRt.On)
					{
						num2 = 1;
						goto IL_000b;
					}
					goto IL_0125;
					IL_0125:
					num2 = 2;
					goto IL_000b;
					IL_000b:
					TeamEntity teamEntity = default;
					Scene scene = default;
					Unit unit = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (((TeamEntity)(teamEntity)).GetBattleConf().BuffLockCnt.ContainsKey(flowNode.Buff))
							{
								num2 = 5;
								continue;
							}
							goto IL_010f;
						case 2:
							scene = ((Node)(flowNode)).Domain();
							unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
							teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
							if (unit != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0060;
						case 0:
							num2 = ((((Unit)(unit)).Type != (EEntityType)(4)) ? 6 : 4);
							continue;
						case 4:
							return ExprUtility.Multiply((-1691519837), (0));
						case 5:
							return ((TeamEntity)(teamEntity)).GetBattleConf().BuffLockCnt[flowNode.Buff];
						case 6:
							teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
							goto IL_0060;
						case 3:
							{
								return 0;
							}
							IL_0060:
							if (teamEntity != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_010f;
							IL_010f:
							num2 = 3;
							continue;
						}
						break;
					}
					TraceRt.E0((507366688));
					goto IL_0125;
				})), (string)(""));
				return;
			}
			TraceRt.E0((471924799));
			goto IL_0020;
		}
	}
}
