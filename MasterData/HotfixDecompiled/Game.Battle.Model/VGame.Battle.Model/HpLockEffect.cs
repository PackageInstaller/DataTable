namespace VGame.Battle.Model
{
	public class HpLockEffect
	{
		public int Id;

		public object Source;

		public EntityRef<Unit> SourceUnit;

		public bool IsPercent;

		public FP Value;

		public FP RemainAp;

		public bool ApStarted;
	}
}
