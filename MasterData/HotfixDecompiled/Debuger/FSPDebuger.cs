public static class FSPDebuger
{
	public static bool EnableLogTrack = true;

	public static bool EnableLogFrame = false;

	public static bool EnableLogFrameVerbose = false;

	public static int TrackBufferSize = 100;

	public static int ListLogTrackCapacityStep = 1024;

	public static bool EnableLogTrackInternal = false;

	private static int ms_currFrameIndex;

	private static LogTrackLoopQueue ms_currLogTrackQueue = new LogTrackLoopQueue(TrackBufferSize);

	private static LogTrackFrame ms_currLogTrackFrame;

	private static ILogTrackList<ushort> ms_currLogTrackItems = new LogTrackListEmpty<ushort>();

	private static ILogTrackList<int> ms_currLogTrackArgs = new LogTrackListEmpty<int>();

	private static LogTrackPdbFile ms_pdb;

	private static Assembly ms_Assembly;

	public static int GetRealUsedMemorySize()
	{
		return ms_currLogTrackQueue.GetMemorySize();
	}

	public static void BeginTrack()
	{
		Debuger.LogVerbose();
		ms_currLogTrackQueue = new LogTrackLoopQueue(TrackBufferSize);
		ms_currLogTrackItems = new LogTrackListEmpty<ushort>();
		ms_currLogTrackArgs = new LogTrackListEmpty<int>();
		EnableLogTrackInternal = EnableLogTrack;
	}

	public static void EndTrack()
	{
		Debuger.LogVerbose();
		EnableLogTrackInternal = false;
	}

	public static LogTrackFile CreateTrackFile(int errorFrameIndex = 0)
	{
		if (ms_currLogTrackQueue == null)
		{
			return null;
		}
		LogTrackFile logTrackFile = new LogTrackFile();
		logTrackFile.errorFrameIndex = errorFrameIndex;
		logTrackFile.frames = ms_currLogTrackQueue.ToList();
		logTrackFile.saveDateTime = DateTime.Now.ToString();
		logTrackFile.Flush();
		return logTrackFile;
	}

	public static string SaveTrack(int errorFrameIndex = 0)
	{
		LogTrackFile logTrackFile = CreateTrackFile(errorFrameIndex);
		if (logTrackFile == null)
		{
			Debuger.LogError("LogTrackFile无法创建！");
			return null;
		}
		string text = GenLogTrackFileFullPath((errorFrameIndex > 0) ? "Error" : "Normal");
		Debuger.Log(text);
		logTrackFile.Save(text);
		return text;
	}

	public static string SaveTrackAsText(string logTrackPdbPath, int errorFrameIndex = 0)
	{
		LogTrackFile logTrackFile = CreateTrackFile(errorFrameIndex);
		if (logTrackFile == null)
		{
			Debuger.LogError("LogTrackFile无法创建！");
			return null;
		}
		if (ms_pdb == null)
		{
			ms_pdb = LogTrackPdbFile.Open(logTrackPdbPath);
		}
		if (ms_pdb == null)
		{
			Debuger.LogError("LogPdb无法打开！");
			return null;
		}
		string text = GenLogTrackFileFullPath((errorFrameIndex > 0) ? "Error" : "Normal", "log");
		Debuger.Log(text);
		logTrackFile.SaveAsText(text, ms_pdb);
		return text;
	}

	public static void EnterTrackFrame(int frameIndex)
	{
		if (EnableLogTrackInternal)
		{
			ms_currLogTrackFrame = ms_currLogTrackQueue.GetNext();
			ms_currLogTrackFrame.frameIndex = frameIndex;
			ms_currFrameIndex = frameIndex;
			ms_currLogTrackItems = ms_currLogTrackFrame.items_internal;
			ms_currLogTrackItems.Clear();
			ms_currLogTrackArgs = ms_currLogTrackFrame.args_internal;
			ms_currLogTrackArgs.Clear();
		}
	}

	public static string GenLogTrackFileFullPath(string tag, string ext = "bin")
	{
		string text = Debuger.CheckLogFileDir();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		string text2 = Debuger.GenLogFileName();
		text2 = text2.Replace(".log", "_LogTrack_" + tag + "." + ext);
		return text + text2;
	}

	public static void LogTrack(int hash)
	{
		if (BattleCallContext.Current != EBattleCallContext.ExternalRead)
		{
			ms_currLogTrackItems.Add((ushort)((hash << 3) | 0));
		}
	}

	public static void LogTrack(int hash, int arg1)
	{
		if (BattleCallContext.Current != EBattleCallContext.ExternalRead)
		{
			ms_currLogTrackItems.Add((ushort)((hash << 3) | 1));
			ms_currLogTrackArgs.Add(arg1);
		}
	}

	public static void LogTrack(int hash, int arg1, int arg2)
	{
		if (BattleCallContext.Current != EBattleCallContext.ExternalRead)
		{
			ms_currLogTrackItems.Add((ushort)((hash << 3) | 2));
			ms_currLogTrackArgs.Add(arg1);
			ms_currLogTrackArgs.Add(arg2);
		}
	}

	public static void LogTrack(int hash, int arg1, int arg2, int arg3)
	{
		if (BattleCallContext.Current != EBattleCallContext.ExternalRead)
		{
			ms_currLogTrackItems.Add((ushort)((hash << 3) | 3));
			ms_currLogTrackArgs.Add(arg1);
			ms_currLogTrackArgs.Add(arg2);
			ms_currLogTrackArgs.Add(arg3);
		}
	}

	public static void LogTrack(int hash, int arg1, int arg2, int arg3, int arg4)
	{
		if (BattleCallContext.Current != EBattleCallContext.ExternalRead)
		{
			ms_currLogTrackItems.Add((ushort)((hash << 3) | 4));
			ms_currLogTrackArgs.Add(arg1);
			ms_currLogTrackArgs.Add(arg2);
			ms_currLogTrackArgs.Add(arg3);
			ms_currLogTrackArgs.Add(arg4);
		}
	}

	public static void LogTrack(int hash, int arg1, int arg2, int arg3, int arg4, int arg5)
	{
		if (BattleCallContext.Current != EBattleCallContext.ExternalRead)
		{
			ms_currLogTrackItems.Add((ushort)((hash << 3) | 5));
			ms_currLogTrackArgs.Add(arg1);
			ms_currLogTrackArgs.Add(arg2);
			ms_currLogTrackArgs.Add(arg3);
			ms_currLogTrackArgs.Add(arg4);
			ms_currLogTrackArgs.Add(arg5);
		}
	}

	public static void LogTrack(int hash, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6)
	{
		if (BattleCallContext.Current != EBattleCallContext.ExternalRead)
		{
			ms_currLogTrackItems.Add((ushort)((hash << 3) | 6));
			ms_currLogTrackArgs.Add(arg1);
			ms_currLogTrackArgs.Add(arg2);
			ms_currLogTrackArgs.Add(arg3);
			ms_currLogTrackArgs.Add(arg4);
			ms_currLogTrackArgs.Add(arg5);
			ms_currLogTrackArgs.Add(arg6);
		}
	}

	public static void LogTrack(int hash, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7)
	{
		if (BattleCallContext.Current != EBattleCallContext.ExternalRead)
		{
			ms_currLogTrackItems.Add((ushort)((hash << 3) | 7));
			ms_currLogTrackArgs.Add(arg1);
			ms_currLogTrackArgs.Add(arg2);
			ms_currLogTrackArgs.Add(arg3);
			ms_currLogTrackArgs.Add(arg4);
			ms_currLogTrackArgs.Add(arg5);
			ms_currLogTrackArgs.Add(arg6);
			ms_currLogTrackArgs.Add(arg7);
		}
	}

	private static string GetLogCaller(ILogFrameTag obj)
	{
		StackTrace stackTrace = new StackTrace(2, fNeedFileInfo: false);
		if (stackTrace != null)
		{
			if (null == ms_Assembly)
			{
				ms_Assembly = typeof(Debuger).Assembly;
			}
			for (int i = 0; i < stackTrace.FrameCount; i++)
			{
				MethodBase method = stackTrace.GetFrame(i).GetMethod();
				if (method.Module.Assembly != ms_Assembly)
				{
					if (obj == null)
					{
						return method.DeclaringType.Name + "::" + method.Name;
					}
					return obj.LOG_TAG + "::" + method.Name;
				}
			}
		}
		return "";
	}

	private static void AppendLogVerbos(string caller, string message, bool enableStack = false)
	{
		Debuger.Internal_Log("Frame#" + ms_currFrameIndex + ":" + caller + "() " + message);
	}

	private static void AppendLog(string caller, string message, bool enableStack = false)
	{
		Debuger.Internal_Log("Frame#" + ms_currFrameIndex + ":" + caller + "() " + message);
	}

	private static void AppendLogWarning(string caller, string message, bool enableStack = false)
	{
		Debuger.Internal_LogWarning("Frame#" + ms_currFrameIndex + ":" + caller + "() " + message);
	}

	private static void AppendLogError(string caller, string message, bool enableStack = false)
	{
		Debuger.Internal_LogError("Frame#" + ms_currFrameIndex + ":" + caller + "() " + message);
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameVerbose(this ILogFrameTag obj)
	{
		if (EnableLogFrameVerbose && EnableLogFrame)
		{
			AppendLog(GetLogCaller(obj), "");
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameVerbose(this ILogFrameTag obj, object message)
	{
		if (EnableLogFrameVerbose && EnableLogFrame)
		{
			AppendLog(GetLogCaller(obj), message.ToString());
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameVerbose(this ILogFrameTag obj, string format, params object[] args)
	{
		if (EnableLogFrameVerbose && EnableLogFrame)
		{
			AppendLog(GetLogCaller(obj), string.Format(format, args));
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameVerbose()
	{
		if (EnableLogFrameVerbose && EnableLogFrame)
		{
			AppendLog(GetLogCaller(null), "");
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameVerbose(string message)
	{
		if (EnableLogFrameVerbose && EnableLogFrame)
		{
			AppendLog(GetLogCaller(null), message);
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameVerbose(string format, params object[] args)
	{
		if (EnableLogFrameVerbose && EnableLogFrame)
		{
			AppendLog(GetLogCaller(null), string.Format(format, args));
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrame(this ILogFrameTag obj)
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(obj), "");
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrame(this ILogFrameTag obj, object message)
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(obj), message.ToString());
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrame(this ILogFrameTag obj, string format, params object[] args)
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(obj), string.Format(format, args));
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrame()
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(null), "");
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrame(object message)
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(null), message.ToString());
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrame(string format, params object[] args)
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(null), string.Format(format, args));
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameStack(this ILogFrameTag obj)
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(obj), "", enableStack: true);
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameStack(this ILogFrameTag obj, object message)
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(obj), message.ToString(), enableStack: true);
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameStack(this ILogFrameTag obj, string format, params object[] args)
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(obj), string.Format(format, args), enableStack: true);
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameStack(object message)
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(null), message.ToString(), enableStack: true);
		}
	}

	[Conditional("ENABLE_LOG_FRAME")]
	public static void LogFrameStack(string format, params object[] args)
	{
		if (EnableLogFrame)
		{
			AppendLog(GetLogCaller(null), string.Format(format, args), enableStack: true);
		}
	}

	public static void LogFrameWarning(this ILogFrameTag obj)
	{
		AppendLogWarning(GetLogCaller(obj), "");
	}

	public static void LogFrameWarning(this ILogFrameTag obj, object message)
	{
		AppendLogWarning(GetLogCaller(obj), message.ToString());
	}

	public static void LogFrameWarning(this ILogFrameTag obj, string format, params object[] args)
	{
		AppendLogWarning(GetLogCaller(obj), string.Format(format, args));
	}

	public static void LogFrameWarning(string format, params object[] args)
	{
		AppendLogWarning(GetLogCaller(null), string.Format(format, args));
	}

	public static void LogFrameWarning(object message)
	{
		AppendLogWarning(GetLogCaller(null), message.ToString());
	}

	public static void LogFrameWarning()
	{
		AppendLogWarning(GetLogCaller(null), "");
	}

	public static void LogFrameError(this ILogFrameTag obj)
	{
		AppendLogError(GetLogCaller(obj), "", enableStack: true);
	}

	public static void LogFrameError(this ILogFrameTag obj, object message)
	{
		AppendLogError(GetLogCaller(obj), message.ToString(), enableStack: true);
	}

	public static void LogFrameError(this ILogFrameTag obj, string format, params object[] args)
	{
		AppendLogError(GetLogCaller(obj), string.Format(format, args), enableStack: true);
	}

	public static void LogFrameError(string format, params object[] args)
	{
		AppendLogError(GetLogCaller(null), string.Format(format, args));
	}

	public static void LogFrameError(object message)
	{
		AppendLogError(GetLogCaller(null), message.ToString());
	}
}
