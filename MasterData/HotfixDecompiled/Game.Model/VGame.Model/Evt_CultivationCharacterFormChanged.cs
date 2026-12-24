namespace VGame.Model
{
	public struct Evt_CultivationCharacterFormChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterFormChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterFormChangeInfo> ChangeInfos { get; set; }
	}
}
