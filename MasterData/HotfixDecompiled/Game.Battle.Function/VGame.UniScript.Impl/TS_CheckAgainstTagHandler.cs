namespace VGame.UniScript.Impl
{
	public class TS_CheckAgainstTagHandler : AFlowNodeHandler<TS_CheckAgainstTag>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_CheckAgainstTag flowNode;

			internal bool <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_0008;
				}
				goto IL_00d3;
				IL_00d3:
				num = 0;
				goto IL_0008;
				IL_0008:
				Unit unit = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((((Unit)(unit)).Type != (EEntityType)(4)) ? 3 : 5);
						continue;
					case 5:
						return (byte)(0) != 0;
					case 3:
						teamEntity = ((TeamComponent)(((Entity)(((Node)(flowNode)).Domain())).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
						goto IL_005c;
					case 0:
						unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
						teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
						if (unit != null)
						{
							num = 2;
							continue;
						}
						goto IL_005c;
					case 1:
						{
							BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(teamEntity)).Domain)).GetComponent<BattleScriptComponent>();
							return ((TeamEntity)(teamEntity)).GetTacticByRoundNum((((BattleScriptComponent)(battleScriptComponent)).CurRound)).type == ((ValueInput<EAgainstTag>)(flowNode.againstTag)).value;
						}
						IL_005c:
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((414052072));
				goto IL_00d3;
			}
		}

		public override void RegisterPorts(TS_CheckAgainstTag flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_009d;
			IL_009d:
			num = 4;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<EAgainstTag> valueInput2 = default;
			TS_CheckAgainstTag tS_CheckAgainstTag3 = default;
			TS_CheckAgainstTag tS_CheckAgainstTag = default;
			ValueOutput<bool> valueOutput = default;
			while (true)
			{
				TS_CheckAgainstTag tS_CheckAgainstTag2;
				ValueInput<EAgainstTag> valueInput;
				TS_CheckAgainstTag tS_CheckAgainstTag4;
				ValueOutput<bool> valueOutput2;
				switch (num)
				{
				case 4:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					tS_CheckAgainstTag2 = obj.flowNode;
					valueInput = ((FlowNode)(obj.flowNode)).AddValueInput<EAgainstTag>((string)("策略卡类型"), (string)("againstTag"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_CheckAgainstTag3 = tS_CheckAgainstTag2;
						num = 5;
						continue;
					}
					goto IL_0105;
				case 1:
					tS_CheckAgainstTag4 = tS_CheckAgainstTag;
					valueOutput2 = valueOutput;
					TraceRt.WO((valueOutput2), (230130781));
					goto IL_0121;
				case 0:
					tS_CheckAgainstTag3.againstTag = valueInput2;
					tS_CheckAgainstTag4 = obj.flowNode;
					valueOutput2 = ((FlowNode)(obj.flowNode)).AddValueOutput((string)("结果"), (ValueHandler<bool>)(new ValueHandler<bool>(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput = valueOutput2;
						tS_CheckAgainstTag = tS_CheckAgainstTag4;
						num = 1;
						continue;
					}
					goto IL_0121;
				case 5:
					tS_CheckAgainstTag2 = tS_CheckAgainstTag3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (2492570));
					goto IL_0105;
				case 2:
					{
						tS_CheckAgainstTag.result = valueOutput;
						return;
					}
					IL_0105:
					valueInput2 = valueInput;
					tS_CheckAgainstTag3 = tS_CheckAgainstTag2;
					num = 0;
					continue;
					IL_0121:
					valueOutput = valueOutput2;
					tS_CheckAgainstTag = tS_CheckAgainstTag4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((56101494));
			goto IL_009d;
		}
	}
}
