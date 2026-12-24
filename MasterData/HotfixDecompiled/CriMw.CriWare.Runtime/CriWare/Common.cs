namespace CriWare
{
	public class Common
	{
		public struct CpuUsage
		{
			public float last;

			public float average;

			public float peak;
		}

		private const string scriptVersionString = "2.45.26";

		public const bool supportsCriFsInstaller = true;

		public const bool supportsCriFsWebInstaller = true;

		public const string pluginName = "cri_ware_unity";

		public const CallingConvention pluginCallingConvention = CallingConvention.Winapi;

		public const string engineName = "Unity";

		private static GameObject _managerObject;

		public static string streamingAssetsPath
		{
			get
			{
				if (Application.platform == RuntimePlatform.Android)
				{
					return "";
				}
				return Application.streamingAssetsPath;
			}
		}

		public static string installTargetPath => Application.persistentDataPath;

		public static string installCachePath => Caching.currentCacheForWriting.path;

		public static GameObject managerObject
		{
			get
			{
				if (_managerObject == null)
				{
					_managerObject = GameObject.Find("/CRIWARE");
					if (_managerObject == null)
					{
						_managerObject = new GameObject("CRIWARE");
					}
					UnityEngine.Object.DontDestroyOnLoad(_managerObject);
				}
				return _managerObject;
			}
		}

		public static bool IsStreamingAssetsPath(string path)
		{
			if (!Path.IsPathRooted(path))
			{
				return path.IndexOf(':') < 0;
			}
			return false;
		}

		public static string GetScriptVersionString()
		{
			return "2.45.26";
		}

		public static int GetBinaryVersionNumber()
		{
			return CRIWARE2C36F93C();
		}

		public static int GetRequiredBinaryVersionNumber()
		{
			return 38082304;
		}

		public static bool CheckBinaryVersionCompatibility()
		{
			if (GetBinaryVersionNumber() == GetRequiredBinaryVersionNumber())
			{
				return true;
			}
			UnityEngine.Debug.LogError("CRI runtime library is not compatible. Confirm the version number.");
			return false;
		}

		public static uint GetFsMemoryUsage()
		{
			return CriFsPlugin.CRIWARE25390A90();
		}

		public static uint GetAtomMemoryUsage()
		{
			return CriAtomPlugin.CRIWAREE93A8902();
		}

		public static uint GetManaMemoryUsage()
		{
			return CriManaPlugin.CRIWAREED53445E();
		}

		public static CpuUsage GetAtomCpuUsage()
		{
			return CriAtomPlugin.GetCpuUsage();
		}

		[DllImport("cri_ware_unity")]
		public static extern int CRIWARE2C36F93C();

		[DllImport("cri_ware_unity")]
		public static extern void criWareUnity_SetRenderingEventOffsetForMana(int offset);
	}
}
