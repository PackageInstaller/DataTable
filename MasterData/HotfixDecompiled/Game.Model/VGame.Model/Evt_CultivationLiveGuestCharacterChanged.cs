namespace VGame.Model
{
	public struct Evt_CultivationLiveGuestCharacterChanged : ICultivationTeamPropertyChangeEvt<CultivationLiveGuestCharacterChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationLiveGuestCharacterChangeInfo ChangeInfo { get; set; }
	}
}
