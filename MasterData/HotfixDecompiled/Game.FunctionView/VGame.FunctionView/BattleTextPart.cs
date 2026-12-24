namespace VGame.FunctionView
{
	internal readonly struct BattleTextPart
	{
		public readonly string Literal;

		public readonly string Address;

		public readonly string Format;

		public readonly int Position;

		public readonly int Length;

		public readonly BattleNumericExpression Expression;

		public BattleTextPart(string literal)
			: this(null, null, 0, ExprUtility.Multiply((-1691519837), (0)))
		{
			Literal = literal;
		}

		public BattleTextPart(string address, string format, int position, int length, BattleNumericExpression expression = null)
		{
			Literal = null;
			Address = address;
			Format = format;
			Position = position;
			Length = length;
			Expression = expression;
		}
	}
}
