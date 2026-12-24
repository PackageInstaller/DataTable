namespace VGame.ModelView
{
	[ComponentOf(typeof(BattleViewWorldComponent))]
	public class BattleTurnResComponent : Entity, IAwake, IDestroy
	{
		public Dictionary<int, TurnResRound> Rounds;

		public Stack<TurnResRound> FreeRounds;

		public Queue<TurnResPending> Pending;

		public HashSet<string> KnownPaths;

		public Dictionary<string, TurnResPoolRequest> PoolRequests;

		public Dictionary<string, int> InFlight;

		public IBattleAheadReader Reader;

		public Dictionary<string, long> Needs;

		public List<string> UnreadyPaths;

		public HashSet<string> Missing;

		public List<string> FailBuf;

		public List<string> NeedBuf;

		public HashSet<string> OwnedPools;

		public HashSet<string> Cutscenes;

		public HashSet<string> Warmup;

		public List<string> DoneBuf;

		public List<int> Scratch;

		public Dictionary<string, int> BankRefs;

		public List<TurnResUse> OpenUses;

		public List<TurnResDone> DoneUses;

		public HashSet<object> OpenOwners;

		public Dictionary<string, TurnResRefCount> ScanRefs;

		public HashSet<string> ReleaseOnLoad;

		public HashSet<string> PreexistingPools;

		public HashSet<string> BankWaits;

		public bool BankWaitDirty;

		public Action<string> SoundRemoved;

		public bool CommonsPrefetched;

		public int PrefetchRound;

		public HashSet<int> HurtTemplates;

		public long ReplayedTick;

		public bool Finished;

		public bool BattleRestartPending;
	}
}
