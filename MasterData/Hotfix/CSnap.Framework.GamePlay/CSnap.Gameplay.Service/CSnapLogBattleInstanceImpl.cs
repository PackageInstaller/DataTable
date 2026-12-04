#define LOG_PUBLISH
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using CSnap.Core;
using CSnap.Util;
using UnityEngine;

namespace CSnap.Gameplay.Service;

public class CSnapLogBattleInstanceImpl
{
	public bool m_LogEnable = true;

	private string m_LogFilePath;

	private string m_LogFileFolderPath;

	private StreamWriter m_LogStreamWriter;

	private ConcurrentQueue<BLogData> m_ConcurrentQueue;

	private ConcurrentQueue<BLogData> m_LogDataPool;

	private bool m_WriteFileThreadRunning;

	private Thread m_WriteFileThread;

	private ManualResetEvent m_WriteFileManualResetEvent;

	public uint m_LogFrameCount;

	private DateTime m_StartDateTime;

	private float m_StartUnscaledTime;

	public float m_CurrentUnscaledTime;

	private bool m_DiskIsFull;

	private const long FILE_SIZE = 209715200L;

	private const int FILE_COUNT = 20;

	private static char[] LogTypeList = new char[5] { 'E', 'A', 'W', 'D', 'E' };

	private const string AdditionEditor = "[A]";

	private bool m_CanWriteLogToFile = true;

	private static string PUBLISH_PREPARA = "[P]";

	private static string ADDITIONAL_PREPARA = "[A]";

	private const byte LOG_ENCRYPT_KEY = 20;

	private const int LOG_ENCRYPT_BUFFER = 20480;

	private byte[] ByteBuffer = new byte[40960];

	private char[] CharBuffer = new char[20480];

	private string BattleIDStr;

	public string LogFilePath => m_LogFilePath;

	public string LogFileFolderPath => m_LogFileFolderPath;

	public void Initialize()
	{
		m_LogFileFolderPath = $"{Application.persistentDataPath}/_Logs";
		m_LogFilePath = string.Format("{0}/{1}_{2}E.log", m_LogFileFolderPath, DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss"), BattleIDStr);
		if (!Directory.Exists(m_LogFileFolderPath))
		{
			Directory.CreateDirectory(m_LogFileFolderPath);
		}
		else
		{
			Director();
		}
		m_LogStreamWriter = new StreamWriter(m_LogFilePath);
		m_WriteFileManualResetEvent = new ManualResetEvent(initialState: false);
		m_ConcurrentQueue = new ConcurrentQueue<BLogData>();
		m_LogDataPool = new ConcurrentQueue<BLogData>();
		Application.logMessageReceivedThreaded += OnLogMessageReceivedThreaded;
		m_WriteFileThreadRunning = true;
		m_WriteFileThread = new Thread(WriteFileThread);
		m_WriteFileThread.Name = "ALogThread";
		m_WriteFileThread.Start();
		m_StartDateTime = DateTime.Now;
		m_CurrentUnscaledTime = (m_StartUnscaledTime = Time.unscaledTime);
		m_DiskIsFull = false;
		m_CanWriteLogToFile = true;
	}

	protected void Director()
	{
		FileInfo[] arrFi = new DirectoryInfo(m_LogFileFolderPath).GetFiles();
		SortAsFileName(ref arrFi);
		if (arrFi.Length > 20)
		{
			for (int i = 0; i < arrFi.Length - 20; i++)
			{
				File.Delete(arrFi[i].FullName);
			}
		}
	}

	private void SortAsFileName(ref FileInfo[] arrFi)
	{
		Array.Sort(arrFi, (FileInfo x, FileInfo y) => x.Name.CompareTo(y.Name));
	}

	private void OnLogMessageReceivedThreaded(string logString, string stackTrace, LogType type)
	{
		ELogAdditionalType additionalType = ELogAdditionalType.None;
		if (type == LogType.Warning)
		{
			EnqueueGeneratedLog(GenerateLogData(logString, stackTrace, type, m_LogFrameCount, additionalType));
		}
		if (type == LogType.Error || type == LogType.Assert || type == LogType.Exception)
		{
			EnqueueGeneratedLog(GenerateLogData(logString, stackTrace, type, m_LogFrameCount, additionalType));
		}
	}

	public void GenerateLog(LogType level, string format, ELogAdditionalType additionalType = ELogAdditionalType.None, params string[] args)
	{
		if (m_LogEnable && m_CanWriteLogToFile)
		{
			string log = format;
			if (args != null && args.Length != 0)
			{
				log = string.Format(format, args);
			}
			EnqueueGeneratedLog(GenerateLogData(log, string.Empty, level, m_LogFrameCount, additionalType));
		}
	}

	private void EnqueueGeneratedLog(BLogData logData)
	{
		if (m_LogEnable && m_WriteFileThreadRunning)
		{
			m_ConcurrentQueue.Enqueue(logData);
			m_WriteFileManualResetEvent.Set();
		}
	}

	public void LogToEditorConsole(BLogData logData)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (logData.frame != 0)
		{
			stringBuilder.Append(GetLogTimeStamp(logData.unscaledTime) + "[Frame:" + logData.frame + "]");
		}
		stringBuilder.Append(logData.log);
		UnityEngine.Debug.unityLogger.Log(logData.level, stringBuilder.ToString());
	}

	public void OnDispose()
	{
		UnityEngine.Debug.Log("CSnapLogInstance.cs OnDestroy");
		Application.logMessageReceivedThreaded -= OnLogMessageReceivedThreaded;
		m_WriteFileThreadRunning = false;
		if (m_WriteFileManualResetEvent != null)
		{
			m_WriteFileManualResetEvent.Set();
		}
		Thread.Sleep(1);
		DisposeStreamWriter(m_LogStreamWriter);
		try
		{
			if (m_WriteFileThread != null && !m_WriteFileThread.Join(100))
			{
				m_WriteFileThread.Abort();
			}
		}
		catch (Exception ex)
		{
			Publish("Exception Failed to close m_WriteFileThread : " + ex.Message);
		}
		finally
		{
			m_WriteFileThread = null;
		}
	}

	private void DisposeStreamWriter(StreamWriter streamWriter)
	{
		if (streamWriter == null)
		{
			return;
		}
		try
		{
			streamWriter.Flush();
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			Publish("Exception Failed to close log stream writer: " + ex.Message);
		}
		finally
		{
			streamWriter = null;
		}
	}

	public BLogData GenerateLogData(string log, string trace, LogType level, uint frame, ELogAdditionalType additionalType)
	{
		BLogData result = null;
		if (!m_LogDataPool.TryDequeue(out result))
		{
			result = new BLogData();
		}
		result.frame = frame;
		result.level = level;
		result.trace = trace;
		result.log = log;
		result.unscaledTime = m_CurrentUnscaledTime;
		result.AdditionalType = additionalType;
		return result;
	}

	public void SetCurCommandFrame(uint frame)
	{
		m_LogFrameCount = frame;
	}

	private string GetLogTimeStamp(float unscaledTime)
	{
		float num = unscaledTime - m_StartUnscaledTime;
		DateTime dateTime = m_StartDateTime.AddSeconds(num);
		return $"{dateTime.Hour}:{dateTime.Minute}:{dateTime.Second}.{dateTime.Millisecond}";
	}

	private void Trace(string msg, params string[] paras)
	{
	}

	[Conditional("LOG_NORMAL")]
	private void Debug(string msg, params string[] paras)
	{
		GenerateLog(LogType.Log, msg, ELogAdditionalType.None, paras);
	}

	[Conditional("LOG_PUBLISH")]
	private void Publish(string msg, params string[] paras)
	{
		GenerateLog(LogType.Log, msg, ELogAdditionalType.None, paras);
	}

	[Conditional("LOG_WARNING")]
	private void Warning(string msg, params string[] paras)
	{
		GenerateLog(LogType.Warning, msg, ELogAdditionalType.None, paras);
	}

	[Conditional("LOG_PUBLISH")]
	private void Error(string msg, params string[] paras)
	{
		GenerateLog(LogType.Error, msg, ELogAdditionalType.None, paras);
	}

	private void WriteFileThread()
	{
		int threadId = AndroidSysUtils.GetThreadId();
		AndroidSysUtils.SetThreadName("ALogThread");
		GlobalDataStoreManager.ThreadInfoDataStore.RegisterThreadInfo(threadId, "ALogThread");
		int num = 70;
		StringBuilder stringBuilder = new StringBuilder(20480);
		int num2 = 0;
		while (m_WriteFileThreadRunning)
		{
			m_WriteFileManualResetEvent.WaitOne();
			if (m_LogStreamWriter == null || m_DiskIsFull)
			{
				break;
			}
			m_WriteFileManualResetEvent.Reset();
			BLogData result;
			while (m_ConcurrentQueue.Count > 0 && m_ConcurrentQueue.TryDequeue(out result))
			{
				stringBuilder.Clear();
				int num3 = result.log.Length + result.trace.Length + 50;
				if (num3 > stringBuilder.Capacity)
				{
					stringBuilder.EnsureCapacity(num3);
				}
				if (!string.IsNullOrEmpty(result.trace) && (result.level == LogType.Error || result.level == LogType.Exception || result.level == LogType.Assert))
				{
					stringBuilder.AppendFormat("[{0}][{1}][{2}]{3}\r\n {4}\r\n ", GetLogTimeStamp(result.unscaledTime), LogTypeList[(int)result.level], result.frame, result.log, result.trace);
				}
				else
				{
					stringBuilder.AppendFormat("[{0}][{1}][{2}]{3}\r\n", GetLogTimeStamp(result.unscaledTime), LogTypeList[(int)result.level], result.frame, result.log);
				}
				int num4;
				for (int i = 0; i < stringBuilder.Length; i += num4)
				{
					num4 = Mathf.Min(stringBuilder.Length - i, 20480);
					stringBuilder.CopyTo(i, CharBuffer, 0, num4);
					int bytes = m_LogStreamWriter.Encoding.GetBytes(CharBuffer, 0, num4, ByteBuffer, 0);
					for (int j = 0; j < bytes; j++)
					{
						ByteBuffer[j] ^= 0x14;
					}
					m_LogStreamWriter.BaseStream.Write(ByteBuffer, 0, bytes);
				}
				if (num2 >= num || result.level == LogType.Error || result.level == LogType.Exception || result.level == LogType.Assert)
				{
					try
					{
						m_LogStreamWriter.Flush();
					}
					catch (Exception ex)
					{
						if (!ex.Message.ToLowerInvariant().Contains("disk full"))
						{
							throw;
						}
						m_DiskIsFull = true;
					}
					num2 = 0;
				}
				num2++;
				m_LogDataPool.Enqueue(result);
			}
			if (m_LogStreamWriter.BaseStream.Length > 209715200)
			{
				Publish("too much log write to file,log service break");
				m_WriteFileThreadRunning = false;
				break;
			}
			Thread.Sleep(10);
		}
		GlobalDataStoreManager.ThreadInfoDataStore.UnRegisterThreadInfo(threadId);
	}

	public void SetLogEnable(bool enable)
	{
		m_LogEnable = enable;
	}

	public void SetAdditionalParams(string[] additionals)
	{
		if (additionals != null && additionals.Length != 0)
		{
			BattleIDStr = additionals[0];
		}
	}
}
