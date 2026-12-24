namespace VGame.Battle.Model.EventDef
{
	public struct Evt_TacticUIView
	{
		public TeamEntity team;

		public int TeamId;

		public int teamNum;

		public int maxNum;

		public int curNum;

		public string text;

		public string anim;

		public cfg.passive.ETacticUIType type;
	}
}
