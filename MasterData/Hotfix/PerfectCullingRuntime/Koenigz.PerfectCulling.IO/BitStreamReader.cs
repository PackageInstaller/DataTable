namespace Koenigz.PerfectCulling.IO;

public class BitStreamReader
{
	private const int NumberOfBitsInByte = 8;

	private byte[] m_buffer;

	private int m_currentBits;

	private int m_bufPos;

	private static readonly byte[] BitMask = new byte[9] { 0, 1, 3, 7, 15, 31, 63, 127, 255 };

	public uint Read(int bits)
	{
		uint num = 0u;
		if (m_currentBits == 0)
		{
			m_bufPos++;
			m_currentBits = 8;
		}
		if (m_currentBits >= bits)
		{
			num = (uint)((m_buffer[m_bufPos] >> 8 - m_currentBits) & BitMask[bits]);
			m_currentBits -= bits;
		}
		else
		{
			int currentBits = m_currentBits;
			uint num2 = (uint)(m_buffer[m_bufPos] >> 8 - m_currentBits);
			bits -= m_currentBits;
			m_bufPos++;
			m_currentBits = 8 - bits;
			num = (uint)((m_buffer[m_bufPos] & BitMask[bits]) << currentBits) | num2;
		}
		return num;
	}

	public void Reset(byte[] buffer)
	{
		m_buffer = buffer;
		m_bufPos = 0;
		m_currentBits = 8;
	}

	private uint ReadBit()
	{
		if (m_currentBits == 0)
		{
			m_bufPos++;
			m_currentBits = 7;
			return (uint)(m_buffer[m_bufPos] & 1);
		}
		int result = (m_buffer[m_bufPos] >> 8 - m_currentBits) & 1;
		m_currentBits--;
		return (uint)result;
	}
}
