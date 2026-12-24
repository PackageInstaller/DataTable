namespace VGame.Battle.Model
{
	public readonly struct BattleWorkerStep(bool hasReliableResult, BattleWorkerResult reliableResult, BattleWorkerSnapshot snapshot, bool requestStop)
	{
		public bool HasReliableResult { get; } = hasReliableResult;

		public BattleWorkerResult ReliableResult { get; } = reliableResult;

		public BattleWorkerSnapshot Snapshot { get; } = snapshot;

		public bool RequestStop { get; } = requestStop;
	}
}
