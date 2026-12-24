namespace VGame.UniScript.Impl
{
	public class GS_ModifyAssistTypeMemberNumericHandler : AFlowNodeHandler<GS_ModifyAssistTypeMemberNumeric>
	{
		public override void RegisterPorts(GS_ModifyAssistTypeMemberNumeric self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_01b2;
			IL_01b2:
			num = 8;
			goto IL_000b;
			IL_000b:
			GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric5 = default;
			ValueInput<ENumericId> valueInput4 = default;
			GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric3 = default;
			ValueInput<EStyleChangeType> valueInput2 = default;
			GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric7 = default;
			ValueInput<FP> valueInput6 = default;
			FlowOutput flowOutput = default;
			GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric = default;
			GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric10 = default;
			ValueInput<bool> valueInput9 = default;
			GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric8 = default;
			ValueInput<ENumericPart> valueInput7 = default;
			while (true)
			{
				GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric4;
				ValueInput<ENumericId> valueInput3;
				GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric11;
				FlowOutput flowOutput2;
				GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric6;
				ValueInput<FP> valueInput5;
				GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric12;
				ValueInput<ENumericPart> valueInput10;
				GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric9;
				ValueInput<bool> valueInput8;
				GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric2;
				ValueInput<EStyleChangeType> valueInput;
				switch (num)
				{
				case 0:
					gS_ModifyAssistTypeMemberNumeric4 = gS_ModifyAssistTypeMemberNumeric5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (94661321));
					goto IL_0278;
				case 9:
					gS_ModifyAssistTypeMemberNumeric3.assistType = valueInput2;
					gS_ModifyAssistTypeMemberNumeric4 = self;
					valueInput3 = ((FlowNode)(self)).AddValueInput<ENumericId>((string)("数值类型"), (string)("nid"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_ModifyAssistTypeMemberNumeric5 = gS_ModifyAssistTypeMemberNumeric4;
						num = 0;
						continue;
					}
					goto IL_0278;
				case 2:
					gS_ModifyAssistTypeMemberNumeric7.value = valueInput6;
					gS_ModifyAssistTypeMemberNumeric11 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_ModifyAssistTypeMemberNumeric = gS_ModifyAssistTypeMemberNumeric11;
						num = 6;
						continue;
					}
					goto IL_02ef;
				case 4:
					gS_ModifyAssistTypeMemberNumeric10.isMinus = valueInput9;
					gS_ModifyAssistTypeMemberNumeric6 = self;
					valueInput5 = ((FlowNode)(self)).AddValueInput<FP>((string)("值"), (string)("delta"));
					if (TraceRt.On)
					{
						valueInput6 = valueInput5;
						gS_ModifyAssistTypeMemberNumeric7 = gS_ModifyAssistTypeMemberNumeric6;
						num = 11;
						continue;
					}
					goto IL_02d1;
				case 12:
					gS_ModifyAssistTypeMemberNumeric12 = gS_ModifyAssistTypeMemberNumeric8;
					valueInput10 = valueInput7;
					TraceRt.WO((valueInput10), (ExprUtility.Multiply((-1011685865), (519788012))));
					goto IL_0295;
				case 13:
					gS_ModifyAssistTypeMemberNumeric5.numericId = valueInput4;
					gS_ModifyAssistTypeMemberNumeric12 = self;
					valueInput10 = ((ValueInput<ENumericPart>)(((FlowNode)(self)).AddValueInput<ENumericPart>((string)("数值位置"), (string)("part")))).SetDefaultAndSerializedValue((ENumericPart)(1));
					if (TraceRt.On)
					{
						valueInput7 = valueInput10;
						gS_ModifyAssistTypeMemberNumeric8 = gS_ModifyAssistTypeMemberNumeric12;
						num = 12;
						continue;
					}
					goto IL_0295;
				case 6:
					gS_ModifyAssistTypeMemberNumeric11 = gS_ModifyAssistTypeMemberNumeric;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (155690803));
					goto IL_02ef;
				case 1:
					gS_ModifyAssistTypeMemberNumeric9 = gS_ModifyAssistTypeMemberNumeric10;
					valueInput8 = valueInput9;
					TraceRt.WO((valueInput8), (193945926));
					goto IL_02b3;
				case 10:
					gS_ModifyAssistTypeMemberNumeric2 = gS_ModifyAssistTypeMemberNumeric3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (ExprUtility.Add((-1738257454), (2117392983))));
					goto IL_025d;
				case 3:
					gS_ModifyAssistTypeMemberNumeric8.numericPart = valueInput7;
					gS_ModifyAssistTypeMemberNumeric9 = self;
					valueInput8 = ((FlowNode)(self)).AddValueInput<bool>((string)("降低数值"), (string)("isMinus"));
					if (TraceRt.On)
					{
						valueInput9 = valueInput8;
						gS_ModifyAssistTypeMemberNumeric10 = gS_ModifyAssistTypeMemberNumeric9;
						num = 1;
						continue;
					}
					goto IL_02b3;
				case 11:
					gS_ModifyAssistTypeMemberNumeric6 = gS_ModifyAssistTypeMemberNumeric7;
					valueInput5 = valueInput6;
					TraceRt.WO((valueInput5), (195472622));
					goto IL_02d1;
				case 8:
					gS_ModifyAssistTypeMemberNumeric2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<EStyleChangeType>((string)("协助类型"), (string)("assistType"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_ModifyAssistTypeMemberNumeric3 = gS_ModifyAssistTypeMemberNumeric2;
						num = 10;
						continue;
					}
					goto IL_025d;
				case 7:
					{
						gS_ModifyAssistTypeMemberNumeric.output = flowOutput;
						((FlowNode)(self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Exec)), (string)(""));
						((FlowNode)(self)).AddFlowInput((string)("Reset"), (FlowHandler)(new FlowHandler(Reset)), (string)(""));
						return;
					}
					IL_02ef:
					flowOutput = flowOutput2;
					gS_ModifyAssistTypeMemberNumeric = gS_ModifyAssistTypeMemberNumeric11;
					num = 7;
					continue;
					IL_025d:
					valueInput2 = valueInput;
					gS_ModifyAssistTypeMemberNumeric3 = gS_ModifyAssistTypeMemberNumeric2;
					num = 9;
					continue;
					IL_02b3:
					valueInput9 = valueInput8;
					gS_ModifyAssistTypeMemberNumeric10 = gS_ModifyAssistTypeMemberNumeric9;
					num = 4;
					continue;
					IL_0295:
					valueInput7 = valueInput10;
					gS_ModifyAssistTypeMemberNumeric8 = gS_ModifyAssistTypeMemberNumeric12;
					num = 3;
					continue;
					IL_0278:
					valueInput4 = valueInput3;
					gS_ModifyAssistTypeMemberNumeric5 = gS_ModifyAssistTypeMemberNumeric4;
					num = 13;
					continue;
					IL_02d1:
					valueInput6 = valueInput5;
					gS_ModifyAssistTypeMemberNumeric7 = gS_ModifyAssistTypeMemberNumeric6;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((88339338));
			goto IL_01b2;
		}

		private unsafe void Exec(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0068;
			IL_0068:
			num = 10;
			goto IL_000c;
			IL_000c:
			FP fP4 = default;
			TeamEntity teamEntity = default;
			TeamEntity teamEntity2 = default;
			GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric = default;
			Graph graph2 = default;
			object obj8 = default;
			object obj5 = default;
			object obj6 = default;
			object obj7 = default;
			Entity entity = default;
			object obj18 = default;
			object obj17 = default;
			object obj14 = default;
			object obj12 = default;
			object obj16 = default;
			object obj = default;
			Numeric numeric = default;
			FP fP2 = default;
			int num2 = default;
			Dictionary<Entity, ModifierHandle> dictionary = default;
			Unit unit = default;
			ModifierHandle modifierHandle = default;
			GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric3 = default;
			Dictionary<Entity, ModifierHandle> dictionary3 = default;
			Unit current = default;
			ModifierHandle value = default;
			CCharacterStyle cCharacterStyle = default;
			NumericComponent numericComponent = default;
			GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric4 = default;
			while (true)
			{
				FP fP3;
				int num3;
				object obj2;
				object obj9;
				object obj10;
				object obj3;
				object obj11;
				object obj13;
				object obj15;
				object obj4;
				switch (num)
				{
				case 7:
					fP3 = fP4;
					num3 = 1;
					goto IL_0337;
				case 15:
					fP3 = fP4;
					num3 = -1;
					goto IL_0337;
				case 1:
					teamEntity = teamEntity2;
					num = ((teamEntity != null) ? 14 : 13);
					continue;
				case 11:
				{
					FP fP5 = ((ValueInput<FP>)(gS_ModifyAssistTypeMemberNumeric.value)).value;
					if (!((ValueInput<bool>)(gS_ModifyAssistTypeMemberNumeric.isMinus)).value)
					{
						fP4 = fP5;
						num = 7;
					}
					else
					{
						fP4 = fP5;
						num = 15;
					}
					continue;
				}
				case 13:
				{
					Graph graph = ((Node)(((Flow*)((nint)(&flow)))->node)).graph;
					if (graph == null)
					{
						graph2 = graph;
						obj8 = "GS_ModifyAssistTypeMemberNumeric: team is null. Graph: {0}, Node: {1}";
						num = 0;
					}
					else
					{
						graph2 = graph;
						obj8 = "GS_ModifyAssistTypeMemberNumeric: team is null. Graph: {0}, Node: {1}";
						num = 16;
					}
					continue;
				}
				case 18:
					Log.Info((string)(ZString.Format((string)(obj5), (string)(obj6), (string)(obj7))));
					return;
				case 19:
					obj2 = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_029d;
				case 5:
				{
					object obj19 = obj18;
					object obj20 = obj17;
					if (gS_ModifyAssistTypeMemberNumeric == null)
					{
						obj14 = obj20;
						obj12 = obj19;
						num = 2;
					}
					else
					{
						obj14 = obj20;
						obj12 = obj19;
						num = 8;
					}
					continue;
				}
				case 16:
					obj9 = obj8;
					obj10 = graph2.name;
					goto IL_02d9;
				case 6:
					entity = (Entity)obj16;
					obj3 = entity as TeamEntity;
					if (obj3 == null)
					{
						teamEntity2 = (TeamEntity)obj3;
						num = 4;
						continue;
					}
					goto IL_02ab;
				case 2:
					obj11 = obj12;
					obj13 = obj14;
					obj15 = null;
					goto IL_0309;
				case 3:
					obj4 = ((Node)(gS_ModifyAssistTypeMemberNumeric)).GraphAgent<Entity>();
					goto IL_0281;
				case 4:
					if (entity != null)
					{
						num = 19;
						continue;
					}
					obj2 = null;
					goto IL_029d;
				case 8:
					obj11 = obj12;
					obj13 = obj14;
					obj15 = ((Node)(gS_ModifyAssistTypeMemberNumeric)).name;
					goto IL_0309;
				case 0:
					obj9 = obj8;
					obj10 = null;
					goto IL_02d9;
				case 10:
					gS_ModifyAssistTypeMemberNumeric = ((Flow*)((nint)(&flow)))->node as GS_ModifyAssistTypeMemberNumeric;
					if (gS_ModifyAssistTypeMemberNumeric != null)
					{
						num = 3;
						continue;
					}
					obj4 = null;
					goto IL_0281;
				case 9:
					obj3 = obj as TeamEntity;
					goto IL_02ab;
				case 14:
					numeric = ((TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((ENumericId)((int)((ValueInput<ENumericId>)(gS_ModifyAssistTypeMemberNumeric.numericId)).value));
					if (numeric != null)
					{
						num = 11;
						continue;
					}
					goto IL_0725;
				case 17:
					{
						FP fP = (fP2) * ((num2));
						List<Unit>.Enumerator enumerator = ((TeamEntity)(teamEntity)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_04a9:
								num = 11;
								while (true)
								{
									GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric2;
									Dictionary<Entity, ModifierHandle> dictionary2;
									Dictionary<Entity, ModifierHandle> dictionary4;
									Unit unit2;
									ModifierHandle modifierHandle2;
									switch (num)
									{
									case 10:
										dictionary.Add(unit, modifierHandle);
										break;
									case 0:
										gS_ModifyAssistTypeMemberNumeric3.modifiers = dictionary3;
										goto IL_041d;
									case 16:
										num = ((!gS_ModifyAssistTypeMemberNumeric.modifiers.TryGetValue(current, out value)) ? 12 : 9);
										continue;
									default:
										current = enumerator.Current;
										cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((((Unit)(current)).ConfigId), (((Unit)(current)).Style));
										if (cCharacterStyle != null)
										{
											num = 15;
											continue;
										}
										break;
									case 9:
										((NumericComponent)(numericComponent)).ModifyModifier((value), (fP));
										break;
									case 4:
										gS_ModifyAssistTypeMemberNumeric2 = gS_ModifyAssistTypeMemberNumeric3;
										dictionary2 = dictionary3;
										TraceRt.WO((dictionary2), (427595418));
										goto IL_06b0;
									case 6:
										numericComponent = ((Entity)(current)).GetComponent<NumericComponent>();
										num = ((numericComponent != null) ? 7 : 13);
										continue;
									case 8:
										gS_ModifyAssistTypeMemberNumeric4 = gS_ModifyAssistTypeMemberNumeric;
										if (gS_ModifyAssistTypeMemberNumeric4.modifiers == null)
										{
											num = 3;
											continue;
										}
										goto IL_041d;
									case 13:
										Log.Error((string)("GS_ModifyAssistTypeMemberNumeric: NumericComponent is null"));
										break;
									case 3:
										gS_ModifyAssistTypeMemberNumeric2 = gS_ModifyAssistTypeMemberNumeric4;
										dictionary2 = new Dictionary<Entity, ModifierHandle>();
										if (TraceRt.On)
										{
											dictionary3 = dictionary2;
											gS_ModifyAssistTypeMemberNumeric3 = gS_ModifyAssistTypeMemberNumeric2;
											num = 4;
											continue;
										}
										goto IL_06b0;
									case 14:
										((NumericComponent)(numericComponent)).ModifyPart((ENumericId)((int)((ValueInput<ENumericId>)(gS_ModifyAssistTypeMemberNumeric.numericId)).value), (ENumericPart)((int)((ValueInput<ENumericPart>)(gS_ModifyAssistTypeMemberNumeric.numericPart)).value), (fP), (((Node)(((Flow*)((nint)(&flow)))->node)).graph));
										break;
									case 1:
										dictionary4 = dictionary;
										unit2 = unit;
										modifierHandle2 = modifierHandle;
										TraceRt.WS((54615978));
										goto IL_06d2;
									case 12:
										value = ((NumericComponent)(numericComponent)).ModifyPart((ENumericId)((int)((ValueInput<ENumericId>)(gS_ModifyAssistTypeMemberNumeric.numericId)).value), (ENumericPart)((int)((ValueInput<ENumericPart>)(gS_ModifyAssistTypeMemberNumeric.numericPart)).value), (fP), (((Node)(((Flow*)((nint)(&flow)))->node)).graph));
										dictionary4 = gS_ModifyAssistTypeMemberNumeric.modifiers;
										unit2 = current;
										modifierHandle2 = value;
										if (TraceRt.On)
										{
											modifierHandle = modifierHandle2;
											unit = unit2;
											dictionary = dictionary4;
											num = 1;
											continue;
										}
										goto IL_06d2;
									case 7:
										if (((Numeric)(numeric)).Type != ENumericType.Dynamic)
										{
											num = 2;
											continue;
										}
										goto IL_03fe;
									case 11:
										if (enumerator.MoveNext())
										{
											num = 5;
											continue;
										}
										goto end_IL_037f;
									case 15:
										if (AssistTypeMemberNumericFilter.Matches((EStyleChangeType)((int)((CCharacterStyle)(cCharacterStyle)).ChangeType), (EStyleChangeType)((int)((ValueInput<EStyleChangeType>)(gS_ModifyAssistTypeMemberNumeric.assistType)).value)))
										{
											num = 6;
											continue;
										}
										break;
									case 2:
										{
											if (((ValueInput<ENumericPart>)(gS_ModifyAssistTypeMemberNumeric.numericPart)).value != (ENumericPart)ExprUtility.Xor((-2097817526), (-2097817525)))
											{
												num = 8;
												continue;
											}
											goto IL_03fe;
										}
										IL_06b0:
										dictionary3 = dictionary2;
										gS_ModifyAssistTypeMemberNumeric3 = gS_ModifyAssistTypeMemberNumeric2;
										num = 0;
										continue;
										IL_03fe:
										num = 14;
										continue;
										IL_06d2:
										modifierHandle = modifierHandle2;
										unit = unit2;
										dictionary = dictionary4;
										num = 10;
										continue;
										IL_041d:
										num = 16;
										continue;
									}
									goto IL_04a9;
									continue;
									end_IL_037f:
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
						goto IL_0725;
					}
					IL_029d:
					obj = obj2;
					num = 9;
					continue;
					IL_0725:
					switch (0)
					{
					}
					((FlowOutput)(gS_ModifyAssistTypeMemberNumeric.output)).Call((flow));
					return;
					IL_0281:
					obj16 = obj4;
					num = 6;
					continue;
					IL_0309:
					obj7 = obj15;
					obj6 = obj13;
					obj5 = obj11;
					num = 18;
					continue;
					IL_02ab:
					teamEntity2 = (TeamEntity)obj3;
					num = 1;
					continue;
					IL_02d9:
					obj17 = obj10;
					obj18 = obj9;
					num = 5;
					continue;
					IL_0337:
					num2 = num3;
					fP2 = fP3;
					num = 17;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((819001711), (631410644))));
			goto IL_0068;
		}

		private unsafe void Reset(Flow flow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				GS_ModifyAssistTypeMemberNumericHandler.Reset((GS_ModifyAssistTypeMemberNumeric)(((Flow*)((nint)(&flow)))->node as GS_ModifyAssistTypeMemberNumeric));
				return;
			}
			TraceRt.E0((272385578));
			goto IL_0020;
		}

		private static void Reset(GS_ModifyAssistTypeMemberNumeric self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 3;
			goto IL_0008;
			IL_0008:
			object obj3 = default;
			KeyValuePair<Entity, ModifierHandle> current = default;
			Entity entity = default;
			NumericComponent numericComponent = default;
			object obj = default;
			GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					obj3 = self?.modifiers;
					num = 0;
					continue;
				case 0:
					if (obj3 == null)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
				{
					Dictionary<Entity, ModifierHandle>.Enumerator enumerator = self.modifiers.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00bd:
							num = 5;
							while (true)
							{
								switch (num)
								{
								default:
								{
									current = enumerator.Current;
									Entity key = current.Key;
									if (key == null)
									{
										entity = key;
										num = 2;
									}
									else
									{
										entity = key;
										num = 3;
									}
									continue;
								}
								case 0:
								case 2:
									break;
								case 3:
								{
									NumericComponent numericComponent2 = ((Entity)(entity)).GetComponent<NumericComponent>();
									if (numericComponent2 == null)
									{
										numericComponent = numericComponent2;
										num = 0;
									}
									else
									{
										numericComponent = numericComponent2;
										num = 4;
									}
									continue;
								}
								case 4:
									((NumericComponent)(numericComponent)).RestorePart((ENumericId)((int)((ValueInput<ENumericId>)(self.numericId)).value), (ENumericPart)((int)((ValueInput<ENumericPart>)(self.numericPart)).value), (current.Value));
									break;
								case 5:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0089;
									}
									num = 1;
									continue;
								}
								goto IL_00bd;
								continue;
								end_IL_0089:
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
						GS_ModifyAssistTypeMemberNumeric gS_ModifyAssistTypeMemberNumeric2;
						object obj2;
						switch (num)
						{
						default:
							gS_ModifyAssistTypeMemberNumeric2 = self;
							obj2 = null;
							if (TraceRt.On)
							{
								obj = obj2;
								gS_ModifyAssistTypeMemberNumeric = gS_ModifyAssistTypeMemberNumeric2;
								num = 2;
								break;
							}
							goto IL_01e0;
						case 2:
							gS_ModifyAssistTypeMemberNumeric2 = gS_ModifyAssistTypeMemberNumeric;
							obj2 = obj;
							TraceRt.WO((obj2), (24842546));
							goto IL_01e0;
						case 1:
							{
								gS_ModifyAssistTypeMemberNumeric.modifiers = (Dictionary<Entity, ModifierHandle>)obj;
								return;
							}
							IL_01e0:
							obj = obj2;
							gS_ModifyAssistTypeMemberNumeric = gS_ModifyAssistTypeMemberNumeric2;
							num = 1;
							break;
						}
					}
				}
				}
				break;
			}
			TraceRt.E0((240616530));
			goto IL_003b;
		}

		public override void OnGraphStoped(GS_ModifyAssistTypeMemberNumeric self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				GS_ModifyAssistTypeMemberNumericHandler.Reset((GS_ModifyAssistTypeMemberNumeric)(self));
				return;
			}
			TraceRt.E0((329732957));
			goto IL_0032;
		}
	}
}
