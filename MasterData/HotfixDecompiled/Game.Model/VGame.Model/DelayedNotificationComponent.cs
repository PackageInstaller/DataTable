namespace VGame.Model
{
	[ComponentOf(typeof(ResidentDomainComponent))]
	[SystemDomainResidentComponent]
	public class DelayedNotificationComponent : Entity, IAwake, IReset
	{
		public const long WatchdogTimeoutMs = 30000L;

		public HashSet<ENotificationScopeType> Scopes;

		public Dictionary<Type, Type> Handlers;

		public bool ScopeLocked;

		public ENotificationScopeType CurrentScope;

		public long Generation;

		public bool IsNotifying;

		public long LockToken;

		public long LockedAtMs;

		public string LastDispatched;

		public readonly Dictionary<int, MaxBinaryHeap<IDelayedNotificationData>> Notifications = new Dictionary<int, MaxBinaryHeap<IDelayedNotificationData>>();
	}
}
