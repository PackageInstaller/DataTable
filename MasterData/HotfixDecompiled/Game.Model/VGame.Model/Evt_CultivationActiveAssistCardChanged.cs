namespace VGame.Model
{
	public struct Evt_CultivationActiveAssistCardChanged : ICultivationTeamPropertyChangeEvt<CultivationActiveAssistCardChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationActiveAssistCardChangeInfo ChangeInfo { get; set; }
	}
}
