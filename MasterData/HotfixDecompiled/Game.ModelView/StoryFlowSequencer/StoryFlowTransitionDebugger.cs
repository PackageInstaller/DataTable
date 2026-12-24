namespace StoryFlowSequencer
{
	public static class StoryFlowTransitionDebugger
	{
		public const string PREFIX = "[StoryFlow-Trans]";

		public static bool IsEnabled = (byte)(0) != 0;

		public static bool LogHandoffEvents = (byte)(1) != 0;

		public static bool LogRequestEvents = (byte)(1) != 0;

		public static bool LogFrameEvents = (byte)(0) != 0;

		public static bool LogPipelineEvents = (byte)(1) != 0;

		public static bool LogContextEvents = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public static int FilterScopeId = 0;

		private const string FULL_PREFIX = "[StoryFlow-Trans]";

		public static void EnableStandard()
		{
			IsEnabled = (byte)(1) != 0;
			LogHandoffEvents = (byte)(1) != 0;
			LogRequestEvents = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			LogFrameEvents = (byte)(0) != 0;
			LogPipelineEvents = (byte)(1) != 0;
			LogContextEvents = (byte)(0) != 0;
		}

		public static void EnableAll()
		{
			IsEnabled = (byte)(1) != 0;
			LogHandoffEvents = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			LogRequestEvents = (byte)(1) != 0;
			LogFrameEvents = (byte)(1) != 0;
			LogPipelineEvents = (byte)(1) != 0;
			LogContextEvents = (byte)(1) != 0;
		}

		public static void DisableAll()
		{
			IsEnabled = (byte)(0) != 0;
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		public static void LogHandoff(string message, int scopeId = 0)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowTransitionDebugger.ShouldLog(((LogHandoffEvents ? ((byte)1) : ((byte)0))) != 0, (scopeId)))
					{
						return;
					}
					break;
				case 0:
					StoryFlowTransitionDebugger.DebugLog((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[HANDOFF] "), (string)(message))));
					return;
				}
				num = 0;
			}
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		public static void LogRequest(string message, int scopeId = 0)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowTransitionDebugger.ShouldLog(((LogRequestEvents ? ((byte)1) : ((byte)0))) != 0, (scopeId)))
					{
						return;
					}
					break;
				case 1:
					StoryFlowTransitionDebugger.DebugLog((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[REQUEST] "), (string)(message))));
					return;
				}
				num = 1;
			}
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		public static void LogFrame(string message, int scopeId = 0)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowTransitionDebugger.ShouldLog(((LogFrameEvents ? ((byte)1) : ((byte)0))) != 0, (scopeId)))
					{
						return;
					}
					break;
				case 1:
					StoryFlowTransitionDebugger.DebugLog((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[FRAME:"), (Time.frameCount), (string)("] "), (string)(message))));
					return;
				}
				num = 1;
			}
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		public static void LogPipeline(string message, int scopeId = 0)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowTransitionDebugger.ShouldLog(((LogPipelineEvents ? ((byte)1) : ((byte)0))) != 0, (scopeId)))
					{
						return;
					}
					break;
				case 0:
					StoryFlowTransitionDebugger.DebugLog((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[PIPE] "), (string)(message))));
					return;
				}
				num = 0;
			}
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		public static void LogContext(string message, int scopeId = 0)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowTransitionDebugger.ShouldLog(((LogContextEvents ? ((byte)1) : ((byte)0))) != 0, (scopeId)))
					{
						return;
					}
					break;
				case 1:
					StoryFlowTransitionDebugger.DebugLog((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[CTX] "), (string)(message))));
					return;
				}
				num = 1;
			}
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		public static void LogWarn(string message, int scopeId = 0)
		{
			if (!IsEnabled)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowTransitionDebugger.ScopePasses((scopeId)))
					{
						return;
					}
					break;
				case 1:
					StoryFlowTransitionDebugger.DebugLogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[WARN] "), (string)(message))));
					return;
				}
				num = 1;
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool ShouldLogPipeline(int scopeId = 0)
		{
			return (byte)(0) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool ShouldLogHandoff(int scopeId = 0)
		{
			return (byte)(0) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool ShouldLogRequest(int scopeId = 0)
		{
			return (byte)(0) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool ShouldLogFrame(int scopeId = 0)
		{
			return (byte)(0) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool ShouldLogContext(int scopeId = 0)
		{
			return (byte)(0) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static bool ShouldLogWarn(int scopeId = 0)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		[MethodImpl((MethodImplOptions)256)]
		private static void DebugLog(string message)
		{
			StoryFlowSequencerDebug.Log((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[StoryFlow-Trans]"), (string)(message))), (UnityEngine.Object)(null));
		}

		[MethodImpl((MethodImplOptions)256)]
		private static void DebugLogWarning(string message)
		{
			StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[StoryFlow-Trans]"), (string)(message))), (UnityEngine.Object)(null));
		}

		[MethodImpl((MethodImplOptions)256)]
		private static bool ShouldLog(bool categoryEnabled, int scopeId)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return StoryFlowTransitionDebugger.ScopePasses((scopeId));
				case 1:
					return (byte)(0) != 0;
				}
				num = ((IsEnabled & categoryEnabled) ? 2 : 1);
			}
		}

		[MethodImpl((MethodImplOptions)256)]
		private static bool ScopePasses(int scopeId)
		{
			return ((FilterScopeId == 0 || scopeId == 0) ? 0 : 1) switch
			{
				0 => (byte)(1) != 0, 
				_ => scopeId == FilterScopeId, 
			};
		}
	}
}
