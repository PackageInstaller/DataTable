namespace VGame.UniScript.Impl
{
	public class TS_ModifyNumericHandler : AFlowNodeHandler<TS_ModifyNumeric>
	{
		public override void RegisterPorts(TS_ModifyNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_026c;
			IL_026c:
			num = 2;
			goto IL_000b;
			IL_000b:
			TS_ModifyNumeric tS_ModifyNumeric6 = default;
			ValueInput<FP> valueInput5 = default;
			TS_ModifyNumeric tS_ModifyNumeric12 = default;
			ValueInput<ENumericId> valueInput10 = default;
			ValueInput<ENumericPart> valueInput12 = default;
			TS_ModifyNumeric tS_ModifyNumeric14 = default;
			TS_ModifyNumeric tS_ModifyNumeric = default;
			FlowOutput flowOutput = default;
			ValueInput<bool> valueInput6 = default;
			TS_ModifyNumeric tS_ModifyNumeric7 = default;
			ValueInput<bool> valueInput8 = default;
			TS_ModifyNumeric tS_ModifyNumeric9 = default;
			TS_ModifyNumeric tS_ModifyNumeric3 = default;
			ValueInput<bool> valueInput2 = default;
			ValueInput<EOwnerType> valueInput3 = default;
			TS_ModifyNumeric tS_ModifyNumeric4 = default;
			while (true)
			{
				TS_ModifyNumeric tS_ModifyNumeric5;
				ValueInput<FP> valueInput4;
				TS_ModifyNumeric tS_ModifyNumeric13;
				ValueInput<ENumericPart> valueInput11;
				TS_ModifyNumeric tS_ModifyNumeric10;
				FlowOutput flowOutput2;
				TS_ModifyNumeric tS_ModifyNumeric8;
				ValueInput<bool> valueInput7;
				TS_ModifyNumeric tS_ModifyNumeric16;
				ValueInput<bool> valueInput14;
				TS_ModifyNumeric tS_ModifyNumeric15;
				ValueInput<ENumericId> valueInput13;
				TS_ModifyNumeric tS_ModifyNumeric11;
				ValueInput<EOwnerType> valueInput9;
				TS_ModifyNumeric tS_ModifyNumeric2;
				ValueInput<bool> valueInput;
				switch (num)
				{
				case 8:
					tS_ModifyNumeric5 = tS_ModifyNumeric6;
					valueInput4 = valueInput5;
					TraceRt.WO((valueInput4), (423517196));
					goto IL_0384;
				case 7:
					tS_ModifyNumeric12.numericId = valueInput10;
					tS_ModifyNumeric13 = flowNode;
					valueInput11 = ((ValueInput<ENumericPart>)(((FlowNode)(flowNode)).AddValueInput<ENumericPart>((string)("数值位置"), (string)("part")))).SetDefaultAndSerializedValue((ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))));
					if (TraceRt.On)
					{
						valueInput12 = valueInput11;
						tS_ModifyNumeric14 = tS_ModifyNumeric13;
						num = 12;
						continue;
					}
					goto IL_030d;
				case 6:
					tS_ModifyNumeric10 = tS_ModifyNumeric;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (226484014));
					goto IL_03c0;
				case 14:
					tS_ModifyNumeric14.numericPart = valueInput12;
					tS_ModifyNumeric8 = flowNode;
					valueInput7 = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("降低数值"), (string)("isMinus"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput7;
						tS_ModifyNumeric7 = tS_ModifyNumeric8;
						num = 16;
						continue;
					}
					goto IL_032a;
				case 12:
					tS_ModifyNumeric13 = tS_ModifyNumeric14;
					valueInput11 = valueInput12;
					TraceRt.WO((valueInput11), (516053016));
					goto IL_030d;
				case 11:
					tS_ModifyNumeric6.value = valueInput5;
					tS_ModifyNumeric16 = flowNode;
					valueInput14 = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("强制累加"), (string)("accumulate"));
					if (TraceRt.On)
					{
						valueInput8 = valueInput14;
						tS_ModifyNumeric9 = tS_ModifyNumeric16;
						num = 10;
						continue;
					}
					goto IL_03a2;
				case 10:
					tS_ModifyNumeric16 = tS_ModifyNumeric9;
					valueInput14 = valueInput8;
					TraceRt.WO((valueInput14), (1619110805 ^ 0x73F18C17));
					goto IL_03a2;
				case 13:
					tS_ModifyNumeric15 = tS_ModifyNumeric12;
					valueInput13 = valueInput10;
					TraceRt.WO((valueInput13), (307957501));
					goto IL_02f2;
				case 2:
					tS_ModifyNumeric15 = flowNode;
					valueInput13 = ((FlowNode)(flowNode)).AddValueInput<ENumericId>((string)("数值类型"), (string)("nid"));
					if (TraceRt.On)
					{
						valueInput10 = valueInput13;
						tS_ModifyNumeric12 = tS_ModifyNumeric15;
						num = 13;
						continue;
					}
					goto IL_02f2;
				case 4:
					tS_ModifyNumeric3.isEnemy = valueInput2;
					tS_ModifyNumeric11 = flowNode;
					valueInput9 = ((FlowNode)(flowNode)).AddValueInput<EOwnerType>((string)("对象类型"), (string)("ownerType"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput9;
						tS_ModifyNumeric4 = tS_ModifyNumeric11;
						num = 0;
						continue;
					}
					goto IL_0366;
				case 9:
					tS_ModifyNumeric7.isMinus = valueInput6;
					tS_ModifyNumeric2 = flowNode;
					valueInput = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("获取敌方"), (string)("isEnemy"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_ModifyNumeric3 = tS_ModifyNumeric2;
						num = 3;
						continue;
					}
					goto IL_0348;
				case 0:
					tS_ModifyNumeric11 = tS_ModifyNumeric4;
					valueInput9 = valueInput3;
					TraceRt.WO((valueInput9), (389552231));
					goto IL_0366;
				case 1:
					tS_ModifyNumeric9.accumulate = valueInput8;
					tS_ModifyNumeric10 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_ModifyNumeric = tS_ModifyNumeric10;
						num = 6;
						continue;
					}
					goto IL_03c0;
				case 16:
					tS_ModifyNumeric8 = tS_ModifyNumeric7;
					valueInput7 = valueInput6;
					TraceRt.WO((valueInput7), (462909666));
					goto IL_032a;
				case 17:
					tS_ModifyNumeric4.ownerType = valueInput3;
					tS_ModifyNumeric5 = flowNode;
					valueInput4 = ((FlowNode)(flowNode)).AddValueInput<FP>((string)("值"), (string)("delta"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput4;
						tS_ModifyNumeric6 = tS_ModifyNumeric5;
						num = 8;
						continue;
					}
					goto IL_0384;
				case 3:
					tS_ModifyNumeric2 = tS_ModifyNumeric3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (295774079));
					goto IL_0348;
				case 15:
					{
						tS_ModifyNumeric.output = flowOutput;
						((FlowNode)(flowNode)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						((FlowNode)(flowNode)).AddFlowInput((string)("Reset"), (FlowHandler)(new FlowHandler(Reset)), (string)(""));
						return;
					}
					IL_032a:
					valueInput6 = valueInput7;
					tS_ModifyNumeric7 = tS_ModifyNumeric8;
					num = 9;
					continue;
					IL_03c0:
					flowOutput = flowOutput2;
					tS_ModifyNumeric = tS_ModifyNumeric10;
					num = 15;
					continue;
					IL_0348:
					valueInput2 = valueInput;
					tS_ModifyNumeric3 = tS_ModifyNumeric2;
					num = 4;
					continue;
					IL_0366:
					valueInput3 = valueInput9;
					tS_ModifyNumeric4 = tS_ModifyNumeric11;
					num = 17;
					continue;
					IL_0384:
					valueInput5 = valueInput4;
					tS_ModifyNumeric6 = tS_ModifyNumeric5;
					num = 11;
					continue;
					IL_02f2:
					valueInput10 = valueInput13;
					tS_ModifyNumeric12 = tS_ModifyNumeric15;
					num = 7;
					continue;
					IL_030d:
					valueInput12 = valueInput11;
					tS_ModifyNumeric14 = tS_ModifyNumeric13;
					num = 14;
					continue;
					IL_03a2:
					valueInput8 = valueInput14;
					tS_ModifyNumeric9 = tS_ModifyNumeric16;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((526712546));
			goto IL_026c;
		}

		private unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_005b;
			IL_005b:
			num = 1;
			goto IL_000c;
			IL_000c:
			object obj16 = default;
			object obj15 = default;
			object obj14 = default;
			object obj13 = default;
			object obj12 = default;
			TS_ModifyNumeric tS_ModifyNumeric = default;
			object obj7 = default;
			object obj5 = default;
			Graph graph = default;
			object obj10 = default;
			List<Entity> list = default;
			TS_ModifyNumeric tS_ModifyNumeric4 = default;
			Dictionary<Entity, ModifierHandle> dictionary4 = default;
			FP fP8 = default;
			FP fP = default;
			FP fP6 = default;
			int num2 = default;
			TS_ModifyNumeric tS_ModifyNumeric3 = default;
			Entity current = default;
			ModifierHandle value = default;
			NumericComponent numericComponent = default;
			ModifierHandle modifierHandle2 = default;
			Entity entity2 = default;
			Dictionary<Entity, ModifierHandle> dictionary2 = default;
			TeamEntity teamEntity = default;
			FP fP4 = default;
			NumericComponent numericComponent2 = default;
			FP fP5 = default;
			object obj2 = default;
			Entity current2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				object obj8;
				object obj9;
				object obj11;
				switch (num)
				{
				case 8:
					Log.Info((string)(ZString.Format((string)(obj16), (string)(obj15), (string)(obj14))));
					return;
				case 2:
				{
					object obj17 = obj13;
					object obj18 = obj12;
					if (tS_ModifyNumeric == null)
					{
						obj7 = obj18;
						obj5 = obj17;
						num = 0;
					}
					else
					{
						obj7 = obj18;
						obj5 = obj17;
						num = 9;
					}
					continue;
				}
				case 9:
					obj4 = obj5;
					obj6 = obj7;
					obj8 = ((Node)(tS_ModifyNumeric)).name;
					goto IL_0174;
				case 4:
				{
					Graph graph2 = ((Node)(((Flow*)((nint)(&flow)))->node)).graph;
					if (graph2 == null)
					{
						graph = graph2;
						obj10 = "TS_ModifyNumeric: Owner<Entity>() is null. Graph: {0}, Node: {1}";
						num = 3;
					}
					else
					{
						graph = graph2;
						obj10 = "TS_ModifyNumeric: Owner<Entity>() is null. Graph: {0}, Node: {1}";
						num = 5;
					}
					continue;
				}
				case 1:
					tS_ModifyNumeric = ((Flow*)((nint)(&flow)))->node as TS_ModifyNumeric;
					num = ((((ATargetScriptBase)(tS_ModifyNumeric)).Owner<Entity>() == null) ? 4 : 7);
					continue;
				case 3:
					obj9 = obj10;
					obj11 = null;
					goto IL_0144;
				case 5:
					obj9 = obj10;
					obj11 = graph.name;
					goto IL_0144;
				case 0:
					obj4 = obj5;
					obj6 = obj7;
					obj8 = null;
					goto IL_0174;
				case 7:
					{
						Numeric numeric = ((TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((ENumericId)((int)((ValueInput<ENumericId>)(tS_ModifyNumeric.numericId)).value));
						PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
						try
						{
							num = 10;
							while (true)
							{
								FP fP7;
								int num3;
								TS_ModifyNumeric tS_ModifyNumeric2;
								Dictionary<Entity, ModifierHandle> dictionary3;
								List<Entity>.Enumerator enumerator;
								switch (num)
								{
								case 0:
									tS_ModifyNumeric4.op = dictionary4;
									goto IL_0252;
								case 3:
									fP7 = fP8;
									num3 = -1;
									goto IL_0384;
								case 8:
									if (((Numeric)(numeric)).Type != ENumericType.Dynamic)
									{
										num = 4;
										continue;
									}
									goto IL_05ef;
								case 2:
									tS_ModifyNumeric2 = tS_ModifyNumeric4;
									dictionary3 = dictionary4;
									TraceRt.WO((dictionary3), (451420974));
									goto IL_03a4;
								default:
								{
									((Entity)(((ATargetScriptBase)(tS_ModifyNumeric)).Owner<Entity>())).GetRelativeEntity((EOwnerType)((int)((ValueInput<EOwnerType>)(tS_ModifyNumeric.ownerType)).value), ((((ValueInput<bool>)(tS_ModifyNumeric.isEnemy)).value ? ((byte)1) : ((byte)0))) != 0, (List<Entity>)(list));
									FP fP9 = ((ValueInput<FP>)(tS_ModifyNumeric.value)).value;
									if (!((ValueInput<bool>)(tS_ModifyNumeric.isMinus)).value)
									{
										fP8 = fP9;
										num = 7;
									}
									else
									{
										fP8 = fP9;
										num = 3;
									}
									continue;
								}
								case 7:
									fP7 = fP8;
									num3 = 1;
									goto IL_0384;
								case 5:
									fP = (fP6) * ((num2));
									if (numeric != null)
									{
										num = 8;
										continue;
									}
									break;
								case 1:
									tS_ModifyNumeric3 = tS_ModifyNumeric;
									if (tS_ModifyNumeric3.op == null)
									{
										num = 6;
										continue;
									}
									goto IL_0252;
								case 6:
									tS_ModifyNumeric2 = tS_ModifyNumeric3;
									dictionary3 = new Dictionary<Entity, ModifierHandle>();
									if (TraceRt.On)
									{
										dictionary4 = dictionary3;
										tS_ModifyNumeric4 = tS_ModifyNumeric2;
										num = 2;
										continue;
									}
									goto IL_03a4;
								case 4:
									if (((ValueInput<ENumericPart>)(tS_ModifyNumeric.numericPart)).value != (ENumericPart)(1))
									{
										num = 1;
										continue;
									}
									goto IL_05ef;
								case 9:
									{
										enumerator = list.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0418:
												num = 8;
												while (true)
												{
													Dictionary<Entity, ModifierHandle> dictionary;
													Entity entity;
													ModifierHandle modifierHandle;
													switch (num)
													{
													case 6:
														num = ((!tS_ModifyNumeric.op.TryGetValue(current, out value)) ? 0 : 3);
														continue;
													default:
														current = enumerator.Current;
														numericComponent = ((Entity)(current)).GetComponent<NumericComponent>();
														num = ((numericComponent == null) ? 7 : 6);
														continue;
													case 8:
														if (!enumerator.MoveNext())
														{
															goto end_IL_03c8;
														}
														num = 5;
														continue;
													case 3:
														num = (((ValueInput<bool>)(tS_ModifyNumeric.accumulate)).value ? 9 : 2);
														continue;
													case 7:
														Log.Error((string)("numericComp is null"));
														break;
													case 2:
														((NumericComponent)(numericComponent)).ModifyModifier((value), (fP));
														break;
													case 9:
													{
														FP fP2 = ((NumericComponent)(numericComponent)).GetModifierValue((value));
														((NumericComponent)(numericComponent)).ModifyModifier((value), ((fP2) + (fP)));
														break;
													}
													case 0:
													{
														ModifierHandle modifierHandle3 = ((NumericComponent)(numericComponent)).ModifyPart((ENumericId)((int)((ValueInput<ENumericId>)(tS_ModifyNumeric.numericId)).value), (ENumericPart)((int)((ValueInput<ENumericPart>)(tS_ModifyNumeric.numericPart)).value), (fP), (((Node)(((Flow*)((nint)(&flow)))->node)).graph));
														dictionary = tS_ModifyNumeric.op;
														entity = current;
														modifierHandle = modifierHandle3;
														if (TraceRt.On)
														{
															modifierHandle2 = modifierHandle;
															entity2 = entity;
															dictionary2 = dictionary;
															num = 4;
															continue;
														}
														goto IL_0599;
													}
													case 1:
														dictionary2.Add(entity2, modifierHandle2);
														break;
													case 4:
														{
															dictionary = dictionary2;
															entity = entity2;
															modifierHandle = modifierHandle2;
															TraceRt.WS((443520369));
															goto IL_0599;
														}
														IL_0599:
														modifierHandle2 = modifierHandle;
														entity2 = entity;
														dictionary2 = dictionary;
														num = 1;
														continue;
													}
													goto IL_0418;
													continue;
													end_IL_03c8:
													break;
												}
												break;
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									IL_05ef:
									switch (0)
									{
									}
									enumerator = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_07b6:
											num = 2;
											while (true)
											{
												FP fP3;
												object obj;
												switch (num)
												{
												case 8:
													((Entity)(teamEntity)).NotifyNumericConsumed((ENumericId)((int)((ValueInput<ENumericId>)(tS_ModifyNumeric.numericId)).value), ((fP4) - (((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)((int)((ValueInput<ENumericId>)(tS_ModifyNumeric.numericId)).value)))));
													break;
												case 3:
													((NumericComponent)(numericComponent2)).ModifyPart((ENumericId)((int)((ValueInput<ENumericId>)(tS_ModifyNumeric.numericId)).value), (ENumericPart)((int)((ValueInput<ENumericPart>)(tS_ModifyNumeric.numericPart)).value), (fP), (((Node)(((Flow*)((nint)(&flow)))->node)).graph));
													goto IL_06de;
												case 0:
													fP4 = fP5;
													if (numericComponent2 != null)
													{
														num = 3;
														continue;
													}
													goto IL_06de;
												case 1:
													teamEntity = (TeamEntity)obj2;
													if (teamEntity != null && numericComponent2 != null)
													{
														num = 7;
														continue;
													}
													fP3 = FP.Zero;
													goto IL_07ff;
												case 5:
													obj = ((Entity)(current2)).GetComponent<NumericComponent>();
													goto IL_07e3;
												case 7:
													fP3 = ((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(20));
													goto IL_07ff;
												case 2:
													if (!enumerator.MoveNext())
													{
														goto end_IL_060c;
													}
													num = 6;
													continue;
												case 4:
													numericComponent2 = (NumericComponent)obj3;
													obj2 = ((((ValueInput<ENumericId>)(tS_ModifyNumeric.numericId)).value == (ENumericId)(20)) ? (current2 as TeamEntity) : null);
													num = 1;
													continue;
												default:
													{
														current2 = enumerator.Current;
														if (current2 == null)
														{
															obj = null;
															goto IL_07e3;
														}
														num = 5;
														continue;
													}
													IL_07ff:
													fP5 = fP3;
													num = 0;
													continue;
													IL_06de:
													if (teamEntity != null && numericComponent2 != null)
													{
														num = 8;
														continue;
													}
													break;
													IL_07e3:
													obj3 = obj;
													num = 4;
													continue;
												}
												goto IL_07b6;
												continue;
												end_IL_060c:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									break;
									IL_0252:
									num = 9;
									continue;
									IL_0384:
									num2 = num3;
									fP6 = fP7;
									num = 5;
									continue;
									IL_03a4:
									dictionary4 = dictionary3;
									tS_ModifyNumeric4 = tS_ModifyNumeric2;
									num = 0;
									continue;
								}
								break;
							}
							switch (0)
							{
							}
							((FlowOutput)(tS_ModifyNumeric.output)).Call((flow));
							return;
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
					IL_0144:
					obj12 = obj11;
					obj13 = obj9;
					num = 2;
					continue;
					IL_0174:
					obj14 = obj8;
					obj15 = obj6;
					obj16 = obj4;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((493129712));
			goto IL_005b;
		}

		private unsafe void Reset(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				TS_ModifyNumeric tS_ModifyNumeric = ((Flow*)((nint)(&f)))->node as TS_ModifyNumeric;
				((TS_ModifyNumericHandler)(this)).Reset((TS_ModifyNumeric)(tS_ModifyNumeric));
				return;
			}
			}
			TraceRt.E0((1357234353 ^ 0x530D0B8F));
			goto IL_0018;
		}

		private void Reset(TS_ModifyNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			NumericComponent numericComponent2 = default;
			KeyValuePair<Entity, ModifierHandle> current = default;
			TS_ModifyNumeric tS_ModifyNumeric = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (flowNode.op != null)
					{
						goto IL_0024;
					}
					return;
				case 1:
				{
					Dictionary<Entity, ModifierHandle>.Enumerator enumerator = flowNode.op.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00c3:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
									((NumericComponent)(numericComponent2)).RestorePart((ENumericId)((int)((ValueInput<ENumericId>)(flowNode.numericId)).value), (ENumericPart)((int)((ValueInput<ENumericPart>)(flowNode.numericPart)).value), (current.Value));
									break;
								case 1:
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0073;
								default:
								{
									current = enumerator.Current;
									NumericComponent numericComponent = ((Entity)(current.Key)).GetComponent<NumericComponent>();
									if (numericComponent == null)
									{
										numericComponent2 = numericComponent;
										num = 1;
									}
									else
									{
										numericComponent2 = numericComponent;
										num = 2;
									}
									continue;
								}
								}
								goto IL_00c3;
								continue;
								end_IL_0073:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 0;
					while (true)
					{
						TS_ModifyNumeric tS_ModifyNumeric2;
						object obj2;
						switch (num)
						{
						case 1:
							tS_ModifyNumeric2 = tS_ModifyNumeric;
							obj2 = obj;
							TraceRt.WO((obj2), (298379619));
							break;
						default:
							tS_ModifyNumeric2 = flowNode;
							obj2 = null;
							if (TraceRt.On)
							{
								obj = obj2;
								tS_ModifyNumeric = tS_ModifyNumeric2;
								num = 1;
								continue;
							}
							break;
						case 2:
							tS_ModifyNumeric.op = (Dictionary<Entity, ModifierHandle>)obj;
							return;
						}
						obj = obj2;
						tS_ModifyNumeric = tS_ModifyNumeric2;
						num = 2;
					}
				}
				}
				break;
				IL_0024:
				num = 1;
			}
			TraceRt.E0((455488706));
			goto IL_001c;
		}

		public override void OnGraphStoped(TS_ModifyNumeric flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((TS_ModifyNumericHandler)(this)).Reset((TS_ModifyNumeric)(flowNode));
				return;
			}
			TraceRt.E0((264976181));
			goto IL_003a;
		}
	}
}
