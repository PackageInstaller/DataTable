namespace Game.Core
{
	public class GameOptions
	{
		public static bool EnableDebug = false;

		public static GameEnvironment VGameEnv = GameEnvironment.Pub;

		public static bool HasLauncherMinLogLevel = false;

		public static int LauncherMinLogLevel = 1;

		public static bool EnableAutoConnectHotupdateDebugServer = false;

		public static bool HasAutoConnectRelayServer = false;

		public static bool AutoConnectRelayServer = false;

		public static readonly List<string> RelayServerUrls = new List<string>();

		public static string RelayUserTag = string.Empty;

		public static string DbgGwToken = string.Empty;

		public static string DbgGwMk = string.Empty;

		public static bool ShowStoryId = false;

		public static bool ShowStoryIdImage = false;

		public static bool EnableAALoadDll = false;

		public static ulong WeGameGameId = 2002829uL;

		public static bool EnableWeGameLaunch = true;

		public static bool MSDKChaneEnvEnable = false;

		public static bool MSDKFormal = true;

		public const string MSDKFormalUrl = "https://itop.qq.com";

		public const string MSDKTestUrl = "https://hktest.itop.qq.com";

		public static bool EnableAutoConnectRelayServer
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(54))
				{
					return WrappersManagerImpl.GetPatch(54).__Gen_Wrap_32();
				}
				if (!HasAutoConnectRelayServer)
				{
					return EnableDebug;
				}
				return AutoConnectRelayServer;
			}
		}

		public static bool ReallyShowStoryId
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(55))
				{
					return WrappersManagerImpl.GetPatch(55).__Gen_Wrap_32();
				}
				if (!ShowStoryId)
				{
					return EnableDebug;
				}
				return true;
			}
		}

		public static event Action DbgGwCredentialChanged;

		public static void SetDbgGwCredential(string token, string mk)
		{
			if (WrappersManagerImpl.IsPatched(49))
			{
				WrappersManagerImpl.GetPatch(49).__Gen_Wrap_23(token, mk);
				return;
			}
			DbgGwToken = token ?? string.Empty;
			DbgGwMk = mk ?? string.Empty;
			DbgGwCredentialChanged?.Invoke();
		}
	}
}
