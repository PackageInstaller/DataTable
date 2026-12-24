namespace VGame.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.Dormitory)]
	public class DormitoryComponent : Entity, IAwake, IReset
	{
		public const string Module = "Dormitory";

		public Dictionary<int, DormitoryCharacterData> Characters = new Dictionary<int, DormitoryCharacterData>();

		public cfg.ip_character.IPCharacterEnum CurrentDormCharacter;

		public cfg.ip_character.IPCharacterEnum LobbyLiveCharacterIP;

		public HashSet<cfg.ip_character.IPCharacterEnum> PrevLiveCharacterIPs = new HashSet<cfg.ip_character.IPCharacterEnum>();

		public List<LobbyDisplaySlot> LobbyDisplayList = new List<LobbyDisplaySlot>();

		public LobbyDisplayRequest PendingLobbyDisplayRequest;

		public HashSet<int> ShownStoryAvatarIDs = new HashSet<int>();

		public HashSet<int> ReportingPersonalStoryIDs = new HashSet<int>();

		public Dictionary<int, StoryArchiveProgressData> PageProgressData = new Dictionary<int, StoryArchiveProgressData>();

		public Dictionary<int, ScriptUnlockData> ScriptUnlockDict = new Dictionary<int, ScriptUnlockData>();

		public Dictionary<int, ETTask> StoryCachePrefetchTasks = new Dictionary<int, ETTask>();

		public Dictionary<int, List<ETTask>> StoryPieceWaiters = new Dictionary<int, List<ETTask>>();
	}
}
