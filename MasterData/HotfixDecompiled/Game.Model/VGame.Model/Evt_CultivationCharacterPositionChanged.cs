namespace VGame.Model
{
	public struct Evt_CultivationCharacterPositionChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterPositionChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterPositionChangeInfo> ChangeInfos { get; set; }
	}
}
