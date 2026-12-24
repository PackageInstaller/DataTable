namespace VGame.Battle.Model.EventDef
{
	[Serializable]
	public struct Evt_CloseUIPanel
	{
		public string PanelName;

		public int WindowCloseOption;
	}
}
