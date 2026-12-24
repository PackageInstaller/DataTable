namespace VGame.UniScript.Impl
{
	public static class TS_RegisterPerformSystem
	{
		public static void OnFireEvent(this TS_RegisterPerform flowNode, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_01d6;
			IL_01d6:
			num = 8;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent = default;
			BattleTurnInfo battleTurnInfo = default;
			int num7 = default;
			TS_RegisterPerform tS_RegisterPerform6 = default;
			TS_RegisterPerform tS_RegisterPerform = default;
			int num2 = default;
			TS_RegisterPerform tS_RegisterPerform4 = default;
			int num5 = default;
			while (true)
			{
				TS_RegisterPerform tS_RegisterPerform5;
				int num6;
				TS_RegisterPerform tS_RegisterPerform2;
				int num3;
				TS_RegisterPerform tS_RegisterPerform3;
				int num4;
				switch (num)
				{
				case 0:
					if (argv.EventID == BPDef.AttackStartEvtID)
					{
						num = 10;
						continue;
					}
					goto IL_0147;
				case 17:
					battleScriptComponent = ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetBattleScriptComponent();
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					if (battleTurnInfo == null)
					{
						return;
					}
					num = 9;
					continue;
				case 1:
					if (argv.EventID == BPDef.AttackStartEvtID)
					{
						num = 23;
						continue;
					}
					goto IL_0110;
				case 22:
					tS_RegisterPerform5 = flowNode;
					num6 = -1;
					if (TraceRt.On)
					{
						num7 = num6;
						tS_RegisterPerform6 = tS_RegisterPerform5;
						num = 4;
						continue;
					}
					goto IL_04a6;
				case 7:
					if (flowNode.lastRegID == -1)
					{
						return;
					}
					goto IL_02bb;
				case 24:
					tS_RegisterPerform2 = tS_RegisterPerform;
					num3 = TraceRt.WI((num2), (356312910));
					goto IL_04c4;
				case 19:
					if (argv.EventID == BPDef.AtkInputOverEvtID)
					{
						num = 14;
						continue;
					}
					goto IL_011b;
				case 18:
					tS_RegisterPerform6.regID = num7;
					goto IL_0110;
				case 10:
					((Node)(flowNode)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)("[Perform Atk Start] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.AttackStart)).Call((Flow.New));
					goto IL_0147;
				case 23:
					if (!((BattleScriptComponent)(battleScriptComponent)).HasTLPerformTrigger((flowNode.regID)))
					{
						num = 22;
						continue;
					}
					goto IL_0110;
				case 3:
					tS_RegisterPerform4.lastRegID = num5;
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Perform Turn Start] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.TurnStart)).Call((Flow.New));
					goto IL_044f;
				case 16:
					tS_RegisterPerform.lastRegID = num2;
					return;
				case 2:
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Perform Pre Atk] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.PreAttackStart)).Call((Flow.New));
					goto IL_009d;
				case 6:
					if (argv.EventID == BPDef.AttackEndEvtID)
					{
						num = 15;
						continue;
					}
					return;
				case 8:
					if (flowNode.regID == -1)
					{
						num = 7;
						continue;
					}
					goto IL_02bb;
				case 9:
					if (argv.EventID == BPDef.TurnStartEvtID)
					{
						num = 5;
						continue;
					}
					goto IL_044f;
				case 14:
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Perform Input Over] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.AtkInputOver)).Call((Flow.New));
					goto IL_011b;
				case 4:
					tS_RegisterPerform5 = tS_RegisterPerform6;
					num6 = TraceRt.WI((num7), (317616750));
					goto IL_04a6;
				case 15:
					((Node)(flowNode)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)("[Against Atk End] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.AttackEnd)).Call((Flow.New));
					tS_RegisterPerform2 = flowNode;
					num3 = -1;
					if (TraceRt.On)
					{
						num2 = num3;
						tS_RegisterPerform = tS_RegisterPerform2;
						num = 24;
						continue;
					}
					goto IL_04c4;
				case 5:
					if (TS_RegisterPerformSystem.IsOwnPerformTurn((BattleTurnInfo)(battleTurnInfo), (flowNode.regID)))
					{
						num = 20;
						continue;
					}
					goto IL_044f;
				case 12:
					if (argv.EventID == BPDef.PreAttackStartEvtID)
					{
						num = 2;
						continue;
					}
					goto IL_009d;
				case 20:
					tS_RegisterPerform3 = flowNode;
					num4 = flowNode.regID;
					if (TraceRt.On)
					{
						num5 = num4;
						tS_RegisterPerform4 = tS_RegisterPerform3;
						num = 21;
						continue;
					}
					goto IL_0489;
				case 21:
					tS_RegisterPerform3 = tS_RegisterPerform4;
					num4 = TraceRt.WI((num5), (241023453));
					goto IL_0489;
				case 13:
					{
						if (!TS_RegisterPerformSystem.IsOwnPerformTurn((BattleTurnInfo)(battleTurnInfo), (flowNode.lastRegID)))
						{
							return;
						}
						num = 12;
						continue;
					}
					IL_04c4:
					num2 = num3;
					tS_RegisterPerform = tS_RegisterPerform2;
					num = 16;
					continue;
					IL_0489:
					num5 = num4;
					tS_RegisterPerform4 = tS_RegisterPerform3;
					num = 3;
					continue;
					IL_02bb:
					num = 17;
					continue;
					IL_0147:
					num = 19;
					continue;
					IL_04a6:
					num7 = num6;
					tS_RegisterPerform6 = tS_RegisterPerform5;
					num = 18;
					continue;
					IL_009d:
					num = 0;
					continue;
					IL_044f:
					num = 1;
					continue;
					IL_0110:
					num = 13;
					continue;
					IL_011b:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((78737327));
			goto IL_01d6;
		}

		private static bool IsOwnPerformTurn(BattleTurnInfo turnInfo, int regID)
		{
						goto __obf_state_1_default;
			__obf_state_1_default:
				if (((BattleTurnInfo)(turnInfo)).bPerform)
				{
					goto __obf_state_1_0;
				}
				goto IL_0051;
			__obf_state_1_0:
				if (regID != -1)
				{
					goto __obf_state_1_1;
				}
				goto IL_0051;
			__obf_state_1_1:
				return turnInfo.performRegID == regID;
			__obf_state_1_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0051:
				goto __obf_state_1_3;


		}
	}
}
