namespace FrameSync.Server
{
	public class ServerConfig
	{
		public static string Namespace = "FrameSync.Server";

		internal static readonly string DefaultPath = "./ServerConfig.json";

		private static readonly MapList<int, ServerModuleInfo> MapServerModuleInfo = new MapList<int, ServerModuleInfo>();

		public static void Load(string path = null)
		{
			MapServerModuleInfo.Clear();
			if (string.IsNullOrEmpty(path))
			{
				path = DefaultPath;
			}
			ReadConfig(path);
		}

		public static ServerModuleInfo GetServerModuleInfo(int id)
		{
			if (MapServerModuleInfo.Count == 0)
			{
				ReadConfig(DefaultPath);
			}
			return MapServerModuleInfo[id];
		}

		public static void SetServerModuleInfo(ServerModuleInfo info)
		{
			MapServerModuleInfo[info.id] = info;
		}

		public static ServerModuleInfo[] GetServerModuleInfoList()
		{
			return MapServerModuleInfo.ToArray();
		}

		private static void ReadConfig(string path)
		{
			Debuger.Log();
			string json = FileUtils.ReadString(path);
			List<object> list = null;
			try
			{
				list = Json.Deserialize(json) as List<object>;
			}
			catch (Exception)
			{
				Debuger.LogError("文件加载失败：{0}", path);
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Dictionary<string, object> dictionary = list[i] as Dictionary<string, object>;
				ServerModuleInfo serverModuleInfo = new ServerModuleInfo();
				serverModuleInfo.id = (int)dictionary["id"];
				serverModuleInfo.name = (string)dictionary["name"];
				serverModuleInfo.assembly = (string)dictionary["assembly"];
				serverModuleInfo.ip = (string)dictionary["ip"];
				serverModuleInfo.port = (int)dictionary["port"];
				serverModuleInfo.auto = (bool)dictionary["auto"];
				MapServerModuleInfo.Add(serverModuleInfo.id, serverModuleInfo);
			}
		}
	}
}
