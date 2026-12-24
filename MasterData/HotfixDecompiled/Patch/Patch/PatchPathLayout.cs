namespace Patch
{
	public static class PatchPathLayout
	{
		public static bool EnableLoadLog;

		public const string RootDirName = "ResUpdate";

		public const string DownloadDirName = "_download";

		public const string SuccessFileName = ".success";

		public const string CatalogFileName = "catalog.json";

		public const string PatchCatalogFileName = "catalog_patch.json";

		public const string GmTempDirName = "gm_temp";

		private static string s_persistentDataPath;

		private static string s_streamingAssetsPath;

		private static string s_dataRootPath;

		public const string HotUpdateDllDirName = "ae4c7e11acc1d072a82a20d9a181bd7f";

		public const string HotUpdateDllTempDirName = "ae4c7e11acc1d072a82a20d9a181bd7fTemp";

		public const string HotUpdateDllRelDir = "ae4c7e11acc1d072a82a20d9a181bd7f/";

		private const string LegacyHotUpdateDllDirName = "HotUpdateDll";

		public const string PufferRootDirName = "ResPuffer";

		private static AndroidJavaObject s_androidAssetManager;

		public static string PlatformDir
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(154))
				{
					return WrappersManagerImpl.GetPatch(154).__Gen_Wrap_19();
				}
				return HotUpdateDirNames.PlatformDir;
			}
		}

		public static string PersistentDataPath
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(113))
				{
					return WrappersManagerImpl.GetPatch(113).__Gen_Wrap_19();
				}
				if (s_persistentDataPath == null)
				{
					s_persistentDataPath = Application.persistentDataPath;
				}
				return s_persistentDataPath;
			}
		}

		public static string DataRootPath
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(47))
				{
					return WrappersManagerImpl.GetPatch(47).__Gen_Wrap_19();
				}
				if (s_dataRootPath == null)
				{
					s_dataRootPath = Application.persistentDataPath;
					if (!string.IsNullOrEmpty(s_dataRootPath))
					{
						s_dataRootPath = s_dataRootPath.Replace('\\', '/');
					}
				}
				return s_dataRootPath;
			}
		}

		public static string StreamingAssetsPath
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(410))
				{
					return WrappersManagerImpl.GetPatch(410).__Gen_Wrap_19();
				}
				if (s_streamingAssetsPath == null)
				{
					s_streamingAssetsPath = Application.streamingAssetsPath;
				}
				return s_streamingAssetsPath;
			}
		}

		public static string GameCfgDirName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(420))
				{
					return WrappersManagerImpl.GetPatch(420).__Gen_Wrap_19();
				}
				return "GameCfg/".TrimEnd('/');
			}
		}

		public static string GameCfgTempDirName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(419))
				{
					return WrappersManagerImpl.GetPatch(419).__Gen_Wrap_19();
				}
				return GameCfgDirName + "Temp";
			}
		}

		public static string Root
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(56))
				{
					return WrappersManagerImpl.GetPatch(56).__Gen_Wrap_19();
				}
				return Path.Combine(DataRootPath, "ResUpdate");
			}
		}

		public static string AppVersionRoot
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(158))
				{
					return WrappersManagerImpl.GetPatch(158).__Gen_Wrap_19();
				}
				return Path.Combine(Root, SanitizeVersion(VersionManager.AppVersion));
			}
		}

		public static string Download
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(434))
				{
					return WrappersManagerImpl.GetPatch(434).__Gen_Wrap_19();
				}
				return Path.Combine(AppVersionRoot, "_download");
			}
		}

		public static string DownloadPlatform
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(433))
				{
					return WrappersManagerImpl.GetPatch(433).__Gen_Wrap_19();
				}
				return Path.Combine(Download, PlatformDir);
			}
		}

		public static string DownloadCatalog
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(679))
				{
					return WrappersManagerImpl.GetPatch(679).__Gen_Wrap_19();
				}
				return Path.Combine(Download, "catalog.json");
			}
		}

		public static string DownloadManifest
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(680))
				{
					return WrappersManagerImpl.GetPatch(680).__Gen_Wrap_19();
				}
				return Path.Combine(DownloadPlatform, "binary_diff_manifest.json");
			}
		}

		public static string CurrentResDir
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(684))
				{
					return WrappersManagerImpl.GetPatch(684).__Gen_Wrap_19();
				}
				return ResVersionDir(VersionManager.Instance.ResVersion);
			}
		}

		public static string CurrentResPlatform
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(633))
				{
					return WrappersManagerImpl.GetPatch(633).__Gen_Wrap_19();
				}
				return ResVersionPlatform(VersionManager.Instance.ResVersion);
			}
		}

		public static string CurrentResCatalog
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(685))
				{
					return WrappersManagerImpl.GetPatch(685).__Gen_Wrap_19();
				}
				return ResVersionCatalog(VersionManager.Instance.ResVersion);
			}
		}

		public static string ReadResDir
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(157))
				{
					return WrappersManagerImpl.GetPatch(157).__Gen_Wrap_19();
				}
				return AppVersionRoot;
			}
		}

		public static string ReadResPlatform
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(156))
				{
					return WrappersManagerImpl.GetPatch(156).__Gen_Wrap_19();
				}
				return Path.Combine(ReadResDir, PlatformDir);
			}
		}

		public static string PufferRoot
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(46))
				{
					return WrappersManagerImpl.GetPatch(46).__Gen_Wrap_19();
				}
				return Path.Combine(DataRootPath, "ResPuffer");
			}
		}

		public static string PufferReadResDir
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(151))
				{
					return WrappersManagerImpl.GetPatch(151).__Gen_Wrap_19();
				}
				return Path.Combine(PufferRoot, SanitizeVersion(VersionManager.AppVersion));
			}
		}

		public static string PufferPlatformRoot
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(150))
				{
					return WrappersManagerImpl.GetPatch(150).__Gen_Wrap_19();
				}
				return Path.Combine(PufferReadResDir, PlatformDir);
			}
		}

		public static string PufferDownloadRelDir
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(585))
				{
					return WrappersManagerImpl.GetPatch(585).__Gen_Wrap_19();
				}
				return "ResPuffer/" + SanitizeVersion(VersionManager.AppVersion) + "/";
			}
		}

		public static string IFixRoot
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(210))
				{
					return WrappersManagerImpl.GetPatch(210).__Gen_Wrap_19();
				}
				return Path.Combine(PufferRoot, "IFix");
			}
		}

		public static string IFixPlatformRoot
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(209))
				{
					return WrappersManagerImpl.GetPatch(209).__Gen_Wrap_19();
				}
				return Path.Combine(IFixRoot, PlatformDir);
			}
		}

		public static string HotUpdatePlatformRoot
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(155))
				{
					return WrappersManagerImpl.GetPatch(155).__Gen_Wrap_19();
				}
				return ReadResPlatform;
			}
		}

		private static void LoadLog(string msg)
		{
			if (WrappersManagerImpl.IsPatched(409))
			{
				WrappersManagerImpl.GetPatch(409).__Gen_Wrap_4(msg);
			}
			else if (EnableLoadLog)
			{
				PatchLog.Info(msg);
			}
		}

		private static bool IsDirWritable(string dir)
		{
			if (WrappersManagerImpl.IsPatched(677))
			{
				return WrappersManagerImpl.GetPatch(677).__Gen_Wrap_14(dir);
			}
			try
			{
				if (!Directory.Exists(dir))
				{
					Directory.CreateDirectory(dir);
				}
				string path = Path.Combine(dir, ".write_probe_" + Guid.NewGuid().ToString("N"));
				File.WriteAllText(path, "1");
				File.Delete(path);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public static void Init()
		{
			if (WrappersManagerImpl.IsPatched(413))
			{
				WrappersManagerImpl.GetPatch(413).__Gen_Wrap_17();
				return;
			}
			s_persistentDataPath = Application.persistentDataPath;
			s_streamingAssetsPath = Application.streamingAssetsPath;
			_ = DataRootPath;
		}

		public static void MigrateLatestAppVersionDir()
		{
			if (WrappersManagerImpl.IsPatched(414))
			{
				WrappersManagerImpl.GetPatch(414).__Gen_Wrap_17();
				return;
			}
			if (!Directory.Exists(AppVersionRoot))
			{
				TryDeleteDir(IFixRoot, "IFix patch (appVersion changed)");
			}
			string curAppVer = SanitizeVersion(VersionManager.AppVersion);
			MigrateLatestAppVersionDirIn(Root, curAppVer, "ResUpdate");
		}

		private static void MigrateLatestAppVersionDirIn(string root, string curAppVer, string tag)
		{
			if (WrappersManagerImpl.IsPatched(416))
			{
				WrappersManagerImpl.GetPatch(416).__Gen_Wrap_63(root, curAppVer, tag);
				return;
			}
			try
			{
				if (!Directory.Exists(root))
				{
					return;
				}
				string text = Path.Combine(root, curAppVer);
				if (Directory.Exists(text))
				{
					CleanupHotUpdateDllTemp(text);
					CleanupGameCfgTemp(text);
					return;
				}
				List<string> list = new List<string>();
				string[] directories = Directory.GetDirectories(root);
				foreach (string text2 in directories)
				{
					string fileName = Path.GetFileName(text2);
					if (!string.IsNullOrEmpty(fileName) && !string.Equals(fileName, "gm_temp", StringComparison.OrdinalIgnoreCase))
					{
						list.Add(text2);
					}
				}
				if (list.Count == 0)
				{
					return;
				}
				list.Sort((string a, string b) => CompareVersionDirName(Path.GetFileName(a), Path.GetFileName(b)));
				string text3 = list[list.Count - 1];
				Directory.Move(text3, text);
				LoadLog("[PatchPathLayout][" + tag + "] appVersion 变动，已复用旧版本资源: " + Path.GetFileName(text3) + " → " + curAppVer);
				DiscardHotUpdateDll(text, tag);
				DiscardGameCfg(text, tag);
				DiscardPatchCatalog(text, tag);
				foreach (string item in list)
				{
					if (!(item == text3))
					{
						TryDeleteDir(item, "old appVersion");
					}
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[PatchPathLayout][" + tag + "] MigrateLatestAppVersionDir 失败: " + ex.Message);
			}
		}

		private static void DiscardHotUpdateDll(string appVerDir, string tag)
		{
			if (WrappersManagerImpl.IsPatched(426))
			{
				WrappersManagerImpl.GetPatch(426).__Gen_Wrap_3(appVerDir, tag);
				return;
			}
			DiscardPlatformSubDir(appVerDir, "ae4c7e11acc1d072a82a20d9a181bd7f", "ae4c7e11acc1d072a82a20d9a181bd7fTemp", tag);
			TryDeleteDir(Path.Combine(appVerDir, PlatformDir, "HotUpdateDll"), "legacy hot-update dll");
		}

		private static void DiscardGameCfg(string appVerDir, string tag)
		{
			if (WrappersManagerImpl.IsPatched(428))
			{
				WrappersManagerImpl.GetPatch(428).__Gen_Wrap_3(appVerDir, tag);
			}
			else
			{
				DiscardPlatformSubDir(appVerDir, GameCfgDirName, GameCfgTempDirName, tag);
			}
		}

		private static void DiscardPlatformSubDir(string appVerDir, string dirName, string tempDirName, string tag)
		{
			if (WrappersManagerImpl.IsPatched(427))
			{
				WrappersManagerImpl.GetPatch(427).__Gen_Wrap_21(appVerDir, dirName, tempDirName, tag);
				return;
			}
			string path = Path.Combine(appVerDir, PlatformDir);
			string text = Path.Combine(path, dirName);
			string text2 = Path.Combine(path, tempDirName);
			if (!Directory.Exists(text))
			{
				return;
			}
			try
			{
				TryDeleteDir(text2, tempDirName + " leftover");
				Directory.Move(text, text2);
				PatchLog.Info("[PatchPathLayout][" + tag + "] 旧热更 " + dirName + " 已移出读取路径: " + text + " → " + text2);
			}
			catch (Exception ex)
			{
				PatchLog.Warning("[PatchPathLayout][" + tag + "] " + dirName + " 改名失败(" + ex.Message + ")，改为直接删除");
				TryDeleteDir(text, "stale " + dirName);
				if (Directory.Exists(text))
				{
					UnityEngine.Debug.LogError("[PatchPathLayout][" + tag + "] 旧热更 " + dirName + " 清理失败，仍残留: " + text);
				}
				return;
			}
			TryDeleteDir(text2, tempDirName);
		}

		private static void CleanupHotUpdateDllTemp(string appVerDir)
		{
			if (WrappersManagerImpl.IsPatched(417))
			{
				WrappersManagerImpl.GetPatch(417).__Gen_Wrap_4(appVerDir);
			}
			else
			{
				TryDeleteDir(Path.Combine(appVerDir, PlatformDir, "ae4c7e11acc1d072a82a20d9a181bd7fTemp"), "hot-update dll temp leftover");
			}
		}

		private static void CleanupGameCfgTemp(string appVerDir)
		{
			if (WrappersManagerImpl.IsPatched(418))
			{
				WrappersManagerImpl.GetPatch(418).__Gen_Wrap_4(appVerDir);
			}
			else
			{
				TryDeleteDir(Path.Combine(appVerDir, PlatformDir, GameCfgTempDirName), GameCfgTempDirName + " leftover");
			}
		}

		private static void DiscardPatchCatalog(string appVerDir, string tag)
		{
			if (WrappersManagerImpl.IsPatched(429))
			{
				WrappersManagerImpl.GetPatch(429).__Gen_Wrap_3(appVerDir, tag);
			}
			else
			{
				TryDeleteFile(Path.Combine(appVerDir, "catalog_patch.json"), "[" + tag + "] stale catalog_patch.json");
			}
		}

		private static int CompareVersionDirName(string a, string b)
		{
			if (WrappersManagerImpl.IsPatched(424))
			{
				return WrappersManagerImpl.GetPatch(424).__Gen_Wrap_64(a, b);
			}
			bool flag = System.Version.TryParse(a, out var result);
			bool flag2 = System.Version.TryParse(b, out var result2);
			if (flag & flag2)
			{
				return result.CompareTo(result2);
			}
			if (flag)
			{
				return 1;
			}
			if (flag2)
			{
				return -1;
			}
			return string.CompareOrdinal(a, b);
		}

		public static string AppVersionRootOf(string appVersion)
		{
			if (WrappersManagerImpl.IsPatched(678))
			{
				return WrappersManagerImpl.GetPatch(678).__Gen_Wrap_8(appVersion);
			}
			return Path.Combine(Root, SanitizeVersion(appVersion));
		}

		public static string ResVersionDir(string resVersion)
		{
			if (WrappersManagerImpl.IsPatched(635))
			{
				return WrappersManagerImpl.GetPatch(635).__Gen_Wrap_8(resVersion);
			}
			return Path.Combine(AppVersionRoot, SanitizeVersion(resVersion));
		}

		public static string ResVersionPlatform(string resVersion)
		{
			if (WrappersManagerImpl.IsPatched(634))
			{
				return WrappersManagerImpl.GetPatch(634).__Gen_Wrap_8(resVersion);
			}
			return Path.Combine(ResVersionDir(resVersion), PlatformDir);
		}

		public static string ResVersionCatalog(string resVersion)
		{
			if (WrappersManagerImpl.IsPatched(681))
			{
				return WrappersManagerImpl.GetPatch(681).__Gen_Wrap_8(resVersion);
			}
			return Path.Combine(ResVersionDir(resVersion), "catalog.json");
		}

		public static string ResVersionSuccessMarker(string resVersion)
		{
			if (WrappersManagerImpl.IsPatched(682))
			{
				return WrappersManagerImpl.GetPatch(682).__Gen_Wrap_8(resVersion);
			}
			return Path.Combine(ResVersionDir(resVersion), ".success");
		}

		public static string ResVersionBundle(string resVersion, string bundleRelative)
		{
			if (WrappersManagerImpl.IsPatched(683))
			{
				return WrappersManagerImpl.GetPatch(683).__Gen_Wrap_2(resVersion, bundleRelative);
			}
			return Path.Combine(ResVersionPlatform(resVersion), bundleRelative);
		}

		public static bool IsResVersionApplied(string resVersion)
		{
			if (WrappersManagerImpl.IsPatched(686))
			{
				return WrappersManagerImpl.GetPatch(686).__Gen_Wrap_14(resVersion);
			}
			if (string.IsNullOrEmpty(resVersion))
			{
				return false;
			}
			return File.Exists(ResVersionSuccessMarker(resVersion));
		}

		public static string GetReadPath(string relativePath, bool isAABundle = false, bool considerStreamingAssets = true)
		{
			if (WrappersManagerImpl.IsPatched(408))
			{
				return WrappersManagerImpl.GetPatch(408).__Gen_Wrap_99(relativePath, isAABundle, considerStreamingAssets);
			}
			string text = Path.Combine(PufferPlatformRoot, relativePath);
			bool flag = File.Exists(text);
			if (flag)
			{
				LoadLog($"[GetReadPath] rel='{relativePath}' isAABundle={isAABundle} -> [ResPuffer HIT] '{text}'");
				return text;
			}
			string text2 = Path.Combine(HotUpdatePlatformRoot, relativePath);
			bool flag2 = File.Exists(text2);
			if (flag2)
			{
				LoadLog($"[GetReadPath] rel='{relativePath}' isAABundle={isAABundle} -> [ResUpdate HIT] '{text2}'");
				return text2;
			}
			if (isAABundle)
			{
				LoadLog($"[GetReadPath] rel='{relativePath}' isAABundle=true -> [MISS both hot dirs] puffer='{text}'(exist={flag}) resUpdate='{text2}'(exist={flag2}) -> return null(交回Addressables原生)");
				return null;
			}
			if (!considerStreamingAssets)
			{
				LoadLog($"[GetReadPath] rel='{relativePath}' considerStreamingAssets=false -> [MISS both hot dirs] puffer='{text}'(exist={flag}) resUpdate='{text2}'(exist={flag2}) -> return null(不检查StreamingAssets)");
				return null;
			}
			string text3 = Path.Combine(StreamingAssetsPath, relativePath);
			LoadLog("[GetReadPath] rel='" + relativePath + "' isAABundle=false -> [StreamingAssets fallback(Android)] '" + text3 + "'");
			return text3;
		}

		public static bool TryReadHotUpdateBytes(string relativePath, out byte[] bytes)
		{
			if (WrappersManagerImpl.IsPatched(687))
			{
				return WrappersManagerImpl.GetPatch(687).__Gen_Wrap_56(relativePath, out bytes);
			}
			if (TryReadHotUpdateBytesRaw(relativePath, out bytes))
			{
				bytes = GameCfgCrypto.MaybeDecrypt(relativePath, bytes);
				return true;
			}
			return false;
		}

		private static bool TryReadHotUpdateBytesRaw(string relativePath, out byte[] bytes)
		{
			if (WrappersManagerImpl.IsPatched(205))
			{
				return WrappersManagerImpl.GetPatch(205).__Gen_Wrap_56(relativePath, out bytes);
			}
			string path = Path.Combine(PufferPlatformRoot, relativePath);
			if (File.Exists(path))
			{
				bytes = File.ReadAllBytes(path);
				return true;
			}
			string path2 = Path.Combine(HotUpdatePlatformRoot, relativePath);
			if (File.Exists(path2))
			{
				bytes = File.ReadAllBytes(path2);
				return true;
			}
			bytes = null;
			return false;
		}

		public static byte[] ReadBytes(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(204))
			{
				return WrappersManagerImpl.GetPatch(204).__Gen_Wrap_30(relativePath);
			}
			if (TryReadHotUpdateBytesRaw(relativePath, out var bytes))
			{
				return GameCfgCrypto.MaybeDecrypt(relativePath, bytes);
			}
			return GameCfgCrypto.MaybeDecrypt(relativePath, ReadAndroidStreamingAsset(relativePath));
		}

		public static byte[] ReadBytesRaw(string relativePath, out string source)
		{
			if (WrappersManagerImpl.IsPatched(688))
			{
				return WrappersManagerImpl.GetPatch(688).__Gen_Wrap_141(relativePath, out source);
			}
			string path = Path.Combine(PufferPlatformRoot, relativePath);
			if (File.Exists(path))
			{
				source = "ResPuffer";
				return File.ReadAllBytes(path);
			}
			string path2 = Path.Combine(HotUpdatePlatformRoot, relativePath);
			if (File.Exists(path2))
			{
				source = "ResUpdate";
				return File.ReadAllBytes(path2);
			}
			source = "StreamingAssets";
			return ReadAndroidStreamingAsset(relativePath);
		}

		public static List<string> ListFiles(string relativeDir)
		{
			if (WrappersManagerImpl.IsPatched(689))
			{
				return WrappersManagerImpl.GetPatch(689).__Gen_Wrap_0(relativeDir);
			}
			string dir = (relativeDir ?? string.Empty).Replace('\\', '/').Trim('/');
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			CollectDiskFiles(PufferPlatformRoot, dir, hashSet);
			CollectDiskFiles(HotUpdatePlatformRoot, dir, hashSet);
			CollectAndroidAssets(dir, hashSet);
			List<string> list = new List<string>(hashSet);
			list.Sort(StringComparer.Ordinal);
			return list;
		}

		private static void CollectDiskFiles(string root, string dir, HashSet<string> set)
		{
			if (WrappersManagerImpl.IsPatched(690))
			{
				WrappersManagerImpl.GetPatch(690).__Gen_Wrap_63(root, dir, set);
			}
			else
			{
				if (string.IsNullOrEmpty(root))
				{
					return;
				}
				string path = Path.Combine(root, dir);
				if (!Directory.Exists(path))
				{
					return;
				}
				string text = Path.GetFullPath(root).Replace('\\', '/').TrimEnd('/') + "/";
				string[] files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
				for (int i = 0; i < files.Length; i++)
				{
					string text2 = Path.GetFullPath(files[i]).Replace('\\', '/');
					if (text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
					{
						set.Add(text2.Substring(text.Length));
					}
				}
			}
		}

		public static string ReadText(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(692))
			{
				return WrappersManagerImpl.GetPatch(692).__Gen_Wrap_8(relativePath);
			}
			return DecodeUtf8(ReadBytes(relativePath));
		}

		public static bool FileExists(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(202))
			{
				return WrappersManagerImpl.GetPatch(202).__Gen_Wrap_14(relativePath);
			}
			if (File.Exists(Path.Combine(PufferPlatformRoot, relativePath)))
			{
				return true;
			}
			if (File.Exists(Path.Combine(HotUpdatePlatformRoot, relativePath)))
			{
				return true;
			}
			return AndroidStreamingAssetExists(relativePath);
		}

		public static string GetReadPathNoPlatform(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(490))
			{
				return WrappersManagerImpl.GetPatch(490).__Gen_Wrap_8(relativePath);
			}
			string text = Path.Combine(PufferReadResDir, relativePath);
			if (File.Exists(text))
			{
				return text;
			}
			string text2 = Path.Combine(ReadResDir, relativePath);
			if (File.Exists(text2))
			{
				return text2;
			}
			return Path.Combine(StreamingAssetsPath, relativePath);
		}

		public static byte[] ReadBytesNoPlatform(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(694))
			{
				return WrappersManagerImpl.GetPatch(694).__Gen_Wrap_30(relativePath);
			}
			string path = Path.Combine(PufferReadResDir, relativePath);
			if (File.Exists(path))
			{
				return File.ReadAllBytes(path);
			}
			string path2 = Path.Combine(ReadResDir, relativePath);
			if (File.Exists(path2))
			{
				return File.ReadAllBytes(path2);
			}
			return ReadAndroidStreamingAsset(relativePath);
		}

		public static string ReadTextNoPlatform(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(695))
			{
				return WrappersManagerImpl.GetPatch(695).__Gen_Wrap_8(relativePath);
			}
			return DecodeUtf8(ReadBytesNoPlatform(relativePath));
		}

		public static bool FileExistsNoPlatform(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(696))
			{
				return WrappersManagerImpl.GetPatch(696).__Gen_Wrap_14(relativePath);
			}
			if (File.Exists(Path.Combine(PufferReadResDir, relativePath)))
			{
				return true;
			}
			if (File.Exists(Path.Combine(ReadResDir, relativePath)))
			{
				return true;
			}
			return AndroidStreamingAssetExists(relativePath);
		}

		private static string DecodeUtf8(byte[] bytes)
		{
			if (WrappersManagerImpl.IsPatched(693))
			{
				return WrappersManagerImpl.GetPatch(693).__Gen_Wrap_8(bytes);
			}
			if (bytes == null)
			{
				return null;
			}
			if (bytes.Length >= 3 && bytes[0] == 239 && bytes[1] == 187 && bytes[2] == 191)
			{
				return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
			}
			return Encoding.UTF8.GetString(bytes);
		}

		public static List<byte[]> ReadBytesAllLayers(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(149))
			{
				return WrappersManagerImpl.GetPatch(149).__Gen_Wrap_46(relativePath);
			}
			List<byte[]> list = new List<byte[]>(3);
			string text = Path.Combine(PufferPlatformRoot, relativePath);
			if (File.Exists(text))
			{
				try
				{
					list.Add(File.ReadAllBytes(text));
				}
				catch (Exception ex)
				{
					PatchLog.Error("[PatchPathLayout] 读取失败 " + text + ": " + ex.Message);
				}
			}
			string text2 = Path.Combine(HotUpdatePlatformRoot, relativePath);
			if (File.Exists(text2))
			{
				try
				{
					list.Add(File.ReadAllBytes(text2));
				}
				catch (Exception ex2)
				{
					PatchLog.Error("[PatchPathLayout] 读取失败 " + text2 + ": " + ex2.Message);
				}
			}
			byte[] array = ReadAndroidStreamingAsset(relativePath);
			if (array != null && array.Length != 0)
			{
				list.Add(array);
			}
			return list;
		}

		private static AndroidJavaObject AndroidAssetManager()
		{
			if (WrappersManagerImpl.IsPatched(161))
			{
				return WrappersManagerImpl.GetPatch(161).__Gen_Wrap_45();
			}
			if (s_androidAssetManager == null)
			{
				using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				s_androidAssetManager = androidJavaObject.Call<AndroidJavaObject>("getAssets", Array.Empty<object>());
			}
			return s_androidAssetManager;
		}

		private static string AndroidAssetPath(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(160))
			{
				return WrappersManagerImpl.GetPatch(160).__Gen_Wrap_8(relativePath);
			}
			return (relativePath ?? string.Empty).Replace('\\', '/').TrimStart('/');
		}

		private static byte[] ReadAndroidStreamingAsset(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(159))
			{
				return WrappersManagerImpl.GetPatch(159).__Gen_Wrap_30(relativePath);
			}
			string text = AndroidAssetPath(relativePath);
			AndroidJavaObject androidJavaObject;
			try
			{
				androidJavaObject = AndroidAssetManager().Call<AndroidJavaObject>("open", new object[1] { text });
			}
			catch (Exception)
			{
				return null;
			}
			if (androidJavaObject == null)
			{
				return null;
			}
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				int num;
				try
				{
					num = androidJavaObject.Call<int>("available", Array.Empty<object>());
				}
				catch (Exception)
				{
					num = 0;
				}
				byte[] array = new byte[(num > 0) ? num : 262144];
				int num2 = 0;
				intPtr = AndroidJNI.NewByteArray(262144);
				IntPtr rawObject = androidJavaObject.GetRawObject();
				IntPtr methodID = AndroidJNIHelper.GetMethodID(androidJavaObject.GetRawClass(), "read", "([BII)I");
				jvalue[] array2 = new jvalue[3];
				array2[0].l = intPtr;
				array2[1].i = 0;
				array2[2].i = 262144;
				while (true)
				{
					int num3 = AndroidJNI.CallIntMethod(rawObject, methodID, array2);
					if (AndroidJNI.ExceptionOccurred() != IntPtr.Zero)
					{
						AndroidJNI.ExceptionDescribe();
						AndroidJNI.ExceptionClear();
						PatchLog.Error("[PatchPathLayout] 读底包时 Java 侧抛异常（OOM 等）: " + text + ", " + $"已读 {num2}/{num} 字节");
						return null;
					}
					if (num3 <= 0)
					{
						break;
					}
					if (num2 + num3 > array.Length)
					{
						long num4;
						for (num4 = array.Length; num4 < (long)num2 + (long)num3; num4 *= 2)
						{
						}
						if (num4 > int.MaxValue)
						{
							num4 = 2147483647L;
						}
						Array.Resize(ref array, (int)num4);
					}
					Buffer.BlockCopy(AndroidJNI.FromByteArray(intPtr), 0, array, num2, num3);
					num2 += num3;
				}
				if (num > 0 && num2 < num)
				{
					PatchLog.Error("[PatchPathLayout] 读底包不完整，拒绝返回截断数据: " + text + ", " + $"期望 {num} 字节，实际 {num2} 字节");
					return null;
				}
				if (num > 0 && num2 > num)
				{
					PatchLog.Warning("[PatchPathLayout] 读底包字节数多于 available(): " + text + ", " + $"available={num}, 实际={num2}，按实际长度返回");
				}
				if (num2 == array.Length)
				{
					return array;
				}
				byte[] array3 = new byte[num2];
				Buffer.BlockCopy(array, 0, array3, 0, num2);
				return array3;
			}
			catch (Exception ex3)
			{
				PatchLog.Error("[PatchPathLayout] 读底包失败 " + text + ": " + ex3.Message);
				return null;
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					AndroidJNI.DeleteLocalRef(intPtr);
				}
				try
				{
					androidJavaObject.Call("close");
				}
				catch (Exception)
				{
				}
				androidJavaObject.Dispose();
			}
		}

		private static void CollectAndroidAssets(string dir, HashSet<string> set)
		{
			if (WrappersManagerImpl.IsPatched(691))
			{
				WrappersManagerImpl.GetPatch(691).__Gen_Wrap_3(dir, set);
				return;
			}
			string[] array;
			try
			{
				array = AndroidAssetManager().Call<string[]>("list", new object[1] { dir });
			}
			catch (Exception)
			{
				return;
			}
			if (array == null)
			{
				return;
			}
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = ((dir.Length == 0) ? text : (dir + "/" + text));
				if (Path.HasExtension(text))
				{
					set.Add(text2);
					continue;
				}
				string[] array3 = null;
				try
				{
					array3 = AndroidAssetManager().Call<string[]>("list", new object[1] { text2 });
				}
				catch (Exception)
				{
				}
				if (array3 != null && array3.Length != 0)
				{
					CollectAndroidAssets(text2, set);
				}
				else
				{
					set.Add(text2);
				}
			}
		}

		private static bool AndroidStreamingAssetExists(string relativePath)
		{
			if (WrappersManagerImpl.IsPatched(203))
			{
				return WrappersManagerImpl.GetPatch(203).__Gen_Wrap_14(relativePath);
			}
			AndroidJavaObject androidJavaObject = null;
			try
			{
				androidJavaObject = AndroidAssetManager().Call<AndroidJavaObject>("open", new object[1] { AndroidAssetPath(relativePath) });
				return androidJavaObject != null;
			}
			catch (Exception)
			{
				return false;
			}
			finally
			{
				androidJavaObject?.Dispose();
			}
		}

		public static void EnsureDownload()
		{
			if (WrappersManagerImpl.IsPatched(697))
			{
				WrappersManagerImpl.GetPatch(697).__Gen_Wrap_17();
				return;
			}
			try
			{
				if (!Directory.Exists(Download))
				{
					Directory.CreateDirectory(Download);
				}
				if (!Directory.Exists(DownloadPlatform))
				{
					Directory.CreateDirectory(DownloadPlatform);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[PatchPathLayout] EnsureDownload failed: " + ex.Message);
			}
		}

		public static void EnsureResVersionDir(string resVersion)
		{
			if (WrappersManagerImpl.IsPatched(698))
			{
				WrappersManagerImpl.GetPatch(698).__Gen_Wrap_4(resVersion);
				return;
			}
			try
			{
				string path = ResVersionDir(resVersion);
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				string path2 = ResVersionPlatform(resVersion);
				if (!Directory.Exists(path2))
				{
					Directory.CreateDirectory(path2);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[PatchPathLayout] EnsureResVersionDir(" + resVersion + ") failed: " + ex.Message);
			}
		}

		public static void WriteSuccessMarker(string resVersion)
		{
			if (WrappersManagerImpl.IsPatched(699))
			{
				WrappersManagerImpl.GetPatch(699).__Gen_Wrap_4(resVersion);
				return;
			}
			try
			{
				string text = ResVersionSuccessMarker(resVersion);
				string directoryName = Path.GetDirectoryName(text);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.WriteAllText(text, DateTime.UtcNow.ToString("O"));
				UnityEngine.Debug.Log("[PatchPathLayout] WriteSuccessMarker: " + text);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[PatchPathLayout] WriteSuccessMarker(" + resVersion + ") failed: " + ex.Message);
			}
		}

		public static void CleanupOnStartup()
		{
			if (WrappersManagerImpl.IsPatched(700))
			{
				WrappersManagerImpl.GetPatch(700).__Gen_Wrap_17();
				return;
			}
			try
			{
				if (!Directory.Exists(Root))
				{
					Directory.CreateDirectory(Root);
					return;
				}
				string appVersionRoot = AppVersionRoot;
				string[] directories = Directory.GetDirectories(Root);
				foreach (string text in directories)
				{
					string fileName = Path.GetFileName(text);
					if (!string.Equals(text, appVersionRoot, StringComparison.OrdinalIgnoreCase) && !string.Equals(fileName, "gm_temp", StringComparison.OrdinalIgnoreCase))
					{
						TryDeleteDir(text, "old appVersion");
					}
				}
				if (Directory.Exists(appVersionRoot))
				{
					directories = Directory.GetDirectories(appVersionRoot);
					foreach (string text2 in directories)
					{
						string fileName2 = Path.GetFileName(text2);
						if (!string.Equals(fileName2, "_download", StringComparison.OrdinalIgnoreCase) && !File.Exists(Path.Combine(text2, ".success")) && !string.Equals(fileName2, SanitizeVersion(VersionManager.Instance.ResVersion), StringComparison.OrdinalIgnoreCase))
						{
							TryDeleteDir(text2, "half-baked resVersion");
						}
					}
				}
				EnforceHistoryKeepLimit();
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[PatchPathLayout] CleanupOnStartup failed: " + ex.Message);
			}
		}

		public static void EnforceHistoryKeepLimit()
		{
			if (WrappersManagerImpl.IsPatched(701))
			{
				WrappersManagerImpl.GetPatch(701).__Gen_Wrap_17();
				return;
			}
			int historyResVersionKeepCount = PatchOptions.HistoryResVersionKeepCount;
			if (historyResVersionKeepCount <= 0)
			{
				return;
			}
			string appVersionRoot = AppVersionRoot;
			if (!Directory.Exists(appVersionRoot))
			{
				return;
			}
			string b = SanitizeVersion(VersionManager.Instance.ResVersion);
			List<DirectoryInfo> list = new List<DirectoryInfo>();
			string[] directories = Directory.GetDirectories(appVersionRoot);
			foreach (string text in directories)
			{
				if (!string.Equals(Path.GetFileName(text), "_download", StringComparison.OrdinalIgnoreCase) && File.Exists(Path.Combine(text, ".success")))
				{
					list.Add(new DirectoryInfo(text));
				}
			}
			if (list.Count <= historyResVersionKeepCount)
			{
				return;
			}
			list.Sort((DirectoryInfo a, DirectoryInfo directoryInfo) => a.LastWriteTimeUtc.CompareTo(directoryInfo.LastWriteTimeUtc));
			int num = list.Count - historyResVersionKeepCount;
			int num2 = 0;
			foreach (DirectoryInfo item in list)
			{
				if (num2 >= num)
				{
					break;
				}
				if (!string.Equals(item.Name, b, StringComparison.OrdinalIgnoreCase))
				{
					TryDeleteDir(item.FullName, "history limit");
					num2++;
				}
			}
		}

		public static void ResetAll()
		{
			if (WrappersManagerImpl.IsPatched(702))
			{
				WrappersManagerImpl.GetPatch(702).__Gen_Wrap_17();
			}
			else
			{
				TryDeleteDir(Root, "ResUpdate root");
			}
		}

		public static void MoveDirectoryContents(string srcDir, string dstDir)
		{
			if (WrappersManagerImpl.IsPatched(703))
			{
				WrappersManagerImpl.GetPatch(703).__Gen_Wrap_3(srcDir, dstDir);
			}
			else
			{
				if (!Directory.Exists(srcDir))
				{
					return;
				}
				Directory.CreateDirectory(dstDir);
				string[] files = Directory.GetFiles(srcDir, "*", SearchOption.AllDirectories);
				foreach (string text in files)
				{
					string path = text.Substring(srcDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
					string text2 = Path.Combine(dstDir, path);
					string directoryName = Path.GetDirectoryName(text2);
					if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					try
					{
						if (File.Exists(text2))
						{
							File.Delete(text2);
						}
						File.Move(text, text2);
					}
					catch
					{
						try
						{
							File.Copy(text, text2, overwrite: true);
							try
							{
								File.Delete(text);
							}
							catch
							{
							}
						}
						catch (Exception ex)
						{
							UnityEngine.Debug.LogError("[PatchPathLayout] Move/Copy " + text + " failed: " + ex.Message);
						}
					}
				}
			}
		}

		public static void CopyDirectoryContents(string srcDir, string dstDir)
		{
			if (WrappersManagerImpl.IsPatched(704))
			{
				WrappersManagerImpl.GetPatch(704).__Gen_Wrap_3(srcDir, dstDir);
			}
			else
			{
				if (!Directory.Exists(srcDir))
				{
					return;
				}
				Directory.CreateDirectory(dstDir);
				string[] files = Directory.GetFiles(srcDir, "*", SearchOption.AllDirectories);
				foreach (string text in files)
				{
					string path = text.Substring(srcDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
					string text2 = Path.Combine(dstDir, path);
					string directoryName = Path.GetDirectoryName(text2);
					if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					try
					{
						File.Copy(text, text2, overwrite: true);
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogError("[PatchPathLayout] Copy " + text + " -> " + text2 + " failed: " + ex.Message);
					}
				}
			}
		}

		public static string SanitizeVersion(string version)
		{
			if (WrappersManagerImpl.IsPatched(153))
			{
				return WrappersManagerImpl.GetPatch(153).__Gen_Wrap_8(version);
			}
			if (string.IsNullOrEmpty(version))
			{
				return "_unknown";
			}
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char c in invalidFileNameChars)
			{
				if (version.IndexOf(c) >= 0)
				{
					version = version.Replace(c, '_');
				}
			}
			if (version == "." || version == "..")
			{
				version = "_" + version;
			}
			return version;
		}

		private static void TryDeleteDir(string p, string label)
		{
			if (WrappersManagerImpl.IsPatched(415))
			{
				WrappersManagerImpl.GetPatch(415).__Gen_Wrap_3(p, label);
				return;
			}
			try
			{
				if (Directory.Exists(p))
				{
					Directory.Delete(p, recursive: true);
					UnityEngine.Debug.Log("[PatchPathLayout] cleanup " + label + ": " + p);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[PatchPathLayout] cleanup " + label + " failed: " + p + ", " + ex.Message);
			}
		}

		private static void TryDeleteFile(string p, string label)
		{
			if (WrappersManagerImpl.IsPatched(430))
			{
				WrappersManagerImpl.GetPatch(430).__Gen_Wrap_3(p, label);
				return;
			}
			try
			{
				if (File.Exists(p))
				{
					File.Delete(p);
					PatchLog.Info("[PatchPathLayout] cleanup " + label + ": " + p);
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[PatchPathLayout] cleanup " + label + " failed: " + p + ", " + ex.Message);
			}
		}

		public static void EnsureHotUpdateRoots()
		{
			if (WrappersManagerImpl.IsPatched(431))
			{
				WrappersManagerImpl.GetPatch(431).__Gen_Wrap_17();
				return;
			}
			TryCreateDir(ReadResPlatform);
			TryCreateDir(DownloadPlatform);
			TryCreateDir(PufferPlatformRoot);
		}

		private static void TryCreateDir(string dir)
		{
			if (WrappersManagerImpl.IsPatched(432))
			{
				WrappersManagerImpl.GetPatch(432).__Gen_Wrap_4(dir);
			}
			else if (!string.IsNullOrEmpty(dir))
			{
				try
				{
					Directory.CreateDirectory(dir);
				}
				catch (Exception ex)
				{
					PatchLog.Warning("[PatchPathLayout] TryCreateDir failed: " + dir + ", " + ex.Message);
				}
			}
		}
	}
}
