namespace Index
{
	public static class EarlyDbgGwConnect
	{
		private static bool s_inited;

		public const string CleanCmdName = "dbg_clean_puffer";

		private static string s_pufferPlatformRoot;

		private static string s_pufferVersionRoot;

		public static void TryStart()
		{
			if (WrappersManagerImpl.IsPatched(64))
			{
				WrappersManagerImpl.GetPatch(64).__Gen_Wrap_1();
				return;
			}
			try
			{
				if (!s_inited)
				{
					s_inited = true;
					GwLog.Info = UnityEngine.Debug.Log;
					GwLog.Warn = UnityEngine.Debug.LogWarning;
					GwLog.Error = UnityEngine.Debug.LogError;
					string dataRoot = PatchPathLayout.DataRootPath;
					Dictionary<string, object> info = new Dictionary<string, object>
					{
						{ "dataRoot", dataRoot },
						{
							"platform",
							Application.platform.ToString()
						},
						{
							"model",
							SystemInfo.deviceModel
						},
						{
							"os",
							SystemInfo.operatingSystem
						},
						{
							"appVersion",
							Application.version
						}
					};
					try
					{
						s_pufferPlatformRoot = PatchPathLayout.PufferPlatformRoot;
						s_pufferVersionRoot = PatchPathLayout.PufferReadResDir;
					}
					catch (Exception ex)
					{
						UnityEngine.Debug.LogError("[EarlyDbgGwConnect] 预热 ResPuffer 路径失败，清理指令将不可用: " + ex.Message);
					}
					GwDeviceClient.CommandHandler = HandleCommand;
					GwDeviceClient.BaseDirProvider = () => dataRoot;
					GwDeviceClient.InfoProvider = () =>
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>(info);
						try
						{
							dictionary["resRoot"] = EarlyRelayConnect.GetResRootRelative();
						}
						catch (Exception ex2)
						{
							dictionary["resRootErr"] = ex2.Message;
						}
						return dictionary;
					};
					GwDeviceClient.XferCompleted += OnXferCompleted;
					GameOptions.DbgGwCredentialChanged -= OnCredentialChanged;
					GameOptions.DbgGwCredentialChanged += OnCredentialChanged;
					Application.quitting += () =>
					{
						GwDeviceClient.StopCurrent("app quit");
					};
				}
				OnCredentialChanged();
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogWarning($"[EarlyDbgGwConnect] 启动失败: {arg}");
			}
		}

		private static void OnCredentialChanged()
		{
			string error;
			if (WrappersManagerImpl.IsPatched(72))
			{
				WrappersManagerImpl.GetPatch(72).__Gen_Wrap_1();
			}
			else if (!string.IsNullOrEmpty(GameOptions.DbgGwToken) && !GwDeviceClient.Start(GameOptions.DbgGwToken, GameOptions.DbgGwMk, out error))
			{
				UnityEngine.Debug.LogWarning("[EarlyDbgGwConnect] 调试凭证无效，已拒绝: " + error);
			}
		}

		private static void OnXferCompleted(string root, int ok, int fail)
		{
			if (WrappersManagerImpl.IsPatched(71))
			{
				WrappersManagerImpl.GetPatch(71).__Gen_Wrap_25(root, ok, fail);
			}
			else
			{
				UnityEngine.Debug.Log($"[EarlyDbgGwConnect] 推送完成 root={root} ok={ok} fail={fail}，重启游戏后生效");
			}
		}

		private static Dictionary<string, object> HandleCommand(string cmd, Dictionary<string, object> args)
		{
			if (WrappersManagerImpl.IsPatched(69))
			{
				return WrappersManagerImpl.GetPatch(69).__Gen_Wrap_23(cmd, args);
			}
			if (cmd != "dbg_clean_puffer")
			{
				return null;
			}
			return HandleCleanPuffer(args);
		}

		private static Dictionary<string, object> HandleCleanPuffer(Dictionary<string, object> args)
		{
			if (WrappersManagerImpl.IsPatched(70))
			{
				return WrappersManagerImpl.GetPatch(70).__Gen_Wrap_22(args);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string text = GwJson.Str(args, "scope", "all") ?? "all";
			if (string.IsNullOrEmpty(s_pufferPlatformRoot) || string.IsNullOrEmpty(s_pufferVersionRoot))
			{
				dictionary["ok"] = false;
				dictionary["err"] = "puffer root not ready (主线程预热失败)";
				return dictionary;
			}
			List<string> list = new List<string>();
			if (text == "res")
			{
				list.Add(s_pufferVersionRoot);
			}
			else
			{
				string path = "GameCfg";
				if (text == "all" || text == "code")
				{
					list.Add(Path.Combine(s_pufferPlatformRoot, "ae4c7e11acc1d072a82a20d9a181bd7f"));
				}
				if (text == "all" || text == "cfg")
				{
					list.Add(Path.Combine(s_pufferPlatformRoot, path));
				}
				if (text == "all" || text == "ifix")
				{
					list.Add(Path.Combine(s_pufferPlatformRoot, "IFix"));
				}
			}
			if (list.Count == 0)
			{
				dictionary["ok"] = false;
				dictionary["err"] = "unknown scope: " + text;
				return dictionary;
			}
			int num = 0;
			int num2 = 0;
			List<string> list2 = new List<string>();
			foreach (string item in list)
			{
				try
				{
					if (Directory.Exists(item))
					{
						num2 += Directory.GetFiles(item, "*", SearchOption.AllDirectories).Length;
						Directory.Delete(item, recursive: true);
						num++;
						UnityEngine.Debug.Log("[EarlyDbgGwConnect] 已清理 " + item);
					}
				}
				catch (Exception ex)
				{
					list2.Add(Path.GetFileName(item) + ": " + ex.Message);
				}
			}
			dictionary["ok"] = list2.Count == 0;
			dictionary["scope"] = text;
			dictionary["dirs"] = num;
			dictionary["files"] = num2;
			if (list2.Count > 0)
			{
				dictionary["err"] = string.Join("; ", list2.ToArray());
			}
			return dictionary;
		}
	}
}
