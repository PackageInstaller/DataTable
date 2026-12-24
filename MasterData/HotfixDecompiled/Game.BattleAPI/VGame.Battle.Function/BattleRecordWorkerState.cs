namespace VGame.Battle.Function
{
	internal sealed class BattleRecordWorkerState
	{
		public long LastFixedPulse;

		public long PendingFrames;

		public bool CompleteSubmitted;
	}
}
