namespace VGame.Battle.Model.EventDef
{
	public struct Evt_AfterTalkComplete
	{
		public Unit Target;

		public int TalkId;

		public bool Success;
	}
}
