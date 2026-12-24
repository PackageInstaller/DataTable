namespace VGame.Model.Coach
{
	public class CoachPrivilegeData
	{
		public int ID;

		public int RequiredLevel;

		public int RequiredPoint;

		public bool IsEnabled;

		public CoachEvaluationPrivilegeBase Effect;

		public long NextEnableTimestamp;

		public int NeedCount;
	}
}
