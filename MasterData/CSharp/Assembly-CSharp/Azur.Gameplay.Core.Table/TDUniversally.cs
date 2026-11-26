using System.Runtime.InteropServices;
using UnityEngine;

namespace Azur.Gameplay.Core.Table;

public class TDUniversally
{
	[StructLayout(LayoutKind.Explicit)]
	public struct FieldData
	{
		[FieldOffset(0)]
		public FieldType m_FieldType;

		[FieldOffset(4)]
		public int m_IntVal;

		[FieldOffset(4)]
		public long m_LongVal;

		[FieldOffset(4)]
		public float m_FloatVal;

		[FieldOffset(4)]
		public Vector2 m_Vector2Val;

		[FieldOffset(4)]
		public Vector3 m_Vector3Val;

		[FieldOffset(8)]
		public string m_StringVal;

		public FieldType fieldType => m_FieldType;

		public bool boolVal
		{
			get
			{
				if (m_FieldType != FieldType.Bool)
				{
					return false;
				}
				if (m_IntVal <= 0)
				{
					return false;
				}
				return true;
			}
		}

		public int intVal
		{
			get
			{
				if (m_FieldType != FieldType.Int)
				{
					return 0;
				}
				return m_IntVal;
			}
		}

		public long longVal
		{
			get
			{
				if (m_FieldType != FieldType.Int64)
				{
					return 0L;
				}
				return m_LongVal;
			}
		}

		public float floatVal
		{
			get
			{
				if (m_FieldType != FieldType.Float)
				{
					return 0f;
				}
				return m_FloatVal;
			}
		}

		public string stringVal
		{
			get
			{
				if (m_FieldType != FieldType.String)
				{
					return string.Empty;
				}
				return m_StringVal;
			}
		}

		public Vector2 vector2Val
		{
			get
			{
				if (m_FieldType != FieldType.Vector2)
				{
					return Vector2.zero;
				}
				return m_Vector2Val;
			}
		}

		public Vector3 vector3Val
		{
			get
			{
				if (m_FieldType != FieldType.Vector3)
				{
					return Vector3.zero;
				}
				return m_Vector3Val;
			}
		}

		public FieldData(bool val)
		{
			m_FieldType = FieldType.Bool;
			m_LongVal = 0L;
			m_FloatVal = 0f;
			m_StringVal = string.Empty;
			m_Vector2Val = Vector2.zero;
			m_Vector3Val = Vector3.zero;
			m_IntVal = (val ? 1 : 0);
		}

		public FieldData(int val)
		{
			m_FieldType = FieldType.Int;
			m_LongVal = 0L;
			m_FloatVal = 0f;
			m_StringVal = string.Empty;
			m_Vector2Val = Vector2.zero;
			m_Vector3Val = Vector3.zero;
			m_IntVal = val;
		}

		public FieldData(long val)
		{
			m_FieldType = FieldType.Int64;
			m_IntVal = 0;
			m_FloatVal = 0f;
			m_StringVal = string.Empty;
			m_Vector2Val = Vector2.zero;
			m_Vector3Val = Vector3.zero;
			m_LongVal = val;
		}

		public FieldData(float val)
		{
			m_FieldType = FieldType.Float;
			m_IntVal = 0;
			m_LongVal = 0L;
			m_StringVal = string.Empty;
			m_Vector2Val = Vector2.zero;
			m_Vector3Val = Vector3.zero;
			m_FloatVal = val;
		}

		public FieldData(string val)
		{
			m_FieldType = FieldType.String;
			m_IntVal = 0;
			m_LongVal = 0L;
			m_FloatVal = 0f;
			m_Vector2Val = Vector2.zero;
			m_Vector3Val = Vector3.zero;
			m_StringVal = val;
		}

		public FieldData(Vector2 val)
		{
			m_FieldType = FieldType.Vector2;
			m_IntVal = 0;
			m_LongVal = 0L;
			m_FloatVal = 0f;
			m_StringVal = string.Empty;
			m_Vector3Val = Vector3.zero;
			m_Vector2Val = val;
		}

		public FieldData(Vector3 val)
		{
			m_FieldType = FieldType.Vector2;
			m_IntVal = 0;
			m_LongVal = 0L;
			m_FloatVal = 0f;
			m_StringVal = string.Empty;
			m_Vector2Val = Vector3.zero;
			m_Vector3Val = val;
		}

		public override string ToString()
		{
			switch (m_FieldType)
			{
			case FieldType.Int:
				return m_IntVal.ToString();
			case FieldType.Float:
				return m_FloatVal.ToString();
			case FieldType.String:
				return m_StringVal;
			case FieldType.Vector2:
				return m_Vector2Val.ToString();
			case FieldType.Vector3:
				return m_Vector3Val.ToString();
			case FieldType.Bool:
				if (m_IntVal <= 0)
				{
					return "false";
				}
				return "true";
			case FieldType.Int64:
				return m_LongVal.ToString();
			default:
				return base.ToString();
			}
		}
	}

	private FieldData[] m_ListData;

	private TDUniversallySchemeHeader m_SchemeHeader;

	public FieldData[] listData => m_ListData;

	public bool GetBool(string fieldName, bool defaultValue = false)
	{
		if (m_SchemeHeader.fieldTypeIndex.TryGetValue(fieldName, out var value))
		{
			return m_ListData[value].boolVal;
		}
		return defaultValue;
	}

	public int GetInt(string fieldName, int defaultValue = 0)
	{
		if (m_SchemeHeader.fieldTypeIndex.TryGetValue(fieldName, out var value))
		{
			return m_ListData[value].intVal;
		}
		return defaultValue;
	}

	public long GetInt64(string fieldName, long defaultValue = 0L)
	{
		if (m_SchemeHeader.fieldTypeIndex.TryGetValue(fieldName, out var value))
		{
			return m_ListData[value].longVal;
		}
		return defaultValue;
	}

	public float GetFloat(string fieldName, float defaultValue = 0f)
	{
		if (m_SchemeHeader.fieldTypeIndex.TryGetValue(fieldName, out var value))
		{
			return m_ListData[value].floatVal;
		}
		return defaultValue;
	}

	public Vector2 GetVector2(string fieldName, Vector2 defaultValue = default(Vector2))
	{
		if (m_SchemeHeader.fieldTypeIndex.TryGetValue(fieldName, out var value))
		{
			return m_ListData[value].vector2Val;
		}
		return defaultValue;
	}

	public Vector3 GetVector3(string fieldName, Vector3 defaultValue = default(Vector3))
	{
		if (m_SchemeHeader.fieldTypeIndex.TryGetValue(fieldName, out var value))
		{
			return m_ListData[value].vector3Val;
		}
		return defaultValue;
	}

	public string GetString(string fieldName, string defaultValue = "")
	{
		if (m_SchemeHeader.fieldTypeIndex.TryGetValue(fieldName, out var value))
		{
			return m_ListData[value].stringVal;
		}
		return defaultValue;
	}

	public FieldType GetFieldData(string fieldName)
	{
		if (m_SchemeHeader.fieldTypeIndex.ContainsKey(fieldName))
		{
			int num = m_SchemeHeader.fieldTypeIndex.get_Item(fieldName);
			return m_SchemeHeader.fieldTypes[num];
		}
		return FieldType.Unkown;
	}

	public TDUniversally(TDUniversallySchemeHeader schemeHeader, IDataStreamReader dataR)
	{
		m_SchemeHeader = schemeHeader;
		ReadRow(dataR);
	}

	private void ReadRow(IDataStreamReader dataR)
	{
		m_ListData = new FieldData[dataR.GetFieldTypes().Length];
		int num = 0;
		while (true)
		{
			num = dataR.MoreFieldOnRow();
			if (num != -1)
			{
				switch (dataR.NextFiledType())
				{
				case FieldType.Int:
					m_ListData[num] = new FieldData(dataR.ReadInt());
					break;
				case FieldType.Int64:
					m_ListData[num] = new FieldData(dataR.ReadInt64());
					break;
				case FieldType.Float:
					m_ListData[num] = new FieldData(dataR.ReadFloat());
					break;
				case FieldType.Vector2:
					m_ListData[num] = new FieldData(dataR.ReadVector2());
					break;
				case FieldType.Vector3:
					m_ListData[num] = new FieldData(dataR.ReadVector3());
					break;
				case FieldType.Bool:
					m_ListData[num] = new FieldData(dataR.ReadBool());
					break;
				default:
					m_ListData[num] = new FieldData(dataR.ReadString());
					break;
				}
				continue;
			}
			break;
		}
	}
}
