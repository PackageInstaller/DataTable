namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ShowUIPanel<P1, P2, P3, P4, P5>
	{
		public string PanelName;

		public P1 p1;

		public P2 p2;

		public P3 p3;

		public P4 p4;

		public P5 p5;

		public int WindowOpenOption;
	}
}
