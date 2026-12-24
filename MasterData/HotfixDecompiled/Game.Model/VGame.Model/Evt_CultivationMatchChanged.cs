namespace VGame.Model
{
	public struct Evt_CultivationMatchChanged : ICultivationTeamPropertyChangeEvt<CultivationMatchChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationMatchChangeInfo ChangeInfo { get; set; }
	}
}
