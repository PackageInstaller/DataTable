namespace VGame.Battle.Function
{
	public class TG_BattlePointEventHandler : AFlowNodeHandler<TG_BattleEvent>, IGenericEvtScriptHandler
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static FlowHandler <>9__2_2;

			public static FlowHandler <>9__2_3;

			public static FlowHandler <>9__2_4;

			public static FlowHandler <>9__2_5;

			internal unsafe void <RegisterPorts>b__2_2(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_0036;
				IL_0036:
				num = 1;
				goto IL_000b;
				IL_000b:
				TG_BattleEvent tG_BattleEvent = default;
				int num2 = default;
				while (true)
				{
					TG_BattleEvent tG_BattleEvent2;
					int num3;
					switch (num)
					{
					case 0:
						tG_BattleEvent2 = tG_BattleEvent;
						num3 = TraceRt.WI((num2), (92209608));
						goto IL_00a2;
					case 1:
						tG_BattleEvent2 = (TG_BattleEvent)((Flow*)((nint)(&f)))->node;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (TraceRt.On)
						{
							num2 = num3;
							tG_BattleEvent = tG_BattleEvent2;
							num = 0;
							continue;
						}
						goto IL_00a2;
					case 3:
						{
							tG_BattleEvent.bStart = (byte)num2 != 0;
							return;
						}
						IL_00a2:
						num2 = num3;
						tG_BattleEvent = tG_BattleEvent2;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((74509397));
				goto IL_0036;
			}

			internal unsafe void <RegisterPorts>b__2_3(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_000b;
				}
				goto IL_0058;
				IL_0058:
				num = 4;
				goto IL_000b;
				IL_000b:
				TG_BattleEvent tG_BattleEvent3 = default;
				int num4 = default;
				int num2 = default;
				TG_BattleEvent tG_BattleEvent = default;
				while (true)
				{
					TG_BattleEvent tG_BattleEvent2;
					int num3;
					TG_BattleEvent tG_BattleEvent4;
					int num5;
					switch (num)
					{
					case 0:
						tG_BattleEvent2 = tG_BattleEvent3;
						num3 = TraceRt.WI((num4), (518779254));
						goto IL_00f9;
					case 2:
						tG_BattleEvent3.bStart = (byte)num4 != 0;
						tG_BattleEvent4 = (TG_BattleEvent)((Flow*)((nint)(&f)))->node;
						num5 = 0;
						if (TraceRt.On)
						{
							num2 = num5;
							tG_BattleEvent = tG_BattleEvent4;
							num = 1;
							continue;
						}
						goto IL_0114;
					case 1:
						tG_BattleEvent4 = tG_BattleEvent;
						num5 = TraceRt.WI((num2), (399201247));
						goto IL_0114;
					case 4:
						tG_BattleEvent2 = (TG_BattleEvent)((Flow*)((nint)(&f)))->node;
						num3 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (TraceRt.On)
						{
							num4 = num3;
							tG_BattleEvent3 = tG_BattleEvent2;
							num = 0;
							continue;
						}
						goto IL_00f9;
					case 3:
						{
							tG_BattleEvent.triggerTime = num2;
							return;
						}
						IL_00f9:
						num4 = num3;
						tG_BattleEvent3 = tG_BattleEvent2;
						num = 2;
						continue;
						IL_0114:
						num2 = num5;
						tG_BattleEvent = tG_BattleEvent4;
						num = 3;
						continue;
					}
					break;
				}
				TraceRt.E0((595147549 ^ 0x3D4F1BD7));
				goto IL_0058;
			}

			internal unsafe void <RegisterPorts>b__2_4(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_003f;
				IL_003f:
				num = 3;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				TG_BattleEvent tG_BattleEvent = default;
				while (true)
				{
					TG_BattleEvent tG_BattleEvent2;
					int num3;
					switch (num)
					{
					case 3:
						tG_BattleEvent2 = (TG_BattleEvent)((Flow*)((nint)(&f)))->node;
						num3 = 0;
						if (TraceRt.On)
						{
							num2 = num3;
							tG_BattleEvent = tG_BattleEvent2;
							num = 0;
							continue;
						}
						goto IL_0096;
					case 0:
						tG_BattleEvent2 = tG_BattleEvent;
						num3 = TraceRt.WI((num2), (157321742));
						goto IL_0096;
					case 1:
						{
							tG_BattleEvent.bStart = (byte)num2 != 0;
							return;
						}
						IL_0096:
						num2 = num3;
						tG_BattleEvent = tG_BattleEvent2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((408773321));
				goto IL_003f;
			}

			internal unsafe void <RegisterPorts>b__2_5(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_006e;
				IL_006e:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				TG_BattleEvent tG_BattleEvent = default;
				while (true)
				{
					TG_BattleEvent tG_BattleEvent2;
					int num3;
					switch (num)
					{
					case 0:
						tG_BattleEvent2 = (TG_BattleEvent)((Flow*)((nint)(&f)))->node;
						num3 = 0;
						if (TraceRt.On)
						{
							num2 = num3;
							tG_BattleEvent = tG_BattleEvent2;
							num = 1;
							continue;
						}
						goto IL_009c;
					case 1:
						tG_BattleEvent2 = tG_BattleEvent;
						num3 = TraceRt.WI((num2), (212498797));
						goto IL_009c;
					case 2:
						{
							tG_BattleEvent.triggerTime = num2;
							return;
						}
						IL_009c:
						num2 = num3;
						tG_BattleEvent = tG_BattleEvent2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((159406922));
				goto IL_006e;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public TG_BattleEvent flowNode;

			internal IUniAgent <RegisterPorts>b__0()
			{
				return flowNode.EventOwner;
			}

			internal int <RegisterPorts>b__1()
			{
				return flowNode.triggerTime;
			}
		}

		public override void OnPostGraphStarted(TG_BattleEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0048;
			IL_0048:
			num = 0;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					entity = buffGraph.buff.ownerSkill;
					goto IL_0058;
				case 3:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)), (((byte)(0))) != 0);
					return;
				case 0:
					{
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						entity = null;
						if (buffGraph != null)
						{
							num = 1;
							continue;
						}
						goto IL_0058;
					}
					IL_0058:
					if (entity != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((140553782));
			goto IL_0048;
		}

		public override void OnGraphStoped(TG_BattleEvent flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0048;
			IL_0048:
			num = 0;
			goto IL_000b;
			IL_000b:
			Entity entity = default;
			VGame.Battle.Model.BuffGraph buffGraph = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((EventDispatcherComponent)(((Entity)(entity)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_PointEvent>)(new Action<Evt_PointEvent>(flowNode.OnFireEvent)));
					return;
				case 1:
					entity = buffGraph.buff.ownerSkill;
					goto IL_0043;
				case 0:
					{
						buffGraph = ((Node)(flowNode)).rootGraph as VGame.Battle.Model.BuffGraph;
						entity = null;
						if (buffGraph != null)
						{
							num = 1;
							continue;
						}
						goto IL_0043;
					}
					IL_0043:
					if (entity != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1331632349), (368683538))));
			goto IL_0048;
		}

		public unsafe override void RegisterPorts(TG_BattleEvent flowNodeBase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000b;
			}
			goto IL_00e3;
			IL_00e3:
			num = 9;
			goto IL_000b;
			IL_000b:
			TG_BattleEvent tG_BattleEvent20 = default;
			TG_BattleEvent tG_BattleEvent19 = default;
			object obj6 = default;
			TG_BattleEvent tG_BattleEvent7 = default;
			FlowInput flowInput4 = default;
			TG_BattleEvent tG_BattleEvent26 = default;
			ValueInput<bool> valueInput4 = default;
			TG_BattleEvent tG_BattleEvent25 = default;
			ValueInput<int> valueInput3 = default;
			TG_BattleEvent tG_BattleEvent28 = default;
			ValueInput<List<EBPTag>> valueInput6 = default;
			<>c__DisplayClass2_0 obj4 = default;
			int num2 = default;
			TG_BattleEvent tG_BattleEvent = default;
			TG_BattleEvent tG_BattleEvent16 = default;
			int num3 = default;
			FlowHandler flowHandler5 = default;
			TG_BattleEvent tG_BattleEvent9 = default;
			FlowOutput flowOutput2 = default;
			TG_BattleEvent tG_BattleEvent22 = default;
			ValueInput<ETriggerTarget> valueInput2 = default;
			TG_BattleEvent tG_BattleEvent30 = default;
			ValueInput<bool> valueInput8 = default;
			TG_BattleEvent tG_BattleEvent32 = default;
			FlowInput flowInput7 = default;
			TG_BattleEvent tG_BattleEvent36 = default;
			TG_BattleEvent tG_BattleEvent35 = default;
			object obj9 = default;
			FlowHandler flowHandler8 = default;
			FlowInput flowInput2 = default;
			TG_BattleEvent tG_BattleEvent3 = default;
			TG_BattleEvent tG_BattleEvent15 = default;
			FlowInput flowInput6 = default;
			FlowHandler flowHandler3 = default;
			object obj3 = default;
			TG_BattleEvent tG_BattleEvent14 = default;
			TG_BattleEvent tG_BattleEvent13 = default;
			FlowHandler flowHandler = default;
			object obj = default;
			TG_BattleEvent tG_BattleEvent6 = default;
			TG_BattleEvent tG_BattleEvent5 = default;
			while (true)
			{
				TG_BattleEvent tG_BattleEvent17;
				TG_BattleEvent tG_BattleEvent18;
				object obj5;
				FlowHandler flowHandler4;
				TG_BattleEvent tG_BattleEvent4;
				FlowInput flowInput3;
				TG_BattleEvent tG_BattleEvent40;
				ValueInput<bool> valueInput10;
				TG_BattleEvent tG_BattleEvent27;
				ValueInput<int> valueInput5;
				TG_BattleEvent tG_BattleEvent38;
				ValueInput<List<EBPTag>> valueInput9;
				TG_BattleEvent tG_BattleEvent31;
				int num4;
				TG_BattleEvent tG_BattleEvent39;
				int num5;
				TG_BattleEvent tG_BattleEvent37;
				FlowInput flowInput8;
				TG_BattleEvent tG_BattleEvent2;
				FlowInput flowInput;
				TG_BattleEvent tG_BattleEvent33;
				TG_BattleEvent tG_BattleEvent34;
				object obj8;
				FlowHandler flowHandler7;
				TG_BattleEvent tG_BattleEvent21;
				ValueInput<ETriggerTarget> valueInput;
				TG_BattleEvent tG_BattleEvent12;
				FlowInput flowInput5;
				TG_BattleEvent tG_BattleEvent23;
				TG_BattleEvent tG_BattleEvent24;
				object obj7;
				FlowHandler flowHandler6;
				TG_BattleEvent tG_BattleEvent29;
				ValueInput<bool> valueInput7;
				TG_BattleEvent tG_BattleEvent10;
				TG_BattleEvent tG_BattleEvent11;
				object obj2;
				FlowHandler flowHandler2;
				TG_BattleEvent tG_BattleEvent8;
				FlowOutput flowOutput;
				switch (num)
				{
				case 15:
					tG_BattleEvent17 = tG_BattleEvent20;
					tG_BattleEvent18 = tG_BattleEvent19;
					obj5 = obj6;
					flowHandler4 = (<>c.<>9__2_2 = (Flow f) =>
					{
						int num6;
						if (TraceRt.On)
						{
							num6 = 2;
							goto IL_000b;
						}
						goto IL_0036;
						IL_0036:
						num6 = 1;
						goto IL_000b;
						IL_000b:
						TG_BattleEvent tG_BattleEvent41 = default;
						int num7 = default;
						while (true)
						{
							TG_BattleEvent tG_BattleEvent42;
							int num8;
							switch (num6)
							{
							case 0:
								tG_BattleEvent42 = tG_BattleEvent41;
								num8 = TraceRt.WI((num7), (92209608));
								goto IL_00a2;
							case 1:
								tG_BattleEvent42 = (TG_BattleEvent)((Flow*)((nint)(&f)))->node;
								num8 = ExprUtility.Xor((-2097817526), (-2097817525));
								if (TraceRt.On)
								{
									num7 = num8;
									tG_BattleEvent41 = tG_BattleEvent42;
									num6 = 0;
									continue;
								}
								goto IL_00a2;
							case 3:
								{
									tG_BattleEvent41.bStart = (byte)num7 != 0;
									return;
								}
								IL_00a2:
								num7 = num8;
								tG_BattleEvent41 = tG_BattleEvent42;
								num6 = 3;
								continue;
							}
							break;
						}
						TraceRt.E0((74509397));
						goto IL_0036;
					});
					goto IL_0726;
				case 24:
					tG_BattleEvent4 = tG_BattleEvent7;
					flowInput3 = flowInput4;
					TraceRt.WO((flowInput3), (125039368));
					goto IL_07d0;
				case 2:
					tG_BattleEvent40 = tG_BattleEvent26;
					valueInput10 = valueInput4;
					TraceRt.WO((valueInput10), (ExprUtility.Xor((-538039249), (-696515709))));
					goto IL_06aa;
				case 17:
					tG_BattleEvent27 = tG_BattleEvent25;
					valueInput5 = valueInput3;
					TraceRt.WO((valueInput5), (176841624));
					goto IL_06c8;
				case 26:
					tG_BattleEvent38 = tG_BattleEvent28;
					valueInput9 = valueInput6;
					TraceRt.WO((valueInput9), (ExprUtility.Add((591205427), (-408330563))));
					goto IL_066e;
				case 4:
					tG_BattleEvent31 = obj4.flowNode;
					num4 = 1;
					if (TraceRt.On)
					{
						num2 = num4;
						tG_BattleEvent = tG_BattleEvent31;
						num = 33;
						continue;
					}
					goto IL_0832;
				case 35:
					tG_BattleEvent26.bListenOtherMember = valueInput4;
					tG_BattleEvent27 = obj4.flowNode;
					valueInput5 = ((ValueInput<int>)(((FlowNode)(obj4.flowNode)).AddValueInput<int>((string)("次数限制"), (string)("limitTime")))).SetDefaultAndSerializedValue((-1));
					if (TraceRt.On)
					{
						valueInput3 = valueInput5;
						tG_BattleEvent25 = tG_BattleEvent27;
						num = 17;
						continue;
					}
					goto IL_06c8;
				case 13:
					tG_BattleEvent16.bStart = (byte)num3 != 0;
					tG_BattleEvent17 = obj4.flowNode;
					tG_BattleEvent18 = obj4.flowNode;
					obj5 = "Start";
					flowHandler4 = <>c.<>9__2_2;
					if (flowHandler4 == null)
					{
						flowHandler5 = flowHandler4;
						obj6 = obj5;
						tG_BattleEvent19 = tG_BattleEvent18;
						tG_BattleEvent20 = tG_BattleEvent17;
						num = 15;
						continue;
					}
					goto IL_0726;
				case 5:
					tG_BattleEvent9.exec = flowOutput2;
					((FlowNode)(obj4.flowNode)).AddValueOutput((string)("EventOwner"), (ValueHandler<IUniAgent>)(new ValueHandler<IUniAgent>(obj4.<RegisterPorts>b__0)), (string)(""));
					((FlowNode)(obj4.flowNode)).AddValueOutput((string)("TriggerTime"), (ValueHandler<int>)(new ValueHandler<int>(obj4.<RegisterPorts>b__1)), (string)(""));
					num = (flowNodeBase.asStartNode ? 4 : 31);
					continue;
				case 25:
					tG_BattleEvent39 = tG_BattleEvent16;
					num5 = TraceRt.WI((num3), (180905853));
					goto IL_0704;
				case 0:
					tG_BattleEvent22.target = valueInput2;
					tG_BattleEvent38 = obj4.flowNode;
					valueInput9 = ((FlowNode)(obj4.flowNode)).AddValueInput<List<EBPTag>>((string)("触发事件Tag"), (string)("tags"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput9;
						tG_BattleEvent28 = tG_BattleEvent38;
						num = 26;
						continue;
					}
					goto IL_066e;
				case 21:
					tG_BattleEvent30.bTriggerInBackUp = valueInput8;
					tG_BattleEvent40 = obj4.flowNode;
					valueInput10 = ((FlowNode)(obj4.flowNode)).AddValueInput<bool>((string)("监听队友事件"), (string)("bListenOtherMember"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput10;
						tG_BattleEvent26 = tG_BattleEvent40;
						num = 2;
						continue;
					}
					goto IL_06aa;
				case 32:
					tG_BattleEvent37 = tG_BattleEvent32;
					flowInput8 = flowInput7;
					TraceRt.WO((flowInput8), (1650114871 ^ 0x7ED6ED63));
					goto IL_0748;
				case 16:
					tG_BattleEvent2 = tG_BattleEvent36;
					flowInput = ((FlowNode)(tG_BattleEvent35)).AddFlowInput((string)(obj9), (FlowHandler)(flowHandler8), (string)(""));
					if (TraceRt.On)
					{
						flowInput2 = flowInput;
						tG_BattleEvent3 = tG_BattleEvent2;
						num = 19;
						continue;
					}
					goto IL_078c;
				case 10:
					tG_BattleEvent33 = tG_BattleEvent36;
					tG_BattleEvent34 = tG_BattleEvent35;
					obj8 = obj9;
					flowHandler7 = (<>c.<>9__2_3 = (Flow f) =>
					{
						int num6;
						if (TraceRt.On)
						{
							num6 = 5;
							goto IL_000b;
						}
						goto IL_0058;
						IL_0058:
						num6 = 4;
						goto IL_000b;
						IL_000b:
						TG_BattleEvent tG_BattleEvent43 = default;
						int num9 = default;
						int num7 = default;
						TG_BattleEvent tG_BattleEvent41 = default;
						while (true)
						{
							TG_BattleEvent tG_BattleEvent42;
							int num8;
							TG_BattleEvent tG_BattleEvent44;
							int num10;
							switch (num6)
							{
							case 0:
								tG_BattleEvent42 = tG_BattleEvent43;
								num8 = TraceRt.WI((num9), (518779254));
								goto IL_00f9;
							case 2:
								tG_BattleEvent43.bStart = (byte)num9 != 0;
								tG_BattleEvent44 = (TG_BattleEvent)((Flow*)((nint)(&f)))->node;
								num10 = 0;
								if (TraceRt.On)
								{
									num7 = num10;
									tG_BattleEvent41 = tG_BattleEvent44;
									num6 = 1;
									continue;
								}
								goto IL_0114;
							case 1:
								tG_BattleEvent44 = tG_BattleEvent41;
								num10 = TraceRt.WI((num7), (399201247));
								goto IL_0114;
							case 4:
								tG_BattleEvent42 = (TG_BattleEvent)((Flow*)((nint)(&f)))->node;
								num8 = ExprUtility.Xor((-2097817526), (-2097817525));
								if (TraceRt.On)
								{
									num9 = num8;
									tG_BattleEvent43 = tG_BattleEvent42;
									num6 = 0;
									continue;
								}
								goto IL_00f9;
							case 3:
								{
									tG_BattleEvent41.triggerTime = num7;
									return;
								}
								IL_00f9:
								num9 = num8;
								tG_BattleEvent43 = tG_BattleEvent42;
								num6 = 2;
								continue;
								IL_0114:
								num7 = num10;
								tG_BattleEvent41 = tG_BattleEvent44;
								num6 = 3;
								continue;
							}
							break;
						}
						TraceRt.E0((595147549 ^ 0x3D4F1BD7));
						goto IL_0058;
					});
					goto IL_076a;
				case 27:
					tG_BattleEvent21 = tG_BattleEvent22;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (81698373));
					goto IL_0652;
				case 31:
					tG_BattleEvent39 = obj4.flowNode;
					num5 = 0;
					if (TraceRt.On)
					{
						num3 = num5;
						tG_BattleEvent16 = tG_BattleEvent39;
						num = 25;
						continue;
					}
					goto IL_0704;
				case 20:
					tG_BattleEvent12 = tG_BattleEvent15;
					flowInput5 = flowInput6;
					TraceRt.WO((flowInput5), (15696884));
					goto IL_0814;
				case 6:
					tG_BattleEvent7.stop = flowInput4;
					tG_BattleEvent23 = obj4.flowNode;
					tG_BattleEvent24 = obj4.flowNode;
					obj7 = "Reset";
					flowHandler6 = <>c.<>9__2_5;
					if (flowHandler6 == null)
					{
						flowHandler3 = flowHandler6;
						obj3 = obj7;
						tG_BattleEvent14 = tG_BattleEvent24;
						tG_BattleEvent13 = tG_BattleEvent23;
						num = 28;
						continue;
					}
					goto IL_07f2;
				case 33:
					tG_BattleEvent31 = tG_BattleEvent;
					num4 = TraceRt.WI((num2), (ExprUtility.Multiply((292535391), (-1621282997))));
					goto IL_0832;
				case 3:
					tG_BattleEvent37 = tG_BattleEvent20;
					flowInput8 = ((FlowNode)(tG_BattleEvent19)).AddFlowInput((string)(obj6), (FlowHandler)(flowHandler5), (string)(""));
					if (TraceRt.On)
					{
						flowInput7 = flowInput8;
						tG_BattleEvent32 = tG_BattleEvent37;
						num = 32;
						continue;
					}
					goto IL_0748;
				case 1:
					tG_BattleEvent32.start = flowInput7;
					tG_BattleEvent33 = obj4.flowNode;
					tG_BattleEvent34 = obj4.flowNode;
					obj8 = "ReStart";
					flowHandler7 = <>c.<>9__2_3;
					if (flowHandler7 == null)
					{
						flowHandler8 = flowHandler7;
						obj9 = obj8;
						tG_BattleEvent35 = tG_BattleEvent34;
						tG_BattleEvent36 = tG_BattleEvent33;
						num = 10;
						continue;
					}
					goto IL_076a;
				case 11:
					tG_BattleEvent29 = tG_BattleEvent30;
					valueInput7 = valueInput8;
					TraceRt.WO((valueInput7), (178108257));
					goto IL_068c;
				case 22:
					tG_BattleEvent28.tags = valueInput6;
					tG_BattleEvent29 = obj4.flowNode;
					valueInput7 = ((FlowNode)(obj4.flowNode)).AddValueInput<bool>((string)("后排可触发"), (string)("bTriggerInBackUp"));
					if (TraceRt.On)
					{
						valueInput8 = valueInput7;
						tG_BattleEvent30 = tG_BattleEvent29;
						num = 11;
						continue;
					}
					goto IL_068c;
				case 34:
					tG_BattleEvent3.reStart = flowInput2;
					tG_BattleEvent10 = obj4.flowNode;
					tG_BattleEvent11 = obj4.flowNode;
					obj2 = "Stop";
					flowHandler2 = <>c.<>9__2_4;
					if (flowHandler2 == null)
					{
						flowHandler = flowHandler2;
						obj = obj2;
						tG_BattleEvent6 = tG_BattleEvent11;
						tG_BattleEvent5 = tG_BattleEvent10;
						num = 14;
						continue;
					}
					goto IL_07ae;
				case 8:
					tG_BattleEvent25.limitTime = valueInput3;
					tG_BattleEvent8 = obj4.flowNode;
					flowOutput = ((FlowNode)(obj4.flowNode)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						tG_BattleEvent9 = tG_BattleEvent8;
						num = 23;
						continue;
					}
					goto IL_06e6;
				case 7:
					tG_BattleEvent15.reset = flowInput6;
					return;
				case 28:
					tG_BattleEvent23 = tG_BattleEvent13;
					tG_BattleEvent24 = tG_BattleEvent14;
					obj7 = obj3;
					flowHandler6 = (<>c.<>9__2_5 = (Flow f) =>
					{
						int num6;
						if (TraceRt.On)
						{
							num6 = 3;
							goto IL_0008;
						}
						goto IL_006e;
						IL_006e:
						num6 = 0;
						goto IL_0008;
						IL_0008:
						int num7 = default;
						TG_BattleEvent tG_BattleEvent41 = default;
						while (true)
						{
							TG_BattleEvent tG_BattleEvent42;
							int num8;
							switch (num6)
							{
							case 0:
								tG_BattleEvent42 = (TG_BattleEvent)((Flow*)((nint)(&f)))->node;
								num8 = 0;
								if (TraceRt.On)
								{
									num7 = num8;
									tG_BattleEvent41 = tG_BattleEvent42;
									num6 = 1;
									continue;
								}
								goto IL_009c;
							case 1:
								tG_BattleEvent42 = tG_BattleEvent41;
								num8 = TraceRt.WI((num7), (212498797));
								goto IL_009c;
							case 2:
								{
									tG_BattleEvent41.triggerTime = num7;
									return;
								}
								IL_009c:
								num7 = num8;
								tG_BattleEvent41 = tG_BattleEvent42;
								num6 = 2;
								continue;
							}
							break;
						}
						TraceRt.E0((159406922));
						goto IL_006e;
					});
					goto IL_07f2;
				case 9:
					obj4 = new <>c__DisplayClass2_0();
					obj4.flowNode = flowNodeBase;
					tG_BattleEvent21 = obj4.flowNode;
					valueInput = ((FlowNode)(obj4.flowNode)).AddValueInput<ETriggerTarget>((string)("事件对象"), (string)("target"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tG_BattleEvent22 = tG_BattleEvent21;
						num = 27;
						continue;
					}
					goto IL_0652;
				case 29:
					tG_BattleEvent12 = tG_BattleEvent13;
					flowInput5 = ((FlowNode)(tG_BattleEvent14)).AddFlowInput((string)(obj3), (FlowHandler)(flowHandler3), (string)(""));
					if (TraceRt.On)
					{
						flowInput6 = flowInput5;
						tG_BattleEvent15 = tG_BattleEvent12;
						num = 20;
						continue;
					}
					goto IL_0814;
				case 14:
					tG_BattleEvent10 = tG_BattleEvent5;
					tG_BattleEvent11 = tG_BattleEvent6;
					obj2 = obj;
					flowHandler2 = (<>c.<>9__2_4 = (Flow f) =>
					{
						int num6;
						if (TraceRt.On)
						{
							num6 = 2;
							goto IL_0008;
						}
						goto IL_003f;
						IL_003f:
						num6 = 3;
						goto IL_0008;
						IL_0008:
						int num7 = default;
						TG_BattleEvent tG_BattleEvent41 = default;
						while (true)
						{
							TG_BattleEvent tG_BattleEvent42;
							int num8;
							switch (num6)
							{
							case 3:
								tG_BattleEvent42 = (TG_BattleEvent)((Flow*)((nint)(&f)))->node;
								num8 = 0;
								if (TraceRt.On)
								{
									num7 = num8;
									tG_BattleEvent41 = tG_BattleEvent42;
									num6 = 0;
									continue;
								}
								goto IL_0096;
							case 0:
								tG_BattleEvent42 = tG_BattleEvent41;
								num8 = TraceRt.WI((num7), (157321742));
								goto IL_0096;
							case 1:
								{
									tG_BattleEvent41.bStart = (byte)num7 != 0;
									return;
								}
								IL_0096:
								num7 = num8;
								tG_BattleEvent41 = tG_BattleEvent42;
								num6 = 1;
								continue;
							}
							break;
						}
						TraceRt.E0((408773321));
						goto IL_003f;
					});
					goto IL_07ae;
				case 23:
					tG_BattleEvent8 = tG_BattleEvent9;
					flowOutput = flowOutput2;
					TraceRt.WO((flowOutput), (1676271487 ^ 0x7CC41A23));
					goto IL_06e6;
				case 18:
					tG_BattleEvent4 = tG_BattleEvent5;
					flowInput3 = ((FlowNode)(tG_BattleEvent6)).AddFlowInput((string)(obj), (FlowHandler)(flowHandler), (string)(""));
					if (TraceRt.On)
					{
						flowInput4 = flowInput3;
						tG_BattleEvent7 = tG_BattleEvent4;
						num = 24;
						continue;
					}
					goto IL_07d0;
				case 19:
					tG_BattleEvent2 = tG_BattleEvent3;
					flowInput = flowInput2;
					TraceRt.WO((flowInput), (291471558));
					goto IL_078c;
				case 30:
					{
						tG_BattleEvent.bStart = (byte)num2 != 0;
						return;
					}
					IL_07d0:
					flowInput4 = flowInput3;
					tG_BattleEvent7 = tG_BattleEvent4;
					num = 6;
					continue;
					IL_06e6:
					flowOutput2 = flowOutput;
					tG_BattleEvent9 = tG_BattleEvent8;
					num = 5;
					continue;
					IL_07ae:
					flowHandler = flowHandler2;
					obj = obj2;
					tG_BattleEvent6 = tG_BattleEvent11;
					tG_BattleEvent5 = tG_BattleEvent10;
					num = 18;
					continue;
					IL_068c:
					valueInput8 = valueInput7;
					tG_BattleEvent30 = tG_BattleEvent29;
					num = 21;
					continue;
					IL_0726:
					flowHandler5 = flowHandler4;
					obj6 = obj5;
					tG_BattleEvent19 = tG_BattleEvent18;
					tG_BattleEvent20 = tG_BattleEvent17;
					num = 3;
					continue;
					IL_0832:
					num2 = num4;
					tG_BattleEvent = tG_BattleEvent31;
					num = 30;
					continue;
					IL_07f2:
					flowHandler3 = flowHandler6;
					obj3 = obj7;
					tG_BattleEvent14 = tG_BattleEvent24;
					tG_BattleEvent13 = tG_BattleEvent23;
					num = 29;
					continue;
					IL_0814:
					flowInput6 = flowInput5;
					tG_BattleEvent15 = tG_BattleEvent12;
					num = 7;
					continue;
					IL_066e:
					valueInput6 = valueInput9;
					tG_BattleEvent28 = tG_BattleEvent38;
					num = 22;
					continue;
					IL_0652:
					valueInput2 = valueInput;
					tG_BattleEvent22 = tG_BattleEvent21;
					num = 0;
					continue;
					IL_076a:
					flowHandler8 = flowHandler7;
					obj9 = obj8;
					tG_BattleEvent35 = tG_BattleEvent34;
					tG_BattleEvent36 = tG_BattleEvent33;
					num = 16;
					continue;
					IL_078c:
					flowInput2 = flowInput;
					tG_BattleEvent3 = tG_BattleEvent2;
					num = 34;
					continue;
					IL_0748:
					flowInput7 = flowInput8;
					tG_BattleEvent32 = tG_BattleEvent37;
					num = 1;
					continue;
					IL_06c8:
					valueInput3 = valueInput5;
					tG_BattleEvent25 = tG_BattleEvent27;
					num = 8;
					continue;
					IL_0704:
					num3 = num5;
					tG_BattleEvent16 = tG_BattleEvent39;
					num = 13;
					continue;
					IL_06aa:
					valueInput4 = valueInput10;
					tG_BattleEvent26 = tG_BattleEvent40;
					num = 35;
					continue;
				}
				break;
			}
			TraceRt.E0((0x10540C12 ^ 62866299));
			goto IL_00e3;
		}
	}
}
