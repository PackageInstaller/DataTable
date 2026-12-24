namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ShowUIPanel<P1, P2>
	{
		public string PanelName;

		public P1 p1;

		public P2 p2;

		public int WindowOpenOption;
	}
}
