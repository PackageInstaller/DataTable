namespace VGame.Mono
{
	public class AppConst
	{
		public static readonly string PersistPath = Application.persistentDataPath + "/";

		public static string PackagePath = Application.streamingAssetsPath + "/";

		public static string PackageABPath = Application.streamingAssetsPath + "/gas2/";

		public static string ConfigPath = PersistPath + "config/";

		public static string LogPath = PersistPath + "log/";

		public static string ResourcesPath = PersistPath + "gas2/";

		public static readonly string platformName = "android";

		public static readonly string HLAsmPathDev = PackagePath;

		public static readonly string HLAsmPath = PackagePath;

		public static bool IsPlaying => (byte)(1) != 0;
	}
}
