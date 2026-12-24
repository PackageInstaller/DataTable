namespace VGame.UniScript.Impl
{
	public class GS_TurnCDHandler : AFlowNodeHandler<GS_TurnCD>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static FlowHandler <>9__2_0;

			internal unsafe void <RegisterPorts>b__2_0(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_0095;
				IL_0095:
				num = 5;
				goto IL_000b;
				IL_000b:
				GS_TurnCD gS_TurnCD = default;
				GS_TurnCD gS_TurnCD2 = default;
				int num2 = default;
				while (true)
				{
					GS_TurnCD gS_TurnCD3;
					int num3;
					switch (num)
					{
					case 5:
						gS_TurnCD = ((Flow*)((nint)(&flow)))->node as GS_TurnCD;
						if (gS_TurnCD == null)
						{
							return;
						}
						num = 1;
						continue;
					case 0:
						gS_TurnCD2.turnCnt = num2;
						((FlowOutput)(gS_TurnCD.Trigger)).Call((flow));
						return;
					case 6:
						gS_TurnCD3 = gS_TurnCD;
						num3 = 0;
						if (TraceRt.On)
						{
							num2 = num3;
							gS_TurnCD2 = gS_TurnCD3;
							num = 3;
							continue;
						}
						goto IL_010d;
					case 3:
						gS_TurnCD3 = gS_TurnCD2;
						num3 = TraceRt.WI((num2), (42170975));
						goto IL_010d;
					case 1:
						num = ((gS_TurnCD.turnCnt < ((ValueInput<int>)(gS_TurnCD.turnCD)).value) ? 4 : 6);
						continue;
					case 4:
						{
							((FlowOutput)(gS_TurnCD.TriggerNoCD)).Call((flow));
							return;
						}
						IL_010d:
						num2 = num3;
						gS_TurnCD2 = gS_TurnCD3;
						num = 0;
						continue;
					}
					break;
				}
				TraceRt.E0((498832613));
				goto IL_0095;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public GS_TurnCD flowNode;

			internal unsafe void <RegisterPorts>b__1(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_000b;
				}
				goto IL_007b;
				IL_007b:
				num = 4;
				goto IL_000b;
				IL_000b:
				GS_TurnCD gS_TurnCD2 = default;
				GS_TurnCD gS_TurnCD4 = default;
				GS_TurnCD gS_TurnCD6 = default;
				int num4 = default;
				int num2 = default;
				GS_TurnCD gS_TurnCD = default;
				while (true)
				{
					GS_TurnCD gS_TurnCD5;
					int num3;
					GS_TurnCD gS_TurnCD7;
					int num5;
					switch (num)
					{
					case 4:
						gS_TurnCD2 = ((Flow*)((nint)(&flow)))->node as GS_TurnCD;
						if (gS_TurnCD2 == null)
						{
							return;
						}
						num = 5;
						continue;
					case 1:
						gS_TurnCD5 = gS_TurnCD4;
						num3 = ExprUtility.Add((177502872), (-167502873));
						goto IL_0116;
					case 7:
						gS_TurnCD7 = gS_TurnCD6;
						num5 = num4;
						if (TraceRt.On)
						{
							num2 = num5;
							gS_TurnCD = gS_TurnCD7;
							num = 3;
							continue;
						}
						goto IL_0133;
					case 3:
						gS_TurnCD7 = gS_TurnCD;
						num5 = TraceRt.WI((num2), (414765467));
						goto IL_0133;
					case 2:
						gS_TurnCD5 = gS_TurnCD4;
						num3 = 0;
						goto IL_0116;
					case 5:
					{
						GS_TurnCD gS_TurnCD3 = flowNode;
						if (!((ValueInput<bool>)(flowNode.hasStartCD)).value)
						{
							gS_TurnCD4 = gS_TurnCD3;
							num = 1;
						}
						else
						{
							gS_TurnCD4 = gS_TurnCD3;
							num = 2;
						}
						continue;
					}
					case 6:
						{
							gS_TurnCD.turnCnt = num2;
							((FlowOutput)(gS_TurnCD2.OnReset)).Call((flow));
							return;
						}
						IL_0116:
						num4 = num3;
						gS_TurnCD6 = gS_TurnCD5;
						num = 7;
						continue;
						IL_0133:
						num2 = num5;
						gS_TurnCD = gS_TurnCD7;
						num = 6;
						continue;
					}
					break;
				}
				TraceRt.E0((0x3FCA6DBC ^ 785802431));
				goto IL_007b;
			}
		}

		public override void OnPostGraphStarted(GS_TurnCD flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_005d;
			IL_005d:
			num = 5;
			goto IL_0008;
			IL_0008:
			GS_TurnCD gS_TurnCD4 = default;
			GS_TurnCD gS_TurnCD5 = default;
			int num5 = default;
			int num2 = default;
			GS_TurnCD gS_TurnCD = default;
			while (true)
			{
				GS_TurnCD gS_TurnCD3;
				int num4;
				GS_TurnCD gS_TurnCD2;
				int num3;
				switch (num)
				{
				case 3:
					gS_TurnCD3 = gS_TurnCD4;
					num4 = 9999999;
					goto IL_010e;
				case 5:
					((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
					if (!((ValueInput<bool>)(flowNode.hasStartCD)).value)
					{
						gS_TurnCD4 = flowNode;
						num = 3;
					}
					else
					{
						gS_TurnCD4 = flowNode;
						num = 0;
					}
					continue;
				case 2:
					gS_TurnCD2 = gS_TurnCD5;
					num3 = num5;
					if (TraceRt.On)
					{
						num2 = num3;
						gS_TurnCD = gS_TurnCD2;
						num = 1;
						continue;
					}
					goto IL_012a;
				case 0:
					gS_TurnCD3 = gS_TurnCD4;
					num4 = 0;
					goto IL_010e;
				case 1:
					gS_TurnCD2 = gS_TurnCD;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((-873127190), (1104833975))));
					goto IL_012a;
				case 4:
					{
						gS_TurnCD.turnCnt = num2;
						return;
					}
					IL_010e:
					num5 = num4;
					gS_TurnCD5 = gS_TurnCD3;
					num = 2;
					continue;
					IL_012a:
					num2 = num3;
					gS_TurnCD = gS_TurnCD2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((277667865));
			goto IL_005d;
		}

		public override void OnGraphStoped(GS_TurnCD flowNode)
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
				((EventDispatcherComponent)(((Entity)(((Node)(flowNode)).ClientScene())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)));
				return;
			}
			TraceRt.E0((484730241));
			goto IL_0029;
		}

		public unsafe override void RegisterPorts(GS_TurnCD flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_000b;
			}
			goto IL_0082;
			IL_0082:
			num = 8;
			goto IL_000b;
			IL_000b:
			GS_TurnCD gS_TurnCD16 = default;
			GS_TurnCD gS_TurnCD15 = default;
			object obj3 = default;
			GS_TurnCD gS_TurnCD3 = default;
			ValueInput<int> valueInput2 = default;
			<>c__DisplayClass2_0 obj = default;
			ValueInput<bool> valueInput3 = default;
			GS_TurnCD gS_TurnCD11 = default;
			GS_TurnCD gS_TurnCD10 = default;
			FlowOutput flowOutput5 = default;
			GS_TurnCD gS_TurnCD7 = default;
			FlowInput flowInput2 = default;
			FlowInput flowInput = default;
			GS_TurnCD gS_TurnCD = default;
			FlowHandler flowHandler2 = default;
			GS_TurnCD gS_TurnCD4 = default;
			FlowOutput flowOutput = default;
			GS_TurnCD gS_TurnCD6 = default;
			FlowOutput flowOutput3 = default;
			while (true)
			{
				GS_TurnCD gS_TurnCD13;
				GS_TurnCD gS_TurnCD14;
				object obj2;
				FlowHandler flowHandler;
				GS_TurnCD gS_TurnCD17;
				ValueInput<bool> valueInput4;
				GS_TurnCD gS_TurnCD9;
				FlowOutput flowOutput4;
				GS_TurnCD gS_TurnCD8;
				FlowInput flowInput3;
				GS_TurnCD gS_TurnCD18;
				FlowInput flowInput4;
				GS_TurnCD gS_TurnCD2;
				ValueInput<int> valueInput;
				GS_TurnCD gS_TurnCD12;
				FlowOutput flowOutput6;
				GS_TurnCD gS_TurnCD5;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 16:
					gS_TurnCD13 = gS_TurnCD16;
					gS_TurnCD14 = gS_TurnCD15;
					obj2 = obj3;
					flowHandler = (<>c.<>9__2_0 = (Flow flow) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 2;
							goto IL_000b;
						}
						goto IL_0095;
						IL_0095:
						num2 = 5;
						goto IL_000b;
						IL_000b:
						GS_TurnCD gS_TurnCD19 = default;
						GS_TurnCD gS_TurnCD20 = default;
						int num3 = default;
						while (true)
						{
							GS_TurnCD gS_TurnCD21;
							int num4;
							switch (num2)
							{
							case 5:
								gS_TurnCD19 = ((Flow*)((nint)(&flow)))->node as GS_TurnCD;
								if (gS_TurnCD19 == null)
								{
									return;
								}
								num2 = 1;
								continue;
							case 0:
								gS_TurnCD20.turnCnt = num3;
								((FlowOutput)(gS_TurnCD19.Trigger)).Call((flow));
								return;
							case 6:
								gS_TurnCD21 = gS_TurnCD19;
								num4 = 0;
								if (TraceRt.On)
								{
									num3 = num4;
									gS_TurnCD20 = gS_TurnCD21;
									num2 = 3;
									continue;
								}
								goto IL_010d;
							case 3:
								gS_TurnCD21 = gS_TurnCD20;
								num4 = TraceRt.WI((num3), (42170975));
								goto IL_010d;
							case 1:
								num2 = ((gS_TurnCD19.turnCnt < ((ValueInput<int>)(gS_TurnCD19.turnCD)).value) ? 4 : 6);
								continue;
							case 4:
								{
									((FlowOutput)(gS_TurnCD19.TriggerNoCD)).Call((flow));
									return;
								}
								IL_010d:
								num3 = num4;
								gS_TurnCD20 = gS_TurnCD21;
								num2 = 0;
								continue;
							}
							break;
						}
						TraceRt.E0((498832613));
						goto IL_0095;
					});
					goto IL_0428;
				case 4:
					gS_TurnCD3.turnCD = valueInput2;
					gS_TurnCD17 = obj.flowNode;
					valueInput4 = ((ValueInput<bool>)(((FlowNode)(obj.flowNode)).AddValueInput<bool>((string)("hasStartCD"), (string)("")))).SetDefaultAndSerializedValue((((byte)(0))) != 0);
					if (TraceRt.On)
					{
						valueInput3 = valueInput4;
						gS_TurnCD11 = gS_TurnCD17;
						num = 1;
						continue;
					}
					goto IL_03ac;
				case 6:
					gS_TurnCD9 = gS_TurnCD10;
					flowOutput4 = flowOutput5;
					TraceRt.WO((flowOutput4), (ExprUtility.Add((-2091377157), (-1939518851))));
					goto IL_0406;
				case 9:
					gS_TurnCD8 = gS_TurnCD7;
					flowInput3 = flowInput2;
					TraceRt.WO((flowInput3), (ExprUtility.Multiply((-1644481561), (-1112523588))));
					goto IL_044a;
				case 14:
					gS_TurnCD7.In = flowInput2;
					gS_TurnCD18 = obj.flowNode;
					flowInput4 = ((FlowNode)(obj.flowNode)).AddFlowInput((string)("Reset"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
					if (TraceRt.On)
					{
						flowInput = flowInput4;
						gS_TurnCD = gS_TurnCD18;
						num = 7;
						continue;
					}
					goto IL_0468;
				case 7:
					gS_TurnCD18 = gS_TurnCD;
					flowInput4 = flowInput;
					TraceRt.WO((flowInput4), (257668410));
					goto IL_0468;
				case 12:
					gS_TurnCD8 = gS_TurnCD16;
					flowInput3 = ((FlowNode)(gS_TurnCD15)).AddFlowInput((string)(obj3), (FlowHandler)(flowHandler2), (string)(""));
					if (TraceRt.On)
					{
						flowInput2 = flowInput3;
						gS_TurnCD7 = gS_TurnCD8;
						num = 9;
						continue;
					}
					goto IL_044a;
				case 1:
					gS_TurnCD17 = gS_TurnCD11;
					valueInput4 = valueInput3;
					TraceRt.WO((valueInput4), (165459047));
					goto IL_03ac;
				case 8:
					obj = new <>c__DisplayClass2_0();
					obj.flowNode = flowNode;
					gS_TurnCD2 = obj.flowNode;
					valueInput = ((ValueInput<int>)(((FlowNode)(obj.flowNode)).AddValueInput<int>((string)("turnCD"), (string)("")))).SetDefaultAndSerializedValue((1));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_TurnCD3 = gS_TurnCD2;
						num = 17;
						continue;
					}
					goto IL_0390;
				case 2:
					gS_TurnCD10.OnReset = flowOutput5;
					gS_TurnCD13 = obj.flowNode;
					gS_TurnCD14 = obj.flowNode;
					obj2 = "In";
					flowHandler = <>c.<>9__2_0;
					if (flowHandler == null)
					{
						flowHandler2 = flowHandler;
						obj3 = obj2;
						gS_TurnCD15 = gS_TurnCD14;
						gS_TurnCD16 = gS_TurnCD13;
						num = 16;
						continue;
					}
					goto IL_0428;
				case 15:
					gS_TurnCD12 = gS_TurnCD4;
					flowOutput6 = flowOutput;
					TraceRt.WO((flowOutput6), (ExprUtility.Add((-2024893159), (2093416269))));
					goto IL_03ca;
				case 0:
					gS_TurnCD11.hasStartCD = valueInput3;
					gS_TurnCD12 = obj.flowNode;
					flowOutput6 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("Trigger"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput6;
						gS_TurnCD4 = gS_TurnCD12;
						num = 15;
						continue;
					}
					goto IL_03ca;
				case 5:
					gS_TurnCD5 = gS_TurnCD6;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (279276245));
					goto IL_03e8;
				case 13:
					gS_TurnCD6.TriggerNoCD = flowOutput3;
					gS_TurnCD9 = obj.flowNode;
					flowOutput4 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("OnReset"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput5 = flowOutput4;
						gS_TurnCD10 = gS_TurnCD9;
						num = 6;
						continue;
					}
					goto IL_0406;
				case 11:
					gS_TurnCD4.Trigger = flowOutput;
					gS_TurnCD5 = obj.flowNode;
					flowOutput2 = ((FlowNode)(obj.flowNode)).AddFlowOutput((string)("TriggerNoCD"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						gS_TurnCD6 = gS_TurnCD5;
						num = 5;
						continue;
					}
					goto IL_03e8;
				case 17:
					gS_TurnCD2 = gS_TurnCD3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (86988337));
					goto IL_0390;
				case 3:
					{
						gS_TurnCD.Reset = flowInput;
						return;
					}
					IL_044a:
					flowInput2 = flowInput3;
					gS_TurnCD7 = gS_TurnCD8;
					num = 14;
					continue;
					IL_03e8:
					flowOutput3 = flowOutput2;
					gS_TurnCD6 = gS_TurnCD5;
					num = 13;
					continue;
					IL_0406:
					flowOutput5 = flowOutput4;
					gS_TurnCD10 = gS_TurnCD9;
					num = 2;
					continue;
					IL_03ca:
					flowOutput = flowOutput6;
					gS_TurnCD4 = gS_TurnCD12;
					num = 11;
					continue;
					IL_0428:
					flowHandler2 = flowHandler;
					obj3 = obj2;
					gS_TurnCD15 = gS_TurnCD14;
					gS_TurnCD16 = gS_TurnCD13;
					num = 12;
					continue;
					IL_0390:
					valueInput2 = valueInput;
					gS_TurnCD3 = gS_TurnCD2;
					num = 4;
					continue;
					IL_03ac:
					valueInput3 = valueInput4;
					gS_TurnCD11 = gS_TurnCD17;
					num = 0;
					continue;
					IL_0468:
					flowInput = flowInput4;
					gS_TurnCD = gS_TurnCD18;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((53767872));
			goto IL_0082;
		}
	}
}
