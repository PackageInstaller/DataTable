namespace VGame.Model
{
	public struct Evt_CultivationPointsChanged : ICultivationTeamPropertyChangeEvt<CultivationPointsChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationPointsChangeInfo ChangeInfo { get; set; }
	}
}
