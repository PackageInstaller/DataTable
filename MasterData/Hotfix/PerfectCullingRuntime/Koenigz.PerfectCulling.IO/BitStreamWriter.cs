namespace Koenigz.PerfectCulling.IO;

public class BitStreamWriter
{
	private const uint SingleBitMask = 1u;

	private byte[] m_buf = new byte[65536];

	private byte m_currentByte;

	private int m_currenBitPos;

	private int m_currentBufPos;

	public byte[] Buffer => m_buf;

	public int Length => m_currentBufPos;

	public void Reset()
	{
		m_currentByte = 0;
		m_currenBitPos = 0;
		m_currentBufPos = 0;
	}

	public int Write(uint value, int bits)
	{
		int num = 0;
		for (int i = 0; i < bits; i++)
		{
			uint singleBit = (value >> i) & 1;
			WriteBit(singleBit);
			num++;
		}
		return num;
	}

	public void Flush()
	{
		if (m_currenBitPos != 0)
		{
			AppendCurrentByte();
		}
		m_currentByte = 0;
		m_currenBitPos = 0;
	}

	private void WriteBit(uint singleBit)
	{
		if (m_currenBitPos == 8)
		{
			AppendCurrentByte();
			m_currentByte = 0;
			m_currenBitPos = 0;
		}
		if (singleBit != 0)
		{
			m_currentByte |= (byte)(singleBit << m_currenBitPos);
		}
		m_currenBitPos++;
	}

	private void AppendCurrentByte()
	{
		m_buf[m_currentBufPos] = m_currentByte;
		m_currentBufPos++;
	}
}
