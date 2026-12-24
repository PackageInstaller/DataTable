namespace Game.Core
{
	public static class WindowTitleLocalizer
	{
		[Serializable]
		private class Entry
		{
			public string language;

			public string text;
		}

		[Serializable]
		private class Config
		{
			public string defaultText;

			public List<Entry> entries;
		}

		private const string ConfigResourcePath = "WindowTitleConfig";

		private const string FallbackDefaultText = "Virtual Circle";

		private static Config s_config;

		private static bool s_configLoaded;

		public static void Apply()
		{
			if (WrappersManagerImpl.IsPatched(62))
			{
				WrappersManagerImpl.GetPatch(62).__Gen_Wrap_28();
			}
		}

		private static string GetLocalizedTitle(SystemLanguage lang)
		{
			if (WrappersManagerImpl.IsPatched(63))
			{
				return WrappersManagerImpl.GetPatch(63).__Gen_Wrap_34(lang);
			}
			EnsureConfigLoaded();
			string text = lang.ToString();
			if (s_config?.entries != null)
			{
				foreach (Entry entry in s_config.entries)
				{
					if (entry != null && entry.language == text && !string.IsNullOrEmpty(entry.text))
					{
						return entry.text;
					}
				}
			}
			if (!string.IsNullOrEmpty(s_config?.defaultText))
			{
				return s_config.defaultText;
			}
			return "Virtual Circle";
		}

		private static void EnsureConfigLoaded()
		{
			if (WrappersManagerImpl.IsPatched(64))
			{
				WrappersManagerImpl.GetPatch(64).__Gen_Wrap_28();
			}
			else
			{
				if (s_configLoaded)
				{
					return;
				}
				s_configLoaded = true;
				try
				{
					TextAsset textAsset = Resources.Load<TextAsset>("WindowTitleConfig");
					if (textAsset == null)
					{
						UnityEngine.Debug.LogWarning("[WindowTitleLocalizer] 未找到配置文件 Resources/WindowTitleConfig.json，使用兜底文案");
					}
					else
					{
						s_config = JsonUtility.FromJson<Config>(textAsset.text);
					}
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("[WindowTitleLocalizer] 解析配置文件失败: " + ex.Message);
					s_config = null;
				}
			}
		}
	}
}
