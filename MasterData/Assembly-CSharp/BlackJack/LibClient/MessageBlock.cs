using System;
using System.IO;

namespace BlackJack.LibClient;

public class MessageBlock
{
	private byte[] m_buffer;

	private int m_rdPtr;

	private int m_wrPtr;

	public int Length => m_wrPtr - m_rdPtr;

	public int Space => m_buffer.Length - m_wrPtr;

	public MessageBlock(int _1)
	{
		m_buffer = new byte[_1];
		m_rdPtr = 0;
		m_wrPtr = 0;
	}

	public int Write(byte[] _1, int _1)
	{
		Debug.Assert(_1 != null);
		Debug.Assert(_1 > 0);
		Debug.Assert(_1.Length >= _1);
		while (_1 > Space)
		{
			Array.Resize(ref m_buffer, m_buffer.Length * 2);
		}
		Array.Copy(_1, 0, m_buffer, m_wrPtr, _1);
		m_wrPtr += _1;
		return _1;
	}

	public int ReadInt32()
	{
		int result = BitConverter.ToInt32(m_buffer, m_rdPtr);
		m_rdPtr += 4;
		return result;
	}

	public uint ReadUInt32()
	{
		uint result = BitConverter.ToUInt32(m_buffer, m_rdPtr);
		m_rdPtr += 4;
		return result;
	}

	public ushort ReadUInt16()
	{
		ushort result = BitConverter.ToUInt16(m_buffer, m_rdPtr);
		m_rdPtr += 2;
		return result;
	}

	public int PeekInt32()
	{
		Debug.Assert(Length >= 4);
		return BitConverter.ToInt32(m_buffer, m_rdPtr);
	}

	public int ReadPtr(int _1)
	{
		m_rdPtr += _1;
		Debug.Assert(m_rdPtr >= 0 && m_rdPtr <= m_wrPtr);
		return m_rdPtr;
	}

	public MemoryStream GetReadStream(int _1)
	{
		Debug.Assert(_1 <= Length);
		MemoryStream result = new MemoryStream(m_buffer, m_rdPtr, _1, writable: false);
		m_rdPtr += _1;
		return result;
	}

	public void Crunch()
	{
		if (m_rdPtr != 0 && m_rdPtr >= m_buffer.Length / 5)
		{
			if (Length == 0)
			{
				m_rdPtr = 0;
				m_wrPtr = 0;
				return;
			}
			int length = Length;
			Array.Copy(m_buffer, m_rdPtr, m_buffer, 0, length);
			m_rdPtr = 0;
			m_wrPtr = length;
		}
	}
}
