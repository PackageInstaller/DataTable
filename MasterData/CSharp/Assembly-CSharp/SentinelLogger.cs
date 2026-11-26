using System;
using UnityEngine;

public sealed class SentinelLogger : ILogHandler
{
	private readonly ILogHandler _inner;

	private readonly Func<Exception, bool> _filter;

	public SentinelLogger(ILogHandler inner, Func<Exception, bool> filter = null)
	{
		_inner = inner ?? Debug.unityLogger.logHandler;
		_filter = filter;
	}

	public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
	{
		_inner.LogFormat(logType, context, format, args);
	}

	public void LogException(Exception exception, UnityEngine.Object context)
	{
		_inner.LogException(exception, context);
		if (exception != null)
		{
			bool flag;
			if (_filter != null)
			{
				flag = _filter(exception);
			}
			else
			{
				string text = exception.ToString();
				flag = text.IndexOf("UnityEngine.Rendering", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf(".Rendering.Azur", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("ScriptableRenderContext", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			if (flag)
			{
				BakeSentinel.Capture(exception);
			}
		}
	}
}
