namespace VGame.YIUI.Phone
{
	public class YIUI_PhoneComponent : Entity, IAwake, IDestroy
	{
		public static readonly float ShowEndOrLineDelay = -1719887780;

		public static readonly float PhoneFinishAllowClosePhoneDelay = ShowEndOrLineDelay + 1671585825;

		public bool IsReminderAgain;

		public HashSet<ulong> PendingSeenChangeMsgIds = new HashSet<ulong>();

		public Dictionary<int, List<ChatOptionItemData>> DirectoryIdChatOptionsDic = new Dictionary<int, List<ChatOptionItemData>>();

		public List<ChatItemData> currnetChatItemDataList = new List<ChatItemData>();

		public List<FriendItemData> friendItemDataList = new List<FriendItemData>();

		public int FriendListScriptId;

		public bool FriendListReviewing;

		public bool FriendListContextInited;

		public BindableProperty<WaitForMsgData> WaitMsgTimeProperty = new BindableProperty<WaitForMsgData>();

		public BindableProperty<bool> HasRedPoint = new BindableProperty<bool>((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);

		public BindableProperty<EPhonePanelViewEnum> CurrentView = new BindableProperty<EPhonePanelViewEnum>((EPhonePanelViewEnum)(1));

		public HashSet<int> NewStoryDirectorys = new HashSet<int>();

		public bool FriendListChange;

		public bool HasShowOption;

		public bool IsOpen;

		public Dictionary<int, List<int>> RuntimeGroupStaticMembers = new Dictionary<int, List<int>>();

		public Dictionary<int, List<int>> RuntimeGroupDynamicMembers = new Dictionary<int, List<int>>();

		public Dictionary<int, List<int>> TeamGroupMemberSnapshot = new Dictionary<int, List<int>>();

		public PhoneGroupRuntimeSnapshot ReviewGroupRuntimeSnapshot;

		public int startHash { get; private set; } = Animator.StringToHash((string)("Emote_Camera_Start_Phone02"));

		public int endHash { get; private set; } = Animator.StringToHash((string)("Emote_Camera_End_Phone02"));

		public BindableProperty<ChatItemData> NewMsgProperty { get; set; } = new BindableProperty<ChatItemData>();

		public BindableProperty<int> OptionSelectIdx { get; set; } = new BindableProperty<int>(-1);

		public BindableProperty<ChatInfo> ChatInfoProperty { get; set; } = new BindableProperty<ChatInfo>();

		public BindableProperty<ChatItemData> LinkPreviewProperty { get; set; } = new BindableProperty<ChatItemData>();

		public BindableProperty<ChatItemData> MsgChangeProperty { get; set; } = new BindableProperty<ChatItemData>();
	}
}
