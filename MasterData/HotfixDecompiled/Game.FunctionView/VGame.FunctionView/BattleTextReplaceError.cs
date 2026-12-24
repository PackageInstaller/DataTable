namespace VGame.FunctionView
{
	public sealed class BattleTextReplaceError
	{
		public BattleTextErrorCode Code { get; }

		public string Message { get; }

		public int Position { get; }

		public int Length { get; }

		public string Address { get; }

		public BattleTextReplaceError(BattleTextErrorCode code, string message, int position, int length, string address = null)
		{
			Code = code;
			Message = message;
			Position = position;
			Length = length;
			Address = address;
		}
	}
}
