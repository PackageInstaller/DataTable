namespace VGame.UniScript.Impl
{
	public class GS_IsEnemyHandler : AFlowNodeHandler<GS_IsEnemy>
	{
		public override void RegisterPorts(GS_IsEnemy self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0090;
			IL_0090:
			num = 7;
			goto IL_0008;
			IL_0008:
			GS_IsEnemy gS_IsEnemy4 = default;
			ValueInput<Entity> valueInput = default;
			GS_IsEnemy gS_IsEnemy = default;
			FlowOutput flowOutput = default;
			GS_IsEnemy gS_IsEnemy2 = default;
			FlowOutput flowOutput2 = default;
			while (true)
			{
				GS_IsEnemy gS_IsEnemy6;
				ValueInput<Entity> valueInput2;
				GS_IsEnemy gS_IsEnemy3;
				FlowOutput flowOutput3;
				GS_IsEnemy gS_IsEnemy5;
				FlowOutput flowOutput4;
				switch (num)
				{
				case 5:
					gS_IsEnemy6 = gS_IsEnemy4;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (0xDD39472 ^ 338261179));
					goto IL_0137;
				case 3:
					gS_IsEnemy3 = gS_IsEnemy;
					flowOutput3 = flowOutput;
					TraceRt.WO((flowOutput3), (115576637));
					goto IL_016f;
				case 1:
					gS_IsEnemy5 = gS_IsEnemy2;
					flowOutput4 = flowOutput2;
					TraceRt.WO((flowOutput4), (245767017));
					goto IL_0152;
				case 7:
					gS_IsEnemy6 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<Entity>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_IsEnemy4 = gS_IsEnemy6;
						num = 5;
						continue;
					}
					goto IL_0137;
				case 4:
					gS_IsEnemy4.owner = valueInput;
					gS_IsEnemy5 = self;
					flowOutput4 = ((FlowNode)(self)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput4;
						gS_IsEnemy2 = gS_IsEnemy5;
						num = 1;
						continue;
					}
					goto IL_0152;
				case 0:
					gS_IsEnemy2.outTrue = flowOutput2;
					gS_IsEnemy3 = self;
					flowOutput3 = ((FlowNode)(self)).AddFlowOutput((string)("False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput3;
						gS_IsEnemy = gS_IsEnemy3;
						num = 3;
						continue;
					}
					goto IL_016f;
				case 6:
					{
						gS_IsEnemy.outFalse = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_016f:
					flowOutput = flowOutput3;
					gS_IsEnemy = gS_IsEnemy3;
					num = 6;
					continue;
					IL_0137:
					valueInput = valueInput2;
					gS_IsEnemy4 = gS_IsEnemy6;
					num = 4;
					continue;
					IL_0152:
					flowOutput2 = flowOutput4;
					gS_IsEnemy2 = gS_IsEnemy5;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((531764014));
			goto IL_0090;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00c2;
			IL_00c2:
			num = 4;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity2 = default;
			TeamEntity teamEntity = default;
			Entity entity = default;
			TeamComponent teamComponent = default;
			BattleScriptComponent battleScriptComponent = default;
			Entity entity2 = default;
			GS_IsEnemy gS_IsEnemy = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 2:
					num2 = ((((teamEntity2 == teamEntity) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01b0;
				case 0:
					teamEntity = GS_IsEnemyHandler.GetOwnerTeam((Entity)(entity), (TeamComponent)(teamComponent), (BattleScriptComponent)(battleScriptComponent));
					teamEntity2 = GS_IsEnemyHandler.GetOwnerTeam((Entity)(entity2), (TeamComponent)(teamComponent), (BattleScriptComponent)(battleScriptComponent));
					num = ((teamEntity2 == null || teamEntity == null) ? 8 : 2);
					continue;
				case 8:
					num2 = 0;
					goto IL_01b0;
				case 1:
					((FlowOutput)(gS_IsEnemy.outTrue)).Call((f));
					return;
				case 6:
					num = ((num3 == 0) ? 7 : 1);
					continue;
				case 3:
					((FlowOutput)(gS_IsEnemy.outFalse)).Call((f));
					return;
				case 4:
				{
					gS_IsEnemy = ((Flow*)((nint)(&f)))->node as GS_IsEnemy;
					entity = ((ValueInput<Entity>)(gS_IsEnemy.owner)).value;
					entity2 = ((Node)(gS_IsEnemy)).GraphAgent<Entity>();
					Entity entity3 = ((Entity)(((Graph)(((Node)(gS_IsEnemy)).rootGraph)).Agent<Entity>())).Domain;
					teamComponent = ((Entity)(entity3)).GetComponent<TeamComponent>();
					battleScriptComponent = ((Entity)(entity3)).GetComponent<BattleScriptComponent>();
					num = ((teamComponent != null && entity2 != null && entity != null) ? 0 : 3);
					continue;
				}
				case 7:
					{
						((FlowOutput)(gS_IsEnemy.outFalse)).Call((f));
						return;
					}
					IL_01b0:
					num3 = num2;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((308214126));
			goto IL_00c2;
		}

		private static TeamEntity GetOwnerTeam(Entity owner, TeamComponent teamSys, BattleScriptComponent battleSptComp)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_005b;
			IL_005b:
			num = 5;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Unit)(unit)).Type == (EEntityType)(4))
					{
						if (battleSptComp == null)
						{
							return null;
						}
						num = 3;
					}
					else
					{
						num = 1;
					}
					continue;
				case 5:
					unit = owner as Unit;
					num = ((unit != null) ? 2 : 0);
					continue;
				case 1:
					return ((TeamComponent)(teamSys)).GetTeamByUnit((Unit)(unit));
				case 3:
					return ((BattleScriptComponent)(battleSptComp)).GetDirectorSkillTeam();
				case 0:
					return owner as TeamEntity;
				}
				break;
			}
			TraceRt.E0((187927683));
			goto IL_005b;
		}
	}
}
