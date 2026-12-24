namespace VGame.UniScript.Impl
{
	public class GS_ModifyNumericByNameHandler : AFlowNodeHandler<GS_ModifyNumericByName>
	{
		public override void RegisterPorts(GS_ModifyNumericByName self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0142;
			IL_0142:
			num = 4;
			goto IL_000b;
			IL_000b:
			GS_ModifyNumericByName gS_ModifyNumericByName9 = default;
			ValueInput<Unit> valueInput7 = default;
			GS_ModifyNumericByName gS_ModifyNumericByName2 = default;
			ValueInput<string> valueInput = default;
			GS_ModifyNumericByName gS_ModifyNumericByName = default;
			FlowOutput flowOutput = default;
			GS_ModifyNumericByName gS_ModifyNumericByName10 = default;
			ValueInput<EOwnerType> valueInput8 = default;
			GS_ModifyNumericByName gS_ModifyNumericByName4 = default;
			ValueInput<FP> valueInput3 = default;
			GS_ModifyNumericByName gS_ModifyNumericByName7 = default;
			ValueInput<bool> valueInput5 = default;
			while (true)
			{
				GS_ModifyNumericByName gS_ModifyNumericByName12;
				ValueInput<Unit> valueInput10;
				GS_ModifyNumericByName gS_ModifyNumericByName8;
				ValueInput<string> valueInput6;
				GS_ModifyNumericByName gS_ModifyNumericByName5;
				FlowOutput flowOutput2;
				GS_ModifyNumericByName gS_ModifyNumericByName11;
				ValueInput<EOwnerType> valueInput9;
				GS_ModifyNumericByName gS_ModifyNumericByName3;
				ValueInput<FP> valueInput2;
				GS_ModifyNumericByName gS_ModifyNumericByName6;
				ValueInput<bool> valueInput4;
				switch (num)
				{
				case 2:
					gS_ModifyNumericByName12 = gS_ModifyNumericByName9;
					valueInput10 = valueInput7;
					TraceRt.WO((valueInput10), (455527463));
					goto IL_0277;
				case 3:
					gS_ModifyNumericByName8 = gS_ModifyNumericByName2;
					valueInput6 = valueInput;
					TraceRt.WO((valueInput6), (42844313));
					goto IL_023f;
				case 1:
					gS_ModifyNumericByName5 = gS_ModifyNumericByName;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (244002003));
					goto IL_02d1;
				case 7:
					gS_ModifyNumericByName11 = gS_ModifyNumericByName10;
					valueInput9 = valueInput8;
					TraceRt.WO((valueInput9), (459172590));
					goto IL_02b3;
				case 12:
					gS_ModifyNumericByName4.attrValue = valueInput3;
					gS_ModifyNumericByName12 = self;
					valueInput10 = ((FlowNode)(self)).AddValueInput<Unit>((string)("添加目标"), (string)("添加目标"));
					if (TraceRt.On)
					{
						valueInput7 = valueInput10;
						gS_ModifyNumericByName9 = gS_ModifyNumericByName12;
						num = 2;
						continue;
					}
					goto IL_0277;
				case 10:
					gS_ModifyNumericByName7.isEnemy = valueInput5;
					gS_ModifyNumericByName11 = self;
					valueInput9 = ((ValueInput<EOwnerType>)(((FlowNode)(self)).AddValueInput<EOwnerType>((string)("对象类型"), (string)("ownerType")))).SetDefaultAndSerializedValue((EOwnerType)(0));
					if (TraceRt.On)
					{
						valueInput8 = valueInput9;
						gS_ModifyNumericByName10 = gS_ModifyNumericByName11;
						num = 7;
						continue;
					}
					goto IL_02b3;
				case 0:
					gS_ModifyNumericByName10.ownerType = valueInput8;
					gS_ModifyNumericByName5 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ModifyNumericByName = gS_ModifyNumericByName5;
						num = 1;
						continue;
					}
					goto IL_02d1;
				case 5:
					gS_ModifyNumericByName3 = gS_ModifyNumericByName4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (138787357));
					goto IL_025a;
				case 13:
					gS_ModifyNumericByName9.target = valueInput7;
					gS_ModifyNumericByName6 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<bool>((string)("获取敌方"), (string)("isEnemy"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput4;
						gS_ModifyNumericByName7 = gS_ModifyNumericByName6;
						num = 11;
						continue;
					}
					goto IL_0295;
				case 4:
					gS_ModifyNumericByName8 = self;
					valueInput6 = ((FlowNode)(self)).AddValueInput<string>((string)("属性名"), (string)("属性名"));
					if (TraceRt.On)
					{
						valueInput = valueInput6;
						gS_ModifyNumericByName2 = gS_ModifyNumericByName8;
						num = 3;
						continue;
					}
					goto IL_023f;
				case 11:
					gS_ModifyNumericByName6 = gS_ModifyNumericByName7;
					valueInput4 = valueInput5;
					TraceRt.WO((valueInput4), (63868187));
					goto IL_0295;
				case 9:
					gS_ModifyNumericByName2.attrName = valueInput;
					gS_ModifyNumericByName3 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<FP>((string)("属性值"), (string)("属性值"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_ModifyNumericByName4 = gS_ModifyNumericByName3;
						num = 5;
						continue;
					}
					goto IL_025a;
				case 8:
					{
						gS_ModifyNumericByName.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_02d1:
					flowOutput = flowOutput2;
					gS_ModifyNumericByName = gS_ModifyNumericByName5;
					num = 8;
					continue;
					IL_0295:
					valueInput5 = valueInput4;
					gS_ModifyNumericByName7 = gS_ModifyNumericByName6;
					num = 10;
					continue;
					IL_025a:
					valueInput3 = valueInput2;
					gS_ModifyNumericByName4 = gS_ModifyNumericByName3;
					num = 12;
					continue;
					IL_023f:
					valueInput = valueInput6;
					gS_ModifyNumericByName2 = gS_ModifyNumericByName8;
					num = 9;
					continue;
					IL_0277:
					valueInput7 = valueInput10;
					gS_ModifyNumericByName9 = gS_ModifyNumericByName12;
					num = 13;
					continue;
					IL_02b3:
					valueInput8 = valueInput9;
					gS_ModifyNumericByName10 = gS_ModifyNumericByName11;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((379079062));
			goto IL_0142;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_00cb;
			IL_00cb:
			num = 5;
			goto IL_000c;
			IL_000c:
			Entity entity = default;
			GS_ModifyNumericByName gS_ModifyNumericByName = default;
			FP fP = default;
			string text = default;
			EOwnerType eOwnerType = default;
			object obj4 = default;
			Graph graph = default;
			object obj = default;
			object obj2 = default;
			List<Entity> list = default;
			int num2 = default;
			Unit unit = default;
			while (true)
			{
				object obj3;
				object obj5;
				switch (num)
				{
				case 4:
					entity = ((Node)(gS_ModifyNumericByName)).GraphAgent<Entity>();
					goto IL_00fd;
				case 5:
					gS_ModifyNumericByName = ((Flow*)((nint)(&f)))->node as GS_ModifyNumericByName;
					fP = ((ValueInput<FP>)(gS_ModifyNumericByName.attrValue)).value;
					text = ((ValueInput<string>)(gS_ModifyNumericByName.attrName)).value;
					eOwnerType = ((ValueInput<EOwnerType>)(gS_ModifyNumericByName.ownerType)).value;
					if (eOwnerType == (EOwnerType)(1))
					{
						num = 7;
						continue;
					}
					goto IL_004e;
				case 1:
					entity = ((ValueInput<Unit>)(gS_ModifyNumericByName.target)).value;
					if (entity == null)
					{
						num = 4;
						continue;
					}
					goto IL_00fd;
				case 2:
					obj3 = obj4;
					obj5 = null;
					goto IL_01bb;
				case 7:
				{
					Graph graph2 = ((Node)(gS_ModifyNumericByName)).graph;
					if (graph2 == null)
					{
						graph = graph2;
						obj4 = "GS_ModifyNumericByName: 对象类型不能为Team(队伍没有角色属性), 已按Character处理. Graph: {0}, Node: {1}";
						num = 2;
					}
					else
					{
						graph = graph2;
						obj4 = "GS_ModifyNumericByName: 对象类型不能为Team(队伍没有角色属性), 已按Character处理. Graph: {0}, Node: {1}";
						num = 0;
					}
					continue;
				}
				case 0:
					obj3 = obj4;
					obj5 = graph.name;
					goto IL_01bb;
				case 6:
					Log.Warning((string)(ZString.Format((string)(obj), (string)(obj2), (string)(((Node)(gS_ModifyNumericByName)).name))));
					eOwnerType = (EOwnerType)(0);
					goto IL_004e;
				case 8:
					{
						PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									((Entity)(entity)).GetRelativeEntity((EOwnerType)((int)eOwnerType), ((((ValueInput<bool>)(gS_ModifyNumericByName.isEnemy)).value ? ((byte)1) : ((byte)0))) != 0, (List<Entity>)(list));
									num2 = 0;
									goto IL_0269;
								case 2:
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_0269;
								case 3:
									GS_ModifyNumericByNameHandler.ApplyOne((Unit)(unit), (string)(text), (fP), (GS_ModifyNumericByName)(gS_ModifyNumericByName));
									goto IL_0275;
								case 0:
									if (num2 < list.Count)
									{
										num = 4;
										break;
									}
									goto end_IL_01e0;
								case 4:
									{
										unit = list[num2] as Unit;
										if (unit != null)
										{
											num = 3;
											break;
										}
										goto IL_0275;
									}
									IL_0269:
									num = 0;
									break;
									IL_0275:
									num = 2;
									break;
								}
								continue;
								end_IL_01e0:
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
						goto IL_02f1;
					}
					IL_004e:
					num = 1;
					continue;
					IL_01bb:
					obj2 = obj5;
					obj = obj3;
					num = 6;
					continue;
					IL_00fd:
					if (entity != null)
					{
						num = 8;
						continue;
					}
					goto IL_02f1;
					IL_02f1:
					switch (0)
					{
					}
					((FlowOutput)(gS_ModifyNumericByName.output)).Call((f));
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1696162414), (-1183852265))));
			goto IL_00cb;
		}

		private static void ApplyOne(Unit target, string name, FP delta, GS_ModifyNumericByName self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000b;
			}
			goto IL_00e2;
			IL_00e2:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((name == "破招值") ? 12 : 10);
					continue;
				case 2:
					if (!(name == "抗压"))
					{
						return;
					}
					num = 3;
					continue;
				case 12:
					GS_ModifyNumericByNameHandler.ModifyNumeric((Unit)(target), (ENumericId)(115), (ENumericPart)(2), (delta), (GS_ModifyNumericByName)(self));
					return;
				case 1:
					num = ((!(name == "格挡值")) ? 9 : 7);
					continue;
				case 8:
					num = ((name == "会心值") ? 5 : 0);
					continue;
				case 4:
					GS_ModifyNumericByNameHandler.ModifyNumeric((Unit)(target), (ENumericId)(8), (ENumericPart)(2), (delta), (GS_ModifyNumericByName)(self));
					return;
				case 7:
					GS_ModifyNumericByNameHandler.ModifyNumeric((Unit)(target), (ENumericId)(113), (ENumericPart)(2), (delta), (GS_ModifyNumericByName)(self));
					return;
				case 9:
					num = ((!(name == "闪避值")) ? 8 : 6);
					continue;
				case 6:
					GS_ModifyNumericByNameHandler.ModifyNumeric((Unit)(target), (ENumericId)(111), (ENumericPart)(2), (delta), (GS_ModifyNumericByName)(self));
					return;
				case 5:
					GS_ModifyNumericByNameHandler.ModifyNumeric((Unit)(target), (ENumericId)(109), (ENumericPart)(2), (delta), (GS_ModifyNumericByName)(self));
					return;
				case 10:
					num = ((!(name == "攻击")) ? 2 : 4);
					continue;
				case 3:
					GS_ModifyNumericByNameHandler.ModifyNumeric((Unit)(target), (ENumericId)(ExprUtility.Xor((-2121671537), (-2121671549))), (ENumericPart)(2), (delta), (GS_ModifyNumericByName)(self));
					((Unit)(target)).HealGuard((Unit)(target), (delta), (EValueAddType)(0), (null));
					return;
				}
				break;
			}
			int num2 = 376452341;
			long serializedValue = delta._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)))));
			goto IL_00e2;
		}

		private static void ModifyNumeric(Unit target, ENumericId nid, ENumericPart part, FP delta, GS_ModifyNumericByName self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 2;
			goto IL_0008;
			IL_0008:
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
				{
					NumericComponent numericComponent2 = ((Entity)(target)).GetComponent<NumericComponent>();
					if (numericComponent2 == null)
					{
						numericComponent = numericComponent2;
						num = 0;
					}
					else
					{
						numericComponent = numericComponent2;
						num = 1;
					}
					continue;
				}
				case 1:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)((int)nid), (ENumericPart)((int)part), (delta), (((Node)(self)).rootGraph));
					return;
				}
				break;
			}
			int num2 = 355148880;
			long serializedValue = delta._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0054;
		}
	}
}
