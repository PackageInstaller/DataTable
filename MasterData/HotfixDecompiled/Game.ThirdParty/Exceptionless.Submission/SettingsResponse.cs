namespace Exceptionless.Submission
{
	public class SettingsResponse
	{
		internal static SettingsResponse NotModified { get; } = new SettingsResponse(success: false, null, -1, null, "Settings have not been modified.");

		internal static SettingsResponse InvalidConfig { get; } = new SettingsResponse(success: false, null, -1, null, "Invalid configuration settings.");

		internal static SettingsResponse InvalidClientConfig { get; } = new SettingsResponse(success: false, null, -1, null, "Invalid client configuration settings.");

		public bool Success { get; private set; }

		public SettingsDictionary Settings { get; private set; }

		public int SettingsVersion { get; private set; }

		public string Message { get; private set; }

		public Exception Exception { get; private set; }

		public SettingsResponse(bool success, SettingsDictionary settings = null, int settingsVersion = -1, Exception exception = null, string message = null)
		{
			Success = success;
			Settings = settings;
			SettingsVersion = settingsVersion;
			Exception = exception;
			Message = message;
		}
	}
}
