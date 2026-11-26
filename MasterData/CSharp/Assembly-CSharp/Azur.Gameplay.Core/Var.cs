using UnityEngine;

namespace Azur.Gameplay.Core;

public struct Var
{
	private VarType m_VarType;

	private VarFlag m_VarFlag;

	private object m_RefData;

	private DefaultValueType m_ValueData;

	public static Var zero => default;

	public bool isZero => m_VarType == VarType.None;

	public VarType type => m_VarType;

	internal VarFlag flag => m_VarFlag;

	public bool boolValue
	{
		get
		{
			if (m_VarType != VarType.Bool)
			{
				return false;
			}
			return m_ValueData.ValueBool;
		}
		set
		{
			m_VarType = VarType.Bool;
			m_ValueData.ValueBool = value;
		}
	}

	public int intValue
	{
		get
		{
			if (m_VarType != VarType.Int32)
			{
				return 0;
			}
			return m_ValueData.ValueInt32;
		}
		set
		{
			m_VarType = VarType.Int32;
			m_ValueData.ValueInt32 = value;
		}
	}

	public uint uintValue
	{
		get
		{
			if (m_VarType != VarType.UInt32)
			{
				return 0u;
			}
			return m_ValueData.ValueUint32;
		}
		set
		{
			m_VarType = VarType.UInt32;
			m_ValueData.ValueUint32 = value;
		}
	}

	public long longValue
	{
		get
		{
			if (m_VarType != VarType.Int64)
			{
				return 0L;
			}
			return m_ValueData.ValueInt64;
		}
		set
		{
			m_VarType = VarType.Int64;
			m_ValueData.ValueInt64 = value;
		}
	}

	public ulong ulongValue
	{
		get
		{
			if (m_VarType != VarType.UInt64)
			{
				return 0uL;
			}
			return m_ValueData.ValueUInt64;
		}
		set
		{
			m_VarType = VarType.Int64;
			m_ValueData.ValueUInt64 = value;
		}
	}

	public float floatValue
	{
		get
		{
			if (m_VarType != VarType.Float)
			{
				return 0f;
			}
			return m_ValueData.ValueFloat;
		}
		set
		{
			m_VarType = VarType.Float;
			m_ValueData.ValueFloat = value;
		}
	}

	public double doubleValue
	{
		get
		{
			if (m_VarType != VarType.Double)
			{
				return 0.0;
			}
			return m_ValueData.ValueDouble;
		}
		set
		{
			m_VarType = VarType.Double;
			m_ValueData.ValueDouble = value;
		}
	}

	public string stringValue
	{
		get
		{
			if (m_VarType != VarType.String)
			{
				return string.Empty;
			}
			if (m_VarFlag == VarFlag.StringInContainer)
			{
				StringContainer obj = m_RefData as StringContainer;
				int valueInt = m_ValueData.ValueInt32;
				return obj[valueInt];
			}
			return m_RefData as string;
		}
		set
		{
			m_VarType = VarType.String;
			m_RefData = value;
		}
	}

	public Vector2 v2Value
	{
		get
		{
			if (m_VarType != VarType.Vector2)
			{
				return Vector2.zero;
			}
			return m_ValueData.ValueV2;
		}
		set
		{
			m_VarType = VarType.Vector2;
			m_ValueData.ValueV2 = value;
		}
	}

	public Vector3 v3Value
	{
		get
		{
			if (m_VarType != VarType.Vector3)
			{
				return Vector3.zero;
			}
			return m_ValueData.ValueV3;
		}
		set
		{
			m_VarType = VarType.Vector3;
			m_ValueData.ValueV3 = value;
		}
	}

	public byte[] binaryValue
	{
		get
		{
			if (m_VarType != VarType.Binary)
			{
				return null;
			}
			return m_RefData as byte[];
		}
		set
		{
			m_VarType = VarType.Binary;
			m_RefData = value;
		}
	}

	public Quaternion quatrenionValue
	{
		get
		{
			if (m_VarType != VarType.Quaternion)
			{
				return default;
			}
			return m_ValueData.Quatrenion;
		}
		set
		{
			m_VarType = VarType.Quaternion;
			m_ValueData.Quatrenion = value;
		}
	}

	public object userDataValue
	{
		get
		{
			if (m_VarType != VarType.UserData)
			{
				return null;
			}
			return m_RefData;
		}
		set
		{
			m_VarType = VarType.UserData;
			m_RefData = value;
		}
	}

	public bool StringEquals(Var other)
	{
		if (m_VarFlag == VarFlag.StringInContainer && other.m_VarFlag == VarFlag.StringInContainer)
		{
			if (m_RefData != other.m_RefData)
			{
				return false;
			}
			if (!(m_RefData is StringContainer stringContainer))
			{
				return false;
			}
			if (!stringContainer.StrEquals(m_ValueData.ValueInt32, other.m_ValueData.ValueInt32))
			{
				return false;
			}
			return true;
		}
		bool flag = IsEmptyString();
		bool flag2 = other.IsEmptyString();
		if (flag != flag2)
		{
			return false;
		}
		if (flag & flag2)
		{
			return true;
		}
		return stringValue == other.stringValue;
	}

	public Var(bool value)
	{
		m_VarType = VarType.Bool;
		m_VarFlag = VarFlag.None;
		m_RefData = null;
		m_ValueData = default;
		m_ValueData.ValueBool = value;
	}

	public Var(int value)
	{
		m_VarType = VarType.Int32;
		m_VarFlag = VarFlag.None;
		m_RefData = null;
		m_ValueData = default;
		m_ValueData.ValueInt32 = value;
	}

	public Var(uint value)
	{
		m_VarType = VarType.UInt32;
		m_VarFlag = VarFlag.None;
		m_RefData = null;
		m_ValueData = default;
		m_ValueData.ValueUint32 = value;
	}

	public Var(long value)
	{
		m_VarType = VarType.Int64;
		m_VarFlag = VarFlag.None;
		m_RefData = null;
		m_ValueData = default;
		m_ValueData.ValueInt64 = value;
	}

	public Var(ulong value)
	{
		m_VarType = VarType.UInt64;
		m_VarFlag = VarFlag.None;
		m_RefData = null;
		m_ValueData = default;
		m_ValueData.ValueUInt64 = value;
	}

	public Var(float value)
	{
		m_VarType = VarType.Float;
		m_VarFlag = VarFlag.None;
		m_RefData = null;
		m_ValueData = default;
		m_ValueData.ValueFloat = value;
	}

	public Var(double value)
	{
		m_VarType = VarType.Double;
		m_VarFlag = VarFlag.None;
		m_RefData = null;
		m_ValueData = default;
		m_ValueData.ValueDouble = value;
	}

	public Var(Vector2 value)
	{
		m_VarType = VarType.Vector2;
		m_VarFlag = VarFlag.None;
		m_RefData = null;
		m_ValueData = default;
		m_ValueData.ValueV2 = value;
	}

	public Var(Vector3 value)
	{
		m_VarType = VarType.Vector3;
		m_VarFlag = VarFlag.None;
		m_RefData = null;
		m_ValueData = default;
		m_ValueData.ValueV3 = value;
	}

	public Var(Quaternion value)
	{
		m_VarType = VarType.Quaternion;
		m_VarFlag = VarFlag.None;
		m_RefData = null;
		m_ValueData = default;
		m_ValueData.Quatrenion = value;
	}

	public Var(string value)
	{
		m_VarType = VarType.String;
		m_VarFlag = VarFlag.None;
		m_RefData = ((value == null) ? string.Empty : value);
		m_ValueData = default;
	}

	public Var(byte[] value)
	{
		m_VarType = VarType.Binary;
		m_VarFlag = VarFlag.None;
		m_RefData = value;
		m_ValueData = default;
	}

	public Var(object value)
	{
		m_VarType = VarType.UserData;
		m_VarFlag = VarFlag.None;
		m_RefData = value;
		m_ValueData = default;
	}

	internal Var(StringContainer sc, int strID)
	{
		m_VarType = VarType.String;
		m_VarFlag = VarFlag.StringInContainer;
		m_RefData = sc;
		m_ValueData = default;
		m_ValueData.ValueInt32 = strID;
	}

	public override string ToString()
	{
		switch (m_VarType)
		{
		case VarType.Bool:
			return m_ValueData.ValueBool.ToString();
		case VarType.Int32:
			return m_ValueData.ValueInt32.ToString();
		case VarType.UInt32:
			return m_ValueData.ValueUint32.ToString();
		case VarType.Int64:
			return m_ValueData.ValueInt64.ToString();
		case VarType.Float:
			return m_ValueData.ValueFloat.ToString();
		case VarType.Double:
			return m_ValueData.ValueDouble.ToString();
		case VarType.Quaternion:
			return m_ValueData.Quatrenion.ToString();
		case VarType.UInt64:
			return m_ValueData.ValueUInt64.ToString();
		case VarType.Vector3:
			return m_ValueData.ValueV3.ToString();
		case VarType.String:
		case VarType.WideStr:
			return stringValue;
		default:
			return string.Empty;
		}
	}

	private bool IsEmptyString()
	{
		if (m_VarType != VarType.String)
		{
			return true;
		}
		if (m_VarFlag == VarFlag.StringInContainer)
		{
			if (!(m_RefData is StringContainer stringContainer))
			{
				return true;
			}
			return stringContainer.IsEmpty(m_ValueData.ValueInt32);
		}
		return stringValue.Length <= 0;
	}
}
