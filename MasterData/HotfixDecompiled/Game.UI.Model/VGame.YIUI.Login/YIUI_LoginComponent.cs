namespace VGame.YIUI.Login
{
	[YIUIRetainedComponent]
	public class YIUI_LoginComponent : Entity, IAwake, IDestroy
	{
		public const string LoginServerID = "LOGIN_SERVER_ID";

		public const string LoginZoneID = "LOGIN_ZONE_ID";

		public IntPrefs ServerIDCache = new IntPrefs("LOGIN_SERVER_ID", null, 0);

		public IntPrefs ZoneIDCache = new IntPrefs("LOGIN_ZONE_ID", null, 0);

		public string ServerUrl;

		public Action SelectedServerChanged;

		public List<ServerItemInfo> RemoteServerList;
	}
}
