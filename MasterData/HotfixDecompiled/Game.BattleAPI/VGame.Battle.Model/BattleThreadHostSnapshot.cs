namespace VGame.Battle.Model
{
	public readonly struct BattleThreadHostSnapshot(BattleThreadHostState state, int workerThreadId, int inputCount, int outputCount, int inputPeak, int outputPeak, long submitted, long processed, long outputBackpressureCount, long outputBackpressureTimeoutCount, long droppedSnapshotCount, long stopTimeoutCount, string faultMessage, BattleWorkerSessionState sessionState = BattleWorkerSessionState.Idle, long activeSessionId = 0L, long lastDetachedSessionId = 0L, string sessionFaultMessage = null, long droppedStaleSessionCount = 0L)
	{
		public BattleThreadHostState State { get; } = state;

		public int WorkerThreadId { get; } = workerThreadId;

		public int InputCount { get; } = inputCount;

		public int OutputCount { get; } = outputCount;

		public int InputPeak { get; } = inputPeak;

		public int OutputPeak { get; } = outputPeak;

		public long Submitted { get; } = submitted;

		public long Processed { get; } = processed;

		public long OutputBackpressureCount { get; } = outputBackpressureCount;

		public long OutputBackpressureTimeoutCount { get; } = outputBackpressureTimeoutCount;

		public long DroppedSnapshotCount { get; } = droppedSnapshotCount;

		public long StopTimeoutCount { get; } = stopTimeoutCount;

		public string FaultMessage { get; } = faultMessage;

		public BattleWorkerSessionState SessionState { get; } = sessionState;

		public long ActiveSessionId { get; } = activeSessionId;

		public long LastDetachedSessionId { get; } = lastDetachedSessionId;

		public string SessionFaultMessage { get; } = sessionFaultMessage;

		public long DroppedStaleSessionCount { get; } = droppedStaleSessionCount;
	}
}
