namespace VGame.Battle.Model.EventDef
{
	public struct Evt_BattleBGM
	{
		public int dungeonID;

		public List<cfg.battle_point_event.EBPTag> stageTypeList;

		public SignalStateType signalState;
	}
}
