namespace Game.Base.Debug
{
	public class FrameSyncDebug
	{
		public enum LogLevel
		{
			Error,
			Assert,
			Warning,
			Log,
			Exception
		}

		public delegate void PrintMessage(string message);

		public static PrintMessage __logfunc = null;

		public static PrintMessage __errorfunc = null;

		public static PrintMessage __warningfunc = null;

		public static PrintMessage __storyFlowLog = null;

		public static bool EnableLog = (byte)(1) != 0;

		public static bool EnableStoryFlowLog = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public static int logLevel = 2;

		private static int m_frameIndex = 0;

		private static object recordingOwner;

		private static bool recordingOpen;

		public static void StoryFlowLog(string message)
		{
			if (EnableStoryFlowLog && __storyFlowLog != null)
			{
				switch (0)
				{
				}
				__storyFlowLog(message);
			}
		}

		public static void Log(string message)
		{
			if (!EnableLog)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (logLevel >= 3 && __logfunc != null)
					{
						break;
					}
					return;
				case 0:
					__logfunc(message);
					return;
				}
				num = 0;
			}
		}

		public static void LogFormat(string format, params object[] args)
		{
			if (!EnableLog)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					__logfunc(ZString.Format((string)(format), (args)));
					return;
				}
				if (logLevel >= 3 && __logfunc != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void LogError(string message)
		{
			if (!EnableLog)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					__errorfunc(message);
					return;
				}
				if (logLevel >= 0 && __errorfunc != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void LogErrorFormat(string format, params object[] args)
		{
			if (!EnableLog)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					__errorfunc(ZString.Format((string)(format), (args)));
					return;
				}
				if (logLevel >= ExprUtility.Multiply((-1691519837), (0)) && __errorfunc != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void LogWarning(string message)
		{
			if (!EnableLog)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (logLevel >= 2 && __warningfunc != null)
					{
						break;
					}
					return;
				case 0:
					__warningfunc(message);
					return;
				}
				num = 0;
			}
		}

		public static void LogWarningFormat(string format, params object[] args)
		{
			if (!EnableLog)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					__warningfunc(ZString.Format((string)(format), (args)));
					return;
				}
				if (logLevel >= 2 && __warningfunc != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static void BeginRecording(object owner)
		{
						goto __obf_state_277_default;
			__obf_state_277_1:
				FrameSyncDebug.EndRecording((recordingOwner));
				goto IL_0039;
			__obf_state_277_default:
				if (!TraceRt.IsInstrumented)
				{
					return;
				}
				if (recordingOpen)
				{
					goto __obf_state_277_1;
				}
				goto IL_0039;
			__obf_state_277_0:
				{
					recordingOwner = null;
					TraceRt.Begin();
					recordingOwner = owner;
					recordingOpen = (byte)(1) != 0;
					TraceRt.Frame((0));
					return;
				}
			IL_0039:
				goto __obf_state_277_0;


		}

		public static void AdvanceRecording(object owner, int frame)
		{
			if (!recordingOpen)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (recordingOwner == owner)
					{
						break;
					}
					return;
				case 1:
					TraceRt.Frame((frame));
					return;
				}
				num = 1;
			}
		}

		public static void EndRecording(object owner)
		{
			if (!recordingOpen)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (recordingOwner != owner)
					{
						return;
					}
					break;
				case 1:
					recordingOpen = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					try
					{
						switch (0)
						{
						}
						TraceRt.End();
						return;
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						FrameSyncDebug.LogError((string)(ex.ToString()));
						return;
					}
				}
				num = 1;
			}
		}

		public static void ReleaseRecording(object owner)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (recordingOwner != owner)
					{
						return;
					}
					break;
				case 0:
					FrameSyncDebug.EndRecording((owner));
					recordingOwner = null;
					return;
				}
				num = 0;
			}
		}

		public static bool CanReadIncidentTrace(object owner)
		{
			return ((owner != null) ? 0 : 1) switch
			{
				1 => (byte)(0) != 0, 
				_ => recordingOwner == owner, 
			};
		}

		public static void EnterFrame(int frameIndex)
		{
			m_frameIndex = frameIndex;
		}

		[Conditional("ENABLE_LOG_FRAME")]
		public static void LogFrame(string message)
		{
			FrameSyncDebug.Log((string)(ZString.Concat((string)("#"), (m_frameIndex), (string)(":"), (string)(message))));
		}

		public static void LogFrameError(string message)
		{
			FrameSyncDebug.LogError((string)(ZString.Concat((string)("#"), (m_frameIndex), (string)(":"), (string)(message))));
		}

		public static void LogFrameWarning(string message)
		{
			FrameSyncDebug.LogWarning((string)(ZString.Concat((string)("#"), (m_frameIndex), (string)(":"), (string)(message))));
		}

		[Conditional("Macro45402939")]
		public static void BeginTrack()
		{
		}

		[Conditional("Macro45402939")]
		public static void EnterTrackFrame(int frameIndex)
		{
		}

		[Conditional("Macro45402939")]
		public static void EndTrack()
		{
		}

		[Conditional("Macro45402939")]
		public static void IgnoreTrack()
		{
		}

		[Conditional("Macro45402939")]
		public static void LogTrack(int hash)
		{
		}

		[Conditional("Macro45402939")]
		public static void LogTrack(int hash, int arg1)
		{
		}

		[Conditional("Macro45402939")]
		public static void LogTrack(int hash, int arg1, int arg2)
		{
		}

		[Conditional("Macro45402939")]
		public static void LogTrack(int hash, int arg1, int arg2, int arg3)
		{
		}

		[Conditional("Macro45402939")]
		public static void LogTrack(int hash, int arg1, int arg2, int arg3, int arg4)
		{
		}

		[Conditional("Macro45402939")]
		public static void LogTrack(int hash, int arg1, int arg2, int arg3, int arg4, int arg5)
		{
		}

		[Conditional("Macro45402939")]
		public static void LogTrack(int hash, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6)
		{
		}

		[Conditional("Macro45402939")]
		public static void LogTrack(int hash, int arg1, int arg2, int arg3, int arg4, int arg5, int arg6, int arg7)
		{
		}

		[Conditional("ENABLE_PROFILER")]
		public static void BeginSample(string token)
		{
		}

		[Conditional("ENABLE_PROFILER")]
		public static void EndSample()
		{
		}
	}
}
