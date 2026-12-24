namespace VGame.Model
{
	public struct Evt_CultivationRatingChanged : ICultivationTeamPropertyChangeEvt<CultivationRatingChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationRatingChangeInfo ChangeInfo { get; set; }
	}
}
