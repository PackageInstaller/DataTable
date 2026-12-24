namespace VGame.Battle.Model.EventDef
{
	public struct Evt_SetTacticToStage
	{
		public TeamEntity team;

		public int idx;

		public int slotType;

		public int targetIdx;
	}
}
