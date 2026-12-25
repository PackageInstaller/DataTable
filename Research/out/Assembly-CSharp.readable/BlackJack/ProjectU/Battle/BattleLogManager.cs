using System;
using System.Collections.Generic;
using System.IO;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleLogManager
{
	public static readonly BattleLogManager Instance = new BattleLogManager();

	private string m_saveFullPath;

	private string m_savePath;

	private string m_blBinSamePart = "";

	private StreamWriter _logStreamWriter;

	private Queue<string> m_logOptQueue = new Queue<string>();

	private BattleLogManager()
	{
	}

	public void Init(string p1)
	{
		m_savePath = p1;
	}

	public void NewLog(string p1, int p2, int p3)
	{
		if (_logStreamWriter != null)
		{
			FlushLogToStream();
			_logStreamWriter.Dispose();
		}
		DateTime now = DateTime.Now;
		m_blBinSamePart = string.Format("{0}_{1}({2})_{3}", p1, p2, p3, now.ToString("yyyyMMdd_HHmmss"));
		m_saveFullPath = m_savePath + m_blBinSamePart + ".bl";
		_logStreamWriter = new StreamWriter(GetSaveFullPath());
	}

	public string GetBlBinSamePart()
	{
		return m_blBinSamePart;
	}

	public void Tick()
	{
		FlushLogToStream();
	}

	public void FlushLogToStream()
	{
		if (m_logOptQueue == null || m_logOptQueue.Count < 1)
		{
			return;
		}
		try
		{
			while (m_logOptQueue.Count > 0)
			{
				_logStreamWriter.Write(m_logOptQueue.Dequeue());
			}
			_logStreamWriter.Flush();
		}
		catch (Exception)
		{
		}
	}

	public void WriteLog(string p1)
	{
		m_logOptQueue.Enqueue(p1);
	}

	public bool TryGetNearestLogPath(out string p1, out string p2)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(m_savePath);
		FileSystemInfo fileSystemInfo = null;
		FileSystemInfo[] fileSystemInfos = directoryInfo.GetFileSystemInfos();
		foreach (FileSystemInfo fileSystemInfo2 in fileSystemInfos)
		{
			if (fileSystemInfo2.Extension == ".bl" && (fileSystemInfo == null || fileSystemInfo2.LastWriteTime > fileSystemInfo.LastWriteTime))
			{
				fileSystemInfo = fileSystemInfo2;
			}
		}
		if (_logStreamWriter != null)
		{
			FlushLogToStream();
			_logStreamWriter.Dispose();
		}
		if (fileSystemInfo != null)
		{
			p1 = fileSystemInfo.Name;
			p2 = fileSystemInfo.FullName;
			return true;
		}
		p1 = string.Empty;
		p2 = string.Empty;
		return false;
	}

	public void CleanOldLogs()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(m_savePath);
		List<FileSystemInfo> list = new List<FileSystemInfo>();
		FileSystemInfo[] fileSystemInfos = directoryInfo.GetFileSystemInfos();
		foreach (FileSystemInfo fileSystemInfo in fileSystemInfos)
		{
			if (fileSystemInfo.Extension == ".bl")
			{
				list.Add(fileSystemInfo);
			}
		}
		list.Sort((FileSystemInfo p1, FileSystemInfo p2) => (!(p1.LastWriteTime > p2.LastWriteTime)) ? 1 : (-1));
		int num = 100;
		int num2 = 10;
		DateTime dateTime = DateTime.Now.AddDays(-num2);
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			FileSystemInfo fileSystemInfo2 = list.get_Item(num3);
			if (num3 >= num || (fileSystemInfo2.Extension == ".bl" && fileSystemInfo2.LastWriteTime < dateTime))
			{
				Debug.Log("BattleLogManager CleanOldLog:" + fileSystemInfo2.FullName);
				fileSystemInfo2.Delete();
			}
		}
	}

	private string GetSaveFullPath()
	{
		return m_saveFullPath;
	}
}
