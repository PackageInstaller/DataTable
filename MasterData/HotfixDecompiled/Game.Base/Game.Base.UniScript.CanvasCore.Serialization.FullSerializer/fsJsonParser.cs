namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public class fsJsonParser
	{
		private int _start;

		private string _input;

		private readonly StringBuilder _cachedStringBuilder = new StringBuilder(ExprUtility.Multiply((-1546547293), (589040384)));

		private fsResult MakeFailure(string message)
		{
			int num = Math.Max(0, ExprUtility.Subtract((_start), (20)));
			int length = Math.Min(50, ExprUtility.Subtract((_input.Length), (num)));
			return fsResult.Fail((string)(ZString.Concat((string)("Error while parsing: "), (string)(message), (string)("; context = <"), (string)(_input.Substring(num, length)), (string)(">"))));
		}

		private bool TryMoveNext()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_start >= _input.Length) ? 0 : 2);
					break;
				case 2:
					_start += 1;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		private bool HasValue()
		{
			return ((fsJsonParser)(this)).HasValue((0));
		}

		private bool HasValue(int offset)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return _start + offset < _input.Length;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((_start + offset < 0) ? 1 : 2);
			}
		}

		private char Character()
		{
			return ((fsJsonParser)(this)).Character((ExprUtility.Multiply((-1691519837), (0))));
		}

		private char Character(int offset)
		{
			return _input[_start + offset];
		}

		private void SkipSpace()
		{
			char c2 = default;
			char c = default;
			while (true)
			{
				int num = 18;
				while (true)
				{
					switch (num)
					{
					case 10:
						if (((fsJsonParser)(this)).HasValue((ExprUtility.Xor((-2097817526), (-2097817525)))))
						{
							num = 7;
							continue;
						}
						goto IL_025e;
					case 8:
						if (c2 != ExprUtility.Add((-201418147), (201418157)))
						{
							num = 16;
							continue;
						}
						break;
					case 4:
						if (((fsJsonParser)(this)).Character() == ExprUtility.Add((-890109571), (890109613)))
						{
							num = 10;
							continue;
						}
						goto IL_025e;
					case 18:
						if (!((fsJsonParser)(this)).HasValue())
						{
							return;
						}
						num = 6;
						continue;
					case 7:
						if (((fsJsonParser)(this)).Character((ExprUtility.Xor((-2097817526), (-2097817525)))) == 47)
						{
							num = 2;
							continue;
						}
						goto IL_025e;
					case 14:
						if (!((fsJsonParser)(this)).HasValue())
						{
							break;
						}
						num = 4;
						continue;
					case 9:
						if (((fsJsonParser)(this)).HasValue())
						{
							num = 11;
							continue;
						}
						break;
					case 15:
						((fsJsonParser)(this)).TryMoveNext();
						goto IL_01e0;
					case 11:
						c2 = ((fsJsonParser)(this)).Character();
						if (c2 != 13)
						{
							num = 8;
							continue;
						}
						break;
					case 13:
						((fsJsonParser)(this)).TryMoveNext();
						break;
					default:
						c2 = ((fsJsonParser)(this)).Character();
						num = (char.IsWhiteSpace(c2) ? 13 : 5);
						continue;
					case 0:
						if (c == ExprUtility.Add((-890109571), (890109613)))
						{
							num = 1;
							continue;
						}
						return;
					case 2:
						((fsJsonParser)(this)).TryMoveNext();
						((fsJsonParser)(this)).TryMoveNext();
						break;
					case 16:
						((fsJsonParser)(this)).TryMoveNext();
						goto IL_015e;
					case 5:
						if (c2 == 47)
						{
							num = 12;
							continue;
						}
						return;
					case 17:
						c = ((fsJsonParser)(this)).Character((1));
						num = ((c != 47) ? 0 : 3);
						continue;
					case 12:
						if (((fsJsonParser)(this)).HasValue((1)))
						{
							num = 17;
							continue;
						}
						return;
					case 3:
						((fsJsonParser)(this)).TryMoveNext();
						((fsJsonParser)(this)).TryMoveNext();
						goto IL_015e;
					case 1:
						{
							((fsJsonParser)(this)).TryMoveNext();
							((fsJsonParser)(this)).TryMoveNext();
							goto IL_01e0;
						}
						IL_015e:
						num = 9;
						continue;
						IL_025e:
						num = 15;
						continue;
						IL_01e0:
						num = 14;
						continue;
					}
					break;
				}
			}
		}

		private bool IsHex(char c)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (c >= ExprUtility.Multiply((-808052565), (1334960931)))
					{
						num = 0;
						break;
					}
					goto IL_009e;
				case 7:
					num = ((c >= 65) ? 4 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					if (c > 102)
					{
						goto IL_009e;
					}
					goto IL_00be;
				case 6:
					if (c > 57)
					{
						goto IL_0062;
					}
					goto IL_00be;
				default:
					if (c >= (2107430259 ^ 0x7D9CD543))
					{
						num = 6;
						break;
					}
					goto IL_0062;
				case 4:
					return ((c > ExprUtility.Add((2093228793), (-2093228723))) ? 1 : 0) == 0;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_009e:
					num = 7;
					break;
					IL_0062:
					num = 5;
					break;
					IL_00be:
					num = 2;
					break;
				}
			}
		}

		private uint ParseSingleChar(char c1, uint multipliyer)
		{
			int num = 3;
			uint result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (c1 <= 70)
					{
						num = 5;
						continue;
					}
					goto IL_00b6;
				case 6:
					if (c1 <= 102)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (c1 <= 57)
					{
						num = 0;
						continue;
					}
					goto IL_00ab;
				case 8:
					if (c1 >= 65)
					{
						num = 1;
						continue;
					}
					goto IL_00b6;
				case 7:
					if (c1 >= 97)
					{
						num = 6;
						continue;
					}
					break;
				default:
					result = (uint)(0);
					if (c1 >= (2107430259 ^ 0x7D9CD543))
					{
						num = 2;
						continue;
					}
					goto IL_00ab;
				case 0:
					result = (uint)ExprUtility.Subtract((c1), (ExprUtility.Xor((2107430259), (2107430211)))) * multipliyer;
					break;
				case 5:
					result = (uint)ExprUtility.Add((c1 - (65)), (10)) * multipliyer;
					break;
				case 4:
					{
						result = (uint)ExprUtility.Add((c1 - ExprUtility.Multiply((-808052565), (1334960931))), (10)) * multipliyer;
						break;
					}
					IL_00ab:
					num = 8;
					continue;
					IL_00b6:
					num = 7;
					continue;
				}
				break;
			}
			return result;
		}

		private uint ParseUnicode(char c1, char c2, char c3, char c4)
		{
			uint num = ((fsJsonParser)(this)).ParseSingleChar((char)((c1)), ((uint)4096));
			uint num2 = ((fsJsonParser)(this)).ParseSingleChar((char)((c2)), ((uint)(256)));
			uint num3 = ((fsJsonParser)(this)).ParseSingleChar((char)((c3)), ((uint)16));
			uint num4 = ((fsJsonParser)(this)).ParseSingleChar((char)((c4)), ((uint)(1)));
			return num + num2 + num3 + num4;
		}

		private fsResult TryUnescapeChar(out char escaped)
		{
			int num = 13;
			char c = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					num = ((c == 97) ? 11 : 25);
					break;
				case 12:
				{
					uint num2 = ((fsJsonParser)(this)).ParseUnicode((char)((((fsJsonParser)(this)).Character((ExprUtility.Multiply((-1691519837), (0)))))), (char)((((fsJsonParser)(this)).Character((1)))), (char)((((fsJsonParser)(this)).Character((2)))), (char)((((fsJsonParser)(this)).Character((3)))));
					((fsJsonParser)(this)).TryMoveNext();
					((fsJsonParser)(this)).TryMoveNext();
					((fsJsonParser)(this)).TryMoveNext();
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)num2;
					return fsResult.Success;
				}
				case 4:
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)9;
					return fsResult.Success;
				case 29:
					num = ((c == 110) ? 20 : 23);
					break;
				case 17:
					num = (((uint)c <= (uint)98) ? 21 : 8);
					break;
				case 3:
					num = ((c == ExprUtility.Xor((2107430259), (2107430211))) ? 16 : 1);
					break;
				case 15:
					num = ((c != 34) ? 5 : 22);
					break;
				case 11:
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)7;
					return fsResult.Success;
				case 26:
					if (((fsJsonParser)(this)).IsHex((char)((((fsJsonParser)(this)).Character((3))))))
					{
						num = 12;
						break;
					}
					goto IL_049c;
				case 16:
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)ExprUtility.Multiply((-1691519837), (0));
					return fsResult.Success;
				case 30:
					num = (((uint)c > (uint)47) ? 3 : 15);
					break;
				case 14:
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)13;
					return fsResult.Success;
				case 0:
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)ExprUtility.Multiply((1139550335), (1714057636));
					return fsResult.Success;
				case 7:
					if (((fsJsonParser)(this)).IsHex((char)((((fsJsonParser)(this)).Character((1))))))
					{
						num = 24;
						break;
					}
					goto IL_049c;
				case 27:
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)ExprUtility.Xor((-2121671537), (-2121671549));
					return fsResult.Success;
				case 22:
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)34;
					return fsResult.Success;
				case 10:
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)47;
					return fsResult.Success;
				case 23:
					switch (c - ExprUtility.Add((1108619749), (-1108619635)))
					{
					case 0:
						num = 14;
						goto end_IL_0007;
					case 2:
						num = 4;
						goto end_IL_0007;
					case 3:
						num = 9;
						goto end_IL_0007;
					}
					goto IL_036c;
				case 5:
					if (c != 47)
					{
						goto IL_036c;
					}
					num = 10;
					break;
				case 28:
					c = ((fsJsonParser)(this)).Character();
					num = (((uint)c <= (uint)(92)) ? 30 : 17);
					break;
				case 24:
					if (((fsJsonParser)(this)).IsHex((char)((((fsJsonParser)(this)).Character((2))))))
					{
						num = 26;
						break;
					}
					goto IL_049c;
				case 1:
					if (c == ExprUtility.Multiply((1139550335), (1714057636)))
					{
						num = 0;
						break;
					}
					goto IL_036c;
				case 6:
					escaped = (char)32;
					return ((fsJsonParser)(this)).MakeFailure((string)("Unexpected end of input after \\"));
				case 20:
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)(10);
					return fsResult.Success;
				case 8:
					num = ((c != 102) ? 29 : 27);
					break;
				case 18:
					escaped = (char)ExprUtility.Multiply((-1691519837), (0));
					return ((fsJsonParser)(this)).MakeFailure((string)(ZString.Format((string)("invalid escape sequence '\\u{0}{1}{2}{3}'\n"), (char)((((fsJsonParser)(this)).Character((0)))), (char)((((fsJsonParser)(this)).Character((1)))), (char)((((fsJsonParser)(this)).Character((2)))), (char)((((fsJsonParser)(this)).Character((3)))))));
				case 9:
					((fsJsonParser)(this)).TryMoveNext();
					if (((fsJsonParser)(this)).IsHex((char)((((fsJsonParser)(this)).Character((0))))))
					{
						num = 7;
						break;
					}
					goto IL_049c;
				case 19:
					((fsJsonParser)(this)).TryMoveNext();
					escaped = (char)8;
					return fsResult.Success;
				case 25:
					if (c == 98)
					{
						num = 19;
						break;
					}
					goto IL_036c;
				default:
					((fsJsonParser)(this)).TryMoveNext();
					num = ((!((fsJsonParser)(this)).HasValue()) ? 6 : 28);
					break;
				case 2:
					{
						escaped = (char)(0);
						return ((fsJsonParser)(this)).MakeFailure((string)(ZString.Format((string)("Invalid escape sequence \\{0}"), (char)((((fsJsonParser)(this)).Character())))));
					}
					IL_049c:
					num = 18;
					break;
					IL_036c:
					num = 2;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private fsResult TryParseExact(string content)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < content.Length)
					{
						num = 2;
						continue;
					}
					return fsResult.Success;
				case 5:
					num = (((fsJsonParser)(this)).TryMoveNext() ? 4 : 6);
					continue;
				default:
					num2 = 0;
					break;
				case 2:
					num = ((((fsJsonParser)(this)).Character() != content[num2]) ? 0 : 5);
					continue;
				case 6:
					return ((fsJsonParser)(this)).MakeFailure((string)(ZString.Concat((string)("Unexpected end of content when parsing "), (string)(content))));
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 0:
					return ((fsJsonParser)(this)).MakeFailure((string)(ZString.Concat((string)("Expected "), (char)((content[num2])))));
				}
				num = 3;
			}
		}

		private unsafe fsResult TryParseTrue(out fsData data)
		{
			int num = 2;
			fsResult result = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = ((fsJsonParser)(this)).TryParseExact((string)("true"));
					num = (((fsResult*)((nint)(&result)))->Succeeded ? 0 : 1);
					break;
				case 0:
					data = new fsData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
					return fsResult.Success;
				case 1:
					data = null;
					return result;
				}
			}
		}

		private unsafe fsResult TryParseFalse(out fsData data)
		{
			int num = 0;
			fsResult result = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = ((fsJsonParser)(this)).TryParseExact((string)("false"));
					num = (((fsResult*)((nint)(&result)))->Succeeded ? 1 : 2);
					break;
				case 1:
					data = new fsData((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					return fsResult.Success;
				case 2:
					data = null;
					return result;
				}
			}
		}

		private unsafe fsResult TryParseNull(out fsData data)
		{
			int num = 2;
			fsResult result = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = ((fsJsonParser)(this)).TryParseExact((string)("null"));
					num = ((!((fsResult*)((nint)(&result)))->Succeeded) ? 0 : 1);
					break;
				case 1:
					data = new fsData();
					return fsResult.Success;
				case 0:
					data = null;
					return result;
				}
			}
		}

		private bool IsSeparator(char c)
		{
						goto __obf_state_258_default;
			__obf_state_258_3:
				if (c != 125)
				{
					goto __obf_state_258_1;
				}
				goto IL_003a;
			__obf_state_258_1:
				return c == 93;
			__obf_state_258_default:
				if (!char.IsWhiteSpace(c))
				{
					goto __obf_state_258_4;
				}
				goto IL_003a;
			__obf_state_258_4:
				if (c != (44))
				{
					goto __obf_state_258_3;
				}
				goto IL_003a;
			__obf_state_258_2:
				{
					return (byte)(1) != 0;
				}
			IL_003a:
				goto __obf_state_258_2;


		}

		private fsResult TryParseNumber(out fsData data)
		{
			int num = 3;
			int start = default;
			bool flag = default;
			char c = default;
			int num2 = default;
			ReadOnlySpan<char> s = default;
			long result = default;
			double result2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					start = _start;
					flag = ((fsJsonParser)(this)).Character() == (46);
					goto IL_016f;
				case 15:
					if (c != 101)
					{
						num = 4;
						break;
					}
					goto IL_0221;
				case 0:
					flag = (byte)(1) != 0;
					goto IL_016f;
				case 12:
					if (((fsJsonParser)(this)).IsSeparator((char)((((fsJsonParser)(this)).Character()))))
					{
						goto IL_0258;
					}
					num = 5;
					break;
				case 8:
					if (((fsJsonParser)(this)).HasValue())
					{
						num = 12;
						break;
					}
					goto IL_0258;
				case 10:
					if (!((fsJsonParser)(this)).MatchesNumberToken((start), (num2), (string)("Infinity")))
					{
						num = 9;
						break;
					}
					goto IL_00ef;
				case 14:
					data = null;
					return ((fsJsonParser)(this)).MakeFailure((string)(ZString.Concat((string)("Bad double format with "), (string)(_input.Substring(start, num2)))));
				case 13:
					num = (long.TryParse(s, (NumberStyles)(511), CultureInfo.InvariantCulture, out result) ? 1 : 7);
					break;
				case 17:
					data = new fsData(result2);
					return fsResult.Success;
				case 4:
					if (c != 69)
					{
						goto IL_016f;
					}
					goto IL_0221;
				case 16:
					num2 = ExprUtility.Subtract((_start), (start));
					s = _input.AsSpan(start, num2);
					if (!flag)
					{
						num = 10;
						break;
					}
					goto IL_00ef;
				case 2:
					num = ((!double.TryParse(s, (NumberStyles)ExprUtility.Xor((2091664152), (2091664103)), CultureInfo.InvariantCulture, out result2)) ? 14 : 17);
					break;
				case 9:
					if (!((fsJsonParser)(this)).MatchesNumberToken((start), (num2), (string)("-Infinity")))
					{
						num = 6;
						break;
					}
					goto IL_00ef;
				case 5:
					c = ((fsJsonParser)(this)).Character();
					if (c != (46))
					{
						num = 15;
						break;
					}
					goto IL_0221;
				case 11:
					if (((fsJsonParser)(this)).TryMoveNext())
					{
						num = 8;
						break;
					}
					goto IL_0258;
				case 7:
					data = null;
					return ((fsJsonParser)(this)).MakeFailure((string)(ZString.Concat((string)("Bad Int64 format with "), (string)(_input.Substring(start, num2)))));
				case 6:
					if (!((fsJsonParser)(this)).MatchesNumberToken((start), (num2), (string)("NaN")))
					{
						num = 13;
						break;
					}
					goto IL_00ef;
				case 1:
					{
						data = new fsData(result);
						return fsResult.Success;
					}
					IL_016f:
					num = 11;
					break;
					IL_00ef:
					num = 2;
					break;
					IL_0221:
					num = 0;
					break;
					IL_0258:
					num = 16;
					break;
				}
			}
		}

		private bool MatchesNumberToken(int start, int length, string expected)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += 1;
					goto IL_00a2;
				case 4:
					num = ((_input[start + num2] == expected[num2]) ? 1 : 7);
					break;
				default:
					num = ((length != expected.Length) ? 3 : 5);
					break;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a2;
				case 0:
					num = ((num2 >= length) ? 6 : 4);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_00a2:
					num = 0;
					break;
				}
			}
		}

		private unsafe fsResult TryParseString(out string str)
		{
			int num = 5;
			char c = default;
			int start = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((c == 92) ? 4 : 7);
					break;
				case 11:
					start = _start;
					goto IL_00cd;
				case 7:
					if (!((fsJsonParser)(this)).TryMoveNext())
					{
						num = 0;
						break;
					}
					goto IL_00cd;
				case 9:
					num = ((!((fsJsonParser)(this)).HasValue()) ? 2 : 1);
					break;
				default:
					if (((fsJsonParser)(this)).Character() == 34)
					{
						num = 8;
						break;
					}
					goto IL_009f;
				case 4:
					_cachedStringBuilder.Length = 0;
					_cachedStringBuilder.Append(_input, start, _start - start);
					return ((fsJsonParser)(this)).TryParseEscapedString(out *(string*)((UIntPtr)Unsafe.AsPointer(ref str)));
				case 3:
					str = string.Empty;
					return ((fsJsonParser)(this)).MakeFailure((string)("Expected initial \" when parsing a string"));
				case 1:
					c = ((fsJsonParser)(this)).Character();
					num = ((c != 34) ? 6 : 10);
					break;
				case 8:
					if (((fsJsonParser)(this)).TryMoveNext())
					{
						num = 11;
						break;
					}
					goto IL_009f;
				case 10:
					str = _input.Substring(start, ExprUtility.Subtract((_start), (start)));
					((fsJsonParser)(this)).TryMoveNext();
					return fsResult.Success;
				case 0:
					str = string.Empty;
					return ((fsJsonParser)(this)).MakeFailure((string)("Unexpected end of input when reading a string"));
				case 2:
					{
						str = string.Empty;
						return ((fsJsonParser)(this)).MakeFailure((string)("No closing \" when parsing a string"));
					}
					IL_00cd:
					num = 9;
					break;
					IL_009f:
					num = 3;
					break;
				}
			}
		}

		private unsafe fsResult TryParseEscapedString(out string str)
		{
			fsResult result = default;
			char c = default;
			char value = default;
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (((fsJsonParser)(this)).HasValue())
						{
							num = 9;
							continue;
						}
						goto IL_019f;
					case 5:
						str = string.Empty;
						return result;
					case 10:
						_cachedStringBuilder.Append(c);
						if (!((fsJsonParser)(this)).TryMoveNext())
						{
							num = 1;
							continue;
						}
						break;
					case 4:
						result = ((fsJsonParser)(this)).TryUnescapeChar(out *(char*)((UIntPtr)(&value)));
						num = ((!((fsResult*)((nint)(&result)))->Failed) ? 2 : 5);
						continue;
					case 1:
						str = string.Empty;
						return ((fsJsonParser)(this)).MakeFailure((string)("Unexpected end of input when reading a string"));
					case 8:
						if (((fsJsonParser)(this)).TryMoveNext())
						{
							num = 7;
							continue;
						}
						goto IL_011b;
					default:
						c = ((fsJsonParser)(this)).Character();
						num = ((c != ExprUtility.Multiply((1139550335), (1714057636))) ? 10 : 4);
						continue;
					case 9:
						if (((fsJsonParser)(this)).Character() != 34)
						{
							num = 11;
							continue;
						}
						goto IL_019f;
					case 12:
						if (((fsJsonParser)(this)).Character() == 34)
						{
							num = 8;
							continue;
						}
						goto IL_011b;
					case 6:
						if (((fsJsonParser)(this)).HasValue())
						{
							num = 12;
							continue;
						}
						goto IL_011b;
					case 3:
						str = string.Empty;
						return ((fsJsonParser)(this)).MakeFailure((string)("No closing \" when parsing a string"));
					case 2:
						_cachedStringBuilder.Append(value);
						break;
					case 7:
						{
							str = _cachedStringBuilder.ToString();
							return fsResult.Success;
						}
						IL_011b:
						num = 3;
						continue;
						IL_019f:
						num = 6;
						continue;
					}
					break;
				}
			}
		}

		private unsafe fsResult TryParseArray(out fsData arr)
		{
			int num = 17;
			List<fsData> list = default;
			fsData item = default;
			fsResult result = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					list.Add(item);
					((fsJsonParser)(this)).SkipSpace();
					if (((fsJsonParser)(this)).HasValue())
					{
						num = 5;
						break;
					}
					goto IL_0114;
				case 1:
					result = ((fsJsonParser)(this)).RunParse(out *(fsData*)((UIntPtr)(&item)));
					num = ((!((fsResult*)((nint)(&result)))->Failed) ? 10 : 6);
					break;
				case 12:
					if (((fsJsonParser)(this)).HasValue())
					{
						num = 15;
						break;
					}
					goto IL_021f;
				case 15:
					if (((fsJsonParser)(this)).Character() != 93)
					{
						num = 1;
						break;
					}
					goto IL_021f;
				case 2:
					((fsJsonParser)(this)).SkipSpace();
					list = new List<fsData>();
					goto IL_0114;
				case 0:
					((fsJsonParser)(this)).SkipSpace();
					goto IL_0114;
				case 11:
					if (((fsJsonParser)(this)).Character() == ExprUtility.Add((1790217990), (-1790217897)))
					{
						num = 9;
						break;
					}
					goto IL_016d;
				case 13:
					num = (((fsJsonParser)(this)).TryMoveNext() ? 2 : 14);
					break;
				default:
					num = ((((fsJsonParser)(this)).Character() != ExprUtility.Multiply((1411663061), (-10385297))) ? 4 : 13);
					break;
				case 6:
					arr = null;
					return result;
				case 14:
					arr = null;
					return ((fsJsonParser)(this)).MakeFailure((string)("Unexpected end of input when parsing an array"));
				case 4:
					arr = null;
					return ((fsJsonParser)(this)).MakeFailure((string)("Expected initial [ when parsing an array"));
				case 8:
					if (((fsJsonParser)(this)).TryMoveNext())
					{
						num = 0;
						break;
					}
					goto IL_021f;
				case 5:
					if (((fsJsonParser)(this)).Character() == (44))
					{
						num = 8;
						break;
					}
					goto IL_0114;
				case 3:
					arr = null;
					return ((fsJsonParser)(this)).MakeFailure((string)("No closing ] for array"));
				case 16:
					if (((fsJsonParser)(this)).HasValue())
					{
						num = 11;
						break;
					}
					goto IL_016d;
				case 9:
					if (((fsJsonParser)(this)).TryMoveNext())
					{
						num = 7;
						break;
					}
					goto IL_016d;
				case 7:
					{
						arr = new fsData(list);
						return fsResult.Success;
					}
					IL_016d:
					num = 3;
					break;
					IL_0114:
					num = 12;
					break;
					IL_021f:
					num = 16;
					break;
				}
			}
		}

		private unsafe fsResult TryParseObject(out fsData obj)
		{
			int num = 3;
			Dictionary<string, fsData> dictionary = default;
			StringComparer comparer = default;
			fsResult result = default;
			fsData value = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((fsJsonParser)(this)).TryMoveNext() ? 13 : 21);
					break;
				case 2:
					if (((fsJsonParser)(this)).HasValue())
					{
						num = 23;
						break;
					}
					goto IL_0207;
				case 17:
					dictionary = new Dictionary<string, fsData>(comparer);
					goto IL_02ce;
				case 9:
					((fsJsonParser)(this)).SkipSpace();
					if (((fsJsonParser)(this)).HasValue())
					{
						num = 10;
						break;
					}
					goto IL_0134;
				case 18:
					if (((fsJsonParser)(this)).TryMoveNext())
					{
						num = 19;
						break;
					}
					goto IL_0207;
				case 5:
					if (!((fsJsonParser)(this)).TryMoveNext())
					{
						goto IL_01cb;
					}
					num = 20;
					break;
				case 7:
					obj = null;
					return ((fsJsonParser)(this)).MakeFailure((string)("Expected initial { when parsing an object"));
				case 16:
					((fsJsonParser)(this)).SkipSpace();
					result = ((fsJsonParser)(this)).RunParse(out *(fsData*)((UIntPtr)(&value)));
					num = (((fsResult*)((nint)(&result)))->Failed ? 11 : 22);
					break;
				case 14:
					if (((fsJsonParser)(this)).Character() == ExprUtility.Multiply((1101543975), (1751648955)))
					{
						num = 5;
						break;
					}
					goto IL_01cb;
				case 21:
					obj = null;
					return ((fsJsonParser)(this)).MakeFailure((string)("Unexpected end of input when parsing an object"));
				case 4:
					if (!((fsJsonParser)(this)).TryMoveNext())
					{
						goto IL_0134;
					}
					num = 16;
					break;
				case 24:
					((fsJsonParser)(this)).SkipSpace();
					result = ((fsJsonParser)(this)).TryParseString(out *(string*)((UIntPtr)(&text)));
					num = (((fsResult*)((nint)(&result)))->Failed ? 12 : 9);
					break;
				case 13:
					((fsJsonParser)(this)).SkipSpace();
					comparer = ((!fsGlobalConfig.IsCaseSensitive) ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
					num = 17;
					break;
				case 6:
					obj = null;
					return ((fsJsonParser)(this)).MakeFailure((string)(ZString.Concat((string)("Expected : after key \""), (string)(text), (string)("\""))));
				case 12:
					obj = null;
					return result;
				case 15:
					if (((fsJsonParser)(this)).HasValue())
					{
						num = 14;
						break;
					}
					goto IL_01cb;
				case 11:
					obj = null;
					return result;
				case 0:
					obj = null;
					return ((fsJsonParser)(this)).MakeFailure((string)("No closing } for object"));
				case 10:
					if (((fsJsonParser)(this)).Character() == ExprUtility.Multiply((1449687789), (-2044524574)))
					{
						num = 4;
						break;
					}
					goto IL_0134;
				case 23:
					if (((fsJsonParser)(this)).Character() != 125)
					{
						num = 24;
						break;
					}
					goto IL_0207;
				default:
					num = ((((fsJsonParser)(this)).Character() != ExprUtility.Multiply((-1290144779), (160418991))) ? 7 : 1);
					break;
				case 19:
					((fsJsonParser)(this)).SkipSpace();
					goto IL_02ce;
				case 22:
					dictionary.Add(text, value);
					((fsJsonParser)(this)).SkipSpace();
					if (((fsJsonParser)(this)).HasValue())
					{
						num = 8;
						break;
					}
					goto IL_02ce;
				case 8:
					if (((fsJsonParser)(this)).Character() == (44))
					{
						num = 18;
						break;
					}
					goto IL_02ce;
				case 20:
					{
						obj = new fsData(dictionary);
						return fsResult.Success;
					}
					IL_0134:
					num = 6;
					break;
					IL_02ce:
					num = 2;
					break;
					IL_01cb:
					num = 0;
					break;
					IL_0207:
					num = 15;
					break;
				}
			}
		}

		private unsafe fsResult RunParse(out fsData data)
		{
			int num = 6;
			char c = default;
			string str = default;
			fsResult result = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					switch (ExprUtility.Subtract((c), (34)))
					{
					case 9:
					case 11:
					case 12:
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
					case 23:
						break;
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					case 8:
					case 10:
					case 13:
						goto IL_021a;
					default:
						goto IL_0245;
					case 0:
						goto IL_0288;
					}
					goto IL_0196;
				case 8:
					num = ((c != 102) ? 22 : 5);
					break;
				case 10:
					num = ((c != 116) ? 12 : 15);
					break;
				case 21:
					if (c != 91)
					{
						goto IL_021a;
					}
					num = 20;
					break;
				case 5:
					return ((fsJsonParser)(this)).TryParseFalse(out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
				case 16:
					if (c != (78))
					{
						num = 21;
						break;
					}
					goto IL_0196;
				case 2:
					num = (((uint)c > (uint)110) ? 10 : 8);
					break;
				case 14:
					return ((fsJsonParser)(this)).TryParseNumber(out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
				case 22:
					if (c == 110)
					{
						num = 1;
						break;
					}
					goto IL_021a;
				case 12:
					if (c != 123)
					{
						goto IL_021a;
					}
					num = 19;
					break;
				case 17:
					num = (((uint)c <= (uint)73) ? 11 : 16);
					break;
				case 9:
					data = null;
					return ((fsJsonParser)(this)).MakeFailure((string)("Unexpected end of input"));
				case 15:
					return ((fsJsonParser)(this)).TryParseTrue(out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
				case 13:
					data = new fsData(str);
					return fsResult.Success;
				case 7:
					data = null;
					return result;
				default:
					((fsJsonParser)(this)).SkipSpace();
					num = ((!((fsJsonParser)(this)).HasValue()) ? 9 : 3);
					break;
				case 19:
					return ((fsJsonParser)(this)).TryParseObject(out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
				case 0:
					result = ((fsJsonParser)(this)).TryParseString(out *(string*)((UIntPtr)(&str)));
					num = ((!((fsResult*)((nint)(&result)))->Failed) ? 13 : 7);
					break;
				case 20:
					return ((fsJsonParser)(this)).TryParseArray(out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
				case 1:
					return ((fsJsonParser)(this)).TryParseNull(out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
				case 3:
					c = ((fsJsonParser)(this)).Character();
					num = (((uint)c > (uint)(91)) ? 2 : 17);
					break;
				case 4:
					if (c == 73)
					{
						goto IL_0196;
					}
					goto IL_021a;
				case 18:
					{
						data = null;
						return ((fsJsonParser)(this)).MakeFailure((string)(ZString.Concat((string)("unable to parse; invalid token \""), (char)((((fsJsonParser)(this)).Character())), (string)("\""))));
					}
					IL_021a:
					num = 18;
					break;
					IL_0196:
					num = 14;
					break;
					IL_0288:
					num = 0;
					break;
					IL_0245:
					num = 4;
					break;
				}
			}
		}

		public unsafe static fsResult Parse(string input, out fsData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!string.IsNullOrEmpty(input)) ? 1 : 2);
					break;
				case 2:
					data = null;
					return fsResult.Fail((string)("No input"));
				case 1:
					return ((fsJsonParser)(new fsJsonParser(input))).RunParse(out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref data)));
				}
			}
		}

		public unsafe static fsData Parse(string input)
		{
			fsData result = default;
			fsResult fsResult2 = fsJsonParser.Parse((string)(input), out *(fsData*)((UIntPtr)(&result)));
			((fsResult*)((nint)(&fsResult2)))->AssertSuccess();
			return result;
		}

		private fsJsonParser(string input)
		{
			_input = input;
			_start = 0;
		}
	}
}
