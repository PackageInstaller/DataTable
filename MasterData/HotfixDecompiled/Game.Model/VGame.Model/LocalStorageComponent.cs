namespace VGame.Model
{
	[ComponentOf(typeof(ResidentDomainComponent))]
	[SystemDomainResidentComponent]
	public class LocalStorageComponent : Entity, IAwake, IDestroy, IReset
	{
		public const string LocalStorageRoot = "Storage";

		public const string GlobalPrefsFile = "GlobalPrefs.dat";

		public const string GlobalPrefsWal = "GlobalPrefs.wal";

		public const string AccountPrefsFile = "AccountPrefs.dat";

		public const string AccountPrefsWal = "AccountPrefs.wal";

		public const string SystemDataFolder = "Systems";

		public const int WalFlushThreshold = 1024;

		public const int WalHeaderSize = 8;

		public const byte WalOpSet = 0;

		public const byte WalOpDelete = 1;

		public const long FlushIntervalMs = 300000L;

		public Dictionary<string, LocalStorageUnit> GlobalPrefsCache;

		public Dictionary<string, LocalStorageUnit> AccountPrefsCache;

		public ulong CurrentUid;

		public bool IsGlobalPrefsDirty;

		public bool IsAccountPrefsDirty;

		public FileStream GlobalWalStream;

		public FileStream AccountWalStream;

		public long GlobalFlushTimerId;

		public long AccountFlushTimerId;
	}
}
