namespace VGame.UniScript.Impl
{
	public class GS_LimitedExecutorHandler : AFlowNodeHandler<GS_LimitedExecutor>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static FlowHandler <>9__0_2;

			public static FlowHandler <>9__0_3;

			internal unsafe void <RegisterPorts>b__0_2(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_000b;
				}
				goto IL_00ee;
				IL_00ee:
				num = 9;
				goto IL_000b;
				IL_000b:
				GS_LimitedExecutor gS_LimitedExecutor2 = default;
				GS_LimitedExecutor gS_LimitedExecutor = default;
				int num2 = default;
				while (true)
				{
					GS_LimitedExecutor gS_LimitedExecutor3;
					int num3;
					switch (num)
					{
					case 2:
						if (gS_LimitedExecutor2.execCnt > ((ValueInput<int>)(gS_LimitedExecutor2.limit)).value)
						{
							num = 7;
							continue;
						}
						return;
					case 9:
						gS_LimitedExecutor2 = ((Flow*)((nint)(&flow)))->node as GS_LimitedExecutor;
						if (gS_LimitedExecutor2 == null)
						{
							return;
						}
						num = 5;
						continue;
					case 8:
						gS_LimitedExecutor3 = gS_LimitedExecutor;
						num3 = TraceRt.WI((num2), (123461734));
						goto IL_01b1;
					case 7:
						((FlowOutput)(gS_LimitedExecutor2.OutLimit)).Call((flow));
						return;
					case 0:
						((FlowOutput)(gS_LimitedExecutor2.InLimit)).Call((flow));
						goto IL_018e;
					case 6:
						((FlowOutput)(gS_LimitedExecutor2.EqualLimit)).Call((flow));
						goto IL_0199;
					case 5:
						gS_LimitedExecutor3 = gS_LimitedExecutor2;
						num3 = gS_LimitedExecutor3.execCnt + (1);
						if (TraceRt.On)
						{
							num2 = num3;
							gS_LimitedExecutor = gS_LimitedExecutor3;
							num = 8;
							continue;
						}
						goto IL_01b1;
					case 1:
						if (gS_LimitedExecutor2.execCnt == ((ValueInput<int>)(gS_LimitedExecutor2.limit)).value)
						{
							num = 6;
							continue;
						}
						goto IL_0199;
					case 3:
						{
							gS_LimitedExecutor.execCnt = num2;
							if (gS_LimitedExecutor2.execCnt < ((ValueInput<int>)(gS_LimitedExecutor2.limit)).value)
							{
								num = 0;
								continue;
							}
							goto IL_018e;
						}
						IL_01b1:
						num2 = num3;
						gS_LimitedExecutor = gS_LimitedExecutor3;
						num = 3;
						continue;
						IL_0199:
						num = 2;
						continue;
						IL_018e:
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((154854279));
				goto IL_00ee;
			}

			internal unsafe void <RegisterPorts>b__0_3(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_007a;
				IL_007a:
				num = 1;
				goto IL_0008;
				IL_0008:
				GS_LimitedExecutor gS_LimitedExecutor2 = default;
				int num2 = default;
				GS_LimitedExecutor gS_LimitedExecutor = default;
				while (true)
				{
					GS_LimitedExecutor gS_LimitedExecutor3;
					int num3;
					switch (num)
					{
					case 1:
						gS_LimitedExecutor2 = ((Flow*)((nint)(&flow)))->node as GS_LimitedExecutor;
						if (gS_LimitedExecutor2 == null)
						{
							return;
						}
						num = 3;
						continue;
					case 3:
						gS_LimitedExecutor3 = gS_LimitedExecutor2;
						num3 = 0;
						if (TraceRt.On)
						{
							num2 = num3;
							gS_LimitedExecutor = gS_LimitedExecutor3;
							num = 0;
							continue;
						}
						goto IL_00b3;
					case 0:
						gS_LimitedExecutor3 = gS_LimitedExecutor;
						num3 = TraceRt.WI((num2), (183119583));
						goto IL_00b3;
					case 4:
						{
							gS_LimitedExecutor.execCnt = num2;
							((FlowOutput)(gS_LimitedExecutor2.OnReset)).Call((flow));
							return;
						}
						IL_00b3:
						num2 = num3;
						gS_LimitedExecutor = gS_LimitedExecutor3;
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((526034655));
				goto IL_007a;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_LimitedExecutor flowNode;

			internal int <RegisterPorts>b__0()
			{
				return flowNode.execCnt;
			}

			internal int <RegisterPorts>b__1()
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
					return TSMath.Min((((ValueInput<int>)(flowNode.limit)).value), (flowNode.execCnt));
				}
				TraceRt.E0((273007617));
				goto IL_0029;
			}
		}

		public unsafe override void RegisterPorts(GS_LimitedExecutor flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000b;
			}
			goto IL_02c9;
			IL_02c9:
			num = 13;
			goto IL_000b;
			IL_000b:
			GS_LimitedExecutor gS_LimitedExecutor15 = default;
			GS_LimitedExecutor gS_LimitedExecutor16 = default;
			object obj3 = default;
			GS_LimitedExecutor gS_LimitedExecutor10 = default;
			FlowOutput flowOutput3 = default;
			<>c__DisplayClass0_0 obj2 = default;
			FlowHandler flowHandler = default;
			object obj = default;
			GS_LimitedExecutor gS_LimitedExecutor4 = default;
			GS_LimitedExecutor gS_LimitedExecutor3 = default;
			ValueInput<int> valueInput = default;
			GS_LimitedExecutor gS_LimitedExecutor6 = default;
			FlowOutput flowOutput4 = default;
			GS_LimitedExecutor gS_LimitedExecutor11 = default;
			GS_LimitedExecutor gS_LimitedExecutor8 = default;
			FlowOutput flowOutput = default;
			GS_LimitedExecutor gS_LimitedExecutor5 = default;
			FlowInput flowInput3 = default;
			GS_LimitedExecutor gS_LimitedExecutor13 = default;
			FlowOutput flowOutput6 = default;
			FlowHandler flowHandler2 = default;
			FlowInput flowInput = default;
			GS_LimitedExecutor gS_LimitedExecutor = default;
			while (true)
			{
				GS_LimitedExecutor gS_LimitedExecutor19;
				GS_LimitedExecutor gS_LimitedExecutor20;
				object obj5;
				FlowHandler flowHandler4;
				GS_LimitedExecutor gS_LimitedExecutor17;
				GS_LimitedExecutor gS_LimitedExecutor18;
				object obj4;
				FlowHandler flowHandler3;
				GS_LimitedExecutor gS_LimitedExecutor9;
				FlowOutput flowOutput2;
				GS_LimitedExecutor gS_LimitedExecutor7;
				ValueInput<int> valueInput2;
				GS_LimitedExecutor gS_LimitedExecutor21;
				FlowOutput flowOutput7;
				GS_LimitedExecutor gS_LimitedExecutor22;
				FlowOutput flowOutput8;
				GS_LimitedExecutor gS_LimitedExecutor2;
				FlowInput flowInput2;
				GS_LimitedExecutor gS_LimitedExecutor14;
				FlowInput flowInput4;
				GS_LimitedExecutor gS_LimitedExecutor12;
				FlowOutput flowOutput5;
				switch (num)
				{
				case 2:
					gS_LimitedExecutor19 = gS_LimitedExecutor15;
					gS_LimitedExecutor20 = gS_LimitedExecutor16;
					obj5 = obj3;
					flowHandler4 = (<>c.<>9__0_3 = (Flow flow) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 2;
							goto IL_0008;
						}
						goto IL_007a;
						IL_007a:
						num2 = 1;
						goto IL_0008;
						IL_0008:
						GS_LimitedExecutor gS_LimitedExecutor24 = default;
						int num3 = default;
						GS_LimitedExecutor gS_LimitedExecutor23 = default;
						while (true)
						{
							GS_LimitedExecutor gS_LimitedExecutor25;
							int num4;
							switch (num2)
							{
							case 1:
								gS_LimitedExecutor24 = ((Flow*)((nint)(&flow)))->node as GS_LimitedExecutor;
								if (gS_LimitedExecutor24 == null)
								{
									return;
								}
								num2 = 3;
								continue;
							case 3:
								gS_LimitedExecutor25 = gS_LimitedExecutor24;
								num4 = 0;
								if (TraceRt.On)
								{
									num3 = num4;
									gS_LimitedExecutor23 = gS_LimitedExecutor25;
									num2 = 0;
									continue;
								}
								goto IL_00b3;
							case 0:
								gS_LimitedExecutor25 = gS_LimitedExecutor23;
								num4 = TraceRt.WI((num3), (183119583));
								goto IL_00b3;
							case 4:
								{
									gS_LimitedExecutor23.execCnt = num3;
									((FlowOutput)(gS_LimitedExecutor24.OnReset)).Call((flow));
									return;
								}
								IL_00b3:
								num3 = num4;
								gS_LimitedExecutor23 = gS_LimitedExecutor25;
								num2 = 4;
								continue;
							}
							break;
						}
						TraceRt.E0((526034655));
						goto IL_007a;
					});
					goto IL_04aa;
				case 6:
					gS_LimitedExecutor10.OnReset = flowOutput3;
					((FlowNode)(obj2.flowNode)).AddValueOutput((string)("Cnt"), (ValueHandler<int>)(new ValueHandler<int>(obj2.<RegisterPorts>b__0)), (string)(""));
					((FlowNode)(obj2.flowNode)).AddValueOutput((string)("LimitCnt"), (ValueHandler<int>)(new ValueHandler<int>(obj2.<RegisterPorts>b__1)), (string)(""));
					gS_LimitedExecutor17 = obj2.flowNode;
					gS_LimitedExecutor18 = obj2.flowNode;
					obj4 = "In";
					flowHandler3 = <>c.<>9__0_2;
					if (flowHandler3 == null)
					{
						flowHandler = flowHandler3;
						obj = obj4;
						gS_LimitedExecutor4 = gS_LimitedExecutor18;
						gS_LimitedExecutor3 = gS_LimitedExecutor17;
						num = 9;
						continue;
					}
					goto IL_0466;
				case 9:
					gS_LimitedExecutor17 = gS_LimitedExecutor3;
					gS_LimitedExecutor18 = gS_LimitedExecutor4;
					obj4 = obj;
					flowHandler3 = (<>c.<>9__0_2 = (Flow flow) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 4;
							goto IL_000b;
						}
						goto IL_00ee;
						IL_00ee:
						num2 = 9;
						goto IL_000b;
						IL_000b:
						GS_LimitedExecutor gS_LimitedExecutor24 = default;
						GS_LimitedExecutor gS_LimitedExecutor23 = default;
						int num3 = default;
						while (true)
						{
							GS_LimitedExecutor gS_LimitedExecutor25;
							int num4;
							switch (num2)
							{
							case 2:
								if (gS_LimitedExecutor24.execCnt > ((ValueInput<int>)(gS_LimitedExecutor24.limit)).value)
								{
									num2 = 7;
									continue;
								}
								return;
							case 9:
								gS_LimitedExecutor24 = ((Flow*)((nint)(&flow)))->node as GS_LimitedExecutor;
								if (gS_LimitedExecutor24 == null)
								{
									return;
								}
								num2 = 5;
								continue;
							case 8:
								gS_LimitedExecutor25 = gS_LimitedExecutor23;
								num4 = TraceRt.WI((num3), (123461734));
								goto IL_01b1;
							case 7:
								((FlowOutput)(gS_LimitedExecutor24.OutLimit)).Call((flow));
								return;
							case 0:
								((FlowOutput)(gS_LimitedExecutor24.InLimit)).Call((flow));
								goto IL_018e;
							case 6:
								((FlowOutput)(gS_LimitedExecutor24.EqualLimit)).Call((flow));
								goto IL_0199;
							case 5:
								gS_LimitedExecutor25 = gS_LimitedExecutor24;
								num4 = gS_LimitedExecutor25.execCnt + (1);
								if (TraceRt.On)
								{
									num3 = num4;
									gS_LimitedExecutor23 = gS_LimitedExecutor25;
									num2 = 8;
									continue;
								}
								goto IL_01b1;
							case 1:
								if (gS_LimitedExecutor24.execCnt == ((ValueInput<int>)(gS_LimitedExecutor24.limit)).value)
								{
									num2 = 6;
									continue;
								}
								goto IL_0199;
							case 3:
								{
									gS_LimitedExecutor23.execCnt = num3;
									if (gS_LimitedExecutor24.execCnt < ((ValueInput<int>)(gS_LimitedExecutor24.limit)).value)
									{
										num2 = 0;
										continue;
									}
									goto IL_018e;
								}
								IL_01b1:
								num3 = num4;
								gS_LimitedExecutor23 = gS_LimitedExecutor25;
								num2 = 3;
								continue;
								IL_0199:
								num2 = 2;
								continue;
								IL_018e:
								num2 = 1;
								continue;
							}
							break;
						}
						TraceRt.E0((154854279));
						goto IL_00ee;
					});
					goto IL_0466;
				case 10:
					gS_LimitedExecutor9 = gS_LimitedExecutor10;
					flowOutput2 = flowOutput3;
					TraceRt.WO((flowOutput2), (443741970));
					goto IL_0444;
				case 13:
					obj2 = new <>c__DisplayClass0_0();
					obj2.flowNode = flowNode;
					gS_LimitedExecutor7 = obj2.flowNode;
					valueInput2 = ((ValueInput<int>)(((FlowNode)(obj2.flowNode)).AddValueInput<int>((string)("Limit"), (string)("")))).SetDefaultAndSerializedValue((3));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_LimitedExecutor6 = gS_LimitedExecutor7;
						num = 3;
						continue;
					}
					goto IL_03ce;
				case 1:
					gS_LimitedExecutor6.limit = valueInput;
					gS_LimitedExecutor21 = obj2.flowNode;
					flowOutput7 = ((FlowNode)(obj2.flowNode)).AddFlowOutput((string)("InLimit"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput7;
						gS_LimitedExecutor11 = gS_LimitedExecutor21;
						num = 16;
						continue;
					}
					goto IL_03ea;
				case 18:
					gS_LimitedExecutor22 = gS_LimitedExecutor8;
					flowOutput8 = flowOutput;
					TraceRt.WO((flowOutput8), (137925218));
					goto IL_0426;
				case 17:
					gS_LimitedExecutor2 = gS_LimitedExecutor5;
					flowInput2 = flowInput3;
					TraceRt.WO((flowInput2), (86943310));
					goto IL_0488;
				case 0:
					gS_LimitedExecutor13.EqualLimit = flowOutput6;
					gS_LimitedExecutor22 = obj2.flowNode;
					flowOutput8 = ((FlowNode)(obj2.flowNode)).AddFlowOutput((string)("OutLimit"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput8;
						gS_LimitedExecutor8 = gS_LimitedExecutor22;
						num = 18;
						continue;
					}
					goto IL_0426;
				case 16:
					gS_LimitedExecutor21 = gS_LimitedExecutor11;
					flowOutput7 = flowOutput4;
					TraceRt.WO((flowOutput7), (410991854 ^ 0xD8AFDEB));
					goto IL_03ea;
				case 3:
					gS_LimitedExecutor7 = gS_LimitedExecutor6;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (128451981));
					goto IL_03ce;
				case 4:
					gS_LimitedExecutor5.In = flowInput3;
					gS_LimitedExecutor19 = obj2.flowNode;
					gS_LimitedExecutor20 = obj2.flowNode;
					obj5 = "Reset";
					flowHandler4 = <>c.<>9__0_3;
					if (flowHandler4 == null)
					{
						flowHandler2 = flowHandler4;
						obj3 = obj5;
						gS_LimitedExecutor16 = gS_LimitedExecutor20;
						gS_LimitedExecutor15 = gS_LimitedExecutor19;
						num = 2;
						continue;
					}
					goto IL_04aa;
				case 14:
					gS_LimitedExecutor14 = gS_LimitedExecutor15;
					flowInput4 = ((FlowNode)(gS_LimitedExecutor16)).AddFlowInput((string)(obj3), (FlowHandler)(flowHandler2), (string)(""));
					if (TraceRt.On)
					{
						flowInput = flowInput4;
						gS_LimitedExecutor = gS_LimitedExecutor14;
						num = 5;
						continue;
					}
					goto IL_04cc;
				case 5:
					gS_LimitedExecutor14 = gS_LimitedExecutor;
					flowInput4 = flowInput;
					TraceRt.WO((flowInput4), (335322337));
					goto IL_04cc;
				case 12:
					gS_LimitedExecutor12 = gS_LimitedExecutor13;
					flowOutput5 = flowOutput6;
					TraceRt.WO((flowOutput5), (249687621));
					goto IL_0408;
				case 7:
					gS_LimitedExecutor11.InLimit = flowOutput4;
					gS_LimitedExecutor12 = obj2.flowNode;
					flowOutput5 = ((FlowNode)(obj2.flowNode)).AddFlowOutput((string)("EqualLimit"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput6 = flowOutput5;
						gS_LimitedExecutor13 = gS_LimitedExecutor12;
						num = 12;
						continue;
					}
					goto IL_0408;
				case 11:
					gS_LimitedExecutor8.OutLimit = flowOutput;
					gS_LimitedExecutor9 = obj2.flowNode;
					flowOutput2 = ((FlowNode)(obj2.flowNode)).AddFlowOutput((string)("OnReset"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput3 = flowOutput2;
						gS_LimitedExecutor10 = gS_LimitedExecutor9;
						num = 10;
						continue;
					}
					goto IL_0444;
				case 19:
					gS_LimitedExecutor2 = gS_LimitedExecutor3;
					flowInput2 = ((FlowNode)(gS_LimitedExecutor4)).AddFlowInput((string)(obj), (FlowHandler)(flowHandler), (string)(""));
					if (TraceRt.On)
					{
						flowInput3 = flowInput2;
						gS_LimitedExecutor5 = gS_LimitedExecutor2;
						num = 17;
						continue;
					}
					goto IL_0488;
				case 8:
					{
						gS_LimitedExecutor.Reset = flowInput;
						return;
					}
					IL_03ce:
					valueInput = valueInput2;
					gS_LimitedExecutor6 = gS_LimitedExecutor7;
					num = 1;
					continue;
					IL_0444:
					flowOutput3 = flowOutput2;
					gS_LimitedExecutor10 = gS_LimitedExecutor9;
					num = 6;
					continue;
					IL_0408:
					flowOutput6 = flowOutput5;
					gS_LimitedExecutor13 = gS_LimitedExecutor12;
					num = 0;
					continue;
					IL_04cc:
					flowInput = flowInput4;
					gS_LimitedExecutor = gS_LimitedExecutor14;
					num = 8;
					continue;
					IL_04aa:
					flowHandler2 = flowHandler4;
					obj3 = obj5;
					gS_LimitedExecutor16 = gS_LimitedExecutor20;
					gS_LimitedExecutor15 = gS_LimitedExecutor19;
					num = 14;
					continue;
					IL_0488:
					flowInput3 = flowInput2;
					gS_LimitedExecutor5 = gS_LimitedExecutor2;
					num = 4;
					continue;
					IL_0426:
					flowOutput = flowOutput8;
					gS_LimitedExecutor8 = gS_LimitedExecutor22;
					num = 11;
					continue;
					IL_0466:
					flowHandler = flowHandler3;
					obj = obj4;
					gS_LimitedExecutor4 = gS_LimitedExecutor18;
					gS_LimitedExecutor3 = gS_LimitedExecutor17;
					num = 19;
					continue;
					IL_03ea:
					flowOutput4 = flowOutput7;
					gS_LimitedExecutor11 = gS_LimitedExecutor21;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((369628438));
			goto IL_02c9;
		}
	}
}
