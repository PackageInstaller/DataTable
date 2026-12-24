namespace GameDevWare.Dynamic.Expressions.CSharp
{
	public static class Tokenizer
	{
		private static readonly Dictionary<string, TokenType> TokensBySymbols;

		private static readonly string[] Symbols;

		static Tokenizer()
		{
			TokensBySymbols = (from field in typeof(TokenType).GetFields()
				from tokenAttribute in field.GetCustomAttributes(typeof(TokenAttribute), inherit: true).Cast<TokenAttribute>()
				select new KeyValuePair<string, TokenType>(tokenAttribute.Value, (TokenType)Enum.Parse(typeof(TokenType), field.Name))).ToDictionary((KeyValuePair<string, TokenType> kv) => kv.Key, (KeyValuePair<string, TokenType> kv) => kv.Value);
			Symbols = TokensBySymbols.Keys.ToArray();
		}

		public static IEnumerable<Token> Tokenize(string expression)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			int line = 1;
			int col = 1;
			for (int i = 0; i < expression.Length; i++, col++)
			{
				char c = expression[i];
				Token token = default;
				if (c == '\n')
				{
					line++;
					col = 0;
				}
				string[] symbols = Symbols;
				foreach (string text in symbols)
				{
					if (Match(expression, i, text) && (!token.IsValid || text.Length >= token.TokenLength))
					{
						token = new Token(TokensBySymbols[text], text, line, col, text.Length);
					}
				}
				if (!token.IsValid)
				{
					if (char.IsDigit(c) || c == '.')
					{
						token = LookForNumber(expression, i, line, col);
					}
					else if (c == '"' || c == '\'')
					{
						token = LookForLiteral(expression, c, i, line, col);
					}
					else
					{
						if (!char.IsLetter(c) && c != '_')
						{
							if (!char.IsWhiteSpace(c))
							{
								throw new ExpressionParserException(string.Format(Resources.EXCEPTION_TOKENIZER_UNEXPECTEDSYMBOL, c, line, col), new Token(TokenType.None, c.ToString(), line, col, 1));
							}
							continue;
						}
						token = LookForIdentifier(expression, i, line, col);
					}
				}
				i += token.TokenLength - 1;
				col += token.TokenLength - 1;
				if (token.IsValid)
				{
					yield return token;
				}
			}
		}

		private static bool Match(string expression, int offset, string tokenToMatch)
		{
			if (tokenToMatch.Length + offset > expression.Length)
			{
				return false;
			}
			int num = 0;
			while (offset < expression.Length && num < tokenToMatch.Length)
			{
				if (expression[offset] != tokenToMatch[num])
				{
					return false;
				}
				offset++;
				num++;
			}
			return true;
		}

		private static Token LookForIdentifier(string expression, int offset, int line, int col)
		{
			int num = offset;
			int num2 = -1;
			while (offset < expression.Length)
			{
				char c = expression[offset];
				if (char.IsLetterOrDigit(c) || c == '_')
				{
					if (num2 < 0)
					{
						num2 = offset - num;
					}
				}
				else if (TokensBySymbols.ContainsKey(expression[offset].ToString()) || c == '"' || num2 >= 0)
				{
					break;
				}
				offset++;
			}
			string text = expression.Substring(num, offset - num);
			bool flag = num2 < 0;
			string value = (flag ? text : text.Substring(num2));
			return new Token((!flag) ? TokenType.Identifier : TokenType.None, value, line, flag ? col : (col + num2), text.Length - num2);
		}

		private static Token LookForLiteral(string expression, char termChar, int offset, int line, int col)
		{
			int num = offset;
			for (offset++; offset < expression.Length; offset++)
			{
				if (expression[offset] == termChar)
				{
					int num2 = 0;
					int num3 = offset - 1;
					while (num3 >= 0 && expression[num3] == '\\')
					{
						num2++;
						num3--;
					}
					if (num2 % 2 == 0)
					{
						offset++;
						break;
					}
				}
			}
			string text = expression.Substring(num, offset - num);
			return new Token(TokenType.Literal, text, line, col, text.Length);
		}

		private static Token LookForNumber(string expression, int offset, int line, int col)
		{
			int num = 0;
			int num2 = offset;
			while (offset < expression.Length && num != 3)
			{
				char c = expression[offset];
				if (c < '0' || c > '9')
				{
					switch (char.ToLowerInvariant(expression[offset]))
					{
					case '.':
						if (num == 0)
						{
							num = 1;
							break;
						}
						num = 3;
						offset--;
						break;
					case 'e':
						if (num != 2)
						{
							num = 2;
							break;
						}
						offset--;
						num = 3;
						break;
					case '+':
					case '-':
						if (num != 2)
						{
							num = 3;
							offset--;
						}
						break;
					case 'd':
					case 'f':
					case 'l':
					case 'm':
					case 'u':
						if (expression.Length > offset + 1 && ((char.ToLowerInvariant(expression[offset]) == 'u' && char.ToLowerInvariant(expression[offset + 1]) == 'l') || (char.ToLowerInvariant(expression[offset]) == 'l' && char.ToLowerInvariant(expression[offset + 1]) == 'u')))
						{
							offset++;
						}
						num = 3;
						break;
					default:
						offset--;
						num = 3;
						break;
					}
				}
				offset++;
			}
			string text = expression.Substring(num2, offset - num2).ToLowerInvariant();
			return new Token(TokenType.Number, text, line, col, text.Length);
		}
	}
}
