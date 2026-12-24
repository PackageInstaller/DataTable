namespace VGame.Battle.Model
{
	public static class BattleCharacterLoads
	{
		[StaticField]
		public static int Generation;

		[StaticField]
		public static long OwnerSceneId;

		[StaticField]
		public static bool Split;

		[StaticField]
		public static bool DeferCombatRes;

		[StaticField]
		public static bool BackgroundCombatRes;

		[StaticField]
		public static readonly BattleResContext Context = new BattleResContext();

		[StaticField]
		public static readonly Dictionary<int, BattleCharacterLoad> Entries = new Dictionary<int, BattleCharacterLoad>();

		[StaticField]
		public static readonly List<BattleCharacterLoad> Loads = new List<BattleCharacterLoad>();

		[StaticField]
		public static readonly HashSet<int> CombatDataWaiting = new HashSet<int>();

		[StaticField]
		public static readonly Dictionary<int, int> LogicCopies = new Dictionary<int, int>();
	}
}
