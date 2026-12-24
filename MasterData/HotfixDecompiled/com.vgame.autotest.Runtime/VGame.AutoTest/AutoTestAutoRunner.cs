namespace VGame.AutoTest
{
	public static class AutoTestAutoRunner
	{
		public const string ConfigFileName = "auto_test_init.json";

		private static bool s_triggered;

		private static Queue<string> s_queue;

		private static float s_speed = 1f;

		private static float s_loginToReplayDelay;

		private static bool s_queueRunning;

		private static bool s_queueArchiveActive;

		private static int s_totalCaseCount;

		private static int s_completedCaseCount;

		internal static bool IsQueueRunning => s_queueRunning;

		public static void RequestEditorNewAccountAutoRun()
		{
		}

		public static void ClearEditorNewAccountAutoRun()
		{
		}

		private static bool HasEditorNewAccountAutoRun()
		{
			return false;
		}

		private static bool ConsumeEditorNewAccountAutoRun()
		{
			bool flag = HasEditorNewAccountAutoRun();
			if (flag)
			{
				ClearEditorNewAccountAutoRun();
			}
			return flag;
		}

		public static void TryRunOnce()
		{
			if (s_triggered)
			{
				return;
			}
			s_triggered = true;
			try
			{
				bool flag = ConsumeEditorNewAccountAutoRun();
				AutoTestInitConfig autoTestInitConfig = LoadConfig();
				if (autoTestInitConfig == null)
				{
					if (flag)
					{
						AutoTestLog.Warn("AutoRun: 新号启动请求已消费，但 auto_test_init.json 不可用，未启动自动化测试。");
					}
					return;
				}
				if (!autoTestInitConfig.IsEnabled && !flag)
				{
					AutoTestLog.Info("AutoRun: disabled by config.");
					return;
				}
				if (flag && !autoTestInitConfig.IsEnabled)
				{
					AutoTestLog.Info("AutoRun: 新号启动的一次性请求已消费；本次忽略 auto_test_init.json 的 enabled=0，其余配置保持原样。");
				}
				s_speed = ((autoTestInitConfig.Speed > 0f) ? autoTestInitConfig.Speed : 1f);
				s_loginToReplayDelay = ((autoTestInitConfig.LoginToReplayDelay > 0f) ? autoTestInitConfig.LoginToReplayDelay : 0f);
				s_queue = new Queue<string>();
				if (autoTestInitConfig.Cases != null)
				{
					foreach (string @case in autoTestInitConfig.Cases)
					{
						if (!string.IsNullOrWhiteSpace(@case))
						{
							s_queue.Enqueue(@case.Trim());
						}
					}
				}
				AutoTestManager instance = AutoTestManager.Instance;
				if (s_queue.Count > 0 && instance != null && instance.State != AutoTestState.Idle)
				{
					AutoTestLog.Warn("AutoRun: a recording or standalone replay is already active; queue not started.");
					s_queue = null;
				}
				else if (s_queue.Count <= 0 || BeginQueueArchive())
				{
					if (autoTestInitConfig.IsQQAutoLoginEnabled)
					{
						AutoTestLog.Info("AutoRun: QQ auto-login is configured but turned off. Skipping token login.");
					}
					if (s_queue.Count == 0)
					{
						AutoTestLog.Warn("AutoRun: enabled but no cases and no auto-login configured.");
						return;
					}
					AutoTestLog.Info($"AutoRun: starting {s_queue.Count} case(s) at {s_speed}x.");
					PlayNext();
				}
			}
			catch (Exception arg)
			{
				AutoTestLog.Error($"AutoRun: unexpected error, auto-run skipped: {arg}");
				FinishQueue("AutoRun initialization threw an exception");
			}
		}

		private static void StartAutoLoginWithToken(int[] zoneIds, string qqOpenId, string qqToken, int qqChannelId)
		{
			try
			{
				Type type = FindTypeByShortName("AutoTestLoginBridge");
				if (type == null)
				{
					AutoTestLog.Error("AutoRun: AutoTestLoginBridge not found — cannot QQ token login. Aborting.");
					FinishQueue("QQ auto-login bridge not found");
					return;
				}
				MethodInfo method = type.GetMethod("StartAutoLoginWithToken", BindingFlags.Static | BindingFlags.Public);
				if (method == null)
				{
					AutoTestLog.Error("AutoRun: AutoTestLoginBridge.StartAutoLoginWithToken not found. Aborting.");
					FinishQueue("QQ auto-login method not found");
					return;
				}
				Action<bool> action = OnAutoLoginDone;
				Action<string, string, int> action2 = OnTokenRefreshed;
				method.Invoke(null, new object[6] { zoneIds, qqOpenId, qqToken, qqChannelId, action, action2 });
			}
			catch (Exception arg)
			{
				AutoTestLog.Error($"AutoRun: StartAutoLoginWithToken reflection error: {arg}");
				FinishQueue("QQ auto-login reflection failed");
			}
		}

		private static void OnTokenRefreshed(string qqOpenId, string qqToken, int qqChannelId)
		{
			try
			{
				bool flag = TestCaseStorage.SaveRawConfig("auto_test_init.json", (Dictionary<string, object> dict) =>
				{
					dict["qqAutoLogin"] = 1;
					dict["qqOpenId"] = qqOpenId ?? "";
					dict["qqToken"] = qqToken ?? "";
					dict["qqChannelId"] = ((qqChannelId > 0) ? qqChannelId : 2);
				});
				AutoTestLog.Info(string.Format("AutoRun: token write-back {0} (openId={1}, channelId={2}).", flag ? "succeeded" : "FAILED", qqOpenId, qqChannelId));
			}
			catch (Exception arg)
			{
				AutoTestLog.Error($"AutoRun: OnTokenRefreshed error: {arg}");
			}
		}

		private static void OnAutoLoginDone(bool success)
		{
			if (!success)
			{
				AutoTestLog.Error("AutoRun: auto-login failed, aborting (cases will NOT be replayed).");
				FinishQueue("auto-login failed");
				return;
			}
			AutoTestLog.Info("AutoRun: auto-login succeeded.");
			if (s_queue == null || s_queue.Count == 0)
			{
				AutoTestLog.Info("AutoRun: no cases to replay after login.");
				FinishQueue("auto-login completed with no replay cases");
				return;
			}
			if (s_loginToReplayDelay > 0f)
			{
				AutoTestManager autoTestManager = AutoTestManager.EnsureInstance();
				if (autoTestManager != null)
				{
					AutoTestLog.Info($"AutoRun: login done, waiting {s_loginToReplayDelay}s before replaying {s_queue.Count} case(s) at {s_speed}x.");
					autoTestManager.RunDelayed(s_loginToReplayDelay, PlayNext);
					return;
				}
			}
			AutoTestLog.Info($"AutoRun: starting {s_queue.Count} case(s) at {s_speed}x.");
			PlayNext();
		}

		private static Type FindTypeByShortName(string shortName)
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				Type[] types;
				try
				{
					types = assembly.GetTypes();
				}
				catch (ReflectionTypeLoadException ex)
				{
					types = ex.Types;
				}
				catch
				{
					continue;
				}
				if (types == null)
				{
					continue;
				}
				Type[] array = types;
				foreach (Type type in array)
				{
					if (type != null && type.Name == shortName)
					{
						return type;
					}
				}
			}
			return null;
		}

		public static bool IsFeatureEnabled()
		{
			AutoTestInitConfig autoTestInitConfig = LoadConfig();
			if (autoTestInitConfig != null)
			{
				if (!autoTestInitConfig.IsEnabled)
				{
					return HasEditorNewAccountAutoRun();
				}
				return true;
			}
			return false;
		}

		private static AutoTestInitConfig LoadConfig()
		{
			string value = TestCaseStorage.LoadRawConfig("auto_test_init.json");
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			try
			{
				return JsonConvert.DeserializeObject<AutoTestInitConfig>(value);
			}
			catch (Exception ex)
			{
				AutoTestLog.Error("AutoRun: failed to parse auto_test_init.json: " + ex.Message);
				return null;
			}
		}

		private static bool BeginQueueArchive()
		{
			if (s_queueRunning)
			{
				return s_queueArchiveActive;
			}
			if (s_queue == null || s_queue.Count == 0)
			{
				return false;
			}
			s_queueRunning = true;
			s_totalCaseCount = s_queue.Count;
			s_completedCaseCount = 0;
			AutoTestLog.Begin($"AutoRun queue ({s_totalCaseCount} case(s))");
			s_queueArchiveActive = AutoTestLog.IsActive;
			if (!s_queueArchiveActive)
			{
				s_queueRunning = false;
				s_queue = null;
				s_totalCaseCount = 0;
				s_completedCaseCount = 0;
				return false;
			}
			AutoTestLog.Info($"===== AutoRun queue started: {s_totalCaseCount} case(s), speed={s_speed}x =====");
			return true;
		}

		private static void FinishQueue(string reason)
		{
			int num = s_queue?.Count ?? 0;
			if (s_queueArchiveActive)
			{
				AutoTestLog.Info($"===== AutoRun queue ended: {s_completedCaseCount}/{s_totalCaseCount} case(s) completed, " + $"{num} remaining ({reason}) =====");
				AutoTestLog.End(reason);
				s_queueArchiveActive = false;
			}
			s_queue = null;
			s_queueRunning = false;
			s_totalCaseCount = 0;
			s_completedCaseCount = 0;
		}

		private static void PlayNext()
		{
			try
			{
				if (s_queue == null || s_queue.Count == 0)
				{
					AutoTestLog.Info("AutoRun: all cases finished.");
					FinishQueue("all cases completed");
					return;
				}
				AutoTestManager autoTestManager = AutoTestManager.EnsureInstance();
				if (autoTestManager == null)
				{
					AutoTestLog.Error("AutoRun: AutoTestManager unavailable (application quitting?). Aborting.");
					FinishQueue("AutoTestManager unavailable");
					return;
				}
				string text = s_queue.Dequeue();
				int num = s_completedCaseCount + 1;
				AutoTestLog.Info($"===== Case {num}/{s_totalCaseCount}: '{text}' started " + $"({s_queue.Count} remaining) =====");
				autoTestManager.PauseReplayOnRetryTimeout = !Application.isBatchMode;
				autoTestManager.StartReplay(text, OnCaseComplete, s_speed, ownsLogArchive: false);
				if (autoTestManager.State != AutoTestState.Replaying || autoTestManager.CurrentTestCaseName != text)
				{
					AutoTestLog.Error("AutoRun: failed to start '" + text + "' (missing, unloadable, or manager occupied). " + $"Aborting sequence ({s_queue.Count} case(s) skipped).");
					FinishQueue("failed to start case '" + text + "'");
				}
			}
			catch (Exception arg)
			{
				AutoTestLog.Error($"AutoRun: PlayNext threw, aborting sequence: {arg}");
				FinishQueue("PlayNext threw an exception");
			}
		}

		private static void OnCaseComplete(ReplayResult result)
		{
			try
			{
				s_completedCaseCount++;
				string text = result?.TestCaseName ?? "<unknown>";
				AutoTestLog.Info($"===== Case {s_completedCaseCount}/{s_totalCaseCount}: '{text}' finished: " + ((result != null) ? result.ToString() : "<null result>") + " =====");
				if (result == null || !result.Success)
				{
					AutoTestLog.Error($"AutoRun: case failed, aborting sequence ({s_queue?.Count ?? 0} case(s) skipped).");
					FinishQueue("case '" + text + "' failed or was stopped");
				}
				else
				{
					PlayNext();
				}
			}
			catch (Exception arg)
			{
				AutoTestLog.Error($"AutoRun: OnCaseComplete threw, aborting sequence: {arg}");
				FinishQueue("OnCaseComplete threw an exception");
			}
		}
	}
}
