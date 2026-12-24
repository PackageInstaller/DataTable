namespace VGame.Battle.Model.EventDef
{
	public struct Evt_DefenderHitState : IEventDispatcherArg, IScriptEventArg
	{
		public cfg.action.EActionType HitState;

		public cfg.skill.EAttackResult AttackResult;

		public bool bHasRestGuild;
	}
}
