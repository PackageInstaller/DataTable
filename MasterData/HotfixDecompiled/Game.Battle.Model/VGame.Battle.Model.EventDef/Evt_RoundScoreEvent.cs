namespace VGame.Battle.Model.EventDef
{
	public struct Evt_RoundScoreEvent
	{
		public TeamEntity team;

		public int TeamId;

		public bool isWinner;

		public cfg.passive.EScenePassiveUIType roundScoreChangeType;
	}
}
