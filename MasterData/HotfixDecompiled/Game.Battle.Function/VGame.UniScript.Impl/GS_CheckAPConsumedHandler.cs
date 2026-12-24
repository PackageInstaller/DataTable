namespace VGame.UniScript.Impl
{
	public class GS_CheckAPConsumedHandler : AFlowNodeHandler<GS_CheckAPConsumed>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_CheckAPConsumed self;

			internal void <RegisterPorts>b__0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					GS_CheckAPConsumedHandler.Exec((flow), (GS_CheckAPConsumed)(self));
					return;
				}
				TraceRt.E0((38741116));
				goto IL_0029;
			}
		}

		public override void RegisterPorts(GS_CheckAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0164;
			IL_0164:
			num = 5;
			goto IL_000b;
			IL_000b:
			GS_CheckAPConsumed gS_CheckAPConsumed5 = default;
			FlowOutput flowOutput4 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<FP> valueInput = default;
			GS_CheckAPConsumed gS_CheckAPConsumed3 = default;
			FlowOutput flowOutput = default;
			GS_CheckAPConsumed gS_CheckAPConsumed = default;
			while (true)
			{
				GS_CheckAPConsumed gS_CheckAPConsumed4;
				FlowOutput flowOutput3;
				GS_CheckAPConsumed gS_CheckAPConsumed6;
				ValueInput<FP> valueInput2;
				GS_CheckAPConsumed gS_CheckAPConsumed2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 4:
					gS_CheckAPConsumed4 = gS_CheckAPConsumed5;
					flowOutput3 = flowOutput4;
					TraceRt.WO((flowOutput3), (134420593));
					goto IL_0198;
				case 5:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_CheckAPConsumed6 = obj.self;
					valueInput2 = ((ValueInput<FP>)(((FlowNode)(obj.self)).AddValueInput<FP>((string)("AP阈值"), (string)("threshold")))).SetDefaultAndSerializedValue((FP.One));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_CheckAPConsumed3 = gS_CheckAPConsumed6;
						num = 3;
						continue;
					}
					goto IL_017c;
				case 3:
					gS_CheckAPConsumed6 = gS_CheckAPConsumed3;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (72243454));
					goto IL_017c;
				case 0:
					gS_CheckAPConsumed5.outputTrue = flowOutput4;
					gS_CheckAPConsumed2 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("False"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_CheckAPConsumed = gS_CheckAPConsumed2;
						num = 7;
						continue;
					}
					goto IL_01b6;
				case 6:
					gS_CheckAPConsumed3.threshold = valueInput;
					gS_CheckAPConsumed4 = obj.self;
					flowOutput3 = ((FlowNode)(obj.self)).AddFlowOutput((string)("True"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput3;
						gS_CheckAPConsumed5 = gS_CheckAPConsumed4;
						num = 4;
						continue;
					}
					goto IL_0198;
				case 7:
					gS_CheckAPConsumed2 = gS_CheckAPConsumed;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (471257243));
					goto IL_01b6;
				case 1:
					{
						gS_CheckAPConsumed.outputFalse = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						return;
					}
					IL_017c:
					valueInput = valueInput2;
					gS_CheckAPConsumed3 = gS_CheckAPConsumed6;
					num = 6;
					continue;
					IL_01b6:
					flowOutput = flowOutput2;
					gS_CheckAPConsumed = gS_CheckAPConsumed2;
					num = 1;
					continue;
					IL_0198:
					flowOutput4 = flowOutput3;
					gS_CheckAPConsumed5 = gS_CheckAPConsumed4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((237658297 ^ 0xB5CC8BF));
			goto IL_0164;
		}

		private static void Exec(Flow flow, GS_CheckAPConsumed self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 14;
				goto IL_000c;
			}
			goto IL_0152;
			IL_0152:
			num = 10;
			goto IL_000c;
			IL_000c:
			bool flag = default;
			int num5 = default;
			FP fP = default;
			TeamEntity teamEntity = default;
			Entity entity = default;
			TeamEntity teamEntity2 = default;
			BattleStatisticComponent battleStatisticComponent = default;
			object obj = default;
			TeamEntity teamEntity3 = default;
			Scene scene = default;
			EStatisticTeam teamSelection = default;
			int num3 = default;
			while (true)
			{
				int num4;
				object obj2;
				int num2;
				switch (num)
				{
				case 15:
					flag = (byte)num5 != 0;
					goto IL_00ab;
				case 16:
					((FlowOutput)(self.outputTrue)).Call((flow));
					return;
				case 13:
					if ((fP) > (FP.Zero))
					{
						num = 1;
						continue;
					}
					goto IL_00ab;
				case 6:
					num4 = 0;
					goto IL_0367;
				case 2:
					teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
					teamEntity2 = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(1))) != 0) as TeamEntity;
					num = ((teamEntity == null || teamEntity2 == null) ? 12 : 4);
					continue;
				case 10:
					entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity != null)
					{
						num = 7;
						continue;
					}
					obj2 = null;
					goto IL_0359;
				case 5:
					battleStatisticComponent = (BattleStatisticComponent)obj;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					fP = (((ValueInput<FP>)(self.threshold)).value) * ((ExprUtility.Add((-2060908889), (2060908989))));
					if (battleStatisticComponent != null)
					{
						num = 13;
						continue;
					}
					goto IL_00ab;
				case 18:
					teamEntity3 = ((Entity)(entity)).GetRelativeEntity((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((self.teamSelection == (EStatisticTeam)ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0) as TeamEntity;
					num = ((teamEntity3 != null) ? 11 : 6);
					continue;
				case 7:
				{
					Scene scene2 = ((Entity)(entity)).CurrentScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 0;
					}
					else
					{
						scene = scene2;
						num = 3;
					}
					continue;
				}
				case 0:
					obj2 = null;
					goto IL_0359;
				case 8:
					if (teamSelection != (EStatisticTeam)2)
					{
						goto IL_00ab;
					}
					num = 2;
					continue;
				case 11:
					num4 = (((BattleStatisticComponent)(battleStatisticComponent)).CheckAndClearConsumption((Entity)(teamEntity3), (ENumericId)(80), (fP), (Entity)(null)) ? 1 : 0);
					goto IL_0367;
				case 4:
					num2 = (((BattleStatisticComponent)(battleStatisticComponent)).CheckAndClearConsumption((Entity)(teamEntity), (ENumericId)(80), (fP), (Entity)(teamEntity2)) ? 1 : 0);
					goto IL_0375;
				case 3:
					obj2 = ((Entity)(scene)).GetComponent<BattleStatisticComponent>();
					goto IL_0359;
				case 1:
					teamSelection = self.teamSelection;
					num = (((uint)teamSelection <= (uint)(1)) ? 18 : 8);
					continue;
				case 9:
					flag = (byte)num3 != 0;
					goto IL_00ab;
				case 12:
					num2 = 0;
					goto IL_0375;
				case 17:
					{
						((FlowOutput)(self.outputFalse)).Call((flow));
						return;
					}
					IL_0367:
					num3 = num4;
					num = 9;
					continue;
					IL_0359:
					obj = obj2;
					num = 5;
					continue;
					IL_0375:
					num5 = num2;
					num = 15;
					continue;
					IL_00ab:
					num = (flag ? 16 : 17);
					continue;
				}
				break;
			}
			TraceRt.E0((116408480));
			goto IL_0152;
		}
	}
}
