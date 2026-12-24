namespace Patch
{
	public class VersionManager
	{
		public static VersionManager Instance = new VersionManager();

		public static AppConfig AppConfig = new AppConfig();

		public bool initialized;

		private string m_GameLogicVersion = "";

		private const string GAMELOGIC_VERSION_NAME = "GameLogicVersion";

		private static readonly string s_BundleProviderId = typeof(AssetBundleProvider).FullName;

		public static string AppVersion
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(152))
				{
					return WrappersManagerImpl.GetPatch(152).__Gen_Wrap_19();
				}
				return Application.version;
			}
		}

		public string ResVersion
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(352))
				{
					return WrappersManagerImpl.GetPatch(352).__Gen_Wrap_8(this);
				}
				if (!initialized)
				{
					initialized = true;
					LoadAppConfig();
				}
				return AppConfig.AndroidSourceVersion;
			}
		}

		public long UpdateSize
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(895))
				{
					return WrappersManagerImpl.GetPatch(895).__Gen_Wrap_26(this);
				}
				return AppConfig.UpdateSize;
			}
		}

		public string SourceVersion
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(897))
				{
					return WrappersManagerImpl.GetPatch(897).__Gen_Wrap_8(this);
				}
				string[] array = ResVersion.Split('.');
				return array[0] + "." + array[1] + "." + array[2];
			}
		}

		public string MajorNum
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(898))
				{
					return WrappersManagerImpl.GetPatch(898).__Gen_Wrap_8(this);
				}
				return ResVersion.Split('.')[0];
			}
		}

		public string MinorNum
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(899))
				{
					return WrappersManagerImpl.GetPatch(899).__Gen_Wrap_8(this);
				}
				return ResVersion.Split('.')[1];
			}
		}

		public string AppConfigPath
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(354))
				{
					return WrappersManagerImpl.GetPatch(354).__Gen_Wrap_8(this);
				}
				return Path.Combine(PatchPathLayout.Root, "AppConfig.json");
			}
		}

		private static string ReadIosFullVersion()
		{
			if (WrappersManagerImpl.IsPatched(894))
			{
				return WrappersManagerImpl.GetPatch(894).__Gen_Wrap_19();
			}
			return string.Empty;
		}

		public string GetVersionTxt()
		{
			if (WrappersManagerImpl.IsPatched(351))
			{
				return WrappersManagerImpl.GetPatch(351).__Gen_Wrap_8(this);
			}
			bool flag = IFixManager.HasCdnPatchOnDisk();
			StringBuilder stringBuilder = new StringBuilder(50);
			stringBuilder.Append("当前程序版本: ");
			stringBuilder.Append(AppVersion);
			if (flag)
			{
				stringBuilder.Append("_1");
			}
			stringBuilder.Append("\t");
			stringBuilder.Append("当前资源版本: ");
			stringBuilder.Append(Instance.ResVersion);
			return stringBuilder.ToString();
		}

		public string GetGameLogicVersion()
		{
			if (WrappersManagerImpl.IsPatched(900))
			{
				return WrappersManagerImpl.GetPatch(900).__Gen_Wrap_8(this);
			}
			m_GameLogicVersion = AppVersion;
			PatchLog.Info("[VGameDolphin] GetGameLogicVersion() m_GameLogicVersion=" + m_GameLogicVersion);
			if (PlayerPrefs.HasKey("GameLogicVersion"))
			{
				PatchLog.Info("[VGameDolphin] GetGameLogicVersion() PlayerPrefs.HasKey =GameLogicVersion");
				string text = PlayerPrefs.GetString("GameLogicVersion");
				PatchLog.Info("[VGameDolphin] GetGameLogicVersion() gameLogicVersion =" + text);
				if (isHigherVersion(m_GameLogicVersion, text))
				{
					PatchLog.Info("[VGameDolphin] GetGameLogicVersion() gameLogicVersion=" + m_GameLogicVersion + "," + text);
					m_GameLogicVersion = text;
				}
			}
			PatchLog.Info("[VGameDolphin] GetGameLogicVersion() m_GameLogicVersion=" + m_GameLogicVersion);
			return m_GameLogicVersion;
		}

		public static string ReadGameLogicVersionFromFile()
		{
			if (WrappersManagerImpl.IsPatched(902))
			{
				return WrappersManagerImpl.GetPatch(902).__Gen_Wrap_19();
			}
			string appVersion = AppVersion;
			string text = Path.Combine(PatchPathLayout.Root, "UpdateVersion/AAVersionNumber.txt");
			try
			{
				if (File.Exists(text))
				{
					PatchLog.Info("[VGameDolphin] ReadGameLogicVersionFromFile() filePath=" + text);
					string text2 = File.ReadAllText(text);
					PatchLog.Info("[VGameDolphin] ReadGameLogicVersionFromFile() resContent=" + text2);
					if (!string.IsNullOrEmpty(text2) && isHigherVersion(appVersion, text2))
					{
						UnityEngine.Debug.Log("[VGameDolphin] ReadGameLogicVersionFromFile() =GameLogicVersion");
						PlayerPrefs.SetString("GameLogicVersion", text2);
						return text2;
					}
				}
			}
			catch (Exception ex)
			{
				PatchLog.Error("[VGameDolphin] ReadGameLogicVersionFromFile() failed: " + text + ", error: " + ex.Message);
			}
			PatchLog.Info("[VGameDolphin] ReadGameLogicVersionFromFile() content=" + appVersion);
			return appVersion;
		}

		private static bool isHigherVersion(string oldString, string newString)
		{
			if (WrappersManagerImpl.IsPatched(901))
			{
				return WrappersManagerImpl.GetPatch(901).__Gen_Wrap_5(oldString, newString);
			}
			string[] array = oldString.Split(".");
			string[] array2 = newString.Split(".");
			bool result = false;
			if (array2.Length == array.Length)
			{
				int result2 = 0;
				int result3 = 0;
				for (int i = 0; i < array.Length; i++)
				{
					int.TryParse(array[i], out result2);
					int.TryParse(array2[i], out result3);
					if (result2 > result3)
					{
						break;
					}
					if (result2 < result3)
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		public void SetGameLogicVersion(long appVersion, long tableVersion, long resVersion)
		{
			if (WrappersManagerImpl.IsPatched(903))
			{
				WrappersManagerImpl.GetPatch(903).__Gen_Wrap_168(this, appVersion, tableVersion, resVersion);
				return;
			}
			string text = $"{appVersion}.{tableVersion}.{resVersion}";
			PatchLog.Info("[VGameDolphin] SetGameLogicVersion() gameLogicVersion=" + text);
			PlayerPrefs.SetString("GameLogicVersion", text);
		}

		public void SaveAppConfig()
		{
			if (WrappersManagerImpl.IsPatched(671))
			{
				WrappersManagerImpl.GetPatch(671).__Gen_Wrap_4(this);
				return;
			}
			try
			{
				using FileStream serializationStream = new FileStream(AppConfigPath, FileMode.Create);
				new BinaryFormatter().Serialize(serializationStream, AppConfig);
				UnityEngine.Debug.Log("[AppConfigManager] Saved AppConfig to " + AppConfigPath);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[AppConfigManager] Error saving AppConfig: " + ex.Message);
			}
		}

		public void LoadAppConfig()
		{
			if (WrappersManagerImpl.IsPatched(353))
			{
				WrappersManagerImpl.GetPatch(353).__Gen_Wrap_4(this);
				return;
			}
			try
			{
				if (File.Exists(AppConfigPath))
				{
					using (FileStream serializationStream = new FileStream(AppConfigPath, FileMode.Open))
					{
						AppConfig = (AppConfig)new BinaryFormatter().Deserialize(serializationStream);
						UnityEngine.Debug.Log("[AppConfigManager] Loaded AppConfig from " + AppConfigPath);
						return;
					}
				}
				UnityEngine.Debug.LogWarning("[AppConfigManager] Config file does not exist, using default config.");
				AppConfig = new AppConfig();
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[AppConfigManager] Error loading AppConfig: " + ex.Message);
			}
		}

		public static void ChangeFirstResourceLocators(IResourceLocator replaceCatalog)
		{
			if (WrappersManagerImpl.IsPatched(80))
			{
				WrappersManagerImpl.GetPatch(80).__Gen_Wrap_4(replaceCatalog);
				return;
			}
			if (replaceCatalog == null)
			{
				PatchLog.Error("[ChangeFirstResourceLocators] replaceCatalog == null, abort");
				return;
			}
			PatchLog.Info("[ChangeFirstResourceLocators] replaceCatalog.LocatorId = " + replaceCatalog.LocatorId);
			List<ResourceLocatorInfo> list = new List<ResourceLocatorInfo>();
			ResourceLocatorInfo resourceLocatorInfo = null;
			foreach (IResourceLocator resourceLocator in Addressables.ResourceLocators)
			{
				if (resourceLocator.LocatorId == replaceCatalog.LocatorId)
				{
					resourceLocatorInfo = Addressables.GetLocatorInfo(resourceLocator.LocatorId);
				}
				else
				{
					list.Add(Addressables.GetLocatorInfo(resourceLocator.LocatorId));
				}
			}
			PatchLog.Info($"[ChangeFirstResourceLocators] collected {list.Count} old locators, newLocatorInfo cached: {resourceLocatorInfo != null}");
			Addressables.ClearResourceLocators();
			if (resourceLocatorInfo != null && resourceLocatorInfo.Locator != null)
			{
				Addressables.AddResourceLocator(resourceLocatorInfo.Locator, resourceLocatorInfo.LocalHash, resourceLocatorInfo.CatalogLocation);
			}
			else
			{
				PatchLog.Warning("[ChangeFirstResourceLocators] newLocatorInfo is null, fallback to direct AddResourceLocator");
				Addressables.AddResourceLocator(replaceCatalog);
			}
			for (int i = 0; i < list.Count; i++)
			{
				Addressables.AddResourceLocator(list[i].Locator, list[i].LocalHash, list[i].CatalogLocation);
			}
			PatchLog.Info($"[ChangeFirstResourceLocators] done, total locators: {1 + list.Count}");
		}

		private static string GetBundleGroupName(string internalId)
		{
			if (WrappersManagerImpl.IsPatched(500))
			{
				return WrappersManagerImpl.GetPatch(500).__Gen_Wrap_8(internalId);
			}
			if (string.IsNullOrEmpty(internalId))
			{
				return null;
			}
			int num = internalId.LastIndexOfAny(new char[2] { '/', '\\' });
			string text = ((num >= 0) ? internalId.Substring(num + 1) : internalId);
			if (!text.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			text = text.Substring(0, text.Length - ".bundle".Length);
			if (text.Length <= 33)
			{
				return text;
			}
			if (text[text.Length - 32 - 1] != '_')
			{
				return text;
			}
			for (int i = text.Length - 32; i < text.Length; i++)
			{
				char c = text[i];
				if ((c < '0' || c > '9') && (c < 'a' || c > 'f') && (c < 'A' || c > 'F'))
				{
					return text;
				}
			}
			return text.Substring(0, text.Length - 32 - 1);
		}

		private static bool IsBundleLocation(IResourceLocation loc)
		{
			if (WrappersManagerImpl.IsPatched(499))
			{
				return WrappersManagerImpl.GetPatch(499).__Gen_Wrap_14(loc);
			}
			if (loc != null)
			{
				return loc.ProviderId == s_BundleProviderId;
			}
			return false;
		}

		public static int RedirectBaseLocatorBundlesToPatch(IResourceLocator patchLocator)
		{
			if (WrappersManagerImpl.IsPatched(498))
			{
				return WrappersManagerImpl.GetPatch(498).__Gen_Wrap_1(patchLocator);
			}
			if (!(patchLocator is ResourceLocationMap resourceLocationMap))
			{
				PatchLog.Warning("[RedirectBundles] patchLocator 不是 ResourceLocationMap，跳过重定向 type=" + ((patchLocator == null) ? "<null>" : patchLocator.GetType().FullName));
				return 0;
			}
			Dictionary<string, IResourceLocation> dictionary = new Dictionary<string, IResourceLocation>(StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<object, IList<IResourceLocation>> location in resourceLocationMap.Locations)
			{
				IList<IResourceLocation> value = location.Value;
				for (int i = 0; i < value.Count; i++)
				{
					IResourceLocation resourceLocation = value[i];
					if (IsBundleLocation(resourceLocation))
					{
						string bundleGroupName = GetBundleGroupName(resourceLocation.InternalId);
						if (!string.IsNullOrEmpty(bundleGroupName))
						{
							dictionary[bundleGroupName] = resourceLocation;
						}
					}
				}
			}
			PatchLog.Info("[RedirectBundles] patch 侧 bundle 组数量 = " + dictionary.Count);
			if (dictionary.Count == 0)
			{
				return 0;
			}
			int num = 0;
			HashSet<string> hashSet = new HashSet<string>();
			foreach (IResourceLocator resourceLocator in Addressables.ResourceLocators)
			{
				if (resourceLocator == null || resourceLocator.LocatorId == patchLocator.LocatorId)
				{
					continue;
				}
				if (!(resourceLocator is ResourceLocationMap resourceLocationMap2))
				{
					PatchLog.Info("[RedirectBundles] 跳过非 ResourceLocationMap locator: " + resourceLocator.LocatorId + " type=" + resourceLocator.GetType().FullName);
					continue;
				}
				int num2 = 0;
				foreach (KeyValuePair<object, IList<IResourceLocation>> location2 in resourceLocationMap2.Locations)
				{
					IList<IResourceLocation> value2 = location2.Value;
					for (int j = 0; j < value2.Count; j++)
					{
						IResourceLocation resourceLocation2 = value2[j];
						if (!IsBundleLocation(resourceLocation2))
						{
							continue;
						}
						string bundleGroupName2 = GetBundleGroupName(resourceLocation2.InternalId);
						if (!string.IsNullOrEmpty(bundleGroupName2) && dictionary.TryGetValue(bundleGroupName2, out var value3) && value3 != resourceLocation2 && !string.Equals(value3.InternalId, resourceLocation2.InternalId, StringComparison.OrdinalIgnoreCase))
						{
							if (hashSet.Add(bundleGroupName2))
							{
								PatchLog.Info("[RedirectBundles] group='" + bundleGroupName2 + "'\n    OLD " + resourceLocation2.InternalId + "\n    NEW " + value3.InternalId);
							}
							value2[j] = value3;
							num2++;
							num++;
						}
					}
				}
				PatchLog.Info("[RedirectBundles] locator '" + resourceLocator.LocatorId + "' 替换 " + num2 + " 处引用");
			}
			PatchLog.Info("[RedirectBundles] 完成，共替换 " + num + " 处引用，覆盖 " + hashSet.Count + " 个 bundle 组");
			return num;
		}
	}
}
