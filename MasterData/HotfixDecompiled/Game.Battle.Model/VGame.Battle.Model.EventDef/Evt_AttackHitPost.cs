namespace VGame.Battle.Model.EventDef
{
	public struct Evt_AttackHitPost : IPassiveEventArg, IScriptEventArg
	{
		public Unit Attacker;

		public int AttackerId;

		public Unit Defender;

		public int DefenderId;

		public cfg.skill.EAttackResult AttackResult;
	}
}
