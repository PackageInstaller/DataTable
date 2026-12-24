namespace VGame.UniScript.Impl
{
	public static class TS_TriggerAgainstSystem
	{
		public static void OnFireEvent(this TS_TriggerAgainst flowNode, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0169;
			IL_0169:
			num = 19;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			BattleTurnInfo battleTurnInfo = default;
			int num3 = default;
			TS_TriggerAgainst tS_TriggerAgainst2 = default;
			TS_TriggerAgainst tS_TriggerAgainst4 = default;
			int num5 = default;
			while (true)
			{
				TS_TriggerAgainst tS_TriggerAgainst;
				int num2;
				TS_TriggerAgainst tS_TriggerAgainst3;
				int num4;
				switch (num)
				{
				case 16:
					if (argv.EventID == BPDef.AttackStartEvtID)
					{
						num = 17;
						continue;
					}
					goto IL_01fc;
				case 10:
					battleScriptComponent = ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetBattleScriptComponent();
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					if (battleTurnInfo == null)
					{
						return;
					}
					num = 5;
					continue;
				case 13:
					((Node)(flowNode)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)("[TriggerAgainst Fail] regID:"), (flowNode.regID));
					tS_TriggerAgainst = flowNode;
					num2 = -1;
					if (TraceRt.On)
					{
						num3 = num2;
						tS_TriggerAgainst2 = tS_TriggerAgainst;
						num = 15;
						continue;
					}
					goto IL_0433;
				case 2:
					if (battleTurnInfo.performRegID != flowNode.regID)
					{
						return;
					}
					num = 12;
					continue;
				case 0:
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Against Pre Atk] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.PreAttackStart)).Call((Flow.New));
					goto IL_006a;
				case 20:
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Against Input Over] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.AtkInputOver)).Call((Flow.New));
					goto IL_03f0;
				case 17:
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Against Atk Start] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.AttackStart)).Call((Flow.New));
					goto IL_01fc;
				case 14:
					tS_TriggerAgainst4.regID = num5;
					((FlowOutput)(flowNode.AttackEnd)).Call((Flow.New));
					return;
				case 12:
					if (argv.EventID == BPDef.PreAttackStartEvtID)
					{
						num = 0;
						continue;
					}
					goto IL_006a;
				case 1:
					tS_TriggerAgainst2.regID = num3;
					((FlowOutput)(flowNode.Fail)).Call((Flow.New));
					goto IL_03c4;
				case 19:
					if (flowNode.regID != -1)
					{
						num = 10;
						continue;
					}
					return;
				case 7:
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Against Atk End] regID:"), (flowNode.regID));
					tS_TriggerAgainst3 = flowNode;
					num4 = -1;
					if (TraceRt.On)
					{
						num5 = num4;
						tS_TriggerAgainst4 = tS_TriggerAgainst3;
						num = 9;
						continue;
					}
					goto IL_0450;
				case 18:
					if (argv.EventID == BPDef.AtkInputOverEvtID)
					{
						num = 20;
						continue;
					}
					goto IL_03f0;
				case 9:
					tS_TriggerAgainst3 = tS_TriggerAgainst4;
					num4 = TraceRt.WI((num5), (258820323));
					goto IL_0450;
				case 3:
					num = ((battleTurnInfo.performRegID == flowNode.regID) ? 11 : 8);
					continue;
				case 15:
					tS_TriggerAgainst = tS_TriggerAgainst2;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((188256304), (-32653529))));
					goto IL_0433;
				case 11:
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Against Turn Start] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.TurnStart)).Call((Flow.New));
					goto IL_03c4;
				case 5:
					if (argv.EventID == BPDef.TurnStartEvtID)
					{
						num = 3;
						continue;
					}
					goto IL_03c4;
				case 6:
					if (argv.EventID == BPDef.AttackEndEvtID)
					{
						num = 7;
						continue;
					}
					return;
				case 8:
					{
						if (!((BattleScriptComponent)(battleScriptComponent)).HasTLPerformTrigger((flowNode.regID)))
						{
							num = 13;
							continue;
						}
						goto IL_03c4;
					}
					IL_03f0:
					num = 6;
					continue;
					IL_006a:
					num = 16;
					continue;
					IL_01fc:
					num = 18;
					continue;
					IL_0450:
					num5 = num4;
					tS_TriggerAgainst4 = tS_TriggerAgainst3;
					num = 14;
					continue;
					IL_0433:
					num3 = num2;
					tS_TriggerAgainst2 = tS_TriggerAgainst;
					num = 1;
					continue;
					IL_03c4:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((51481337));
			goto IL_0169;
		}
	}
}
