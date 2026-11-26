using System;
using System.Collections.Generic;
using System.IO;
using AzurEngine.AssetsManager.Utils.Logging;
using AzurEngine.Profiler.Perf.Sinks;
using UnityEngine;

namespace AzurEngine.Profiler.Perf.Config;

public sealed class BakePerfConfigScope : IDisposable
{
	public sealed class Options
	{
		public string LogDir { get; set; }

		public Func<string> LogsDirProvider { get; set; }

		public ILogHandler CustomLogHandler { get; set; }

		public bool UseTimestampLogger { get; set; } = true;

		public Func<PerfConfig, PerfConfig> ConfigureConfig { get; set; }

		public bool BuildSinksOnEnter { get; set; } = true;

		public bool BuildSinksOnExit { get; set; } = true;
	}

	private readonly ILogHandler _oldHandler;

	private readonly Func<string> _oldProvider;

	private readonly PerfConfig _oldCfg;

	private readonly bool _changedHandler;

	private readonly bool _changedProvider;

	private readonly bool _changedConfig;

	private readonly Options _opts;

	private Dictionary<LogType, StackTraceLogType> _oldStackTraceMap;

	private bool _changedStackTrace;

	public BakePerfConfigScope(Options opts)
	{
		_oldStackTraceMap = new Dictionary<LogType, StackTraceLogType>(8);
		foreach (LogType value in Enum.GetValues(typeof(LogType)))
		{
			_oldStackTraceMap.set_Item(value, Application.GetStackTraceLogType(value));
		}
		Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
		Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.ScriptOnly);
		Application.SetStackTraceLogType(LogType.Error, StackTraceLogType.ScriptOnly);
		Application.SetStackTraceLogType(LogType.Exception, StackTraceLogType.Full);
		_changedStackTrace = true;
		_opts = opts ?? new Options();
		_oldHandler = Debug.unityLogger.logHandler;
		_oldProvider = PerfGlobals.LogsDirProvider;
		_oldCfg = PerfConfigIO.LoadOrDefault();
		if (_opts.CustomLogHandler != null)
		{
			Debug.unityLogger.logHandler = _opts.CustomLogHandler;
			_changedHandler = true;
		}
		else if (_opts.UseTimestampLogger)
		{
			Debug.unityLogger.logHandler = new TimestampLogger();
			_changedHandler = true;
		}
		if (_opts.LogsDirProvider != null)
		{
			PerfGlobals.LogsDirProvider = _opts.LogsDirProvider;
			_changedProvider = true;
		}
		else if (!string.IsNullOrEmpty(_opts.LogDir))
		{
			string abs = _opts.LogDir;
			if (!Path.IsPathRooted(abs))
			{
				string fullPath = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
				abs = Path.GetFullPath(Path.Combine(fullPath, _opts.LogDir));
			}
			PerfGlobals.LogsDirProvider = () => abs;
			_changedProvider = true;
		}
		PerfConfig perfConfig = _oldCfg.DeepClone();
		if (_opts.ConfigureConfig != null)
		{
			perfConfig = _opts.ConfigureConfig(perfConfig) ?? perfConfig;
		}
		else
		{
			perfConfig.enableLog = true;
			perfConfig.mirrorLogToFile = true;
			perfConfig.enableChromeTrace = true;
			perfConfig.autoSaveTrace = true;
			perfConfig.autoOutputSummary = true;
		}
		if (_opts.BuildSinksOnEnter)
		{
			PerfRuntime.BuildSinksFromConfig(perfConfig);
			_changedConfig = true;
		}
	}

	public void Dispose()
	{
		try
		{
			if (_changedStackTrace && _oldStackTraceMap != null)
			{
				foreach (KeyValuePair<LogType, StackTraceLogType> item in _oldStackTraceMap)
				{
					Application.SetStackTraceLogType(item.Key, item.Value);
				}
				_oldStackTraceMap = null;
				_changedStackTrace = false;
			}
			if (_changedHandler)
			{
				Debug.unityLogger.logHandler = _oldHandler;
			}
			if (_changedProvider)
			{
				PerfGlobals.LogsDirProvider = _oldProvider;
			}
			if (_opts.BuildSinksOnExit && _changedConfig)
			{
				PerfRuntime.BuildSinksFromConfig(_oldCfg);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static BakePerfConfigScope ForBuild(string hint, string logDir = null, ILogHandler handler = null, Action<PerfConfig> overrides = null)
	{
		if (Application.isBatchMode)
		{
			PerfGlobals.TextLogPathProvider = () => Path.Combine("Dist", "Log", $"{hint}_perf_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
			PerfGlobals.TracePathProvider = () => Path.Combine("Dist", "Log", $"{hint}_perf_trace_{DateTime.Now:yyyyMMdd_HHmmss}.json");
		}
		else
		{
			PerfGlobals.TextLogPathProvider = () => Path.Combine("Dist", "Log", hint + "_perf_log.txt");
			PerfGlobals.TracePathProvider = () => Path.Combine("Dist", "Log", hint + "_perf_trace.json");
		}
		return new BakePerfConfigScope(new Options
		{
			LogDir = (logDir ?? Path.Combine("Dist", "Log")),
			CustomLogHandler = handler,
			UseTimestampLogger = (handler == null),
			ConfigureConfig = (PerfConfig cfg) =>
			{
				cfg.enableLog = true;
				cfg.mirrorLogToFile = true;
				cfg.enableChromeTrace = true;
				cfg.autoSaveTrace = true;
				cfg.autoOutputSummary = true;
				cfg.rotateLogPerSession = Application.isBatchMode;
				cfg.unityLogThresholdMs = 0.0;
				overrides?.Invoke(cfg);
				return cfg;
			}
		});
	}

	public static BakePerfConfigScope Create(Options options)
	{
		return new BakePerfConfigScope(options);
	}
}
