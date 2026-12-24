namespace VGame.UniScript.Impl
{
	public class GS_AdjustAtkHandler : AFlowNodeHandler<GS_AdjustAtk>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_AdjustAtk self;

			internal void <RegisterPorts>b__0(Flow f)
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
					GS_AdjustAtkHandler.Apply((GS_AdjustAtk)(self), (((ValueInput<FP>)(self.percent)).value), (((ValueInput<FP>)(self.finalPercent)).value));
					((FlowOutput)(self.outEnable)).Call((f));
					return;
				}
				TraceRt.E0((475721168));
				goto IL_0029;
			}

			internal void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					GS_AdjustAtkHandler.Apply((GS_AdjustAtk)(self), (FP.Zero), (FP.Zero));
					((FlowOutput)(self.outDisable)).Call((f));
					return;
				}
				TraceRt.E0((148004506));
				goto IL_002f;
			}
		}

		public override void RegisterPorts(GS_AdjustAtk self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0285;
			IL_0285:
			num = 11;
			goto IL_000b;
			IL_000b:
			GS_AdjustAtk gS_AdjustAtk = default;
			FlowOutput flowOutput = default;
			GS_AdjustAtk gS_AdjustAtk3 = default;
			ValueInput<bool> valueInput2 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<EOwnerType> valueInput7 = default;
			GS_AdjustAtk gS_AdjustAtk10 = default;
			GS_AdjustAtk gS_AdjustAtk5 = default;
			ValueInput<FP> valueInput4 = default;
			GS_AdjustAtk gS_AdjustAtk7 = default;
			FlowOutput flowOutput2 = default;
			GS_AdjustAtk gS_AdjustAtk4 = default;
			ValueInput<FP> valueInput3 = default;
			while (true)
			{
				GS_AdjustAtk gS_AdjustAtk8;
				FlowOutput flowOutput3;
				GS_AdjustAtk gS_AdjustAtk9;
				ValueInput<EOwnerType> valueInput6;
				GS_AdjustAtk gS_AdjustAtk6;
				ValueInput<FP> valueInput5;
				GS_AdjustAtk gS_AdjustAtk12;
				FlowOutput flowOutput4;
				GS_AdjustAtk gS_AdjustAtk11;
				ValueInput<FP> valueInput8;
				GS_AdjustAtk gS_AdjustAtk2;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 4:
					gS_AdjustAtk8 = gS_AdjustAtk;
					flowOutput3 = flowOutput;
					TraceRt.WO((flowOutput3), (272094318));
					goto IL_033c;
				case 8:
					gS_AdjustAtk3.isEnemy = valueInput2;
					gS_AdjustAtk9 = obj.self;
					valueInput6 = ((ValueInput<EOwnerType>)(((FlowNode)(obj.self)).AddValueInput<EOwnerType>((string)("对象类型"), (string)("ownerType")))).SetDefaultAndSerializedValue((EOwnerType)(0));
					if (TraceRt.On)
					{
						valueInput7 = valueInput6;
						gS_AdjustAtk10 = gS_AdjustAtk9;
						num = 6;
						continue;
					}
					goto IL_0300;
				case 13:
					gS_AdjustAtk6 = gS_AdjustAtk5;
					valueInput5 = valueInput4;
					TraceRt.WO((valueInput5), (18800003));
					goto IL_02a8;
				case 1:
					gS_AdjustAtk12 = gS_AdjustAtk7;
					flowOutput4 = flowOutput2;
					TraceRt.WO((flowOutput4), (435648626));
					goto IL_031e;
				case 7:
					gS_AdjustAtk10.ownerType = valueInput7;
					gS_AdjustAtk12 = obj.self;
					flowOutput4 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput4;
						gS_AdjustAtk7 = gS_AdjustAtk12;
						num = 1;
						continue;
					}
					goto IL_031e;
				case 11:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_AdjustAtk6 = obj.self;
					valueInput5 = ((FlowNode)(obj.self)).AddValueInput<FP>((string)("Percent"), (string)("Percent"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput5;
						gS_AdjustAtk5 = gS_AdjustAtk6;
						num = 13;
						continue;
					}
					goto IL_02a8;
				case 6:
					gS_AdjustAtk9 = gS_AdjustAtk10;
					valueInput6 = valueInput7;
					TraceRt.WO((valueInput6), (351400021));
					goto IL_0300;
				case 12:
					gS_AdjustAtk11 = gS_AdjustAtk4;
					valueInput8 = valueInput3;
					TraceRt.WO((valueInput8), (312941560));
					goto IL_02c4;
				case 3:
					gS_AdjustAtk5.percent = valueInput4;
					gS_AdjustAtk11 = obj.self;
					valueInput8 = ((FlowNode)(obj.self)).AddValueInput<FP>((string)("FinalPercent"), (string)("FinalPercent"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput8;
						gS_AdjustAtk4 = gS_AdjustAtk11;
						num = 12;
						continue;
					}
					goto IL_02c4;
				case 5:
					gS_AdjustAtk7.outEnable = flowOutput2;
					gS_AdjustAtk8 = obj.self;
					flowOutput3 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput3;
						gS_AdjustAtk = gS_AdjustAtk8;
						num = 4;
						continue;
					}
					goto IL_033c;
				case 0:
					gS_AdjustAtk4.finalPercent = valueInput3;
					gS_AdjustAtk2 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("获取敌方"), (string)("isEnemy"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_AdjustAtk3 = gS_AdjustAtk2;
						num = 9;
						continue;
					}
					goto IL_02e2;
				case 9:
					gS_AdjustAtk2 = gS_AdjustAtk3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (252723416));
					goto IL_02e2;
				case 10:
					{
						gS_AdjustAtk.outDisable = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("Enable"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("Disable"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_02a8:
					valueInput4 = valueInput5;
					gS_AdjustAtk5 = gS_AdjustAtk6;
					num = 3;
					continue;
					IL_02e2:
					valueInput2 = valueInput;
					gS_AdjustAtk3 = gS_AdjustAtk2;
					num = 8;
					continue;
					IL_033c:
					flowOutput = flowOutput3;
					gS_AdjustAtk = gS_AdjustAtk8;
					num = 10;
					continue;
					IL_02c4:
					valueInput3 = valueInput8;
					gS_AdjustAtk4 = gS_AdjustAtk11;
					num = 0;
					continue;
					IL_0300:
					valueInput7 = valueInput6;
					gS_AdjustAtk10 = gS_AdjustAtk9;
					num = 7;
					continue;
					IL_031e:
					flowOutput2 = flowOutput4;
					gS_AdjustAtk7 = gS_AdjustAtk12;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((131299702));
			goto IL_0285;
		}

		private unsafe static void Apply(GS_AdjustAtk self, FP pct, FP finalPct)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_00ef;
			IL_00ef:
			num = 2;
			goto IL_000c;
			IL_000c:
			EOwnerType eOwnerType = default;
			object obj = default;
			object obj2 = default;
			Entity entity = default;
			object obj3 = default;
			Graph graph2 = default;
			List<Entity> list = default;
			int num2 = default;
			while (true)
			{
				object obj4;
				object obj5;
				switch (num)
				{
				case 5:
					eOwnerType = ((ValueInput<EOwnerType>)(self.ownerType)).value;
					if (eOwnerType == (EOwnerType)(1))
					{
						num = 7;
						continue;
					}
					goto IL_008e;
				case 4:
					Log.Warning((string)(ZString.Format((string)(obj), (string)(obj2), (string)(((Node)(self)).name))));
					eOwnerType = (EOwnerType)(0);
					goto IL_008e;
				case 8:
					GS_AdjustAtkHandler.ApplyOne((Entity)(entity), (pct), (finalPct), (GS_AdjustAtk)(self));
					return;
				case 1:
					obj4 = obj3;
					obj5 = graph2.name;
					goto IL_018f;
				case 6:
					obj4 = obj3;
					obj5 = null;
					goto IL_018f;
				case 7:
				{
					Graph graph = ((Node)(self)).graph;
					if (graph == null)
					{
						graph2 = graph;
						obj3 = "GS_AdjustAtk: 对象类型不能为Team(队伍没有攻击力), 已按Character处理. Graph: {0}, Node: {1}";
						num = 6;
					}
					else
					{
						graph2 = graph;
						obj3 = "GS_AdjustAtk: 对象类型不能为Team(队伍没有攻击力), 已按Character处理. Graph: {0}, Node: {1}";
						num = 1;
					}
					continue;
				}
				case 2:
					entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity != null)
					{
						num = 5;
						continue;
					}
					return;
				case 0:
					{
						PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
						try
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									GS_AdjustAtkHandler.ApplyOne((Entity)(list[num2]), (pct), (finalPct), (GS_AdjustAtk)(self));
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_0201;
								default:
									((Entity)(entity)).GetRelativeEntity((EOwnerType)((int)eOwnerType), ((((ValueInput<bool>)(self.isEnemy)).value ? ((byte)1) : ((byte)0))) != 0, (List<Entity>)(list));
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0201;
								case 1:
									{
										if (num2 < list.Count)
										{
											num = 0;
											break;
										}
										return;
									}
									IL_0201:
									num = 1;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_008e:
					num = ((eOwnerType != EOwnerType.Character) ? 0 : 8);
					continue;
					IL_018f:
					obj2 = obj5;
					obj = obj4;
					num = 4;
					continue;
				}
				break;
			}
			int num3 = ExprUtility.Xor((-433229620), (-186983809));
			long serializedValue = pct._serializedValue;
			int num4 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = finalPct._serializedValue;
			TraceRt.E2((num3), (num4), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_00ef;
		}

		private static void ApplyOne(Entity target, FP pct, FP finalPct, GS_AdjustAtk self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003c;
			IL_003c:
			num = 3;
			goto IL_0008;
			IL_0008:
			NumericComponent numericComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					if (target == null)
					{
						obj = null;
						goto IL_009a;
					}
					num = 2;
					continue;
				case 0:
					numericComponent = (NumericComponent)obj2;
					if (numericComponent != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					obj = ((Entity)(target)).GetComponent<NumericComponent>();
					goto IL_009a;
				case 4:
					{
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(34), (ENumericPart)(3), (pct), (((Node)(self)).rootGraph));
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(34), (ENumericPart)(5), (finalPct), (((Node)(self)).rootGraph));
						return;
					}
					IL_009a:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			int num2 = 63171435;
			long serializedValue = pct._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = finalPct._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_003c;
		}
	}
}
