namespace VGame.Model
{
	public struct Evt_CultivationBubbleStoryChanged : ICultivationTeamPropertyChangeEvt<CultivationBubbleStoryChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationBubbleStoryChangeInfo ChangeInfo { get; set; }
	}
}
