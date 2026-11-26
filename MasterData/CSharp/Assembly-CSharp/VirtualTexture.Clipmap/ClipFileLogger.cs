using System;
using System.IO;
using System.Text;
using Azur.Gameplay.Log;
using UnityEngine;

namespace VirtualTexture.Clipmap;

public class ClipFileLogger : IDisposable
{
	private readonly string _logDirectory;

	private string _currentLogFile;

	private StreamWriter _writer;

	private bool _isDisposed;

	public bool EnableFileLog = true;

	public bool EnableConsoleLog = true;

	public string CurrentLogFile => _currentLogFile;

	public ClipFileLogger(string logDirectory = null)
	{
		if (logDirectory == null)
		{
			string fullName = Directory.GetParent(Application.dataPath).FullName;
			_logDirectory = Path.Combine(fullName, "logs", "clipmap");
		}
		else
		{
			_logDirectory = logDirectory;
		}
	}

	public void Init()
	{
		EnsureDirectoryExists(_logDirectory);
		string path = GenerateLogFileName();
		_currentLogFile = Path.Combine(_logDirectory, path);
		_writer = new StreamWriter(_currentLogFile, append: true, Encoding.UTF8)
		{
			AutoFlush = true
		};
		_writer.WriteLine($"=== Clipmap Log Session Started: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} ===");
	}

	public void Log(string message)
	{
		if (EnableFileLog)
		{
			WriteToFile("INFO", message);
		}
		_ = EnableConsoleLog;
	}

	public void LogWarning(string message)
	{
		if (EnableFileLog)
		{
			WriteToFile("WARNING", message);
		}
		_ = EnableConsoleLog;
	}

	public void LogError(string message)
	{
		if (EnableFileLog)
		{
			WriteToFile("ERROR", message);
		}
		if (EnableConsoleLog)
		{
			MJLog.LogError(message);
		}
	}

	public void Flush()
	{
		_writer?.Flush();
	}

	public void Dispose()
	{
		if (!_isDisposed)
		{
			_isDisposed = true;
			if (_writer != null)
			{
				_writer.WriteLine($"=== Clipmap Log Session Ended: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} ===");
				_writer.Flush();
				_writer.Close();
				_writer = null;
			}
		}
	}

	private void WriteToFile(string level, string message)
	{
		if (_writer != null)
		{
			string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
			_writer.WriteLine("[" + text + "] [" + level + "] " + message);
		}
	}

	private string GenerateLogFileName()
	{
		return $"clipmap_{DateTime.Now:yyyyMMdd_HHmmss}.log";
	}

	private void EnsureDirectoryExists(string path)
	{
		if (!Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
	}
}
