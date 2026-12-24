namespace VGame.UniScript.Impl
{
	public static class TS_TriggerSkillPerformSystem
	{
		public unsafe static void OnTriggerPSkill(this TS_TriggerSkillPerform flowNode, Evt_TriggerPSkillEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_009c;
			IL_009c:
			num = 9;
			goto IL_000b;
			IL_000b:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			PassiveSkillInstance passiveSkillInstance = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 5;
						continue;
					}
					return;
				case 6:
					if (((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).CheckAttrCondition())
					{
						num = 10;
						continue;
					}
					return;
				case 7:
					passiveSkillInstance = ((TS_TriggerSkillPerform)(flowNode)).ResolveStatOwner(out *(bool*)((UIntPtr)(&flag)));
					if (flag && passiveSkillInstance != null)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					if (flowNode.levels.Contains(((PassiveSkillInstance)(buffGraph.buff.ownerSkill)).level))
					{
						goto IL_013e;
					}
					return;
				case 5:
					if (argv.owner == buffGraph.buff.ownerSkill)
					{
						num = 4;
						continue;
					}
					return;
				case 10:
					num = ((flowNode.statPskillId != 0) ? 7 : 8);
					continue;
				case 2:
					if (((PassiveSkillInstance)(passiveSkillInstance)).CanUseCharge((-1)))
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					if (flowNode.bNeedLevel)
					{
						num = 0;
						continue;
					}
					goto IL_013e;
				case 1:
					((TS_TriggerSkillPerform)(flowNode)).TriggerPSkill((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 8:
					{
						((TS_TriggerSkillPerform)(flowNode)).TriggerPSkill((((byte)(1))) != 0);
						return;
					}
					IL_013e:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((188919257));
			goto IL_009c;
		}

		public static PassiveSkillInstance ResolveStatOwner(this TS_TriggerSkillPerform flowNode, out bool bOk)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000c;
			}
			goto IL_012a;
			IL_012a:
			num = 15;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity = default;
			Unit unit2 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform4 = default;
			int num4 = default;
			object obj5 = default;
			PassiveSkillInstance passiveSkillInstance2 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform = default;
			object obj6 = default;
			BattleScriptComponent battleScriptComponent = default;
			object obj3 = default;
			object obj7 = default;
			object obj8 = default;
			int num5 = default;
			Unit unit = default;
			while (true)
			{
				object obj9;
				TS_TriggerSkillPerform tS_TriggerSkillPerform2;
				PassiveSkillInstance passiveSkillInstance3;
				TS_TriggerSkillPerform tS_TriggerSkillPerform3;
				int num3;
				object obj2;
				object obj4;
				int num2;
				object obj;
				switch (num)
				{
				case 15:
					bOk = (byte)(1) != 0;
					if (flowNode.statPskillId == 0)
					{
						return null;
					}
					num = 9;
					continue;
				case 3:
					obj9 = ((TeamEntity)(teamEntity)).FindPSkillByID((((Unit)(unit2)).ConfigId), (flowNode.statPskillId));
					goto IL_0364;
				case 1:
					tS_TriggerSkillPerform4.bStatOwnerErrorLogged = (byte)num4 != 0;
					if (unit2 == null)
					{
						obj5 = "[Perform] 统计归属技能未装配在单位上, configId={0} psId={1}";
						num = 14;
					}
					else
					{
						obj5 = "[Perform] 统计归属技能未装配在单位上, configId={0} psId={1}";
						num = 18;
					}
					continue;
				case 8:
					tS_TriggerSkillPerform2 = flowNode;
					passiveSkillInstance3 = passiveSkillInstance2;
					if (TraceRt.On)
					{
						passiveSkillInstance = passiveSkillInstance3;
						tS_TriggerSkillPerform = tS_TriggerSkillPerform2;
						num = 10;
						continue;
					}
					goto IL_03ce;
				case 22:
					tS_TriggerSkillPerform3 = tS_TriggerSkillPerform4;
					num3 = TraceRt.WI((num4), (83390308));
					goto IL_0382;
				case 7:
					passiveSkillInstance2 = (PassiveSkillInstance)obj6;
					if (passiveSkillInstance2 != null)
					{
						num = 12;
						continue;
					}
					goto IL_00b3;
				case 21:
					obj2 = ((BattleScriptComponent)(battleScriptComponent)).GetTeam((Unit)(unit2));
					goto IL_0356;
				case 9:
					if (flowNode.resolvedStatOwner != null)
					{
						num = 6;
						continue;
					}
					goto IL_0275;
				case 18:
					obj4 = obj5;
					num2 = ((Unit)(unit2)).ConfigId;
					goto IL_03ae;
				case 6:
					if (!((Entity)(flowNode.resolvedStatOwner)).IsDisposed)
					{
						num = 0;
						continue;
					}
					goto IL_0275;
				case 16:
					teamEntity = (TeamEntity)obj3;
					if (teamEntity != null)
					{
						num = 3;
						continue;
					}
					obj9 = null;
					goto IL_0364;
				case 0:
					return flowNode.resolvedStatOwner;
				case 4:
					unit2 = (Unit)obj7;
					battleScriptComponent = ((Entity)(((Node)(flowNode)).GraphAgent<Entity>())).GetBattleScriptComponent();
					if (unit2 == null || battleScriptComponent == null)
					{
						obj2 = null;
						goto IL_0356;
					}
					num = 21;
					continue;
				case 19:
					Log.Error((string)(ZString.Format((string)(obj8), (num5), (flowNode.statPskillId))));
					goto IL_0180;
				case 20:
					tS_TriggerSkillPerform3 = flowNode;
					num3 = 1;
					if (TraceRt.On)
					{
						num4 = num3;
						tS_TriggerSkillPerform4 = tS_TriggerSkillPerform3;
						num = 22;
						continue;
					}
					goto IL_0382;
				case 17:
					obj = ((Unit)(unit)).RootUnit;
					goto IL_0348;
				case 10:
					tS_TriggerSkillPerform2 = tS_TriggerSkillPerform;
					passiveSkillInstance3 = passiveSkillInstance;
					TraceRt.WO((passiveSkillInstance3), (211580408));
					goto IL_03ce;
				case 11:
					bOk = (byte)(0) != 0;
					if (!flowNode.bStatOwnerErrorLogged)
					{
						num = 20;
						continue;
					}
					goto IL_0180;
				case 12:
					if (!((Entity)(passiveSkillInstance2)).IsDisposed)
					{
						num = 8;
						continue;
					}
					goto IL_00b3;
				case 14:
					obj4 = obj5;
					num2 = -1;
					goto IL_03ae;
				case 2:
					unit = ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0) as Unit;
					if (unit == null)
					{
						obj = null;
						goto IL_0348;
					}
					num = 17;
					continue;
				case 5:
					{
						tS_TriggerSkillPerform.resolvedStatOwner = passiveSkillInstance;
						return passiveSkillInstance2;
					}
					IL_0356:
					obj3 = obj2;
					num = 16;
					continue;
					IL_0348:
					obj7 = obj;
					num = 4;
					continue;
					IL_00b3:
					num = 11;
					continue;
					IL_0180:
					return null;
					IL_0382:
					num4 = num3;
					tS_TriggerSkillPerform4 = tS_TriggerSkillPerform3;
					num = 1;
					continue;
					IL_03ce:
					passiveSkillInstance = passiveSkillInstance3;
					tS_TriggerSkillPerform = tS_TriggerSkillPerform2;
					num = 5;
					continue;
					IL_03ae:
					num5 = num2;
					obj8 = obj4;
					num = 19;
					continue;
					IL_0364:
					obj6 = obj9;
					num = 7;
					continue;
					IL_0275:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((1576964082 ^ 0x5A76FABB));
			goto IL_012a;
		}

		public unsafe static void TriggerPSkill(this TS_TriggerSkillPerform flowNode, bool bFromEvent = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_00c2;
			IL_00c2:
			num = 10;
			goto IL_0009;
			IL_0009:
			VGame.Battle.Model.BuffGraph buffGraph = default;
			bool flag2 = default;
			BattleScriptComponent battleScriptComponent = default;
			PassiveSkillInstance passiveSkillInstance2 = default;
			BattleTurnInfo battleTurnInfo = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (buffGraph.buff.ownerSkill != null)
					{
						num = 8;
						continue;
					}
					goto IL_0084;
				case 1:
					flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_0175;
				case 10:
					battleScriptComponent = ((Entity)(((Node)(flowNode)).GraphAgent<Entity>())).GetBattleScriptComponent();
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					passiveSkillInstance2 = null;
					if (buffGraph != null)
					{
						num = 9;
						continue;
					}
					goto IL_0084;
				case 5:
					if (battleTurnInfo.performRegID == flowNode.regID)
					{
						return;
					}
					goto IL_012d;
				case 7:
					if (flowNode.regID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						continue;
					}
					goto IL_012d;
				case 0:
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo((((BattleScriptComponent)(battleScriptComponent)).GetCurTurn()));
					if (battleTurnInfo != null)
					{
						num = 7;
						continue;
					}
					goto IL_012d;
				case 8:
					passiveSkillInstance2 = buffGraph.buff.ownerSkill;
					goto IL_0084;
				case 2:
					if (flowNode.regID != -1)
					{
						return;
					}
					num = 6;
					continue;
				case 4:
					flag2 = (byte)(0) != 0;
					if (((BattleScriptComponent)(battleScriptComponent)).bFake)
					{
						if (!bFromEvent)
						{
							return;
						}
						num = 1;
						continue;
					}
					goto IL_0175;
				case 6:
					{
						PassiveSkillInstance passiveSkillInstance = ((TS_TriggerSkillPerform)(flowNode)).ResolveStatOwner(out *(bool*)((UIntPtr)(&flag)));
						((BattleScriptComponent)(battleScriptComponent)).RegisterPerformTrigger((Unit)(((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetRelativeEntity((((byte)(0))) != 0, (((byte)(0))) != 0) as Unit), (EPerformType)((int)flowNode.perform), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref flowNode.regID)), (PassiveSkillInstance)(passiveSkillInstance2), ((flag2 ? ((byte)1) : ((byte)0))) != 0, ((((ValueInput<bool>)(flowNode.ContinuePort)).value ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((((ValueInput<bool>)(flowNode.bIgnoreConditionPort)).value ? ((byte)1) : ((byte)0))) != 0, (PassiveSkillInstance)(passiveSkillInstance), ((flowNode.bSkipSkillUseCount ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
						((Node)(flowNode)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)("[Perform First Register] regID:"), (flowNode.regID));
						return;
					}
					IL_0084:
					num = 4;
					continue;
					IL_0175:
					num = 0;
					continue;
					IL_012d:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((200235522), (bFromEvent ? 1 : 0));
			goto IL_00c2;
		}

		public unsafe static void OnFireEvent(this TS_TriggerSkillPerform flowNode, Evt_PointEvent argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 22;
				goto IL_000c;
			}
			goto IL_00b9;
			IL_00b9:
			num = 12;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform2 = default;
			PassiveSkillInstance passiveSkillInstance = default;
			bool flag = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			BattleTurnInfo battleTurnInfo = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform5 = default;
			int num6 = default;
			BattleScriptComponent battleScriptComponent = default;
			TS_TriggerSkillPerform tS_TriggerSkillPerform4 = default;
			int num5 = default;
			while (true)
			{
				TS_TriggerSkillPerform tS_TriggerSkillPerform;
				int num2;
				TS_TriggerSkillPerform tS_TriggerSkillPerform6;
				int num7;
				TS_TriggerSkillPerform tS_TriggerSkillPerform3;
				int num4;
				switch (num)
				{
				case 10:
					tS_TriggerSkillPerform = flowNode;
					num2 = -1;
					if (TraceRt.On)
					{
						num3 = num2;
						tS_TriggerSkillPerform2 = tS_TriggerSkillPerform;
						num = 9;
						continue;
					}
					goto IL_05dd;
				case 17:
					passiveSkillInstance = ((TS_TriggerSkillPerform)(flowNode)).ResolveStatOwner(out *(bool*)((UIntPtr)(&flag)));
					if (flag)
					{
						if (passiveSkillInstance == null)
						{
							num = 18;
							continue;
						}
						goto IL_0330;
					}
					num = 24;
					continue;
				case 18:
					passiveSkillInstance = buffGraph.buff.ownerSkill;
					goto IL_0330;
				case 31:
					if (!TS_TriggerSkillPerformSystem.IsOwnPerformTurn((BattleTurnInfo)(battleTurnInfo), (flowNode.lastRegID)))
					{
						return;
					}
					num = 15;
					continue;
				case 29:
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Perform Atk Start] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.AttackStart)).Call((Flow.New));
					goto IL_016a;
				case 27:
					((PassiveSkillInstance)(passiveSkillInstance)).TryUseCharge((-1));
					goto IL_00fc;
				case 6:
					tS_TriggerSkillPerform5.lastRegID = num6;
					return;
				case 20:
					if (argv.EventID == BPDef.TurnStartEvtID)
					{
						num = 25;
						continue;
					}
					goto IL_0210;
				case 15:
					if (argv.EventID == BPDef.PreAttackStartEvtID)
					{
						num = 7;
						continue;
					}
					goto IL_00df;
				case 5:
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Perform Input Over] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.AtkInputOver)).Call((Flow.New));
					goto IL_0191;
				case 24:
					passiveSkillInstance = null;
					goto IL_0330;
				case 14:
					((PassiveSkillInstance)(passiveSkillInstance)).TryUseCharge((((ValueInput<int>)(flowNode.Value)).value));
					goto IL_00fc;
				case 4:
					tS_TriggerSkillPerform6 = tS_TriggerSkillPerform5;
					num7 = TraceRt.WI((num6), (332752478));
					goto IL_05fd;
				case 26:
					if (argv.EventID == BPDef.AttackEndEvtID)
					{
						num = 2;
						continue;
					}
					return;
				case 16:
					buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (buffGraph != null)
					{
						num = 17;
						continue;
					}
					goto IL_00fc;
				case 2:
					((Node)(flowNode)).LogInfo((BattleLogTag)(ExprUtility.Multiply((-875938825), (1760768908))), (string)("[Against Atk End] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.AttackEnd)).Call((Flow.New));
					tS_TriggerSkillPerform6 = flowNode;
					num7 = -1;
					if (TraceRt.On)
					{
						num6 = num7;
						tS_TriggerSkillPerform5 = tS_TriggerSkillPerform6;
						num = 4;
						continue;
					}
					goto IL_05fd;
				case 0:
					battleScriptComponent = ((Entity)(((ATargetScriptBase)(flowNode)).Owner<Entity>())).GetBattleScriptComponent();
					battleTurnInfo = ((BattleScriptComponent)(battleScriptComponent)).GetTurnInfo();
					if (battleTurnInfo != null)
					{
						num = 20;
						continue;
					}
					return;
				case 11:
					tS_TriggerSkillPerform2.regID = num3;
					goto IL_03e0;
				case 9:
					tS_TriggerSkillPerform = tS_TriggerSkillPerform2;
					num2 = TraceRt.WI((num3), (454209729));
					goto IL_05dd;
				case 25:
					if (TS_TriggerSkillPerformSystem.IsOwnPerformTurn((BattleTurnInfo)(battleTurnInfo), (flowNode.regID)))
					{
						num = 23;
						continue;
					}
					goto IL_0210;
				case 1:
					tS_TriggerSkillPerform4.lastRegID = num5;
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Perform Turn Start] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.TurnStart)).Call((Flow.New));
					goto IL_0210;
				case 23:
					tS_TriggerSkillPerform3 = flowNode;
					num4 = flowNode.regID;
					if (TraceRt.On)
					{
						num5 = num4;
						tS_TriggerSkillPerform4 = tS_TriggerSkillPerform3;
						num = 13;
						continue;
					}
					goto IL_05bd;
				case 30:
					num = ((!flowNode.bOverride) ? 27 : 14);
					continue;
				case 7:
					((Node)(flowNode)).LogInfo((BattleLogTag)(20), (string)("[Perform Pre Atk] regID:"), (flowNode.regID));
					((FlowOutput)(flowNode.PreAttackStart)).Call((Flow.New));
					goto IL_00df;
				case 12:
					if (flowNode.lastRegID == -1)
					{
						num = 3;
						continue;
					}
					goto IL_0176;
				case 13:
					tS_TriggerSkillPerform3 = tS_TriggerSkillPerform4;
					num4 = TraceRt.WI((num5), (415330739));
					goto IL_05bd;
				case 3:
					if (flowNode.regID == -1)
					{
						return;
					}
					goto IL_0176;
				case 8:
					if (argv.EventID == BPDef.AttackStartEvtID)
					{
						num = 21;
						continue;
					}
					goto IL_03e0;
				case 21:
					if (!((BattleScriptComponent)(battleScriptComponent)).HasTLPerformTrigger((flowNode.regID)))
					{
						num = 10;
						continue;
					}
					goto IL_03e0;
				case 19:
					if (argv.EventID == BPDef.AtkInputOverEvtID)
					{
						num = 5;
						continue;
					}
					goto IL_0191;
				case 28:
					{
						if (argv.EventID == BPDef.AttackStartEvtID)
						{
							num = 16;
							continue;
						}
						goto IL_016a;
					}
					IL_00df:
					num = 28;
					continue;
					IL_0210:
					num = 8;
					continue;
					IL_0176:
					num = 0;
					continue;
					IL_016a:
					num = 19;
					continue;
					IL_05bd:
					num5 = num4;
					tS_TriggerSkillPerform4 = tS_TriggerSkillPerform3;
					num = 1;
					continue;
					IL_03e0:
					num = 31;
					continue;
					IL_0330:
					if (passiveSkillInstance != null)
					{
						num = 30;
						continue;
					}
					goto IL_00fc;
					IL_05dd:
					num3 = num2;
					tS_TriggerSkillPerform2 = tS_TriggerSkillPerform;
					num = 11;
					continue;
					IL_05fd:
					num6 = num7;
					tS_TriggerSkillPerform5 = tS_TriggerSkillPerform6;
					num = 6;
					continue;
					IL_0191:
					num = 26;
					continue;
					IL_00fc:
					num = 29;
					continue;
				}
				break;
			}
			TraceRt.E0((357615719));
			goto IL_00b9;
		}

		private static bool IsOwnPerformTurn(BattleTurnInfo turnInfo, int regID)
		{
						goto __obf_state_2_default;
			__obf_state_2_default:
				if (((BattleTurnInfo)(turnInfo)).bPerform)
				{
					goto __obf_state_2_0;
				}
				goto IL_0049;
			__obf_state_2_0:
				if (regID != -1)
				{
					goto __obf_state_2_1;
				}
				goto IL_0049;
			__obf_state_2_1:
				return turnInfo.performRegID == regID;
			__obf_state_2_3:
				{
					return (byte)(0) != 0;
				}
			IL_0049:
				goto __obf_state_2_3;


		}
	}
}
