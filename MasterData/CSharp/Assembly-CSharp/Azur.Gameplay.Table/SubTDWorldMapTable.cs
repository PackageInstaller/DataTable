using System.Collections.Generic;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public class SubTDWorldMapTable : TDBaseTable<TDWorldmapTable, TDWorldmap, int>
{
	public int cityId;

	private string m_FileName;

	private bool m_IsLoaded;

	private List<int> m_WorldMapIds = new List<int>();

	private Dictionary<int, List<int>> m_SpawnerIdGroups = new Dictionary<int, List<int>>();

	private Dictionary<int, List<TDWorldmap>> m_Tag2DataListDic;

	protected override string tableName => m_FileName;

	public IReadOnlyList<int> WorldMapIds
	{
		get
		{
			if (!m_IsLoaded)
			{
				RefreshDataR(forceRead: true);
			}
			return m_WorldMapIds;
		}
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return TDBaseTable<TDWorldmapTable, TDWorldmap, int>.GetInstance().GetFieldHeadIndex2();
	}

	public void SetFileName(string fileName)
	{
		m_FileName = fileName;
	}

	public void EnsureDataIsParsed()
	{
		EnsureDataParsed();
	}

	protected override IDataStreamReader RefreshDataR(bool forceRead = false)
	{
		TableMgr.GetStreamReader(m_FileName, string.Empty, out var reader, out var isLoad);
		if ((forceRead || !m_IsLoaded) | isLoad)
		{
			Parse(reader);
			m_IsLoaded = true;
		}
		return reader;
	}

	protected override TDWorldmap OnGenData(TDWorldmap data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		data.ins_key = cityId;
		return data;
	}

	public TDWorldmap SafeGetData(int key)
	{
		return SafeGetData(key, TableConfig.showErrorTips);
	}

	public TDWorldmap SafeGetData(int key, bool showErrorTips)
	{
		return BaseGetData(key, showErrorTips);
	}

	public List<TDWorldmap> GetAllDataBySpawnerId(int spawnerId)
	{
		if (!m_IsLoaded)
		{
			RefreshDataR(forceRead: true);
		}
		if (!m_SpawnerIdGroups.TryGetValue(spawnerId, out var value))
		{
			return null;
		}
		List<TDWorldmap> list = new List<TDWorldmap>();
		foreach (int item in value)
		{
			list.Add(SafeGetData(item));
		}
		return list;
	}

	public List<TDWorldmap> GetDataListByTag(int tag)
	{
		if (!m_IsLoaded)
		{
			RefreshDataR(forceRead: true);
		}
		if (m_Tag2DataListDic == null)
		{
			m_Tag2DataListDic = new Dictionary<int, List<TDWorldmap>>();
			using TableEnumerator tableEnumerator = GetEnumerator();
			while (tableEnumerator.MoveNext())
			{
				TDWorldmap value = tableEnumerator.Current.Value;
				foreach (int getCommonTag in value.GetCommonTagList)
				{
					if (!m_Tag2DataListDic.TryGetValue(getCommonTag, out var value2))
					{
						value2 = new List<TDWorldmap>();
						m_Tag2DataListDic.Add(getCommonTag, value2);
					}
					value2.Add(value);
				}
			}
		}
		return m_Tag2DataListDic.GetValueOrDefault(tag);
	}

	protected override void CompleteRowAdd(TDWorldmap tdData)
	{
		if (!m_IsLoaded)
		{
			int id = tdData.id;
			int spawnerId = tdData.spawnerId;
			m_WorldMapIds.Add(id);
			if (!m_SpawnerIdGroups.TryGetValue(spawnerId, out var value))
			{
				value = new List<int>();
				m_SpawnerIdGroups.Add(spawnerId, value);
			}
			if (!value.Contains(id))
			{
				value.Add(id);
			}
		}
	}

	public void OnReset()
	{
		ClearDatas();
		cityId = 0;
		m_CachedKey = 0;
		m_CachedData = null;
		m_FileName = string.Empty;
		m_Tag2DataListDic = null;
		m_WorldMapIds.Clear();
		m_SpawnerIdGroups.Clear();
		m_IsLoaded = false;
	}
}
