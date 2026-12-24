namespace GCloud.MSDK
{
	public class MSDK
	{
		public const string LibName = "MSDKUnityAdapter";

		private static bool initialized;

		public static bool isDebug = true;

		public static event OnMSDKRetEventHandler<MSDKBaseRet> InitRetEvent;

		public static void Init()
		{
			if (!initialized)
			{
				initialized = true;
				if (isDebug)
				{
					MSDKLog.SetLevel(MSDKLog.Level.Log);
				}
				else
				{
					MSDKLog.SetLevel(MSDKLog.Level.Error);
				}
				MSDKMessageCenter.Instance.Init();
				MSDKCrash.InitCrash();
				MSDKLog.Log("MSDK initialed !");
			}
		}

		internal static void OnInitRet(string json)
		{
			MSDKLog.Log("OnInitRet json= " + json);
			if (InitRetEvent != null)
			{
				MSDKBaseRet ret = new MSDKBaseRet(json);
				try
				{
					InitRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError("OnInitRet failed：" + ex.StackTrace);
					return;
				}
			}
			MSDKLog.Log("No callback for InitRetEvent !");
		}
	}
}
