namespace RedSaw.CommandLineInterface
{
	public readonly struct Token(TokenType type, int sourceId, int startIdx, int endIdx)
	{
		public readonly TokenType type = type;

		public readonly int sourceIdx = sourceId;

		public readonly int startIdx = startIdx;

		public readonly int endIdx = endIdx;
	}
}
