namespace VGame.Model.Coach
{
	public class ActivatePrivilegeInfo
	{
		public int PrivilegeID;

		public CoachEvaluationPrivilegeBase Effect;

		public long NextEnableTs;

		public int NeedCount;
	}
}
