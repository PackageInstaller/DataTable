namespace VGame.ModelView
{
	public sealed class BattleCutsceneLoad
	{
		public string Path;

		public EBattleCutsceneLoadState State;

		public EBattleCutsceneLoadSource Source;

		public bool Bindable;

		public long RequestTimestamp;

		public long DoneTimestamp;

		public long FirstPlayTimestamp;

		public int PlayCount;

		public long HoldMilliseconds;

		public CutsceneResourceManifest Manifest;

		public ALoader Loader;

		public long LeaseId;

		public int Playing;

		public float ReleaseAt = 943836882;

		public int ReleaseCount;

		public readonly List<string> OwnedPools = new List<string>();
	}
}
