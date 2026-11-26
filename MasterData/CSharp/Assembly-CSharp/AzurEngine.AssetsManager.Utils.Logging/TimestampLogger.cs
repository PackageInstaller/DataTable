using System;
using UnityEngine;

namespace AzurEngine.AssetsManager.Utils.Logging;

public class TimestampLogger : ILogHandler
{
	private readonly ILogHandler defaultLogHandler = Debug.unityLogger.logHandler;

	public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
	{
		string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
		defaultLogHandler.LogFormat(logType, context, "[" + text + "] " + format, args);
	}

	public void LogException(Exception exception, UnityEngine.Object context)
	{
		defaultLogHandler.LogException(exception, context);
	}
}
