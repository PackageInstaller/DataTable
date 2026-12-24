namespace VGame.Model
{
	public struct Evt_CultivationCharacterStatusesChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterStatusChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterStatusChangeInfo> ChangeInfos { get; set; }
	}
}
