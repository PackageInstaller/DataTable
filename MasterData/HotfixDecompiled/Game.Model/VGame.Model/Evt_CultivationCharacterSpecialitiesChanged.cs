namespace VGame.Model
{
	public struct Evt_CultivationCharacterSpecialitiesChanged : ICultivationCharacterPropertyChangeEvt<CultivationCharacterSpecialityChangeInfo>
	{
		public int CmdID { get; set; }

		public List<CultivationCharacterSpecialityChangeInfo> ChangeInfos { get; set; }
	}
}
