using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Azur.Gameplay.Core.Table;

public class DataStreamReaderXCFile : IDataStreamReader
{
	private FileStream m_File;

	private int m_FileLen;

	private string[] m_Comments;

	private FieldType[] m_FieldTypes;

	private string[] m_SchemeNames;

	private Dictionary<string, int> m_SchemeNameColMap;

	private int m_Col;

	private int m_Row;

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

	private const int FIXED_HEADER_LEN = 32;

	private const int FILE_TAG_LEN = 4;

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

	private byte[] m_TempByte2 = new byte[2];

	private byte[] m_TempByte3 = new byte[3];

	private byte[] m_TempByte4 = new byte[4];

	private byte[] m_TempByte5 = new byte[5];

	private byte[] m_TempByte6 = new byte[6];

	private byte[] m_TempByte7 = new byte[7];

	private byte[] m_TempByte8 = new byte[8];

	private byte[] m_TempByte256 = new byte[256];

	public bool hasIdList => false;

	public DataStreamReaderXCFile(string filePath)
	{
		m_File = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: false);
		m_FileLen = (int)m_File.Length;
		ReadHead();
		ReadFieldComment();
		ReadFieldType();
		ReadFieldName();
		BuildSchemeNameColMap();
	}

	public void BuildHead()
	{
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
		return null;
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
		if (m_File == null || m_Cur >= m_FileLen)
		{
			return;
		}
		byte b = GetByte(m_Cur);
		int num = b & 0xF;
		int num2 = (b & 0xF0) >> 4;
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
		if (m_File == null || m_Cur >= m_FileLen)
		{
			return 0;
		}
		int num = GetByte(m_Cur) & 0xF;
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
		if (m_File == null || m_Cur >= m_FileLen)
		{
			return 0L;
		}
		int num = GetByte(m_Cur) & 0xF;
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
		if (m_File == null || m_Cur >= m_FileLen)
		{
			return false;
		}
		int num = GetByte(m_Cur) & 0xF;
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
		if (m_File == null || m_Cur >= m_FileLen)
		{
			return Vector3.zero;
		}
		int num = GetByte(m_Cur) & 0xF;
		m_Cur++;
		if (num != 8)
		{
			throw new Exception("Type Mismatch Must be Vector3");
		}
		float x = ReadSingleBigEndian(m_File, m_Cur);
		m_Cur += 4;
		float y = ReadSingleBigEndian(m_File, m_Cur);
		m_Cur += 4;
		float z = ReadSingleBigEndian(m_File, m_Cur);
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
		if (m_File == null || m_Cur >= m_FileLen)
		{
			return Vector2.zero;
		}
		int num = GetByte(m_Cur) & 0xF;
		m_Cur++;
		if (num != 7)
		{
			throw new Exception("Type Mismatch Must be Vector2");
		}
		float x = ReadSingleBigEndian(m_File, m_Cur);
		m_Cur += 4;
		float y = ReadSingleBigEndian(m_File, m_Cur);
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
		if (m_File == null || m_Cur >= m_FileLen)
		{
			return 0f;
		}
		int num = GetByte(m_Cur) & 0xF;
		m_Cur++;
		if (num != 5)
		{
			throw new Exception("Type Mismatch Must be Float");
		}
		float result = ReadSingleBigEndian(m_File, m_Cur);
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
		return new VString(ReadInt());
	}

	public string ReadString()
	{
		if (m_File == null || m_Cur >= m_FileLen)
		{
			return string.Empty;
		}
		byte b = GetByte(m_Cur);
		int num = b & 0xF;
		int num2 = (b & 0xF0) >> 4;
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
		string result = GetString(m_Cur, num3);
		m_Cur += num3;
		m_CurCol++;
		return result;
	}

	public List<LangString> ReadLangStringList(string group)
	{
		return null;
	}

	public string[] ReadStringArray()
	{
		string text = ReadString();
		if (string.IsNullOrEmpty(text))
		{
			return Array.Empty<string>();
		}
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

	public void Dispose()
	{
		if (m_File != null)
		{
			m_File.Close();
		}
		m_File = null;
		m_FileLen = 0;
	}

	private void ReadHead()
	{
		m_Cur += 4;
		m_Col = ReadInt4();
		m_Row = ReadInt4();
		m_FieldCommentLen = ReadInt4();
		m_FieldTypeLen = ReadInt4();
		m_FieldNameLen = ReadInt4();
		m_DataLen = ReadInt4();
	}

	private void SkipHeadAndField()
	{
		m_Cur = 32 + m_FieldCommentLen + m_FieldTypeLen + m_FieldNameLen;
	}

	private void ReadFieldComment()
	{
		m_Cur = 32;
		m_Comments = new string[m_Col];
		for (int i = 0; i < m_Col; i++)
		{
			m_Comments[i] = ReadString();
		}
		m_Cur = 32 + m_FieldCommentLen;
		m_CurCol = 0;
	}

	private void ReadFieldType()
	{
		m_Cur = 32 + m_FieldCommentLen;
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
		m_Cur = 32 + m_FieldCommentLen + m_FieldTypeLen;
		m_CurCol = 0;
	}

	private void ReadFieldName()
	{
		m_Cur = 32 + m_FieldCommentLen + m_FieldTypeLen;
		m_SchemeNames = new string[m_Col];
		for (int i = 0; i < m_Col; i++)
		{
			m_SchemeNames[i] = ReadString();
		}
		m_Cur = 32 + m_FieldCommentLen + m_FieldTypeLen + m_FieldNameLen;
		m_CurCol = 0;
	}

	private FieldType GetFieldType(int typeVal)
	{
		switch (typeVal)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
			return FieldType.Int;
		case 9:
		case 10:
		case 11:
		case 12:
			return FieldType.Int64;
		case 5:
			return FieldType.Float;
		case 7:
			return FieldType.Vector2;
		case 8:
			return FieldType.Vector3;
		default:
			return FieldType.String;
		}
	}

	private float ReadSingleBigEndian(FileStream fileStream, int offset)
	{
		return ReadSingle(fileStream, offset, littleEndian: false);
	}

	private float ReadSingleLittleEndian(FileStream fileStream, int offset)
	{
		return ReadSingle(fileStream, offset, littleEndian: true);
	}

	private float ReadSingle(FileStream fileStream, int offset, bool littleEndian)
	{
		byte[] @byte = GetByte4(offset);
		if (BitConverter.IsLittleEndian != littleEndian)
		{
			byte b = @byte[0];
			@byte[0] = @byte[3];
			@byte[3] = b;
			b = @byte[1];
			@byte[1] = @byte[2];
			@byte[2] = b;
		}
		return BitConverter.ToSingle(@byte, 0);
	}

	private int ReadInt1()
	{
		sbyte result = (sbyte)GetByte(m_Cur);
		m_Cur++;
		return result;
	}

	private short ReadInt2()
	{
		byte[] @byte = GetByte2(m_Cur);
		m_Cur += 2;
		return IPAddress.NetworkToHostOrder(BitConverter.ToInt16(@byte, 0));
	}

	private int ReadInt3()
	{
		int num = 0;
		byte[] @byte = GetByte3(m_Cur);
		num = (((@byte[0] & 0x80) != 0) ? (-16777216) : 0);
		num |= @byte[0] << 16;
		num |= @byte[1] << 8;
		num |= @byte[2];
		m_Cur += 3;
		return num;
	}

	private int ReadInt4()
	{
		byte[] @byte = GetByte4(m_Cur);
		m_Cur += 4;
		return IPAddress.NetworkToHostOrder(BitConverter.ToInt32(@byte, 0));
	}

	private long ReadInt5()
	{
		long num = 0L;
		byte[] @byte = GetByte5(m_Cur);
		num = (((@byte[0] & 0x80) != 0) ? (-1099511627776L) : 0);
		num |= (long)((ulong)@byte[0] << 32);
		num |= (long)((ulong)@byte[1] << 24);
		num |= (long)((ulong)@byte[2] << 16);
		num |= (long)((ulong)@byte[3] << 8);
		num |= @byte[4];
		m_Cur += 5;
		return num;
	}

	private long ReadInt6()
	{
		long num = 0L;
		byte[] @byte = GetByte6(m_Cur);
		num = (((@byte[0] & 0x80) != 0) ? (-281474976710656L) : 0);
		num |= (long)((ulong)@byte[0] << 40);
		num |= (long)((ulong)@byte[1] << 32);
		num |= (long)((ulong)@byte[2] << 24);
		num |= (long)((ulong)@byte[3] << 16);
		num |= (long)((ulong)@byte[4] << 8);
		num |= @byte[5];
		m_Cur += 6;
		return num;
	}

	private long ReadInt7()
	{
		long num = 0L;
		byte[] @byte = GetByte7(m_Cur);
		num = (((@byte[0] & 0x80) != 0) ? (-72057594037927936L) : 0);
		num |= (long)((ulong)@byte[0] << 48);
		num |= (long)((ulong)@byte[1] << 40);
		num |= (long)((ulong)@byte[2] << 32);
		num |= (long)((ulong)@byte[3] << 24);
		num |= (long)((ulong)@byte[4] << 16);
		num |= (long)((ulong)@byte[5] << 8);
		num |= @byte[6];
		m_Cur += 7;
		return num;
	}

	private long ReadInt8()
	{
		byte[] @byte = GetByte8(m_Cur);
		m_Cur += 8;
		return IPAddress.NetworkToHostOrder(BitConverter.ToInt64(@byte, 0));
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
			return false;
		}
		_ = m_FieldTypes[schemeNameCol];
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

	private byte GetByte(int pos)
	{
		if (m_File == null || pos >= m_FileLen)
		{
			return 0;
		}
		if (m_File.Position != pos)
		{
			m_File.Seek(pos, SeekOrigin.Begin);
		}
		return (byte)m_File.ReadByte();
	}

	private byte[] GetByte2(int pos)
	{
		m_TempByte2[0] = 0;
		m_TempByte2[1] = 0;
		if (m_File == null || pos >= m_FileLen)
		{
			return m_TempByte2;
		}
		if (m_File.Position != pos)
		{
			m_File.Seek(pos, SeekOrigin.Begin);
		}
		m_File.Read(m_TempByte2, 0, 2);
		return m_TempByte2;
	}

	private byte[] GetByte3(int pos)
	{
		m_TempByte3[0] = 0;
		m_TempByte3[1] = 0;
		m_TempByte3[2] = 0;
		if (m_File == null || pos >= m_FileLen)
		{
			return m_TempByte3;
		}
		if (m_File.Position != pos)
		{
			m_File.Seek(pos, SeekOrigin.Begin);
		}
		m_File.Read(m_TempByte3, 0, 3);
		return m_TempByte3;
	}

	private byte[] GetByte4(int pos)
	{
		m_TempByte4[0] = 0;
		m_TempByte4[1] = 0;
		m_TempByte4[2] = 0;
		m_TempByte4[3] = 0;
		if (m_File == null || pos >= m_FileLen)
		{
			return m_TempByte4;
		}
		if (m_File.Position != pos)
		{
			m_File.Seek(pos, SeekOrigin.Begin);
		}
		m_File.Read(m_TempByte4, 0, 4);
		return m_TempByte4;
	}

	private byte[] GetByte5(int pos)
	{
		m_TempByte5[0] = 0;
		m_TempByte5[1] = 0;
		m_TempByte5[2] = 0;
		m_TempByte5[3] = 0;
		m_TempByte5[4] = 0;
		if (m_File == null || pos >= m_FileLen)
		{
			return m_TempByte5;
		}
		if (m_File.Position != pos)
		{
			m_File.Seek(pos, SeekOrigin.Begin);
		}
		m_File.Read(m_TempByte5, 0, 5);
		return m_TempByte5;
	}

	private byte[] GetByte6(int pos)
	{
		m_TempByte6[0] = 0;
		m_TempByte6[1] = 0;
		m_TempByte6[2] = 0;
		m_TempByte6[3] = 0;
		m_TempByte6[4] = 0;
		m_TempByte6[5] = 0;
		if (m_File == null || pos >= m_FileLen)
		{
			return m_TempByte6;
		}
		if (m_File.Position != pos)
		{
			m_File.Seek(pos, SeekOrigin.Begin);
		}
		m_File.Read(m_TempByte6, 0, 6);
		return m_TempByte6;
	}

	private byte[] GetByte7(int pos)
	{
		m_TempByte7[0] = 0;
		m_TempByte7[1] = 0;
		m_TempByte7[2] = 0;
		m_TempByte7[3] = 0;
		m_TempByte7[4] = 0;
		m_TempByte7[5] = 0;
		m_TempByte7[6] = 0;
		if (m_File == null || pos >= m_FileLen)
		{
			return m_TempByte7;
		}
		if (m_File.Position != pos)
		{
			m_File.Seek(pos, SeekOrigin.Begin);
		}
		m_File.Read(m_TempByte7, 0, 7);
		return m_TempByte7;
	}

	private byte[] GetByte8(int pos)
	{
		m_TempByte8[0] = 0;
		m_TempByte8[1] = 0;
		m_TempByte8[2] = 0;
		m_TempByte8[3] = 0;
		m_TempByte8[4] = 0;
		m_TempByte8[5] = 0;
		m_TempByte8[6] = 0;
		m_TempByte8[7] = 0;
		if (m_File == null || pos >= m_FileLen)
		{
			return m_TempByte8;
		}
		if (m_File.Position != pos)
		{
			m_File.Seek(pos, SeekOrigin.Begin);
		}
		m_File.Read(m_TempByte8, 0, 8);
		return m_TempByte8;
	}

	private string GetString(int pos, int len)
	{
		if (m_File == null || pos + len > m_FileLen)
		{
			return string.Empty;
		}
		byte[] array = null;
		if (len > m_TempByte256.Length)
		{
			array = new byte[len];
		}
		else
		{
			Array.Clear(m_TempByte256, 0, m_TempByte256.Length);
			array = m_TempByte256;
		}
		if (m_File.Position != pos)
		{
			m_File.Seek(pos, SeekOrigin.Begin);
		}
		m_File.Read(array, 0, len);
		return Encoding.UTF8.GetString(array, 0, len);
	}
}
