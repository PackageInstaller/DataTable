namespace VGame.UniScript.Impl
{
	public class GS_TimerHandler : AFlowNodeHandler<GS_Timer>, IFlowHandlerUpdatable
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_Timer flowNode;

			public FlowOutput outPut;

			internal void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_00ac;
				IL_00ac:
				num = 7;
				goto IL_0008;
				IL_0008:
				GS_Timer gS_Timer = default;
				FP fP = default;
				FP fP3 = default;
				GS_Timer gS_Timer4 = default;
				GS_Timer gS_Timer2 = default;
				int num2 = default;
				while (true)
				{
					GS_Timer gS_Timer3;
					FP fP2;
					GS_Timer gS_Timer5;
					FP fP4;
					GS_Timer gS_Timer6;
					int num3;
					switch (num)
					{
					case 6:
						gS_Timer3 = gS_Timer;
						fP2 = __TraceHelpers.W_FP((fP), (59188614));
						goto IL_016b;
					case 7:
						gS_Timer5 = flowNode;
						fP4 = ((ValueInput<FP>)(flowNode.Time)).value;
						if (TraceRt.On)
						{
							fP3 = fP4;
							gS_Timer4 = gS_Timer5;
							num = 5;
							continue;
						}
						goto IL_0133;
					case 5:
						gS_Timer5 = gS_Timer4;
						fP4 = __TraceHelpers.W_FP((fP3), (403946908));
						goto IL_0133;
					case 1:
						gS_Timer6 = gS_Timer2;
						num3 = TraceRt.WI((num2), (30135466));
						goto IL_014e;
					case 4:
						gS_Timer4.TotalTime = fP3;
						gS_Timer6 = flowNode;
						num3 = 1;
						if (TraceRt.On)
						{
							num2 = num3;
							gS_Timer2 = gS_Timer6;
							num = 1;
							continue;
						}
						goto IL_014e;
					case 2:
						gS_Timer2.Active = (byte)num2 != 0;
						gS_Timer3 = flowNode;
						fP2 = (0);
						if (TraceRt.On)
						{
							fP = fP2;
							gS_Timer = gS_Timer3;
							num = 6;
							continue;
						}
						goto IL_016b;
					case 3:
						{
							gS_Timer.TimeCounter = fP;
							((FlowOutput)(outPut)).Call((f));
							return;
						}
						IL_0133:
						fP3 = fP4;
						gS_Timer4 = gS_Timer5;
						num = 4;
						continue;
						IL_014e:
						num2 = num3;
						gS_Timer2 = gS_Timer6;
						num = 2;
						continue;
						IL_016b:
						fP = fP2;
						gS_Timer = gS_Timer3;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((464978258));
				goto IL_00ac;
			}

			internal void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_000b;
				}
				goto IL_0086;
				IL_0086:
				num = 1;
				goto IL_000b;
				IL_000b:
				int num3 = default;
				GS_Timer gS_Timer4 = default;
				FP fP = default;
				GS_Timer gS_Timer = default;
				while (true)
				{
					GS_Timer gS_Timer3;
					int num2;
					GS_Timer gS_Timer2;
					FP fP2;
					switch (num)
					{
					case 1:
						gS_Timer3 = flowNode;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							gS_Timer4 = gS_Timer3;
							num = 5;
							continue;
						}
						goto IL_00f6;
					case 2:
						gS_Timer4.Active = (byte)num3 != 0;
						gS_Timer2 = flowNode;
						fP2 = (ExprUtility.Multiply((-1691519837), (0)));
						if (TraceRt.On)
						{
							fP = fP2;
							gS_Timer = gS_Timer2;
							num = 3;
							continue;
						}
						goto IL_0111;
					case 5:
						gS_Timer3 = gS_Timer4;
						num2 = TraceRt.WI((num3), (323388685));
						goto IL_00f6;
					case 3:
						gS_Timer2 = gS_Timer;
						fP2 = __TraceHelpers.W_FP((fP), (203034511));
						goto IL_0111;
					case 0:
						{
							gS_Timer.TimeCounter = fP;
							return;
						}
						IL_00f6:
						num3 = num2;
						gS_Timer4 = gS_Timer3;
						num = 2;
						continue;
						IL_0111:
						fP = fP2;
						gS_Timer = gS_Timer2;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((509373525));
				goto IL_0086;
			}

			internal void <RegisterPorts>b__2(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_000b;
				}
				goto IL_006d;
				IL_006d:
				num = 2;
				goto IL_000b;
				IL_000b:
				GS_Timer gS_Timer3 = default;
				int num3 = default;
				FP fP = default;
				GS_Timer gS_Timer = default;
				while (true)
				{
					GS_Timer gS_Timer4;
					FP fP2;
					GS_Timer gS_Timer2;
					int num2;
					switch (num)
					{
					case 3:
						gS_Timer3.Active = (byte)num3 != 0;
						gS_Timer4 = flowNode;
						fP2 = (0);
						if (TraceRt.On)
						{
							fP = fP2;
							gS_Timer = gS_Timer4;
							num = 0;
							continue;
						}
						goto IL_00ff;
					case 4:
						gS_Timer2 = gS_Timer3;
						num2 = TraceRt.WI((num3), (312491693));
						goto IL_00e4;
					case 0:
						gS_Timer4 = gS_Timer;
						fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Add((849238954), (-537199177))));
						goto IL_00ff;
					case 2:
						gS_Timer2 = flowNode;
						num2 = 1;
						if (TraceRt.On)
						{
							num3 = num2;
							gS_Timer3 = gS_Timer2;
							num = 4;
							continue;
						}
						goto IL_00e4;
					case 5:
						{
							gS_Timer.TimeCounter = fP;
							return;
						}
						IL_00ff:
						fP = fP2;
						gS_Timer = gS_Timer4;
						num = 5;
						continue;
						IL_00e4:
						num3 = num2;
						gS_Timer3 = gS_Timer2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((60332207));
				goto IL_006d;
			}
		}

		public override void RegisterPorts(GS_Timer flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0033;
			IL_0033:
			num = 1;
			goto IL_000b;
			IL_000b:
			GS_Timer gS_Timer = default;
			FlowOutput flowOutput = default;
			GS_Timer gS_Timer2 = default;
			ValueInput<FP> valueInput = default;
			GS_Timer gS_Timer4 = default;
			ValueInput<bool> valueInput3 = default;
			<>c__DisplayClass0_0 obj = default;
			while (true)
			{
				GS_Timer gS_Timer6;
				FlowOutput flowOutput2;
				GS_Timer gS_Timer5;
				ValueInput<FP> valueInput4;
				GS_Timer gS_Timer3;
				ValueInput<bool> valueInput2;
				switch (num)
				{
				case 6:
					gS_Timer6 = gS_Timer;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (534925125));
					goto IL_01e3;
				case 0:
					gS_Timer5 = gS_Timer2;
					valueInput4 = valueInput;
					TraceRt.WO((valueInput4), (218988736));
					goto IL_01a9;
				case 2:
					gS_Timer4.Loop = valueInput3;
					obj.outPut = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					gS_Timer6 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Trigger"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_Timer = gS_Timer6;
						num = 6;
						continue;
					}
					goto IL_01e3;
				case 1:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					gS_Timer5 = obj.flowNode;
					valueInput4 = ((ValueInput<FP>)(((FlowNode)(obj.flowNode)).AddValueInput<FP>((string)("Time(秒)"), (string)("Time")))).SetDefaultAndSerializedValue(((FP)(943836882)));
					if (TraceRt.On)
					{
						valueInput = valueInput4;
						gS_Timer2 = gS_Timer5;
						num = 0;
						continue;
					}
					goto IL_01a9;
				case 5:
					gS_Timer3 = gS_Timer4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (509089653));
					goto IL_01c5;
				case 3:
					gS_Timer2.Time = valueInput;
					gS_Timer3 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("Loop"), (string)(""));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_Timer4 = gS_Timer3;
						num = 5;
						continue;
					}
					goto IL_01c5;
				case 7:
					{
						gS_Timer.Trigger = flowOutput;
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("Stop"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.flowNode)).AddFlowInput((string)("Reset"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_01a9:
					valueInput = valueInput4;
					gS_Timer2 = gS_Timer5;
					num = 3;
					continue;
					IL_01c5:
					valueInput3 = valueInput2;
					gS_Timer4 = gS_Timer3;
					num = 2;
					continue;
					IL_01e3:
					flowOutput = flowOutput2;
					gS_Timer = gS_Timer6;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1738985891), (-2132549033))));
			goto IL_0033;
		}

		public void Update(Node nodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0114;
			IL_0114:
			num = 7;
			goto IL_0008;
			IL_0008:
			GS_Timer gS_Timer2 = default;
			FP fP = default;
			GS_Timer gS_Timer4 = default;
			GS_Timer gS_Timer3 = default;
			int num3 = default;
			GS_Timer gS_Timer7 = default;
			FP fP4 = default;
			while (true)
			{
				GS_Timer gS_Timer5;
				FP fP2;
				GS_Timer gS_Timer;
				int num2;
				GS_Timer gS_Timer6;
				FP fP3;
				switch (num)
				{
				case 11:
					if ((gS_Timer2.TimeCounter) >= (gS_Timer2.TotalTime))
					{
						num = 6;
						continue;
					}
					return;
				case 0:
					gS_Timer5 = gS_Timer2;
					fP2 = (gS_Timer5.TimeCounter) + (((Graph)(((Node)(gS_Timer2)).graph)).deltaTime);
					if (TraceRt.On)
					{
						fP = fP2;
						gS_Timer4 = gS_Timer5;
						num = 1;
						continue;
					}
					goto IL_0233;
				case 12:
					gS_Timer = gS_Timer3;
					num2 = TraceRt.WI((num3), (515498110));
					goto IL_026e;
				case 8:
					gS_Timer7.TimeCounter = fP4;
					if (!((ValueInput<bool>)(gS_Timer2.Loop)).value)
					{
						num = 9;
						continue;
					}
					return;
				case 10:
					gS_Timer3.Active = (byte)num3 != 0;
					return;
				case 1:
					gS_Timer5 = gS_Timer4;
					fP2 = __TraceHelpers.W_FP((fP), (248947355));
					goto IL_0233;
				case 3:
					if (gS_Timer2.Active)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					((FlowOutput)(gS_Timer2.Trigger)).Call((default));
					gS_Timer6 = gS_Timer2;
					fP3 = (0);
					if (TraceRt.On)
					{
						fP4 = fP3;
						gS_Timer7 = gS_Timer6;
						num = 5;
						continue;
					}
					goto IL_0250;
				case 5:
					gS_Timer6 = gS_Timer7;
					fP3 = __TraceHelpers.W_FP((fP4), (110072557));
					goto IL_0250;
				case 7:
					gS_Timer2 = nodeBase as GS_Timer;
					if (gS_Timer2 == null)
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					gS_Timer4.TimeCounter = fP;
					if (!(gS_Timer2.TotalTime) < ((0)))
					{
						num = 11;
						continue;
					}
					return;
				case 9:
					{
						gS_Timer = gS_Timer2;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							gS_Timer3 = gS_Timer;
							num = 12;
							continue;
						}
						goto IL_026e;
					}
					IL_0233:
					fP = fP2;
					gS_Timer4 = gS_Timer5;
					num = 2;
					continue;
					IL_026e:
					num3 = num2;
					gS_Timer3 = gS_Timer;
					num = 10;
					continue;
					IL_0250:
					fP4 = fP3;
					gS_Timer7 = gS_Timer6;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((1733890));
			goto IL_0114;
		}
	}
}
