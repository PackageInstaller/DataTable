namespace VGame.UniScript.Impl
{
	public class TS_HealGuardHandler : AFlowNodeHandler<TS_HealGuard>
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static FlowHandler <>9__0_0;

			internal unsafe void <RegisterPorts>b__0_0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 9;
					goto IL_0009;
				}
				goto IL_013b;
				IL_013b:
				num = 2;
				goto IL_0009;
				IL_0009:
				object obj = default;
				Graph graph2 = default;
				object obj4 = default;
				object obj2 = default;
				TS_HealGuard tS_HealGuard = default;
				EOwnerType eOwnerType = default;
				Entity entity2 = default;
				Unit unit = default;
				Entity entity = default;
				List<Entity> list = default;
				Unit unit2 = default;
				int num2 = default;
				TeamEntity teamEntity = default;
				while (true)
				{
					object obj5;
					object obj3;
					switch (num)
					{
					case 4:
						obj5 = obj;
						obj3 = graph2.name;
						goto IL_01ab;
					case 0:
						obj5 = obj;
						obj3 = null;
						goto IL_01ab;
					case 8:
						Log.Warning((string)(ZString.Format((string)(obj4), (string)(obj2), (string)(((Node)(tS_HealGuard)).name))));
						eOwnerType = (EOwnerType)(0);
						goto IL_003a;
					case 1:
						eOwnerType = ((ValueInput<EOwnerType>)(tS_HealGuard.ownerType)).value;
						if (eOwnerType == (EOwnerType)(1))
						{
							num = 3;
							continue;
						}
						goto IL_003a;
					case 5:
						entity2 = ((ATargetScriptBase)(tS_HealGuard)).Owner<Entity>();
						unit = entity2 as Unit;
						if (unit != null)
						{
							num = 1;
							continue;
						}
						num = 1;
						goto IL_02d9;
					case 7:
						entity = ((ValueInput<Unit>)(tS_HealGuard.healTarget)).value;
						if (entity == null)
						{
							entity = unit;
						}
						num = 6;
						continue;
					case 2:
						tS_HealGuard = ((Flow*)((nint)(&f)))->node as TS_HealGuard;
						if (tS_HealGuard == null)
						{
							return;
						}
						num = 5;
						continue;
					case 3:
					{
						Graph graph = ((Node)(tS_HealGuard)).graph;
						if (graph == null)
						{
							graph2 = graph;
							obj = "TS_HealGuard: 对象类型不能为Team(队伍没有耐力), 已按Character处理. Graph: {0}, Node: {1}";
							num = 0;
						}
						else
						{
							graph2 = graph;
							obj = "TS_HealGuard: 对象类型不能为Team(队伍没有耐力), 已按Character处理. Graph: {0}, Node: {1}";
							num = 4;
						}
						continue;
					}
					case 6:
						{
							PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
							try
							{
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
										unit2 = list[num2] as Unit;
										if (unit2 != null)
										{
											num = 0;
											continue;
										}
										goto IL_01f6;
									case 0:
										TS_HealGuardHandler.TryHealOne((Unit)(unit), (Unit)(unit2), (TS_HealGuard)(tS_HealGuard));
										goto IL_01f6;
									default:
										((Entity)(entity)).GetRelativeEntity((EOwnerType)((int)eOwnerType), ((((ValueInput<bool>)(tS_HealGuard.isEnemy)).value ? ((byte)1) : ((byte)0))) != 0, (List<Entity>)(list));
										num2 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_022e;
									case 4:
										num2 = ExprUtility.Add((num2), (1));
										goto IL_022e;
									case 1:
										{
											if (num2 < list.Count)
											{
												num = 2;
												continue;
											}
											break;
										}
										IL_01f6:
										num = 4;
										continue;
										IL_022e:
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
							goto IL_02f7;
						}
						IL_02f7:
						num = 0;
						goto IL_02d9;
						IL_01ab:
						obj2 = obj3;
						obj4 = obj5;
						num = 8;
						continue;
						IL_003a:
						num = 7;
						continue;
						IL_02d9:
						while (true)
						{
							switch (num)
							{
							case 2:
							{
								Unit unit3 = ((TeamEntity)(teamEntity)).GetCurMainMember();
								TS_HealGuardHandler.TryHealOne((Unit)(unit3), (Unit)(unit3), (TS_HealGuard)(tS_HealGuard));
								break;
							}
							default:
								teamEntity = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
								if (teamEntity != null)
								{
									goto IL_0300;
								}
								break;
							case 0:
								((FlowOutput)(tS_HealGuard.output)).Call((f));
								return;
							}
							break;
							IL_0300:
							num = 2;
						}
						goto IL_02f7;
					}
					break;
				}
				TraceRt.E0((344395653));
				goto IL_013b;
			}
		}

		public unsafe override void RegisterPorts(TS_HealGuard self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 16;
				goto IL_000b;
			}
			goto IL_01a4;
			IL_01a4:
			num = 9;
			goto IL_000b;
			IL_000b:
			TS_HealGuard tS_HealGuard12 = default;
			ValueInput<bool> valueInput9 = default;
			ValueInput<EOwnerType> valueInput6 = default;
			TS_HealGuard tS_HealGuard9 = default;
			TS_HealGuard tS_HealGuard16 = default;
			ValueInput<bool> valueInput12 = default;
			TS_HealGuard tS_HealGuard4 = default;
			FlowOutput flowOutput = default;
			FlowHandler flowHandler = default;
			object obj = default;
			TS_HealGuard tS_HealGuard = default;
			TS_HealGuard tS_HealGuard3 = default;
			ValueInput<Unit> valueInput2 = default;
			TS_HealGuard tS_HealGuard8 = default;
			ValueInput<FP> valueInput5 = default;
			ValueInput<EValueAddType> valueInput3 = default;
			TS_HealGuard tS_HealGuard6 = default;
			while (true)
			{
				TS_HealGuard tS_HealGuard10;
				ValueInput<EOwnerType> valueInput7;
				TS_HealGuard tS_HealGuard15;
				ValueInput<bool> valueInput11;
				TS_HealGuard tS_HealGuard5;
				object obj2;
				FlowHandler flowHandler2;
				TS_HealGuard tS_HealGuard2;
				ValueInput<Unit> valueInput;
				TS_HealGuard tS_HealGuard13;
				FlowOutput flowOutput2;
				TS_HealGuard tS_HealGuard11;
				ValueInput<bool> valueInput8;
				TS_HealGuard tS_HealGuard14;
				ValueInput<EValueAddType> valueInput10;
				TS_HealGuard tS_HealGuard7;
				ValueInput<FP> valueInput4;
				switch (num)
				{
				case 14:
					tS_HealGuard12.isEnemy = valueInput9;
					tS_HealGuard10 = self;
					valueInput7 = ((ValueInput<EOwnerType>)(((FlowNode)(self)).AddValueInput<EOwnerType>((string)("对象类型"), (string)("ownerType")))).SetDefaultAndSerializedValue((EOwnerType)(ExprUtility.Multiply((-1691519837), (0))));
					if (TraceRt.On)
					{
						valueInput6 = valueInput7;
						tS_HealGuard9 = tS_HealGuard10;
						num = 12;
						continue;
					}
					goto IL_0390;
				case 13:
					tS_HealGuard15 = tS_HealGuard16;
					valueInput11 = valueInput12;
					TraceRt.WO((valueInput11), (796948106 ^ 0x22BBF5CB));
					goto IL_0354;
				case 7:
					tS_HealGuard4.output = flowOutput;
					tS_HealGuard5 = self;
					obj2 = "In";
					flowHandler2 = <>c.<>9__0_0;
					if (flowHandler2 == null)
					{
						flowHandler = flowHandler2;
						obj = obj2;
						tS_HealGuard = tS_HealGuard5;
						num = 5;
						continue;
					}
					goto IL_03ce;
				case 4:
					tS_HealGuard2 = tS_HealGuard3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (351086409));
					goto IL_02fe;
				case 12:
					tS_HealGuard10 = tS_HealGuard9;
					valueInput7 = valueInput6;
					TraceRt.WO((valueInput7), (416116942));
					goto IL_0390;
				case 10:
					tS_HealGuard13 = tS_HealGuard4;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (370121577));
					goto IL_03ae;
				case 17:
					tS_HealGuard16.revive = valueInput12;
					tS_HealGuard11 = self;
					valueInput8 = ((FlowNode)(self)).AddValueInput<bool>((string)("获取敌方"), (string)("isEnemy"));
					if (TraceRt.On)
					{
						valueInput9 = valueInput8;
						tS_HealGuard12 = tS_HealGuard11;
						num = 6;
						continue;
					}
					goto IL_0372;
				case 0:
					tS_HealGuard8.value = valueInput5;
					tS_HealGuard15 = self;
					valueInput11 = ((FlowNode)(self)).AddValueInput<bool>((string)("可复活"), (string)("revive"));
					if (TraceRt.On)
					{
						valueInput12 = valueInput11;
						tS_HealGuard16 = tS_HealGuard15;
						num = 13;
						continue;
					}
					goto IL_0354;
				case 2:
					tS_HealGuard3.healTarget = valueInput2;
					tS_HealGuard14 = self;
					valueInput10 = ((FlowNode)(self)).AddValueInput<EValueAddType>((string)("回复类型"), (string)("addType"));
					if (TraceRt.On)
					{
						valueInput3 = valueInput10;
						tS_HealGuard6 = tS_HealGuard14;
						num = 1;
						continue;
					}
					goto IL_0319;
				case 1:
					tS_HealGuard14 = tS_HealGuard6;
					valueInput10 = valueInput3;
					TraceRt.WO((valueInput10), (ExprUtility.Multiply((2087452365), (-1095504513))));
					goto IL_0319;
				case 11:
					tS_HealGuard9.ownerType = valueInput6;
					tS_HealGuard13 = self;
					flowOutput2 = ((FlowNode)(self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tS_HealGuard4 = tS_HealGuard13;
						num = 10;
						continue;
					}
					goto IL_03ae;
				case 5:
					tS_HealGuard5 = tS_HealGuard;
					obj2 = obj;
					flowHandler2 = (<>c.<>9__0_0 = (Flow f) =>
					{
						int num2;
						if (TraceRt.On)
						{
							num2 = 9;
							goto IL_0009;
						}
						goto IL_013b;
						IL_013b:
						num2 = 2;
						goto IL_0009;
						IL_0009:
						object obj3 = default;
						Graph graph2 = default;
						object obj6 = default;
						object obj4 = default;
						TS_HealGuard tS_HealGuard17 = default;
						EOwnerType eOwnerType = default;
						Entity entity2 = default;
						Unit unit = default;
						Entity entity = default;
						List<Entity> list = default;
						Unit unit2 = default;
						int num3 = default;
						TeamEntity teamEntity = default;
						while (true)
						{
							object obj7;
							object obj5;
							switch (num2)
							{
							case 4:
								obj7 = obj3;
								obj5 = graph2.name;
								goto IL_01ab;
							case 0:
								obj7 = obj3;
								obj5 = null;
								goto IL_01ab;
							case 8:
								Log.Warning((string)(ZString.Format((string)(obj6), (string)(obj4), (string)(((Node)(tS_HealGuard17)).name))));
								eOwnerType = (EOwnerType)(0);
								goto IL_003a;
							case 1:
								eOwnerType = ((ValueInput<EOwnerType>)(tS_HealGuard17.ownerType)).value;
								if (eOwnerType == (EOwnerType)(1))
								{
									num2 = 3;
									continue;
								}
								goto IL_003a;
							case 5:
								entity2 = ((ATargetScriptBase)(tS_HealGuard17)).Owner<Entity>();
								unit = entity2 as Unit;
								if (unit != null)
								{
									num2 = 1;
									continue;
								}
								num2 = 1;
								goto IL_02d9;
							case 7:
								entity = ((ValueInput<Unit>)(tS_HealGuard17.healTarget)).value;
								if (entity == null)
								{
									entity = unit;
								}
								num2 = 6;
								continue;
							case 2:
								tS_HealGuard17 = ((Flow*)((nint)(&f)))->node as TS_HealGuard;
								if (tS_HealGuard17 == null)
								{
									return;
								}
								num2 = 5;
								continue;
							case 3:
							{
								Graph graph = ((Node)(tS_HealGuard17)).graph;
								if (graph == null)
								{
									graph2 = graph;
									obj3 = "TS_HealGuard: 对象类型不能为Team(队伍没有耐力), 已按Character处理. Graph: {0}, Node: {1}";
									num2 = 0;
								}
								else
								{
									graph2 = graph;
									obj3 = "TS_HealGuard: 对象类型不能为Team(队伍没有耐力), 已按Character处理. Graph: {0}, Node: {1}";
									num2 = 4;
								}
								continue;
							}
							case 6:
								{
									PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
									try
									{
										num2 = 3;
										while (true)
										{
											switch (num2)
											{
											case 2:
												unit2 = list[num3] as Unit;
												if (unit2 != null)
												{
													num2 = 0;
													continue;
												}
												goto IL_01f6;
											case 0:
												TS_HealGuardHandler.TryHealOne((Unit)(unit), (Unit)(unit2), (TS_HealGuard)(tS_HealGuard17));
												goto IL_01f6;
											default:
												((Entity)(entity)).GetRelativeEntity((EOwnerType)((int)eOwnerType), ((((ValueInput<bool>)(tS_HealGuard17.isEnemy)).value ? ((byte)1) : ((byte)0))) != 0, (List<Entity>)(list));
												num3 = ExprUtility.Multiply((-1691519837), (0));
												goto IL_022e;
											case 4:
												num3 = ExprUtility.Add((num3), (1));
												goto IL_022e;
											case 1:
												{
													if (num3 < list.Count)
													{
														num2 = 2;
														continue;
													}
													break;
												}
												IL_01f6:
												num2 = 4;
												continue;
												IL_022e:
												num2 = 1;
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
									goto IL_02f7;
								}
								IL_02f7:
								num2 = 0;
								goto IL_02d9;
								IL_01ab:
								obj4 = obj5;
								obj6 = obj7;
								num2 = 8;
								continue;
								IL_003a:
								num2 = 7;
								continue;
								IL_02d9:
								while (true)
								{
									switch (num2)
									{
									case 2:
									{
										Unit unit3 = ((TeamEntity)(teamEntity)).GetCurMainMember();
										TS_HealGuardHandler.TryHealOne((Unit)(unit3), (Unit)(unit3), (TS_HealGuard)(tS_HealGuard17));
										break;
									}
									default:
										teamEntity = ((Entity)(entity2)).GetRelativeEntity((((byte)(1))) != 0, (((byte)(0))) != 0) as TeamEntity;
										if (teamEntity != null)
										{
											goto IL_0300;
										}
										break;
									case 0:
										((FlowOutput)(tS_HealGuard17.output)).Call((f));
										return;
									}
									break;
									IL_0300:
									num2 = 2;
								}
								goto IL_02f7;
							}
							break;
						}
						TraceRt.E0((344395653));
						goto IL_013b;
					});
					goto IL_03ce;
				case 8:
					tS_HealGuard7 = tS_HealGuard8;
					valueInput4 = valueInput5;
					TraceRt.WO((valueInput4), (50841512));
					goto IL_0336;
				case 6:
					tS_HealGuard11 = tS_HealGuard12;
					valueInput8 = valueInput9;
					TraceRt.WO((valueInput8), (419308531));
					goto IL_0372;
				case 15:
					tS_HealGuard6.addType = valueInput3;
					tS_HealGuard7 = self;
					valueInput4 = ((FlowNode)(self)).AddValueInput<FP>((string)("回复数值"), (string)("value"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput4;
						tS_HealGuard8 = tS_HealGuard7;
						num = 8;
						continue;
					}
					goto IL_0336;
				case 9:
					tS_HealGuard2 = self;
					valueInput = ((FlowNode)(self)).AddValueInput<Unit>((string)("回复目标"), (string)("healTarget"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						tS_HealGuard3 = tS_HealGuard2;
						num = 4;
						continue;
					}
					goto IL_02fe;
				case 3:
					{
						((FlowNode)(tS_HealGuard)).AddFlowInput((string)(obj), (FlowHandler)(flowHandler), (string)(""));
						return;
					}
					IL_0390:
					valueInput6 = valueInput7;
					tS_HealGuard9 = tS_HealGuard10;
					num = 11;
					continue;
					IL_0336:
					valueInput5 = valueInput4;
					tS_HealGuard8 = tS_HealGuard7;
					num = 0;
					continue;
					IL_03ce:
					flowHandler = flowHandler2;
					obj = obj2;
					tS_HealGuard = tS_HealGuard5;
					num = 3;
					continue;
					IL_0319:
					valueInput3 = valueInput10;
					tS_HealGuard6 = tS_HealGuard14;
					num = 15;
					continue;
					IL_0354:
					valueInput12 = valueInput11;
					tS_HealGuard16 = tS_HealGuard15;
					num = 17;
					continue;
					IL_0372:
					valueInput9 = valueInput8;
					tS_HealGuard12 = tS_HealGuard11;
					num = 14;
					continue;
					IL_03ae:
					flowOutput = flowOutput2;
					tS_HealGuard4 = tS_HealGuard13;
					num = 7;
					continue;
					IL_02fe:
					valueInput2 = valueInput;
					tS_HealGuard3 = tS_HealGuard2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((360709882));
			goto IL_01a4;
		}

		private static void TryHealOne(Unit caster, Unit healTarget, TS_HealGuard node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00f9;
			IL_00f9:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!(((NumericComponent)(((Entity)(healTarget)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(2))) > ((0)))
					{
						num = 1;
						continue;
					}
					goto IL_00aa;
				case 1:
					if (((ValueInput<bool>)(node.revive)).value)
					{
						goto IL_00aa;
					}
					return;
				case 3:
					if (healTarget == null)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					{
						((Unit)(caster)).HealGuard((Unit)(healTarget), (((ValueInput<FP>)(node.value)).value), (EValueAddType)((int)((ValueInput<EValueAddType>)(node.addType)).value), (((Node)(node)).graph));
						return;
					}
					IL_00aa:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((309556852));
			goto IL_00f9;
		}
	}
}
