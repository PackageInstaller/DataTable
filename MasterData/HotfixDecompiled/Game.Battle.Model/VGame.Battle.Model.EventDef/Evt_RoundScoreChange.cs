namespace VGame.Battle.Model.EventDef
{
	public struct Evt_RoundScoreChange : IPassiveEventArg, IScriptEventArg
	{
		public TeamEntity Team;

		public int TeamId;

		public int oldSource;

		public int newSource;

		public int addSource;

		public int enemySource;
	}
}
