namespace VGame.Battle.Model
{
	public sealed class BattleTurnDebugPerformPool
	{
		public int NextTurn;

		public bool HasScheduledTurn;

		public bool ScheduledIsPerform;

		public string ScheduledAction;

		public BattleTurnDebugPerformEntry Scheduled;

		public BattleTurnDebugPerformEntry Executing;

		public readonly List<BattleTurnDebugPerformEntry> Pending = new List<BattleTurnDebugPerformEntry>();
	}
}
