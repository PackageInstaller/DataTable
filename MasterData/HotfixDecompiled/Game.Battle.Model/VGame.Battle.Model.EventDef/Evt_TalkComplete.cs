namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TalkComplete
	{
		public Unit Target;

		public int TalkId;

		public bool Success;
	}
}
