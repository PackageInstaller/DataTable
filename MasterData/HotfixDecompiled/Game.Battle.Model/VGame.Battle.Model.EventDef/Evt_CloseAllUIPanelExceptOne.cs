namespace VGame.Battle.Model.EventDef
{
	public struct Evt_CloseAllUIPanelExceptOne(string panelName)
	{
		public string PanelName = panelName;
	}
}
