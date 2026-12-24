namespace VGame.Model.Network
{
	public class ConnectorComponent : Entity, IAwake
	{
		public GCloudConnection conn;

		public int connectedID = -1;

		public Action<int, string> errFn;

		public bool ignore_disconnected = (byte)(1) != 0;

		public string mAccountPath;

		public System.Action succFn;

		public string VersionServerUrl = "tcp://183.61.39.230:8080";

		public string VersionTestAppId = "5";

		public string Url { get; set; } = "tcp://10.12.190.181:8062";
	}
}
