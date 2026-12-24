namespace VGame.FunctionView
{
	public sealed class BattleBParamArgs : IBattleTextArgs
	{
		private readonly Func<IReadOnlyList<BParam>> _getParameters;

		public BattleBParamArgs(Func<IReadOnlyList<BParam>> getParameters)
		{
			int num = 0;
			BattleBParamArgs battleBParamArgs = default;
			Func<IReadOnlyList<BParam>> getParameters2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					throw new System.ArgumentNullException("getParameters");
				case 1:
					battleBParamArgs._getParameters = getParameters2;
					return;
				}
				base..ctor();
				if (getParameters == null)
				{
					getParameters2 = getParameters;
					battleBParamArgs = this;
					num = 2;
				}
				else
				{
					getParameters2 = getParameters;
					battleBParamArgs = this;
					num = 1;
				}
			}
		}

		public BattleTextValueResult Read(string address)
		{
			return BattleBParamArgs.ReadParameter((IReadOnlyList<BParam>)(_getParameters()), (string)(address));
		}

		internal unsafe static BattleTextValueResult ReadParameter(IReadOnlyList<BParam> parameters, string name)
		{
			int num = 2;
			BParam current = default;
			BBool bBool = default;
			BSkillID bSkillID = default;
			object obj = default;
			BSingle bSingle = default;
			BString bString = default;
			BFP bFP = default;
			BInt bInt = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(1), (string)("参数引用必须是完整、区分大小写的参数名。"));
				default:
					if (BattleReplacementMethods.IsSegment((string)(name)))
					{
						num = ((parameters != null) ? 1 : 0);
					}
					else
					{
						num = 3;
					}
					break;
				case 0:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(2), (string)("未绑定当前参数集合。"));
				case 1:
				{
					BParam bParam = null;
					using (IEnumerator<BParam> enumerator = parameters.GetEnumerator())
					{
						while (true)
						{
							IL_00f5:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (string.Equals(((BParam)(current)).Name, name, (StringComparison)(4)))
									{
										if (bParam != null)
										{
											num = 2;
											continue;
										}
										bParam = current;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_009a;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									return BattleTextValueResult.Fail((BattleTextErrorCode)(5), (string)(ZString.Concat((string)("参数名重复："), (string)(name))));
								}
								goto IL_00f5;
								continue;
								end_IL_009a:
								break;
							}
							break;
						}
					}
					if (bParam == null)
					{
						return 0 switch
						{
							_ => BattleTextValueResult.Fail((BattleTextErrorCode)(4), (string)(ZString.Concat((string)("参数不存在："), (string)(name)))), 
						};
					}
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 4:
								bBool = bParam as BBool;
								num = ((bBool == null) ? 10 : 14);
								break;
							case 9:
								return BattleTextValueResult.Ok((BattleTextValue.FromNumber((((BSkillID)(bSkillID)).Value), (string)(null))));
							case 6:
								return BattleTextValueResult.Fail((BattleTextErrorCode)(7), (string)(ZString.Concat((string)("参数不是有限数值："), (string)(name))));
							case 3:
								bSkillID = bParam as BSkillID;
								num = ((bSkillID != null) ? 9 : 1);
								break;
							case 14:
								obj = (((BBool)(bBool)).Value ? "true" : "false");
								num = 5;
								break;
							case 13:
								return BattleTextValueResult.Ok((BattleTextValue.FromSingle((((BSingle)(bSingle)).Value))));
							case 11:
								return BattleTextValueResult.Ok((BattleTextValue.FromText((string)(((BString)(bString)).Value))));
							case 5:
								return BattleTextValueResult.Ok((BattleTextValue.FromText((string)(obj))));
							case 2:
								if (!float.IsNaN(((BSingle)(bSingle)).Value))
								{
									num = 16;
									break;
								}
								goto IL_0286;
							case 1:
								bFP = bParam as BFP;
								num = ((bFP == null) ? 8 : 7);
								break;
							case 12:
								bString = bParam as BString;
								num = ((bString == null) ? 4 : 11);
								break;
							case 7:
							{
								FP fP = ((BFP)(bFP)).Value;
								decimal num2 = ((FP*)((nint)(&fP)))->AsDecimal();
								return BattleTextValueResult.Ok((BattleTextValue.FromFixedPoint((((BFP)(bFP)).Value), (string)(num2.ToString("0.##########", CultureInfo.InvariantCulture)))));
							}
							default:
								bInt = bParam as BInt;
								num = ((bInt == null) ? 3 : 15);
								break;
							case 16:
								if (!float.IsInfinity(((BSingle)(bSingle)).Value))
								{
									num = 13;
									break;
								}
								goto IL_0286;
							case 8:
								bSingle = bParam as BSingle;
								num = ((bSingle == null) ? 12 : 2);
								break;
							case 15:
								return BattleTextValueResult.Ok((BattleTextValue.FromNumber((((BInt)(bInt)).Value), (string)(null))));
							case 10:
								{
									return BattleTextValueResult.Fail((BattleTextErrorCode)(7), (string)(ZString.Concat((string)("不支持作为标量显示的参数类型："), (string)(bParam.GetType().Name))));
								}
								IL_0286:
								num = 6;
								break;
							}
						}
					}
					catch (OverflowException)
					{
						return 0 switch
						{
							_ => BattleTextValueResult.Fail((BattleTextErrorCode)(ExprUtility.Add((-201418147), (201418157))), (string)(ZString.Concat((string)("参数超出描述数值表示范围："), (string)(name)))), 
						};
					}
				}
				}
			}
		}
	}
}
