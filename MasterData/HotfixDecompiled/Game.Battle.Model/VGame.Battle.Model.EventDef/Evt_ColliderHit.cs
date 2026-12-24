namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ColliderHit
	{
		public EColliderCheckType ColliderCheckType;

		public Unit Attacker;

		public int AttackerId;

		public Unit Defender;

		public int DefenderId;
	}
}
