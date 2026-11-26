using System;
using System.Text;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Core;

internal class StringContainer
{
	private struct StringData
	{
		public int pos;

		public int maxCount;

		public bool used;

		public EncodingType encoding;

		public string str;

		public int count;
	}

	public enum EncodingType
	{
		Default,
		UTF8,
		Unicode
	}

	private bool m_CanExpand;

	private bool m_CanReuse;

	private byte[] m_Buffer;

	private int m_Pos;

	private RapidList<StringData> m_DataList = new RapidList<StringData>();

	private int m_UsedCount;

	public const int INVALID_ID = -1;

	public int capacity => m_Buffer.Length;

	public string this[int id]
	{
		get
		{
			if (id < 0 || id >= m_DataList.count)
			{
				return string.Empty;
			}
			StringData value = m_DataList[id];
			if (!value.used)
			{
				return string.Empty;
			}
			if (value.str == null)
			{
				switch (value.encoding)
				{
				case EncodingType.Default:
					value.str = Encoding.UTF8.GetString(m_Buffer, value.pos, value.count);
					break;
				case EncodingType.UTF8:
					value.str = Encoding.UTF8.GetString(m_Buffer, value.pos, value.count);
					break;
				case EncodingType.Unicode:
					value.str = Encoding.Unicode.GetString(m_Buffer, value.pos, value.count);
					break;
				default:
					value.str = string.Empty;
					MJLog.LogError("[StringContainer:this[]]invalid encoding type {0}", (int)value.encoding);
					break;
				}
				m_DataList[id] = value;
			}
			return value.str;
		}
	}

	public StringContainer(int capacity = 2048)
	{
		capacity = Math.Max(capacity, 256);
		m_Buffer = new byte[capacity];
	}

	public int Create(byte[] data, int startIndex, int count)
	{
		return Create(EncodingType.Default, data, startIndex, count);
	}

	public int Create(EncodingType encoding, byte[] data, int startIndex, int count)
	{
		if (startIndex < 0 || count <= 0 || startIndex + count >= data.Length)
		{
			return -1;
		}
		int num = AllocNew(count);
		if (num == -1)
		{
			return -1;
		}
		StringData value = m_DataList[num];
		Array.Copy(data, startIndex, m_Buffer, value.pos, count);
		value.used = true;
		value.count = count;
		value.encoding = encoding;
		m_DataList[num] = value;
		m_UsedCount++;
		return num;
	}

	public void Release(int id)
	{
		if (id >= 0 && id < m_DataList.count)
		{
			StringData value = m_DataList[id];
			if (value.used)
			{
				m_UsedCount--;
				value.used = false;
				value.encoding = EncodingType.Default;
				value.str = null;
				m_DataList[id] = value;
			}
		}
	}

	public void Clear()
	{
		m_Pos = 0;
		m_DataList.Clear();
		m_UsedCount = 0;
	}

	public bool IsEmpty(int id)
	{
		if (id < 0 || id >= m_DataList.count)
		{
			return true;
		}
		StringData stringData = m_DataList[id];
		if (!stringData.used)
		{
			return true;
		}
		if (stringData.count <= 0)
		{
			return true;
		}
		return false;
	}

	public bool StrEquals(int id1, int id2)
	{
		if (id1 < 0 || id1 >= m_DataList.count || id2 < 0 || id2 >= m_DataList.count)
		{
			return false;
		}
		if (id1 == id2)
		{
			return true;
		}
		StringData stringData = m_DataList[id1];
		StringData stringData2 = m_DataList[id2];
		if (!stringData.used && !stringData2.used)
		{
			return true;
		}
		if (stringData.count != stringData2.count)
		{
			return false;
		}
		for (int i = 0; i < stringData.count; i++)
		{
			if (m_Buffer[stringData.pos + i] != m_Buffer[stringData2.pos + i])
			{
				return false;
			}
		}
		return true;
	}

	private int AllocNew(int newCount)
	{
		if (m_CanReuse)
		{
			int count = m_DataList.count;
			if (count - m_UsedCount > 0)
			{
				StringData[] buffer = m_DataList.buffer;
				for (int i = 0; i < count; i++)
				{
					if (!buffer[i].used && buffer[i].maxCount >= newCount)
					{
						return i;
					}
				}
			}
		}
		if (m_Pos + newCount >= m_Buffer.Length)
		{
			if (!m_CanExpand)
			{
				return -1;
			}
			Expand(m_Pos + newCount);
		}
		StringData item = new StringData
		{
			pos = m_Pos,
			maxCount = newCount
		};
		m_Pos += newCount;
		m_DataList.Add(item);
		return m_DataList.count - 1;
	}

	private void Expand(int newLength)
	{
		newLength = TrimLength(newLength);
		if (newLength > m_Buffer.Length)
		{
			byte[] array = new byte[newLength];
			Array.Copy(m_Buffer, array, m_Buffer.Length);
			m_Buffer = array;
		}
	}

	private int TrimLength(int length)
	{
		int num = 1;
		int num2 = 0;
		while (num2++ < 20)
		{
			num *= 2;
			if (num >= length)
			{
				return num;
			}
		}
		return length;
	}
}
