namespace VGame.Model
{
	public struct Evt_CultivationNightHealingCharacterChanged : ICultivationTeamPropertyChangeEvt<CultivationNightHealingCharacterChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationNightHealingCharacterChangeInfo ChangeInfo { get; set; }
	}
}
