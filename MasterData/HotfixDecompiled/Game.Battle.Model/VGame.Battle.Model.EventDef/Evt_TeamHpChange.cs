namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TeamHpChange : IPassiveEventArg, IScriptEventArg
	{
		public TeamEntity team;

		public int TeamId;

		public int OldHp;

		public int Hp;

		public int Hp_Max;
	}
}
