namespace VGame.YIUI.BattleJumpText
{
	public static class BattleJumpTextDefine
	{
		public const string Show = "Show";

		public const float ShowDuration = 0.667f;

		public const string StartState = "Start";

		public const string LoopState = "Loop";

		public const string EndState = "End";

		public static int StartHash = Animator.StringToHash((string)("Start"));

		public static int LoopHash = Animator.StringToHash((string)("Loop"));

		public static int EndHash = Animator.StringToHash((string)("End"));
	}
}
