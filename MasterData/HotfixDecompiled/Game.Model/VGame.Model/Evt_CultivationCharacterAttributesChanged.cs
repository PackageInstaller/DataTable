namespace VGame.Model
{
	public struct Evt_CultivationCharacterAttributesChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterAttributeChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterAttributeChangeInfo> ChangeInfos { get; set; }
	}
}
