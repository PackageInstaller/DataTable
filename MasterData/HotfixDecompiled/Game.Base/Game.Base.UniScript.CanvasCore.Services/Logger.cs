namespace Game.Base.UniScript.CanvasCore.Services
{
	public static class Logger
	{
		public struct Message
		{
			private WeakReference<object> _contextRef;

			public LogLevel type;

			public string text;

			public string tag;

			public object context
			{
				get
				{
					int num = 1;
					object target;
					while (true)
					{
						switch (num)
						{
						case 0:
							_contextRef.TryGetTarget(out target);
							break;
						default:
							target = null;
							if (_contextRef != null)
							{
								goto IL_003a;
							}
							break;
						}
						break;
						IL_003a:
						num = 0;
					}
					return target;
				}
				set
				{
					_contextRef = new WeakReference<object>(value);
				}
			}

			public bool IsValid()
			{
				return (string.IsNullOrEmpty(text) ? 1 : 0) == 0;
			}
		}

		public delegate bool LogHandler(Message message);

		public static void AddListener(LogHandler callback)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				UniScriptLogger.AddListener((Game.Base.UniScript.CanvasCore.Services.Logger.LogHandler)(callback));
				return;
			}
			TraceRt.E0((469412623));
			goto IL_0032;
		}

		public static void RemoveListener(LogHandler callback)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				UniScriptLogger.RemoveListener((Game.Base.UniScript.CanvasCore.Services.Logger.LogHandler)(callback));
				return;
			}
			TraceRt.E0((ExprUtility.Add((2059935243), (-1952611811))));
			goto IL_0038;
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		public static void Log(object message, string tag = null, object context = null)
		{
			UniScriptLogger.Write((LogLevel)(2), (message), (string)(tag), (context));
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		public static void LogWarning(object message, string tag = null, object context = null)
		{
			UniScriptLogger.Write((LogLevel)(3), (message), (string)(tag), (context));
		}

		[Conditional("DEVELOPMENT_BUILD")]
		[Conditional("UNITY_EDITOR")]
		public static void LogError(object message, string tag = null, object context = null)
		{
			UniScriptLogger.Write((LogLevel)(4), (message), (string)(tag), (context));
		}

		public static void LogException(Exception exception, string tag = null, object context = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				UniScriptLogger.Write((LogLevel)(5), (exception), (string)(tag), (context));
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-306089372), (-493474321))));
			goto IL_0049;
		}
	}
}
