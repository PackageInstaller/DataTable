namespace VGame.UniScript.Impl
{
	public class GS_SkillHitBranchLogicHandler : AFlowNodeHandler<GS_SkillHitBranchLogic>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_SkillHitBranchLogic flowNode;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 11;
					goto IL_000c;
				}
				goto IL_0054;
				IL_0054:
				num = 14;
				goto IL_000c;
				IL_000c:
				cfg.action.EActionType eActionType = default;
				cfg.action.EActionType eActionType2 = default;
				Unit unit2 = default;
				Unit unit = default;
				Unit unit3 = default;
				ColliderComponent colliderComponent = default;
				while (true)
				{
					switch (num)
					{
					case 9:
						if (eActionType == (cfg.action.EActionType)(21))
						{
							num = 0;
							continue;
						}
						goto IL_011f;
					case 2:
						eActionType2 = ((FSMComponent)(((Entity)(unit2)).GetComponent<FSMComponent>())).CurrentLeafStateTag();
						if (eActionType2 != (cfg.action.EActionType)9)
						{
							num = 8;
							continue;
						}
						goto IL_0097;
					case 14:
						unit = ((Node)(flowNode)).GraphAgent<Unit>();
						num = ((unit != null) ? 3 : 12);
						continue;
					case 1:
						eActionType = ((FSMComponent)(((Entity)(unit3)).GetComponent<FSMComponent>())).CurrentLeafStateTag();
						if (eActionType != (cfg.action.EActionType)9)
						{
							num = 7;
							continue;
						}
						goto IL_023b;
					case 3:
						colliderComponent = ((Entity)(unit)).GetComponent<ColliderComponent>();
						if (((ColliderComponent)(colliderComponent)).GetLastCollideHitResult((EColliderCheckType)(2)))
						{
							num = 10;
							continue;
						}
						goto IL_0261;
					case 13:
						unit3 = GS_SkillHitBranchLogicHandler.GetEnemyUnit((Unit)(unit));
						if (unit3 != null)
						{
							num = 1;
							continue;
						}
						goto IL_011f;
					case 10:
						unit2 = GS_SkillHitBranchLogicHandler.GetEnemyUnit((Unit)(unit));
						if (unit2 != null)
						{
							num = 2;
							continue;
						}
						goto IL_0261;
					case 5:
						((FlowOutput)(flowNode.outDodged)).Call((f));
						return;
					case 8:
						if (eActionType2 == (cfg.action.EActionType)(21))
						{
							goto IL_0097;
						}
						goto IL_0261;
					case 7:
						if (eActionType != (cfg.action.EActionType)(21))
						{
							goto IL_011f;
						}
						goto IL_023b;
					case 6:
						if (((ColliderComponent)(colliderComponent)).GetLastCollideHitResult((EColliderCheckType)(1)))
						{
							num = 13;
							continue;
						}
						goto IL_011f;
					case 12:
						((FlowOutput)(flowNode.outHit)).Call((f));
						return;
					case 0:
						((FlowOutput)(flowNode.outParried)).Call((f));
						return;
					case 4:
						{
							((FlowOutput)(flowNode.outHit)).Call((f));
							return;
						}
						IL_0097:
						num = 5;
						continue;
						IL_0261:
						num = 6;
						continue;
						IL_011f:
						num = 4;
						continue;
						IL_023b:
						num = 9;
						continue;
					}
					break;
				}
				TraceRt.E0((98475725));
				goto IL_0054;
			}
		}

		public override void RegisterPorts(GS_SkillHitBranchLogic flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_016a;
			IL_016a:
			num = 5;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput3 = default;
			GS_SkillHitBranchLogic gS_SkillHitBranchLogic3 = default;
			GS_SkillHitBranchLogic gS_SkillHitBranchLogic5 = default;
			FlowOutput flowOutput5 = default;
			FlowOutput flowOutput = default;
			GS_SkillHitBranchLogic gS_SkillHitBranchLogic = default;
			while (true)
			{
				GS_SkillHitBranchLogic gS_SkillHitBranchLogic2;
				FlowOutput flowOutput2;
				GS_SkillHitBranchLogic gS_SkillHitBranchLogic6;
				FlowOutput flowOutput6;
				GS_SkillHitBranchLogic gS_SkillHitBranchLogic4;
				FlowOutput flowOutput4;
				switch (num)
				{
				case 5:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					gS_SkillHitBranchLogic2 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("命中"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						gS_SkillHitBranchLogic3 = gS_SkillHitBranchLogic2;
						num = 0;
						continue;
					}
					goto IL_0182;
				case 4:
					gS_SkillHitBranchLogic6 = gS_SkillHitBranchLogic5;
					flowOutput6 = flowOutput5;
					TraceRt.WO((flowOutput6), (ExprUtility.Add((-1571909235), (1870803533))));
					goto IL_019e;
				case 1:
					gS_SkillHitBranchLogic3.outHit = flowOutput3;
					gS_SkillHitBranchLogic6 = obj.flowNode;
					flowOutput6 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("被拼刀"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput5 = flowOutput6;
						gS_SkillHitBranchLogic5 = gS_SkillHitBranchLogic6;
						num = 4;
						continue;
					}
					goto IL_019e;
				case 2:
					gS_SkillHitBranchLogic5.outParried = flowOutput5;
					gS_SkillHitBranchLogic4 = obj.flowNode;
					flowOutput4 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("被闪避"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput4;
						gS_SkillHitBranchLogic = gS_SkillHitBranchLogic4;
						num = 6;
						continue;
					}
					goto IL_01bc;
				case 6:
					gS_SkillHitBranchLogic4 = gS_SkillHitBranchLogic;
					flowOutput4 = flowOutput;
					TraceRt.WO((flowOutput4), (462627879));
					goto IL_01bc;
				case 0:
					gS_SkillHitBranchLogic2 = gS_SkillHitBranchLogic3;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (108128475));
					goto IL_0182;
				case 3:
					{
						gS_SkillHitBranchLogic.outDodged = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_01bc:
					flowOutput = flowOutput4;
					gS_SkillHitBranchLogic = gS_SkillHitBranchLogic4;
					num = 3;
					continue;
					IL_0182:
					flowOutput3 = flowOutput2;
					gS_SkillHitBranchLogic3 = gS_SkillHitBranchLogic2;
					num = 1;
					continue;
					IL_019e:
					flowOutput5 = flowOutput6;
					gS_SkillHitBranchLogic5 = gS_SkillHitBranchLogic6;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((483534706));
			goto IL_016a;
		}

		private static Unit GetEnemyUnit(Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00bb;
			IL_00bb:
			num = 0;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity3 = default;
			BattleScriptComponent battleScriptComponent = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					teamEntity3 = ((TeamComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<TeamComponent>())).GetTeamByUnit((Unit)(unit));
					if (teamEntity3 == null)
					{
						return null;
					}
					num = 1;
					continue;
				case 0:
					battleScriptComponent = ((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent == null)
					{
						return null;
					}
					num = 3;
					continue;
				case 1:
				{
					TeamEntity teamEntity2 = ((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((TeamEntity)(teamEntity3));
					if (teamEntity2 == null)
					{
						teamEntity = teamEntity2;
						num = 4;
					}
					else
					{
						teamEntity = teamEntity2;
						num = 5;
					}
					continue;
				}
				case 4:
					return null;
				case 5:
					return ((TeamEntity)(teamEntity)).GetCurMainMember();
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((1926875779), (2108620899))));
			goto IL_00bb;
		}
	}
}
