namespace VGame.Battle.Model
{
	public sealed class BattleTurnDebugPerformEntry
	{
		public int RegId;

		public int UnitId;

		public int Side;

		public int Type;

		public string Name;

		public string Actor;

		public string Source;

		public int Priority;

		public int ConfigOwner;

		public int BoundTurn;

		public bool MustContinue;

		public bool ContinueRequested;

		public bool HasConfig;

		public bool BattlePoint;
	}
}
