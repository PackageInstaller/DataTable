namespace VGame.Model
{
	public struct Evt_CultivationScheduleWatchCharacterChanged : ICultivationTeamPropertyChangeEvt<CultivationScheduleWatchCharacterChangeInfo>
	{
		public int CmdID { get; set; }

		public CultivationScheduleWatchCharacterChangeInfo ChangeInfo { get; set; }
	}
}
