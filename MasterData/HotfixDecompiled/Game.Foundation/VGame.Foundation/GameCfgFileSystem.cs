namespace VGame.Foundation
{
	public static class GameCfgFileSystem
	{
		private static string ProjectRoot(string applicationDataPath)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					throw new ArgumentException("Application.dataPath 不能为空。", "applicationDataPath");
				case 1:
					return Path.GetFullPath(Path.Combine(applicationDataPath, ".."));
				}
				num = ((!string.IsNullOrWhiteSpace(applicationDataPath)) ? 1 : 2);
			}
		}

		public static string SourceRoot(string applicationDataPath)
		{
			return Path.Combine(GameCfgFileSystem.ProjectRoot((string)(applicationDataPath)), "GameCfg");
		}

		public static string SourcePath(string applicationDataPath, string path)
		{
			return GameCfgFileSystem.Combine((string)(GameCfgFileSystem.SourceRoot((string)(applicationDataPath))), (string)(GameCfgPath.Relative((string)(path))));
		}

		public static string StreamingAssetsPath(string applicationDataPath, string path)
		{
			return GameCfgFileSystem.Combine((string)(Path.Combine(applicationDataPath, "StreamingAssets")), (string)(GameCfgPath.Key((string)(path))));
		}

		private static string Combine(string root, string relative)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(relative))
					{
						return root;
					}
					break;
				case 0:
					return Path.GetFullPath(Path.Combine(root, relative.Replace((char)47, Path.DirectorySeparatorChar)));
				}
				num = 0;
			}
		}
	}
}
