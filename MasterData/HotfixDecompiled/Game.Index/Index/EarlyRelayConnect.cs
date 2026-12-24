namespace Index
{
	public static class EarlyRelayConnect
	{
		private static bool s_started;

		public static bool Started
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(76))
				{
					return WrappersManagerImpl.GetPatch(76).__Gen_Wrap_3();
				}
				return s_started;
			}
		}

		public static void Reset()
		{
			if (WrappersManagerImpl.IsPatched(77))
			{
				WrappersManagerImpl.GetPatch(77).__Gen_Wrap_1();
				return;
			}
			s_started = false;
			RelayWsClient.ConnectSucceeded -= OnConnectSucceeded;
			RelayWsClient.AllServersFailed -= OnAllServersFailed;
		}

		public static void TryStart()
		{
			if (WrappersManagerImpl.IsPatched(80))
			{
				WrappersManagerImpl.GetPatch(80).__Gen_Wrap_1();
			}
			else if (!s_started && GameOptions.EnableAutoConnectRelayServer)
			{
				s_started = true;
				try
				{
					InjectHotUpdatePathProviders();
					RelayWsClient.SetServerUrls(GameOptions.RelayServerUrls);
					RelayWsClient.UserTag = GameOptions.RelayUserTag ?? string.Empty;
					RelayWsClient.ConnectSucceeded -= OnConnectSucceeded;
					RelayWsClient.ConnectSucceeded += OnConnectSucceeded;
					RelayWsClient.AllServersFailed -= OnAllServersFailed;
					RelayWsClient.AllServersFailed += OnAllServersFailed;
					UnityEngine.Debug.Log("[EarlyRelayConnect] 启动期开始自动连接中转服务器（先于热更 dll 加载）");
					RelayWsClient.GetOrCreate();
				}
				catch (Exception arg)
				{
					UnityEngine.Debug.LogWarning($"[EarlyRelayConnect] 启动期连接发起失败: {arg}");
				}
			}
		}

		private static void InjectHotUpdatePathProviders()
		{
			if (WrappersManagerImpl.IsPatched(81))
			{
				WrappersManagerImpl.GetPatch(81).__Gen_Wrap_1();
				return;
			}
			RelayWsClient.DataRootProvider = () => PatchPathLayout.DataRootPath;
			RelayWsClient.ResRootRelProvider = GetResRootRelative;
		}

		internal static string GetResRootRelative()
		{
			if (WrappersManagerImpl.IsPatched(68))
			{
				return WrappersManagerImpl.GetPatch(68).__Gen_Wrap_5();
			}
			string text = (PatchPathLayout.DataRootPath ?? string.Empty).Replace('\\', '/').TrimEnd('/');
			string text2 = (PatchPathLayout.ReadResPlatform ?? string.Empty).Replace('\\', '/');
			if (!string.IsNullOrEmpty(text) && text2.StartsWith(text + "/", StringComparison.OrdinalIgnoreCase))
			{
				return text2.Substring(text.Length + 1);
			}
			return "ResUpdate/" + PatchPathLayout.SanitizeVersion(VersionManager.AppVersion) + "/" + PatchPathLayout.PlatformDir;
		}

		private static void OnConnectSucceeded(string url)
		{
			if (WrappersManagerImpl.IsPatched(78))
			{
				WrappersManagerImpl.GetPatch(78).__Gen_Wrap_0(url);
			}
			else
			{
				UnityEngine.Debug.Log("[EarlyRelayConnect] 已连接中转服务器: " + url + "（可远程推送热更文件）");
			}
		}

		private static void OnAllServersFailed(List<string> triedUrls)
		{
			if (WrappersManagerImpl.IsPatched(79))
			{
				WrappersManagerImpl.GetPatch(79).__Gen_Wrap_0(triedUrls);
				return;
			}
			string text = ((triedUrls != null && triedUrls.Count > 0) ? string.Join(", ", triedUrls) : "(无可用地址)");
			UnityEngine.Debug.LogWarning("[EarlyRelayConnect] 启动期未能连接中转服务器，已尝试: " + text);
		}
	}
}
