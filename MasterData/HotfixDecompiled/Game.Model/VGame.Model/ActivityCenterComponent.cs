namespace VGame.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.ActivityCenter)]
	public class ActivityCenterComponent : Entity, IAwake, IReset
	{
		public Dictionary<int, ActivityData> ActivityMap = new Dictionary<int, ActivityData>();

		public List<ActivityData> SortedList = new List<ActivityData>();

		public int SelectedActId;

		public HashSet<int> SeenActIds = new HashSet<int>();

		public HashSet<int> PushedRedDotActIds = new HashSet<int>();

		public HashSet<int> ClosedRedDotActIds = new HashSet<int>();

		public int EntryRedDotCount = -1;

		public bool HasServerState;

		public HashSet<int> CompletedActIds = new HashSet<int>();

		public HashSet<int> UnavailableActIds = new HashSet<int>();

		public ETCancellationToken VtuberRedDotTimerToken;

		public long VtuberRedDotTimerTargetMs;

		public ETTask DetailRequestTail;
	}
}
