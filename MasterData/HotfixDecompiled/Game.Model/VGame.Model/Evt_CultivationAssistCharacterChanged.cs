namespace VGame.Model
{
	public struct Evt_CultivationAssistCharacterChanged : ICultivationTeamPropertyChangeEvt<CultivationAssistCharacterChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationAssistCharacterChangeInfo ChangeInfo { get; set; }
	}
}
