namespace VGame.YIUI.ReflectionCardInherit
{
	public sealed class ReflectionInheritScreenData
	{
		public ReflectionInheritSessionData Session;

		public int CurrentBagID;

		public List<ReflectionInheritEntryData> Candidates;

		public List<ReflectionInheritEntryData> Discard;

		public HashSet<string> UpgradeEntries;

		public int UsedCount;

		public int UsedScore;

		public bool Busy;
	}
}
