namespace VGame.Model
{
	public struct Evt_CultivationCharacterScheduleChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterScheduleChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterScheduleChangeInfo> ChangeInfos { get; set; }
	}
}
