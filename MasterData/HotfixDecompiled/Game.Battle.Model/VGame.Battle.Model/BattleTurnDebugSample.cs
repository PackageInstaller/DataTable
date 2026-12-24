namespace VGame.Battle.Model
{
	public sealed class BattleTurnDebugSample
	{
		public bool Valid;

		public int Frame;

		public int Turn;

		public FP Distance;

		public readonly List<BattleTurnDebugUnit> Units = new List<BattleTurnDebugUnit>();

		public BattleTurnDebugPerformPool Pool;
	}
}
