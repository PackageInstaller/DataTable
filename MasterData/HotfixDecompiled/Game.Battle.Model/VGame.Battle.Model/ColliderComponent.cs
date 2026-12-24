namespace VGame.Battle.Model
{
	public class ColliderComponent : Entity, IAwake, ILateFixedUpdate, IBattleLogicComponent
	{
		public List<ColliderInfo> PreParryAttackColliders = new List<ColliderInfo>();

		public bool bHoldPreParryAttackColliders;

		public List<ColliderInfo> PreDodgeAttackColliders = new List<ColliderInfo>();

		public bool bHoldPreDodgeAttackColliders;

		public List<ColliderInfo> AttackColliders = new List<ColliderInfo>();

		public bool bHoldAttackColliders;

		public List<ColliderInfo> HurtColliders = new List<ColliderInfo>();

		public List<ColliderInfo> PerformAttackColliders = new List<ColliderInfo>();

		public List<ColliderInfo> FakeAttackColliders = new List<ColliderInfo>();

		public ColliderInfo AgainstCollider = new ColliderInfo();

		public Dictionary<EColliderCheckType, bool> bLastCollideHit = new Dictionary<EColliderCheckType, bool>();

		public ColliderInfo tempHurtCollider;

		public List<Unit> AttackedEnemies { get; } = new List<Unit>();

		public List<Unit> ParryAttackedEnemies { get; } = new List<Unit>();

		public List<Unit> DodgeAttackedEnemies { get; } = new List<Unit>();

		public List<Unit> FakeAttackedEnemies { get; } = new List<Unit>();

		public ColliderComponent()
		{
			ColliderInfo colliderInfo = new ColliderInfo();
			((ColliderInfo)(colliderInfo)).Center = (new TSVector(ExprUtility.Multiply((-1691519837), (0)), 1, ExprUtility.Multiply((-1691519837), (0))));
			((ColliderInfo)(colliderInfo)).Size = (new TSVector((FP)(1671585825), (FP)(2), (FP)(1671585825)));
			tempHurtCollider = colliderInfo;
			base..ctor();
		}
	}
}
