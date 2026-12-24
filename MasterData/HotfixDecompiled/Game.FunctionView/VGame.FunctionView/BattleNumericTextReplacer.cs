namespace VGame.FunctionView
{
	public static class BattleNumericTextReplacer
	{
		private const string Prefix = "@(args:";

		private const string EscapedPrefix = "@@(args:";

		public const int MaxTemplateLength = 32768;

		public const int MaxPlaceholderLength = 1024;

		public const int MaxPlaceholders = 256;

		public static BattleTextReplaceResult ReplacePlaceholders(string template, IBattleTextArgs args)
		{
			return BattleNumericTextReplacer.ReplacePlaceholders((string)(template), (IBattleTextArgs)(args), (IBattleTextArgs)(null));
		}

		public unsafe static BattleTextReplaceResult ReplacePlaceholders(string template, IBattleTextArgs args, IBattleTextArgs endArgs)
		{
			int num = 1;
			BattleTextReplaceError error = default;
			CompiledBattleText compiledBattleText = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return new BattleTextReplaceResult(null, error);
				case 2:
					return ((CompiledBattleText)(compiledBattleText)).ReplacePlaceholders((IBattleTextArgs)(args), (IBattleTextArgs)(endArgs));
				}
				num = (BattleNumericTextReplacer.TryCompile((string)(template), out *(CompiledBattleText*)((UIntPtr)(&compiledBattleText)), out *(BattleTextReplaceError*)((UIntPtr)(&error))) ? 2 : 0);
			}
		}

		public unsafe static bool TryCompile(string template, out CompiledBattleText compiled, out BattleTextReplaceError error)
		{
			int num = 4;
			int num2 = default;
			int num4 = default;
			string text5 = default;
			int num3 = default;
			List<BattleTextPart> list = default;
			StringBuilder stringBuilder2 = default;
			int num18 = default;
			string text4 = default;
			bool flag2 = default;
			int num21 = default;
			int num10 = default;
			bool flag = default;
			int num23 = default;
			int num22 = default;
			int num7 = default;
			bool flag3 = default;
			string text3 = default;
			ref BattleTextReplaceError reference2 = default;
			int num14 = default;
			object obj4 = default;
			int num16 = default;
			object obj = default;
			int num8 = default;
			int num9 = default;
			BattleNumericExpression expression = default;
			int num5 = default;
			ref BattleTextReplaceError reference3 = default;
			int code = default;
			object message = default;
			int position = default;
			int length = default;
			object obj2 = default;
			int num6 = default;
			while (true)
			{
				int num11;
				int num20;
				int length2;
				ref BattleTextReplaceError reference;
				int num13;
				object obj3;
				int num15;
				int num17;
				string text;
				int num12;
				string text2;
				switch (num)
				{
				case 47:
					if (template[num2] == 41)
					{
						num = 33;
						break;
					}
					goto IL_05d7;
				case 50:
					if (!BattleNumericTextReplacer.Matches((string)(template), (num4), (string)("@(args:")))
					{
						num = 58;
						break;
					}
					goto IL_08a8;
				case 18:
					num = (BattleTextValueFormatter.IsFormat((string)(text5)) ? 43 : 52);
					break;
				case 1:
					error = new BattleTextReplaceError((BattleTextErrorCode)(0), "占位符未闭合或超出长度／括号深度限制。", num3, ExprUtility.Subtract((num2), (num3)));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 46:
					list = new List<BattleTextPart>();
					stringBuilder2 = new StringBuilder();
					num18 = ExprUtility.Multiply((-1691519837), (0));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0226;
				case 29:
					stringBuilder2.Append(template, ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525)))), num2 - num3);
					goto IL_0226;
				case 55:
				{
					string text6 = text4;
					char[] array = new char[5];
					EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.45EFBC857CB7786571FDCABD8B2701185895490D7614FEDC5CA38E2DB492DB18), 10, 110, -1256214123);
					if (text6.IndexOfAny(array) >= 0)
					{
						goto IL_039c;
					}
					goto IL_079c;
				}
				case 13:
				{
					num3 = num4;
					int num26 = num4;
					if (!flag2)
					{
						num21 = num26;
						num = 2;
					}
					else
					{
						num21 = num26;
						num = 25;
					}
					break;
				}
				case 39:
					num = ((num10 < template.Length) ? 35 : 20);
					break;
				case 14:
					flag = (byte)num23 != 0;
					num22 = 1;
					num2 = num7;
					flag3 = (byte)(0) != 0;
					goto IL_0549;
				case 38:
					num11 = BattleNumericTextReplacer.ExpressionFormatSeparator((string)(text3));
					goto IL_0b03;
				case 2:
					num20 = num21;
					length2 = "@(args:".Length;
					goto IL_0ae5;
				case 25:
					num20 = num21;
					length2 = "@@(args:".Length;
					goto IL_0ae5;
				case 58:
				{
					StringBuilder stringBuilder = stringBuilder2;
					int num19 = num4;
					num4 = ExprUtility.Add((num19), (1));
					stringBuilder.Append(template[num19]);
					goto IL_0226;
				}
				case 9:
					reference = ref reference2;
					num13 = num14;
					obj3 = obj4;
					num15 = num16;
					num17 = template.Length;
					goto IL_0ab3;
				case 52:
					error = new BattleTextReplaceError((BattleTextErrorCode)9, ZString.Concat((string)("不支持的显示格式："), (string)(text5)), num3, num4 - num3, text4);
					return (byte)(0) != 0;
				case 12:
					text5 = (string)obj;
					if (!flag)
					{
						num = 41;
						break;
					}
					goto IL_079c;
				case 51:
					num11 = text3.IndexOf((char)ExprUtility.Multiply((1524651679), (868063748)));
					goto IL_0b03;
				case 21:
					num7 = num8 + num9;
					num10 = num7;
					goto IL_08d8;
				case 0:
					list.Add(new BattleTextPart(text4, text5, num3, num4 - num3, expression));
					goto IL_0226;
				case 57:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0549;
				case 28:
					error = new BattleTextReplaceError((BattleTextErrorCode)(0), "占位符数量超出限制。", num3, num4 - num3);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 44:
					text = text3.Substring(num5 + (1)).Trim();
					goto IL_0b1f;
				case 53:
					if (num2 - num3 < (1024) && num22 == 0)
					{
						num = 37;
						break;
					}
					goto IL_08c0;
				case 31:
					list.Add(new BattleTextPart(stringBuilder2.ToString()));
					stringBuilder2.Clear();
					goto IL_0954;
				case 10:
					if (num10 < template.Length)
					{
						num = 42;
						break;
					}
					goto IL_08e4;
				case 23:
					if (template[num2] == 40)
					{
						num = 11;
						break;
					}
					goto IL_0960;
				case 36:
					if (stringBuilder2.Length > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 31;
						break;
					}
					goto IL_0954;
				case 8:
					text3 = template.Substring(num10, num2 - num10).TrimEnd();
					num = ((!flag) ? 51 : 38);
					break;
				case 19:
					num = ((num4 >= template.Length) ? 32 : 59);
					break;
				case 56:
					list.Add(new BattleTextPart(stringBuilder2.ToString()));
					goto IL_0555;
				case 41:
					if (text4.Length != 0)
					{
						num = 55;
						break;
					}
					goto IL_039c;
				case 17:
				{
					int num24 = 0;
					int num25 = 0;
					if (template == null)
					{
						num16 = num25;
						obj4 = "模板为空或超出长度限制。";
						num14 = num24;
						reference2 = ref error;
						num = 7;
					}
					else
					{
						num16 = num25;
						obj4 = "模板为空或超出长度限制。";
						num14 = num24;
						reference2 = ref error;
						num = 9;
					}
					break;
				}
				case 26:
					return (byte)(0) != 0;
				case 11:
					if ((num22 += 1) > 16)
					{
						goto IL_0616;
					}
					goto IL_0960;
				case 40:
					flag3 = (flag3 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					goto IL_03c7;
				default:
					compiled = null;
					error = null;
					if (template != null)
					{
						num = 15;
						break;
					}
					goto IL_0301;
				case 43:
					expression = null;
					if (flag)
					{
						num = 30;
						break;
					}
					goto IL_096c;
				case 16:
					reference3 = new BattleTextReplaceError((BattleTextErrorCode)code, (string)message, position, length);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 35:
					num12 = ((template[num10] == (61)) ? 1 : 0);
					goto IL_0af5;
				case 30:
					if (!BattleNumericExpression.TryCompile((string)(text4.Substring(1)), (ExprUtility.Add((num10), (1))), out *(BattleNumericExpression*)((UIntPtr)(&expression)), out error))
					{
						num = 26;
						break;
					}
					goto IL_096c;
				case 32:
					if (stringBuilder2.Length > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 56;
						break;
					}
					goto IL_0555;
				case 22:
					if (template[num2] == 34)
					{
						num = 40;
						break;
					}
					goto IL_03c7;
				case 27:
					if (num2 < template.Length)
					{
						num = 6;
						break;
					}
					goto IL_0616;
				case 33:
					if ((num22 = ExprUtility.Subtract((num22), (1))) != 0)
					{
						goto IL_05d7;
					}
					goto IL_0616;
				case 7:
					reference = ref reference2;
					num13 = num14;
					obj3 = obj4;
					num15 = num16;
					num17 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0ab3;
				case 48:
					error = new BattleTextReplaceError((BattleTextErrorCode)(1), "占位符需要非空引用地址，不允许嵌套占位符。", num3, num4 - num3, text4);
					return (byte)(0) != 0;
				case 5:
					num = (((num18 = ExprUtility.Add((num18), (ExprUtility.Xor((-2097817526), (-2097817525))))) <= ExprUtility.Multiply((-1546547293), (589040384))) ? 8 : 28);
					break;
				case 45:
					num10 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_08d8;
				case 37:
					num4 = ExprUtility.Add((num2), (1));
					num = (flag2 ? 29 : 5);
					break;
				case 54:
					text2 = text3.Substring(0, num5);
					goto IL_0b11;
				case 20:
					num12 = 0;
					goto IL_0af5;
				case 34:
					if (num2 < template.Length)
					{
						num = 53;
						break;
					}
					goto IL_08c0;
				case 3:
					text4 = ((string)obj2).Trim();
					if (num5 < 0)
					{
						text = "auto";
						goto IL_0b1f;
					}
					num = 44;
					break;
				case 42:
					if (char.IsWhiteSpace(template[num10]))
					{
						num = 45;
						break;
					}
					goto IL_08e4;
				case 59:
					flag2 = BattleNumericTextReplacer.Matches((string)(template), (num4), (string)("@@(args:"));
					if (!flag2)
					{
						num = 50;
						break;
					}
					goto IL_08a8;
				case 24:
					num5 = num6;
					if (num5 < ExprUtility.Multiply((-1691519837), (0)))
					{
						text2 = text3;
						goto IL_0b11;
					}
					num = 54;
					break;
				case 15:
					if (template.Length <= ExprUtility.Add((-1445333853), (1445366621)))
					{
						num = 46;
						break;
					}
					goto IL_0301;
				case 6:
					if (num2 - num3 < ExprUtility.Xor((-188772189), (-188771165)))
					{
						if (flag)
						{
							num = 22;
							break;
						}
						goto IL_03c7;
					}
					goto IL_0616;
				case 49:
					{
						compiled = new CompiledBattleText(list.ToArray());
						return (byte)(1) != 0;
					}
					IL_0b1f:
					obj = text;
					num = 12;
					break;
					IL_08d8:
					num = 10;
					break;
					IL_0b11:
					obj2 = text2;
					num = 3;
					break;
					IL_0ab3:
					length = num17;
					position = num15;
					message = obj3;
					code = num13;
					reference3 = ref reference;
					num = 16;
					break;
					IL_0ae5:
					num9 = length2;
					num8 = num20;
					num = 21;
					break;
					IL_0b03:
					num6 = num11;
					num = 24;
					break;
					IL_0af5:
					num23 = num12;
					num = 14;
					break;
					IL_096c:
					num = 36;
					break;
					IL_0549:
					num = 27;
					break;
					IL_0301:
					num = 17;
					break;
					IL_03c7:
					if (!flag3)
					{
						num = 23;
						break;
					}
					goto IL_05d7;
					IL_0616:
					num = 34;
					break;
					IL_08a8:
					num = 13;
					break;
					IL_0555:
					num = 49;
					break;
					IL_05d7:
					num = 57;
					break;
					IL_039c:
					num = 48;
					break;
					IL_079c:
					num = 18;
					break;
					IL_0960:
					num = 47;
					break;
					IL_08e4:
					num = 39;
					break;
					IL_0954:
					num = 0;
					break;
					IL_0226:
					num = 19;
					break;
					IL_08c0:
					num = 1;
					break;
				}
			}
		}

		private static bool Matches(string text, int offset, string value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return string.CompareOrdinal(text, offset, value, 0, value.Length) == 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((offset + value.Length > text.Length) ? 0 : 2);
			}
		}

		private static int ExpressionFormatSeparator(string body)
		{
			int num = 4;
			char c = default;
			int num3 = default;
			bool flag = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((c != 41) ? 8 : 1);
					break;
				case 6:
					num3 += 1;
					goto IL_00cc;
				case 1:
					num3 -= 1;
					goto IL_00cc;
				case 5:
					num = ((c == 40) ? 6 : 9);
					break;
				case 3:
					flag = (flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					goto IL_015a;
				case 0:
					num2 += 1;
					goto IL_00c0;
				default:
					flag = (byte)(0) != 0;
					num3 = 0;
					num2 = 0;
					goto IL_00c0;
				case 8:
					if (c == ExprUtility.Multiply((1524651679), (868063748)) && num3 == 0)
					{
						return num2;
					}
					goto IL_00cc;
				case 2:
					c = body[num2];
					if (c == 34)
					{
						num = 3;
						break;
					}
					goto IL_015a;
				case 7:
					{
						if (num2 < body.Length)
						{
							num = 2;
							break;
						}
						return -1;
					}
					IL_00cc:
					num = 0;
					break;
					IL_00c0:
					num = 7;
					break;
					IL_015a:
					if (!flag)
					{
						num = 5;
						break;
					}
					goto IL_00cc;
				}
			}
		}
	}
}
