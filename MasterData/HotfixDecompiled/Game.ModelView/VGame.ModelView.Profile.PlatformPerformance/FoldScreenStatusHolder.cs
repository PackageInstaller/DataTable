namespace VGame.ModelView.Profile.PlatformPerformance
{
	public static class FoldScreenStatusHolder
	{
		private const int STATUS_UNKNOWN = -1;

		private const int STATUS_UNFOLDED = 0;

		private const int STATUS_HALF_FOLDED = 1;

		private const int STATUS_FOLDED = 2;

		private static int s_foldStatus = -1;

		private static bool s_hasReceivedEvent;

		public static bool IsFoldableDevice => s_hasReceivedEvent;

		public static bool IsUnfolded => ((!s_hasReceivedEvent) ? 2 : ((s_foldStatus == 0) ? 0 : 1)) switch
		{
			0 => (byte)(1) != 0, 
			2 => (byte)(0) != 0, 
			_ => s_foldStatus == ExprUtility.Xor((-2097817526), (-2097817525)), 
		};

		public static int RawFoldStatus => s_foldStatus;

		public static void SetFoldStatus(int status)
		{
			s_foldStatus = status;
			s_hasReceivedEvent = (byte)(1) != 0;
		}

		public static void MarkFoldable()
		{
			s_hasReceivedEvent = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}
	}
}
