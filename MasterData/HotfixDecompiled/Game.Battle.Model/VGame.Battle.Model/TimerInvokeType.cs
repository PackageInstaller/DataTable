namespace VGame.Battle.Model
{
	[UniqueId(100, 10000)]
	public static class TimerInvokeType
	{
		public const int WaitTimer = 100;

		public const int SessionIdleChecker = 101;

		public const int ActorLocationSenderChecker = 102;

		public const int ActorMessageSenderChecker = 103;

		public const int MoveTimer = 201;

		public const int AITimer = 202;

		public const int SessionAcceptTimeout = 203;

		public const int UniFlowNodeTimer = 204;

		public const int LocalStorageFlush = 205;

		public const int LocalStorageAccountFlush = 206;
	}
}
