namespace VGame.Battle.Model
{
	public sealed class BattleThreadHostOptions
	{
		public int InputCapacity = 256;

		public int OutputCapacity = 256;

		public int IdleWaitMilliseconds = 2;

		public int OutputBackpressureTimeoutMilliseconds = 5000;

		public int StartTimeoutMilliseconds = 5000;

		public int StopTimeoutMilliseconds = 10000;

		public long AutonomousTickIntervalStopwatchTicks;

		public int AutonomousMaxCatchUpTicks = ExprUtility.Add((2018297415), (-2018297411));

		public string ThreadName = "BattleLogicWorker";

		public const string LivePveWorkerThreadName = "BattleLivePveWorker";
	}
}
