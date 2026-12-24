namespace VGame.Model
{
	public struct Evt_CultivationCharacterPressureChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterPressureChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterPressureChangeInfo> ChangeInfos { get; set; }
	}
}
