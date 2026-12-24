namespace LogTrack
{
	public static class BattleCallContext
	{
		public struct ContextScope(EBattleCallContext next) : IDisposable
		{
			private EBattleCallContext _prev = _current;

			public void Dispose()
			{
				_current = _prev;
			}
		}

		[ThreadStatic]
		private static EBattleCallContext _current;

		public static EBattleCallContext Current => _current;

		public static ContextScope Push(EBattleCallContext ctx)
		{
			return new ContextScope(ctx);
		}
	}
}
