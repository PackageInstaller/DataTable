namespace GUA
{
	public interface IFriendService
	{
		event OnResultHandler<GUABaseResult> FriendBaseEvents;

		event OnResultHandler<GUAFriendResult> QuereyFriendEvents;

		void SendMessage(GUAFriendReqInfo info, string channel = "");

		void Share(GUAFriendReqInfo info, string channel = "");

		void QueryFriends(int page = 0, int count = 0, bool isInGame = true, string channel = "", string subChannel = "", string extraJson = "");

		void AddFriend(GUAFriendReqInfo info, string channel = "");
	}
}
