using System;
using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.AssetsManager.Utils.Logging;

public sealed class FilteringLogHandler : ILogHandler
{
	private readonly ILogHandler _inner;

	private readonly HashSet<LogType> _ignore;

	public FilteringLogHandler(ILogHandler inner = null, IEnumerable<LogType> ignoreTypes = null)
	{
		_inner = inner ?? Debug.unityLogger.logHandler;
		_ignore = ((ignoreTypes != null) ? new HashSet<LogType>(ignoreTypes) : null);
	}

	public void LogFormat(LogType logType, UnityEngine.Object context, string format, params object[] args)
	{
		if (_ignore == null || !_ignore.Contains(logType))
		{
			_inner.LogFormat(logType, context, format, args);
		}
	}

	public void LogException(Exception exception, UnityEngine.Object context)
	{
		_inner.LogException(exception, context);
	}
}
