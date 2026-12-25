using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Log;

public class FileLogger
{
	private string _logFileRoot;

	private string _logName;

	private string _logFileFullPath;

	private StreamWriter _logStreamWriter;

	private Queue<LogOptParam> m_logOptQueue = new Queue<LogOptParam>();

	public event Action<string, string> EventOnLog;

	public FileLogger(string p1, string p2)
	{
		if (!Directory.Exists(p1))
		{
			try
			{
				Directory.CreateDirectory(p1);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.Log("Create log directory fail " + ex.ToString());
				return;
			}
		}
		_logFileRoot = p1;
		_logName = p2;
		_logFileFullPath = GetNewFileFullPath();
		_logStreamWriter = new StreamWriter(_logFileFullPath);
		UnityEngine.Debug.Log("Create Log File " + _logFileFullPath);
	}

	private string GetNewFileFullPath()
	{
		return _logFileRoot + _logName + DateTime.Now.ToString("yyyy_MMdd_HHmm_ss") + ".txt";
	}

	public void WriteLog(string p1, string p2)
	{
		if (_logStreamWriter != null)
		{
			m_logOptQueue.Enqueue(new LogOptParam
			{
				m_logMsg = p1,
				m_level = p2,
				m_time = DateTime.Now,
				m_parts = null
			});
			if (EventOnLog != null)
			{
				EventOnLog(p2, p1);
			}
		}
	}

	public void WriteLog(string p1, string p2, params object[] p3)
	{
		if (_logStreamWriter != null && p3 != null && p3.Length >= 1)
		{
			m_logOptQueue.Enqueue(new LogOptParam
			{
				m_logMsg = string.Empty,
				m_level = p1,
				m_time = DateTime.Now,
				m_parts = p3
			});
			if (EventOnLog != null)
			{
				EventOnLog(p1, ParamListToString(p2, p3));
			}
		}
	}

	private string ParamListToString(string p1, params object[] p2)
	{
		if (p2 == null || p2.Length == 0)
		{
			return "";
		}
		if (p2.Length == 1)
		{
			if (p2[0] != null)
			{
				return p2[0].ToString();
			}
			return "NULL_PARAM";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((p2[0] == null) ? "NULL_PARAM" : p2[0]);
		for (int i = 1; i < p2.Length; i++)
		{
			stringBuilder.Append(p1);
			stringBuilder.Append((p2[i] == null) ? "NULL_PARAM" : p2[i]);
		}
		return stringBuilder.ToString();
	}

	public void Close()
	{
		if (_logStreamWriter == null)
		{
			return;
		}
		FlushLogToStream();
		lock (_logStreamWriter)
		{
			try
			{
				_logStreamWriter.Close();
			}
			catch (Exception)
			{
			}
		}
	}

	public void FlushLogToStream()
	{
		if (m_logOptQueue == null || m_logOptQueue.Count < 1)
		{
			return;
		}
		int num = m_logOptQueue.Count;
		while (num > 0)
		{
			num--;
			WriteLog2Stream(m_logOptQueue.Dequeue());
		}
		try
		{
			_logStreamWriter.Flush();
		}
		catch (Exception)
		{
		}
	}

	private void WriteLog2Stream(LogOptParam p1)
	{
		try
		{
			_logStreamWriter.Write("[");
			_logStreamWriter.Write(p1.m_level);
			_logStreamWriter.Write("]");
			_logStreamWriter.Write("[");
			_logStreamWriter.Write(p1.m_time.ToString("yyyy-MM-dd HH:mm:ss:fff"));
			_logStreamWriter.Write("] ");
			if (p1.m_parts != null && p1.m_parts.Length != 0)
			{
				_logStreamWriter.Write((p1.m_parts[0] == null) ? "NULL_PARAM" : p1.m_parts[0].ToString());
				for (int i = 1; i < p1.m_parts.Length; i++)
				{
					_logStreamWriter.Write(";\t");
					_logStreamWriter.Write((p1.m_parts[i] == null) ? "NULL_PARAM" : p1.m_parts[i].ToString());
				}
				_logStreamWriter.WriteLine();
			}
			else
			{
				_logStreamWriter.WriteLine(p1.m_logMsg);
			}
		}
		catch (Exception)
		{
		}
	}
}
