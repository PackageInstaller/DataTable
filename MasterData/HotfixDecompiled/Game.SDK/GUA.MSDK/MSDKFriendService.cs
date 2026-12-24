namespace GUA.MSDK
{
	public class MSDKFriendService : IFriendService
	{
		public static readonly MSDKFriendService Instance = new MSDKFriendService();

		public event OnResultHandler<GUABaseResult> FriendBaseEvents;

		public event OnResultHandler<GUAFriendResult> QuereyFriendEvents;

		private MSDKFriendService()
		{
			MSDKFriend.FriendRetEvent += OnGUAFriendMessage;
			MSDKFriend.QuereyFriendEvent += OnGUAFriendQueryFriend;
		}

		public void SendMessage(GUAFriendReqInfo info, string channel = "")
		{
			MSDKFriend.SendMessage(DataConverter.ConvertToMSDK(info), channel);
		}

		public void Share(GUAFriendReqInfo info, string channel = "")
		{
			MSDKFriend.Share(DataConverter.ConvertToMSDK(info), channel);
		}

		public void QueryFriends(int page = 0, int count = 0, bool isInGame = true, string channel = "", string subChannel = "", string extraJson = "")
		{
			MSDKFriend.QueryFriends(page, count, isInGame, channel, subChannel, extraJson);
		}

		public void AddFriend(GUAFriendReqInfo info, string channel = "")
		{
			MSDKFriend.AddFriend(DataConverter.ConvertToMSDK(info), channel);
		}

		private void OnGUAFriendMessage(MSDKBaseRet msdkRet)
		{
			GUABaseResult gUABaseResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUAFriendMessage json= " + gUABaseResult);
			if (FriendBaseEvents != null)
			{
				try
				{
					FriendBaseEvents(gUABaseResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUAFriendRetEvent !");
		}

		private void OnGUAFriendQueryFriend(MSDKFriendRet msdkRet)
		{
			GUAFriendResult gUAFriendResult = DataConverter.ConvertToGUA(msdkRet);
			MSDKLog.Log("OnGUAFriendQueryFriend json= " + gUAFriendResult);
			if (QuereyFriendEvents != null)
			{
				try
				{
					QuereyFriendEvents(gUAFriendResult);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GUAQuereyFriendEvent !");
		}
	}
}
