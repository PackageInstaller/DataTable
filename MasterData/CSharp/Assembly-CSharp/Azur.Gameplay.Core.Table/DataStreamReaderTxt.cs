using System;
using System.Collections.Generic;
using System.Text;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.Core.Table;

public class DataStreamReaderTxt : IDataStreamReader
{
	private const int FILETYPE_ROW = 1;

	private const int FIELDNAME_ROW = 2;

	private const int SCHEME_ROW_LEN = 3;

	private TxtReader m_TxtReader;

	private string[] m_SchemeNames;

	private FieldType[] m_FieldTypes;

	private Dictionary<string, int> m_SchemeNameColMap;

	private int m_AllLen;

	private int m_Col;

	private int m_CurRow;

	private int m_CurCol;

	private int m_BakCol;

	private int m_BakCurRow;

	private int m_BakCurCol;

	public bool hasIdList => false;

	public DataStreamReaderTxt(byte[] data)
	{
		m_TxtReader = new TxtReader();
		m_TxtReader.ParseData(Encoding.UTF8.GetString(data), 0, 2);
		m_SchemeNames = m_TxtReader.GetColName();
		m_Col = m_TxtReader.GetCols();
		PreReadFieldType();
		SkipSchemeName();
		BuildSchemeNameColMap();
	}

	public void BuildHead()
	{
	}

	public int GetRowCount()
	{
		return m_TxtReader.GetRows() - 3;
	}

	public string[] GetSchemeName()
	{
		return m_SchemeNames;
	}

	public string GetFingerprint()
	{
		return null;
	}

	public bool CheckCurPosChanged()
	{
		return true;
	}

	public FieldType NextFiledType()
	{
		return m_FieldTypes[m_CurCol];
	}

	public FieldType[] GetFieldTypes()
	{
		return m_FieldTypes;
	}

	public int[] GetFieldIndex(Dictionary<string, int> fieldSourceMap)
	{
		int[] array = new int[m_Col];
		for (int i = 0; i < m_Col; i++)
		{
			string key = m_SchemeNames[i];
			if (fieldSourceMap.ContainsKey(key))
			{
				array[i] = fieldSourceMap.get_Item(key);
			}
			else
			{
				array[i] = -1;
			}
		}
		return array;
	}

	public void CheckFieldMatch(Dictionary<string, int> fieldSourceMap, string tableName)
	{
		for (int i = 0; i < m_Col; i++)
		{
			string key = m_SchemeNames[i];
			fieldSourceMap.ContainsKey(key);
		}
		foreach (string key2 in fieldSourceMap.Keys)
		{
			bool flag = false;
			for (int j = 0; j < m_SchemeNames.Length; j++)
			{
				if (m_SchemeNames[j].Equals(key2))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				MJLog.LogError("Field :{0}  removed In {1}", key2, tableName);
			}
		}
	}

	public int MoreFieldOnRow()
	{
		if (m_CurCol >= m_Col)
		{
			m_CurCol = 0;
			m_CurRow++;
			return -1;
		}
		return m_CurCol;
	}

	public void MarkCurPos()
	{
	}

	public int GetCurPos()
	{
		return 0;
	}

	public void SetCurPos(int pos)
	{
	}

	public void SkipField()
	{
		ReadString();
	}

	public void ParseDataRowHead()
	{
		m_CurCol = 0;
	}

	public void SkipToNextDataRow()
	{
		m_CurRow++;
		m_CurCol = 0;
	}

	public int GetCurRowDataOffset()
	{
		return m_CurRow;
	}

	public void BeginDataRow(int curRow)
	{
		m_CurRow = curRow;
		m_CurCol = 0;
	}

	public int ReadInt()
	{
		int result = m_TxtReader.ReadInt(m_CurRow, m_SchemeNames[m_CurCol]);
		m_CurCol++;
		return result;
	}

	public long ReadInt64()
	{
		long result = m_TxtReader.ReadInt64(m_CurRow, m_SchemeNames[m_CurCol]);
		m_CurCol++;
		return result;
	}

	public int ReadCurRowInt(string schemeName)
	{
		CacheState();
		if (!SkipToCurRowSchemeNameCol(schemeName, FieldType.Int))
		{
			return 0;
		}
		int result = ReadInt();
		RestoreState();
		return result;
	}

	public bool ReadBool()
	{
		bool result = m_TxtReader.ReadBool(m_CurRow, m_SchemeNames[m_CurCol]);
		m_CurCol++;
		return result;
	}

	public bool ReadCurRowBool(string schemeName)
	{
		CacheState();
		if (!SkipToCurRowSchemeNameCol(schemeName, FieldType.Bool))
		{
			return false;
		}
		bool result = ReadBool();
		RestoreState();
		return result;
	}

	public float ReadFloat()
	{
		float result = m_TxtReader.ReadFloat(m_CurRow, m_SchemeNames[m_CurCol]);
		m_CurCol++;
		return result;
	}

	public float ReadCurRowFloat(string schemeName)
	{
		CacheState();
		if (!SkipToCurRowSchemeNameCol(schemeName, FieldType.Float))
		{
			return 0f;
		}
		float result = ReadFloat();
		RestoreState();
		return result;
	}

	public VString ReadVString()
	{
		return new VString(ReadInt());
	}

	public string ReadString()
	{
		string result = m_TxtReader.ReadString(m_CurRow, m_SchemeNames[m_CurCol]);
		m_CurCol++;
		return result;
	}

	public List<LangString> ReadLangStringList(string group)
	{
		return null;
	}

	public string[] ReadStringArray()
	{
		string text = m_TxtReader.ReadString(m_CurRow, m_SchemeNames[m_CurCol]);
		m_CurCol++;
		return text.Split(',');
	}

	public List<List<string>> ReadStringListList()
	{
		return null;
	}

	public LangString ReadLangString(string group)
	{
		long langKey = ReadInt64();
		return new LangString
		{
			group = group,
			langKey = langKey
		};
	}

	public string ReadCurRowString(string schemeName)
	{
		CacheState();
		if (!SkipToCurRowSchemeNameCol(schemeName, FieldType.String))
		{
			return string.Empty;
		}
		string result = ReadString();
		RestoreState();
		return result;
	}

	public ReadOnlySpan<byte> GetVersion()
	{
		return null;
	}

	public Vector3 ReadVector3()
	{
		return TableHelper.ToVector3(ReadString());
	}

	public Vector3 ReadCurRowVector3(string schemeName)
	{
		CacheState();
		if (!SkipToCurRowSchemeNameCol(schemeName, FieldType.Vector3))
		{
			return Vector3.zero;
		}
		Vector3 result = ReadVector3();
		RestoreState();
		return result;
	}

	public Vector2 ReadVector2()
	{
		return TableHelper.ToVector2(ReadString());
	}

	public Vector2 ReadCurRowVector2(string schemeName)
	{
		CacheState();
		if (!SkipToCurRowSchemeNameCol(schemeName, FieldType.Vector2))
		{
			return Vector2.zero;
		}
		Vector2 result = ReadVector2();
		RestoreState();
		return result;
	}

	public void Dispose()
	{
	}

	private void SkipSchemeName()
	{
		m_CurRow += 3;
	}

	private void PreReadFieldType()
	{
		m_FieldTypes = new FieldType[m_Col];
		for (int i = 0; i < m_FieldTypes.Length; i++)
		{
			switch (m_TxtReader.ReadString(1, m_SchemeNames[i]).ToLower())
			{
			case "bool":
				m_FieldTypes[i] = FieldType.Bool;
				break;
			case "byte":
			case "int":
				m_FieldTypes[i] = FieldType.Int;
				break;
			case "float":
				m_FieldTypes[i] = FieldType.Float;
				break;
			case "string":
				m_FieldTypes[i] = FieldType.String;
				break;
			case "vector2":
				m_FieldTypes[i] = FieldType.Vector2;
				break;
			case "vector3":
				m_FieldTypes[i] = FieldType.Vector3;
				break;
			case "long":
			case "int64":
				m_FieldTypes[i] = FieldType.Int64;
				break;
			default:
				m_FieldTypes[i] = FieldType.Unkown;
				break;
			}
		}
	}

	private void BuildSchemeNameColMap()
	{
		if (m_SchemeNames != null)
		{
			m_SchemeNameColMap = new Dictionary<string, int>();
			for (int i = 0; i < m_SchemeNames.Length; i++)
			{
				m_SchemeNameColMap.set_Item(m_SchemeNames[i], i);
			}
		}
	}

	private int GetSchemeNameCol(string name)
	{
		if (m_SchemeNameColMap == null)
		{
			return -1;
		}
		if (m_SchemeNameColMap.ContainsKey(name))
		{
			return m_SchemeNameColMap.get_Item(name);
		}
		return -1;
	}

	private bool SkipToCurRowSchemeNameCol(string name, FieldType type)
	{
		int schemeNameCol = GetSchemeNameCol(name);
		if (schemeNameCol < 0 || schemeNameCol >= m_Col)
		{
			MJLog.LogError("SkipToCurRowSchemeNameCol cannot find name:{0}", name);
			return false;
		}
		if (m_FieldTypes[schemeNameCol] != type)
		{
			throw new Exception($"SkipToCurRowSchemeNameCol type mismatch name:{name} type:{type} taleType:{m_FieldTypes[schemeNameCol]}");
		}
		for (int i = 0; i < schemeNameCol; i++)
		{
			SkipField();
		}
		return true;
	}

	private void CacheState()
	{
		m_BakCol = m_Col;
		m_BakCurRow = m_CurRow;
		m_BakCurCol = m_CurCol;
	}

	private void RestoreState()
	{
		m_Col = m_BakCol;
		m_CurRow = m_BakCurRow;
		m_CurCol = m_BakCurCol;
	}
}
