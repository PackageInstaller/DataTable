namespace VGame.Model
{
	public struct Evt_CultivationFansChanged : ICultivationTeamPropertyChangeEvt<CultivationFansChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationFansChangeInfo ChangeInfo { get; set; }
	}
}
