namespace VGame.FunctionView
{
	internal static class BattleTextValueFormatter
	{
		internal static bool IsFormat(string format)
		{
						goto __obf_state_383_default;
			__obf_state_383_5:
				if (!(format == "percent0"))
				{
					goto __obf_state_383_1;
				}
				goto IL_0054;
			__obf_state_383_6:
				return format == "percent2";
			__obf_state_383_1:
				if (!(format == "percent1"))
				{
					goto __obf_state_383_6;
				}
				goto IL_0054;
			__obf_state_383_8:
				if (!(format == "signedInt"))
				{
					goto __obf_state_383_4;
				}
				goto IL_0054;
			__obf_state_383_3:
				if (!(format == "fixed2"))
				{
					goto __obf_state_383_5;
				}
				goto IL_0054;
			__obf_state_383_4:
				if (!(format == "fixed1"))
				{
					goto __obf_state_383_3;
				}
				goto IL_0054;
			__obf_state_383_2:
				if (!(format == "int"))
				{
					goto __obf_state_383_8;
				}
				goto IL_0054;
			__obf_state_383_default:
				if (!(format == "auto"))
				{
					goto __obf_state_383_2;
				}
				goto IL_0054;
			__obf_state_383_0:
				{
					return (byte)(1) != 0;
				}
			IL_0054:
				goto __obf_state_383_0;


		}

		internal unsafe static BattleTextValueResult Format(BattleTextValue value, string format)
		{
			int num = 3;
			object obj = default;
			int num28 = default;
			ref decimal reference6 = default;
			int num16 = default;
			int num7 = default;
			decimal num8 = default;
			decimal num9 = default;
			int num4 = default;
			int num10 = default;
			int num30 = default;
			int num20 = default;
			ref decimal reference2 = default;
			int num3 = default;
			int num11 = default;
			string text = default;
			ref decimal reference4 = default;
			object obj2 = default;
			int num18 = default;
			int num5 = default;
			ref decimal reference3 = default;
			int num23 = default;
			int num14 = default;
			int num15 = default;
			while (true)
			{
				string text3;
				switch (num)
				{
				case 4:
					return BattleTextValueResult.Ok((BattleTextValue.FromText((string)(obj))));
				case 8:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(7), (string)("该参数不是数值，不能应用数字格式。"));
				case 6:
					num = ((((BattleTextValue*)((nint)(&value)))->Kind != (BattleTextValueKind)(1)) ? 8 : 0);
					break;
				case 2:
					if (format == "auto")
					{
						num = 1;
						break;
					}
					goto IL_0063;
				case 5:
					text3 = ((BattleTextValue*)((nint)(&value)))->Number.ToString("G29", CultureInfo.InvariantCulture);
					goto IL_0153;
				case 7:
					text3 = ((BattleTextValue*)((nint)(&value)))->AutoText;
					if (text3 == null)
					{
						obj = text3;
						num = 5;
						break;
					}
					goto IL_0153;
				case 0:
					if (format == "auto")
					{
						num = 7;
						break;
					}
					try
					{
						num = 18;
						while (true)
						{
							int num12;
							ref decimal reference5;
							string text2;
							int num26;
							decimal num27;
							int num6;
							int num25;
							int num17;
							int num22;
							int num19;
							int num21;
							int num29;
							switch (num)
							{
							case 17:
								num12 = num28;
								reference5 = ref reference6;
								text2 = "F2";
								goto IL_05a1;
							case 5:
								num26 = num16;
								num27 = ((BattleTextValue*)((nint)(&value)))->Number * new decimal(ExprUtility.Add((-2060908889), (2060908989)));
								goto IL_0515;
							case 6:
								num6 = num7;
								num8 = num9;
								num8 = decimal.Round(num8, num4, (MidpointRounding)ExprUtility.Xor((-2097817526), (-2097817525)));
								if (num8 == 0m)
								{
									num10 = num6;
									num = 1;
									break;
								}
								goto IL_0533;
							case 27:
								num25 = num30;
								if (!(format == "fixed1"))
								{
									num20 = num25;
									num = 23;
									break;
								}
								goto IL_04db;
							case 10:
							{
								int num24 = num10;
								if (!(format == "percent1"))
								{
									reference2 = ref num8;
									num3 = num24;
									num = 14;
								}
								else
								{
									reference2 = ref num8;
									num3 = num24;
									num = 20;
								}
								break;
							}
							case 3:
								num17 = num11;
								text = reference4.ToString((string)obj2, CultureInfo.InvariantCulture);
								if (format == "signedInt")
								{
									num18 = num17;
									num = 25;
									break;
								}
								goto IL_05cf;
							case 11:
							{
								int num31 = num5;
								ref decimal reference7 = ref reference3;
								if (num4 != 2)
								{
									reference6 = ref reference7;
									num28 = num31;
									num = 19;
								}
								else
								{
									reference6 = ref reference7;
									num28 = num31;
									num = 17;
								}
								break;
							}
							case 13:
								num26 = num16;
								num27 = ((BattleTextValue*)((nint)(&value)))->Number;
								goto IL_0515;
							case 8:
								num12 = num5;
								reference5 = ref reference3;
								text2 = "F1";
								goto IL_05a1;
							case 15:
								if (!(format == "percent1"))
								{
									num = 4;
									break;
								}
								goto IL_0345;
							case 28:
								num22 = num23;
								if (!(format == "percent2"))
								{
									num23 = num22;
									num = 0;
									break;
								}
								goto IL_04cd;
							case 0:
								num19 = num23;
								num21 = 0;
								goto IL_04e9;
							case 7:
								if (num18 != 0)
								{
									num = 21;
									break;
								}
								goto IL_0351;
							case 9:
								num19 = num23;
								num21 = 2;
								goto IL_04e9;
							default:
								if (!(format == "percent0"))
								{
									num = 15;
									break;
								}
								goto IL_0345;
							case 4:
								num29 = ((format == "percent2") ? 1 : 0);
								goto IL_0487;
							case 12:
								num29 = 1;
								goto IL_0487;
							case 21:
								text = ZString.Concat((string)(text), (string)("%"));
								goto IL_0351;
							case 19:
								num12 = num28;
								reference5 = ref reference6;
								text2 = "F0";
								goto IL_05a1;
							case 23:
								num25 = num20;
								if (!(format == "percent1"))
								{
									num20 = num25;
									num = 22;
									break;
								}
								goto IL_04db;
							case 20:
								num12 = num3;
								reference5 = ref reference2;
								text2 = "0.#";
								goto IL_05a1;
							case 25:
								num17 = num18;
								if (num8 > 0m)
								{
									num18 = num17;
									num = 2;
									break;
								}
								goto IL_05cf;
							case 22:
								num22 = num20;
								if (!(format == "fixed2"))
								{
									num23 = num22;
									num = 28;
									break;
								}
								goto IL_04cd;
							case 1:
								num6 = num10;
								num8 = 0m;
								goto IL_0533;
							case 16:
								num19 = num20;
								num21 = 1;
								goto IL_04e9;
							case 2:
								num17 = num18;
								text = ZString.Concat((string)("+"), (string)(text));
								goto IL_05cf;
							case 24:
							{
								int num13 = num14;
								num4 = num15;
								if (num13 == 0)
								{
									num16 = num13;
									num = 13;
								}
								else
								{
									num16 = num13;
									num = 5;
								}
								break;
							}
							case 14:
							{
								int num2 = num3;
								ref decimal reference = ref reference2;
								if (num4 != (1))
								{
									reference3 = ref reference;
									num5 = num2;
									num = 11;
								}
								else
								{
									reference3 = ref reference;
									num5 = num2;
									num = 8;
								}
								break;
							}
							case 26:
								{
									return BattleTextValueResult.Ok((BattleTextValue.FromText((string)(text))));
								}
								IL_05a1:
								obj2 = text2;
								reference4 = ref reference5;
								num11 = num12;
								num = 3;
								break;
								IL_0533:
								num10 = num6;
								num = 10;
								break;
								IL_05cf:
								num18 = num17;
								num = 7;
								break;
								IL_0487:
								num30 = num29;
								num = 27;
								break;
								IL_0515:
								num9 = num27;
								num7 = num26;
								num = 6;
								break;
								IL_0351:
								num = 26;
								break;
								IL_04e9:
								num15 = num21;
								num14 = num19;
								num = 24;
								break;
								IL_04cd:
								num23 = num22;
								num = 9;
								break;
								IL_04db:
								num20 = num25;
								num = 16;
								break;
								IL_0345:
								num = 12;
								break;
							}
						}
					}
					catch (OverflowException)
					{
						return 0 switch
						{
							_ => BattleTextValueResult.Fail((BattleTextErrorCode)(10), (string)("显示格式转换发生数值溢出。")), 
						};
					}
				default:
					if (((BattleTextValue*)((nint)(&value)))->Kind == (BattleTextValueKind)2)
					{
						num = 2;
						break;
					}
					goto IL_0063;
				case 1:
					{
						return BattleTextValueResult.Ok((value));
					}
					IL_0063:
					num = 6;
					break;
					IL_0153:
					obj = text3;
					num = 4;
					break;
				}
			}
		}
	}
}
