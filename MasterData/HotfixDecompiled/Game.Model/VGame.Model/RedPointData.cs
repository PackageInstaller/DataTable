namespace VGame.Model
{
	public class RedPointData
	{
		public int RedPointId;

		public int RedFlag;

		public int Priority;

		public HashSet<int> SysList = new HashSet<int>();

		public long Ts;

		public ZoneRedPointTips RedTips;
	}
}
