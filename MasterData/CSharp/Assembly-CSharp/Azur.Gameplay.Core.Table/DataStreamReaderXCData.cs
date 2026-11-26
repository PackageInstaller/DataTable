using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.Core.Table;

public class DataStreamReaderXCData : IDataStreamReader
{
	private static List<List<string>> s_DefaultList = new List<List<string>>();

	private byte[] m_Data;

	private string m_Fingerprint;

	private string[] m_Comments;

	private FieldType[] m_FieldTypes;

	private string[] m_SchemeNames;

	private Dictionary<string, int> m_SchemeNameColMap;

	private int m_Col;

	private int m_Row;

	private int m_FingerprintLen;

	private int m_FieldCommentLen;

	private int m_FieldTypeLen;

	private int m_FieldNameLen;

	private int m_DataLen;

	private int m_Cur;

	private int m_CurCol;

	private int m_CheckCur;

	private int m_CurRowOffset;

	private int m_CurRowLength;

	private int m_BakCur;

	private int m_BakCurCol;

	private int m_BakCurRowOffset;

	private int m_BakCurRowLength;

	private const int SHEME_ROW_COUNT = 3;

	private const int FIXED_HEADER_LEN = 36;

	private const int FILE_TAG_LEN = 4;

	private const int VERSION_TAG_LEN = 4;

	private const int ROW_TAG_START = 12;

	private const int COMMENT_TAG_START = 16;

	private const byte INT0TYPE = 0;

	private const byte INT1TYPE = 1;

	private const byte INT2TYPE = 2;

	private const byte INT3TYPE = 3;

	private const byte INT4TYPE = 4;

	private const byte FLOATTYPE = 5;

	private const byte STRINGTYPE = 6;

	private const byte VECTOR2TYPE = 7;

	private const byte VECTOR3TYPE = 8;

	private const byte INT5TYPE = 9;

	private const byte INT6TYPE = 10;

	private const byte INT7TYPE = 11;

	private const byte INT8TYPE = 12;

	public bool hasIdList => false;

	public DataStreamReaderXCData(byte[] data)
	{
		m_Data = data;
		BuildHead();
	}

	public void BuildHead()
	{
		m_Cur = 0;
		m_CurCol = 0;
		m_CheckCur = 0;
		m_CurRowOffset = 0;
		m_CurRowLength = 0;
		m_BakCur = 0;
		m_BakCurCol = 0;
		m_BakCurRowOffset = 0;
		m_BakCurRowLength = 0;
		ReadHead();
		ReadFingerprint();
		ReadFieldComment();
		ReadFieldType();
		ReadFieldName();
		BuildSchemeNameColMap();
	}

	public int GetRowCount()
	{
		return m_Row - 3;
	}

	public string[] GetSchemeName()
	{
		return m_SchemeNames;
	}

	public string GetFingerprint()
	{
		return m_Fingerprint;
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
		if (m_Col < 1)
		{
			MJLog.LogError("table data col is 0 :{0}", tableName);
			return;
		}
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
		}
	}

	public int MoreFieldOnRow()
	{
		if (m_CurCol >= m_Col)
		{
			m_CurCol = 0;
			return -1;
		}
		return m_CurCol;
	}

	public void MarkCurPos()
	{
		m_CheckCur = m_Cur;
	}

	public int GetCurPos()
	{
		return m_Cur;
	}

	public void SetCurPos(int pos)
	{
		m_Cur = pos;
	}

	public bool CheckCurPosChanged()
	{
		int checkCur = m_CheckCur;
		m_CheckCur = -1;
		if (checkCur != m_Cur)
		{
			return true;
		}
		return false;
	}

	public FieldType NextFiledType()
	{
		return m_FieldTypes[m_CurCol];
	}

	public void SkipField()
	{
		if (m_Data == null || m_Cur >= m_Data.Length)
		{
			return;
		}
		int num = m_Data[m_Cur] & 0xF;
		int num2 = (m_Data[m_Cur] & 0xF0) >> 4;
		m_Cur++;
		switch (num)
		{
		case 1:
			m_Cur++;
			break;
		case 2:
			m_Cur += 2;
			break;
		case 3:
			m_Cur += 3;
			break;
		case 4:
			m_Cur += 4;
			break;
		case 9:
			m_Cur += 5;
			break;
		case 10:
			m_Cur += 6;
			break;
		case 11:
			m_Cur += 7;
			break;
		case 12:
			m_Cur += 8;
			break;
		case 5:
			m_Cur += 4;
			break;
		case 7:
			m_Cur += 8;
			break;
		case 8:
			m_Cur += 12;
			break;
		case 6:
		{
			int num3 = 0;
			switch (num2)
			{
			case 1:
				num3 = ReadInt1();
				break;
			case 2:
				num3 = ReadInt2();
				break;
			case 3:
				num3 = ReadInt3();
				break;
			case 4:
				num3 = ReadInt4();
				break;
			}
			m_Cur += num3;
			break;
		}
		}
		m_CurCol++;
	}

	public void ParseDataRowHead()
	{
		m_CurRowOffset = m_Cur;
		m_CurRowLength = ReadInt2();
		m_CurCol = 0;
	}

	public void SkipToNextDataRow()
	{
		m_Cur = m_CurRowOffset + m_CurRowLength;
		m_CurCol = 0;
	}

	public int GetCurRowDataOffset()
	{
		return m_CurRowOffset + 2;
	}

	public void BeginDataRow(int cursor)
	{
		m_Cur = cursor;
		m_CurCol = 0;
	}

	public int ReadInt()
	{
		if (m_Data == null || m_Cur >= m_Data.Length)
		{
			return 0;
		}
		int num = m_Data[m_Cur] & 0xF;
		m_Cur++;
		int result = 0;
		switch (num)
		{
		case 0:
			result = 0;
			break;
		case 1:
			result = ReadInt1();
			break;
		case 2:
			result = ReadInt2();
			break;
		case 3:
			result = ReadInt3();
			break;
		case 4:
			result = ReadInt4();
			break;
		}
		m_CurCol++;
		return result;
	}

	public long ReadInt64()
	{
		if (m_Data == null || m_Cur >= m_Data.Length)
		{
			return 0L;
		}
		int num = m_Data[m_Cur] & 0xF;
		m_Cur++;
		long result = 0L;
		switch (num)
		{
		case 0:
			result = 0L;
			break;
		case 1:
			result = ReadInt1();
			break;
		case 2:
			result = ReadInt2();
			break;
		case 3:
			result = ReadInt3();
			break;
		case 4:
			result = ReadInt4();
			break;
		case 9:
			result = ReadInt5();
			break;
		case 10:
			result = ReadInt6();
			break;
		case 11:
			result = ReadInt7();
			break;
		case 12:
			result = ReadInt8();
			break;
		}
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
		if (m_Data == null || m_Cur >= m_Data.Length)
		{
			return false;
		}
		int num = m_Data[m_Cur] & 0xF;
		m_Cur++;
		int num2 = 0;
		if (num == 1)
		{
			num2 = ReadInt1();
		}
		m_CurCol++;
		return num2 > 0;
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

	public Vector3 ReadVector3()
	{
		if (m_Data == null || m_Cur >= m_Data.Length)
		{
			return Vector3.zero;
		}
		int num = m_Data[m_Cur] & 0xF;
		m_Cur++;
		if (num != 8)
		{
			throw new Exception("Type Mismatch Must be Vector3");
		}
		float x = ReadSingleBigEndian(m_Data, m_Cur);
		m_Cur += 4;
		float y = ReadSingleBigEndian(m_Data, m_Cur);
		m_Cur += 4;
		float z = ReadSingleBigEndian(m_Data, m_Cur);
		m_Cur += 4;
		m_CurCol++;
		return new Vector3(x, y, z);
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
		if (m_Data == null || m_Cur >= m_Data.Length)
		{
			return Vector2.zero;
		}
		int num = m_Data[m_Cur] & 0xF;
		m_Cur++;
		if (num != 7)
		{
			throw new Exception("Type Mismatch Must be Vector2");
		}
		float x = ReadSingleBigEndian(m_Data, m_Cur);
		m_Cur += 4;
		float y = ReadSingleBigEndian(m_Data, m_Cur);
		m_Cur += 4;
		m_CurCol++;
		return new Vector2(x, y);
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

	public float ReadFloat()
	{
		if (m_Data == null || m_Cur >= m_Data.Length)
		{
			return 0f;
		}
		int num = m_Data[m_Cur] & 0xF;
		m_Cur++;
		if (num != 5)
		{
			throw new Exception("Type Mismatch Must be Float");
		}
		float result = ReadSingleBigEndian(m_Data, m_Cur);
		m_Cur += 4;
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
		return ReadString().ToVString();
	}

	public string ReadString()
	{
		if (m_Data == null || m_Cur >= m_Data.Length)
		{
			return string.Empty;
		}
		int num = m_Data[m_Cur] & 0xF;
		int num2 = (m_Data[m_Cur] & 0xF0) >> 4;
		int num3 = 0;
		m_Cur++;
		if (num != 6)
		{
			throw new Exception("Type Mismatch Must be String");
		}
		_ = string.Empty;
		switch (num2)
		{
		case 0:
			num3 = 0;
			break;
		case 1:
			num3 = ReadInt1();
			break;
		case 2:
			num3 = ReadInt2();
			break;
		case 3:
			num3 = ReadInt3();
			break;
		case 4:
			num3 = ReadInt4();
			break;
		}
		string result = Encoding.UTF8.GetString(m_Data, m_Cur, num3);
		m_Cur += num3;
		m_CurCol++;
		return result;
	}

	public List<LangString> ReadLangStringList(string group)
	{
		string[] array = ReadString().Split('|');
		List<LangString> list = new List<LangString>();
		for (int i = 0; i < array.Length; i++)
		{
			LangString langString = new LangString();
			langString.group = group;
			langString.langKey = long.Parse(array[i]);
			list.Add(langString);
		}
		return list;
	}

	public string[] ReadStringArray()
	{
		string value = ReadString();
		if (string.IsNullOrEmpty(value))
		{
			return Array.Empty<string>();
		}
		return value.ToStringArray();
	}

	public List<List<string>> ReadStringListList()
	{
		string text = ReadString();
		if (string.IsNullOrEmpty(text))
		{
			return s_DefaultList;
		}
		string[] array = text.Split('|');
		List<List<string>> list = new List<List<string>>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(',');
			List<string> list2 = new List<string>();
			for (int j = 0; j < array2.Length; j++)
			{
				list2.Add(array2[j]);
			}
			list.Add(list2);
		}
		return list;
	}

	public LangString ReadLangString(string group)
	{
		string s = ReadString();
		return new LangString
		{
			group = group,
			langKey = long.Parse(s)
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

	public void Dispose()
	{
	}

	public ReadOnlySpan<byte> GetVersion()
	{
		return m_Data[4..8];
	}

	private void ReadHead()
	{
		m_Cur += 8;
		m_Col = ReadInt4();
		m_Row = ReadInt4();
		m_FingerprintLen = ReadInt4();
		m_FieldCommentLen = ReadInt4();
		m_FieldTypeLen = ReadInt4();
		m_FieldNameLen = ReadInt4();
		m_DataLen = ReadInt4();
	}

	private void SkipHeadAndField()
	{
		m_Cur = 36 + m_FingerprintLen + m_FieldCommentLen + m_FieldTypeLen + m_FieldNameLen;
	}

	private void ReadFingerprint()
	{
		m_Cur = 36;
		m_Fingerprint = Encoding.UTF8.GetString(m_Data, m_Cur, m_FingerprintLen);
	}

	private void ReadFieldComment()
	{
		m_Cur = 36 + m_FingerprintLen;
		m_Comments = new string[m_Col];
		for (int i = 0; i < m_Col; i++)
		{
			m_Comments[i] = ReadString();
		}
		m_Cur = 36 + m_FingerprintLen + m_FieldCommentLen;
		m_CurCol = 0;
	}

	private void ReadFieldType()
	{
		m_Cur = 36 + m_FingerprintLen + m_FieldCommentLen;
		m_FieldTypes = new FieldType[m_Col];
		for (int i = 0; i < m_Col; i++)
		{
			switch (ReadString().ToLower())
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
		m_Cur = 36 + m_FingerprintLen + m_FieldCommentLen + m_FieldTypeLen;
		m_CurCol = 0;
	}

	private void ReadFieldName()
	{
		m_Cur = 36 + m_FingerprintLen + m_FieldCommentLen + m_FieldTypeLen;
		m_SchemeNames = new string[m_Col];
		for (int i = 0; i < m_Col; i++)
		{
			m_SchemeNames[i] = ReadString();
		}
		m_Cur = 36 + m_FingerprintLen + m_FieldCommentLen + m_FieldTypeLen + m_FieldNameLen;
		m_CurCol = 0;
	}

	private float ReadSingleBigEndian(byte[] data, int offset)
	{
		return ReadSingle(data, offset, littleEndian: false);
	}

	private float ReadSingleLittleEndian(byte[] data, int offset)
	{
		return ReadSingle(data, offset, littleEndian: true);
	}

	private float ReadSingle(byte[] data, int offset, bool littleEndian)
	{
		if (BitConverter.IsLittleEndian == littleEndian)
		{
			return BitConverter.ToSingle(data, offset);
		}
		byte b = data[offset];
		byte b2 = data[offset + 1];
		data[offset] = data[offset + 3];
		data[offset + 1] = data[offset + 2];
		data[offset + 2] = b2;
		data[offset + 3] = b;
		float result = BitConverter.ToSingle(data, offset);
		data[offset + 3] = data[offset];
		data[offset + 2] = data[offset + 1];
		data[offset + 1] = b2;
		data[offset] = b;
		return result;
	}

	private int ReadInt1()
	{
		sbyte result = (sbyte)m_Data[m_Cur];
		m_Cur++;
		return result;
	}

	private short ReadInt2()
	{
		short network = BitConverter.ToInt16(m_Data, m_Cur);
		m_Cur += 2;
		return IPAddress.NetworkToHostOrder(network);
	}

	private int ReadInt3()
	{
		int num = 0;
		num = (((m_Data[m_Cur] & 0x80) != 0) ? (-16777216) : 0);
		num |= m_Data[m_Cur] << 16;
		num |= m_Data[m_Cur + 1] << 8;
		num |= m_Data[m_Cur + 2];
		m_Cur += 3;
		return num;
	}

	private int ReadInt4()
	{
		int network = BitConverter.ToInt32(m_Data, m_Cur);
		m_Cur += 4;
		return IPAddress.NetworkToHostOrder(network);
	}

	private int ReadInt4(byte[] data, int index)
	{
		return IPAddress.NetworkToHostOrder(BitConverter.ToInt32(data, index));
	}

	private long ReadInt5()
	{
		long num = 0L;
		num = (((m_Data[m_Cur] & 0x80) != 0) ? (-1099511627776L) : 0);
		num |= (long)((ulong)m_Data[m_Cur] << 32);
		num |= (long)((ulong)m_Data[m_Cur + 1] << 24);
		num |= (long)((ulong)m_Data[m_Cur + 2] << 16);
		num |= (long)((ulong)m_Data[m_Cur + 3] << 8);
		num |= m_Data[m_Cur + 4];
		m_Cur += 5;
		return num;
	}

	private long ReadInt6()
	{
		long num = 0L;
		num = (((m_Data[m_Cur] & 0x80) != 0) ? (-281474976710656L) : 0);
		num |= (long)((ulong)m_Data[m_Cur] << 40);
		num |= (long)((ulong)m_Data[m_Cur + 1] << 32);
		num |= (long)((ulong)m_Data[m_Cur + 2] << 24);
		num |= (long)((ulong)m_Data[m_Cur + 3] << 16);
		num |= (long)((ulong)m_Data[m_Cur + 4] << 8);
		num |= m_Data[m_Cur + 5];
		m_Cur += 6;
		return num;
	}

	private long ReadInt7()
	{
		long num = 0L;
		num = (((m_Data[m_Cur] & 0x80) != 0) ? (-72057594037927936L) : 0);
		num |= (long)((ulong)m_Data[m_Cur] << 48);
		num |= (long)((ulong)m_Data[m_Cur + 1] << 40);
		num |= (long)((ulong)m_Data[m_Cur + 2] << 32);
		num |= (long)((ulong)m_Data[m_Cur + 3] << 24);
		num |= (long)((ulong)m_Data[m_Cur + 4] << 16);
		num |= (long)((ulong)m_Data[m_Cur + 5] << 8);
		num |= m_Data[m_Cur + 6];
		m_Cur += 7;
		return num;
	}

	private long ReadInt8()
	{
		long network = BitConverter.ToInt64(m_Data, m_Cur);
		m_Cur += 8;
		return IPAddress.NetworkToHostOrder(network);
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
		for (int i = 0; i < m_SchemeNames.Length; i++)
		{
			if (string.Equals(m_SchemeNames[i], name))
			{
				return i;
			}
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
			MJLog.LogError("SkipToCurRowSchemeNameCol type mismatch name:{0} type:{1} taleType:{2}", name, type, m_FieldTypes[schemeNameCol]);
		}
		for (int i = 0; i < schemeNameCol; i++)
		{
			SkipField();
		}
		return true;
	}

	private void CacheState()
	{
		m_BakCur = m_Cur;
		m_BakCurCol = m_CurCol;
		m_BakCurRowOffset = m_CurRowOffset;
		m_BakCurRowLength = m_CurRowLength;
	}

	private void RestoreState()
	{
		m_Cur = m_BakCur;
		m_CurCol = m_BakCurCol;
		m_CurRowOffset = m_BakCurRowOffset;
		m_CurRowLength = m_BakCurRowLength;
	}
}
