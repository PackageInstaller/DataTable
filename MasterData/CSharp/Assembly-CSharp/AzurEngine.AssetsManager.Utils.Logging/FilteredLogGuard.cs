using System;
using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.AssetsManager.Utils.Logging;

public readonly struct FilteredLogGuard : IDisposable
{
	private readonly ILogger _logger;

	private readonly ILogHandler _prev;

	public FilteredLogGuard(ILogHandler handlerOrNull, IEnumerable<LogType> ignoreTypes, ILogger logger = null)
	{
		_logger = logger ?? Debug.unityLogger;
		_prev = _logger.logHandler;
		ILogHandler inner = handlerOrNull ?? _prev;
		_logger.logHandler = new FilteringLogHandler(inner, ignoreTypes);
	}

	public void Dispose()
	{
		_logger.logHandler = _prev;
	}

	public static FilteredLogGuard Ignore(params LogType[] types)
	{
		return new FilteredLogGuard(null, types, Debug.unityLogger);
	}

	public static FilteredLogGuard Use(ILogHandler handlerOrNull, params LogType[] types)
	{
		return new FilteredLogGuard(handlerOrNull, types, Debug.unityLogger);
	}
}
