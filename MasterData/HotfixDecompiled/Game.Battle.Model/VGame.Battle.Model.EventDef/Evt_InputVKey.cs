namespace VGame.Battle.Model.EventDef
{
	public struct Evt_InputVKey
	{
		public TeamEntity team;

		public int TeamId;

		public EInputKey key;

		public int[] args;

		public TSVector vector;

		public int extraInfo;

		public bool tap;
	}
}
