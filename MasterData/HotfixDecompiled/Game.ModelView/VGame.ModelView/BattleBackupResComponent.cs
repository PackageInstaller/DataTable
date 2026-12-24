namespace VGame.ModelView
{
	public class BattleBackupResComponent : Entity, IAwake, IUpdate, IDestroy
	{
		public long SceneId;

		public bool SeenRealStart;

		public long OpeningLeaseId;

		public long SeenLogicSequence = -1;

		public bool Started;

		public bool Ready;

		public bool ResumeWhenReady;

		public IDisposable LineupHold;

		public bool Warned;

		public float WaitStart;

		public bool SpawnDirty;

		public int Loading;

		public long UiBlockSinceMs;

		public bool UiBlockShown;

		public bool UiBlockLineup;

		public long UiBlockLineupSinceMs;

		public readonly List<int> UiBlockedCharacterIds = new List<int>(4);

		public long SeenSequence;

		public readonly List<int> WaitingLogicIds = new List<int>(8);

		public readonly Queue<BattleLineupCommand> LineupCommands = new Queue<BattleLineupCommand>(4);

		public long LineupSentSequence = -1;

		public int SeenGeneration = -1;

		public readonly HashSet<int> SeenUnitIds = new HashSet<int>();

		public readonly Dictionary<int, int> CreatedUnits = new Dictionary<int, int>();

		public readonly HashSet<int> PostingCharacters = new HashSet<int>();

		public bool ShowLoadingMask { get; set; } = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
	}
}
