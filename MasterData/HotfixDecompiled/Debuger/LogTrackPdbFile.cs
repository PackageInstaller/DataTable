[ProtoContract]
public class LogTrackPdbFile
{
	[ProtoMember(1)]
	public List<LogTrackPdbItem> items = new List<LogTrackPdbItem>();

	private SortedDictionary<int, LogTrackPdbItem> m_mapHash2Item = new SortedDictionary<int, LogTrackPdbItem>();

	private int m_lastValidHash;

	public static LogTrackPdbFile Open(string path)
	{
		LogTrackPdbFile logTrackPdbFile = null;
		if (File.Exists(path))
		{
			try
			{
				logTrackPdbFile = PBSerializer.NDeserialize<LogTrackPdbFile>(File.ReadAllBytes(path));
			}
			catch (Exception ex)
			{
				Debuger.LogError(" 文件打开失败：{0},{1}", path, ex.Message);
			}
			if (logTrackPdbFile != null)
			{
				SortedDictionary<int, LogTrackPdbItem> mapHash2Item = logTrackPdbFile.m_mapHash2Item;
				List<LogTrackPdbItem> list = logTrackPdbFile.items;
				for (int i = 0; i < list.Count; i++)
				{
					LogTrackPdbItem logTrackPdbItem = list[i];
					mapHash2Item.Add(logTrackPdbItem.hash, logTrackPdbItem);
				}
			}
		}
		else
		{
			Debuger.LogError("文件不存在：{0}", path);
		}
		return logTrackPdbFile;
	}

	public void Save(string path)
	{
		Flush();
		byte[] bytes = PBSerializer.NSerialize(this);
		try
		{
			File.WriteAllBytes(path, bytes);
		}
		catch (Exception ex)
		{
			Debuger.LogError("文件写入失败：{0},{1}", path, ex.Message);
		}
	}

	public void SaveAsCSV(string path)
	{
		Flush();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0}", items.Count);
		for (int i = 0; i < items.Count; i++)
		{
			LogTrackPdbItem logTrackPdbItem = items[i];
			stringBuilder.AppendFormat("\n{0,5},{1,5},{2,5}  {3},{4}", logTrackPdbItem.hash, logTrackPdbItem.argCount, logTrackPdbItem.line, logTrackPdbItem.file, logTrackPdbItem.dbgStr);
		}
		try
		{
			File.WriteAllText(path, stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			Debuger.LogError("文件写入失败：{0},{1}", path, ex.Message);
		}
	}

	private void Flush()
	{
		items.Clear();
		foreach (KeyValuePair<int, LogTrackPdbItem> item in m_mapHash2Item)
		{
			items.Add(item.Value);
		}
		items.Sort((LogTrackPdbItem a, LogTrackPdbItem b) => (a.hash >= b.hash) ? ((a.hash > b.hash) ? 1 : 0) : (-1));
	}

	public int AddItem(int hash, int argCnt, string file, int line, string dbgStr)
	{
		if (hash == 0)
		{
			hash = GetNextValidHash();
		}
		else if (m_mapHash2Item.ContainsKey(hash))
		{
			hash = GetNextValidHash();
		}
		LogTrackPdbItem logTrackPdbItem = new LogTrackPdbItem();
		logTrackPdbItem.hash = hash;
		logTrackPdbItem.file = file;
		logTrackPdbItem.line = line;
		logTrackPdbItem.argCount = argCnt;
		logTrackPdbItem.dbgStr = dbgStr;
		m_mapHash2Item.Add(hash, logTrackPdbItem);
		return hash;
	}

	private int GetNextValidHash()
	{
		int i;
		for (i = m_lastValidHash + 1; m_mapHash2Item.ContainsKey(i); i++)
		{
		}
		m_lastValidHash = i;
		return i;
	}

	public LogTrackPdbItem GetItem(int hash)
	{
		LogTrackPdbItem value = null;
		m_mapHash2Item.TryGetValue(hash, out value);
		return value;
	}
}
