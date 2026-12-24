namespace VGame.Battle.Function
{
	public class TS_GetNoCharacterChessCntHandler : AFlowNodeHandler<TS_GetNoCharacterChessCnt>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_GetNoCharacterChessCnt flowNode;

			internal int <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_000b;
				}
				goto IL_00df;
				IL_00df:
				num = 2;
				goto IL_000b;
				IL_000b:
				Scene scene = default;
				Unit unit = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						scene = ((Node)(flowNode)).Domain();
						unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
						num = ((unit == null) ? 0 : 4);
						continue;
					case 4:
						if (((Unit)(unit)).Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 3;
							continue;
						}
						return -1;
					case 3:
						return ((TeamEntity)(((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit)))).GetChessCntOnDataSource();
					case 0:
						return ((TeamEntity)(((ATargetScriptBase)(flowNode)).Owner<TeamEntity>())).GetChessCntOnDataSource();
					}
					break;
				}
				TraceRt.E0((73052042));
				goto IL_00df;
			}

			internal int <RegisterPorts>b__1()
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_0073;
				IL_0073:
				num = 6;
				goto IL_000b;
				IL_000b:
				Scene scene = default;
				Unit unit = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					switch (num)
					{
					case 6:
						scene = ((Node)(flowNode)).Domain();
						unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
						teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
						if (unit != null)
						{
							num = 3;
							continue;
						}
						goto IL_00e3;
					case 4:
						teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
						goto IL_00e3;
					case 5:
						return ((TeamEntity)(teamEntity)).GetBattleConf().BuffChessCnt[(ECellBuff)100000];
					case 3:
						num = ((((Unit)(unit)).Type != (EEntityType)ExprUtility.Add((2018297415), (-2018297411))) ? 4 : 0);
						continue;
					case 0:
						return ExprUtility.Multiply((-1691519837), (0));
					case 1:
						{
							return 0;
						}
						IL_00e3:
						num = ((teamEntity != null) ? 5 : 1);
						continue;
					}
					break;
				}
				TraceRt.E0((151732428));
				goto IL_0073;
			}
		}

		public override void RegisterPorts(TS_GetNoCharacterChessCnt flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0025;
			IL_0025:
			num = 0;
			goto IL_0009;
			IL_0009:
			<>c__DisplayClass0_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					<>c__DisplayClass0_0 obj2 = obj;
					ECellBuff type = obj2.flowNode.buffTypeOutputs[num2];
					((FlowNode)(obj2.flowNode)).AddValueOutput((string)(obj2.flowNode.buffTypeOutputs[num2].ToString()), (ValueHandler<int>)((ValueHandler<int>)(() =>
					{
						int num3;
						if (TraceRt.On)
						{
							num3 = 5;
							goto IL_0008;
						}
						goto IL_0135;
						IL_0135:
						num3 = 7;
						goto IL_0008;
						IL_0008:
						TeamEntity teamEntity = default;
						Scene scene = default;
						Unit unit = default;
						while (true)
						{
							switch (num3)
							{
							case 1:
								return ((TeamEntity)(teamEntity)).GetBattleConf().BuffChessCnt[type];
							case 6:
								if (((TeamEntity)(teamEntity)).GetBattleConf().BuffChessCnt.ContainsKey(type))
								{
									num3 = 1;
									continue;
								}
								goto IL_00b8;
							case 7:
								scene = ((Node)(obj2.flowNode)).Domain();
								unit = ((ATargetScriptBase)(obj2.flowNode)).Owner<Unit>();
								teamEntity = ((ATargetScriptBase)(obj2.flowNode)).Owner<TeamEntity>();
								if (unit != null)
								{
									num3 = 0;
									continue;
								}
								goto IL_0086;
							case 3:
								teamEntity = ((TeamComponent)(((Entity)(scene)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
								goto IL_0086;
							case 4:
								return 0;
							case 0:
								num3 = ((((Unit)(unit)).Type != (EEntityType)(4)) ? 3 : 4);
								continue;
							case 2:
								{
									return 0;
								}
								IL_00b8:
								num3 = 2;
								continue;
								IL_0086:
								if (teamEntity != null)
								{
									num3 = 6;
									continue;
								}
								goto IL_00b8;
							}
							break;
						}
						TraceRt.E0((ExprUtility.Add((679852719), (-656003459))));
						goto IL_0135;
					})), (string)(""));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0160;
				}
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					((FlowNode)(obj.flowNode)).AddValueOutput((string)("Chess Cnt"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__0)), (string)(""));
					((FlowNode)(obj.flowNode)).AddValueOutput((string)("Buff Feature Cnt"), (ValueHandler<int>)(new ValueHandler<int>(obj.<RegisterPorts>b__1)), (string)(""));
					num2 = 0;
					goto IL_0160;
				case 3:
					{
						if (num2 < obj.flowNode.buffTypeOutputs.Count)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_0160:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((512761245));
			goto IL_0025;
		}
	}
}
