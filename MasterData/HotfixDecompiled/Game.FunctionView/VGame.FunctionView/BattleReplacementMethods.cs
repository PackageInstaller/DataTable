namespace VGame.FunctionView
{
	public sealed class BattleReplacementMethods : IBattleTextArgs
	{
		private readonly IBattleTextData _data;

		private readonly int? _numericSkillId;

		private readonly IBattleTextArgs _currentArgs;

		private readonly Func<string, FP?> _liveValue;

		private readonly int? _passiveId;

		private readonly int _passiveLevel;

		private readonly FP? _totalLogic;

		internal bool TrackLogicGrowth { get; set; }

		internal bool ScalesWithLogic { get; private set; }

		public BattleReplacementMethods(IBattleTextData data, int? numericSkillId = null, IBattleTextArgs currentArgs = null)
		{
			int num = 0;
			BattleReplacementMethods battleReplacementMethods = default;
			IBattleTextData data2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					throw new System.ArgumentNullException("data");
				case 2:
					battleReplacementMethods._data = data2;
					_numericSkillId = numericSkillId;
					_currentArgs = currentArgs;
					return;
				}
				base..ctor();
				if (data == null)
				{
					data2 = data;
					battleReplacementMethods = this;
					num = 1;
				}
				else
				{
					data2 = data;
					battleReplacementMethods = this;
					num = 2;
				}
			}
		}

		public BattleReplacementMethods(IBattleTextData data, Func<string, FP?> liveValue)
			: this(data)
		{
			_liveValue = liveValue;
		}

		public BattleReplacementMethods(IBattleTextData data, int passiveId, int passiveLevel, FP totalLogic)
			: this(data)
		{
			_passiveId = passiveId;
			_passiveLevel = passiveLevel;
			_totalLogic = totalLogic;
		}

		public unsafe BattleTextValueResult Read(string address)
		{
			int num = 4;
			string text = default;
			string[] array = default;
			string[] array2 = default;
			int num4 = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			FP? fP = default;
			CNumericSkill cNumericSkill = default;
			CToken cToken = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					text = array[0];
					num = ((text == "passive") ? 32 : 21);
					break;
				case 32:
					if (array.Length == 4)
					{
						num = 18;
						break;
					}
					goto IL_0646;
				case 31:
					return BattleReplacementMethods.InvalidAddress();
				case 12:
					num = ((_currentArgs != null) ? 33 : 45);
					break;
				case 24:
					num = ((!(text == "token")) ? 9 : 17);
					break;
				case 40:
					array = address.Split((char)47, (StringSplitOptions)(0));
					array2 = array;
					num4 = 0;
					goto IL_063a;
				case 18:
					if (BattleReplacementMethods.TryId((string)(array[ExprUtility.Xor((-2097817526), (-2097817525))]), out *(int*)((UIntPtr)(&num3))))
					{
						num = 43;
						break;
					}
					goto IL_0646;
				case 43:
					if (!BattleReplacementMethods.TryId((string)(array[2]), out *(int*)((UIntPtr)(&num2))))
					{
						goto IL_0646;
					}
					num = 23;
					break;
				case 14:
					num = (_numericSkillId.HasValue ? 0 : 2);
					break;
				case 17:
					if (BattleReplacementMethods.IsNumericPath((array), (2)))
					{
						num = 26;
						break;
					}
					goto IL_0339;
				case 25:
					if (!BattleReplacementMethods.TryId((string)(array[1]), out *(int*)((UIntPtr)(&num5))))
					{
						goto IL_079f;
					}
					num = 37;
					break;
				case 44:
					return BattleReplacementMethods.MissingRecord((string)("NumericSkill"), (string)(_numericSkillId.Value.ToString(CultureInfo.InvariantCulture)));
				case 0:
					return ((BattleReplacementMethods)(this)).ReadNumeric((_numericSkillId.Value), (string)(array[ExprUtility.Xor((-2097817526), (-2097817525))]), (((array.Length == 3) ? ((byte)1) : ((byte)0))) != 0);
				case 13:
					num = ((!BattleReplacementMethods.IsNumericPath((array), (1))) ? 31 : 14);
					break;
				case 48:
					return BattleTextValueResult.Ok((BattleTextValue.FromFixedPoint((fP.Value), (string)(null))));
				case 2:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(2), (string)("num 短写需要当前 NumericSkill ID。"));
				case 37:
					return ((BattleReplacementMethods)(this)).ReadNumeric((num5), (string)(array[2]), (((array.Length == 4) ? ((byte)1) : ((byte)0))) != 0);
				case 36:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(2), (string)("短写参数需要当前参数集合或 NumericSkill ID。"));
				case 30:
					num = ((num4 >= array2.Length) ? 28 : 47);
					break;
				case 28:
					num = ((array.Length != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 12);
					break;
				case 35:
					if (BattleReplacementMethods.IsNumericPath((array), (2)))
					{
						num = 25;
						break;
					}
					goto IL_079f;
				case 22:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(2), (string)(ZString.Format((string)("NumericSkill {0} 未关联 PassiveSkill 参数集合。"), (((CNumericSkill)(cNumericSkill)).Id))));
				case 29:
					return BattleReplacementMethods.InvalidAddress();
				case 39:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_063a;
				case 41:
					return BattleReplacementMethods.InvalidAddress();
				case 19:
					return ((BattleReplacementMethods)(this)).ReadPassive((_passiveId.Value), (_passiveLevel), (string)(address));
				case 47:
					num = (BattleReplacementMethods.IsSegment((string)(array2[num4])) ? 39 : 15);
					break;
				case 33:
					return ((IBattleTextArgs)(_currentArgs)).Read((string)(address));
				case 8:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(4), (string)("当前 Token 没有该运行时参数。"));
				case 5:
					return ((BattleReplacementMethods)(this)).ReadPassive((((CNumericSkill)(cNumericSkill)).PSkillID), (((CNumericSkill)(cNumericSkill)).PSkillLevel), (string)(address));
				case 15:
					return BattleReplacementMethods.InvalidAddress();
				case 16:
					return BattleReplacementMethods.InvalidAddress();
				case 21:
					num = ((text == "num") ? 13 : 7);
					break;
				case 7:
					num = ((!(text == "numeric")) ? 24 : 35);
					break;
				case 42:
					cNumericSkill = ((IBattleTextData)(_data)).GetNumeric((_numericSkillId.Value));
					num = ((cNumericSkill == null) ? 44 : 6);
					break;
				case 11:
					if (_liveValue != null)
					{
						num = 1;
						break;
					}
					goto IL_02b2;
				default:
					num = ((!string.IsNullOrEmpty(address)) ? 11 : 29);
					break;
				case 1:
					if (address.StartsWith("live/", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 10;
						break;
					}
					goto IL_02b2;
				case 27:
					cToken = ((IBattleTextData)(_data)).GetToken((ETokenType)(num6));
					num = ((cToken == null) ? 46 : 38);
					break;
				case 26:
					if (BattleReplacementMethods.TryId((string)(array[ExprUtility.Xor((-2097817526), (-2097817525))]), out *(int*)((UIntPtr)(&num6))))
					{
						num = 27;
						break;
					}
					goto IL_0339;
				case 20:
					return BattleReplacementMethods.InvalidAddress();
				case 45:
					num = ((!_passiveId.HasValue) ? 34 : 19);
					break;
				case 46:
					return BattleReplacementMethods.MissingRecord((string)("Token"), (string)(array[1]));
				case 6:
					num = ((((CNumericSkill)(cNumericSkill)).PSkillID != 0) ? 5 : 22);
					break;
				case 34:
					num = ((!_numericSkillId.HasValue) ? 36 : 42);
					break;
				case 38:
					return ((BattleReplacementMethods)(this)).ReadNumGroup((IReadOnlyList<NumGroup>)(((CToken)(cToken)).Num), (string)(array[2]), (((array.Length == 4) ? ((byte)1) : ((byte)0))) != 0);
				case 23:
					return ((BattleReplacementMethods)(this)).ReadPassive((num3), (num2), (string)(array[3]));
				case 10:
					fP = _liveValue(address);
					num = ((!fP.HasValue) ? 8 : 48);
					break;
				case 9:
					{
						return BattleTextValueResult.Fail((BattleTextErrorCode)(6), (string)(ZString.Concat((string)("当前不支持该参数来源："), (string)(array[0]))));
					}
					IL_0646:
					num = 16;
					break;
					IL_063a:
					num = 30;
					break;
					IL_02b2:
					num = 40;
					break;
					IL_079f:
					num = 20;
					break;
					IL_0339:
					num = 41;
					break;
				}
			}
		}

		private unsafe BattleTextValueResult ReadPassive(int id, int level, string name)
		{
			int num = 1;
			CInsightCardLogicCurve cInsightCardLogicCurve = default;
			PassiveSkill passiveSkill = default;
			BattleTextValueResult result = default;
			object obj3 = default;
			Variable value = default;
			cfg.buff.BuffGraph buffGraph2 = default;
			Variable<int> variable2 = default;
			BParam current = default;
			Variable<FP> variable = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 6:
					cInsightCardLogicCurve = ((TBInsightCardLogicCurve)(((Tables)(CfgManager.tables)).TBInsightCardLogicCurve)).Get((((PassiveSkill)(passiveSkill)).Id), (string)(name));
					if (cInsightCardLogicCurve == null)
					{
						return result;
					}
					num = 0;
					break;
				case 8:
					if (_totalLogic.HasValue)
					{
						num = 6;
						break;
					}
					return result;
				case 2:
					result = BattleBParamArgs.ReadParameter((IReadOnlyList<BParam>)(obj3), (string)(name));
					num = (((BattleTextValueResult*)((nint)(&result)))->Success ? 8 : 10);
					break;
				case 0:
				{
					BlackboardSource extraArgs = new BlackboardSource();
					PassiveSkillInfo newSkill = new PassiveSkillInfo
					{
						sourceType = (EPSkillSourceType)(4)
					};
					PassiveSkill conf = passiveSkill;
					FP value2 = _totalLogic.Value;
					TraceRt.ViewEnter((373664250));
					BattleElementConf battleElementConf = new BattleElementConf(extraArgs, newSkill, conf, value2);
					TraceRt.ViewExit();
					if (((BlackboardSource)(battleElementConf.extraArgs)).variables.TryGetValue(name, out value))
					{
						num = 9;
						break;
					}
					return result;
				}
				case 7:
					obj4 = null;
					goto IL_0233;
				case 4:
					obj4 = ((cfg.buff.BuffGraph)(buffGraph2)).Args;
					goto IL_0233;
				case 10:
					return BattleTextValueResult.Fail((BattleTextErrorCode)((int)((BattleTextValueResult*)((nint)(&result)))->ErrorCode), (string)(ZString.Format((string)("PassiveSkill {0}/{1}：{2}"), (id), (level), (string)(((BattleTextValueResult*)((nint)(&result)))->Message))));
				case 3:
				{
					cfg.buff.BuffGraph buffGraph = ((PassiveSkill)(passiveSkill)).GraphId;
					if (buffGraph == null)
					{
						buffGraph2 = buffGraph;
						num = 7;
					}
					else
					{
						buffGraph2 = buffGraph;
						num = 4;
					}
					break;
				}
				case 5:
					return BattleReplacementMethods.MissingRecord((string)("PassiveSkill"), (string)(ZString.Format((string)("{0}/{1}"), (id), (level))));
				default:
					passiveSkill = ((IBattleTextData)(_data)).GetPassive((id), (level));
					num = ((passiveSkill == null) ? 5 : 3);
					break;
				case 9:
					{
						List<BParam>.Enumerator enumerator = ((cfg.buff.BuffGraph)(((PassiveSkill)(passiveSkill)).GraphId)).Args.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0413:
								num = 5;
								while (true)
								{
									object obj;
									switch (num)
									{
									case 4:
										variable2 = value as Variable<int>;
										if (variable2 != null)
										{
											num = 7;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										obj = null;
										goto IL_041f;
									case 5:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0269;
										}
										num = 2;
										continue;
									case 6:
									{
										((BattleReplacementMethods)(this)).RecordLogicGrowth((CInsightCardLogicCurve)(cInsightCardLogicCurve));
										FP fP = ((Variable<FP>)(variable)).value;
										FP fP2 = ((Variable<FP>)(variable)).value;
										return BattleTextValueResult.Ok((BattleTextValue.FromFixedPoint((fP), (string)(((FP*)((nint)(&fP2)))->AsDecimal().ToString("0.##########", CultureInfo.InvariantCulture)))));
									}
									case 7:
										((BattleReplacementMethods)(this)).RecordLogicGrowth((CInsightCardLogicCurve)(cInsightCardLogicCurve));
										return BattleTextValueResult.Ok((BattleTextValue.FromNumber((((Variable<int>)(variable2)).value), (string)(null))));
									case 3:
										variable = value as Variable<FP>;
										if (variable != null)
										{
											num = 6;
											continue;
										}
										goto IL_02b7;
									case 0:
										if (current is BFP)
										{
											num = 3;
											continue;
										}
										goto IL_02b7;
									case 8:
										if (current is BInt)
										{
											num = 4;
											continue;
										}
										break;
									case 9:
										if (!((string)obj2 != name))
										{
											num = 0;
											continue;
										}
										break;
									case 1:
										{
											obj = ((BParam)(current)).Name;
											goto IL_041f;
										}
										IL_041f:
										obj2 = obj;
										num = 9;
										continue;
										IL_02b7:
										num = 8;
										continue;
									}
									goto IL_0413;
									continue;
									end_IL_0269:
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
						return 0 switch
						{
							_ => BattleTextValueResult.Fail((BattleTextErrorCode)(7), (string)(ZString.Format((string)("PassiveSkill {0}/{1}：曲线覆盖与原参数类型不一致：{2}"), (id), (level), (string)(name)))), 
						};
					}
					IL_0233:
					obj3 = obj4;
					num = 2;
					break;
				}
			}
		}

		private void RecordLogicGrowth(CInsightCardLogicCurve curve)
		{
			int num = 2;
			BParam bParam = default;
			int num2 = default;
			BFP bFP = default;
			BParam bParam2 = default;
			int num3 = default;
			while (true)
			{
				bool flag;
				switch (num)
				{
				case 1:
					bParam = ((CInsightCardLogicCurve)(curve)).Values[0];
					num2 = 1;
					goto IL_01c8;
				case 10:
					flag = (((BFP)(bFP)).Value) != (((BFP)((BFP)bParam2)).Value);
					break;
				case 0:
					if (!((BattleReplacementMethods)(this)).ScalesWithLogic)
					{
						num = 8;
						continue;
					}
					return;
				case 4:
					((BattleReplacementMethods)(this)).ScalesWithLogic = (((byte)(1))) != 0;
					return;
				case 8:
					if (((CInsightCardLogicCurve)(curve)).Values.Count < 2)
					{
						return;
					}
					num = 1;
					continue;
				case 6:
					num = ((num3 == 0) ? 7 : 4);
					continue;
				default:
					if (((BattleReplacementMethods)(this)).TrackLogicGrowth)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					bParam2 = ((CInsightCardLogicCurve)(curve)).Values[num2];
					bFP = bParam as BFP;
					num = ((bFP == null) ? 9 : 10);
					continue;
				case 7:
					num2 += 1;
					goto IL_01c8;
				case 5:
					if (num2 >= ((CInsightCardLogicCurve)(curve)).Values.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 9:
					{
						flag = ((((BInt)((BInt)bParam)).Value == ((BInt)((BInt)bParam2)).Value) ? 1 : 0) == 0;
						break;
					}
					IL_01c8:
					num = 5;
					continue;
				}
				num3 = (flag ? 1 : 0);
				num = 6;
			}
		}

		private BattleTextValueResult ReadNumeric(int id, string type, bool name)
		{
			int num = 1;
			CNumericSkill cNumericSkill = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((BattleReplacementMethods)(this)).ReadNumGroup((IReadOnlyList<NumGroup>)(((CNumericSkill)(cNumericSkill)).Num), (string)(type), ((name ? ((byte)1) : ((byte)0))) != 0);
				case 0:
					return BattleReplacementMethods.MissingRecord((string)("NumericSkill"), (string)(id.ToString(CultureInfo.InvariantCulture)));
				}
				cNumericSkill = ((IBattleTextData)(_data)).GetNumeric((id));
				num = ((cNumericSkill != null) ? 2 : 0);
			}
		}

		private BattleTextValueResult ReadNumGroup(IReadOnlyList<NumGroup> groups, string typeName, bool nameOnly)
		{
			int num = 1;
			EChessNumericType result = default;
			NumGroup numGroup = default;
			NumGroup current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(1), (string)(ZString.Concat((string)("未知数值类型（使用精确枚举名，例如 Dodge、Block）："), (string)(typeName))));
				case 3:
					if (Enum.TryParse<EChessNumericType>(typeName, out result))
					{
						num = 4;
						continue;
					}
					goto IL_007c;
				default:
					if (Enum.IsDefined(typeof(EChessNumericType), typeName))
					{
						num = 3;
						continue;
					}
					goto IL_007c;
				case 4:
					numGroup = null;
					if (groups != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					{
						using (IEnumerator<NumGroup> enumerator = groups.GetEnumerator())
						{
							while (true)
							{
								IL_0137:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 3:
										return BattleTextValueResult.Fail((BattleTextErrorCode)(5), (string)(ZString.Concat((string)("同一数值类型存在多个配置项："), (string)(typeName))));
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00b8;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										if (((NumGroup)(current)).Type == result)
										{
											if (numGroup != null)
											{
												num = 3;
												continue;
											}
											numGroup = current;
										}
										break;
									}
									goto IL_0137;
									continue;
									end_IL_00b8:
									break;
								}
								break;
							}
						}
						break;
					}
					IL_007c:
					num = 2;
					continue;
				}
				break;
			}
			num = ((numGroup == null) ? 2 : 5);
			Numeric numeric = default;
			CChessNumericConf cChessNumericConf = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return BattleReplacementMethods.NumericValue((((NumGroup)(numGroup)).Value), (ENumericShowType)((int)((Numeric)(numeric)).ShowType), (ENumericPart)((int)((CChessNumericConf)(cChessNumericConf)).NumericPart));
				case 5:
					cChessNumericConf = ((IBattleTextData)(_data)).GetNumericType((EChessNumericType)((int)result));
					if (cChessNumericConf != null)
					{
						num = ((!nameOnly) ? 4 : 0);
					}
					else
					{
						num = 1;
					}
					break;
				case 6:
					return BattleReplacementMethods.MissingRecord((string)("数值显示规则"), (string)(((CChessNumericConf)(cChessNumericConf)).NumericId.ToString()));
				default:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(4), (string)(ZString.Concat((string)("未配置该数值类型："), (string)(typeName))));
				case 4:
					numeric = ((IBattleTextData)(_data)).GetNumericFormat((ENumericId)((int)((CChessNumericConf)(cChessNumericConf)).NumericId));
					num = ((numeric != null) ? 3 : 6);
					break;
				case 0:
					return BattleTextValueResult.Ok((BattleTextValue.FromText((string)(((CChessNumericConf)(cChessNumericConf)).Name))));
				case 1:
					return BattleReplacementMethods.MissingRecord((string)("数值类型"), (string)(typeName));
				}
			}
		}

		private unsafe static BattleTextValueResult NumericValue(FP value, ENumericShowType showType, ENumericPart part)
		{
			int num = 3;
			string text = default;
			decimal num9 = default;
			decimal num11 = default;
			decimal num10 = default;
			decimal num7 = default;
			bool flag2 = default;
			decimal num3 = default;
			int num13 = default;
			bool flag = default;
			FP fP = default;
			int num5 = default;
			while (true)
			{
				int num6;
				FP fP2;
				decimal num2;
				decimal num4;
				int num12;
				switch (num)
				{
				case 0:
					text = ((FP*)((nint)(&value)))->AsInt().ToString(CultureInfo.InvariantCulture);
					goto IL_006a;
				case 17:
					num6 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_032f;
				case 10:
				{
					num9 = num11 * num10;
					decimal num15 = num9;
					fP2 = FP.MaxValue;
					if (!(num15 > ((FP*)((nint)(&fP2)))->AsDecimal()))
					{
						num = 16;
						break;
					}
					goto IL_0119;
				}
				case 5:
					if (part != (ENumericPart)5)
					{
						num = 7;
						break;
					}
					goto IL_02f0;
				case 8:
					num2 = num7;
					num4 = new decimal(10000);
					goto IL_0383;
				case 18:
				{
					decimal num16 = num7;
					if (!flag2)
					{
						num3 = num16;
						num = 13;
					}
					else
					{
						num3 = num16;
						num = 6;
					}
					break;
				}
				case 4:
					value = (value) * ((FP)(ExprUtility.Add((-2060908889), (2060908989))));
					goto IL_02c2;
				case 12:
					num12 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_033d;
				case 15:
				{
					FP fP3 = (TSMath.Floor(((TSMath.Round(((value) * ((FP)(100))))) / ((FP)(10))))) / ((FP)(10));
					text = ZString.Concat((string)(((FP*)((nint)(&fP3)))->AsDecimal().ToString("F1", CultureInfo.InvariantCulture)), (string)("%"));
					goto IL_006a;
				}
				case 11:
				{
					flag2 = (byte)num13 != 0;
					decimal num14 = ((FP*)((nint)(&value)))->AsDecimal();
					if (!flag)
					{
						num7 = num14;
						num = 18;
					}
					else
					{
						num7 = num14;
						num = 8;
					}
					break;
				}
				case 2:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(ExprUtility.Add((-201418147), (201418157))), (string)("数值超出现有 FP 显示规则的运算范围。"));
				case 1:
					num12 = ((showType == (ENumericShowType)2) ? 1 : 0);
					goto IL_033d;
				default:
					fP = value;
					if (part != (ENumericPart)3)
					{
						num = 5;
						break;
					}
					goto IL_02f0;
				case 6:
					num2 = num3;
					num4 = new decimal(100);
					goto IL_0383;
				case 16:
				{
					decimal num8 = num9;
					fP2 = FP.MinValue;
					if (!(num8 < ((FP*)((nint)(&fP2)))->AsDecimal()))
					{
						if (flag2)
						{
							num = 4;
							break;
						}
						goto IL_02c2;
					}
					goto IL_0119;
				}
				case 7:
					num6 = ((showType == (ENumericShowType)(1)) ? 1 : 0);
					goto IL_032f;
				case 9:
					flag = (byte)num5 != 0;
					num = ((!flag) ? 1 : 12);
					break;
				case 13:
					num2 = num3;
					num4 = 1m;
					goto IL_0383;
				case 14:
					{
						return BattleTextValueResult.Ok((BattleTextValue.FromFixedPoint((fP), (string)(text))));
					}
					IL_032f:
					num5 = num6;
					num = 9;
					break;
					IL_0383:
					num10 = num4;
					num11 = num2;
					num = 10;
					break;
					IL_02f0:
					num = 17;
					break;
					IL_033d:
					num13 = num12;
					num = 11;
					break;
					IL_02c2:
					num = ((!flag) ? 0 : 15);
					break;
					IL_006a:
					num = 14;
					break;
					IL_0119:
					num = 2;
					break;
				}
			}
		}

		internal static bool IsSegment(string value)
		{
			int num = 5;
			char c = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (c != 40)
					{
						num = 13;
						break;
					}
					goto IL_010f;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					if (c != 123)
					{
						num = 2;
						break;
					}
					goto IL_010f;
				case 8:
					c = text[num2];
					if (!char.IsWhiteSpace(c))
					{
						num = 4;
						break;
					}
					goto IL_010f;
				case 0:
					num = ((num2 < text.Length) ? 8 : 9);
					break;
				case 11:
					num2 += 1;
					goto IL_00ce;
				case 2:
					if (c != 125)
					{
						num = 6;
						break;
					}
					goto IL_010f;
				case 4:
					if (c != 47)
					{
						num = 14;
						break;
					}
					goto IL_010f;
				case 6:
					if (c != 64)
					{
						num = 11;
						break;
					}
					goto IL_010f;
				default:
					num = (string.IsNullOrEmpty(value) ? 1 : 12);
					break;
				case 13:
					if (c != 41)
					{
						num = 7;
						break;
					}
					goto IL_010f;
				case 1:
					return (byte)(0) != 0;
				case 14:
					if (c != 124)
					{
						num = 3;
						break;
					}
					goto IL_010f;
				case 12:
					text = value;
					num2 = 0;
					goto IL_00ce;
				case 9:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00ce:
					num = 0;
					break;
					IL_010f:
					num = 10;
					break;
				}
			}
		}

		private static bool IsNumericPath(string[] parts, int typeIndex)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((parts.Length != typeIndex + 2) ? 1 : 3);
					break;
				case 3:
					return parts[typeIndex + (1)] == "name";
				default:
					num = ((parts.Length == typeIndex + ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 4);
					break;
				case 2:
					return (byte)(1) != 0;
				}
			}
		}

		private static bool TryId(string text, out int id)
		{
			return int.TryParse(text, (NumberStyles)(0), CultureInfo.InvariantCulture, out id);
		}

		private static BattleTextValueResult InvalidAddress()
		{
			return BattleTextValueResult.Fail((BattleTextErrorCode)(1), (string)("引用地址不完整或含有非法字段。"));
		}

		private static BattleTextValueResult MissingRecord(string table, string key)
		{
			return BattleTextValueResult.Fail((BattleTextErrorCode)(3), (string)(ZString.Format((string)("{0} 配置不存在：{1}"), (string)(table), (string)(key))));
		}
	}
}
