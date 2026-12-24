namespace VGame.Battle.Model.EventDef
{
	public struct Evt_SetGoShowState : IBattleLogicEvent, ILogicThreadEvent
	{
		public Unit unit;

		public bool bShow;

		public bool IgnoreTS;

		public bool bIgnoreEff;
	}
}
