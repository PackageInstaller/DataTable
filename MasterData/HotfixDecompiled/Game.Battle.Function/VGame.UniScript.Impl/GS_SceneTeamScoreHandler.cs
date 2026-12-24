namespace VGame.UniScript.Impl
{
	public class GS_SceneTeamScoreHandler : AFlowNodeHandler<GS_SceneTeamScore>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public GS_SceneTeamScore self;

			public GS_SceneTeamScoreHandler <>4__this;

			internal FP <RegisterPorts>b__0()
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000b;
				}
				goto IL_0071;
				IL_0071:
				num = 1;
				goto IL_000b;
				IL_000b:
				Entity entity = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						FP fP = ((GS_SceneTeamScoreHandler)(<>4__this)).GetTeamScore((Entity)(entity), (((byte)(0))) != 0);
						FP fP2 = ((GS_SceneTeamScoreHandler)(<>4__this)).GetTeamScore((Entity)(entity), (((byte)(1))) != 0);
						if (!(fP) > (fP2))
						{
							return fP2;
						}
						return fP;
					}
					case 1:
						entity = ((Node)(self)).GraphAgent<Entity>();
						if (entity != null)
						{
							goto IL_00ac;
						}
						return FP.Zero;
					}
					break;
					IL_00ac:
					num = 0;
				}
				TraceRt.E0((20467965));
				goto IL_0071;
			}

			internal FP <RegisterPorts>b__1()
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_005d;
				IL_005d:
				num = 0;
				goto IL_0008;
				IL_0008:
				Entity entity = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						entity = ((Node)(self)).GraphAgent<Entity>();
						if (entity != null)
						{
							goto IL_001c;
						}
						return FP.Zero;
					case 1:
					{
						FP fP = ((GS_SceneTeamScoreHandler)(<>4__this)).GetTeamScore((Entity)(entity), (((byte)(0))) != 0);
						FP fP2 = ((GS_SceneTeamScoreHandler)(<>4__this)).GetTeamScore((Entity)(entity), (((byte)(1))) != 0);
						if (!(fP) < (fP2))
						{
							return fP2;
						}
						return fP;
					}
					}
					break;
					IL_001c:
					num = 1;
				}
				TraceRt.E0((278570256));
				goto IL_005d;
			}

			internal void <RegisterPorts>b__2(Flow flow)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0049;
				IL_0049:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((GS_SceneTeamScoreHandler)(<>4__this)).Exec((flow), (GS_SceneTeamScore)(self));
					return;
				}
				TraceRt.E0((ExprUtility.Xor((2074507540), (1721827471))));
				goto IL_0049;
			}
		}

		private Dictionary<Entity, ModifierHandle> _op;

		public override void RegisterPorts(GS_SceneTeamScore self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0190;
			IL_0190:
			num = 7;
			goto IL_000b;
			IL_000b:
			GS_SceneTeamScore gS_SceneTeamScore5 = default;
			ValueInput<bool> valueInput4 = default;
			<>c__DisplayClass1_0 obj = default;
			ValueInput<bool> valueInput8 = default;
			GS_SceneTeamScore gS_SceneTeamScore12 = default;
			GS_SceneTeamScore gS_SceneTeamScore6 = default;
			ValueInput<IUniAgent> valueInput5 = default;
			GS_SceneTeamScore gS_SceneTeamScore9 = default;
			ValueOutput<FP> valueOutput3 = default;
			ValueOutput<FP> valueOutput = default;
			GS_SceneTeamScore gS_SceneTeamScore = default;
			GS_SceneTeamScore gS_SceneTeamScore10 = default;
			FlowOutput flowOutput = default;
			ValueInput<FP> valueInput2 = default;
			GS_SceneTeamScore gS_SceneTeamScore3 = default;
			while (true)
			{
				GS_SceneTeamScore gS_SceneTeamScore4;
				ValueInput<bool> valueInput3;
				GS_SceneTeamScore gS_SceneTeamScore11;
				ValueInput<bool> valueInput7;
				GS_SceneTeamScore gS_SceneTeamScore7;
				ValueInput<IUniAgent> valueInput6;
				GS_SceneTeamScore gS_SceneTeamScore14;
				ValueOutput<FP> valueOutput4;
				GS_SceneTeamScore gS_SceneTeamScore13;
				FlowOutput flowOutput2;
				GS_SceneTeamScore gS_SceneTeamScore2;
				ValueInput<FP> valueInput;
				GS_SceneTeamScore gS_SceneTeamScore8;
				ValueOutput<FP> valueOutput2;
				switch (num)
				{
				case 8:
					gS_SceneTeamScore4 = gS_SceneTeamScore5;
					valueInput3 = valueInput4;
					TraceRt.WO((valueInput3), (490092951 ^ 0x1F57CD23));
					goto IL_0351;
				case 9:
					gS_SceneTeamScore5.isMinus = valueInput4;
					gS_SceneTeamScore11 = obj.self;
					valueInput7 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("Reset"), (string)("Reset"));
					if (TraceRt.On)
					{
						valueInput8 = valueInput7;
						gS_SceneTeamScore12 = gS_SceneTeamScore11;
						num = 14;
						continue;
					}
					goto IL_036f;
				case 14:
					gS_SceneTeamScore11 = gS_SceneTeamScore12;
					valueInput7 = valueInput8;
					TraceRt.WO((valueInput7), (0x65C64961 ^ 1620008943));
					goto IL_036f;
				case 4:
					gS_SceneTeamScore7 = gS_SceneTeamScore6;
					valueInput6 = valueInput5;
					TraceRt.WO((valueInput6), (ExprUtility.Multiply((-1077986125), (1849706579))));
					goto IL_0317;
				case 11:
					gS_SceneTeamScore9.maxScore = valueOutput3;
					gS_SceneTeamScore14 = obj.self;
					valueOutput4 = ((FlowNode)(obj.self)).AddValueOutput((string)("MinScore"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__1)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput = valueOutput4;
						gS_SceneTeamScore = gS_SceneTeamScore14;
						num = 13;
						continue;
					}
					goto IL_03c9;
				case 2:
					gS_SceneTeamScore13 = gS_SceneTeamScore10;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (13708989));
					goto IL_038d;
				case 0:
					gS_SceneTeamScore6.owner = valueInput5;
					gS_SceneTeamScore2 = obj.self;
					valueInput = ((FlowNode)(obj.self)).AddValueInput<FP>((string)("值"), (string)("值"));
					if (TraceRt.On)
					{
						valueInput2 = valueInput;
						gS_SceneTeamScore3 = gS_SceneTeamScore2;
						num = 1;
						continue;
					}
					goto IL_0333;
				case 13:
					gS_SceneTeamScore14 = gS_SceneTeamScore;
					valueOutput4 = valueOutput;
					TraceRt.WO((valueOutput4), (423246087));
					goto IL_03c9;
				case 12:
					gS_SceneTeamScore12.reset = valueInput8;
					gS_SceneTeamScore13 = obj.self;
					flowOutput2 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Out"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						gS_SceneTeamScore10 = gS_SceneTeamScore13;
						num = 2;
						continue;
					}
					goto IL_038d;
				case 7:
					obj = new <>c__DisplayClass1_0();
					obj.self = self;
					obj.<>4__this = this;
					gS_SceneTeamScore7 = obj.self;
					valueInput6 = ((FlowNode)(obj.self)).AddValueInput<IUniAgent>((string)("Owner"), (string)("Owner"));
					if (TraceRt.On)
					{
						valueInput5 = valueInput6;
						gS_SceneTeamScore6 = gS_SceneTeamScore7;
						num = 4;
						continue;
					}
					goto IL_0317;
				case 6:
					gS_SceneTeamScore10.output = flowOutput;
					gS_SceneTeamScore8 = obj.self;
					valueOutput2 = ((FlowNode)(obj.self)).AddValueOutput((string)("MaxScore"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__0)), (string)(""));
					if (TraceRt.On)
					{
						valueOutput3 = valueOutput2;
						gS_SceneTeamScore9 = gS_SceneTeamScore8;
						num = 10;
						continue;
					}
					goto IL_03ab;
				case 10:
					gS_SceneTeamScore8 = gS_SceneTeamScore9;
					valueOutput2 = valueOutput3;
					TraceRt.WO((valueOutput2), (301838004));
					goto IL_03ab;
				case 3:
					gS_SceneTeamScore3.value = valueInput2;
					gS_SceneTeamScore4 = obj.self;
					valueInput3 = ((FlowNode)(obj.self)).AddValueInput<bool>((string)("降低数值"), (string)("降低数值"));
					if (TraceRt.On)
					{
						valueInput4 = valueInput3;
						gS_SceneTeamScore5 = gS_SceneTeamScore4;
						num = 8;
						continue;
					}
					goto IL_0351;
				case 1:
					gS_SceneTeamScore2 = gS_SceneTeamScore3;
					valueInput = valueInput2;
					TraceRt.WO((valueInput), (ExprUtility.Add((-54884371), (251097933))));
					goto IL_0333;
				case 15:
					{
						gS_SceneTeamScore.minScore = valueOutput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_0317:
					valueInput5 = valueInput6;
					gS_SceneTeamScore6 = gS_SceneTeamScore7;
					num = 0;
					continue;
					IL_03ab:
					valueOutput3 = valueOutput2;
					gS_SceneTeamScore9 = gS_SceneTeamScore8;
					num = 11;
					continue;
					IL_0351:
					valueInput4 = valueInput3;
					gS_SceneTeamScore5 = gS_SceneTeamScore4;
					num = 9;
					continue;
					IL_036f:
					valueInput8 = valueInput7;
					gS_SceneTeamScore12 = gS_SceneTeamScore11;
					num = 12;
					continue;
					IL_0333:
					valueInput2 = valueInput;
					gS_SceneTeamScore3 = gS_SceneTeamScore2;
					num = 3;
					continue;
					IL_038d:
					flowOutput = flowOutput2;
					gS_SceneTeamScore10 = gS_SceneTeamScore13;
					num = 6;
					continue;
					IL_03c9:
					valueOutput = valueOutput4;
					gS_SceneTeamScore = gS_SceneTeamScore14;
					num = 15;
					continue;
				}
				break;
			}
			TraceRt.E0((473470438));
			goto IL_0190;
		}

		private FP GetTeamScore(Entity agent, bool isEnemy)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0085;
			IL_0085:
			num = 6;
			goto IL_0008;
			IL_0008:
			Entity entity2 = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
				{
					Entity entity = ((Entity)(agent)).GetRelativeEntity((((byte)(1))) != 0, ((isEnemy ? ((byte)1) : ((byte)0))) != 0);
					if (entity == null)
					{
						entity2 = entity;
						num = 0;
					}
					else
					{
						entity2 = entity;
						num = 2;
					}
					continue;
				}
				case 2:
					obj2 = ((Entity)(entity2)).GetComponent<NumericComponent>();
					goto IL_00b5;
				case 4:
				{
					object obj3 = obj4;
					if (obj3 == null)
					{
						obj = obj3;
						num = 1;
					}
					else
					{
						obj = obj3;
						num = 3;
					}
					continue;
				}
				case 1:
					return FP.Zero;
				case 0:
					obj2 = null;
					goto IL_00b5;
				case 3:
					{
						return ((NumericComponent)(obj)).GetFinalValue((ENumericId)(36));
					}
					IL_00b5:
					obj4 = obj2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((338966320), (isEnemy ? 1 : 0));
			goto IL_0085;
		}

		private void Exec(Flow flow, GS_SceneTeamScore self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0077;
			IL_0077:
			num = 4;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					FP fP = ((GS_SceneTeamScoreHandler)(this)).GetTeamScore((Entity)(entity), (((byte)(0))) != 0);
					((GS_SceneTeamScoreHandler)(this)).ModifyTeamScore((Entity)(entity), (fP), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (GS_SceneTeamScore)(self));
					goto IL_0089;
				}
				case 0:
					if (((ValueInput<bool>)(self.reset)).value)
					{
						num = 2;
						continue;
					}
					goto IL_0089;
				case 4:
					entity = ((Node)(self)).GraphAgent<Entity>();
					if (entity == null)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					{
						((GS_SceneTeamScoreHandler)(this)).ModifyTeamScore((Entity)(entity), (((ValueInput<FP>)(self.value)).value), ((((ValueInput<bool>)(self.isMinus)).value ? ((byte)1) : ((byte)0))) != 0, (GS_SceneTeamScore)(self));
						((GS_SceneTeamScoreHandler)(this)).SendRoundScoreEvent((GS_SceneTeamScore)(self), (Entity)(entity));
						((FlowOutput)(self.output)).Call((flow));
						return;
					}
					IL_0089:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((66671180));
			goto IL_0077;
		}

		private unsafe void ModifyTeamScore(Entity agent, FP delta, bool isMinus, GS_SceneTeamScore self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				Numeric numeric = ((TbNumeric)(((Tables)(CfgManager.tables)).TbNumeric)).GetOrDefault((ENumericId)(36));
				List<Entity> list = default;
				PooledObject<List<Entity>> pooledObject = ListPool<Entity>.Get(out *(List<Entity>*)((UIntPtr)(&list)));
				try
				{
					num = 9;
					Dictionary<Entity, ModifierHandle> dictionary3 = default;
					GS_SceneTeamScoreHandler gS_SceneTeamScoreHandler = default;
					Entity entity3 = default;
					NumericComponent numericComponent2 = default;
					FP fP = default;
					FP fP5 = default;
					int num3 = default;
					FP fP3 = default;
					Entity current = default;
					NumericComponent numericComponent = default;
					Dictionary<Entity, ModifierHandle> dictionary2 = default;
					Entity entity2 = default;
					ModifierHandle modifierHandle2 = default;
					ModifierHandle value = default;
					while (true)
					{
						GS_SceneTeamScoreHandler gS_SceneTeamScoreHandler2;
						Dictionary<Entity, ModifierHandle> dictionary4;
						FP fP4;
						int num2;
						switch (num)
						{
						case 2:
							gS_SceneTeamScoreHandler2 = this;
							dictionary4 = new Dictionary<Entity, ModifierHandle>();
							if (TraceRt.On)
							{
								dictionary3 = dictionary4;
								gS_SceneTeamScoreHandler = gS_SceneTeamScoreHandler2;
								num = 5;
								break;
							}
							goto IL_0212;
						case 6:
							if (((Numeric)(numeric)).Type != ENumericType.Dynamic)
							{
								num = 7;
								break;
							}
							switch (0)
							{
							default:
							{
								List<Entity>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 2:
											{
												NumericComponent numericComponent3 = ((Entity)(entity3)).GetComponent<NumericComponent>();
												if (numericComponent3 == null)
												{
													numericComponent2 = numericComponent3;
													num = 1;
												}
												else
												{
													numericComponent2 = numericComponent3;
													num = 4;
												}
												continue;
											}
											case 1:
											case 5:
												break;
											default:
											{
												Entity current2 = enumerator.Current;
												if (current2 == null)
												{
													entity3 = current2;
													num = 5;
												}
												else
												{
													entity3 = current2;
													num = 2;
												}
												continue;
											}
											case 3:
												if (!enumerator.MoveNext())
												{
													return;
												}
												num = 0;
												continue;
											case 4:
												((NumericComponent)(numericComponent2)).ModifyPart((ENumericId)(36), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (fP), (((Node)(self)).graph));
												break;
											}
											break;
										}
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
							}
							}
						case 1:
							fP = (fP5) * ((num3));
							if (numeric != null)
							{
								num = 6;
								break;
							}
							return;
						case 3:
							gS_SceneTeamScoreHandler._op = dictionary3;
							goto IL_0199;
						case 7:
							if (_op == null)
							{
								num = 2;
								break;
							}
							goto IL_0199;
						case 4:
							fP4 = fP3;
							num2 = -1;
							goto IL_01f2;
						case 0:
							fP4 = fP3;
							num2 = 1;
							goto IL_01f2;
						case 5:
							gS_SceneTeamScoreHandler2 = gS_SceneTeamScoreHandler;
							dictionary4 = dictionary3;
							TraceRt.WO((dictionary4), (242646610));
							goto IL_0212;
						default:
						{
							((Entity)(agent)).GetRelativeEntity((EOwnerType)(1), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (List<Entity>)(list));
							FP fP2 = delta;
							if (!isMinus)
							{
								fP3 = fP2;
								num = 0;
							}
							else
							{
								fP3 = fP2;
								num = 4;
							}
							break;
						}
						case 8:
							{
								List<Entity>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										num = 6;
										while (true)
										{
											Dictionary<Entity, ModifierHandle> dictionary;
											Entity entity;
											ModifierHandle modifierHandle;
											switch (num)
											{
											case 6:
												if (!enumerator.MoveNext())
												{
													return;
												}
												num = 5;
												continue;
											default:
												current = enumerator.Current;
												numericComponent = ((Entity)(current)).GetComponent<NumericComponent>();
												if (numericComponent != null)
												{
													num = 4;
													continue;
												}
												break;
											case 2:
												dictionary2.Add(entity2, modifierHandle2);
												break;
											case 3:
											{
												ModifierHandle modifierHandle3 = ((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(36), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (fP), (((Node)(self)).graph));
												dictionary = _op;
												entity = current;
												modifierHandle = modifierHandle3;
												if (TraceRt.On)
												{
													modifierHandle2 = modifierHandle;
													entity2 = entity;
													dictionary2 = dictionary;
													num = 1;
													continue;
												}
												goto IL_036e;
											}
											case 0:
												((NumericComponent)(numericComponent)).ModifyModifier((value), (fP));
												break;
											case 4:
												num = ((!_op.TryGetValue(current, out value)) ? 3 : 0);
												continue;
											case 1:
												{
													dictionary = dictionary2;
													entity = entity2;
													modifierHandle = modifierHandle2;
													TraceRt.WS((188019084));
													goto IL_036e;
												}
												IL_036e:
												modifierHandle2 = modifierHandle;
												entity2 = entity;
												dictionary2 = dictionary;
												num = 2;
												continue;
											}
											break;
										}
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
							}
							IL_0212:
							dictionary3 = dictionary4;
							gS_SceneTeamScoreHandler = gS_SceneTeamScoreHandler2;
							num = 3;
							break;
							IL_01f2:
							num3 = num2;
							fP5 = fP4;
							num = 1;
							break;
							IL_0199:
							num = 8;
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
			}
			int num4 = 0x38F071DF ^ 664596067;
			long serializedValue = delta._serializedValue;
			TraceRt.E2((num4), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))), (isMinus ? 1 : 0));
			goto IL_0023;
		}

		private void SendRoundScoreEvent(GS_SceneTeamScore self, Entity agent)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00e2;
			IL_00e2:
			num = 0;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity = default;
			Entity entity = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					((EventDispatcherComponent)(((Entity)(((Entity)(teamEntity)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireLogicAndViewEvent((new Evt_RoundScoreEvent
					{
						team = teamEntity,
						TeamId = ((TeamEntity)(teamEntity)).TeamId,
						isWinner = ((byte)(0) != 0),
						roundScoreChangeType = (EScenePassiveUIType)(0)
					}));
					return;
				case 1:
					obj = ((ValueInput<IUniAgent>)(self.owner)).value as Entity;
					if (obj == null)
					{
						entity = (Entity)obj;
						num = 5;
						continue;
					}
					goto IL_0170;
				case 0:
					if (!((BattleScriptComponent)(((Entity)(((Node)(self)).GraphAgent<Entity>())).GetBattleScriptComponent())).BInit)
					{
						return;
					}
					num = 1;
					continue;
				case 5:
					obj = agent;
					goto IL_0170;
				case 2:
					{
						teamEntity = ((Entity)(entity)).GetRelativeEntity((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0) as TeamEntity;
						if (teamEntity != null)
						{
							num = 4;
							continue;
						}
						return;
					}
					IL_0170:
					entity = (Entity)obj;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((326345371));
			goto IL_00e2;
		}

		public override void OnGraphStoped(GS_SceneTeamScore self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			KeyValuePair<Entity, ModifierHandle> current = default;
			NumericComponent numericComponent = default;
			GS_SceneTeamScoreHandler gS_SceneTeamScoreHandler = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_op != null)
					{
						goto IL_0043;
					}
					return;
				case 0:
				{
					Dictionary<Entity, ModifierHandle>.Enumerator enumerator = _op.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00b2:
							num = 3;
							while (true)
							{
								switch (num)
								{
								default:
								{
									current = enumerator.Current;
									NumericComponent numericComponent2 = ((Entity)(current.Key)).GetComponent<NumericComponent>();
									if (numericComponent2 == null)
									{
										numericComponent = numericComponent2;
										num = 1;
									}
									else
									{
										numericComponent = numericComponent2;
										num = 2;
									}
									continue;
								}
								case 1:
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0076;
								case 2:
									((NumericComponent)(numericComponent)).RestorePart((ENumericId)(36), (ENumericPart)(1), (current.Value));
									break;
								}
								goto IL_00b2;
								continue;
								end_IL_0076:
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
						GS_SceneTeamScoreHandler gS_SceneTeamScoreHandler2;
						object obj2;
						switch (num)
						{
						case 2:
							gS_SceneTeamScoreHandler2 = gS_SceneTeamScoreHandler;
							obj2 = obj;
							TraceRt.WO((obj2), (ExprUtility.Xor((-605728273), (-580338301))));
							break;
						default:
							gS_SceneTeamScoreHandler2 = this;
							obj2 = null;
							if (TraceRt.On)
							{
								obj = obj2;
								gS_SceneTeamScoreHandler = gS_SceneTeamScoreHandler2;
								num = 2;
								continue;
							}
							break;
						case 1:
							gS_SceneTeamScoreHandler._op = (Dictionary<Entity, ModifierHandle>)obj;
							return;
						}
						obj = obj2;
						gS_SceneTeamScoreHandler = gS_SceneTeamScoreHandler2;
						num = 1;
					}
				}
				}
				break;
				IL_0043:
				num = 0;
			}
			TraceRt.E0((475318935));
			goto IL_001c;
		}
	}
}
