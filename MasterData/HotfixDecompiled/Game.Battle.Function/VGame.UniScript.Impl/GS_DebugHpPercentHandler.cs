namespace VGame.UniScript.Impl
{
	public class GS_DebugHpPercentHandler : AFlowNodeHandler<GS_DebugHpPercent>
	{
		public override void RegisterPorts(GS_DebugHpPercent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0082;
			IL_0082:
			num = 0;
			goto IL_0008;
			IL_0008:
			FlowOutput flowOutput = default;
			GS_DebugHpPercent gS_DebugHpPercent = default;
			while (true)
			{
				GS_DebugHpPercent gS_DebugHpPercent2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					gS_DebugHpPercent2 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Flow Output"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_DebugHpPercent = gS_DebugHpPercent2;
						num = 2;
						continue;
					}
					goto IL_009a;
				case 2:
					gS_DebugHpPercent2 = gS_DebugHpPercent;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (476860453));
					goto IL_009a;
				case 1:
					{
						gS_DebugHpPercent.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("Flow Input"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_009a:
					flowOutput = flowOutput2;
					gS_DebugHpPercent = gS_DebugHpPercent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((137500808));
			goto IL_0082;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_01b7;
			IL_01b7:
			num = 8;
			goto IL_000c;
			IL_000c:
			NumericComponent numericComponent3 = default;
			Entity entity4 = default;
			TeamEntity teamEntity2 = default;
			NumericComponent numericComponent = default;
			Entity entity2 = default;
			Entity entity11 = default;
			object obj4 = default;
			GS_DebugHpPercent gS_DebugHpPercent = default;
			Entity entity12 = default;
			Entity entity9 = default;
			TeamEntity teamEntity = default;
			Entity entity5 = default;
			FP? fP6 = default;
			Entity entity7 = default;
			FP? fP3 = default;
			object obj = default;
			while (true)
			{
				FP? fP4;
				Entity entity6;
				Entity entity8;
				object obj3;
				Entity entity;
				FP? fP;
				object obj2;
				switch (num)
				{
				case 4:
					fP4 = ((NumericComponent)(numericComponent3)).GetCurrentPercent((1));
					goto IL_032e;
				case 16:
				{
					Entity entity3 = entity4;
					NumericComponent numericComponent2 = ((Entity)(teamEntity2)).GetComponent<NumericComponent>();
					if (numericComponent2 == null)
					{
						numericComponent = numericComponent2;
						entity2 = entity3;
						num = 2;
					}
					else
					{
						numericComponent = numericComponent2;
						entity2 = entity3;
						num = 17;
					}
					continue;
				}
				case 0:
					entity6 = entity11;
					teamEntity2 = obj4 as TeamEntity;
					if (teamEntity2 != null)
					{
						entity4 = entity6;
						num = 16;
						continue;
					}
					goto IL_02da;
				case 8:
				{
					gS_DebugHpPercent = ((Flow*)((nint)(&f)))->node as GS_DebugHpPercent;
					Entity entity13 = ((Node)(gS_DebugHpPercent)).GraphAgent<Entity>();
					if (entity13 == null)
					{
						entity12 = entity13;
						entity9 = entity13;
						num = 13;
					}
					else
					{
						entity12 = entity13;
						entity9 = entity13;
						num = 3;
					}
					continue;
				}
				case 3:
					entity8 = entity9;
					obj3 = ((Entity)(entity12)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
					goto IL_028c;
				case 7:
				{
					NumericComponent numericComponent4 = ((Entity)(teamEntity)).GetComponent<NumericComponent>();
					if (numericComponent4 == null)
					{
						numericComponent3 = numericComponent4;
						num = 12;
					}
					else
					{
						numericComponent3 = numericComponent4;
						num = 4;
					}
					continue;
				}
				case 11:
				{
					Entity entity10 = entity4;
					if (entity10 == null)
					{
						entity5 = entity10;
						num = 5;
					}
					else
					{
						entity5 = entity10;
						num = 10;
					}
					continue;
				}
				case 2:
					entity = entity2;
					fP = null;
					goto IL_02ca;
				case 9:
				{
					FP? fP5 = fP6;
					((Node)(gS_DebugHpPercent)).LogInfo((BattleLogTag)(22), (string)("敌方队伍百分比"), (fP5));
					goto IL_015c;
				}
				case 5:
					obj2 = null;
					goto IL_0304;
				case 12:
					fP4 = null;
					goto IL_032e;
				case 13:
					entity8 = entity9;
					obj3 = null;
					goto IL_028c;
				case 6:
				{
					entity6 = entity7;
					FP? fP2 = fP3;
					((Node)(gS_DebugHpPercent)).LogInfo((BattleLogTag)(22), (string)("我方队伍百分比"), (fP2));
					goto IL_02da;
				}
				case 10:
					obj2 = ((Entity)(entity5)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0304;
				case 15:
					teamEntity = obj as TeamEntity;
					if (teamEntity != null)
					{
						num = 7;
						continue;
					}
					goto IL_015c;
				case 17:
					entity = entity2;
					fP = ((NumericComponent)(numericComponent)).GetCurrentPercent((1));
					goto IL_02ca;
				case 14:
					{
						((FlowOutput)(gS_DebugHpPercent.output)).Call((f));
						return;
					}
					IL_0304:
					obj = obj2;
					num = 15;
					continue;
					IL_015c:
					num = 14;
					continue;
					IL_02ca:
					fP3 = fP;
					entity7 = entity;
					num = 6;
					continue;
					IL_032e:
					fP6 = fP4;
					num = 9;
					continue;
					IL_02da:
					entity4 = entity6;
					num = 11;
					continue;
					IL_028c:
					obj4 = obj3;
					entity11 = entity8;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((482733622));
			goto IL_01b7;
		}
	}
}
