namespace GCloud.MSDK
{
	public class MSDKFriend
	{
		public static event OnMSDKRetEventHandler<MSDKBaseRet> FriendRetEvent;

		public static event OnMSDKRetEventHandler<MSDKFriendRet> QuereyFriendEvent;

		[DllImport("MSDKUnityAdapter")]
		private static extern void sendMessageAdapter([MarshalAs(UnmanagedType.LPStr)] string infoJson, [MarshalAs(UnmanagedType.LPStr)] string channel);

		[DllImport("MSDKUnityAdapter")]
		private static extern void shareAdapter([MarshalAs(UnmanagedType.LPStr)] string infoJson, [MarshalAs(UnmanagedType.LPStr)] string channel);

		[DllImport("MSDKUnityAdapter")]
		private static extern void queryFriendsAdapter(int page, int count, bool isInGame, [MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string subChannel, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter")]
		private static extern void addFriendAdapter([MarshalAs(UnmanagedType.LPStr)] string infoJson, [MarshalAs(UnmanagedType.LPStr)] string channel);

		public static void SendMessage(MSDKFriendReqInfo info, string channel = "")
		{
			try
			{
				string text = info.ToString();
				MSDKLog.Log("SendMessage infoJson=" + text + " channel=" + channel);
				sendMessageAdapter(text, channel);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SendMessage with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void Share(MSDKFriendReqInfo info, string channel = "")
		{
			try
			{
				string text = info.ToString();
				MSDKLog.Log("Share infoJson=" + text + " channel=" + channel);
				shareAdapter(text, channel);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Share with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void AddFriend(MSDKFriendReqInfo info, string channel = "")
		{
			try
			{
				string text = info.ToString();
				MSDKLog.Log("AddFriend infoJson=" + text + " channel=" + channel);
				addFriendAdapter(text, channel);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("AddFriend with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void QueryFriends(int page = 0, int count = 0, bool isInGame = true, string channel = "", string subChannel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("QueryFriends page=" + page + " count=" + count + " isInGame=" + isInGame + " channel=" + channel + " subChannel=" + subChannel + " extraJson=" + extraJson);
				queryFriendsAdapter(page, count, isInGame, channel, subChannel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("QueryFriends with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnFriendMessage(string json)
		{
			MSDKLog.Log("OnFriendMessage json= " + json);
			if (FriendRetEvent != null)
			{
				MSDKBaseRet ret = new MSDKBaseRet(json);
				try
				{
					FriendRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for FriendRetEvent !");
		}

		internal static void OnFriendQueryFriend(string json)
		{
			MSDKLog.Log("OnFriendQueryFriend json= " + json);
			if (QuereyFriendEvent != null)
			{
				MSDKFriendRet ret = new MSDKFriendRet(json);
				try
				{
					QuereyFriendEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for QuereyFriendEvent !");
		}
	}
}
