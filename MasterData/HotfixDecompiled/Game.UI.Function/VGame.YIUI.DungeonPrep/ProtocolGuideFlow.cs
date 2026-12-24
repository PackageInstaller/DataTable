namespace VGame.YIUI.DungeonPrep
{
	public sealed class ProtocolGuideFlow : DungeonGuideFlow
	{
		public override void OnSummaryShown()
		{
			DungeonNewbieGuide.TryTrigger((3003201), (System.Action)(null), (((byte)(0))) != 0);
		}
	}
}
