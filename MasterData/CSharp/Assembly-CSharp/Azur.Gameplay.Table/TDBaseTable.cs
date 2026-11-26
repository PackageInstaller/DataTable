using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Cysharp.Text;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDBaseTable<TDataTable, TData, TKey> : IEnumerable<KeyValuePair<TKey, TData>>, IEnumerable where TDataTable : TDBaseTable<TDataTable, TData, TKey>, new() where TData : struct where TKey : IComparable<TKey>
{
	public struct TableKeyEnumerator : IEnumerator<TKey>, IEnumerator, IDisposable
	{
		private TDBaseTable<TDataTable, TData, TKey> m_Table;

		private Dictionary<TKey, int>.KeyCollection.Enumerator m_Enumerator;

		private int index;

		private TKey current;

		public TKey Current => current;

		object IEnumerator.Current => current;

		internal TableKeyEnumerator(TDBaseTable<TDataTable, TData, TKey> table)
		{
			m_Table = table;
			if (!m_Table.m_DataR.hasIdList)
			{
				m_Enumerator = m_Table.m_DataOffset.Keys.GetEnumerator();
			}
			else
			{
				m_Enumerator = default;
			}
			index = 0;
			current = default;
		}

		public bool MoveNext()
		{
			if (!m_Table.m_DataR.hasIdList)
			{
				bool flag = m_Enumerator.MoveNext();
				current = (flag ? m_Enumerator.Current : default(TKey));
				return flag;
			}
			if (index >= 0 && index < m_Table.m_RowCount)
			{
				int num = (m_Table.m_KeyIsLong ? 8 : 4);
				m_Table.m_DataR.SetCurPos(m_Table.m_KeyStart + index * num);
				m_Table.GetKey(m_Table.m_DataR, out current);
				index++;
				return true;
			}
			return false;
		}

		public void Dispose()
		{
			if (!m_Table.m_DataR.hasIdList)
			{
				m_Enumerator.Dispose();
			}
			m_Table = null;
		}

		void IEnumerator.Reset()
		{
			if (!m_Table.m_DataR.hasIdList)
			{
				((IEnumerator)m_Enumerator).Reset();
			}
			index = 0;
			current = default;
		}
	}

	public struct TableEnumerator : IEnumerator<KeyValuePair<TKey, TData>>, IEnumerator, IDisposable
	{
		private TDBaseTable<TDataTable, TData, TKey> m_Table;

		private Dictionary<TKey, int>.Enumerator m_Enumerator;

		private int index;

		private KeyValuePair<TKey, TData> current;

		public KeyValuePair<TKey, TData> Current => current;

		object IEnumerator.Current => current;

		internal TableEnumerator(TDBaseTable<TDataTable, TData, TKey> table)
		{
			m_Table = table;
			if (!m_Table.m_DataR.hasIdList)
			{
				m_Enumerator = m_Table.m_DataOffset.GetEnumerator();
			}
			else
			{
				m_Enumerator = default;
			}
			index = 0;
			current = default;
		}

		public bool MoveNext()
		{
			if (!m_Table.m_DataR.hasIdList)
			{
				bool flag = m_Enumerator.MoveNext();
				if (flag)
				{
					current = new KeyValuePair<TKey, TData>(m_Enumerator.Current.Key, m_Table.OnGenData(new TData(), m_Enumerator.Current.Value));
					return flag;
				}
				current = default;
				return flag;
			}
			if (index >= 0 && index < m_Table.m_RowCount)
			{
				int rowOffset = m_Table.m_DataStart + index * m_Table.m_DataRowWidth;
				int num = (m_Table.m_KeyIsLong ? 8 : 4);
				m_Table.m_DataR.SetCurPos(m_Table.m_KeyStart + index * num);
				m_Table.GetKey(m_Table.m_DataR, out var key);
				current = new KeyValuePair<TKey, TData>(key, m_Table.OnGenData(default, rowOffset));
				index++;
				return true;
			}
			return false;
		}

		public void Dispose()
		{
			if (!m_Table.m_DataR.hasIdList)
			{
				m_Enumerator.Dispose();
			}
			m_Table = null;
		}

		void IEnumerator.Reset()
		{
			if (!m_Table.m_DataR.hasIdList)
			{
				((IEnumerator)m_Enumerator).Reset();
			}
			index = 0;
			current = default;
		}
	}

	public static bool UseFieldName = true;

	private static TDataTable s_Instance;

	private TDTableMetaData m_MetaData;

	private readonly bool m_KeyIsInt;

	private readonly bool m_KeyIsVString;

	private readonly bool m_KeyIsLong;

	protected int[] m_ColOffsets;

	private int m_KeyStart;

	private int m_DataStart;

	private int m_DataRowWidth;

	protected int m_RowCount;

	protected TKey m_CachedKey;

	protected TData? m_CachedData;

	protected IDataStreamReader m_DataR;

	private Dictionary<TKey, int> m_DataOffset;

	private Dictionary<string, int> m_FieldHeadIndex;

	private Dictionary<int, Dictionary<int, int>> m_IntValueDict;

	private Dictionary<int, Dictionary<int, float>> m_FloatValueDict;

	private Dictionary<int, Dictionary<int, bool>> m_BoolValueDict;

	private Dictionary<int, Dictionary<int, VString>> m_VStrValueDict;

	private Dictionary<int, Dictionary<int, Vector2>> m_Vec2ValueDict;

	private Dictionary<int, Dictionary<int, Vector3>> m_Vec3ValueDict;

	private Dictionary<int, Dictionary<int, long>> m_Int64ValueDict;

	private Dictionary<int, string> m_CodeFieldNameDict;

	private Dictionary<string, int> m_DataFieldNameDict;

	public TDTableMetaData metaData => m_MetaData;

	public virtual int count
	{
		get
		{
			EnsureDataParsed();
			return m_RowCount;
		}
	}

	protected virtual string tableName => string.Empty;

	protected virtual string fingerprint => null;

	public static TDataTable GetInstance(bool force = false)
	{
		if ((s_Instance == null) | force)
		{
			s_Instance = new TDataTable();
		}
		return s_Instance;
	}

	protected virtual Dictionary<string, int> GetFieldHeadIndex()
	{
		return null;
	}

	public void Dump()
	{
		EnsureDataParsed();
		FieldType[] fieldTypes = m_DataR.GetFieldTypes();
		string[] schemeName = m_DataR.GetSchemeName();
		Dictionary<string, int> fieldHeadIndex = GetFieldHeadIndex();
		foreach (KeyValuePair<TKey, TData> item in GetInstance())
		{
			if (!m_DataOffset.TryGetValue(item.Key, out var value))
			{
				continue;
			}
			Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
			utf16ValueStringBuilder.Append($"Dump [{GetTableName()}]-[{value}]#");
			foreach (KeyValuePair<string, int> item2 in fieldHeadIndex)
			{
				for (int i = 0; i < schemeName.Length; i++)
				{
					string text = schemeName[i];
					if (string.Equals(item2.Key, text))
					{
						utf16ValueStringBuilder.Append(text);
						utf16ValueStringBuilder.Append(":");
						switch (fieldTypes[i])
						{
						case FieldType.Int:
						{
							int value4 = GetInt(value, i);
							utf16ValueStringBuilder.Append(value4);
							break;
						}
						case FieldType.Float:
						{
							float value3 = GetFloat(value, i);
							utf16ValueStringBuilder.Append(value3);
							break;
						}
						case FieldType.String:
						{
							VString vString = GetVString(value, i);
							utf16ValueStringBuilder.Append(vString);
							break;
						}
						case FieldType.Bool:
						{
							bool value2 = GetBool(value, i);
							utf16ValueStringBuilder.Append(value2);
							break;
						}
						case FieldType.Int64:
						{
							long @int = GetInt64(value, i);
							utf16ValueStringBuilder.Append(@int);
							break;
						}
						case FieldType.Vector2:
						{
							Vector2 vec2 = GetVec2(value, i);
							utf16ValueStringBuilder.Append(vec2);
							break;
						}
						case FieldType.Vector3:
						{
							Vector3 vec = GetVec3(value, i);
							utf16ValueStringBuilder.Append(vec);
							break;
						}
						}
						utf16ValueStringBuilder.Append("|");
					}
				}
			}
			MJLog.LogError(utf16ValueStringBuilder.ToString(), ELogModule.Config);
		}
	}

	public bool HasKey(TKey key)
	{
		return GetRowOffset(key) > 0;
	}

	public int GetRowOffset(TKey key)
	{
		EnsureDataParsed();
		int value;
		if (m_DataR.hasIdList)
		{
			int num = -1;
			if (m_KeyIsInt)
			{
				int searchKey = Unsafe.As<TKey, int>(ref key);
				num = StreamSearchHelper.SearchByIntKey(m_DataR, m_KeyStart, m_RowCount, 4, searchKey);
			}
			else if (m_KeyIsVString)
			{
				VString vString = Unsafe.As<TKey, VString>(ref key);
				num = StreamSearchHelper.SearchByIntKey(m_DataR, m_KeyStart, m_RowCount, 4, vString.key);
			}
			else if (m_KeyIsLong)
			{
				long searchKey2 = Unsafe.As<TKey, long>(ref key);
				num = StreamSearchHelper.SearchByLongKey(m_DataR, m_KeyStart, m_RowCount, 8, searchKey2);
			}
			if (num >= 0)
			{
				return m_DataStart + num * m_DataRowWidth;
			}
		}
		else if (m_DataOffset.TryGetValue(key, out value))
		{
			return value;
		}
		return 0;
	}

	public TableKeyEnumerator GetKeysEnumerator()
	{
		EnsureDataParsed();
		return new TableKeyEnumerator(this);
	}

	public TableEnumerator GetEnumerator()
	{
		EnsureDataParsed();
		return new TableEnumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		EnsureDataParsed();
		return new TableEnumerator(this);
	}

	IEnumerator<KeyValuePair<TKey, TData>> IEnumerable<KeyValuePair<TKey, TData>>.GetEnumerator()
	{
		EnsureDataParsed();
		return new TableEnumerator(this);
	}

	public void ClearDatas()
	{
		m_ColOffsets = null;
		m_CachedData = null;
		m_DataOffset?.Clear();
		m_DataOffset = null;
		m_DataR = null;
		m_RowCount = 0;
		m_FieldHeadIndex = null;
		m_IntValueDict?.Clear();
		m_FloatValueDict?.Clear();
		m_BoolValueDict?.Clear();
		m_VStrValueDict?.Clear();
		m_Vec2ValueDict?.Clear();
		m_Vec3ValueDict?.Clear();
		m_Int64ValueDict?.Clear();
		m_CodeFieldNameDict = null;
		m_DataFieldNameDict = null;
	}

	protected TDBaseTable()
	{
		m_MetaData = new TDTableMetaData(PreParse, Parse, GetTableName());
		Type typeFromHandle = typeof(TKey);
		m_KeyIsInt = typeFromHandle == typeof(int);
		m_KeyIsVString = typeFromHandle == typeof(VString);
		m_KeyIsLong = typeFromHandle == typeof(long);
	}

	public static TData GetData(TKey key)
	{
		return GetInstance().BaseGetData(key, TableConfig.showErrorTips);
	}

	public static TData GetData(TKey key, bool showErrorTips)
	{
		return GetInstance().BaseGetData(key, showErrorTips);
	}

	protected virtual void PreParse()
	{
		ClearExtend();
	}

	protected virtual void PrintErrorLog(ETableExceptionReason reason)
	{
		TableHelper.PrintTableException(ETableExceptionReason.Fingerprint, GetTableName(), m_DataR.GetFingerprint(), fingerprint);
	}

	protected virtual void Parse(IDataStreamReader dataR)
	{
		if (dataR == null)
		{
			MJLog.LogError("cant find table [{0}]", GetTableName(), ELogModule.Config);
			return;
		}
		dataR.BuildHead();
		ReadOnlySpan<byte> version = dataR.GetVersion();
		if (null != version && !version.SequenceEqual(TableConfig.VersionBytes))
		{
			PrintErrorLog(ETableExceptionReason.Version);
		}
		m_RowCount = dataR.GetRowCount();
		m_CachedKey = default;
		m_CachedData = null;
		m_DataR = dataR;
		if (m_DataR.GetFingerprint() != fingerprint && fingerprint != null)
		{
			PrintErrorLog(ETableExceptionReason.Fingerprint);
		}
		dataR.CheckFieldMatch(GetFieldHeadIndex(), GetTableName());
		FieldType[] fieldTypes = dataR.GetFieldTypes();
		m_ColOffsets = new int[fieldTypes.Length];
		int num = 0;
		for (int i = 0; i < fieldTypes.Length; i++)
		{
			m_ColOffsets[i] = num;
			if (!dataR.hasIdList)
			{
				num++;
			}
			switch (fieldTypes[i])
			{
			case FieldType.Int:
			case FieldType.Float:
			case FieldType.String:
				num += 4;
				break;
			case FieldType.Int64:
				num += 8;
				break;
			case FieldType.Bool:
				num = (dataR.hasIdList ? (num + 4) : (num + 1));
				break;
			case FieldType.Vector2:
				num += 8;
				break;
			case FieldType.Vector3:
				num += 12;
				break;
			case FieldType.Unkown:
				num += 4;
				break;
			}
		}
		if (dataR.hasIdList)
		{
			m_DataRowWidth = dataR.ReadInt();
			int num2 = dataR.ReadInt();
			m_KeyStart = dataR.GetCurPos();
			m_DataStart = m_KeyStart + num2;
			for (int j = 0; j < m_RowCount; j++)
			{
				int num3 = m_DataStart + j * m_DataRowWidth;
				TData data = OnGenData(default, num3);
				int curPos = dataR.GetCurPos();
				dataR.BeginDataRow(num3);
				CompleteRowAdd(data);
				dataR.SetCurPos(curPos);
			}
		}
		else
		{
			m_DataOffset = new Dictionary<TKey, int>(m_RowCount);
			for (int k = 0; k < m_RowCount; k++)
			{
				GetKeyAndOffset(dataR, out var key, out var offset);
				TData data2 = OnGenData(default, offset);
				m_DataOffset.set_Item(key, offset);
				dataR.BeginDataRow(offset);
				CompleteRowAdd(data2);
				dataR.SkipToNextDataRow();
			}
		}
	}

	protected void EnsureDataParsed()
	{
		if (m_ColOffsets == null)
		{
			RefreshDataR(forceRead: true);
		}
	}

	protected virtual IDataStreamReader RefreshDataR(bool forceRead = false)
	{
		TableMgr.GetStreamReader(m_MetaData, GetTableName(), string.Empty, out var reader, forceRead);
		return reader;
	}

	protected void GetKeyAndOffset(IDataStreamReader dataR, out TKey key, out int offset)
	{
		dataR.ParseDataRowHead();
		GetKey(dataR, out key);
		offset = dataR.GetCurRowDataOffset();
	}

	private void GetKey(IDataStreamReader dataR, out TKey key)
	{
		key = default;
		if (m_KeyIsInt)
		{
			int source = dataR.ReadInt();
			key = Unsafe.As<int, TKey>(ref source);
		}
		else if (m_KeyIsVString)
		{
			VString source2 = dataR.ReadVString();
			key = Unsafe.As<VString, TKey>(ref source2);
		}
		else if (m_KeyIsLong)
		{
			long source3 = dataR.ReadInt64();
			key = Unsafe.As<long, TKey>(ref source3);
		}
		else
		{
			MJLog.LogError("暂未支持 {0}", typeof(TKey), key, ELogModule.Config);
		}
	}

	protected virtual TData BaseGetData(TKey key, bool showErrorTips)
	{
		if (m_CachedData.HasValue && EqualityComparer<TKey>.Default.Equals(m_CachedKey, key))
		{
			return m_CachedData.Value;
		}
		EnsureDataParsed();
		if (m_DataR == null)
		{
			return default;
		}
		if (!m_DataR.hasIdList)
		{
			if (m_DataOffset.TryGetValue(key, out var value))
			{
				TData val = OnGenData(default, value);
				m_CachedKey = key;
				m_CachedData = val;
				return val;
			}
		}
		else
		{
			int rowOffset = GetRowOffset(key);
			if (rowOffset > 0)
			{
				TData val2 = OnGenData(default, rowOffset);
				m_CachedKey = key;
				m_CachedData = val2;
				return val2;
			}
		}
		return default;
	}

	protected virtual TData OnGenData(TData data, int rowOffset)
	{
		return default;
	}

	public int GetInt(int offset, int index)
	{
		return GetValue(offset, index, ref m_IntValueDict, TableHelper.ReadIntFunc);
	}

	public float GetFloat(int offset, int index)
	{
		return GetValue(offset, index, ref m_FloatValueDict, TableHelper.ReadFloatFunc);
	}

	public bool GetBool(int offset, int index)
	{
		return GetValue(offset, index, ref m_BoolValueDict, TableHelper.ReadBoolFunc);
	}

	public long GetInt64(int offset, int index)
	{
		return GetValue(offset, index, ref m_Int64ValueDict, TableHelper.ReadInt64Func);
	}

	public Vector2 GetVec2(int offset, int index)
	{
		return GetValue(offset, index, ref m_Vec2ValueDict, TableHelper.ReadVec2Func);
	}

	public Vector3 GetVec3(int offset, int index)
	{
		return GetValue(offset, index, ref m_Vec3ValueDict, TableHelper.ReadVec3Func);
	}

	public VString GetVString(int offset, int index)
	{
		return GetValue(offset, index, ref m_VStrValueDict, TableHelper.ReadVStringFunc);
	}

	private T GetValue<T>(int offset, int index, ref Dictionary<int, Dictionary<int, T>> dict, Func<IDataStreamReader, T> getValueCb)
	{
		if (offset == 0)
		{
			return default;
		}
		if (m_DataR == null)
		{
			return default;
		}
		if (!TableMgr.MMapValid && UseFieldName)
		{
			if (m_FieldHeadIndex == null)
			{
				m_FieldHeadIndex = GetFieldHeadIndex();
			}
			if (m_FieldHeadIndex == null)
			{
				return default;
			}
			if (m_CodeFieldNameDict == null)
			{
				m_CodeFieldNameDict = new Dictionary<int, string>();
				foreach (KeyValuePair<string, int> item in m_FieldHeadIndex)
				{
					m_CodeFieldNameDict.set_Item(item.Value, item.Key);
				}
			}
			if (!m_CodeFieldNameDict.TryGetValue(index, out var value))
			{
				return default;
			}
			if (m_DataFieldNameDict == null)
			{
				m_DataFieldNameDict = new Dictionary<string, int>();
				string[] schemeName = m_DataR.GetSchemeName();
				for (int i = 0; i < schemeName.Length; i++)
				{
					m_DataFieldNameDict.set_Item(schemeName[i], i);
				}
			}
			if (m_DataFieldNameDict.TryGetValue(value, out var value2))
			{
				GetValue(offset, value2, ref dict, getValueCb, out var value3);
				return value3;
			}
			return default;
		}
		IDataStreamReader dataR = m_DataR;
		if (index >= 0 && index < m_ColOffsets.Length)
		{
			dataR.BeginDataRow(offset + m_ColOffsets[index]);
			return getValueCb(dataR);
		}
		return default;
	}

	private bool GetValue<T>(int offset, int index, ref Dictionary<int, Dictionary<int, T>> dict, Func<IDataStreamReader, T> getValueCb, out T value)
	{
		value = default;
		if (dict == null)
		{
			dict = new Dictionary<int, Dictionary<int, T>>();
		}
		if (!dict.TryGetValue(offset, out var value2))
		{
			value2 = new Dictionary<int, T>();
			dict.set_Item(offset, value2);
		}
		if (!value2.TryGetValue(index, out value))
		{
			IDataStreamReader dataR = m_DataR;
			dataR.BeginDataRow(offset);
			for (int i = 0; i < index; i++)
			{
				dataR.SkipField();
			}
			value = getValueCb(dataR);
			value2.set_Item(index, value);
		}
		return true;
	}

	[Obsolete("这个函数会废弃掉，请注意不要继续使用")]
	protected virtual void CompleteRowAdd(TData data)
	{
	}

	protected virtual void ClearExtend()
	{
	}

	public string GetTableName()
	{
		return TableHelper.GetTableName(tableName);
	}
}
