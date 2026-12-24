namespace VGame.UniScript.Impl
{
	public class TS_CheckCounterAgainstTagHandler : AFlowNodeHandler<TS_CheckCounterAgainstTag>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public TS_CheckCounterAgainstTagHandler <>4__this;

			public TS_CheckCounterAgainstTag flowNode;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0063;
				IL_0063:
				num = 2;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						((FlowOutput)(flowNode.outTrue)).Call((f));
						return;
					case 2:
						num = ((!((TS_CheckCounterAgainstTagHandler)(<>4__this)).CheckCounterAgainstTag((TS_CheckCounterAgainstTag)(flowNode))) ? 3 : 1);
						continue;
					case 3:
						((FlowOutput)(flowNode.outFalse)).Call((f));
						return;
					}
					break;
				}
				TraceRt.E0((19939604));
				goto IL_0063;
			}
		}

		public override void RegisterPorts(TS_CheckCounterAgainstTag flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006a;
			IL_006a:
			num = 0;
			goto IL_0008;
			IL_0008:
			TS_CheckCounterAgainstTag tS_CheckCounterAgainstTag3 = default;
			FlowOutput flowOutput3 = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput = default;
			TS_CheckCounterAgainstTag tS_CheckCounterAgainstTag = default;
			while (true)
			{
				TS_CheckCounterAgainstTag tS_CheckCounterAgainstTag4;
				FlowOutput flowOutput4;
				TS_CheckCounterAgainstTag tS_CheckCounterAgainstTag2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 5:
					tS_CheckCounterAgainstTag3.outTrue = flowOutput3;
					tS_CheckCounterAgainstTag4 = obj.flowNode;
					flowOutput4 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput4;
						tS_CheckCounterAgainstTag = tS_CheckCounterAgainstTag4;
						num = 3;
						continue;
					}
					goto IL_0146;
				case 1:
					tS_CheckCounterAgainstTag2 = tS_CheckCounterAgainstTag3;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (ExprUtility.Add((1782664200), (-1613796729))));
					goto IL_012a;
				case 3:
					tS_CheckCounterAgainstTag4 = tS_CheckCounterAgainstTag;
					flowOutput4 = flowOutput;
					TraceRt.WO((flowOutput4), (ExprUtility.Multiply((2086754279), (-521779909))));
					goto IL_0146;
				case 0:
					obj = new <>c__DisplayClass0_0();
					obj.<>4__this = this;
					obj.flowNode = flowNode;
					tS_CheckCounterAgainstTag2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						tS_CheckCounterAgainstTag3 = tS_CheckCounterAgainstTag2;
						num = 1;
						continue;
					}
					goto IL_012a;
				case 4:
					{
						tS_CheckCounterAgainstTag.outFalse = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_0146:
					flowOutput = flowOutput4;
					tS_CheckCounterAgainstTag = tS_CheckCounterAgainstTag4;
					num = 4;
					continue;
					IL_012a:
					flowOutput3 = flowOutput2;
					tS_CheckCounterAgainstTag3 = tS_CheckCounterAgainstTag2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((1692015903 ^ 0x7F4A64E3));
			goto IL_006a;
		}

		private bool CheckCounterAgainstTag(TS_CheckCounterAgainstTag flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_006b;
			IL_006b:
			num = 3;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 5:
					teamEntity = ((TeamComponent)(((Entity)(((Node)(flowNode)).Domain())).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					goto IL_0074;
				case 3:
					unit = ((ATargetScriptBase)(flowNode)).Owner<Unit>();
					teamEntity = ((ATargetScriptBase)(flowNode)).Owner<TeamEntity>();
					if (unit != null)
					{
						num = 4;
						continue;
					}
					goto IL_0074;
				case 4:
					num = ((((Unit)(unit)).Type == (EEntityType)(4)) ? 2 : 5);
					continue;
				case 1:
					{
						BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(teamEntity)).Domain)).GetComponent<BattleScriptComponent>();
						TeamEntity teamEntity2 = ((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((TeamEntity)(teamEntity));
						int num2 = ((BattleScriptComponent)(battleScriptComponent)).CurRound;
						TacticInfo tacticInfo = ((TeamEntity)(teamEntity)).GetTacticByRoundNum((num2));
						TacticInfo tacticInfo2 = ((TeamEntity)(teamEntity2)).GetTacticByRoundNum((num2));
						return ((TS_CheckCounterAgainstTagHandler)(this)).CheckCounter((EAgainstTag)((int)tacticInfo.type), (EAgainstTag)((int)tacticInfo2.type));
					}
					IL_0074:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((62559200));
			goto IL_006b;
		}

		private bool CheckCounter(EAgainstTag mineTag, EAgainstTag enemyTag)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					return enemyTag == (EAgainstTag)3;
				case 1:
					return enemyTag == (EAgainstTag)2;
				case 4:
					return enemyTag == (EAgainstTag)ExprUtility.Add((2018297415), (-2018297411));
				case 2:
					return enemyTag == (EAgainstTag)(1);
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (mineTag - (1)) switch
				{
					EAgainstTag.Dodge => 1, 
					EAgainstTag.Focus => 2, 
					EAgainstTag.Nan => 3, 
					EAgainstTag.Block => 4, 
					_ => 0, 
				};
			}
		}
	}
}
