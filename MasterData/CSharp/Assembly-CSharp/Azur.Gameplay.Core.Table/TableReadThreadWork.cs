using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Core.Table;

public class TableReadThreadWork
{
	private class TableInfo
	{
		public DTableOnParse parseRun;

		public string fileName;

		public TableInfo(DTableOnParse parseRun, string fileName)
		{
			this.parseRun = parseRun;
			this.fileName = fileName;
		}
	}

	private class ReadParams
	{
		public TableInfo tableInfo;

		public byte[] fileData;

		public string filePath;

		public string FilePath
		{
			get
			{
				return filePath;
			}
			set
			{
				filePath = value;
			}
		}
	}

	private Queue<ReadParams> m_RequestFilePathQueue;

	private Thread m_Thread;

	private bool m_IsDone;

	private int m_FinishedCount;

	private int m_ReadMaxCount;

	private string m_SdcardPath = string.Empty;

	private bool m_IsNeedStop;

	public bool isDone => m_IsDone;

	public int finishedCount => m_FinishedCount;

	public int readMaxCount => m_ReadMaxCount;

	public TableReadThreadWork()
	{
		m_RequestFilePathQueue = new Queue<ReadParams>();
	}

	public void Start()
	{
		m_IsDone = false;
		m_FinishedCount = 0;
		m_ReadMaxCount = m_RequestFilePathQueue.Count;
		m_IsNeedStop = false;
		m_Thread = new Thread(Work);
		m_Thread.Start();
	}

	public void Stop()
	{
		if (!m_IsDone)
		{
			m_IsNeedStop = true;
		}
	}

	private void Work()
	{
		while (!m_IsNeedStop && m_RequestFilePathQueue.Count > 0)
		{
			try
			{
				m_RequestFilePathQueue.Dequeue().fileData = null;
				m_FinishedCount++;
			}
			catch (Exception ex)
			{
				MJLog.LogError(ex.ToString());
			}
		}
		m_IsDone = true;
	}
}
