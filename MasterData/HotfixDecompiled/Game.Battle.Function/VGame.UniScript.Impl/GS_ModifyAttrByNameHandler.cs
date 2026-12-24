namespace VGame.UniScript.Impl
{
	public class GS_ModifyAttrByNameHandler : AFlowNodeHandler<GS_ModifyAttrByName>
	{
		public override void RegisterPorts(GS_ModifyAttrByName self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_0008;
			}
			goto IL_0184;
			IL_0184:
			num = 2;
			goto IL_0008;
			IL_0008:
			GS_ModifyAttrByName gS_ModifyAttrByName2 = default;
			ValueInput<Unit> valueInput = default;
			GS_ModifyAttrByName gS_ModifyAttrByName8 = default;
			ValueInput<EOwnerType> valueInput7 = default;
			GS_ModifyAttrByName gS_ModifyAttrByName5 = default;
			ValueInput<FP> valueInput4 = default;
			GS_ModifyAttrByName gS_ModifyAttrByName9 = default;
			ValueInput<string> valueInput8 = default;
			FlowOutput flowOutput = default;
			GS_ModifyAttrByName gS_ModifyAttrByName = default;
			GS_ModifyAttrByName gS_ModifyAttrByName4 = default;
			ValueInput<bool> valueInput3 = default;
			while (true)
			{
				GS_ModifyAttrByName gS_ModifyAttrByName6;
				ValueInput<Unit> valueInput5;
				GS_ModifyAttrByName gS_ModifyAttrByName7;
				ValueInput<EOwnerType> valueInput6;
				GS_ModifyAttrByName gS_ModifyAttrByName12;
				ValueInput<string> valueInput10;
				GS_ModifyAttrByName gS_ModifyAttrByName11;
				FlowOutput flowOutput2;
				GS_ModifyAttrByName gS_ModifyAttrByName3;
				ValueInput<bool> valueInput2;
				GS_ModifyAttrByName gS_ModifyAttrByName10;
				ValueInput<FP> valueInput9;
				switch (num)
				{
				case 10:
					gS_ModifyAttrByName6 = gS_ModifyAttrByName2;
					valueInput5 = valueInput;
					TraceRt.WO((valueInput5), (110031035));
					goto IL_0289;
				case 12:
					gS_ModifyAttrByName7 = gS_ModifyAttrByName8;
					valueInput6 = valueInput7;
					TraceRt.WO((valueInput6), (212901117));
					goto IL_02c5;
				case 9:
					gS_ModifyAttrByName5.attrValue = valueInput4;
					gS_ModifyAttrByName6 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<Unit>((string)("添加目标"), (string)("添加目标"));
					if (TraceRt.On)
					{
						valueInput = valueInput5;
						gS_ModifyAttrByName2 = gS_ModifyAttrByName6;
						num = 10;
						continue;
					}
					goto IL_0289;
				case 3:
					gS_ModifyAttrByName12 = gS_ModifyAttrByName9;
					valueInput10 = valueInput8;
					TraceRt.WO((valueInput10), (277744486));
					goto IL_0251;
				case 0:
					gS_ModifyAttrByName8.ownerType = valueInput7;
					gS_ModifyAttrByName11 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Flow Output"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ModifyAttrByName = gS_ModifyAttrByName11;
						num = 6;
						continue;
					}
					goto IL_02e3;
				case 2:
					gS_ModifyAttrByName12 = self;
					valueInput10 = ((FlowNode)(self)).AddValueInput<string>((string)("属性名"), (string)("属性名"));
					if (TraceRt.On)
					{
						valueInput8 = valueInput10;
						gS_ModifyAttrByName9 = gS_ModifyAttrByName12;
						num = 3;
						continue;
					}
					goto IL_0251;
				case 6:
					gS_ModifyAttrByName11 = gS_ModifyAttrByName;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (299489156));
					goto IL_02e3;
				case 5:
					gS_ModifyAttrByName3 = gS_ModifyAttrByName4;
					valueInput2 = valueInput3;
					TraceRt.WO((valueInput2), (204666960));
					goto IL_02a7;
				case 8:
					gS_ModifyAttrByName10 = gS_ModifyAttrByName5;
					valueInput9 = valueInput4;
					TraceRt.WO((valueInput9), (370355278));
					goto IL_026c;
				case 1:
					gS_ModifyAttrByName9.attrName = valueInput8;
					gS_ModifyAttrByName10 = self;
					valueInput9 = ((FlowNode)(self)).AddValueInput<FP>((string)("属性值"), (string)("属性值"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput9;
						gS_ModifyAttrByName5 = gS_ModifyAttrByName10;
						num = 8;
						continue;
					}
					goto IL_026c;
				case 4:
					gS_ModifyAttrByName4.isEnemy = valueInput3;
					gS_ModifyAttrByName7 = self;
					valueInput6 = ((ValueInput<EOwnerType>)(((FlowNode)(self)).AddValueInput<EOwnerType>((string)("对象类型"), (string)("ownerType")))).SetDefaultAndSerializedValue((EOwnerType)(0));
					if (TraceRt.On)
					{
						valueInput7 = valueInput6;
						gS_ModifyAttrByName8 = gS_ModifyAttrByName7;
						num = 12;
						continue;
					}
					goto IL_02c5;
				case 13:
					gS_ModifyAttrByName2.addTarget = valueInput;
					gS_ModifyAttrByName3 = self;
					valueInput2 = ((FlowNode)(self)).AddValueInput<bool>((string)("获取敌方"), (string)("isEnemy"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput2;
						gS_ModifyAttrByName4 = gS_ModifyAttrByName3;
						num = 5;
						continue;
					}
					goto IL_02a7;
				case 7:
					{
						gS_ModifyAttrByName.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("Flow Input"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						return;
					}
					IL_0289:
					valueInput = valueInput5;
					gS_ModifyAttrByName2 = gS_ModifyAttrByName6;
					num = 13;
					continue;
					IL_026c:
					valueInput4 = valueInput9;
					gS_ModifyAttrByName5 = gS_ModifyAttrByName10;
					num = 9;
					continue;
					IL_02a7:
					valueInput3 = valueInput2;
					gS_ModifyAttrByName4 = gS_ModifyAttrByName3;
					num = 4;
					continue;
					IL_02c5:
					valueInput7 = valueInput6;
					gS_ModifyAttrByName8 = gS_ModifyAttrByName7;
					num = 0;
					continue;
					IL_02e3:
					flowOutput = flowOutput2;
					gS_ModifyAttrByName = gS_ModifyAttrByName11;
					num = 7;
					continue;
					IL_0251:
					valueInput8 = valueInput10;
					gS_ModifyAttrByName9 = gS_ModifyAttrByName12;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((0x7133B791 ^ 1925540495));
			goto IL_0184;
		}

		private unsafe void Exec(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_00a4;
			IL_00a4:
			num = 6;
			goto IL_000c;
			IL_000c:
			GS_ModifyAttrByName gS_ModifyAttrByName = default;
			string text = default;
			FP fP = default;
			EOwnerType eOwnerType = default;
			Entity entity = default;
			object obj5 = default;
			object obj4 = default;
			object obj2 = default;
			Graph graph2 = default;
			List<Entity> list = default;
			int num2 = default;
			Unit unit = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 6:
					gS_ModifyAttrByName = ((Flow*)((nint)(&f)))->node as GS_ModifyAttrByName;
					text = ((ValueInput<string>)(gS_ModifyAttrByName.attrName)).value;
					fP = ((ValueInput<FP>)(gS_ModifyAttrByName.attrValue)).value;
					eOwnerType = ((ValueInput<EOwnerType>)(gS_ModifyAttrByName.ownerType)).value;
					if (eOwnerType == (EOwnerType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						continue;
					}
					goto IL_003c;
				case 8:
					entity = ((Node)(gS_ModifyAttrByName)).GraphAgent<Entity>();
					goto IL_0175;
				case 2:
					Log.Warning((string)(ZString.Format((string)(obj5), (string)(obj4), (string)(((Node)(gS_ModifyAttrByName)).name))));
					eOwnerType = (EOwnerType)ExprUtility.Multiply((-1691519837), (0));
					goto IL_003c;
				case 7:
					obj = obj2;
					obj3 = graph2.name;
					goto IL_01be;
				case 3:
				{
					Graph graph = ((Node)(gS_ModifyAttrByName)).graph;
					if (graph == null)
					{
						graph2 = graph;
						obj2 = "GS_ModifyAttrByName: 对象类型不能为Team(队伍没有角色属性), 已按Character处理. Graph: {0}, Node: {1}";
						num = 5;
					}
					else
					{
						graph2 = graph;
						obj2 = "GS_ModifyAttrByName: 对象类型不能为Team(队伍没有角色属性), 已按Character处理. Graph: {0}, Node: {1}";
						num = 7;
					}
					continue;
				}
				case 4:
					entity = ((ValueInput<Unit>)(gS_ModifyAttrByName.addTarget)).value;
					if (entity == null)
					{
						num = 8;
						continue;
					}
					goto IL_0175;
				case 5:
					obj = obj2;
					obj3 = null;
					goto IL_01be;
				case 1:
					{
						PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
						try
						{
							num = 4;
							while (true)
							{
								switch (num)
								{
								default:
									((Entity)(entity)).GetRelativeEntity((EOwnerType)((int)eOwnerType), ((((ValueInput<bool>)(gS_ModifyAttrByName.isEnemy)).value ? ((byte)1) : ((byte)0))) != 0, (List<Entity>)(list));
									num2 = 0;
									goto IL_0267;
								case 1:
									num2 += 1;
									goto IL_0267;
								case 0:
									GS_ModifyAttrByNameHandler.ApplyOne((Unit)(unit), (string)(text), (fP), (GS_ModifyAttrByName)(gS_ModifyAttrByName));
									goto IL_0237;
								case 2:
									unit = list[num2] as Unit;
									if (unit != null)
									{
										num = 0;
										continue;
									}
									goto IL_0237;
								case 3:
									{
										if (num2 < list.Count)
										{
											num = 2;
											continue;
										}
										break;
									}
									IL_0267:
									num = 3;
									continue;
									IL_0237:
									num = 1;
									continue;
								}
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
						goto IL_02eb;
					}
					IL_003c:
					num = 4;
					continue;
					IL_02eb:
					switch (0)
					{
					}
					((FlowOutput)(gS_ModifyAttrByName.output)).Call((f));
					return;
					IL_01be:
					obj4 = obj3;
					obj5 = obj;
					num = 2;
					continue;
					IL_0175:
					if (entity != null)
					{
						num = 1;
						continue;
					}
					goto IL_02eb;
				}
				break;
			}
			TraceRt.E0((57187857));
			goto IL_00a4;
		}

		private static void ApplyOne(Unit target, string name, FP value, GS_ModifyAttrByName self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00d7;
			IL_00d7:
			num = 1;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((name == "闪避值") ? 7 : 5);
					continue;
				case 9:
					if (!(name == "抗压"))
					{
						return;
					}
					num = 3;
					continue;
				case 2:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(115), (ENumericPart)(2), (value), (((Node)(self)).rootGraph));
					return;
				case 11:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(109), (ENumericPart)(2), (value), (((Node)(self)).rootGraph));
					return;
				case 5:
					num = ((name == "会心值") ? 11 : 13);
					continue;
				case 0:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(ExprUtility.Add((1531728474), (-1531728361))), (ENumericPart)(2), (value), (((Node)(self)).rootGraph));
					return;
				case 13:
					num = ((name == "破招值") ? 2 : 10);
					continue;
				case 7:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(111), (ENumericPart)(2), (value), (((Node)(self)).rootGraph));
					return;
				case 4:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(8), (ENumericPart)(2), (value), (((Node)(self)).rootGraph));
					return;
				case 1:
					numericComponent = ((Entity)(target)).GetComponent<NumericComponent>();
					if (numericComponent == null)
					{
						return;
					}
					num = 12;
					continue;
				case 10:
					num = ((name == "攻击") ? 4 : 9);
					continue;
				case 12:
					num = ((name == "格挡值") ? 0 : 6);
					continue;
				case 3:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(12), (ENumericPart)(2), (value), (((Node)(self)).rootGraph));
					((Unit)(target)).HealGuard((Unit)(target), (value), (EValueAddType)(0), (((Node)(self)).rootGraph));
					return;
				}
				break;
			}
			int num2 = 311451135;
			long serializedValue = value._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_00d7;
		}
	}
}
