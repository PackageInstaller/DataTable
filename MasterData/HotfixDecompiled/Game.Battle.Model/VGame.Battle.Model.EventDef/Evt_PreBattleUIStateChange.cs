namespace VGame.Battle.Model.EventDef
{
	public struct Evt_PreBattleUIStateChange : IEventDispatcherArg
	{
		public EPreBattleState state;
	}
}
