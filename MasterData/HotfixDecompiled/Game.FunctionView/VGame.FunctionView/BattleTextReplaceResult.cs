namespace VGame.FunctionView
{
	public readonly struct BattleTextReplaceResult
	{
		public unsafe bool Success
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((BattleTextReplaceResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Error == null;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((((BattleTextReplaceResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->Text == null) ? 1 : 0);
				}
			}
		}

		public string Text { get; }

		public BattleTextReplaceError Error { get; }

		internal BattleTextReplaceResult(string text, BattleTextReplaceError error)
		{
			Text = text;
			Error = error;
		}
	}
}
