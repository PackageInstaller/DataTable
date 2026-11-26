using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.Core.Table;

public class TDUniversallySet
{
	private Dictionary<string, TDUniversally.FieldData> m_DataDict = new Dictionary<string, TDUniversally.FieldData>();

	public static readonly TDUniversallySet empty = new TDUniversallySet();

	public void ReadData(IDataStreamReader dataR, string fieldName)
	{
		if (!m_DataDict.ContainsKey(fieldName))
		{
			switch (dataR.NextFiledType())
			{
			case FieldType.Bool:
				m_DataDict.Add(fieldName, new TDUniversally.FieldData(dataR.ReadBool()));
				break;
			case FieldType.Int:
				m_DataDict.Add(fieldName, new TDUniversally.FieldData(dataR.ReadInt()));
				break;
			case FieldType.Int64:
				m_DataDict.Add(fieldName, new TDUniversally.FieldData(dataR.ReadInt64()));
				break;
			case FieldType.Float:
				m_DataDict.Add(fieldName, new TDUniversally.FieldData(dataR.ReadFloat()));
				break;
			case FieldType.String:
				m_DataDict.Add(fieldName, new TDUniversally.FieldData(dataR.ReadString()));
				break;
			case FieldType.Vector2:
				m_DataDict.Add(fieldName, new TDUniversally.FieldData(dataR.ReadVector2()));
				break;
			case FieldType.Vector3:
				m_DataDict.Add(fieldName, new TDUniversally.FieldData(dataR.ReadVector3()));
				break;
			default:
				dataR.SkipField();
				break;
			}
		}
	}

	public bool GetBool(string fieldName, bool defaultValue = false)
	{
		if (m_DataDict.TryGetValue(fieldName, out var value))
		{
			return value.boolVal;
		}
		return defaultValue;
	}

	public int GetInt(string fieldName, int defaultValue = 0)
	{
		if (m_DataDict.TryGetValue(fieldName, out var value))
		{
			return value.intVal;
		}
		return defaultValue;
	}

	public long GetInt64(string fieldName, long defaultValue = 0L)
	{
		if (m_DataDict.TryGetValue(fieldName, out var value))
		{
			return value.longVal;
		}
		return defaultValue;
	}

	public float GetFloat(string fieldName, float defaultValue = 0f)
	{
		if (m_DataDict.TryGetValue(fieldName, out var value))
		{
			return value.floatVal;
		}
		return defaultValue;
	}

	public Vector2 GetVector2(string fieldName, Vector2 defaultValue = default(Vector2))
	{
		if (m_DataDict.TryGetValue(fieldName, out var value))
		{
			return value.vector2Val;
		}
		return defaultValue;
	}

	public Vector3 GetVector3(string fieldName, Vector3 defaultValue = default(Vector3))
	{
		if (m_DataDict.TryGetValue(fieldName, out var value))
		{
			return value.vector3Val;
		}
		return defaultValue;
	}

	public string GetString(string fieldName, string defaultValue = "")
	{
		if (m_DataDict.TryGetValue(fieldName, out var value))
		{
			return value.stringVal;
		}
		return defaultValue;
	}
}
