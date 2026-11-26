using System.Collections.Generic;

namespace Azur.Gameplay.Core.Table;

public class TDUniversallyTable
{
	private Dictionary<string, TDUniversally> m_DataCache = new Dictionary<string, TDUniversally>();

	private List<TDUniversally> m_DataList = new List<TDUniversally>();

	private TDTableMetaData m_MetaData;

	private TDUniversallySchemeHeader m_SchemeHeader = new TDUniversallySchemeHeader();

	public TDTableMetaData metaData
	{
		get
		{
			if (m_MetaData == null)
			{
				m_MetaData = new TDTableMetaData(PreParse, Parse, m_SchemeHeader.tableName);
			}
			return m_MetaData;
		}
	}

	public string tableName => m_SchemeHeader.tableName;

	public int Count => m_DataCache.Count;

	public TDUniversallyTable(string tableName)
	{
		m_SchemeHeader.tableName = tableName;
	}

	private void BuildFieldTypeIndex(string[] fieldSchemeName)
	{
		for (int i = 0; i < fieldSchemeName.Length; i++)
		{
			m_SchemeHeader.fieldTypeIndex.Add(fieldSchemeName[i], i);
		}
	}

	public void PreParse()
	{
	}

	public void Parse(IDataStreamReader dataR)
	{
		m_DataCache.Clear();
		m_DataList.Clear();
		int rowCount = dataR.GetRowCount();
		BuildFieldTypeIndex(dataR.GetSchemeName());
		m_SchemeHeader.fieldTypes = dataR.GetFieldTypes();
		for (int i = 0; i < rowCount; i++)
		{
			TDUniversally memberInstance = new TDUniversally(m_SchemeHeader, dataR);
			OnAddRow(memberInstance);
		}
	}

	private void OnAddRow(TDUniversally memberInstance)
	{
		TDUniversally.FieldData fieldData = memberInstance.listData[m_SchemeHeader.GetFieldTypeIndex("Id")];
		string key = fieldData.ToString();
		if (!m_DataCache.ContainsKey(key))
		{
			m_DataCache.Add(key, memberInstance);
			m_DataList.Add(memberInstance);
		}
	}

	public void Reload(byte[] fileData, string filePath)
	{
	}

	public TDUniversally GetData(string id)
	{
		if (m_DataCache.ContainsKey(id))
		{
			return m_DataCache.get_Item(id);
		}
		return null;
	}

	public TDUniversally GetDataByIndex(int index)
	{
		if (index >= 0 && index < m_DataList.Count)
		{
			return m_DataList.get_Item(index);
		}
		return null;
	}
}
