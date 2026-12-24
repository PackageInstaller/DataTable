namespace VGame.Battle.Model
{
	internal interface IBattleSessionWorkerKernel : IBattleWorkerKernel, IDisposable, IBattleAutonomousWorkerKernel
	{
		BattleWorkerSessionState SessionState { get; }

		long ActiveSessionId { get; }

		long LastDetachedSessionId { get; }

		long AutonomousTickIntervalStopwatchTicks { get; }

		Exception SessionFault { get; }

		bool TryRequestAttach(IBattleWorkerKernel kernel, long tickIntervalStopwatchTicks, out long sessionId);

		bool WaitForAttach(long sessionId, int timeoutMilliseconds);

		bool RequestDetach(long sessionId);

		bool WaitForDetach(long sessionId, int timeoutMilliseconds);

		bool Accepts(in BattleWorkerCommand command);

		bool TryProcessTransition(out BattleWorkerResult result);
	}
}
