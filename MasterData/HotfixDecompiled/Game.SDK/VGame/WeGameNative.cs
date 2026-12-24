namespace VGame
{
	public static class WeGameNative
	{
		public static bool IsInitialized { get; private set; }

		public static event Action OnPlatformQuitRequested;

		public static bool Initialize(ulong gameId)
		{
			return true;
		}

		public static void FireEvents()
		{
		}

		public static void Shutdown()
		{
		}

		public static ulong GetRailId()
		{
			return 0uL;
		}

		public static void RequestSessionTicket(Action<bool, string> callback)
		{
			callback?.Invoke(arg1: false, null);
		}

		public static void AsyncAutoLogin(Action<WeGameAccountInfo> callback)
		{
			callback?.Invoke(WeGameAccountInfo.Fail(1099001u, "rail not available"));
		}

		public static bool GetAccountInfo(out WeGameAccountInfo info)
		{
			info = null;
			return false;
		}

		public static bool ReportPlayerGameAction(string action, string status, string ext)
		{
			return false;
		}

		public static bool ReportLogin(bool success, string ext = null)
		{
			return ReportPlayerGameAction("rail_player_login", success ? "success" : "failure", ext);
		}

		public static bool ReportRegisterCharacter(bool success, string ext = null)
		{
			return ReportPlayerGameAction("rail_register_character", success ? "success" : "failure", ext);
		}

		public static bool ReportStartPlayingGame(bool success, string ext = null)
		{
			return ReportPlayerGameAction("rail_start_playing_game", success ? "success" : "failure", ext);
		}

		public static void ShowInitFailedDialog()
		{
		}
	}
}
