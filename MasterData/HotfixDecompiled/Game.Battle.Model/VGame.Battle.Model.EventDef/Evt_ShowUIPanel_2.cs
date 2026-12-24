namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ShowUIPanel<P1>
	{
		public string PanelName;

		public P1 p1;

		public int WindowOpenOption;
	}
}
