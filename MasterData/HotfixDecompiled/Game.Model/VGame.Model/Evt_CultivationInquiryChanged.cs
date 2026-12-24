namespace VGame.Model
{
	public struct Evt_CultivationInquiryChanged : ICultivationTeamPropertyChangeEvt<CultivationInquiryChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationInquiryChangeInfo ChangeInfo { get; set; }
	}
}
