namespace VGame.Model
{
	public struct Evt_CultivationCharacterScheduleLockChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterScheduleLockChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterScheduleLockChangeInfo> ChangeInfos { get; set; }
	}
}
