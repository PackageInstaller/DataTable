namespace VGame.Battle.Model
{
	public sealed class BattleWorkerRuntimeContext
	{
		public BattleWorkerCancellation Cancellation { get; }

		public int WorkerThreadId { get; internal set; }

		public long SessionId { get; internal set; }

		public BattleWorkerRuntimeContext(BattleWorkerCancellation cancellation)
		{
			Cancellation = cancellation;
		}
	}
}
