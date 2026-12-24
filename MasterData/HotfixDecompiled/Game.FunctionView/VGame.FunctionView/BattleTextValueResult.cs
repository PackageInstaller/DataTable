namespace VGame.FunctionView
{
	public readonly struct BattleTextValueResult
	{
		public bool Success { get; }

		public BattleTextValue Value { get; }

		public BattleTextErrorCode ErrorCode { get; }

		public string Message { get; }

		private BattleTextValueResult(bool success, BattleTextValue value, BattleTextErrorCode errorCode, string message)
		{
			Success = success;
			Value = value;
			ErrorCode = errorCode;
			Message = message;
		}

		public unsafe static BattleTextValueResult Ok(BattleTextValue value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return new BattleTextValueResult((byte)(1) != 0, value, (BattleTextErrorCode)(0), null);
				case 2:
					return BattleTextValueResult.Fail((BattleTextErrorCode)(7), (string)("参数没有有效的值类型。"));
				}
				num = ((((BattleTextValue*)((nint)(&value)))->Kind == BattleTextValueKind.Invalid) ? 2 : 0);
			}
		}

		public static BattleTextValueResult Fail(BattleTextErrorCode code, string message)
		{
			return new BattleTextValueResult((byte)(0) != 0, default, code, message);
		}
	}
}
