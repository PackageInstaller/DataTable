namespace VGame.Model
{
	public struct Evt_CultivationCharacterRelationToCharacterChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterRelationToCharacterChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterRelationToCharacterChangeInfo> ChangeInfos { get; set; }
	}
}
