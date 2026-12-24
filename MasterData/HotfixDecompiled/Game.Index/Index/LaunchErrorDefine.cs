namespace Index
{
	public class LaunchErrorDefine
	{
		public const string HotUpdateDllLoadFailed = "E_1001";

		public const string AotMetadataDllLoadFailed = "E_1002";

		public const string ClientEntryNotFound = "E_1003";

		public const string ClientEntryDllPostLoadFailed = "E_1004";

		public const string HotUpdateConfigMissing = "E_1005";

		public const string AotConfigMissing = "E_1006";

		public static readonly Dictionary<string, string> LaunchErrorMessagesDict = new Dictionary<string, string>
		{
			{ "E_1001", "热更程序集加载发生错误" },
			{ "E_1002", "AOT元数据程序集加载发生错误" },
			{ "E_1003", "客户端入口文件未找到" },
			{ "E_1004", "客户端入口文件加载失败" },
			{ "E_1005", "热更程序集配置文件丢失" },
			{ "E_1006", "AOT程序集配置文件丢失" }
		};
	}
}
