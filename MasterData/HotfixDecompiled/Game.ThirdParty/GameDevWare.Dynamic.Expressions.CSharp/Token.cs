namespace GameDevWare.Dynamic.Expressions.CSharp
{
	public struct Token : ILineInfo
	{
		public readonly TokenType Type;

		public readonly string Value;

		public readonly int LineNumber;

		public readonly int ColumnNumber;

		public readonly int TokenLength;

		public bool IsValid => Type != TokenType.None;

		public string Position => $"[{LineNumber}:{ColumnNumber}+{TokenLength}]";

		int ILineInfo.GetLineNumber()
		{
			return LineNumber;
		}

		int ILineInfo.GetColumnNumber()
		{
			return ColumnNumber;
		}

		int ILineInfo.GetTokenLength()
		{
			return TokenLength;
		}

		public Token(TokenType type, string value, int line, int col, int len)
		{
			Type = type;
			Value = value;
			LineNumber = line;
			ColumnNumber = col;
			TokenLength = len;
		}

		public override string ToString()
		{
			return Type.ToString() + ((Type == TokenType.Number || Type == TokenType.Identifier || Type == TokenType.Literal) ? ("(" + Value + ")") : "");
		}
	}
}
