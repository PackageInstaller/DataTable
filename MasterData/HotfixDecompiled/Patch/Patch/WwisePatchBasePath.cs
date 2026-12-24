namespace Patch
{
	public static class WwisePatchBasePath
	{
		private static readonly string[] s_trackedFiles = new string[3] { "Init.bnk", "init_audio.bnk", "init_audio.pck" };

		private static readonly HashSet<string> s_registered = new HashSet<string>();

		private static Dictionary<string, string> s_stamps;

		public static IReadOnlyCollection<string> RegisteredPaths
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(910))
				{
					return WrappersManagerImpl.GetPatch(910).__Gen_Wrap_169();
				}
				return s_registered;
			}
		}

		public static bool IsUnchangedSinceEngineInit(string fileName)
		{
			if (WrappersManagerImpl.IsPatched(911))
			{
				return WrappersManagerImpl.GetPatch(911).__Gen_Wrap_14(fileName);
			}
			if (s_stamps != null && s_stamps.TryGetValue(fileName, out var value))
			{
				return value == BuildStamp(fileName);
			}
			return false;
		}

		internal static void RegisterBeforeInitBank()
		{
			if (WrappersManagerImpl.IsPatched(913))
			{
				WrappersManagerImpl.GetPatch(913).__Gen_Wrap_17();
				return;
			}
			s_registered.Clear();
			s_stamps = null;
			if (!AkSoundEngine.IsInitialized())
			{
				return;
			}
			try
			{
				string path = Path.Combine(AkBasePathGetter.DefaultBasePath, AkBasePathGetter.GetPlatformName());
				if (TryAdd(Path.Combine(PatchPathLayout.HotUpdatePlatformRoot, path)) & TryAdd(Path.Combine(PatchPathLayout.PufferPlatformRoot, path)))
				{
					s_stamps = new Dictionary<string, string>();
					string[] array = s_trackedFiles;
					foreach (string text in array)
					{
						s_stamps[text] = BuildStamp(text);
					}
				}
			}
			catch (Exception ex)
			{
				s_stamps = null;
				UnityEngine.Debug.LogWarning("[WwisePatchBasePath] 注册热更 base path 异常: " + ex.Message);
			}
		}

		private static bool TryAdd(string path)
		{
			if (WrappersManagerImpl.IsPatched(914))
			{
				return WrappersManagerImpl.GetPatch(914).__Gen_Wrap_14(path);
			}
			if (!Directory.Exists(path))
			{
				return true;
			}
			AKRESULT aKRESULT = AkSoundEngine.AddBasePath(path);
			if (aKRESULT == AKRESULT.AK_Success)
			{
				s_registered.Add(path);
				UnityEngine.Debug.Log("[WwisePatchBasePath] AddBasePath: " + path);
				return true;
			}
			UnityEngine.Debug.LogWarning($"[WwisePatchBasePath] AddBasePath 未生效: {path}, {aKRESULT}");
			return false;
		}

		private static string BuildStamp(string fileName)
		{
			if (WrappersManagerImpl.IsPatched(912))
			{
				return WrappersManagerImpl.GetPatch(912).__Gen_Wrap_8(fileName);
			}
			string readPath = PatchPathLayout.GetReadPath(Path.Combine(AkBasePathGetter.DefaultBasePath, AkBasePathGetter.GetPlatformName(), fileName), isAABundle: false, considerStreamingAssets: false);
			if (string.IsNullOrEmpty(readPath))
			{
				return string.Empty;
			}
			FileInfo fileInfo = new FileInfo(readPath);
			return $"{readPath}|{fileInfo.Length}|{fileInfo.LastWriteTimeUtc.Ticks}";
		}
	}
}
