namespace VGame.UniScript.Impl
{
	public class GS_PrintTeamHpPercentHandler : AFlowNodeHandler<GS_PrintTeamHpPercent>
	{
		public override void RegisterPorts(GS_PrintTeamHpPercent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0060;
			IL_0060:
			num = 0;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			GS_PrintTeamHpPercent gS_PrintTeamHpPercent = default;
			while (true)
			{
				GS_PrintTeamHpPercent gS_PrintTeamHpPercent2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					gS_PrintTeamHpPercent2 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_PrintTeamHpPercent = gS_PrintTeamHpPercent2;
						num = 2;
						continue;
					}
					goto IL_0097;
				case 2:
					gS_PrintTeamHpPercent2 = gS_PrintTeamHpPercent;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (188004331));
					goto IL_0097;
				case 1:
					{
						gS_PrintTeamHpPercent.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0097:
					flowOutput = flowOutput2;
					gS_PrintTeamHpPercent = gS_PrintTeamHpPercent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((257873294));
			goto IL_0060;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_0119;
			IL_0119:
			num = 1;
			goto IL_000c;
			IL_000c:
			FP? fP4 = default;
			GS_PrintTeamHpPercent gS_PrintTeamHpPercent = default;
			NumericComponent numericComponent2 = default;
			Entity entity4 = default;
			Entity entity11 = default;
			TeamEntity teamEntity = default;
			Entity entity9 = default;
			Entity entity8 = default;
			Entity entity5 = default;
			Entity entity12 = default;
			TeamEntity teamEntity2 = default;
			object obj2 = default;
			NumericComponent numericComponent4 = default;
			object obj = default;
			Entity entity2 = default;
			FP? fP2 = default;
			while (true)
			{
				FP? fP3;
				Entity entity13;
				object obj3;
				Entity entity6;
				FP? fP5;
				object obj4;
				Entity entity;
				switch (num)
				{
				case 6:
				{
					FP? fP6 = fP4;
					((Node)(gS_PrintTeamHpPercent)).LogInfo((BattleLogTag)(22), (string)("敌方队伍百分比"), (fP6));
					goto IL_0269;
				}
				case 14:
					fP3 = ((NumericComponent)(numericComponent2)).GetCurrentPercent((1));
					goto IL_0337;
				case 5:
				{
					Entity entity10 = entity4;
					if (entity10 == null)
					{
						entity11 = entity10;
						num = 17;
					}
					else
					{
						entity11 = entity10;
						num = 10;
					}
					continue;
				}
				case 2:
				{
					NumericComponent numericComponent = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					if (numericComponent == null)
					{
						numericComponent2 = numericComponent;
						num = 13;
					}
					else
					{
						numericComponent2 = numericComponent;
						num = 14;
					}
					continue;
				}
				case 15:
					entity13 = entity9;
					obj3 = ((Entity)(entity8)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0295;
				case 0:
					entity6 = entity5;
					fP5 = null;
					goto IL_02d3;
				case 10:
					obj4 = ((Entity)(entity11)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_030d;
				case 17:
					obj4 = null;
					goto IL_030d;
				case 12:
					entity13 = entity9;
					obj3 = null;
					goto IL_0295;
				case 4:
					entity = entity12;
					teamEntity2 = obj2 as TeamEntity;
					if (teamEntity2 != null)
					{
						entity4 = entity;
						num = 7;
						continue;
					}
					goto IL_02e3;
				case 1:
				{
					gS_PrintTeamHpPercent = ((Flow*)((nint)(&f)))->node as GS_PrintTeamHpPercent;
					Entity entity7 = ((Node)(gS_PrintTeamHpPercent)).GraphAgent<Entity>();
					if (entity7 == null)
					{
						entity8 = entity7;
						entity9 = entity7;
						num = 12;
					}
					else
					{
						entity8 = entity7;
						entity9 = entity7;
						num = 15;
					}
					continue;
				}
				case 3:
					entity6 = entity5;
					fP5 = ((NumericComponent)(numericComponent4)).GetCurrentPercent((ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02d3;
				case 13:
					fP3 = null;
					goto IL_0337;
				case 7:
				{
					Entity entity3 = entity4;
					NumericComponent numericComponent3 = ((Entity)(teamEntity2)).GetComponent<NumericComponent>();
					if (numericComponent3 == null)
					{
						numericComponent4 = numericComponent3;
						entity5 = entity3;
						num = 0;
					}
					else
					{
						numericComponent4 = numericComponent3;
						entity5 = entity3;
						num = 3;
					}
					continue;
				}
				case 11:
					teamEntity = obj as TeamEntity;
					if (teamEntity != null)
					{
						num = 2;
						continue;
					}
					goto IL_0269;
				case 16:
				{
					entity = entity2;
					FP? fP = fP2;
					((Node)(gS_PrintTeamHpPercent)).LogInfo((BattleLogTag)(22), (string)("我方队伍百分比"), (fP));
					goto IL_02e3;
				}
				case 8:
					{
						((FlowOutput)(gS_PrintTeamHpPercent.output)).Call((f));
						return;
					}
					IL_0337:
					fP4 = fP3;
					num = 6;
					continue;
					IL_0269:
					num = 8;
					continue;
					IL_02e3:
					entity4 = entity;
					num = 5;
					continue;
					IL_030d:
					obj = obj4;
					num = 11;
					continue;
					IL_02d3:
					fP2 = fP5;
					entity2 = entity6;
					num = 16;
					continue;
					IL_0295:
					obj2 = obj3;
					entity12 = entity13;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((8310849));
			goto IL_0119;
		}
	}
}
