using System;

namespace Azur.Gameplay.SortFilter;

public struct SortValue : IComparable<SortValue>
{
	private long m_IntValue;

	private double m_FloatValue;

	private string m_StrValue;

	private byte m_Type;

	public static SortValue FromInt(int v)
	{
		return new SortValue
		{
			m_IntValue = v,
			m_Type = 0
		};
	}

	public static SortValue FromLong(long v)
	{
		return new SortValue
		{
			m_IntValue = v,
			m_Type = 0
		};
	}

	public static SortValue FromBool(bool v)
	{
		return new SortValue
		{
			m_IntValue = (v ? 1 : 0),
			m_Type = 0
		};
	}

	public static SortValue FromFloat(float v)
	{
		return new SortValue
		{
			m_FloatValue = v,
			m_Type = 1
		};
	}

	public static SortValue FromDouble(double v)
	{
		return new SortValue
		{
			m_FloatValue = v,
			m_Type = 1
		};
	}

	public static SortValue FromString(string v)
	{
		return new SortValue
		{
			m_StrValue = v,
			m_Type = 2
		};
	}

	public int CompareTo(SortValue other)
	{
		if (m_Type <= 1 && other.m_Type <= 1)
		{
			if (m_Type == 0 && other.m_Type == 0)
			{
				return m_IntValue.CompareTo(other.m_IntValue);
			}
			double num = ((m_Type == 0) ? ((double)m_IntValue) : m_FloatValue);
			double value = ((other.m_Type == 0) ? ((double)other.m_IntValue) : other.m_FloatValue);
			return num.CompareTo(value);
		}
		if (m_Type != other.m_Type)
		{
			return m_Type.CompareTo(other.m_Type);
		}
		return string.Compare(m_StrValue, other.m_StrValue, StringComparison.Ordinal);
	}
}
