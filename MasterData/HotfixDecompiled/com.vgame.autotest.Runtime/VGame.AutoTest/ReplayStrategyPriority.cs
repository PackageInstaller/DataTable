namespace VGame.AutoTest
{
	public static class ReplayStrategyPriority
	{
		public const int SceneGate = 10;

		public const int SendDrain = 20;

		public const int AnimationLockGate = 28;

		public const int DialogueAdvance = 30;

		public const int FakeSuccessFallback = 50;

		public const int PeekAhead = 60;

		public const int RetryTimeout = 90;
	}
}
