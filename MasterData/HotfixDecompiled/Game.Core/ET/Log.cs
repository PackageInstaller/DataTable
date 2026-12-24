namespace ET
{
	public static class Log
	{
		private static Microsoft.Extensions.Logging.ILogger logger = LogManager.Logger;

		public const string LogPrefix = "BattleInfo: ";

		public const string Default = "[Default]";

		public const string Combo = "[Combo]";

		public const string Perform = "[Perform]";

		public const string Input = "[Input]";

		public const string ComboDetail = "[Combo Detail]";

		public const string SelectPerform = "[Select Perform]";

		public const string RegisterPerform = "[Register Perform]";

		public const string UnRegisterPerform = "[UnRegister Perform]";

		public const string TryUsePerform = "[Try Use Perform]";

		public const string BattlePointTryPerform = "[BattlePoint Try Perform]";

		public const string PerformDetail = "[Perform Detail]";

		public const string AddToken = "[Add Token]";

		public const string UseToken = "[Use Token]";

		public const string ClearToken = "[Clear Token]";

		public const string BattlePointStart = "[BattlePoint Start]";

		public const string BattlePointEnd = "[BattlePoint End]";

		public const string DirectorSkill = "[DirectorSkill]";

		public const string Turn = "[Turn]";

		public const string ChangeDef = "[Change Def]";

		public const string Skill = "[Skill]";

		public const string Node = "[Node]";

		public const string Damage = "[Damage]";

		public const string DebugStr = "[Debug]";

		public const string ErrorStr = "[Error]";

		public static readonly Dictionary<BattleLogTag, string> LogTagTable = new Dictionary<BattleLogTag, string>
		{
			{
				BattleLogTag.Default,
				"[Default]"
			},
			{
				BattleLogTag.Combo,
				"[Combo]"
			},
			{
				BattleLogTag.Perform,
				"[Perform]"
			},
			{
				BattleLogTag.Input,
				"[Input]"
			},
			{
				BattleLogTag.ComboDetail,
				"[Combo Detail]"
			},
			{
				BattleLogTag.SelectPerform,
				"[Select Perform]"
			},
			{
				BattleLogTag.RegisterPerform,
				"[Register Perform]"
			},
			{
				BattleLogTag.UnRegisterPerform,
				"[UnRegister Perform]"
			},
			{
				BattleLogTag.TryUsePerform,
				"[Try Use Perform]"
			},
			{
				BattleLogTag.BattlePointTryPerform,
				"[BattlePoint Try Perform]"
			},
			{
				BattleLogTag.PerformDetail,
				"[Perform Detail]"
			},
			{
				BattleLogTag.AddToken,
				"[Add Token]"
			},
			{
				BattleLogTag.UseToken,
				"[Use Token]"
			},
			{
				BattleLogTag.ClearToken,
				"[Clear Token]"
			},
			{
				BattleLogTag.BattlePointStart,
				"[BattlePoint Start]"
			},
			{
				BattleLogTag.BattlePointEnd,
				"[BattlePoint End]"
			},
			{
				BattleLogTag.DirectorSkill,
				"[DirectorSkill]"
			},
			{
				BattleLogTag.Turn,
				"[Turn]"
			},
			{
				BattleLogTag.ChangeDef,
				"[Change Def]"
			},
			{
				BattleLogTag.Skill,
				"[Skill]"
			},
			{
				BattleLogTag.Node,
				"[Node]"
			},
			{
				BattleLogTag.Damage,
				"[Damage]"
			},
			{
				BattleLogTag.Debug,
				"[Debug]"
			},
			{
				BattleLogTag.Error,
				"[Error]"
			}
		};

		public static readonly Dictionary<LogFilterType, List<string>> LogFilter = new Dictionary<LogFilterType, List<string>>
		{
			{
				LogFilterType.Default,
				new List<string> { "BattleInfo: [Default]" }
			},
			{
				LogFilterType.Turn,
				new List<string> { "BattleInfo: [Turn]", "BattleInfo: [Perform]", "BattleInfo: [Combo]" }
			},
			{
				LogFilterType.Input,
				new List<string> { "BattleInfo: [Input]" }
			},
			{
				LogFilterType.Token,
				new List<string> { "BattleInfo: [Add Token]", "BattleInfo: [Use Token]", "BattleInfo: [Clear Token]" }
			},
			{
				LogFilterType.BattlePoint,
				new List<string> { "BattleInfo: [BattlePoint Start]", "BattleInfo: [BattlePoint End]" }
			},
			{
				LogFilterType.Perform,
				new List<string> { "BattleInfo: [Try Use Perform]", "BattleInfo: [BattlePoint Try Perform]", "BattleInfo: [Register Perform]", "BattleInfo: [UnRegister Perform]", "BattleInfo: [Perform]", "BattleInfo: [Perform Detail]" }
			},
			{
				LogFilterType.Combo,
				new List<string> { "BattleInfo: [Combo]", "BattleInfo: [Combo Detail]" }
			},
			{
				LogFilterType.ChangeDef,
				new List<string> { "BattleInfo: [Change Def]" }
			},
			{
				LogFilterType.Skill,
				new List<string> { "BattleInfo: [Skill]" }
			},
			{
				LogFilterType.Node,
				new List<string> { "BattleInfo: [Node]" }
			},
			{
				LogFilterType.Debug,
				new List<string> { "BattleInfo: [Debug]", "BattleInfo: [Error]" }
			},
			{
				LogFilterType.Damage,
				new List<string> { "BattleInfo: [Damage]" }
			}
		};

		private static readonly ConcurrentDictionary<string, string> LogStateCache = new ConcurrentDictionary<string, string>();

		[ThreadStatic]
		private static LogKey LastKey;

		public static bool EnableStateLog = false;

		public static Func<int> BattleFrameGetter;

		[Conditional("UNITY_EDITOR")]
		public static void LogList<T>(string title, IEnumerable<T> list, Func<T, string> formatter = null)
		{
		}

		[MethodImpl((MethodImplOptions)256)]
		[DebuggerStepThrough]
		public static void Info(string msg)
		{
			if (WrappersManagerImpl.IsPatched(36))
			{
				WrappersManagerImpl.GetPatch(36).__Gen_Wrap_4(msg);
			}
			else
			{
				ZLog(LogLevel.Information, default, null, msg);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[DebuggerStepThrough]
		public static void Debug(string msg)
		{
			if (WrappersManagerImpl.IsPatched(425))
			{
				WrappersManagerImpl.GetPatch(425).__Gen_Wrap_4(msg);
			}
			else
			{
				ZLog(LogLevel.Debug, default, null, msg);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[DebuggerStepThrough]
		public static void Warning(string msg)
		{
			if (WrappersManagerImpl.IsPatched(10))
			{
				WrappersManagerImpl.GetPatch(10).__Gen_Wrap_4(msg);
			}
			else
			{
				ZLog(LogLevel.Warning, default, null, msg);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[IDTag(0)]
		[DebuggerStepThrough]
		public static void Error(string msg)
		{
			if (WrappersManagerImpl.IsPatched(32))
			{
				WrappersManagerImpl.GetPatch(32).__Gen_Wrap_4(msg);
				return;
			}
			ZLog(LogLevel.Error, default, null, msg);
			LogBattleInfo(BattleLogTag.Error, msg);
		}

		[MethodImpl((MethodImplOptions)256)]
		[IDTag(1)]
		[DebuggerStepThrough]
		public static void Error(Exception e)
		{
			if (WrappersManagerImpl.IsPatched(207))
			{
				WrappersManagerImpl.GetPatch(207).__Gen_Wrap_4(e);
			}
			else
			{
				ZLog(LogLevel.Error, default, e, e.Message);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		[DebuggerStepThrough]
		public static void Assert(bool condition, string message)
		{
			if (WrappersManagerImpl.IsPatched(426))
			{
				WrappersManagerImpl.GetPatch(426).__Gen_Wrap_172(condition, message);
			}
			else if (!condition)
			{
				ZLog(LogLevel.Error, default, null, message);
			}
		}

		[DebuggerStepThrough]
		public static void OnCurrentDomainOnUnhandledException(object sender, UnhandledExceptionEventArgs e)
		{
			if (WrappersManagerImpl.IsPatched(427))
			{
				WrappersManagerImpl.GetPatch(427).__Gen_Wrap_23(sender, e);
			}
			else
			{
				Error(e.ExceptionObject.ToString());
			}
		}

		public static void LogInfo<T1>(string format, T1 arg1)
		{
			ZLog(LogLevel.Information, default, null, format, arg1);
		}

		public static void LogInfo<T1>(EventId eventId, string format, T1 arg1)
		{
			ZLog(LogLevel.Information, eventId, null, format, arg1);
		}

		public static void LogInfo<T1>(Exception exception, string format, T1 arg1)
		{
			ZLog(LogLevel.Information, default, exception, format, arg1);
		}

		public static void LogInfo<T1>(EventId eventId, Exception exception, string format, T1 arg1)
		{
			ZLog(LogLevel.Information, eventId, exception, format, arg1);
		}

		public static void LogInfoWithPayload<TPayload, T1>(TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Information, default, null, payload, format, arg1);
		}

		public static void LogInfoWithPayload<TPayload, T1>(EventId eventId, TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Information, eventId, null, payload, format, arg1);
		}

		public static void LogInfoWithPayload<TPayload, T1>(Exception exception, TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Information, default, exception, payload, format, arg1);
		}

		public static void LogInfoWithPayload<TPayload, T1>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Information, eventId, exception, payload, format, arg1);
		}

		public static void LogWarning<T1>(string format, T1 arg1)
		{
			ZLog(LogLevel.Warning, default, null, format, arg1);
		}

		public static void LogWarning<T1>(EventId eventId, string format, T1 arg1)
		{
			ZLog(LogLevel.Warning, eventId, null, format, arg1);
		}

		public static void LogWarning<T1>(Exception exception, string format, T1 arg1)
		{
			ZLog(LogLevel.Warning, default, exception, format, arg1);
		}

		public static void LogWarning<T1>(EventId eventId, Exception exception, string format, T1 arg1)
		{
			ZLog(LogLevel.Warning, eventId, exception, format, arg1);
		}

		public static void LogWarningWithPayload<TPayload, T1>(TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Warning, default, null, payload, format, arg1);
		}

		public static void LogWarningWithPayload<TPayload, T1>(EventId eventId, TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, null, payload, format, arg1);
		}

		public static void LogWarningWithPayload<TPayload, T1>(Exception exception, TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Warning, default, exception, payload, format, arg1);
		}

		public static void LogWarningWithPayload<TPayload, T1>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, exception, payload, format, arg1);
		}

		public static void LogError<T1>(string format, T1 arg1)
		{
			ZLog(LogLevel.Error, default, null, format, arg1);
		}

		public static void LogError<T1>(EventId eventId, string format, T1 arg1)
		{
			ZLog(LogLevel.Error, eventId, null, format, arg1);
		}

		public static void LogError<T1>(Exception exception, string format, T1 arg1)
		{
			ZLog(LogLevel.Error, default, exception, format, arg1);
		}

		public static void LogError<T1>(EventId eventId, Exception exception, string format, T1 arg1)
		{
			ZLog(LogLevel.Error, eventId, exception, format, arg1);
		}

		public static void LogErrorWithPayload<TPayload, T1>(TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Error, default, null, payload, format, arg1);
		}

		public static void LogErrorWithPayload<TPayload, T1>(EventId eventId, TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Error, eventId, null, payload, format, arg1);
		}

		public static void LogErrorWithPayload<TPayload, T1>(Exception exception, TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Error, default, exception, payload, format, arg1);
		}

		public static void LogErrorWithPayload<TPayload, T1>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1)
		{
			ZLogWithPayload(LogLevel.Error, eventId, exception, payload, format, arg1);
		}

		public static void LogInfo<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Information, default, null, format, arg1, arg2);
		}

		public static void LogInfo<T1, T2>(EventId eventId, string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Information, eventId, null, format, arg1, arg2);
		}

		public static void LogInfo<T1, T2>(Exception exception, string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Information, default, exception, format, arg1, arg2);
		}

		public static void LogInfo<T1, T2>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Information, eventId, exception, format, arg1, arg2);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2>(TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Information, default, null, payload, format, arg1, arg2);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Information, eventId, null, payload, format, arg1, arg2);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Information, default, exception, payload, format, arg1, arg2);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Information, eventId, exception, payload, format, arg1, arg2);
		}

		public static void LogWarning<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Warning, default, null, format, arg1, arg2);
		}

		public static void LogWarning<T1, T2>(EventId eventId, string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Warning, eventId, null, format, arg1, arg2);
		}

		public static void LogWarning<T1, T2>(Exception exception, string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Warning, default, exception, format, arg1, arg2);
		}

		public static void LogWarning<T1, T2>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Warning, eventId, exception, format, arg1, arg2);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2>(TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Warning, default, null, payload, format, arg1, arg2);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, null, payload, format, arg1, arg2);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Warning, default, exception, payload, format, arg1, arg2);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, exception, payload, format, arg1, arg2);
		}

		public static void LogError<T1, T2>(string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Error, default, null, format, arg1, arg2);
		}

		public static void LogError<T1, T2>(EventId eventId, string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Error, eventId, null, format, arg1, arg2);
		}

		public static void LogError<T1, T2>(Exception exception, string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Error, default, exception, format, arg1, arg2);
		}

		public static void LogError<T1, T2>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2)
		{
			ZLog(LogLevel.Error, eventId, exception, format, arg1, arg2);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2>(TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Error, default, null, payload, format, arg1, arg2);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Error, eventId, null, payload, format, arg1, arg2);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Error, default, exception, payload, format, arg1, arg2);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2)
		{
			ZLogWithPayload(LogLevel.Error, eventId, exception, payload, format, arg1, arg2);
		}

		public static void LogInfo<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Information, default, null, format, arg1, arg2, arg3);
		}

		public static void LogInfo<T1, T2, T3>(EventId eventId, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Information, eventId, null, format, arg1, arg2, arg3);
		}

		public static void LogInfo<T1, T2, T3>(Exception exception, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Information, default, exception, format, arg1, arg2, arg3);
		}

		public static void LogInfo<T1, T2, T3>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Information, eventId, exception, format, arg1, arg2, arg3);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3>(TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Information, default, null, payload, format, arg1, arg2, arg3);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Information, eventId, null, payload, format, arg1, arg2, arg3);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Information, default, exception, payload, format, arg1, arg2, arg3);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Information, eventId, exception, payload, format, arg1, arg2, arg3);
		}

		public static void LogWarning<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Warning, default, null, format, arg1, arg2, arg3);
		}

		public static void LogWarning<T1, T2, T3>(EventId eventId, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Warning, eventId, null, format, arg1, arg2, arg3);
		}

		public static void LogWarning<T1, T2, T3>(Exception exception, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Warning, default, exception, format, arg1, arg2, arg3);
		}

		public static void LogWarning<T1, T2, T3>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Warning, eventId, exception, format, arg1, arg2, arg3);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3>(TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Warning, default, null, payload, format, arg1, arg2, arg3);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, null, payload, format, arg1, arg2, arg3);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Warning, default, exception, payload, format, arg1, arg2, arg3);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, exception, payload, format, arg1, arg2, arg3);
		}

		public static void LogError<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Error, default, null, format, arg1, arg2, arg3);
		}

		public static void LogError<T1, T2, T3>(EventId eventId, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Error, eventId, null, format, arg1, arg2, arg3);
		}

		public static void LogError<T1, T2, T3>(Exception exception, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Error, default, exception, format, arg1, arg2, arg3);
		}

		public static void LogError<T1, T2, T3>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLog(LogLevel.Error, eventId, exception, format, arg1, arg2, arg3);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3>(TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Error, default, null, payload, format, arg1, arg2, arg3);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Error, eventId, null, payload, format, arg1, arg2, arg3);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Error, default, exception, payload, format, arg1, arg2, arg3);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			ZLogWithPayload(LogLevel.Error, eventId, exception, payload, format, arg1, arg2, arg3);
		}

		public static void LogInfo<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Information, default, null, format, arg1, arg2, arg3, arg4);
		}

		public static void LogInfo<T1, T2, T3, T4>(EventId eventId, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Information, eventId, null, format, arg1, arg2, arg3, arg4);
		}

		public static void LogInfo<T1, T2, T3, T4>(Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Information, default, exception, format, arg1, arg2, arg3, arg4);
		}

		public static void LogInfo<T1, T2, T3, T4>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Information, eventId, exception, format, arg1, arg2, arg3, arg4);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3, T4>(TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Information, default, null, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3, T4>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Information, eventId, null, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3, T4>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Information, default, exception, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3, T4>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Information, eventId, exception, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogWarning<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Warning, default, null, format, arg1, arg2, arg3, arg4);
		}

		public static void LogWarning<T1, T2, T3, T4>(EventId eventId, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Warning, eventId, null, format, arg1, arg2, arg3, arg4);
		}

		public static void LogWarning<T1, T2, T3, T4>(Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Warning, default, exception, format, arg1, arg2, arg3, arg4);
		}

		public static void LogWarning<T1, T2, T3, T4>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Warning, eventId, exception, format, arg1, arg2, arg3, arg4);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3, T4>(TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Warning, default, null, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3, T4>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, null, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3, T4>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Warning, default, exception, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3, T4>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, exception, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogError<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Error, default, null, format, arg1, arg2, arg3, arg4);
		}

		public static void LogError<T1, T2, T3, T4>(EventId eventId, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Error, eventId, null, format, arg1, arg2, arg3, arg4);
		}

		public static void LogError<T1, T2, T3, T4>(Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Error, default, exception, format, arg1, arg2, arg3, arg4);
		}

		public static void LogError<T1, T2, T3, T4>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLog(LogLevel.Error, eventId, exception, format, arg1, arg2, arg3, arg4);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3, T4>(TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Error, default, null, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3, T4>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Error, eventId, null, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3, T4>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Error, default, exception, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3, T4>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			ZLogWithPayload(LogLevel.Error, eventId, exception, payload, format, arg1, arg2, arg3, arg4);
		}

		public static void LogInfo<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Information, default, null, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogInfo<T1, T2, T3, T4, T5>(EventId eventId, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Information, eventId, null, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogInfo<T1, T2, T3, T4, T5>(Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Information, default, exception, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogInfo<T1, T2, T3, T4, T5>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Information, eventId, exception, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3, T4, T5>(TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Information, default, null, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3, T4, T5>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Information, eventId, null, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3, T4, T5>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Information, default, exception, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogInfoWithPayload<TPayload, T1, T2, T3, T4, T5>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Information, eventId, exception, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogWarning<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Warning, default, null, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogWarning<T1, T2, T3, T4, T5>(EventId eventId, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Warning, eventId, null, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogWarning<T1, T2, T3, T4, T5>(Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Warning, default, exception, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogWarning<T1, T2, T3, T4, T5>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Warning, eventId, exception, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3, T4, T5>(TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Warning, default, null, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3, T4, T5>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, null, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3, T4, T5>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Warning, default, exception, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogWarningWithPayload<TPayload, T1, T2, T3, T4, T5>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, exception, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogError<T1, T2, T3, T4, T5>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Error, default, null, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogError<T1, T2, T3, T4, T5>(EventId eventId, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Error, eventId, null, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogError<T1, T2, T3, T4, T5>(Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Error, default, exception, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogError<T1, T2, T3, T4, T5>(EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLog(LogLevel.Error, eventId, exception, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3, T4, T5>(TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Error, default, null, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3, T4, T5>(EventId eventId, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Error, eventId, null, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3, T4, T5>(Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Error, default, exception, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		public static void LogErrorWithPayload<TPayload, T1, T2, T3, T4, T5>(EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			ZLogWithPayload(LogLevel.Error, eventId, exception, payload, format, arg1, arg2, arg3, arg4, arg5);
		}

		[IDTag(0)]
		public static void LogInfo(string message)
		{
			if (WrappersManagerImpl.IsPatched(34))
			{
				WrappersManagerImpl.GetPatch(34).__Gen_Wrap_4(message);
			}
			else
			{
				ZLog(LogLevel.Information, default, null, message);
			}
		}

		[IDTag(1)]
		public static void LogInfo(EventId eventId, string message)
		{
			if (WrappersManagerImpl.IsPatched(428))
			{
				WrappersManagerImpl.GetPatch(428).__Gen_Wrap_173(eventId, message);
			}
			else
			{
				ZLog(LogLevel.Information, eventId, null, message);
			}
		}

		[IDTag(2)]
		public static void LogInfo(Exception exception, string message)
		{
			if (WrappersManagerImpl.IsPatched(429))
			{
				WrappersManagerImpl.GetPatch(429).__Gen_Wrap_23(exception, message);
			}
			else
			{
				ZLog(LogLevel.Information, default, exception, message);
			}
		}

		[IDTag(3)]
		public static void LogInfo(EventId eventId, Exception exception, string message)
		{
			if (WrappersManagerImpl.IsPatched(430))
			{
				WrappersManagerImpl.GetPatch(430).__Gen_Wrap_174(eventId, exception, message);
			}
			else
			{
				ZLog(LogLevel.Information, eventId, exception, message);
			}
		}

		public static void LogInfoWithPayload<TPayload>(TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Information, default, null, payload, message);
		}

		public static void LogInfoWithPayload<TPayload>(EventId eventId, TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Information, eventId, null, payload, message);
		}

		public static void LogInfoWithPayload<TPayload>(Exception exception, TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Information, default, exception, payload, message);
		}

		public static void LogInfoWithPayload<TPayload>(EventId eventId, Exception exception, TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Information, eventId, exception, payload, message);
		}

		[IDTag(1)]
		public static void LogWarning(string message)
		{
			if (WrappersManagerImpl.IsPatched(431))
			{
				WrappersManagerImpl.GetPatch(431).__Gen_Wrap_4(message);
			}
			else
			{
				LogWarning(default(EventId), (Exception)null, message);
			}
		}

		[IDTag(2)]
		public static void LogWarning(EventId eventId, string message)
		{
			if (WrappersManagerImpl.IsPatched(433))
			{
				WrappersManagerImpl.GetPatch(433).__Gen_Wrap_173(eventId, message);
			}
			else
			{
				LogWarning(eventId, (Exception)null, message);
			}
		}

		[IDTag(3)]
		public static void LogWarning(Exception exception, string message)
		{
			if (WrappersManagerImpl.IsPatched(434))
			{
				WrappersManagerImpl.GetPatch(434).__Gen_Wrap_23(exception, message);
			}
			else
			{
				LogWarning(default(EventId), exception, message);
			}
		}

		[IDTag(0)]
		public static void LogWarning(EventId eventId, Exception exception, string message)
		{
			if (WrappersManagerImpl.IsPatched(432))
			{
				WrappersManagerImpl.GetPatch(432).__Gen_Wrap_174(eventId, exception, message);
			}
			else
			{
				ZLog(LogLevel.Warning, eventId, exception, message);
			}
		}

		public static void LogWarningWithPayload<TPayload>(TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Warning, default, null, payload, message);
		}

		public static void LogWarningWithPayload<TPayload>(EventId eventId, TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, null, payload, message);
		}

		public static void LogWarningWithPayload<TPayload>(Exception exception, TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Warning, default, exception, payload, message);
		}

		public static void LogWarningWithPayload<TPayload>(EventId eventId, Exception exception, TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Warning, eventId, exception, payload, message);
		}

		[IDTag(0)]
		public static void LogError(string message)
		{
			if (WrappersManagerImpl.IsPatched(435))
			{
				WrappersManagerImpl.GetPatch(435).__Gen_Wrap_4(message);
			}
			else
			{
				ZLog(LogLevel.Error, default, null, message);
			}
		}

		[IDTag(1)]
		public static void LogError(object obj)
		{
			if (WrappersManagerImpl.IsPatched(436))
			{
				WrappersManagerImpl.GetPatch(436).__Gen_Wrap_4(obj);
			}
			else
			{
				LogError(obj.ToString());
			}
		}

		[IDTag(2)]
		public static void LogError(EventId eventId, string message)
		{
			if (WrappersManagerImpl.IsPatched(437))
			{
				WrappersManagerImpl.GetPatch(437).__Gen_Wrap_173(eventId, message);
			}
			else
			{
				ZLog(LogLevel.Error, eventId, null, message);
			}
		}

		[IDTag(3)]
		public static void LogError(Exception exception, string message)
		{
			if (WrappersManagerImpl.IsPatched(438))
			{
				WrappersManagerImpl.GetPatch(438).__Gen_Wrap_23(exception, message);
			}
			else
			{
				ZLog(LogLevel.Error, default, exception, message);
			}
		}

		[IDTag(4)]
		public static void LogError(EventId eventId, Exception exception, string message)
		{
			if (WrappersManagerImpl.IsPatched(439))
			{
				WrappersManagerImpl.GetPatch(439).__Gen_Wrap_174(eventId, exception, message);
			}
			else
			{
				ZLog(LogLevel.Error, eventId, exception, message);
			}
		}

		public static void LogErrorWithPayload<TPayload>(TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Error, default, null, payload, message);
		}

		public static void LogErrorWithPayload<TPayload>(EventId eventId, TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Error, eventId, null, payload, message);
		}

		public static void LogErrorWithPayload<TPayload>(Exception exception, TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Error, default, exception, payload, message);
		}

		public static void LogErrorWithPayload<TPayload>(EventId eventId, Exception exception, TPayload payload, string message)
		{
			ZLogWithPayload(LogLevel.Error, eventId, exception, payload, message);
		}

		private static void ZLog(LogLevel logLevel, EventId eventId, Exception exception, string message)
		{
			if (WrappersManagerImpl.IsPatched(11))
			{
				WrappersManagerImpl.GetPatch(11).__Gen_Wrap_6(logLevel, eventId, exception, message);
				return;
			}
			logger.Log(logLevel, eventId, new MessageLogState<object>(null, (logLevel >= LogLevel.Warning) ? ZString.Concat(message, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : message), exception, (MessageLogState<object> state, Exception? ex) => state.Message);
		}

		private static void ZLog<T1>(LogLevel logLevel, EventId eventId, Exception exception, string format, T1 arg1)
		{
			logger.Log(logLevel, eventId, new FormatLogState<object, T1>(null, (logLevel >= LogLevel.Warning) ? ZString.Concat(format, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : format, arg1), exception, (FormatLogState<object, T1> state, Exception? ex) => ZString.Format(state.Format, state.Arg1));
		}

		private static void ZLog<T1, T2>(LogLevel logLevel, EventId eventId, Exception exception, string format, T1 arg1, T2 arg2)
		{
			logger.Log(logLevel, eventId, new FormatLogState<object, T1, T2>(null, (logLevel >= LogLevel.Warning) ? ZString.Concat(format, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : format, arg1, arg2), exception, (FormatLogState<object, T1, T2> state, Exception? ex) => ZString.Format(state.Format, state.Arg1, state.Arg2));
		}

		private static void ZLog<T1, T2, T3>(LogLevel logLevel, EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			logger.Log(logLevel, eventId, new FormatLogState<object, T1, T2, T3>(null, (logLevel >= LogLevel.Warning) ? ZString.Concat(format, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : format, arg1, arg2, arg3), exception, (FormatLogState<object, T1, T2, T3> state, Exception? ex) => ZString.Format(state.Format, state.Arg1, state.Arg2, state.Arg3));
		}

		private static void ZLog<T1, T2, T3, T4>(LogLevel logLevel, EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			logger.Log(logLevel, eventId, new FormatLogState<object, T1, T2, T3, T4>(null, (logLevel >= LogLevel.Warning) ? ZString.Concat(format, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : format, arg1, arg2, arg3, arg4), exception, (FormatLogState<object, T1, T2, T3, T4> state, Exception? ex) => ZString.Format(state.Format, state.Arg1, state.Arg2, state.Arg3, state.Arg4));
		}

		private static void ZLog<T1, T2, T3, T4, T5>(LogLevel logLevel, EventId eventId, Exception exception, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			logger.Log(logLevel, eventId, new FormatLogState<object, T1, T2, T3, T4, T5>(null, (logLevel >= LogLevel.Warning) ? ZString.Concat(format, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : format, arg1, arg2, arg3, arg4, arg5), exception, (FormatLogState<object, T1, T2, T3, T4, T5> state, Exception? ex) => ZString.Format(state.Format, state.Arg1, state.Arg2, state.Arg3, state.Arg4, state.Arg5));
		}

		private static void ZLogWithPayload<TPayload>(LogLevel logLevel, EventId eventId, Exception exception, TPayload payload, string message)
		{
			logger.Log(logLevel, eventId, new MessageLogState<TPayload>(payload, (logLevel >= LogLevel.Warning) ? ZString.Concat(message, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : message), exception, (MessageLogState<TPayload> state, Exception? ex) => state.Message);
		}

		private static void ZLogWithPayload<TPayload, T1>(LogLevel logLevel, EventId eventId, Exception exception, TPayload payload, string format, T1 arg1)
		{
			if (logLevel >= LogLevel.Warning)
			{
				logger.Log(logLevel, eventId, new FormatLogState<TPayload, T1>(payload, format, arg1), exception, (FormatLogState<TPayload, T1> state, Exception? ex) => ZString.Concat(ZString.Format(state.Format, state.Arg1), new StackTrace(2, fNeedFileInfo: true).ToString()));
			}
			else
			{
				logger.Log(logLevel, eventId, new FormatLogState<TPayload, T1>(payload, format, arg1), exception, (FormatLogState<TPayload, T1> state, Exception? ex) => ZString.Format(state.Format, state.Arg1));
			}
		}

		private static void ZLogWithPayload<TPayload, T1, T2>(LogLevel logLevel, EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2)
		{
			logger.Log(logLevel, eventId, new FormatLogState<TPayload, T1, T2>(payload, (logLevel >= LogLevel.Warning) ? ZString.Concat(format, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : format, arg1, arg2), exception, (FormatLogState<TPayload, T1, T2> state, Exception? ex) => ZString.Format(state.Format, state.Arg1, state.Arg2));
		}

		private static void ZLogWithPayload<TPayload, T1, T2, T3>(LogLevel logLevel, EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3)
		{
			logger.Log(logLevel, eventId, new FormatLogState<TPayload, T1, T2, T3>(payload, (logLevel >= LogLevel.Warning) ? ZString.Concat(format, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : format, arg1, arg2, arg3), exception, (FormatLogState<TPayload, T1, T2, T3> state, Exception? ex) => ZString.Format(state.Format, state.Arg1, state.Arg2, state.Arg3));
		}

		private static void ZLogWithPayload<TPayload, T1, T2, T3, T4>(LogLevel logLevel, EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
		{
			logger.Log(logLevel, eventId, new FormatLogState<TPayload, T1, T2, T3, T4>(payload, (logLevel >= LogLevel.Warning) ? ZString.Concat(format, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : format, arg1, arg2, arg3, arg4), exception, (FormatLogState<TPayload, T1, T2, T3, T4> state, Exception? ex) => ZString.Format(state.Format, state.Arg1, state.Arg2, state.Arg3, state.Arg4));
		}

		private static void ZLogWithPayload<TPayload, T1, T2, T3, T4, T5>(LogLevel logLevel, EventId eventId, Exception exception, TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
		{
			logger.Log(logLevel, eventId, new FormatLogState<TPayload, T1, T2, T3, T4, T5>(payload, (logLevel >= LogLevel.Warning) ? ZString.Concat(format, '\n', new StackTrace(2, fNeedFileInfo: true).ToString()) : format, arg1, arg2, arg3, arg4, arg5), exception, (FormatLogState<TPayload, T1, T2, T3, T4, T5> state, Exception? ex) => ZString.Format(state.Format, state.Arg1, state.Arg2, state.Arg3, state.Arg4, state.Arg5));
		}

		public static void LogState<T1>(LogKey key, bool append, T1 t1)
		{
			if (EnableStateLog)
			{
				LogState(key, t1.ToString(), append);
			}
		}

		public static void LogState<T1, T2>(LogKey key, bool append, T1 t1, T2 t2)
		{
			if (EnableStateLog)
			{
				LogState(key, ZString.Concat(t1, " ", t2), append);
			}
		}

		public static void LogState<T1, T2, T3>(LogKey key, bool append, T1 t1, T2 t2, T3 t3)
		{
			if (EnableStateLog)
			{
				LogState(key, ZString.Concat(t1, " ", t2, " ", t3), append);
			}
		}

		public static void LogState<T1, T2, T3, T4>(LogKey key, bool append, T1 t1, T2 t2, T3 t3, T4 t4)
		{
			if (EnableStateLog)
			{
				LogState(key, ZString.Concat(t1, " ", t2, " ", t3, " ", t4), append);
			}
		}

		public static void LogState<T1, T2, T3, T4, T5>(LogKey key, bool append, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
		{
			if (EnableStateLog)
			{
				LogState(key, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5), append);
			}
		}

		public static void LogState<T1, T2, T3, T4, T5, T6>(LogKey key, bool append, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6)
		{
			if (EnableStateLog)
			{
				LogState(key, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5, " ", t6), append);
			}
		}

		public static void LogState<T1, T2, T3, T4, T5, T6, T7>(LogKey key, bool append, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7)
		{
			if (EnableStateLog)
			{
				LogState(key, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5, " ", t6, " ", t7), append);
			}
		}

		public static void LogStateAppend<T1>(T1 t1)
		{
			if (EnableStateLog)
			{
				LogState(LastKey, t1.ToString(), append: true);
			}
		}

		public static void LogStateAppend<T1, T2>(T1 t1, T2 t2)
		{
			if (EnableStateLog)
			{
				LogState(LastKey, ZString.Concat(t1, " ", t2), append: true);
			}
		}

		public static void LogStateAppend<T1, T2, T3>(T1 t1, T2 t2, T3 t3)
		{
			if (EnableStateLog)
			{
				LogState(LastKey, ZString.Concat(t1, " ", t2, " ", t3), append: true);
			}
		}

		public static void LogStateAppend<T1, T2, T3, T4>(T1 t1, T2 t2, T3 t3, T4 t4)
		{
			if (EnableStateLog)
			{
				LogState(LastKey, ZString.Concat(t1, " ", t2, " ", t3, " ", t4), append: true);
			}
		}

		public static void LogStateAppend<T1, T2, T3, T4, T5>(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
		{
			if (EnableStateLog)
			{
				LogState(LastKey, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5), append: true);
			}
		}

		public static void LogStateAppend<T1, T2, T3, T4, T5, T6>(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6)
		{
			if (EnableStateLog)
			{
				LogState(LastKey, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5, " ", t6), append: true);
			}
		}

		public static void LogStateAppend<T1, T2, T3, T4, T5, T6, T7>(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7)
		{
			if (EnableStateLog)
			{
				LogState(LastKey, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5, " ", t6, " ", t7), append: true);
			}
		}

		public static void LogStateAppend<T1, T2, T3, T4, T5, T6, T7, T8>(T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8)
		{
			if (EnableStateLog)
			{
				LogState(LastKey, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5, " ", t6, " ", t7, " ", t8), append: true);
			}
		}

		public static void ClearLogState(LogKey key)
		{
			if (WrappersManagerImpl.IsPatched(440))
			{
				WrappersManagerImpl.GetPatch(440).__Gen_Wrap_176(key);
			}
			else if (EnableStateLog)
			{
				LastKey = key;
				LogStateCache.TryRemove(key.ToString(), out var _);
			}
		}

		public static void RetainLogStateKey(LogKey key)
		{
			if (WrappersManagerImpl.IsPatched(442))
			{
				WrappersManagerImpl.GetPatch(442).__Gen_Wrap_176(key);
			}
			else if (EnableStateLog)
			{
				LastKey = key;
			}
		}

		public static string GetLogState(LogKey key)
		{
			if (WrappersManagerImpl.IsPatched(443))
			{
				return WrappersManagerImpl.GetPatch(443).__Gen_Wrap_177(key);
			}
			if (!EnableStateLog)
			{
				return string.Empty;
			}
			if (!LogStateCache.TryGetValue(key.ToString(), out var value))
			{
				return string.Empty;
			}
			return value;
		}

		private static void LogState(LogKey key, string message, bool append)
		{
			if (WrappersManagerImpl.IsPatched(444))
			{
				WrappersManagerImpl.GetPatch(444).__Gen_Wrap_179(key, message, append);
				return;
			}
			string message2 = message;
			LastKey = key;
			string text = key.ToString();
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			if (append)
			{
				LogStateCache.AddOrUpdate(text, message2, (string _, string old) => ZString.Concat(old, message2));
			}
			else
			{
				LogStateCache[text] = message2;
			}
		}

		public static void LogBattleInfo<T1>(BattleLogTag tag, T1 t1)
		{
			if (EnableStateLog)
			{
				LogBattleInfo(tag, t1.ToString());
			}
		}

		public static void LogBattleInfo<T1, T2>(BattleLogTag tag, T1 t1, T2 t2)
		{
			if (EnableStateLog)
			{
				LogBattleInfo(tag, ZString.Concat(t1, " ", t2));
			}
		}

		public static void LogBattleInfo<T1, T2, T3>(BattleLogTag tag, T1 t1, T2 t2, T3 t3)
		{
			if (EnableStateLog)
			{
				LogBattleInfo(tag, ZString.Concat(t1, " ", t2, " ", t3));
			}
		}

		public static void LogBattleInfo<T1, T2, T3, T4>(BattleLogTag tag, T1 t1, T2 t2, T3 t3, T4 t4)
		{
			if (EnableStateLog)
			{
				LogBattleInfo(tag, ZString.Concat(t1, " ", t2, " ", t3, " ", t4));
			}
		}

		public static void LogBattleInfo<T1, T2, T3, T4, T5>(BattleLogTag tag, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5)
		{
			if (EnableStateLog)
			{
				LogBattleInfo(tag, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5));
			}
		}

		public static void LogBattleInfo<T1, T2, T3, T4, T5, T6>(BattleLogTag tag, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6)
		{
			if (EnableStateLog)
			{
				LogBattleInfo(tag, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5, " ", t6));
			}
		}

		public static void LogBattleInfo<T1, T2, T3, T4, T5, T6, T7>(BattleLogTag tag, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7)
		{
			if (EnableStateLog)
			{
				LogBattleInfo(tag, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5, " ", t6, " ", t7));
			}
		}

		public static void LogBattleInfo<T1, T2, T3, T4, T5, T6, T7, T8>(BattleLogTag tag, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, T8 t8)
		{
			if (EnableStateLog)
			{
				LogBattleInfo(tag, ZString.Concat(t1, " ", t2, " ", t3, " ", t4, " ", t5, " ", t6, " ", t7, " ", t8));
			}
		}

		private static void LogBattleInfo(BattleLogTag tag, string message)
		{
			if (WrappersManagerImpl.IsPatched(33))
			{
				WrappersManagerImpl.GetPatch(33).__Gen_Wrap_21(tag, message);
			}
			else if (EnableStateLog)
			{
				LogInfo(ZString.Concat("BattleInfo: ", LogTagTable[tag], " ", BattleFrameGetter?.Invoke() ?? Game.FixedFrames, " ", message));
			}
		}

		public static bool FilterResult(this LogFilterType type, string str)
		{
			if (WrappersManagerImpl.IsPatched(447))
			{
				return WrappersManagerImpl.GetPatch(447).__Gen_Wrap_181(type, str);
			}
			LogFilterType type2 = type;
			string str2 = str;
			return LogFilter.Where((KeyValuePair<LogFilterType, List<string>> x) => (x.Key & type2) == x.Key).Any((KeyValuePair<LogFilterType, List<string>> filter) => filter.Value.Any(str2.StartsWith));
		}
	}
}
