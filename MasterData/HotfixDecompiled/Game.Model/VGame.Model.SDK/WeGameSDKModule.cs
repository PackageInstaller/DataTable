namespace VGame.Model.SDK
{
	public class WeGameSDKModule : SDKModuleBase
	{
		public override string ModuleName => "WeGame";

		public ulong RailId => WeGameNative.GetRailId();

		public bool IsWeGameReady => WeGameNative.IsInitialized;

		public static bool UseAutoLogin => WeGameNative.IsInitialized;

		public override void Initialize(Scene scene)
		{
			((SDKModuleBase)(this)).Initialize((Scene)(scene));
		}

		public void RequestSessionTicket(Action<bool, string> callback)
		{
			if (callback != null)
			{
				switch (0)
				{
				}
				WeGameNative.RequestSessionTicket((Action<bool, string>)(callback));
			}
		}

		public void AutoLogin(Action<WeGameAccountInfo> callback)
		{
			if (callback != null)
			{
				switch (0)
				{
				}
				WeGameNative.AsyncAutoLogin((Action<WeGameAccountInfo>)(callback));
			}
		}

		public unsafe bool TryGetAccountInfo(out WeGameAccountInfo info)
		{
			return WeGameNative.GetAccountInfo(out info);
		}

		public bool ReportPlayerGameAction(string action, string status = "success", string ext = null)
		{
			return WeGameNative.ReportPlayerGameAction((string)(action), (string)(status), (string)(ext));
		}

		public bool ReportLogin(bool success = true, string ext = null)
		{
			return WeGameNative.ReportLogin(((success ? ((byte)1) : ((byte)0))) != 0, (string)(ext));
		}

		public bool ReportRegisterCharacter(bool success = true, string ext = null)
		{
			return WeGameNative.ReportRegisterCharacter(((success ? ((byte)1) : ((byte)0))) != 0, (string)(ext));
		}

		public bool ReportStartPlayingGame(bool success = true, string ext = null)
		{
			return WeGameNative.ReportStartPlayingGame(((success ? ((byte)1) : ((byte)0))) != 0, (string)(ext));
		}

		public override void Dispose()
		{
			((SDKModuleBase)(this)).Dispose();
		}
	}
}
