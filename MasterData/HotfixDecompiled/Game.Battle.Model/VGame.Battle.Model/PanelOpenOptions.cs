namespace VGame.Battle.Model
{
	public struct PanelOpenOptions
	{
		public string PanelName;

		public object[] Parameters;

		public cfg.SysCommon.ESystemType RequiredUnlockedSystem;

		public bool SkipEnterStory;

		public bool IsValid => (string.IsNullOrWhiteSpace(PanelName) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
	}
}
