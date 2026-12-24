namespace VGame.ModelView
{
	public class PreBattleViewComponent : Entity, IAwake, IDestroy
	{
		public static string PreBattleGOPath = "SceneGo/BattleUI.prefab";

		public static string UnitBGPath = "SceneGo/CharacterUI.prefab";

		public static int PVPSelectBoardID = 10001;

		public GameObject PreBattleGo;

		public GameObject UnitBGGo;

		public AssetScopeBinder.LoaderLease StageLease;

		public AssetScopeBinder.LoaderLease PresentationLease;

		public HashSet<int> HasLoad = new HashSet<int>();

		public Dictionary<int, PVPBattleCharacterData> PVPSelectSlots = new Dictionary<int, PVPBattleCharacterData>();

		public List<PVPBattleCharacterData> PVPSelectCandidates = new List<PVPBattleCharacterData>();

		public HashSet<int> PVPSelectSpawned = new HashSet<int>();

		public bool IsFullWorldTickActive;

		public BattleSetupData PreviewSetup { get; } = new BattleSetupData();

		public long PresentationLeaseId => PresentationLease.LeaseId;

		public PreBattlePresentationAssets PresentationAssets { get; } = new PreBattlePresentationAssets();

		[fsHideInInspector]
		public EPreBattleState PreBattleState { get; set; } = (EPreBattleState)6;

		public bool IsLoadedUnit { get; set; }

		public bool IsShowing { get; set; }

		public bool IsShowingDetail { get; set; }

		public bool IsShowingScene { get; set; }
	}
}
