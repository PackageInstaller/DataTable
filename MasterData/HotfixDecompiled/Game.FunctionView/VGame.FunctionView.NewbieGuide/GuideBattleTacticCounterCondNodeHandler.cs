namespace VGame.FunctionView.NewbieGuide
{
	public class GuideBattleTacticCounterCondNodeHandler : AGuideFlowNodeHandler<GuideBattleTacticCounterCondNode>
	{
		protected override bool RegisterDefaultOutput => (byte)(0) != 0;

		protected override bool RegisterFailureOutput => (byte)(0) != 0;

		protected override void RegisterCustomPorts(GuideBattleTacticCounterCondNode node)
		{
			TraceRt.ViewEnter((142172890));
			FlowOutput output = ((FlowNode)(node)).AddFlowOutput((string)("true"), (string)(""));
			TraceRt.ViewExit();
			node.output = output;
			TraceRt.ViewEnter((127508817));
			FlowOutput failureOutput = ((FlowNode)(node)).AddFlowOutput((string)("false"), (string)(""));
			TraceRt.ViewExit();
			node.failureOutput = failureOutput;
		}

		protected override ETTask ExecAsync(Flow flow, GuideBattleTacticCounterCondNode node)
		{
			int num = 0;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				FlowOutput flowOutput3;
				switch (num)
				{
				default:
				{
					Scene scene = SceneUtil.FirstCurrentScene();
					TraceRt.ViewEnter((394002566));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					if (GuideBattleTacticCounterCondNodeHandler.IsNextRoundTacticCounter((BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						flowOutput3 = node.output;
						goto IL_007b;
					}
					num = 1;
					break;
				}
				case 1:
					flowOutput3 = node.failureOutput;
					goto IL_007b;
				case 2:
					{
						FlowOutput flowOutput = flowOutput2;
						((AGuideFlowNodeHandler<GuideBattleTacticCounterCondNode>)(this)).CallPort((flow), (GuideBattleTacticCounterCondNode)(node), (FlowOutput)(flowOutput));
						return ETTask.CompletedTask;
					}
					IL_007b:
					flowOutput2 = flowOutput3;
					num = 2;
					break;
				}
			}
		}

		private static bool IsNextRoundTacticCounter(BattleWorldSnapshot snapshot)
		{
			int num;
			if (snapshot != null)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_024e;
			IL_024e:
			num = 11;
			goto IL_000c;
			IL_000c:
			int num4 = default;
			ref BattleWorldTeam reference = default;
			int num3 = default;
			ref BattleWorldTeam reference2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((BattleWorldSnapshot)(snapshot)).MyTeamId == ((BattleWorldSnapshot)(snapshot)).OpponentTeamId)
					{
						break;
					}
					num = 8;
					continue;
				case 5:
					if (((BattleWorldSnapshot)(snapshot)).LocalEditing)
					{
						num = 0;
						continue;
					}
					break;
				case 11:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 0:
					if (((BattleWorldSnapshot)(snapshot)).CurRound >= 0)
					{
						num = 10;
						continue;
					}
					break;
				case 7:
					if (num4 < 0)
					{
						goto IL_01e3;
					}
					num = 14;
					continue;
				case 14:
					reference = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num3));
					reference2 = ref ((BattleWorldSnapshot)(snapshot)).TeamAt((num4));
					num2 = ((BattleWorldSnapshot)(snapshot)).CurRound;
					if (num2 < reference.TacticCount)
					{
						num = 4;
						continue;
					}
					goto IL_0272;
				case 13:
					return (byte)(0) != 0;
				case 1:
					if (((BattleWorldSnapshot)(snapshot)).MyTeamId != 0)
					{
						num = 2;
						continue;
					}
					break;
				default:
					if (!((BattleWorldSnapshot)(snapshot)).BattleEnd)
					{
						num = 5;
						continue;
					}
					break;
				case 10:
					if (((BattleWorldSnapshot)(snapshot)).CurRound < ((BattleWorldSnapshot)(snapshot)).RoundTotal)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					if (((BattleWorldSnapshot)(snapshot)).OpponentTeamId != 0)
					{
						num = 12;
						continue;
					}
					break;
				case 4:
					if (num2 < reference2.TacticCount)
					{
						num = 6;
						continue;
					}
					goto IL_0272;
				case 8:
					num3 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((((BattleWorldSnapshot)(snapshot)).MyTeamId));
					num4 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((((BattleWorldSnapshot)(snapshot)).OpponentTeamId));
					if (num3 >= 0)
					{
						num = 7;
						continue;
					}
					goto IL_01e3;
				case 6:
					{
						EAgainstTag eAgainstTag = ((BattleWorldSnapshot)(snapshot)).TacticInfoAt((ExprUtility.Add((reference.TacticStart), (num2)))).type;
						EAgainstTag eAgainstTag2 = ((BattleWorldSnapshot)(snapshot)).TacticInfoAt((ExprUtility.Add((reference2.TacticStart), (num2)))).type;
						return (BattleScriptComponentSystem.GetAgainstCounterValue((EAgainstTag)((int)eAgainstTag), (EAgainstTag)((int)eAgainstTag2))) > ((FP)(1));
					}
					IL_01e3:
					num = 13;
					continue;
					IL_0272:
					num = 9;
					continue;
				}
				break;
			}
			goto IL_024e;
		}
	}
}
