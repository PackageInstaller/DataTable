namespace VGame.YIUI.ActivityCenter
{
	public class DailyActivityTaskData
	{
		public int TaskId;

		public string Title;

		public string Icon;

		public int JumpId;

		public int Progress;

		public int Target;

		public EnumComRewardStatus State;

		public readonly int[] RewardItemIds = new int[2];

		public readonly int[] RewardCounts = new int[2];
	}
}
