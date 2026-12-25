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

	public MessageBlock(int p1)
	{
		m_buffer = new byte[p1];
		m_rdPtr = 0;
		m_wrPtr = 0;
	}

	public int Write(byte[] p1, int p2)
	{
		Debug.Assert(p1 != null);
		Debug.Assert(p2 > 0);
		Debug.Assert(p1.Length >= p2);
		while (p2 > Space)
		{
			Array.Resize(ref m_buffer, m_buffer.Length * 2);
		}
		Array.Copy(p1, 0, m_buffer, m_wrPtr, p2);
		m_wrPtr += p2;
		return p2;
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

	public int ReadPtr(int p1)
	{
		m_rdPtr += p1;
		Debug.Assert(m_rdPtr >= 0 && m_rdPtr <= m_wrPtr);
		return m_rdPtr;
	}

	public MemoryStream GetReadStream(int p1)
	{
		Debug.Assert(p1 <= Length);
		MemoryStream result = new MemoryStream(m_buffer, m_rdPtr, p1, writable: false);
		m_rdPtr += p1;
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
