using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld;

public class FileLogger
{
	private List<string> m_CacheLogList = new List<string>();

	private string m_FilePath;

	private FileStream m_FileStream;

	private StreamWriter m_SteamWriter;

	private int m_MaxFlushCount = 20;

	public int maxFlushCount
	{
		get
		{
			return m_MaxFlushCount;
		}
		set
		{
			m_MaxFlushCount = value;
		}
	}

	public string filePath => m_FilePath;

	public FileLogger(string logFilePath, bool append = false)
	{
		m_FilePath = logFilePath;
		if (File.Exists(logFilePath) && new FileInfo(logFilePath).Length > 20971520)
		{
			File.Delete(logFilePath);
		}
		try
		{
			m_FileStream = File.Open(m_FilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);
			if (append)
			{
				m_FileStream.Seek(0L, SeekOrigin.End);
			}
			else
			{
				m_FileStream.SetLength(0L);
			}
			m_SteamWriter = new StreamWriter(m_FileStream);
		}
		catch (Exception)
		{
			MJLog.LogError("Open UpdateLog Failed: {0}", logFilePath);
		}
	}

	public void Close()
	{
		if (m_SteamWriter != null)
		{
			m_SteamWriter.Close();
			m_SteamWriter = null;
		}
		if (m_FileStream != null)
		{
			m_FileStream.Close();
			m_FileStream = null;
		}
	}

	public void PushLog(string log, bool flush = false)
	{
		if (m_SteamWriter != null)
		{
			m_CacheLogList.Add(log);
		}
		if (!log.Contains("The referenced script on this Behaviour") && (flush || m_CacheLogList.Count >= m_MaxFlushCount))
		{
			Flush();
		}
	}

	public void Flush()
	{
		try
		{
			if (m_SteamWriter != null)
			{
				for (int i = 0; i < m_CacheLogList.Count; i++)
				{
					m_SteamWriter.WriteLine(m_CacheLogList.get_Item(i));
				}
				m_CacheLogList.Clear();
				m_SteamWriter.Flush();
			}
		}
		catch (Exception)
		{
		}
	}

	public void BakAndReOpen()
	{
		Flush();
		Close();
		try
		{
			if (File.Exists(m_FilePath))
			{
				File.Copy(m_FilePath, m_FilePath + "-bak", overwrite: true);
			}
			m_FileStream = File.Open(m_FilePath, FileMode.OpenOrCreate);
			m_FileStream.SetLength(0L);
			m_SteamWriter = new StreamWriter(m_FileStream);
		}
		catch (Exception)
		{
			MJLog.LogError("Open UpdateLog Failed: {0}", m_FilePath);
		}
	}
}
