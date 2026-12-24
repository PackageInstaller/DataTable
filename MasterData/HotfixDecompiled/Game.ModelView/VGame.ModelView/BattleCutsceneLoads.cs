namespace VGame.ModelView
{
	public static class BattleCutsceneLoads
	{
		[StaticField]
		public static bool Enabled;

		[StaticField]
		public static int Generation;

		[StaticField]
		public static bool Fallback;

		[StaticField]
		public static int Loading;

		[StaticField]
		public static readonly Dictionary<string, BattleCutsceneLoad> Entries = new Dictionary<string, BattleCutsceneLoad>(StringComparer.Ordinal);

		[StaticField]
		public static readonly Queue<string> Waiting = new Queue<string>();

		[StaticField]
		public static int RequestScan;

		[StaticField]
		public static int RequestFallback;

		[StaticField]
		public static int RequestPlay;

		[StaticField]
		public static int FailCount;

		[StaticField]
		public static int PlayCount;

		[StaticField]
		public static int PlayReady;

		[StaticField]
		public static int PlayWaited;

		[StaticField]
		public static int PlaySkipped;

		[StaticField]
		public static int PlayFinishTimeout;

		[StaticField]
		public static int ReleaseTotal;

		[StaticField]
		public static readonly List<BattleCutsceneLoad> Releasing = new List<BattleCutsceneLoad>();
	}
}
