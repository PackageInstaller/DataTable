namespace Game.Core
{
	public static class DeepLinkApplier
	{
		private const string EnableDebugKey = "enableDebug";

		private const string EnableAutoConnectHotupdateDebugServerKey = "auto_connect_hotupdate_debug_server";

		private const string EnableAALoadDllKey = "Enable_AALoadDll";

		private const string PatchChannelKey = "patchChannel";

		private const string EnableSkipPatchKey = "skipPatch";

		private const string PatchEnvKey = "patchEnv";

		private const string EnablePatchGrayKey = "isPatchGray";

		private const string GrayUserNameKey = "grayUserName";

		private const string EnableClearPatchKey = "clearPatch";

		private const string EnableLoadPathLogKey = "loadLog";

		private const string EnableResLoadRepairKey = "resLoadRepair";

		private const string GameEnvKey = "gameEnv";

		private const string PufferProductIdKey = "pufferId";

		private const string EnableWegameKey = "EnableWegame";

		private const string MSDKEnvKey = "msdkEnv";

		private const string EnableMSDKChangeEnvKey = "EnableMSDKChangeEnvKey";

		private const string LogLevelKey = "logLevel";

		private const string AutoConnectRelayKey = "autoConnectRelay";

		private const string RelayServersKey = "relayServers";

		private const string RelayUserTagKey = "relayUser";

		private const string DbgGwTokenKey = "dbgTok";

		private const string DbgGwMkKey = "dbgMk";

		private const string LaunchTokenKey = "lt";

		private static readonly Dictionary<string, string> s_deepLinkParam = new Dictionary<string, string>();

		public static void Initialize()
		{
			if (WrappersManagerImpl.IsPatched(7))
			{
				WrappersManagerImpl.GetPatch(7).__Gen_Wrap_28();
				return;
			}
			Application.deepLinkActivated += OnDeepLinkActivated;
			OnDeepLinkActivated(Application.absoluteURL);
		}

		private static void OnDeepLinkActivated(string absoluteURL)
		{
			if (WrappersManagerImpl.IsPatched(8))
			{
				WrappersManagerImpl.GetPatch(8).__Gen_Wrap_4(absoluteURL);
				return;
			}
			s_deepLinkParam.Clear();
			if (string.IsNullOrEmpty(absoluteURL))
			{
				return;
			}
			int num = absoluteURL.IndexOf('?');
			if (num < 0 || num + 1 >= absoluteURL.Length)
			{
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string[] array = absoluteURL.Substring(num + 1).Split('&');
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text))
				{
					int num2 = text.IndexOf('=');
					if (num2 < 0)
					{
						dictionary[text] = string.Empty;
					}
					else
					{
						dictionary[text.Substring(0, num2)] = ((num2 + 1 < text.Length) ? DecodeParamValue(text.Substring(num2 + 1)) : string.Empty);
					}
				}
			}
			if (dictionary.TryGetValue("dbgTok", out var value) && !string.IsNullOrEmpty(value))
			{
				s_deepLinkParam["dbgTok"] = value;
				if (dictionary.TryGetValue("dbgMk", out var value2) && !string.IsNullOrEmpty(value2))
				{
					s_deepLinkParam["dbgMk"] = value2;
				}
			}
			if (dictionary.TryGetValue("lt", out var value3) && !string.IsNullOrEmpty(value3))
			{
				ApplyLaunchToken(value3, value);
			}
			else
			{
				WarnIfLegacyPlainParams(dictionary);
			}
			if (s_deepLinkParam.Count > 0)
			{
				ApplyDeepLinkParamValue();
			}
		}

		private static void ApplyLaunchToken(string launchToken, string dbgTokFromQuery)
		{
			if (WrappersManagerImpl.IsPatched(15))
			{
				WrappersManagerImpl.GetPatch(15).__Gen_Wrap_23(launchToken, dbgTokFromQuery);
				return;
			}
			LaunchToken.Result result;
			try
			{
				result = LaunchToken.Decode(launchToken, dbgTokFromQuery, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
			}
			catch (Exception ex)
			{
				Log.Error(ZString.Format("[DeepLinkApplier] 启动器选项解析异常，已忽略全部选项: {0} | {1}", ex.GetType().Name, ex.Message));
				return;
			}
			if (!result.Ok)
			{
				Log.Error(ZString.Format("[DeepLinkApplier] 启动器选项不可信，已忽略并按包内默认启动: {0}", result.Error));
				return;
			}
			if (!string.IsNullOrEmpty(result.DbgToken) && !s_deepLinkParam.ContainsKey("dbgTok"))
			{
				s_deepLinkParam["dbgTok"] = result.DbgToken;
				if (!string.IsNullOrEmpty(result.DbgMk))
				{
					s_deepLinkParam["dbgMk"] = result.DbgMk;
				}
			}
			foreach (KeyValuePair<string, string> option in result.Options)
			{
				s_deepLinkParam[option.Key] = option.Value;
			}
			if (result.DroppedGuarded.Count > 0)
			{
				Log.Warning(ZString.Format("[DeepLinkApplier] 以下高危启动项缺少有效的同设备调试凭证，已忽略({0}项): {1}", result.DroppedGuarded.Count, string.Join(",", result.DroppedGuarded.ToArray())));
			}
			Log.Info(ZString.Format("[DeepLinkApplier] 启动器选项校验通过: 生效{0}项, 签发人={1}", result.Options.Count, string.IsNullOrEmpty(result.Approver) ? "-" : result.Approver));
		}

		private static void WarnIfLegacyPlainParams(Dictionary<string, string> raw)
		{
			if (WrappersManagerImpl.IsPatched(37))
			{
				WrappersManagerImpl.GetPatch(37).__Gen_Wrap_4(raw);
				return;
			}
			foreach (KeyValuePair<string, string> item in raw)
			{
				if (!(item.Key == "dbgTok") && !(item.Key == "dbgMk"))
				{
					Log.Warning(ZString.Format("[DeepLinkApplier] 检测到旧版明文启动参数(如{0})，已全部忽略；请用新签发页生成带签名的链接", item.Key));
					break;
				}
			}
		}

		private static string DecodeParamValue(string raw)
		{
			if (WrappersManagerImpl.IsPatched(9))
			{
				return WrappersManagerImpl.GetPatch(9).__Gen_Wrap_7(raw);
			}
			if (string.IsNullOrEmpty(raw) || raw.IndexOf('%') < 0)
			{
				return raw;
			}
			try
			{
				return Uri.UnescapeDataString(raw);
			}
			catch (Exception ex)
			{
				Log.Warning(ZString.Format("[DeepLinkApplier] 参数解码失败，按原值使用: {0}, {1}", raw, ex.Message));
				return raw;
			}
		}

		private static void ApplyDeepLinkParamValue()
		{
			if (WrappersManagerImpl.IsPatched(38))
			{
				WrappersManagerImpl.GetPatch(38).__Gen_Wrap_28();
				return;
			}
			ApplyLauncherLogLevel();
			SetPatchOptionsValue();
			SetGameOptionsValue();
		}

		private static void ApplyLauncherLogLevel()
		{
			string value;
			if (WrappersManagerImpl.IsPatched(39))
			{
				WrappersManagerImpl.GetPatch(39).__Gen_Wrap_28();
			}
			else if (TryGetDeepLinkString("logLevel", out value))
			{
				if (!TryParseLogLevel(value, out var level))
				{
					PrintWarning("logLevel", value);
					return;
				}
				GameOptions.HasLauncherMinLogLevel = true;
				GameOptions.LauncherMinLogLevel = (int)level;
				LogManager.ChangeLogLevel(level);
			}
		}

		private static bool TryParseLogLevel(string raw, out LogLevel level)
		{
			if (WrappersManagerImpl.IsPatched(41))
			{
				return WrappersManagerImpl.GetPatch(41).__Gen_Wrap_25(raw, out level);
			}
			level = LogLevel.Warning;
			if (string.IsNullOrEmpty(raw))
			{
				return false;
			}
			if (Enum.TryParse<LogLevel>(raw, ignoreCase: true, out level))
			{
				return level != LogLevel.None;
			}
			return false;
		}

		private static bool TryGetDeepLinkString(string key, out string value)
		{
			if (WrappersManagerImpl.IsPatched(40))
			{
				return WrappersManagerImpl.GetPatch(40).__Gen_Wrap_24(key, out value);
			}
			value = string.Empty;
			if (string.IsNullOrEmpty(key))
			{
				return false;
			}
			return s_deepLinkParam.TryGetValue(key, out value);
		}

		private static bool TryGetDeepLinkBool(string key, out bool value)
		{
			if (WrappersManagerImpl.IsPatched(46))
			{
				return WrappersManagerImpl.GetPatch(46).__Gen_Wrap_29(key, out value);
			}
			value = false;
			if (!TryGetDeepLinkString(key, out var value2))
			{
				return false;
			}
			return bool.TryParse(value2, out value);
		}

		private static bool TryGetDeepLinkUInt(string key, out uint value)
		{
			if (WrappersManagerImpl.IsPatched(47))
			{
				return WrappersManagerImpl.GetPatch(47).__Gen_Wrap_30(key, out value);
			}
			value = 0u;
			if (!TryGetDeepLinkString(key, out var value2))
			{
				return false;
			}
			return uint.TryParse(value2, out value);
		}

		private static void SetPatchOptionsValue()
		{
			if (WrappersManagerImpl.IsPatched(45))
			{
				WrappersManagerImpl.GetPatch(45).__Gen_Wrap_28();
				return;
			}
			if (TryGetDeepLinkBool("skipPatch", out var value))
			{
				PatchOptions.EnableSkipPatch = value;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器启用跳过Patch: {0}", value));
			}
			if (TryGetDeepLinkBool("isPatchGray", out var value2))
			{
				PatchOptions.EnablePatchGray = value2;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器启用灰度: {0}", value2));
				if (value2 && TryGetDeepLinkString("grayUserName", out var value3))
				{
					PatchOptions.GrayUserName = value3;
					Log.Info(ZString.Format("[DeepLinkApplier] 启动器设置灰度用户ID: {0}", value3));
				}
			}
			if (TryGetDeepLinkBool("clearPatch", out var value4))
			{
				PatchOptions.EnableClearPatch = value4;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器启用清理Patch: {0}", value4));
			}
			if (TryGetDeepLinkBool("loadLog", out var value5))
			{
				PatchOptions.EnableLoadPathLog = value5;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器启用加载路径日志: {0}", value5));
			}
			if (TryGetDeepLinkBool("resLoadRepair", out var value6))
			{
				PatchOptions.EnableResLoadRepair = value6;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器启用资源加载修复: {0}", value6));
			}
			if (TryGetDeepLinkString("patchEnv", out var value7))
			{
				if (string.Equals(value7, "PreRelease", StringComparison.OrdinalIgnoreCase))
				{
					PatchOptions.DolphinPrePublish = true;
					Log.Info("[DeepLinkApplier] 启动器设置Patch环境为预发布");
				}
				else if (string.Equals(value7, "Release", StringComparison.OrdinalIgnoreCase))
				{
					PatchOptions.DolphinPrePublish = false;
					Log.Info("[DeepLinkApplier] 启动器设置Patch环境为发布");
				}
				else
				{
					PrintWarning("patchEnv", value7);
				}
			}
			if (TryGetDeepLinkUInt("patchChannel", out var value8))
			{
				PatchOptions.OverridePatchChannel = value8;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器设置渠道号: {0}", value8));
			}
			if (TryGetDeepLinkUInt("pufferId", out var value9))
			{
				PatchOptions.PufferProductId = value9;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器设置pufferId: {0}", value9));
			}
		}

		private static void SetGameOptionsValue()
		{
			if (WrappersManagerImpl.IsPatched(48))
			{
				WrappersManagerImpl.GetPatch(48).__Gen_Wrap_28();
				return;
			}
			if (TryGetDeepLinkBool("enableDebug", out var value))
			{
				GameOptions.EnableDebug = value;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器启用调试: {0}", value));
			}
			if (TryGetDeepLinkBool("auto_connect_hotupdate_debug_server", out var value2))
			{
				GameOptions.EnableAutoConnectHotupdateDebugServer = value2;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器启用自动连接热更服务器: {0}", value2));
			}
			if (TryGetDeepLinkBool("autoConnectRelay", out var value3))
			{
				GameOptions.HasAutoConnectRelayServer = true;
				GameOptions.AutoConnectRelayServer = value3;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器设置自动连接中转服务器: {0}", value3));
			}
			if (TryGetDeepLinkString("relayServers", out var value4))
			{
				GameOptions.RelayServerUrls.Clear();
				string[] array = value4.Split(new char[2] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					if (text.Length > 0 && !GameOptions.RelayServerUrls.Contains(text))
					{
						GameOptions.RelayServerUrls.Add(text);
					}
				}
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器设置中转服务器列表: {0}", string.Join(", ", GameOptions.RelayServerUrls)));
			}
			if (TryGetDeepLinkString("relayUser", out var value5))
			{
				GameOptions.RelayUserTag = value5;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器设置中转配对标识: {0}", value5));
			}
			if (TryGetDeepLinkString("dbgTok", out var value6) && !string.IsNullOrEmpty(value6))
			{
				TryGetDeepLinkString("dbgMk", out var value7);
				Log.Info(ZString.Format("[DeepLinkApplier] 收到调试网关凭证 tokLen={0} mkLen={1}", value6.Length, value7?.Length ?? 0));
				GameOptions.SetDbgGwCredential(value6, value7);
			}
			if (TryGetDeepLinkBool("Enable_AALoadDll", out var value8))
			{
				GameOptions.EnableAALoadDll = value8;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器启用Addressables Load Dll: {0}", value8));
			}
			if (TryGetDeepLinkString("gameEnv", out var value9))
			{
				if (Enum.TryParse<GameEnvironment>(value9, ignoreCase: true, out var result))
				{
					GameOptions.VGameEnv = result;
					Log.Info(ZString.Format("[DeepLinkApplier] 启动器设置游戏环境: {0}", value9));
				}
				else
				{
					PrintWarning("gameEnv", value9);
				}
			}
			if (TryGetDeepLinkBool("EnableWegame", out var value10))
			{
				GameOptions.EnableWeGameLaunch = value10;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器是否使用wegame: {0}", value10));
			}
			if (TryGetDeepLinkBool("EnableMSDKChangeEnvKey", out var value11))
			{
				GameOptions.MSDKChaneEnvEnable = value11;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器启动是否允许MSDK切换环境: {0}", value11));
			}
			if (TryGetDeepLinkBool("msdkEnv", out var value12))
			{
				GameOptions.MSDKFormal = value12;
				Log.Info(ZString.Format("[DeepLinkApplier] 启动器启动是否是MSDK正式环境: {0}", value12));
			}
		}

		private static void PrintWarning(string key, string value)
		{
			if (WrappersManagerImpl.IsPatched(42))
			{
				WrappersManagerImpl.GetPatch(42).__Gen_Wrap_23(key, value);
			}
			else
			{
				Log.Warning(ZString.Format("[DeepLinkApplier] 非法的启动器参数{0}-{1}", key, value));
			}
		}

		public static Dictionary<string, string> GetDeepLinkParamDict()
		{
			if (WrappersManagerImpl.IsPatched(50))
			{
				return WrappersManagerImpl.GetPatch(50).__Gen_Wrap_31();
			}
			return s_deepLinkParam;
		}
	}
}
