namespace VGame.Model
{
	public struct Evt_CultivationCharacterRelationToPlayerChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterRelationToPlayerChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterRelationToPlayerChangeInfo> ChangeInfos { get; set; }
	}
}
