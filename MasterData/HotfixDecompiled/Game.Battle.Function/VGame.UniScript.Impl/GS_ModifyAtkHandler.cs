namespace VGame.UniScript.Impl
{
	public class GS_ModifyAtkHandler : AFlowNodeHandler<GS_ModifyAtk>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_ModifyAtk self;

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
					GS_ModifyAtkHandler.Apply((GS_ModifyAtk)(self), (((ValueInput<FP>)(self.percent)).value), (((ValueInput<FP>)(self.finalPercent)).value));
					((FlowOutput)(self.output)).Call((f));
					return;
				}
				TraceRt.E0((436520736));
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
					GS_ModifyAtkHandler.Apply((GS_ModifyAtk)(self), (FP.Zero), (FP.Zero));
					((FlowOutput)(self.output)).Call((f));
					return;
				}
				TraceRt.E0((399344505));
				goto IL_002f;
			}
		}

		public override void RegisterPorts(GS_ModifyAtk self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_01f9;
			IL_01f9:
			num = 10;
			goto IL_000b;
			IL_000b:
			GS_ModifyAtk gS_ModifyAtk2 = default;
			ValueInput<FP> valueInput = default;
			GS_ModifyAtk gS_ModifyAtk4 = default;
			ValueInput<bool> valueInput3 = default;
			<>c__DisplayClass0_0 obj = default;
			ValueInput<EOwnerType> valueInput5 = default;
			GS_ModifyAtk gS_ModifyAtk6 = default;
			GS_ModifyAtk gS_ModifyAtk9 = default;
			ValueInput<FP> valueInput7 = default;
			FlowOutput flowOutput = default;
			GS_ModifyAtk gS_ModifyAtk = default;
			while (true)
			{
				GS_ModifyAtk gS_ModifyAtk10;
				ValueInput<FP> valueInput8;
				GS_ModifyAtk gS_ModifyAtk5;
				ValueInput<EOwnerType> valueInput4;
				GS_ModifyAtk gS_ModifyAtk7;
				FlowOutput flowOutput2;
				GS_ModifyAtk gS_ModifyAtk8;
				ValueInput<FP> valueInput6;
				GS_ModifyAtk gS_ModifyAtk3;
				ValueInput<bool> valueInput2;
				switch (num)
				{
				case 4:
					gS_ModifyAtk10 = gS_ModifyAtk2;
					valueInput8 = valueInput;
					TraceRt.WO((valueInput8), (448337175));
					goto IL_025f;
				case 11:
					gS_ModifyAtk4.isEnemy = valueInput3;
					gS_ModifyAtk5 = obj.self;
					valueInput4 = ((ValueInput<EOwnerType>)(((FlowNode)(obj.self)).AddValueInput<EOwnerType>((string)("对象类型"), (string)("ownerType")))).SetDefaultAndSerializedValue((EOwnerType)(ExprUtility.Multiply((-1691519837), (0))));
					if (TraceRt.On)
					{
						valueInput5 = valueInput4;
						gS_ModifyAtk6 = gS_ModifyAtk5;
						num = 1;
						continue;
					}
					goto IL_029b;
				case 0:
					gS_ModifyAtk9.percent = valueInput7;
					gS_ModifyAtk10 = obj.self;
					valueInput8 = ((FlowNode)(obj.self)).AddValueInput<FP>((string)("FinalPercent"), (string)("FinalPercent"));
					if (TraceRt.On)
					{
						valueInput = valueInput8;
						gS_ModifyAtk2 = gS_ModifyAtk10;
						num = 4;
						continue;
					}
					goto IL_025f;
				case 1:
					gS_ModifyAtk5 = gS_ModifyAtk6;
					valueInput4 = valueInput5;
					TraceRt.WO((valueInput4), (1648005647 ^ 0x6ED5F883));
					goto IL_029b;
				case 9:
					gS_ModifyAtk6.ownerType = valueInput5;
					gS_ModifyAtk7 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ModifyAtk = gS_ModifyAtk7;
						num = 5;
						continue;
					}
					goto IL_02b9;
				case 7:
					gS_ModifyAtk8 = gS_ModifyAtk9;
					valueInput6 = valueInput7;
					TraceRt.WO((valueInput6), (366787186));
					goto IL_0243;
				case 6:
					gS_ModifyAtk3 = gS_ModifyAtk4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (363615017));
					goto IL_027d;
				case 10:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_ModifyAtk8 = obj.self;
					valueInput6 = ((FlowNode)(obj.self)).AddValueInput<FP>((string)("Percent"), (string)("Percent"));
					if (TraceRt.On)
					{
						valueInput7 = valueInput6;
						gS_ModifyAtk9 = gS_ModifyAtk8;
						num = 7;
						continue;
					}
					goto IL_0243;
				case 5:
					gS_ModifyAtk7 = gS_ModifyAtk;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (418166307));
					goto IL_02b9;
				case 3:
					gS_ModifyAtk2.finalPercent = valueInput;
					gS_ModifyAtk3 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("获取敌方"), (string)("isEnemy"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_ModifyAtk4 = gS_ModifyAtk3;
						num = 6;
						continue;
					}
					goto IL_027d;
				case 2:
					{
						gS_ModifyAtk.output = flowOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("Enable"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("Disable"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_025f:
					valueInput = valueInput8;
					gS_ModifyAtk2 = gS_ModifyAtk10;
					num = 3;
					continue;
					IL_027d:
					valueInput3 = valueInput2;
					gS_ModifyAtk4 = gS_ModifyAtk3;
					num = 11;
					continue;
					IL_0243:
					valueInput7 = valueInput6;
					gS_ModifyAtk9 = gS_ModifyAtk8;
					num = 0;
					continue;
					IL_029b:
					valueInput5 = valueInput4;
					gS_ModifyAtk6 = gS_ModifyAtk5;
					num = 9;
					continue;
					IL_02b9:
					flowOutput = flowOutput2;
					gS_ModifyAtk = gS_ModifyAtk7;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((340885982));
			goto IL_01f9;
		}

		private unsafe static void Apply(GS_ModifyAtk self, FP pct, FP finalPct)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_0169;
			IL_0169:
			num = 7;
			goto IL_000c;
			IL_000c:
			EOwnerType eOwnerType = default;
			object obj4 = default;
			Graph graph2 = default;
			Entity entity = default;
			object obj = default;
			object obj2 = default;
			List<Entity> list = default;
			int num2 = default;
			while (true)
			{
				object obj3;
				object obj5;
				switch (num)
				{
				case 6:
					eOwnerType = ((ValueInput<EOwnerType>)(self.ownerType)).value;
					if (eOwnerType == (EOwnerType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						continue;
					}
					goto IL_0152;
				case 4:
					obj3 = obj4;
					obj5 = graph2.name;
					goto IL_01a1;
				case 2:
					GS_ModifyAtkHandler.ApplyOne((Entity)(entity), (pct), (finalPct), (GS_ModifyAtk)(self));
					return;
				case 1:
				{
					Graph graph = ((Node)(self)).graph;
					if (graph == null)
					{
						graph2 = graph;
						obj4 = "GS_ModifyAtk: 对象类型不能为Team(队伍没有攻击力), 已按Character处理. Graph: {0}, Node: {1}";
						num = 8;
					}
					else
					{
						graph2 = graph;
						obj4 = "GS_ModifyAtk: 对象类型不能为Team(队伍没有攻击力), 已按Character处理. Graph: {0}, Node: {1}";
						num = 4;
					}
					continue;
				}
				case 7:
					entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity != null)
					{
						num = 6;
						continue;
					}
					return;
				case 8:
					obj3 = obj4;
					obj5 = null;
					goto IL_01a1;
				case 3:
					Log.Warning((string)(ZString.Format((string)(obj), (string)(obj2), (string)(((Node)(self)).name))));
					eOwnerType = (EOwnerType)(0);
					goto IL_0152;
				case 5:
					{
						PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (num2 >= list.Count)
									{
										return;
									}
									num = 2;
									continue;
								case 2:
									GS_ModifyAtkHandler.ApplyOne((Entity)(list[num2]), (pct), (finalPct), (GS_ModifyAtk)(self));
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									break;
								default:
									((Entity)(entity)).GetRelativeEntity((EOwnerType)((int)eOwnerType), ((((ValueInput<bool>)(self.isEnemy)).value ? ((byte)1) : ((byte)0))) != 0, (List<Entity>)(list));
									num2 = 0;
									break;
								}
								num = 0;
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
					IL_01a1:
					obj2 = obj5;
					obj = obj3;
					num = 3;
					continue;
					IL_0152:
					num = ((eOwnerType == EOwnerType.Character) ? 2 : 5);
					continue;
				}
				break;
			}
			int num3 = 192801611;
			long serializedValue = pct._serializedValue;
			int num4 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = finalPct._serializedValue;
			TraceRt.E2((num3), (num4), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_0169;
		}

		private static void ApplyOne(Entity target, FP pct, FP finalPct, GS_ModifyAtk self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_008e;
			IL_008e:
			num = 1;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					obj = ((Entity)(target)).GetComponent<NumericComponent>();
					goto IL_00a0;
				case 4:
					numericComponent = (NumericComponent)obj2;
					if (numericComponent == null)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					if (target == null)
					{
						obj = null;
						goto IL_00a0;
					}
					num = 3;
					continue;
				case 0:
					{
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(34), (ENumericPart)(3), (pct), (((Node)(self)).rootGraph));
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(34), (ENumericPart)(5), (finalPct), (((Node)(self)).rootGraph));
						return;
					}
					IL_00a0:
					obj2 = obj;
					num = 4;
					continue;
				}
				break;
			}
			int num2 = 223132917;
			long serializedValue = pct._serializedValue;
			int num3 = (int)(serializedValue ^ (serializedValue >> 32));
			long serializedValue2 = finalPct._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_008e;
		}
	}
}
