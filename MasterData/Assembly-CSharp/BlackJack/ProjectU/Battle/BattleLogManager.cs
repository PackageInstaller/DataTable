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

	public void Init(string _1)
	{
		m_savePath = _1;
	}

	public void NewLog(string _1, int _1, int _1)
	{
		if (_logStreamWriter != null)
		{
			FlushLogToStream();
			_logStreamWriter.Dispose();
		}
		DateTime now = DateTime.Now;
		m_blBinSamePart = string.Format("{0}_{1}({2})_{3}", _1, _1, _1, now.ToString("yyyyMMdd_HHmmss"));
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

	public void WriteLog(string _1)
	{
		m_logOptQueue.Enqueue(_1);
	}

	public bool TryGetNearestLogPath(out string _1, out string _1)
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
			_1 = fileSystemInfo.Name;
			_1 = fileSystemInfo.FullName;
			return true;
		}
		_1 = string.Empty;
		_1 = string.Empty;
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
		list.Sort((FileSystemInfo fileSystemInfo3, FileSystemInfo fileSystemInfo4) => (!(fileSystemInfo3.LastWriteTime > fileSystemInfo4.LastWriteTime)) ? 1 : (-1));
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
