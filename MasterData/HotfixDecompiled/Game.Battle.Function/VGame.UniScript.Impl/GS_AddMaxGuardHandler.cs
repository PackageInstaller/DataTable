namespace VGame.UniScript.Impl
{
	public class GS_AddMaxGuardHandler : AFlowNodeHandler<GS_AddMaxGuard>
	{
		public override void RegisterPorts(GS_AddMaxGuard self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_010c;
			IL_010c:
			num = 8;
			goto IL_000b;
			IL_000b:
			GS_AddMaxGuard gS_AddMaxGuard10 = default;
			ValueInput<Entity> valueInput8 = default;
			GS_AddMaxGuard gS_AddMaxGuard5 = default;
			ValueInput<bool> valueInput4 = default;
			ValueInput<EOwnerType> valueInput6 = default;
			GS_AddMaxGuard gS_AddMaxGuard7 = default;
			FlowOutput flowOutput = default;
			GS_AddMaxGuard gS_AddMaxGuard = default;
			GS_AddMaxGuard gS_AddMaxGuard3 = default;
			ValueInput<FP> valueInput2 = default;
			while (true)
			{
				GS_AddMaxGuard gS_AddMaxGuard9;
				ValueInput<Entity> valueInput7;
				GS_AddMaxGuard gS_AddMaxGuard6;
				ValueInput<EOwnerType> valueInput5;
				GS_AddMaxGuard gS_AddMaxGuard8;
				FlowOutput flowOutput2;
				GS_AddMaxGuard gS_AddMaxGuard4;
				ValueInput<bool> valueInput3;
				GS_AddMaxGuard gS_AddMaxGuard2;
				ValueInput<FP> valueInput;
				switch (num)
				{
				case 1:
					gS_AddMaxGuard9 = gS_AddMaxGuard10;
					valueInput7 = valueInput8;
					TraceRt.WO((valueInput7), (410762231));
					goto IL_01f9;
				case 4:
					gS_AddMaxGuard5.isEnemy = valueInput4;
					gS_AddMaxGuard6 = self;
					valueInput5 = ((ValueInput<EOwnerType>)(((FlowNode)(self)).AddValueInput<EOwnerType>((string)("对象类型"), (string)("ownerType")))).SetDefaultAndSerializedValue((EOwnerType)(0));
					if (TraceRt.On)
					{
						valueInput6 = valueInput5;
						gS_AddMaxGuard7 = gS_AddMaxGuard6;
						num = 9;
						continue;
					}
					goto IL_024f;
				case 2:
					gS_AddMaxGuard7.ownerType = valueInput6;
					gS_AddMaxGuard8 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_AddMaxGuard = gS_AddMaxGuard8;
						num = 11;
						continue;
					}
					goto IL_026d;
				case 3:
					gS_AddMaxGuard3.percentAdd = valueInput2;
					gS_AddMaxGuard4 = self;
					valueInput3 = ((FlowNode)(self)).AddValueInput<bool>((string)("获取敌方"), (string)("isEnemy"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_AddMaxGuard5 = gS_AddMaxGuard4;
						num = 6;
						continue;
					}
					goto IL_0231;
				case 7:
					gS_AddMaxGuard10.owner = valueInput8;
					gS_AddMaxGuard2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<FP>((string)("PercentAdd"), (string)("PercentAdd"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_AddMaxGuard3 = gS_AddMaxGuard2;
						num = 0;
						continue;
					}
					goto IL_0214;
				case 8:
					gS_AddMaxGuard9 = self;
					valueInput7 = ((FlowNode)(self)).AddValueInput<Entity>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput8 = valueInput7;
						gS_AddMaxGuard10 = gS_AddMaxGuard9;
						num = 1;
						continue;
					}
					goto IL_01f9;
				case 11:
					gS_AddMaxGuard8 = gS_AddMaxGuard;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (112396810));
					goto IL_026d;
				case 9:
					gS_AddMaxGuard6 = gS_AddMaxGuard7;
					valueInput5 = valueInput6;
					TraceRt.WO((valueInput5), (150938017));
					goto IL_024f;
				case 6:
					gS_AddMaxGuard4 = gS_AddMaxGuard5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (231225849));
					goto IL_0231;
				case 0:
					gS_AddMaxGuard2 = gS_AddMaxGuard3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (0x519CBAD5 ^ 1229040663));
					goto IL_0214;
				case 10:
					{
						gS_AddMaxGuard.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_01f9:
					valueInput8 = valueInput7;
					gS_AddMaxGuard10 = gS_AddMaxGuard9;
					num = 7;
					continue;
					IL_0214:
					valueInput2 = valueInput;
					gS_AddMaxGuard3 = gS_AddMaxGuard2;
					num = 3;
					continue;
					IL_024f:
					valueInput6 = valueInput5;
					gS_AddMaxGuard7 = gS_AddMaxGuard6;
					num = 2;
					continue;
					IL_0231:
					valueInput4 = valueInput3;
					gS_AddMaxGuard5 = gS_AddMaxGuard4;
					num = 4;
					continue;
					IL_026d:
					flowOutput = flowOutput2;
					gS_AddMaxGuard = gS_AddMaxGuard8;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((0x57CEC37D ^ 1203220823));
			goto IL_010c;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0094;
			IL_0094:
			num = 3;
			goto IL_000c;
			IL_000c:
			GS_AddMaxGuard gS_AddMaxGuard = default;
			Graph graph2 = default;
			object obj3 = default;
			Entity entity = default;
			Entity entity4 = default;
			Entity entity2 = default;
			FP fP = default;
			EOwnerType eOwnerType = default;
			object obj = default;
			object obj2 = default;
			List<Entity> list = default;
			int num2 = default;
			while (true)
			{
				Entity entity3;
				object obj4;
				object obj5;
				switch (num)
				{
				case 5:
				{
					Graph graph = ((Node)(gS_AddMaxGuard)).graph;
					if (graph == null)
					{
						graph2 = graph;
						obj3 = "GS_AddMaxGuard: 对象类型不能为Team(队伍没有耐力), 已按Character处理. Graph: {0}, Node: {1}";
						num = 7;
					}
					else
					{
						graph2 = graph;
						obj3 = "GS_AddMaxGuard: 对象类型不能为Team(队伍没有耐力), 已按Character处理. Graph: {0}, Node: {1}";
						num = 6;
					}
					continue;
				}
				case 1:
					entity = entity4;
					if (entity != null)
					{
						num = 0;
						continue;
					}
					goto IL_02d2;
				case 9:
					entity3 = entity2;
					goto IL_01d0;
				case 6:
					obj4 = obj3;
					obj5 = graph2.name;
					goto IL_01b2;
				case 2:
					entity3 = ((ValueInput<Entity>)(gS_AddMaxGuard.owner)).value;
					if (entity3 == null)
					{
						entity4 = entity3;
						num = 9;
						continue;
					}
					goto IL_01d0;
				case 7:
					obj4 = obj3;
					obj5 = null;
					goto IL_01b2;
				case 3:
					gS_AddMaxGuard = ((Flow*)((nint)(&f)))->node as GS_AddMaxGuard;
					fP = ((ValueInput<FP>)(gS_AddMaxGuard.percentAdd)).value;
					entity2 = ((Node)(gS_AddMaxGuard)).GraphAgent<Entity>();
					eOwnerType = ((ValueInput<EOwnerType>)(gS_AddMaxGuard.ownerType)).value;
					if (eOwnerType == (EOwnerType)(1))
					{
						num = 5;
						continue;
					}
					goto IL_00db;
				case 8:
					Log.Warning((string)(ZString.Format((string)(obj), (string)(obj2), (string)(((Node)(gS_AddMaxGuard)).name))));
					eOwnerType = (EOwnerType)ExprUtility.Multiply((-1691519837), (0));
					goto IL_00db;
				case 0:
					{
						PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									GS_AddMaxGuardHandler.ApplyOne((Entity)(list[num2]), (fP), (GS_AddMaxGuard)(gS_AddMaxGuard));
									num2 = ExprUtility.Add((num2), (1));
									break;
								case 2:
									if (num2 >= list.Count)
									{
										goto end_IL_01f3;
									}
									num = 1;
									continue;
								default:
									((Entity)(entity)).GetRelativeEntity((EOwnerType)((int)eOwnerType), ((((ValueInput<bool>)(gS_AddMaxGuard.isEnemy)).value ? ((byte)1) : ((byte)0))) != 0, (List<Entity>)(list));
									num2 = 0;
									break;
								}
								num = 2;
								continue;
								end_IL_01f3:
								break;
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
						goto IL_02d2;
					}
					IL_00db:
					num = 2;
					continue;
					IL_02d2:
					switch (0)
					{
					}
					((FlowOutput)(gS_AddMaxGuard.output)).Call((f));
					return;
					IL_01b2:
					obj2 = obj5;
					obj = obj4;
					num = 8;
					continue;
					IL_01d0:
					entity4 = entity3;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((319271818));
			goto IL_0094;
		}

		private static void ApplyOne(Entity modifyTarget, FP percentAdd, GS_AddMaxGuard self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 3;
			goto IL_0008;
			IL_0008:
			NumericComponent numericComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = ((Entity)(modifyTarget)).GetComponent<NumericComponent>();
					goto IL_008b;
				case 3:
					if (modifyTarget != null)
					{
						num = 2;
						continue;
					}
					obj2 = null;
					goto IL_008b;
				case 0:
					numericComponent = (NumericComponent)obj;
					if (numericComponent == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					{
						FP fP = (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(2))) * (percentAdd);
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(2), (ENumericPart)(7), (fP), (((Node)(self)).rootGraph));
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(2), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (fP), (((Node)(self)).rootGraph));
						return;
					}
					IL_008b:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			int num2 = 29218138;
			long serializedValue = percentAdd._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0071;
		}
	}
}
