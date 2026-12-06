using System;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;

public class StcTableDataMap<T> : global::LEPGJMCMFOD<T>, FGKCFMHIIFO where T : FNJFJGIKAEC, IMessage<T>
{
	private readonly Dictionary<long, T> m_DicStcTable = new Dictionary<long, T>();

	private readonly List<T> m_StcTableList = new List<T>();

	private readonly ICollection<T> m_ReadCache;

	private List<uint> m_LoadedHeadIndexBlock = new List<uint>();

	private global::JHOJNJJCJDJ<T> m_StcTableLoader;

	private bool m_Sectioned;

	private object m_ReadLock;

	public long Count
	{
		get
		{
			if (m_Sectioned)
			{
				lock (m_ReadLock)
				{
					ForcePreLoadAll_Internal();
				}
			}
			return m_StcTableList.Count;
		}
	}

	public T this[int key] => GetDataByIndex(key);

	public StcTableDataMap()
		: this((global::JHOJNJJCJDJ<T>)null, false)
	{
	}

	public StcTableDataMap(global::JHOJNJJCJDJ<T> loader, bool sectioned)
	{
		m_StcTableLoader = loader;
		m_Sectioned = sectioned;
		if (!m_Sectioned)
		{
			AddDataFromSection(0u);
			ReleaseSectionData();
		}
		else
		{
			m_ReadLock = new object();
			m_ReadCache = new List<T>((int)m_StcTableLoader.ECAECFNHFOC);
		}
	}

	private void ReleaseSectionData()
	{
		m_StcTableLoader.GCOIBHGFMOC();
		m_StcTableLoader = null;
		m_LoadedHeadIndexBlock.Clear();
		m_LoadedHeadIndexBlock = null;
		m_Sectioned = false;
	}

	public T GetDataByIndex(int index)
	{
		if (m_Sectioned)
		{
			lock (m_ReadLock)
			{
				ForcePreLoadAll_Internal();
			}
		}
		if (index < 0 || index > m_StcTableList.Count)
		{
			throw new IndexOutOfRangeException("Index 越界");
		}
		return m_StcTableList.get_Item(index);
	}

	public T GetDataById(long id, bool ignoreEmpty = false)
	{
		if (m_DicStcTable.TryGetValue(id, out var value))
		{
			return value;
		}
		if (m_Sectioned)
		{
			lock (m_ReadLock)
			{
				uint num = m_StcTableLoader.KNDLMMIBKOD(id);
				if (!m_LoadedHeadIndexBlock.Contains(num))
				{
					TryFillDataFromSection(num);
				}
				if (m_DicStcTable.TryGetValue(id, out value))
				{
					return value;
				}
			}
		}
		if (!ignoreEmpty)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"{this}表ID:{id}找不到");
		}
		return null;
	}

	private void TryFillDataFromSection(uint indexId)
	{
		m_LoadedHeadIndexBlock.Add(indexId);
		AddDataFromSection(indexId);
	}

	private void AddDataFromSection(uint indexId)
	{
		ICollection<T> collection;
		if (!m_Sectioned)
		{
			ICollection<T> stcTableList = m_StcTableList;
			collection = stcTableList;
		}
		else
		{
			collection = m_ReadCache;
		}
		ICollection<T> PLDNADKNAIA = collection;
		PLDNADKNAIA.Clear();
		m_StcTableLoader.COMGPNAFBMH(indexId, in PLDNADKNAIA);
		if (PLDNADKNAIA.Count == 0)
		{
			return;
		}
		foreach (T item in PLDNADKNAIA)
		{
			OCKHJIPBLAO oCKHJIPBLAO = item as OCKHJIPBLAO;
			try
			{
				oCKHJIPBLAO?.Init();
			}
			catch (Exception arg)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"客户端解析表格静态数据出现异常,表格类型：{item.GetType()} 数据源：{item}, 请检查异常堆栈 ：{arg}");
			}
		}
		AddRange(PLDNADKNAIA);
	}

	public void Add(T message)
	{
		long iD = message.GetID();
		if (m_DicStcTable.ContainsKey(iD))
		{
			NKPCJIMOOLG.HCACLDKOOCC($"存在相同的ID: {iD},{typeof(T)}");
			return;
		}
		m_DicStcTable.Add(iD, message);
		if (m_Sectioned)
		{
			m_StcTableList.Add(message);
		}
	}

	public List<T> GetList()
	{
		if (m_Sectioned)
		{
			lock (m_ReadLock)
			{
				ForcePreLoadAll_Internal();
			}
		}
		return m_StcTableList;
	}

	public List<T> GetListOnDebug()
	{
		return new List<T>();
	}

	public void AddRange(IEnumerable<T> repeatedField)
	{
		if (repeatedField == null)
		{
			return;
		}
		foreach (T item in repeatedField)
		{
			Add(item);
		}
	}

	[Obsolete]
	public T Find(Predicate<T> match)
	{
		return GetList().Find(match);
	}

	[Obsolete]
	public List<T> FindAll(Predicate<T> match)
	{
		return GetList().FindAll(match);
	}

	public void Release()
	{
		if (m_Sectioned)
		{
			lock (m_ReadLock)
			{
				ReleaseSectionData();
			}
		}
		m_StcTableList.Clear();
		m_DicStcTable.Clear();
	}

	private void ForcePreLoadAll_Internal(bool throwException = true)
	{
		if (!m_Sectioned)
		{
			return;
		}
		lock (m_LoadedHeadIndexBlock)
		{
			foreach (uint item in m_StcTableLoader.ELKOKNNLONK())
			{
				if (!m_LoadedHeadIndexBlock.Contains(item))
				{
					TryFillDataFromSection(item);
				}
			}
			ReleaseSectionData();
			if (throwException && Count > 40)
			{
				throw new Exception($"{typeof(T)}分段数据在大于40条记录下，不允许顺序加载表格。一般出现在表反查，请协调策划进行修改.");
			}
		}
	}

	public void ForcePreLoadAll()
	{
		if (!m_Sectioned)
		{
			return;
		}
		lock (m_LoadedHeadIndexBlock)
		{
			foreach (uint item in m_StcTableLoader.ELKOKNNLONK())
			{
				if (!m_LoadedHeadIndexBlock.Contains(item))
				{
					TryFillDataFromSection(item);
				}
			}
			ReleaseSectionData();
		}
	}

	public int CalculateSize()
	{
		int num = 0;
		foreach (KeyValuePair<long, T> item in m_DicStcTable)
		{
			num += item.Value.CalculateSize();
		}
		return num;
	}

	public void ResetOnBattleStart()
	{
		if (m_StcTableList.Count <= 0 || !(m_StcTableList.First() is ONMBDPMPPGJ))
		{
			return;
		}
		for (int num = m_StcTableList.Count - 1; num >= 0; num--)
		{
			if (m_StcTableList.get_Item(num) is ONMBDPMPPGJ oNMBDPMPPGJ && !oNMBDPMPPGJ.IIIIEDEGGIB())
			{
				oNMBDPMPPGJ.AABLNAPFCPN();
			}
		}
	}

	public void ReleaseOnBattleFinished()
	{
		if (m_StcTableList.Count <= 0 || !(m_StcTableList.First() is ONMBDPMPPGJ))
		{
			return;
		}
		for (int num = m_StcTableList.Count - 1; num >= 0; num--)
		{
			if (m_StcTableList.get_Item(num) is ONMBDPMPPGJ oNMBDPMPPGJ)
			{
				oNMBDPMPPGJ.BJFNDKDDFCO();
			}
		}
	}
}
