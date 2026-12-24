namespace VGame.UniScript.Impl
{
	public class GS_EnemyCanBeCounterHandler : AFlowNodeHandler<GS_EnemyCanBeCounter>
	{
		public override void RegisterPorts(GS_EnemyCanBeCounter self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 1;
			goto IL_0008;
			IL_0008:
			GS_EnemyCanBeCounter gS_EnemyCanBeCounter4 = default;
			FlowOutput flowOutput4 = default;
			FlowOutput flowOutput = default;
			GS_EnemyCanBeCounter gS_EnemyCanBeCounter = default;
			while (true)
			{
				GS_EnemyCanBeCounter gS_EnemyCanBeCounter2;
				FlowOutput flowOutput2;
				GS_EnemyCanBeCounter gS_EnemyCanBeCounter3;
				FlowOutput flowOutput3;
				switch (num)
				{
				case 2:
					gS_EnemyCanBeCounter4.outTrue = flowOutput4;
					gS_EnemyCanBeCounter2 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_EnemyCanBeCounter = gS_EnemyCanBeCounter2;
						num = 5;
						continue;
					}
					goto IL_00f5;
				case 3:
					gS_EnemyCanBeCounter3 = gS_EnemyCanBeCounter4;
					flowOutput3 = flowOutput4;
					TraceRt.WO((flowOutput3), (1166816295 ^ 0x58CF1EC3));
					goto IL_00da;
				case 1:
					gS_EnemyCanBeCounter3 = self;
					flowOutput3 = ((FlowNode)(self)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput3;
						gS_EnemyCanBeCounter4 = gS_EnemyCanBeCounter3;
						num = 3;
						continue;
					}
					goto IL_00da;
				case 5:
					gS_EnemyCanBeCounter2 = gS_EnemyCanBeCounter;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (437851674));
					goto IL_00f5;
				case 4:
					{
						gS_EnemyCanBeCounter.outFalse = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_00f5:
					flowOutput = flowOutput2;
					gS_EnemyCanBeCounter = gS_EnemyCanBeCounter2;
					num = 4;
					continue;
					IL_00da:
					flowOutput4 = flowOutput3;
					gS_EnemyCanBeCounter4 = gS_EnemyCanBeCounter3;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((56076702));
			goto IL_005c;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_007d;
			IL_007d:
			num = 10;
			goto IL_000b;
			IL_000b:
			GS_EnemyCanBeCounter gS_EnemyCanBeCounter = default;
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			object obj4 = default;
			TeamEntity teamEntity = default;
			object obj5 = default;
			Entity entity = default;
			int num3 = default;
			while (true)
			{
				int num2;
				object obj2;
				object obj;
				switch (num)
				{
				case 10:
					gS_EnemyCanBeCounter = ((Flow*)((nint)(&f)))->node as GS_EnemyCanBeCounter;
					num = ((!gS_EnemyCanBeCounter.isSupport) ? 13 : 7);
					continue;
				case 4:
					num2 = (((BattleScriptComponent)(battleScriptComponent)).IsInState((Unit)(unit), (EStateTag)(ExprUtility.Xor((597055633), (597055631)))) ? 1 : 0);
					goto IL_024c;
				case 9:
					obj2 = null;
					goto IL_0218;
				case 7:
					((FlowOutput)(gS_EnemyCanBeCounter.outFalse)).Call((f));
					return;
				case 0:
				{
					TeamEntity obj3 = obj4 as TeamEntity;
					if (obj3 == null)
					{
						teamEntity = obj3;
						num = 12;
					}
					else
					{
						teamEntity = obj3;
						num = 14;
					}
					continue;
				}
				case 11:
					unit = (Unit)obj5;
					battleScriptComponent = ((Entity)(((Entity)(((Graph)(((Node)(gS_EnemyCanBeCounter)).rootGraph)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					num = ((battleScriptComponent != null && unit != null) ? 4 : 3);
					continue;
				case 13:
				{
					Entity entity2 = ((Node)(gS_EnemyCanBeCounter)).GraphAgent<Entity>();
					if (entity2 == null)
					{
						entity = entity2;
						num = 9;
					}
					else
					{
						entity = entity2;
						num = 5;
					}
					continue;
				}
				case 12:
					obj = null;
					goto IL_023f;
				case 1:
					num = ((num3 == 0) ? 6 : 2);
					continue;
				case 5:
					obj2 = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
					goto IL_0218;
				case 2:
					((FlowOutput)(gS_EnemyCanBeCounter.outTrue)).Call((f));
					return;
				case 14:
					obj = ((TeamEntity)(teamEntity)).GetCurMainMember();
					goto IL_023f;
				case 3:
					num2 = 0;
					goto IL_024c;
				case 6:
					{
						((FlowOutput)(gS_EnemyCanBeCounter.outFalse)).Call((f));
						return;
					}
					IL_024c:
					num3 = num2;
					num = 1;
					continue;
					IL_023f:
					obj5 = obj;
					num = 11;
					continue;
					IL_0218:
					obj4 = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((1569949800 ^ 0x43D53B87));
			goto IL_007d;
		}

		public override void OnPostGraphStarted(GS_EnemyCanBeCounter self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_004c;
			IL_004c:
			num = 5;
			goto IL_000b;
			IL_000b:
			PassiveSkillInstance passiveSkillInstance = default;
			object obj2 = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 1;
					}
					else
					{
						buffGraph = obj3;
						num = 0;
					}
					continue;
				}
				case 4:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)), (((byte)(0))) != 0);
					return;
				case 1:
					obj = null;
					goto IL_00e1;
				case 0:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_00e1;
					}
					IL_00e1:
					obj2 = obj;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((272884627));
			goto IL_004c;
		}

		public override void OnGraphStoped(GS_EnemyCanBeCounter self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_008b;
			IL_008b:
			num = 5;
			goto IL_000b;
			IL_000b:
			PassiveSkillInstance passiveSkillInstance = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					((EventDispatcherComponent)(((Entity)(passiveSkillInstance)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(self.OnBattleEvent)));
					return;
				case 5:
				{
					VGame.Battle.Model.BuffGraph obj3 = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
					if (obj3 == null)
					{
						buffGraph = obj3;
						num = 0;
					}
					else
					{
						buffGraph = obj3;
						num = 2;
					}
					continue;
				}
				case 1:
					passiveSkillInstance = (PassiveSkillInstance)obj2;
					if (passiveSkillInstance != null)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					obj = null;
					goto IL_00d0;
				case 2:
					{
						obj = buffGraph.buff.ownerSkill;
						goto IL_00d0;
					}
					IL_00d0:
					obj2 = obj;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((0x4F89B7D6 ^ 1315917659));
			goto IL_008b;
		}
	}
}
