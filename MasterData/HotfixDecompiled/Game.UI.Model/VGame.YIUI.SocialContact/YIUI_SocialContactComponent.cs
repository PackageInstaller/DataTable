namespace VGame.YIUI.SocialContact
{
	public class YIUI_SocialContactComponent : Entity, IAwake, IDestroy
	{
		public const int MAX_FRIEND_COUNT = 100;

		public const int PAGE_SIZE = 20;

		public const int MAX_LOCAL_CHAT_COUNT = 10;

		public const string CHAT_STORAGE_KEY_PREFIX = "SocialContact_Chat_";

		public List<ZoneFriendListItem> FriendList { get; set; }

		public List<ZoneFriendListItem> RequestList { get; set; }

		public List<ZoneFriendListItem> BlackList { get; set; }

		public int TotalFriendCount { get; set; }

		public int TotalRequestCount { get; set; }

		public int TotalBlackCount { get; set; }

		public ZoneFriendListItem CurrentChatFriend { get; set; }

		public Dictionary<ulong, List<ZoneChatInfoMsg>> ChatMessages { get; set; }

		public Dictionary<ulong, int> UnreadMessageCount { get; set; }
	}
}
