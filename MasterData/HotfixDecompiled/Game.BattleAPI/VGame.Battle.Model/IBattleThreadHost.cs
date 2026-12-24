namespace VGame.Battle.Model
{
	public interface IBattleThreadHost : IDisposable
	{
		BattleThreadHostState State { get; }

		Exception Fault { get; }

		BattleWorkerSessionState SessionState { get; }

		Exception SessionFault { get; }

		bool ExecutesOnCaller { get; }

		int QueuedInputCount { get; }

		bool Start();

		void RequestStop();

		bool Stop(int timeoutMilliseconds = -1);

		void AbandonWithoutDispose();

		bool TrySubmit(in BattleWorkerCommand command);

		bool TryReadOutput(out BattleWorkerResult result);

		void RunDueWork(bool runAutonomousTick);

		bool TryAcquireLatestSnapshot(out BattleSnapshotReadHandle<BattleWorkerSnapshot> handle);

		void NoteDroppedStaleSession();

		bool DetachSession(long sessionId, int timeoutMilliseconds = -1);

		bool AttachSession(IBattleWorkerKernel sessionKernel, long tickIntervalStopwatchTicks, out long sessionId, int timeoutMilliseconds = -1);

		void SetExternalPaused(bool paused);

		BattleThreadHostSnapshot CaptureStatus();
	}
}
