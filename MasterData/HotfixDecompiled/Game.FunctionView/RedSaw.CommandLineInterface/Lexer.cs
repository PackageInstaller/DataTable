namespace RedSaw.CommandLineInterface
{
	public class Lexer
	{
		public const char EOL = '\n';

		public const char EOF = '\0';

		public const char TAB = '\t';

		public const char CR = '\r';

		public const char WHITE_SPACE = ' ';

		public const char VAR = '@';

		public const char DOT = '.';

		public const char COLON = ':';

		public const char COMMA = ',';

		public const char ASSIGN = '=';

		public const char L_PAREN = '(';

		public const char R_PAREN = ')';

		public const char L_BRACKET = '[';

		public const char R_BRACKET = ']';

		public const char SINGLE_QUOTE = '\'';

		public const char DOUBLE_QUOTE = '"';

		public const char UNDERLINE = '_';

		public const char NEGATIVE = '-';

		public const char E = 'e';

		public const string TRUE = "true";

		public const string FALSE = "false";

		public const string NULL = "null";

		public static char[] WHITE_SPACE_CHARS;

		public static char[] SYMBOLS;

		public static char[] ID_TERMINATORS;

		private int index;

		private string src;

		private readonly List<string> tokenValues = new List<string>();

		private readonly List<Token> tokens = new List<Token>();

		private bool HasMore => index < src.Length;

		public static bool IsId(string value)
		{
			int num;
			if (value != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0098;
			IL_0098:
			num = 7;
			goto IL_0008;
			IL_0008:
			char c2 = default;
			int num2 = default;
			char c = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					c2 = value[num2];
					if (c2 != 95)
					{
						num = 10;
						continue;
					}
					goto IL_00dd;
				case 2:
					num = ((num2 >= value.Length) ? 4 : 5);
					continue;
				case 7:
					return (byte)(0) != 0;
				case 3:
					c = value[ExprUtility.Multiply((-1691519837), (0))];
					if (c != 95)
					{
						num = 8;
						continue;
					}
					goto IL_008d;
				case 10:
					char.IsLetterOrDigit(c2);
					goto IL_00dd;
				case 4:
					return (byte)(1) != 0;
				case 9:
					num2 += 1;
					goto IL_0077;
				case 0:
					num2 = 1;
					goto IL_0077;
				case 8:
					if (char.IsLetter(c))
					{
						goto IL_008d;
					}
					num = 6;
					continue;
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_0077:
					num = 2;
					continue;
					IL_00dd:
					num = 9;
					continue;
					IL_008d:
					num = 0;
					continue;
				}
				if (value.Length != 0)
				{
					num = 3;
					continue;
				}
				break;
			}
			goto IL_0098;
		}

		public static bool IsWhiteSpace(char c)
		{
			int num = 4;
			int num2 = default;
			char[] wHITE_SPACE_CHARS = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 5:
					num = ((num2 >= wHITE_SPACE_CHARS.Length) ? 1 : 0);
					break;
				case 0:
				{
					char c2 = wHITE_SPACE_CHARS[num2];
					num = ((c != c2) ? 2 : 3);
					break;
				}
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0026;
				default:
					wHITE_SPACE_CHARS = WHITE_SPACE_CHARS;
					num2 = 0;
					goto IL_0026;
				case 1:
					{
						return char.IsWhiteSpace(c);
					}
					IL_0026:
					num = 5;
					break;
				}
			}
		}

		private bool IsInputTerminator(char c)
		{
			int num = 5;
			char[] iD_TERMINATORS = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				default:
					iD_TERMINATORS = ID_TERMINATORS;
					num2 = 0;
					goto IL_0036;
				case 3:
					num = ((num2 >= iD_TERMINATORS.Length) ? 2 : 0);
					break;
				case 1:
					num2 += 1;
					goto IL_0036;
				case 0:
				{
					char c2 = iD_TERMINATORS[num2];
					num = ((c == c2) ? 4 : 1);
					break;
				}
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0036:
					num = 3;
					break;
				}
			}
		}

		private string PreProcess(string input)
		{
			int num = 0;
			char[] wHITE_SPACE_CHARS = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					wHITE_SPACE_CHARS = WHITE_SPACE_CHARS;
					num2 = 0;
					goto IL_0032;
				case 1:
				{
					char oldChar = wHITE_SPACE_CHARS[num2];
					input = input.Replace(oldChar, (char)32);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0032;
				}
				case 3:
					num = ((num2 >= wHITE_SPACE_CHARS.Length) ? 2 : 1);
					break;
				case 2:
					{
						return ZString.Concat((string)(input), (char)(((ushort)(0))));
					}
					IL_0032:
					num = 3;
					break;
				}
			}
		}

		public LexerResult Parse(string input)
		{
			int num;
			if (input != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0080;
			IL_0080:
			num = 2;
			goto IL_0008;
			IL_0008:
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					throw new CommandLexerException("Input string is invalid");
				case 3:
					text = ((Lexer)(this)).PreProcess((string)(input));
					num = ((text.Length == 0) ? 0 : 4);
					continue;
				case 2:
					throw new CommandLexerException("Input string is empty");
				case 4:
					return ((Lexer)(this)).Walk((string)(text));
				}
				if (input.Length == 0)
				{
					break;
				}
				num = 3;
			}
			goto IL_0080;
		}

		private unsafe LexerResult Walk(string input)
		{
			int num = 18;
			List<Token> list3 = default;
			char c = default;
			int startIdx = default;
			string text = default;
			List<Token> list = default;
			int num2 = default;
			string item = default;
			bool flag = default;
			while (true)
			{
				List<Token> list2;
				int num3;
				switch (num)
				{
				case 4:
					list2 = list3;
					num3 = 9;
					goto IL_07f4;
				case 11:
				{
					string item3 = ((Lexer)(this)).NextString((index), (char)((c)));
					tokens.Add(new Token((TokenType)(4), tokenValues.Count, startIdx, index));
					tokenValues.Add(item3);
					goto IL_07cc;
				}
				case 5:
					tokens.Add(new Token((TokenType)(10), -1, startIdx, index));
					goto IL_07cc;
				case 23:
					if ((uint)c > (uint)32)
					{
						num = 15;
					}
					else
					{
						num = ((c != '\0') ? 35 : 32);
					}
					break;
				case 28:
					num = ((c != 91) ? 22 : 26);
					break;
				case 24:
					num = ((!(text == "false")) ? 2 : 31);
					break;
				case 19:
					num = ((!((Lexer)(this)).HasMore) ? 29 : 12);
					break;
				case 1:
					text = ((Lexer)(this)).NextInput((ExprUtility.Subtract((index), (1))));
					num = ((text == "true") ? 8 : 24);
					break;
				case 37:
					switch (c - (39))
					{
					case 1:
						break;
					case 5:
						goto IL_030b;
					case 2:
						goto IL_0400;
					default:
						goto IL_0428;
					case 7:
						goto IL_059a;
					case 0:
						goto IL_060d;
					}
					num = 14;
					break;
				case 2:
					num = ((!(text == "null")) ? 27 : 0);
					break;
				case 9:
					tokens.Add(new Token((TokenType)13, -1, startIdx, index));
					goto IL_07cc;
				case 30:
					startIdx = ExprUtility.Subtract((index), (1));
					tokens.Add(new Token((TokenType)(12), -1, startIdx, index));
					goto IL_07cc;
				case 14:
					tokens.Add(new Token((TokenType)16, -1, startIdx, index));
					goto IL_07cc;
				case 25:
					num = (((uint)c > (uint)(61)) ? 16 : 36);
					break;
				case 6:
					list.Add(new Token((TokenType)num2, tokenValues.Count, startIdx, index));
					tokenValues.Add(item);
					goto IL_07cc;
				case 33:
					if (c != 45)
					{
						num = 34;
						break;
					}
					goto IL_0185;
				case 32:
					tokens.Add(new Token((TokenType)(1), -1, startIdx, index));
					goto IL_07cc;
				case 12:
				{
					startIdx = index;
					string text2 = src;
					int num4 = index;
					index = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					c = text2[num4];
					num = (((uint)c <= (uint)(46)) ? 23 : 25);
					break;
				}
				case 35:
					if (c != 32)
					{
						goto IL_0428;
					}
					goto IL_07cc;
				case 27:
					tokens.Add(new Token((TokenType)3, tokenValues.Count, startIdx, index));
					tokenValues.Add(text);
					goto IL_07cc;
				case 0:
					tokens.Add(new Token((TokenType)7, -4, startIdx, index));
					goto IL_07cc;
				case 10:
				{
					string item2 = ((Lexer)(this)).NextInput((index));
					tokens.Add(new Token((TokenType)2, tokenValues.Count, startIdx, index));
					tokenValues.Add(item2);
					goto IL_07cc;
				}
				case 31:
					tokens.Add(new Token((TokenType)6, -3, startIdx, index));
					goto IL_07cc;
				case 15:
					if (c != 34)
					{
						num = 37;
						break;
					}
					goto IL_060d;
				case 7:
				{
					item = ((Lexer)(this)).NextNumber((index), out *(bool*)((UIntPtr)(&flag)));
					List<Token> list4 = tokens;
					if (!flag)
					{
						list3 = list4;
						num = 21;
					}
					else
					{
						list3 = list4;
						num = 4;
					}
					break;
				}
				case 22:
					if (c == 93)
					{
						num = 20;
						break;
					}
					goto IL_0428;
				case 16:
					num = ((c != 64) ? 28 : 10);
					break;
				default:
					src = input;
					index = 0;
					tokens.Clear();
					tokenValues.Clear();
					goto IL_07cc;
				case 34:
					if (!char.IsDigit(c))
					{
						num = 1;
						break;
					}
					goto IL_0185;
				case 20:
					tokens.Add(new Token((TokenType)(0x7FE0CA88 ^ 2145438343), -1, startIdx, index));
					goto IL_07cc;
				case 3:
					if (c != (61))
					{
						goto IL_0428;
					}
					num = 5;
					break;
				case 13:
					tokens.Add(new Token((TokenType)(11), -1, startIdx, index));
					goto IL_07cc;
				case 8:
					tokens.Add(new Token((TokenType)5, -2, startIdx, index));
					goto IL_07cc;
				case 17:
					tokens.Add(new Token((TokenType)17, -1, startIdx, index));
					goto IL_07cc;
				case 21:
					list2 = list3;
					num3 = 8;
					goto IL_07f4;
				case 36:
					num = ((c != ExprUtility.Multiply((1449687789), (-2044524574))) ? 3 : 9);
					break;
				case 26:
					tokens.Add(new Token((TokenType)(14), -1, startIdx, index));
					goto IL_07cc;
				case 29:
					{
						return new LexerResult(input, tokens.ToArray(), tokenValues.ToArray());
					}
					IL_07f4:
					num2 = num3;
					list = list2;
					num = 6;
					break;
					IL_060d:
					num = 11;
					break;
					IL_059a:
					num = 13;
					break;
					IL_0428:
					num = 33;
					break;
					IL_0400:
					num = 17;
					break;
					IL_030b:
					num = 30;
					break;
					IL_07cc:
					num = 19;
					break;
					IL_0185:
					num = 7;
					break;
				}
			}
		}

		private string NextInput(int startIdx)
		{
			while (true)
			{
				int num = 3;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 2:
						index -= 1;
						goto IL_0023;
					case 3:
						if (!((Lexer)(this)).HasMore)
						{
							goto IL_0023;
						}
						num = 1;
						continue;
					case 0:
						{
							string text = src;
							num2 = startIdx;
							return text.Substring(num2, index - num2);
						}
						IL_0023:
						num = 0;
						continue;
					}
					string text2 = src;
					num2 = index;
					index = num2 + (1);
					char c = text2[num2];
					if (!((Lexer)(this)).IsInputTerminator((char)((c))))
					{
						break;
					}
					num = 2;
				}
			}
		}

		private string NextString(int startIdx, char quoteChar)
		{
			while (true)
			{
				int num = 3;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 3:
						num = (((Lexer)(this)).HasMore ? 1 : 0);
						continue;
					case 2:
					{
						string text3 = src;
						num2 = startIdx;
						return text3.Substring(num2, index - (1) - num2);
					}
					case 0:
					{
						string text = src;
						num2 = startIdx;
						string text2 = text.Substring(num2, index - num2);
						throw new CommandLexerException("String not terminated near <" + text2 + ">");
					}
					}
					string text4 = src;
					num2 = index;
					index = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (text4[num2] != quoteChar)
					{
						break;
					}
					num = 2;
				}
			}
		}

		private string NextNumber(int startIdx, out bool isFloat)
		{
			char c = default;
			while (true)
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 5:
						index = ExprUtility.Subtract((index), (1));
						goto IL_00f1;
					default:
					{
						string text2 = src;
						int num2 = index;
						index = num2 + (1);
						c = text2[num2];
						num = ((c == (46)) ? 0 : 3);
						continue;
					}
					case 3:
						break;
					case 4:
						if (((Lexer)(this)).HasMore)
						{
							num = 1;
							continue;
						}
						goto IL_00f1;
					case 0:
						isFloat = (byte)(1) != 0;
						return ((Lexer)(this)).NextFloat((startIdx));
					case 2:
						{
							isFloat = (byte)(0) != 0;
							string text = src;
							int num2 = startIdx - (1);
							return text.Substring(num2, ExprUtility.Subtract((index), (num2)));
						}
						IL_00f1:
						num = 2;
						continue;
					}
					if (char.IsDigit(c))
					{
						break;
					}
					num = 5;
				}
			}
		}

		private string NextFloat(int startIdx)
		{
			char c = default;
			while (true)
			{
				int num = 2;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 5:
						num = ((c != 101) ? 1 : 3);
						continue;
					case 1:
						index -= ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0033;
					case 3:
						return ((Lexer)(this)).NextExponent((startIdx));
					case 2:
						if (!((Lexer)(this)).HasMore)
						{
							goto IL_0033;
						}
						num = 4;
						continue;
					case 0:
						{
							string text = src;
							num2 = startIdx - (1);
							return text.Substring(num2, ExprUtility.Subtract((index), (num2)));
						}
						IL_0033:
						num = 0;
						continue;
					}
					string text2 = src;
					num2 = index;
					index = num2 + (1);
					c = text2[num2];
					if (char.IsDigit(c))
					{
						break;
					}
					num = 5;
				}
			}
		}

		private string NextExponent(int startIdx)
		{
			while (true)
			{
				int num = 1;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 1:
						if (((Lexer)(this)).HasMore)
						{
							num = 0;
							continue;
						}
						goto IL_002a;
					case 3:
						index -= 1;
						goto IL_002a;
					case 2:
						{
							string text = src;
							num2 = startIdx - (1);
							return text.Substring(num2, index - num2);
						}
						IL_002a:
						num = 2;
						continue;
					}
					string text2 = src;
					num2 = index;
					index = num2 + (1);
					if (char.IsDigit(text2[num2]))
					{
						break;
					}
					num = 3;
				}
			}
		}

		static Lexer()
		{
			char[] array = new char[ExprUtility.Add((2018297415), (-2018297411))];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.896694682640991C5E1E993E12C4EEAE0A0B0D5EF590659D82070BD8A2AD9013), 8, 156, 34280397);
			WHITE_SPACE_CHARS = array;
			char[] array2 = new char[ExprUtility.Multiply((-1698596379), (-1555418321))];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.86693B9D051D4A2E6F5B684652B4215CE7C784C80A59136386967B6884C94EB4), 22, 98, 2035846867);
			SYMBOLS = array2;
			char[] array3 = new char[12];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array3, __ldtoken(<PrivateImplementationDetails>.38DDCC60EDC75F34E6C911E6C7D4008FFC8BAFFDB3F59559A13A2D44023AC56C), 24, 180, 26151076);
			ID_TERMINATORS = array3;
		}
	}
}
