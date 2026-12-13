using System;
using Google.Protobuf;

namespace BlackJack.ConfigData;

public class ConfigDataDeserializer<T> where T : IMessage, new()
{
	private int ID_;

	private T _configData;

	private byte[] m_data;

	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	public T configData
	{
		get
		{
			if (_configData == null)
			{
				_configData = new T();
				if (m_data != null)
				{
					_configData.MergeFrom(m_data, 0, m_data.Length, discardUnknownFields: false);
					m_data = null;
				}
			}
			return _configData;
		}
	}

	public void InitData(byte[] _1, int _1, int _1)
	{
		m_data = new byte[_1];
		Array.Copy(_1, _1, m_data, 0, _1);
	}

	public bool DeserializeID()
	{
		if (m_data == null)
		{
			return false;
		}
		CodedInputStream codedInputStream = new CodedInputStream(m_data, 0, m_data.Length);
		uint num = codedInputStream.ReadTag();
		if (num == 16 || num == 8)
		{
			ID = codedInputStream.ReadInt32();
		}
		else
		{
			ID = 0;
		}
		codedInputStream = null;
		return true;
	}
}
