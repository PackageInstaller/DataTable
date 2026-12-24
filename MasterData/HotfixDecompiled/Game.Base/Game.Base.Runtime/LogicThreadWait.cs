namespace Game.Base.Runtime
{
	public static class LogicThreadWait
	{
		[ThreadStatic]
		private static ILogicThreadWait current;

		public static ILogicThreadWait Current
		{
			get
			{
				return current;
			}
			set
			{
				current = value;
			}
		}
	}
}
