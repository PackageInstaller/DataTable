namespace VGame.Battle.Model.EventDef
{
	public struct Evt_BattleTestInputAck
	{
		public long runId;

		public int sequence;

		public int teamId;

		public EBattleTestInputAction action;

		public EInputKey key;

		public bool accepted;
	}
}
