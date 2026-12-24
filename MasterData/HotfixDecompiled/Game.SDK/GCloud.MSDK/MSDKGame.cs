namespace GCloud.MSDK
{
	public class MSDKGame
	{
		public static event OnMSDKRetEventHandler<MSDKBaseRet> GameBaseRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setupAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string extra);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void showAchievementAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string extra);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void showLeaderBoardAdapter([MarshalAs(UnmanagedType.LPStr)] string board, [MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string extra);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setScoreAdapter([MarshalAs(UnmanagedType.LPStr)] string board, int score, [MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string extra);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void unlockAchievementAdapter([MarshalAs(UnmanagedType.LPStr)] string achieve, double count, [MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string extra);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void showChallengeAdapter([MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string extra);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void sendChallengeAdapter(int type, [MarshalAs(UnmanagedType.LPStr)] string challengeID, double count, [MarshalAs(UnmanagedType.LPStr)] string message, [MarshalAs(UnmanagedType.LPStr)] string channel, [MarshalAs(UnmanagedType.LPStr)] string extra);

		public static void Setup(string channel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("Setup channel=" + channel + " extra=" + extraJson);
				setupAdapter(channel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("Setup with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ShowAchievement(string channel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("ShowAchievement channel=" + channel + " extra=" + extraJson);
				showAchievementAdapter(channel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("ShowAchievement with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ShowLeaderBoard(string board, string channel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("ShowLeaderBoard board=" + board + " extraJson=" + extraJson);
				showLeaderBoardAdapter(board, channel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("ShowLeaderBoard with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetScore(string board, int score, string channel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("SetScore board=" + board + " score=" + score + " channel=" + channel + " extraJson=" + extraJson);
				setScoreAdapter(board, score, channel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetScore with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void UnlockAchievement(string achieve, double count, string channel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("UnlockAchievement board=" + achieve + " score=" + count + " channel=" + channel + " extraJson=" + extraJson);
				unlockAchievementAdapter(achieve, count, channel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("UnlockAchievement with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnGameRet(string json)
		{
			MSDKLog.Log("OnGameRet  json= " + json);
			if (GameBaseRetEvent != null)
			{
				MSDKBaseRet ret = new MSDKBaseRet(json);
				try
				{
					GameBaseRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GameBaseRetEvent !");
		}

		public static void GetAchievement(string channel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("GetAchievement channel=" + channel + " extra=" + extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetAchievement with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void GetLeaderBoard(string board, string channel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("GetLeaderBoard board=" + board + " extraJson=" + extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetLeaderBoard with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void ShowChallenge(string channel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("ShowChallenge channel=" + channel + " extra=" + extraJson);
				showChallengeAdapter(channel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("ShowChallenge with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SendChallenge(int type, string challengeID, double count, string message = "", string channel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("SendChallenge type=" + type + " challengeID=" + challengeID + " count=" + count + " message=" + message + " channel=" + channel + " extraJson=" + extraJson);
				sendChallengeAdapter(type, challengeID, count, message, channel, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SendChallenge with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetPresence(string channel = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("SetPresence channel=" + channel + " extra=" + extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetPresence with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}
	}
}
