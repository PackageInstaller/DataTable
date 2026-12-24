namespace VGame.FunctionView
{
	public static class CultivationShow0Tracker
	{
		private const int LeaderPosition = 0;

		private static bool s_leaderPending;

		public static bool HasPending => s_leaderPending;

		internal static void Begin(int characterPosition)
		{
			if (characterPosition == 0)
			{
				switch (0)
				{
				}
				s_leaderPending = (byte)(1) != 0;
			}
		}

		internal static bool End(int characterPosition)
		{
			switch ((characterPosition != 0 || !s_leaderPending) ? 0 : 1)
			{
			default:
				return (byte)(0) != 0;
			case 1:
				s_leaderPending = (byte)(0) != 0;
				return (byte)(1) != 0;
			}
		}

		internal static void Clear()
		{
			s_leaderPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
