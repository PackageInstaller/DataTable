namespace VGame.Model
{
	public struct Evt_CultivationCharacterLeaderChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterLeaderChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterLeaderChangeInfo> ChangeInfos { get; set; }
	}
}
