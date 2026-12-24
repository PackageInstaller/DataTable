namespace RedSaw.CommandLineInterface
{
	public readonly struct LexerResult
	{
		public readonly string source;

		public readonly Token[] tokens;

		public readonly string[] sourceBuffer;

		public Token this[int index] => tokens[index];

		public Token LastToken
		{
			get
			{
				Token[] array = tokens;
				return array[array.Length - (1)];
			}
		}

		public LexerResult(string source, Token[] tokens, string[] sourceBuffer)
		{
			this.source = source;
			this.tokens = tokens;
			this.sourceBuffer = sourceBuffer;
		}

		public void Debug(Action<string> log)
		{
			int num = 4;
			object obj2 = default;
			Token token = default;
			int num2 = default;
			Token[] array = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
				{
					string text = (string)obj2;
					log(ZString.Format((string)("<{0}> {1}"), (TokenType)((int)token.type), (string)(text)));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0097;
				}
				case 0:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					token = array[num2];
					if (token.sourceIdx < 0)
					{
						obj = string.Empty;
						break;
					}
					num = 1;
					continue;
				default:
					array = tokens;
					num2 = 0;
					goto IL_0097;
				case 1:
					{
						obj = sourceBuffer[token.sourceIdx];
						break;
					}
					IL_0097:
					num = 0;
					continue;
				}
				obj2 = obj;
				num = 2;
			}
		}

		public string NearInfo(Token token, int radius = 7)
		{
			int num = Math.Max(0, token.startIdx - radius);
			int num2 = Math.Min(token.endIdx + radius, ExprUtility.Subtract((source.Length), (1)));
			string text = source;
			int num3 = num;
			return text.Substring(num3, num2 - num3);
		}

		public string NearInfo(int LB, int RB)
		{
			int num = Math.Max(0, LB);
			int num2 = Math.Min(RB, source.Length - (1));
			string text = source;
			int num3 = num;
			return text.Substring(num3, ExprUtility.Subtract((num2), (num3)));
		}
	}
}
